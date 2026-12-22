"""Join exposed dry edges between WSE and the expansion, preserving existing face IDs."""
import argparse
from collections import defaultdict, deque
import json
from pathlib import Path
from tempfile import TemporaryDirectory
from zipfile import ZipFile
import xml.etree.ElementTree as ET

import numpy as np
from PIL import Image, ImageDraw
from shapely import STRtree, delaunay_triangles, make_valid, unary_union
from shapely.geometry import LineString, MultiPoint, Point, Polygon

from build_navigation_probe import (
    GAME, MODULE, ROOT, SCENE_FILES, check_install, checksum, load_sdk, require,
    signed_turns, verified_archive, verify_mesh,
)
from build_coastal_navigation import ARCHIVE as OLD_ZIP, REPORT as OLD_REPORT, SEA_LEVEL
from build_regional_navigation import (
    LAND_GROUPS, STEP, apply_sections, build_sections, components, corners, mesh_area, select_cells,
)
from survey_navigation import font, map_bounds, settlement_positions, terrain_colors


ARCHIVE = ROOT.parent / "FantasyCalradia-WorldExpansion-0.4.0-nav-test6.zip"
REPORT = ROOT / "navigation-test6-validation.json"
OUTPUT = ROOT / "experimental/navigation-test6"
ORIGINAL_WSE_FACES = 27272
MAX_LENGTH = 20.0
MIN_DRY_HEIGHT = SEA_LEVEL + 0.34
MAX_EDGE_GRADE = 0.60
MIN_ALTITUDE = 0.32
GROWTH = (
    ("Окрестности юго-западного полуострова", (64, 328, 104, 252), 2),
    ("Южные земли Асерая", (332, 416, 12, 72), 2),
    ("Южнее Аскара", (472, 752, 12, 92), 2),
    ("Юго-восточное пограничье", (760, 988, 12, 392), 2),
    ("Восточные предгорья", (816, 988, 400, 668), 5),
    ("Северо-восточные земли", (836, 988, 676, 936), 5),
    ("Северный край Брунмарка", (624, 828, 836, 936), 4),
    ("Северный край Икерслунда", (424, 616, 848, 936), 4),
)


def original_boundary(mesh):
    uses = defaultdict(list)
    for face, (_, edges) in enumerate(mesh.faces):
        for edge in edges:
            uses[edge].append(face)
    # Only real outside edges can be reused without making three faces share one edge.
    return {e: f[0] for e, f in uses.items() if len(f) == 1 and mesh.face_group[f[0]] in LAND_GROUPS}


def edge_key(a, b):
    return tuple(sorted((int(a), int(b))))


def near_expansion(mesh, old_boundary):
    newer = [e for e, face in old_boundary.items() if face >= ORIGINAL_WSE_FACES]
    new_lines = STRtree([LineString(mesh.vertices[mesh.edges[e], :2]) for e in newer])
    return {e: face for e, face in old_boundary.items() if face >= ORIGINAL_WSE_FACES or
            len(new_lines.query(LineString(mesh.vertices[mesh.edges[e], :2]),
                                predicate="dwithin", distance=MAX_LENGTH))}


class GroundSampler:
    """World-map terrain samples via the on-disk height grid."""
    def __init__(self, world):
        self.cell = world.cell
        self.heights = world.heights

    def sample(self, xy):
        scale = np.asarray(xy) / self.cell
        indices = np.floor(scale).astype(int)
        x, y = indices.T
        dx, dy = (scale - indices).T
        h = self.heights
        return ((1 - dy) * ((1 - dx) * h[y, x] + dx * h[y, x + 1])
                + dy * ((1 - dx) * h[y + 1, x] + dx * h[y + 1, x + 1]))


def physically_walkable(vertices, terrain, *, grade=MAX_EDGE_GRADE):
    xy = vertices[:, :2]
    z = vertices[:, 2]
    moves = np.roll(xy, -1, axis=0) - xy
    lengths = np.linalg.norm(moves, axis=1)
    if np.any(lengths < 0.15) or np.max(lengths) > MAX_LENGTH:
        return False
    if np.any(np.abs(np.roll(z, -1) - z) > lengths * grade):
        return False
    midpoints = (xy + np.roll(xy, -1, axis=0)) / 2
    sample_xy = np.vstack((xy, midpoints, xy.mean(axis=0)))
    ground_z = terrain.sample(sample_xy)
    # Leave the decorative continuation of the Askar river untouched.
    if ((sample_xy[:, 0] > 419) & (sample_xy[:, 0] < 471) & (sample_xy[:, 1] < 66)).any():
        return False
    expected = np.concatenate((z, (z + np.roll(z, -1)) / 2, [z.mean()]))
    lengths_to_center = np.linalg.norm(sample_xy[:-1] - sample_xy[-1], axis=1)
    return (min(ground_z) >= MIN_DRY_HEIGHT
            and np.max(np.abs(ground_z - expected)) <= 1.10
            and np.all(np.abs(ground_z[:-1] - ground_z[-1]) <= grade * lengths_to_center + 0.08))


def safe_contact(poly, ring, mesh, index, allowed_edges):
    new_pairs = {edge_key(a, b) for a, b in zip(ring, ring[1:] + ring[:1])}
    for face in index.query(poly, predicate="intersects"):
        original_poly = index.geometries[face]
        contact = poly.intersection(original_poly)
        if contact.area > 0.00001:
            return False
        existing_vertices, existing_edges = mesh.faces[face]
        possible_edges = new_pairs.intersection(allowed_edges)
        shared_lines = [
            LineString(mesh.vertices[list(pair), :2])
            for pair in possible_edges if allowed_edges[pair] in existing_edges
        ]
        if contact.length > sum(line.length for line in shared_lines) + 0.00001:
            return False
        # Incident faces must use the same vertex ID where they touch.
        vertices = set(ring).intersection(existing_vertices)
        if not shared_lines:
            if not vertices or not contact.difference(MultiPoint(
                    [tuple(mesh.vertices[v, :2]) for v in vertices]).buffer(0.00001)).is_empty:
                return False
    return True


def related_triangles(mesh, world):
    boundary = near_expansion(mesh, original_boundary(mesh))
    by_pair = {edge_key(*mesh.edges[e]): e for e in boundary}
    xy_to_vid = defaultdict(set)
    for pair in by_pair:
        for vertex in pair:
            xy_to_vid[tuple(mesh.vertices[vertex, :2])].add(vertex)
    if not xy_to_vid:
        return []
    permitted = {xy: next(iter(ids)) for xy, ids in xy_to_vid.items() if len(ids) == 1}
    index = STRtree([make_valid(Polygon(mesh.vertices[list(vs), :2])) for vs, _ in mesh.faces])
    sampler = GroundSampler(world)
    triangles = {}
    for tri in delaunay_triangles(MultiPoint(sorted(permitted))).geoms:
        coords = list(tri.exterior.coords)[:-1]
        ring = tuple(permitted[xy] for xy in coords)
        verts = mesh.vertices[list(ring)]
        if np.min(signed_turns(verts[:, :2])) < 0:
            ring = ring[::-1]
            verts = verts[::-1]
        if tri.area * 2 < MIN_ALTITUDE * max(
                np.linalg.norm(verts[(i + 1) % 3, :2] - verts[i, :2]) for i in range(3)):
            continue
        if not physically_walkable(verts, sampler) or not safe_contact(tri, ring, mesh, index, by_pair):
            continue
        triangles[ring] = tri

    edge_faces = defaultdict(list)
    for ring in triangles:
        for a, b in zip(ring, ring[1:] + ring[:1]):
            edge_faces[edge_key(a, b)].append(ring)
    unseen = set(triangles)
    patches = []
    for start in sorted(triangles):
        if start not in unseen:
            continue
        queue = deque([start])
        unseen.remove(start)
        inner = []
        touches = set()
        while queue:
            ring = queue.popleft()
            inner.append(ring)
            for a, b in zip(ring, ring[1:] + ring[:1]):
                pair = edge_key(a, b)
                if pair in by_pair:
                    touches.add(by_pair[pair])
                for other in edge_faces[pair]:
                    if other in unseen:
                        unseen.remove(other)
                        queue.append(other)
        stock = {e for e in touches if boundary[e] < ORIGINAL_WSE_FACES}
        extra = touches - stock
        if extra and len(touches) >= 2:
            patches.append((sorted(inner), sorted(touches), len(stock), len(extra)))
    return patches


def append_patches(mesh, patches):
    old_boundary = original_boundary(mesh)
    edge_index = {edge_key(*edge): i for i, edge in enumerate(mesh.edges)}
    old_edge_count = len(mesh.edges)
    edge_owners = defaultdict(list)
    for face, (_, edges) in enumerate(mesh.faces):
        for edge in edges:
            edge_owners[edge].append(face)
    added_edges = []
    seam_polygons = []
    records = []
    for triangles, contacts, stock_contacts, added_contacts in patches:
        template = old_boundary[contacts[0]]
        first = len(mesh.faces)
        polys = []
        for ring in triangles:
            ring_edges = []
            for a, b in zip(ring, ring[1:] + ring[:1]):
                key = edge_key(a, b)
                if key not in edge_index:
                    edge_index[key] = old_edge_count + len(added_edges)
                    added_edges.append(key)
                e = edge_index[key]
                edge_owners[e].append(len(mesh.faces))
                require(len(edge_owners[e]) <= 2, "Seam produces an edge with more than two faces")
                ring_edges.append(e)
            mesh.faces.append((ring, tuple(ring_edges)))
            for attribute in ("face_kind", "face_zero", "face_group", "face_flags", "face_value", "face_end"):
                values = getattr(mesh, attribute)
                values.append(values[template])
            polys.append(Polygon(mesh.vertices[list(ring), :2]))
        point = max(polys, key=lambda p: p.area).centroid
        records.append({
            "area": sum(p.area for p in polys), "faces": len(triangles),
            "first_face": first, "stock_contacts": stock_contacts, "previous_expansion_contacts": added_contacts,
            "contact_edges": contacts, "test_xy": [point.x, point.y],
        })
        seam_polygons.extend(polys)
    if added_edges:
        mesh.edges = np.vstack((mesh.edges, np.asarray(added_edges, dtype="<i4")))
        mesh.edge_extra = np.vstack((mesh.edge_extra, np.tile([-1, -1, -1, 0], (len(added_edges), 1))))
    return records, seam_polygons


def append_seams(mesh, world):
    return append_patches(mesh, related_triangles(mesh, world))


def safe_cell_contact(ring, polygon, mesh, index, boundary, uses):
    touching = set()
    xy = set(ring)
    sides = {frozenset((a, b)) for a, b in zip(ring, ring[1:] + ring[:1])}
    for i in index.query(polygon, predicate="intersects"):
        contact = polygon.intersection(index.geometries[i])
        if contact.area > 0.00001:
            return None
        vertex_ids, edge_ids = mesh.faces[i]
        permitted = []
        for vertex in vertex_ids:
            point = tuple(mesh.vertices[vertex, :2])
            if point in xy:
                if len(uses[point]) != 1:
                    return None
                permitted.append(Point(point))
        for edge in edge_ids:
            points = [tuple(mesh.vertices[v, :2]) for v in mesh.edges[edge]]
            if edge in boundary and frozenset(points) in sides:
                permitted.append(LineString(points))
                touching.add(edge)
        if not permitted or not contact.difference(unary_union(permitted).buffer(0.00001)).is_empty:
            return None
    return touching


def grow_along_full_edges(mesh, world, resample):
    boundary = original_boundary(mesh)
    uses = defaultdict(set)
    for i, xy in enumerate(mesh.vertices[:, :2]):
        uses[tuple(xy)].add(i)
    vertex_ids = {xy: next(iter(ids)) for xy, ids in uses.items() if len(ids) == 1}
    index = STRtree([make_valid(Polygon(mesh.vertices[list(v), :2])) for v, _ in mesh.faces])
    sampler = GroundSampler(world)
    first_vertex = len(mesh.vertices)
    new_vertices = []

    def vertex(xy):
        if xy not in vertex_ids:
            vertex_ids[xy] = first_vertex + len(new_vertices)
            new_vertices.append((*xy, float(sampler.sample([xy])[0])))
        return vertex_ids[xy]

    additions, names = [], []
    for name, bounds, _ in GROWTH:
        potential = select_cells(bounds, world, index, resample, MIN_DRY_HEIGHT, terrain_only=True)
        valid = {}
        for xy in potential:
            ring = corners(xy)
            contacts = safe_cell_contact(ring, Polygon(ring), mesh, index, boundary, uses)
            if contacts is not None:
                valid[xy] = contacts
        for component in components(valid):
            contacts = set().union(*(valid[xy] for xy in component))
            if not contacts or not any(boundary[e] >= ORIGINAL_WSE_FACES for e in contacts):
                continue
            triangles = []
            for cell in sorted(component):
                a, b, c, d = (vertex(xy) for xy in corners(cell))
                triangles.extend(((a, b, c), (a, c, d)))
            stock = sum(boundary[e] < ORIGINAL_WSE_FACES for e in contacts)
            additions.append((triangles, sorted(contacts), stock, len(contacts) - stock))
            names.append(name)
    if not new_vertices:
        return [], []
    mesh.vertices = np.vstack((mesh.vertices, np.asarray(new_vertices, dtype="<f4")))
    reports, polygons = append_patches(mesh, additions)
    for name, report in zip(names, reports):
        report["region"] = name
        report["additional_area"] = report["area"]
    return reports, polygons


def verify_added_edges(mesh, baseline_face_count):
    edges = defaultdict(list)
    for face, (ring, edge_ids) in enumerate(mesh.faces):
        for a, b, edge in zip(ring, ring[1:] + ring[:1], edge_ids):
            if face >= baseline_face_count:
                require(edge_key(*mesh.edges[edge]) == edge_key(a, b), "Invalid edge endpoint")
            edges[edge].append((face, a, b))
    for uses in edges.values():
        if not any(face >= baseline_face_count for face, _, _ in uses):
            continue
        require(len(uses) <= 2, "Non-manifold added edge")
        if len(uses) == 2:
            (_, a, b), (_, c, d) = uses
            require((a, b) == (d, c), "Two faces use the same direction at a seam")


def draw_map(terrain, resample, sections, growth_polygons, seams, anchors):
    size = 768
    scale = terrain.size[0] / size
    samples = resample(terrain.heights, scale / 2 / terrain.cell,
                       (terrain.size[0] - scale / 2) / terrain.cell,
                       scale / 2 / terrain.cell,
                       (terrain.size[1] - scale / 2) / terrain.cell, size, size)
    tiles = terrain_colors(samples, terrain.terrain_types(size))
    canvas = Image.new("RGB", (812, 877), "#19212b")
    canvas.paste(Image.fromarray(tiles[::-1]), (22, 54))
    draw = ImageDraw.Draw(canvas)
    def point(x, y):
        return round(22 + x / scale), round(54 + size - y / scale)
    for poly in growth_polygons:
        draw.polygon([point(x, y) for x, y in poly.exterior.coords], fill="#f4d27a")
    for patch in sections:
        _, _, cells, _, _, _, poly = patch
        draw.polygon([point(x, y) for x, y in poly.exterior.coords], fill="#f4d27a")
        for x, y in cells:
            draw.rectangle((point(x, y + STEP), point(x + STEP, y)), fill="#f4d27a")
    for poly in seams:
        draw.polygon([point(x, y) for x, y in poly.exterior.coords], fill="#f48169")
    for i, anchor in enumerate(anchors, 1):
        x, y = point(*anchor["test_xy"])
        draw.ellipse((x - 8, y - 8, x + 8, y + 8), fill="#241e26", outline="#ffffff")
        draw.text((x, y - 1), str(i), fill="white", font=font(12), anchor="mm")
    draw.text((22, 14), "World Expansion — стыки и новые земли", fill="#f4f0e7", font=font(23))
    draw.text((22, 834), "Коралловый — закрытый разрыв. Жёлтый — новый участок.", fill="#f4f0e7", font=font(16))
    canvas.save(ROOT / "navigation-test6-map.png")


def test_points(seams):
    sites = [(n, x, y) for n, x, y in settlement_positions() if "Hideout" not in n]
    anchors = []
    # Keep representative seams apart on the overview and include the old/new frontier.
    for region in sorted(seams, key=lambda r: (not r["stock_contacts"], -r["area"])):
        x, y = region["test_xy"]
        if any(np.hypot(x - r["test_xy"][0], y - r["test_xy"][1]) < 70 for r in anchors):
            continue
        name, sx, sy = min(sites, key=lambda s: np.hypot(x - s[1], y - s[2]))
        anchors.append({**region, "nearest_settlement": name, "settlement_xy": [sx, sy]})
        if len(anchors) == 6:
            break
    return anchors


def load_baseline(destination, baseline):
    require(checksum(OLD_ZIP.read_bytes()) == baseline["archive_sha256"], "NAV TEST 5 archive changed")
    with ZipFile(OLD_ZIP) as z:
        prefix = f"Modules/{MODULE}/"
        for name in SCENE_FILES:
            path = prefix + "SceneObj/Main_map/" + name
            data = z.read(path)
            require(checksum(data) == baseline["files_sha256"][path], f"Mismatch in baseline file {name}")
            (destination / name).write_bytes(data)
        return ET.fromstring(z.read(prefix + "SubModule.xml"))


def build(game, sdk):
    NavMesh, WorldMap = load_sdk(sdk)
    from worldmap import resample

    wse, deployed = check_install(game)
    baseline = json.loads(OLD_REPORT.read_text(encoding="utf-8"))
    with TemporaryDirectory(prefix="fcw-nav-test6-", dir=ROOT) as work:
        tmp = Path(work)
        scene = tmp / "baseline"
        scene.mkdir()
        manifest = load_baseline(scene, baseline)
        for name in SCENE_FILES:
            if name != "navmesh.bin":
                require((scene / name).read_bytes() == (deployed / name).read_bytes(), f"WSE source changed: {name}")
        base = NavMesh(scene / "navmesh.bin")
        mesh = NavMesh(scene / "navmesh.bin")
        terrain = WorldMap(str(scene))
        gap_reports, polygons = append_seams(mesh, terrain)
        require(gap_reports, "No verified gap between dry navigation faces")
        on_edges, growth_polygons = grow_along_full_edges(mesh, terrain, resample)
        sections, rejected = build_sections(mesh, terrain, resample, map_bounds(scene),
                                           sectors=GROWTH, min_height=MIN_DRY_HEIGHT)
        growth = on_edges + (apply_sections(mesh, sections, terrain) if sections else [])
        next_gaps, next_polys = append_seams(mesh, terrain)
        gap_reports.extend(next_gaps)
        polygons.extend(next_polys)
        verify_mesh(base, mesh)
        old = mesh_area(base, range(len(base.faces)))
        added = mesh_area(mesh, range(len(base.faces), len(mesh.faces)))
        require(old.intersection(added).area < 0.0001, "Repair overlaps an existing polygon")
        require(abs(added.area - sum(r["area"] for r in gap_reports)
                    - sum(r["additional_area"] for r in growth)) < 1, "New faces overlap or are missing")
        mesh_path = tmp / "navmesh.bin"
        mesh.save(mesh_path)
        replay = NavMesh(mesh_path)
        require(mesh.payload() == replay.payload(), "Could not re-read the repaired navigation mesh")
        verify_mesh(base, replay)
        verify_added_edges(replay, len(base.faces))
        manifest.find("Name").set("value", "Fantasy Calradia - World Expansion NAV TEST 6")
        manifest.find("Version").set("value", "v0.4.0")
        prefix = f"Modules/{MODULE}/"
        files = {prefix + "SubModule.xml": ET.tostring(manifest, encoding="utf-8", xml_declaration=True)}
        for name in SCENE_FILES:
            files[prefix + "SceneObj/Main_map/" + name] = (
                mesh_path.read_bytes() if name == "navmesh.bin" else (scene / name).read_bytes())
        cache_hashes = {
            kind: checksum((wse / f"ModuleData/DistanceCaches/settlements_distance_cache_{kind}.bin").read_bytes())
            for kind in baseline["distance_cache_sha256_preserved"]
        }
        require(cache_hashes == baseline["distance_cache_sha256_preserved"], "Installed WSE caches changed")
        anchors = test_points(gap_reports)
        archive = tmp / ARCHIVE.name
        verified_archive(archive, files)
        draw_map(terrain, resample, sections, growth_polygons, polygons, anchors)
        for name, body in files.items():
            local = OUTPUT / name
            local.parent.mkdir(parents=True, exist_ok=True)
            local.write_bytes(body)
        archive.replace(ARCHIVE)

    report = {
        "archive": ARCHIVE.name,
        "archive_sha256": checksum(ARCHIVE.read_bytes()),
        "base_zip_sha256": baseline["archive_sha256"],
        "files_sha256": {name: checksum(body) for name, body in files.items()},
        "closed_gaps": gap_reports,
        "gaps_touching_wse_and_new_land": sum(r["stock_contacts"] > 0 for r in gap_reports),
        "additional_playable_area": round(added.area, 2),
        "total_dry_polygon_area": round(baseline["coverage"]["expanded_land_area"] + added.area, 2),
        "added_faces": len(mesh.faces) - len(base.faces),
        "new_regions": growth,
        "still_unattached_cells": dict(rejected),
        "test_waypoints": anchors,
        "old_distance_caches_used_for_manual_movement_test": cache_hashes,
        "settlements_added": 0,
        "game_test": "pending",
    }
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    ARCHIVE.with_suffix(".zip.sha256").write_text(f"{report['archive_sha256']}  {ARCHIVE.name}\n", encoding="ascii")
    print(f"Test 6: {len(gap_reports)} gap patches, {len(growth)} growth patches, {round(added.area, 2)} new square units")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--sdk", type=Path, required=True)
    parser.add_argument("--game", type=Path, default=GAME)
    args = parser.parse_args()
    build(args.game, args.sdk)
