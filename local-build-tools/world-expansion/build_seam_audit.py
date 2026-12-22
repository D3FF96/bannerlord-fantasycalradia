"""Audit all World Expansion land polygons and close verified remaining seams."""
import argparse
from collections import defaultdict, deque
import heapq
import json
from math import dist
from pathlib import Path
from tempfile import TemporaryDirectory

from shapely import STRtree, make_valid, unary_union
from shapely.geometry import Point, Polygon

from build_navigation_probe import GAME, ROOT, check_install, load_sdk, require, verify_mesh
from build_regional_navigation import LAND_GROUPS
from build_coastal_navigation import largest_sea_component
from build_seam_navigation import append_seams, related_triangles, verify_added_edges
from build_western_navigation import ARCHIVE as BASE, REPORT as BASE_REPORT, baseline_scene, map_preview, package
from survey_navigation import map_bounds


ARCHIVE = ROOT.parent / "FantasyCalradia-WorldExpansion-0.6.0-nav-test8.zip"
REPORT = ROOT / "navigation-test8-validation.json"


def connected_land(mesh):
    """Every component is tracked from stock land and from verified coastal faces."""
    land = {i for i, kind in enumerate(mesh.face_group) if kind in LAND_GROUPS}
    sea = largest_sea_component(mesh)
    by_edge = defaultdict(list)
    for i, (_, edges) in enumerate(mesh.faces):
        if i in land or i in sea:
            for edge in edges:
                by_edge[edge].append(i)
    unseen = set(land)
    for seed in sorted(land):
        if seed not in unseen:
            continue
        found, transitions = {seed}, set()
        queue = deque([seed])
        unseen.remove(seed)
        while queue:
            for edge in mesh.faces[queue.popleft()][1]:
                for target in by_edge[edge]:
                    if target in unseen:
                        unseen.remove(target)
                        found.add(target)
                        queue.append(target)
                    if target in sea:
                        transitions.add(edge)
        yield found, transitions


def approach_paths(mesh, mainland, stock_count):
    by_edge = defaultdict(list)
    centers = {}
    for i in mainland:
        ring, edges = mesh.faces[i]
        centers[i] = tuple(map(float, mesh.vertices[list(ring), :2].mean(axis=0)))
        for edge in edges:
            by_edge[edge].append(i)
    distances = {i: 0.0 for i in mainland if i < stock_count}
    queue = [(0.0, i) for i in distances]
    heapq.heapify(queue)
    first_crossing = {}
    while queue:
        cost, face = heapq.heappop(queue)
        if cost != distances[face]:
            continue
        for edge in mesh.faces[face][1]:
            for target in by_edge[edge]:
                if target == face:
                    continue
                step = cost + dist(centers[face], centers[target])
                if step >= distances.get(target, float("inf")):
                    continue
                distances[target] = step
                first_crossing[target] = first_crossing[face] if face >= stock_count else (face, edge)
                heapq.heappush(queue, (step, target))
    return first_crossing, centers


def sample_routes(index, mesh, mainland, stock_count):
    reports = []
    for version, keys in ((4, ("regions",)), (5, ("mainland_regions", "coastal_regions")), (6, ("test_waypoints",))):
        report = json.loads((ROOT / f"navigation-test{version}-validation.json").read_text(encoding="utf-8"))
        for key in keys:
            reports.extend((part.get("region", part.get("nearest_settlement", "")), part["test_xy"])
                           for part in report[key])
    report = json.loads(BASE_REPORT.read_text(encoding="utf-8"))
    for name in report["regions"]:
        patch = max((p for p in report["patches"] if p["region"] == name), key=lambda p: p["area"])
        reports.append((name, report["peninsula_test_xy"] if "полуостров" in name else patch["test_xy"]))
    reports.insert(0, ("Южнее Аскара", (475.0, 56.0)))
    approaches, centers = approach_paths(mesh, mainland, stock_count)
    results = []
    for name, (x, y) in reports:
        xy = [round(x, 2), round(y, 2)]
        hits = [int(i) for i in index.query(Point(x, y), predicate="intersects")
                if mesh.face_group[i] in LAND_GROUPS]
        require(hits, f"Historical waypoint now has no land face: {name} {xy}")
        face = min(hits, key=lambda i: (i < stock_count, i))
        result = {"region": name, "xy": xy, "face": face,
                  "route": "mainland" if face in mainland else "sea approach"}
        if face in approaches:
            start, edge = approaches[face]
            crossing = mesh.vertices[mesh.edges[edge], :2].mean(axis=0)
            result.update({"start_wse_xy": [round(v, 2) for v in centers[start]],
                           "transition_xy": [round(float(v), 2) for v in crossing], "transition_edge": edge})
        results.append(result)
    return results


def audit(mesh, stock_face_count):
    verify_added_edges(mesh, stock_face_count)
    polygons = [make_valid(Polygon(mesh.vertices[list(v), :2])) for v, _ in mesh.faces]
    changed = polygons[stock_face_count:]
    total = unary_union(changed)
    require(abs(sum(p.area for p in changed) - total.area) < 0.001, "Expansion faces overlap")
    stock = STRtree(polygons[:stock_face_count])
    left, right = stock.query(changed, predicate="intersects")
    require(all(changed[i].intersection(stock.geometries[j]).area < 0.00001 for i, j in zip(left, right)),
            "An expansion face overlaps WSE")
    components = sorted(connected_land(mesh), key=lambda value: -len(value[0]))
    mainland = components[0][0]
    reach = []
    for faces, transitions in components:
        additions = sorted(i for i in faces if i >= stock_face_count)
        if not additions:
            continue
        record = {"added_faces": len(additions), "wse_faces": len(faces) - len(additions),
                  "sea_transition_edges": len(transitions), "first_added_face": additions[0]}
        require(faces == mainland or transitions, f"Expansion has an isolated land component: {record}")
        reach.append(record)
    return {"added_faces_audited": len(changed), "reachability": reach,
            "test_routes": sample_routes(STRtree(polygons), mesh, mainland, stock_face_count)}


def route_sheet(details):
    def pair(values):
        return " / ".join(f"{n:.2f}" for n in values)

    rows = [
        "# Проверка проходов World Expansion",
        "",
        "В новой Sandbox телепортируйся в точку старой суши и пройди через стык обычными кликами. "
        "Затем вернись тем же путём. Точки X/Y приведены в координатах карты.",
        "",
        "Список покрывает все районы из отчётов NAV TEST 3–7. На маршрутах проверена связность в файлах карты. "
        "Игровой результат можно отмечать в правой колонке.",
        "",
        "| Район | Старая суша | Переход | Контрольная точка | В игре |",
        "|---|---|---|---|---|",
    ]
    for row in details["test_routes"]:
        rows.append(f"| {row['region']} | {pair(row.get('start_wse_xy', []))} | "
                    f"{pair(row.get('transition_xy', []))} | {pair(row['xy'])} | |")
    (ROOT / "NAVIGATION-ROUTES-RU.md").write_text("\n".join(rows) + "\n", encoding="utf-8")


def build(game, sdk):
    NavMesh, WorldMap = load_sdk(sdk)
    _, source = check_install(game)
    stock = NavMesh(source / "navmesh.bin")
    with TemporaryDirectory(prefix="fcw-test8-", dir=ROOT) as temp:
        scene = Path(temp) / "base"
        scene.mkdir()
        manifest, previous = baseline_scene(scene, BASE, BASE_REPORT)
        world = WorldMap(str(scene))
        baseline = NavMesh(scene / "navmesh.bin")
        mesh = NavMesh(scene / "navmesh.bin")
        patches, added = [], []
        for _ in range(5):
            step, geometry = append_seams(mesh, world)
            if not step:
                break
            patches.extend(step)
            added.extend(geometry)
            print(f"New closed seams: {len(step)}", flush=True)
        remaining = related_triangles(mesh, world)
        require(not remaining, "Further safe seam candidates remain after the pass limit")
        verify_mesh(baseline, mesh)
        details = audit(mesh, len(stock.faces))
        before = len(baseline.faces)
        mesh.save(scene / "navmesh.bin")
        require(NavMesh(scene / "navmesh.bin").payload() == mesh.payload(), "Mesh round-trip failed")
        lo, hi = map_bounds(scene)
        map_preview(world, added, (*lo, *hi), ROOT / "navigation-test8-seam-map.png",
                    "World Expansion — проверка стыков")
        report = {**details, "baseline_zip_sha256": previous["archive_sha256"], "newly_closed_seams": len(patches),
                  "newly_added_faces": len(mesh.faces) - before, "repair_area": round(sum(p.area for p in added), 2),
                  "remaining_candidates_at_current_thresholds": len(remaining), "repairs": patches,
                  "game_test": "pending"}
        package(ARCHIVE, scene, manifest, "v0.6.0", "NAV TEST 8", report)
        REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        route_sheet(details)
        print(f"{ARCHIVE.name}: {len(patches)} repairs, {len(report['test_routes'])} route samples")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--sdk", type=Path, required=True)
    parser.add_argument("--game", type=Path, default=GAME)
    args = parser.parse_args()
    build(args.game, args.sdk)
