"""Extend the connected Bannerlord land mesh, including the western Aserai peninsula."""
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
from shapely.geometry import LineString, MultiPoint, Polygon, box

from build_navigation_probe import (
    GAME, MODULE, ROOT, SCENE_FILES, check_install, checksum, load_sdk, require,
    signed_turns, verified_archive, verify_mesh,
)
from build_regional_navigation import LAND_GROUPS, mesh_area
from build_seam_navigation import (
    ARCHIVE as PREVIOUS_ARCHIVE, REPORT as PREVIOUS_REPORT, GroundSampler, MIN_DRY_HEIGHT,
    append_patches, edge_key, original_boundary, physically_walkable, safe_contact, verify_added_edges,
)
from survey_navigation import font, map_bounds, settlement_positions, terrain_colors


ARCHIVE = ROOT.parent / "FantasyCalradia-WorldExpansion-0.5.0-nav-test7.zip"
REPORT = ROOT / "navigation-test7-validation.json"
REGIONS = (
    ("Западный полуостров Асерая", (54, 72, 330, 238), 2),
    ("Южная граница Асерая", (280, 8, 988, 71), 4),
    ("Восточная окраина", (808, 72, 992, 824), 4),
    ("Северная граница", (346, 824, 992, 936), 4),
    ("Северо-западный остров", (102, 696, 268, 853), 3),
)


def connected_triangles(triangles, anchors):
    by_edge = defaultdict(list)
    for ring in triangles:
        for a, b in zip(ring, ring[1:] + ring[:1]):
            by_edge[edge_key(a, b)].append(ring)
    unseen = set(triangles)
    for ring in triangles:
        if ring not in unseen:
            continue
        unseen.remove(ring)
        queue = deque([ring])
        found, contacts = [], set()
        while queue:
            face = queue.popleft()
            found.append(face)
            for a, b in zip(face, face[1:] + face[:1]):
                pair = edge_key(a, b)
                if pair in anchors:
                    contacts.add(anchors[pair])
                for other in by_edge[pair]:
                    if other in unseen:
                        unseen.remove(other)
                        queue.append(other)
        yield found, contacts


def extend_region(mesh, terrain, name, bounds, interval, grade=0.60):
    region = box(*bounds)
    boundary = original_boundary(mesh)
    mesh_index = STRtree([make_valid(Polygon(mesh.vertices[list(ring), :2])) for ring, _ in mesh.faces])
    edges = {edge_key(*mesh.edges[e]): e for e in boundary
             if region.covers(LineString(mesh.vertices[mesh.edges[e], :2]))}
    use = defaultdict(set)
    for i, vertex in enumerate(mesh.vertices):
        use[tuple(vertex[:2])].add(i)
    existing = {xy: next(iter(ids)) for xy, ids in use.items() if len(ids) == 1}
    seeds = {tuple(mesh.vertices[v, :2]) for pair in edges for v in pair}
    seeds.intersection_update(existing)
    left, bottom, right, top = bounds
    xs = np.arange(left, right + 1, interval)
    ys = np.arange(bottom, top + 1, interval)
    grid = np.stack(np.meshgrid(xs, ys), axis=-1).reshape(-1, 2)
    sampler = GroundSampler(terrain)
    ground = sampler.sample(grid)
    candidates = MultiPoint(grid[ground >= MIN_DRY_HEIGHT])
    points = list(candidates.geoms)
    blocked, _ = mesh_index.query(points, predicate="intersects")
    occupied = set(blocked)
    open_points = [p for i, p in enumerate(points) if i not in occupied]
    if not open_points or not edges:
        return [], [], 0.0
    # Prevent a point close to the middle of a boundary edge from splitting its connection.
    edge_lines = STRtree([LineString(mesh.vertices[list(pair), :2]) for pair in edges])
    too_close, _ = edge_lines.query(open_points, predicate="dwithin", distance=interval * 0.23)
    excluded = set(too_close)
    grid_xy = [tuple(point.coords[0]) for i, point in enumerate(open_points) if i not in excluded]
    id_by_xy = {xy: existing[xy] for xy in seeds}
    start_vertex = len(mesh.vertices)
    id_by_xy.update({xy: start_vertex + i for i, xy in enumerate(grid_xy)})
    new_vertices = np.column_stack((grid_xy, sampler.sample(grid_xy))).astype("<f4") if grid_xy else np.empty((0, 3))
    vertices = np.vstack((mesh.vertices, new_vertices))
    eligible = {}
    for tri in delaunay_triangles(MultiPoint(sorted(id_by_xy))).geoms:
        ring = tuple(id_by_xy[xy] for xy in list(tri.exterior.coords)[:-1])
        xyz = vertices[list(ring)]
        if signed_turns(xyz[:, :2])[0] < 0:
            ring = ring[::-1]
            xyz = xyz[::-1]
        if tri.area < 0.15 or not physically_walkable(xyz, sampler, grade=grade):
            continue
        # Sample every unit along the edges so fine gullies are excluded as well.
        edge_samples = np.vstack([np.linspace(a, b, max(2, int(np.linalg.norm(a[:2] - b[:2])) + 1))
                                  for a, b in zip(xyz, np.roll(xyz, -1, axis=0))])
        sampled = sampler.sample(edge_samples[:, :2])
        if sampled.min() < MIN_DRY_HEIGHT or np.max(np.abs(sampled - edge_samples[:, 2])) > 1.1:
            continue
        if safe_contact(tri, ring, mesh, mesh_index, edges):
            eligible[ring] = tri
    patches, rejected = [], 0.0
    for rings, contacts in connected_triangles(eligible, edges):
        if contacts and sum(eligible[ring].area for ring in rings) >= 8:
            patches.append((rings, sorted(contacts), len(contacts), 0))
        else:
            rejected += sum(eligible[ring].area for ring in rings)
    used_new = sorted({v for rings, *_ in patches for ring in rings for v in ring if v >= start_vertex})
    if used_new:
        aliases = {v: start_vertex + i for i, v in enumerate(used_new)}
        patches = [([tuple(aliases.get(v, v) for v in ring) for ring in rings], *args)
                   for rings, *args in patches]
        mesh.vertices = np.vstack((mesh.vertices, vertices[used_new]))
    reports, polygons = append_patches(mesh, patches)
    for record in reports:
        record["region"] = name
        record["existing_contacts"] = record.pop("stock_contacts")
        del record["previous_expansion_contacts"]
    return reports, polygons, rejected


def map_preview(terrain, new_faces, bounds, filename, title, reference_points=()):
    from worldmap import resample

    left, bottom, right, top = bounds
    scale = min(900 / (right - left), 760 / (top - bottom))
    width, height = round(scale * (right - left)), round(scale * (top - bottom))
    heights = resample(terrain.heights, left / terrain.cell, right / terrain.cell,
                       top / terrain.cell, bottom / terrain.cell, width, height)
    types = terrain.terrain_types(1560)
    cols = np.minimum(1559, (np.linspace(left, right, width) / terrain.size[0] * 1560).astype(int))
    rows = np.minimum(1559, (np.linspace(top, bottom, height) / terrain.size[1] * 1560).astype(int))
    colors = terrain_colors(heights, types[np.ix_(rows, cols)])
    image = Image.new("RGB", (width + 40, height + 90), "#19212b")
    image.paste(Image.fromarray(colors), (20, 54))
    draw = ImageDraw.Draw(image, "RGBA")
    draw.text((20, 14), title, font=font(21), fill="#f4f0e7")

    def point(x, y):
        return (20 + (x - left) * scale, 54 + (top - y) * scale)

    for polygon in new_faces:
        draw.polygon([point(x, y) for x, y in polygon.exterior.coords], fill=(239, 185, 84, 211))
    for name, x, y in reference_points:
        sx, sy = point(x, y)
        draw.ellipse((sx - 4, sy - 4, sx + 4, sy + 4), fill="#fffaf0", outline="#28313c")
        draw.text((sx + 6, sy - 9), name, font=font(14), fill="#ffffff", stroke_fill="#202224", stroke_width=1)
    draw.text((20, height + 62), "Жёлтым показана добавленная сухопутная сетка.", font=font(15), fill="#cbd1d8")
    image.save(filename)


def baseline_scene(scene, archive, report):
    expected = json.loads(report.read_text(encoding="utf-8"))
    require(checksum(archive.read_bytes()) == expected["archive_sha256"], "Baseline archive checksum mismatch")
    prefix = f"Modules/{MODULE}/"
    with ZipFile(archive) as source:
        for name in SCENE_FILES:
            path = prefix + "SceneObj/Main_map/" + name
            body = source.read(path)
            require(checksum(body) == expected["files_sha256"][path], f"Incorrect baseline {name}")
            (scene / name).write_bytes(body)
        manifest = ET.fromstring(source.read(prefix + "SubModule.xml"))
    return manifest, expected


def package(archive, scene, manifest, version, name, report, extras=None):
    prefix = f"Modules/{MODULE}/"
    manifest.find("Name").set("value", f"Fantasy Calradia - World Expansion {name}")
    manifest.find("Version").set("value", version)
    files = {prefix + "SubModule.xml": ET.tostring(manifest, encoding="utf-8", xml_declaration=True)}
    files.update({prefix + "SceneObj/Main_map/" + filename: (scene / filename).read_bytes()
                  for filename in SCENE_FILES})
    if extras:
        files.update({prefix + filename: data for filename, data in extras.items()})
    temporary = scene.parent / archive.name
    verified_archive(temporary, files)
    temporary.replace(archive)
    report["archive"] = archive.name
    report["archive_sha256"] = checksum(archive.read_bytes())
    report["files_sha256"] = {path: checksum(data) for path, data in files.items()}
    archive.with_suffix(".zip.sha256").write_text(f"{report['archive_sha256']}  {archive.name}\n", encoding="ascii")


def build(game, sdk):
    NavMesh, WorldMap = load_sdk(sdk)
    check_install(game)
    with TemporaryDirectory(prefix="fcw-test7-", dir=ROOT) as work:
        scene = Path(work) / "baseline"
        scene.mkdir()
        manifest, previous = baseline_scene(scene, PREVIOUS_ARCHIVE, PREVIOUS_REPORT)
        terrain = WorldMap(str(scene))
        original = NavMesh(scene / "navmesh.bin")
        mesh = NavMesh(scene / "navmesh.bin")
        records, added, rejected = [], [], {}
        for name, bounds, interval in REGIONS:
            grade = 0.88 if name == REGIONS[0][0] else 0.60
            patches, polygons, disconnected = extend_region(mesh, terrain, name, bounds, interval, grade)
            records.extend(patches)
            added.extend(polygons)
            rejected[name] = round(disconnected, 2)
            print(name, len(patches), round(sum(p.area for p in polygons), 2), flush=True)
        verify_mesh(original, mesh)
        union = unary_union(added)
        require(abs(union.area - sum(p.area for p in added)) < 0.0001, "New land faces overlap")
        require(mesh_area(original, range(len(original.faces))).intersection(union).area < 0.0001,
                "New faces cover earlier navigation")
        verify_added_edges(mesh, len(original.faces))
        mesh.save(scene / "navmesh.bin")
        reloaded = NavMesh(scene / "navmesh.bin")
        require(mesh.payload() == reloaded.payload(), "Navigation output did not round trip")
        require(all(g in LAND_GROUPS for g in mesh.face_group[len(original.faces):]), "New faces are not walkable")
        sections = {}
        for name, *_ in REGIONS:
            parts = [p for p in records if p["region"] == name]
            if parts:
                sections[name] = {"area": round(sum(p["area"] for p in parts), 2), "patches": len(parts)}
        require(REGIONS[0][0] in sections, "No safe attachment to the peninsula")
        peninsula = [p for p in records if p["region"] == REGIONS[0][0]]
        western = min((p for p in added if p.centroid.x < 110 and 75 < p.centroid.y < 175),
                      key=lambda p: p.centroid.distance(box(90, 117, 96, 124)), default=None)
        require(western is not None, "The western half of the peninsula would still remain inaccessible")
        west_xy = tuple(round(v, 2) for v in western.centroid.coords[0])
        reference = [(name, x, y) for name, x, y in settlement_positions() if name in {"Tubilis", "Tubilis Castle"}]
        map_preview(terrain, [p for p in added if p.centroid.x < 365 and p.centroid.y < 265], (50, 68, 370, 259),
                    ROOT / "navigation-test7-peninsula.png", "Западный полуостров Асерая",
                    [("1", *west_xy), ("2", 222, 230), *reference])
        (lo, hi) = map_bounds(scene)
        map_preview(terrain, added, (*lo, *hi), ROOT / "navigation-test7-map.png", "World Expansion — NAV TEST 7")
        report = {
            "base_zip_sha256": previous["archive_sha256"], "new_area": round(union.area, 2),
            "added_faces": len(mesh.faces) - len(original.faces), "regions": sections, "patches": records,
            "disconnected_candidate_area": rejected, "peninsula_test_xy": west_xy, "previous_landing_xy": [222, 230],
            "peninsula_contacts": sum(p["existing_contacts"] for p in peninsula),
            "distance_caches": "existing WSE for movement test", "game_test": "pending",
        }
        package(ARCHIVE, scene, manifest, "v0.5.0", "NAV TEST 7", report)
        REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        print(f"{ARCHIVE.name}: {union.area:.2f} square units, {report['added_faces']} new faces")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--sdk", type=Path, required=True)
    parser.add_argument("--game", type=Path, default=GAME)
    args = parser.parse_args()
    build(args.game, args.sdk)
