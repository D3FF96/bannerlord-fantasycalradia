"""Build a connected, terrain-following land expansion for the audited WSE map."""
import argparse
from collections import Counter, defaultdict, deque
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import xml.etree.ElementTree as ET

import numpy as np
from PIL import Image, ImageDraw
from shapely import STRtree, box, make_valid, unary_union
from shapely.geometry import LineString, Polygon

from build_navigation_probe import (
    DISTANCE_TYPES, GAME, MODULE, ROOT, SCENE_FILES, SOURCE_NAVMESH,
    add_probe, check_install, checksum, load_sdk, manifest_bytes, require,
    signed_turns, verified_archive, verify_mesh,
)
from survey_navigation import font, map_bounds, settlement_positions, terrain_colors


STEP = 4
MIN_HEIGHT = 2.5
MAX_GRADE = 0.60
MAX_JOIN_LENGTH = 12
MIN_CELLS = 14
ARCHIVE = ROOT.parent / "FantasyCalradia-WorldExpansion-0.2.0-nav-test4.zip"
REPORT = ROOT / "navigation-test4-validation.json"
OUTPUT = ROOT / "experimental/navigation-test4"
REFERENCE_MESH_PATH = "MoreNationsRemastered/SceneObj/Main_map/navmesh.bin"
# DefaultPartyNavigationModel.IsTerrainTypeValidForDefault in Bannerlord 1.5.7.
LAND_GROUPS = (1, 2, 3, 4, 5, 6, 15, 16, 17, 20)

# The gaps keep patches and their joins independent during the cache-free test.
# Terrain and shoreline thresholds apply within each reconnaissance sector.
SECTORS = (
    ("Юго-западное побережье", (64, 304, 12, 244), 2),
    ("Западные земли Асерая", (320, 416, 12, 76), 2),
    ("Южная долина Асерая", (472, 608, 12, 76), 2),
    ("Юго-восток Асерая", (624, 984, 12, 416), 2),
    ("Восточная степь", (824, 988, 432, 772), 5),
    ("Северо-восточное пограничье", (840, 988, 788, 932), 5),
    ("Севернее Брунмарка", (616, 824, 852, 932), 4),
    ("Севернее Икерслунда", (444, 600, 872, 932), 4),
)

CARDINAL = ((0, -STEP), (STEP, 0), (0, STEP), (-STEP, 0))


def corners(cell):
    x, y = cell
    return ((x, y), (x + STEP, y), (x + STEP, y + STEP), (x, y + STEP))


def components(cells):
    pending = set(cells)
    for start in sorted(cells):
        if start not in pending:
            continue
        pending.remove(start)
        section = {start}
        queue = deque([start])
        while queue:
            x, y = queue.popleft()
            for dx, dy in CARDINAL:
                neighbor = x + dx, y + dy
                if neighbor in pending:
                    pending.remove(neighbor)
                    section.add(neighbor)
                    queue.append(neighbor)
        if len(section) >= MIN_CELLS:
            yield section


def select_cells(bounds, terrain, mesh_index, resample, min_height=MIN_HEIGHT, *, terrain_only=False):
    left, right, bottom, top = bounds
    heights = resample(terrain.heights, left / terrain.cell, right / terrain.cell,
                       bottom / terrain.cell, top / terrain.cell, right - left + 1, top - bottom + 1)
    grade = np.hypot(*np.gradient(heights))
    windows = np.lib.stride_tricks.sliding_window_view
    height_cells = windows(heights, (STEP + 1, STEP + 1))[::STEP, ::STEP]
    grade_cells = windows(grade, (STEP + 1, STEP + 1))[::STEP, ::STEP]
    rows, cols = np.nonzero((height_cells.min(axis=(2, 3)) >= min_height)
                            & (grade_cells.max(axis=(2, 3)) <= MAX_GRADE))
    cells = [(left + int(col) * STEP, bottom + int(row) * STEP) for row, col in zip(rows, cols)]
    if terrain_only:
        return cells
    squares = [box(x, y, x + STEP, y + STEP) for x, y in cells]
    if not squares:
        return []
    hits, _ = mesh_index.query(squares, predicate="intersects")
    rejected = set(hits)
    return [cell for i, cell in enumerate(cells) if i not in rejected]


def mesh_boundary(mesh, connected_faces, max_length=MAX_JOIN_LENGTH):
    use = defaultdict(list)
    for face, (vertices, edges) in enumerate(mesh.faces):
        for i, edge in enumerate(edges):
            use[edge].append((face, vertices[i], vertices[(i + 1) % len(vertices)]))
    records = []
    lines = []
    for edge, users in sorted(use.items()):
        if len(users) != 1:
            continue
        face, a, b = users[0]
        if face not in connected_faces:
            continue
        points = mesh.vertices[[a, b], :2]
        line = LineString(points)
        if 2.0 <= line.length <= max_length:
            records.append((edge, face, a, b))
            lines.append(line)
    return records, STRtree(lines)


def mainland_faces(mesh):
    edge_owners = defaultdict(list)
    for i, (_, edges) in enumerate(mesh.faces):
        if mesh.face_group[i] in LAND_GROUPS:
            for edge in edges:
                edge_owners[edge].append(i)
    reached = {8496}  # The validated desert approach south of Askar.
    queue = deque(reached)
    while queue:
        for edge in mesh.faces[queue.popleft()][1]:
            for neighbor in edge_owners[edge]:
                if neighbor not in reached:
                    reached.add(neighbor)
                    queue.append(neighbor)
    return reached


def edge_candidates(component):
    for cell in sorted(component):
        x, y = cell
        ring = corners(cell)
        for index, (dx, dy) in enumerate(CARDINAL):
            if (x + dx, y + dy) not in component:
                yield ring[index], ring[(index + 1) % 4]


def resampled_join_is_safe(ring, terrain):
    a, b, d, c = ring
    vertices = [
        (1 - t) * ((1 - u) * a + u * b) + t * ((1 - u) * c + u * d)
        for t in (0, 0.25, 0.5, 0.75, 1) for u in (0, 0.25, 0.5, 0.75, 1)
    ]
    heights = np.array([terrain.height_at(*xy) for xy in vertices]).reshape(5, 5)
    points = np.array(vertices).reshape(5, 5, 2)
    for axis in (0, 1):
        run = np.linalg.norm(np.diff(points, axis=axis), axis=2)
        if np.any(np.abs(np.diff(heights, axis=axis)) > MAX_GRADE * run):
            return False
    return bool(heights.min() >= MIN_HEIGHT)


def only_touches(polygon, tree, allowed_edge):
    contact = allowed_edge.buffer(0.00001)
    return all(
        polygon.intersection(tree.geometries[index]).difference(contact).is_empty
        for index in tree.query(polygon, predicate="intersects")
    )


def find_join(component, mesh, mesh_index, grid_index, joins, boundary, boundary_index, terrain,
              terrain_check=resampled_join_is_safe):
    candidates = []
    for c, d in edge_candidates(component):
        grid_edge = LineString((c, d))
        for index in boundary_index.query(grid_edge, predicate="dwithin", distance=MAX_JOIN_LENGTH):
            edge, face, a_id, b_id = boundary[index]
            a, b = mesh.vertices[[a_id, b_id], :2]
            c_vec, d_vec = np.array((c, d))
            lengths = (np.linalg.norm(a - d_vec), np.linalg.norm(b - c_vec))
            if max(lengths) > MAX_JOIN_LENGTH:
                continue
            ring = np.array([b, a, d_vec, c_vec])
            if np.any(signed_turns(ring) < 0.025):
                continue
            polygon = Polygon(ring)
            if polygon.area < 1:
                continue
            candidates.append((sum(lengths), edge, c, d, face, b_id, a_id, ring, polygon))
    for _, edge, c, d, face, b_id, a_id, ring, polygon in sorted(candidates, key=lambda item: item[:4]):
        if any(polygon.intersects(join) for join in joins):
            continue
        if not only_touches(polygon, mesh_index, LineString(ring[:2])):
            continue
        if not only_touches(polygon, grid_index, LineString((c, d))):
            continue
        if terrain_check(ring, terrain):
            return edge, face, (b_id, a_id, d, c), polygon
    return None


def build_sections(mesh, terrain, resample, bounds, *, sectors=SECTORS, anchor_faces=None,
                   min_height=MIN_HEIGHT, terrain_check=resampled_join_is_safe):
    index = STRtree([make_valid(Polygon(mesh.vertices[list(vs), :2])) for vs, _ in mesh.faces])
    connected_faces = mainland_faces(mesh) if anchor_faces is None else anchor_faces
    boundary, boundary_index = mesh_boundary(mesh, connected_faces)
    plans = []
    for name, limits, group in sectors:
        x0, x1, y0, y1 = limits
        require(bounds[0][0] <= x0 < x1 <= bounds[1][0] and bounds[0][1] <= y0 < y1 <= bounds[1][1],
                f"Sector outside scene bounds: {name}")
        cells = select_cells(limits, terrain, index, resample, min_height)
        plans.extend((name, group, section) for section in sorted(components(cells), key=lambda c: -len(c)))
    grid = STRtree([Polygon(corners(cell)) for _, _, section in plans for cell in sorted(section)])
    joins = []
    accepted = []
    rejected = Counter()
    for name, group, section in plans:
        join = find_join(section, mesh, index, grid, joins, boundary, boundary_index, terrain, terrain_check)
        if join is None:
            rejected[name] += len(section)
            continue
        edge, face, ring, polygon = join
        joins.append(polygon)
        accepted.append((name, group, section, edge, face, ring, polygon))
    return accepted, rejected


def apply_sections(mesh, sections, terrain, connector_group=None):
    initial_face_count = len(mesh.faces)
    initial_vertex_count = len(mesh.vertices)
    initial_edge_count = len(mesh.edges)
    edge_ids = {tuple(sorted(pair)): i for i, pair in enumerate(mesh.edges.tolist())}
    added_vertices, added_edges = [], []
    vertices_by_xy = {}
    owners = {}
    regions = []

    def vertex(point):
        if isinstance(point, int):
            return point
        if point not in vertices_by_xy:
            vertices_by_xy[point] = initial_vertex_count + len(added_vertices)
            added_vertices.append((*point, terrain.height_at(*point)))
        return vertices_by_xy[point]

    def add_face(points, group, template, section_id):
        ring = tuple(vertex(point) for point in points)
        face_edges = []
        for a, b in zip(ring, ring[1:] + ring[:1]):
            pair = tuple(sorted((a, b)))
            if pair not in edge_ids:
                edge_ids[pair] = initial_edge_count + len(added_edges)
                added_edges.append((a, b))
            face_edges.append(edge_ids[pair])
        owners[len(mesh.faces)] = section_id
        mesh.faces.append((ring, tuple(face_edges)))
        for field in ("face_kind", "face_zero", "face_flags", "face_value", "face_end"):
            values = getattr(mesh, field)
            values.append(values[template])
        mesh.face_group.append(group)

    settlements = [site for site in settlement_positions() if "Hideout" not in site[0]]
    for section_id, (name, group, cells, edge, anchor, connector, polygon) in enumerate(sections):
        group_at_entry = mesh.face_group[anchor] if connector_group is None else connector_group
        add_face(connector, group_at_entry, anchor, section_id)
        for cell in sorted(cells):
            a, b, c, d = corners(cell)
            cell_group = group(cell) if callable(group) else group
            add_face((a, b, c), cell_group, anchor, section_id)
            add_face((a, c, d), cell_group, anchor, section_id)
        target = polygon.centroid
        xy = min(cells, key=lambda p: (target.x - p[0])**2 + (target.y - p[1])**2)
        nearby = sorted(settlements, key=lambda site: (target.x - site[1])**2 + (target.y - site[2])**2)[:2]
        regions.append({
            "region": name, "cells": len(cells), "additional_area": round(len(cells) * STEP**2 + polygon.area, 1),
            "anchor_edge": edge, "anchor_face": anchor,
            "anchor_terrain_type": mesh.face_group[anchor],
            "connector_terrain_type": group_at_entry,
            "entry_xy": [round(target.x, 2), round(target.y, 2)],
            "test_xy": [xy[0] + STEP / 2, xy[1] + STEP / 2],
            "nearest_settlements": [{"name": name, "xy": [x, y]} for name, x, y in nearby],
            "cell_bounds_xy": [min(x for x, _ in cells), max(x for x, _ in cells) + STEP,
                               min(y for _, y in cells), max(y for _, y in cells) + STEP],
        })
    mesh.vertices = np.vstack((mesh.vertices, np.asarray(added_vertices, dtype="<f4")))
    mesh.edges = np.vstack((mesh.edges, np.asarray(added_edges, dtype="<i4")))
    mesh.edge_extra = np.vstack((mesh.edge_extra, np.tile([-1, -1, -1, 0], (len(added_edges), 1))))

    use = defaultdict(list)
    for face, (ring, edges) in enumerate(mesh.faces):
        for i, edge in enumerate(edges):
            if face >= initial_face_count:
                require(set(mesh.edges[edge]) == {ring[i], ring[(i + 1) % len(ring)]}, "Broken edge references")
            use[edge].append(face)
    for edge, faces in use.items():
        if any(face in owners for face in faces):
            require(len(faces) <= 2, "An added face creates a non-manifold edge")
            require(len({owners[face] for face in faces if face in owners}) <= 1, "Sectors create a shortcut")
    for section_id, region in enumerate(regions):
        section_faces = {f for f, owner in owners.items() if owner == section_id}
        anchor = region["anchor_edge"]
        require(len(use[anchor]) == 2 and region["anchor_face"] in use[anchor], "Missing attachment edge")
        require({e for f in section_faces for e in mesh.faces[f][1] if e < initial_edge_count} == {anchor},
                "New land must have a single connection to established routes")
        reached = {next(f for f in use[anchor] if f in section_faces)}
        queue = deque(reached)
        while queue:
            for edge in mesh.faces[queue.popleft()][1]:
                for next_face in use[edge]:
                    if next_face in section_faces and next_face not in reached:
                        reached.add(next_face)
                        queue.append(next_face)
        require(reached == section_faces, "Disconnected face in added land")
    return regions


def mesh_area(mesh, indices):
    return unary_union([
        make_valid(Polygon(mesh.vertices[list(mesh.faces[i][0]), :2])) for i in indices
    ])


def check_coverage(base, expanded, expected_area):
    land = mesh_area(base, [i for i, group in enumerate(base.face_group) if group in LAND_GROUPS])
    old_geometry = mesh_area(base, range(len(base.faces)))
    additions = mesh_area(expanded, range(len(base.faces), len(expanded.faces)))
    require(old_geometry.intersection(additions).area < 0.0001, "New polygons overlap the original WSE mesh")
    require(abs(additions.area - expected_area) < 1.0, "Added polygons overlap or were lost during writing")
    return {
        "wse_land_area": round(land.area, 2),
        "expanded_land_area": round(land.area + additions.area, 2),
        "added_land_area": round(additions.area, 2),
        "area_units": "squared campaign map coordinate units",
    }


def reference_coverage(reference, NavMesh, temp, coverage):
    from zipfile import ZipFile

    with ZipFile(reference) as archive:
        target = temp / "reference-navmesh.bin"
        target.write_bytes(archive.read(REFERENCE_MESH_PATH))
    mesh = NavMesh(target)
    mnr = mesh_area(mesh, [i for i, group in enumerate(mesh.face_group) if group in LAND_GROUPS]).area
    coverage.update({
        "comparison": "More Nations Remastered 1.0.3, public standalone-map archive",
        "reference_archive_sha256": checksum(reference.read_bytes()),
        "reference_land_area": round(mnr, 2),
        "expanded_to_reference_percent": round(100 * coverage["expanded_land_area"] / mnr, 2),
        "included_terrain_groups": list(LAND_GROUPS),
    })


def draw_regions(terrain, sections, bounds, resample, *,
                 title="World Expansion — сухопутные области NAV TEST 4",
                 output=ROOT / "navigation-test4-map.png"):
    size = 768
    scale_x, scale_y = terrain.size[0] / size, terrain.size[1] / size
    height = resample(terrain.heights, scale_x / 2 / terrain.cell,
                      (terrain.size[0] - scale_x / 2) / terrain.cell,
                      scale_y / 2 / terrain.cell, (terrain.size[1] - scale_y / 2) / terrain.cell, size, size)
    pixels = terrain_colors(height, terrain.terrain_types(size))
    canvas = Image.new("RGB", (990, 846), "#19212b")
    canvas.paste(Image.fromarray(pixels[::-1]), (20, 54))
    draw = ImageDraw.Draw(canvas)

    def point(x, y):
        return round(20 + x / scale_x), round(54 + size - y / scale_y)

    draw.text((20, 14), title, font=font(23), fill="#f4f0e7")
    (x_min, y_min), (x_max, y_max) = bounds
    draw.rectangle([point(x_min, y_max), point(x_max, y_min)], outline="#cecbc5", width=1)
    names = list(dict.fromkeys(section[0] for section in sections))
    for name, _, cells, _, _, _, polygon in sections:
        color = "#edc46d"
        for x, y in cells:
            draw.rectangle([point(x, y + STEP), point(x + STEP, y)], fill=color)
        draw.polygon([point(x, y) for x, y in polygon.exterior.coords], fill="#fff2c9")
    draw.text((804, 66), "Новые области", font=font(19), fill="#f4f0e7")
    for index, name in enumerate(names, start=1):
        largest = max((section for section in sections if section[0] == name), key=lambda section: len(section[2]))
        cells = largest[2]
        center = np.array(sorted(cells), dtype=float).mean(axis=0)
        x, y = point(*center)
        draw.ellipse((x - 9, y - 9, x + 9, y + 9), fill="#19212b", outline="#f8d071", width=1)
        draw.text((x, y - 1), str(index), fill="#f4f0e7", font=font(13), anchor="mm")
        # The side panel allows two lines for long geographic labels.
        label = f"{index}  {name}"
        words = label.split()
        lines = [words[0]]
        for word in words[1:]:
            candidate = f"{lines[-1]} {word}"
            if draw.textlength(candidate, font=font(15)) <= 165:
                lines[-1] = candidate
            else:
                lines.append(word)
        draw.multiline_text((804, 103 + index * 62), "\n".join(lines), font=font(15), fill="#f4f0e7", spacing=3)
    canvas.save(output)


def build(game, sdk, reference):
    NavMesh, WorldMap = load_sdk(sdk)
    from worldmap import resample

    source, scene = check_install(game)
    terrain = WorldMap(str(scene))
    bounds = map_bounds(scene)
    mesh = NavMesh(scene / "navmesh.bin")
    untouched = NavMesh(scene / "navmesh.bin")
    probe = add_probe(mesh, terrain)
    sections, rejected = build_sections(mesh, terrain, resample, bounds)
    require(sections, "No valid land expansion connected to the existing network")
    regions = apply_sections(mesh, sections, terrain)
    verify_mesh(untouched, mesh)
    manifest = ET.fromstring(manifest_bytes())
    manifest.find("Name").set("value", "Fantasy Calradia - World Expansion NAV TEST 4")
    manifest.find("Version").set("value", "v0.2.0")
    files = {f"Modules/{MODULE}/SubModule.xml": ET.tostring(manifest, encoding="utf-8", xml_declaration=True)}
    prefix = f"Modules/{MODULE}/SceneObj/Main_map/"
    for name in SCENE_FILES:
        files[prefix + name] = mesh.tobytes() if name == "navmesh.bin" else (scene / name).read_bytes()
    with TemporaryDirectory(prefix="fcw-nav-test4-", dir=ROOT) as tmp:
        place = Path(tmp)
        navmesh_file = place / "navmesh.bin"
        navmesh_file.write_bytes(files[prefix + "navmesh.bin"])
        parsed_mesh = NavMesh(navmesh_file)
        require(parsed_mesh.payload() == mesh.payload(), "Written navmesh does not reproduce the expanded graph")
        verify_mesh(untouched, parsed_mesh)
        probe_area = mesh_area(parsed_mesh, range(len(untouched.faces), len(untouched.faces) + probe["faces_added"])).area
        coverage = check_coverage(untouched, parsed_mesh, probe_area + sum(r["additional_area"] for r in regions))
        if reference is not None:
            reference_coverage(reference, NavMesh, place, coverage)
        archive = place / ARCHIVE.name
        verified_archive(archive, files)
        draw_regions(terrain, sections, bounds, resample)
        for name, data in files.items():
            path = OUTPUT / name
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(data)
        archive.replace(ARCHIVE)
    report = {
        "archive": ARCHIVE.name,
        "archive_sha256": checksum(ARCHIVE.read_bytes()),
        "baseline_navmesh_sha256": SOURCE_NAVMESH,
        "files_sha256": {path: checksum(data) for path, data in files.items()},
        "source_distance_cache_sha256": {
            kind: checksum((source / f"ModuleData/DistanceCaches/settlements_distance_cache_{kind}.bin").read_bytes())
            for kind in DISTANCE_TYPES
        },
        "coverage": coverage,
        "added_faces": len(mesh.faces) - len(untouched.faces),
        "connected_patches": len(regions),
        "regions": regions,
        "unattached_grid_cell_counts": dict(rejected),
        "initial_probe_retained": probe,
        "settlements_added": 0,
        "validation": "binary round-trip; complete original mesh preserved; each new patch attached to mainland at one edge",
        "game_test": "pending",
    }
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    ARCHIVE.with_suffix(".zip.sha256").write_text(f"{report['archive_sha256']}  {ARCHIVE.name}\n", encoding="ascii")
    print(f"{ARCHIVE.name} — {len(regions)} connected patches, {coverage['added_land_area']} square map units")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--sdk", required=True, type=Path)
    parser.add_argument("--game", type=Path, default=GAME)
    parser.add_argument("--reference", type=Path, help="Local More Nations Remastered 1.0.3 ZIP for area comparison")
    arguments = parser.parse_args()
    build(arguments.game, arguments.sdk, arguments.reference)
