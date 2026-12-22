"""Shape the two Vlandian islands, add local flora, and survey settlement sites."""
import argparse
from collections import Counter
import json
from pathlib import Path
from tempfile import TemporaryDirectory

import numpy as np
from PIL import Image, ImageDraw
from shapely import STRtree, contains_xy, unary_union
from shapely.geometry import Point

from build_coastal_navigation import COASTAL_SEA, SEA_LEVEL, largest_sea_component
from build_navigation_probe import GAME, ROOT, check_install, load_sdk, require
from build_seam_audit import ARCHIVE as BASE, REPORT as BASE_REPORT
from build_seam_navigation import GroundSampler
from build_vlandian_islands import (
    ARCHIVE as PREVIOUS, REPORT as PREVIOUS_REPORT, CENTRES, ISLANDS, WINDOW, land_contours,
    nearby_face_cut, packed_heightmaps, rebuild_sea, rewrite_terrain, verify_route_mesh,
)
from build_western_navigation import baseline_scene, package
from survey_navigation import font


VERSION = "0.6.1"
ARCHIVE = ROOT.parent / f"FantasyCalradia-WorldExpansion-{VERSION}-islands-landscape.zip"
REPORT = ROOT / "vlandian-landscape-validation.json"
PREVIEW = ROOT / "vlandian-landscape-map.png"
BEECH = "worldmap_tree_beech_01"
ACACIA = "worldmap_tree_acacia_01"
REFERENCE = (
    ("Западные островки", (125, 287, 183, 383)),
    ("Побережье между Лагравом и Карасом", (233, 353, 310, 408)),
    ("Западные мысы Вландии", (192, 433, 269, 482)),
)
SITE_GUIDES = (
    ("town_FC_VI_01", "Рошавен", (163, 358), "port town", 0, 6.5),
    ("village_FC_VI_01", "Деревня западной долины", (135, 347), "village", 0, 5.5),
    ("village_FC_VI_02", "Деревня северного склона", (167, 374), "village", 0, 5.0),
    ("town_FC_VI_02", "Брисаль", (148, 319), "port town", 1, 5.8),
    ("village_FC_VI_03", "Деревня южной косы", (142, 297), "village", 1, 4.8),
)
GROVES = (
    (127, 348, 7, 0.64), (147, 347, 5, 0.47), (149, 363, 8, 0.58),
    (163, 371, 5.5, 0.55), (175, 381, 6, 0.65), (179, 361, 4, 0.34),
    (140, 315, 5.8, 0.52), (149, 307, 6, 0.46), (150, 289, 5, 0.33),
)


def mound(u, v, cx, cy, sx, sy):
    return np.exp(-((u - cx) / sx)**2 - ((v - cy) / sy)**2)


def coastal_relief(x, y, original):
    """Two ridges amid sheltered inlets, with more rounded southern hills."""
    surface = original
    for number, (cx, cy, rx, ry, angle) in enumerate(ISLANDS):
        rotation = np.deg2rad(angle)
        u = ((x - cx) * np.cos(rotation) + (y - cy) * np.sin(rotation)) / rx
        v = (-(x - cx) * np.sin(rotation) + (y - cy) * np.cos(rotation)) / ry
        v = v - (0.12 if number == 0 else 0.08) * np.sin(2.7 * u - 0.35)
        direction = np.arctan2(v, u)
        rim = (1 + 0.12 * np.sin(3 * direction + number * 2.1 + 0.7)
               + 0.055 * np.cos(5 * direction + 1.2) + 0.064 * np.sin(7 * direction + 2.0)
               + 0.038 * np.cos(11 * direction - number))
        radius = np.hypot(u, v) / rim
        texture = (0.34 * np.sin(16 * u + 3 * v + 1.7)
                   + 0.24 * np.sin(8 * u - 13 * v) * np.cos(5 * v + 2.1))
        shelf = SEA_LEVEL + 6.0 * np.tanh((1 - radius) * 1.15)
        if number == 0:
            rel = (6.6 * mound(u, v, -0.37, 0.20, 0.44, 0.29)
                   + 6.0 * mound(u, v, 0.43, 0.20, 0.30, 0.38)
                   - 1.9 * mound(u, v, 0.07, 0.01, 0.22, 0.58)
                   - 2.25 * mound(u, v, 0.33, -0.83, 0.24, 0.34)
                   - 1.30 * mound(u, v, -0.68, 0.65, 0.18, 0.30))
        else:
            rel = (4.7 * mound(u, v, 0.30, 0.15, 0.49, 0.40)
                   + 2.2 * mound(u, v, -0.48, -0.14, 0.30, 0.48)
                   - 2.4 * mound(u, v, -0.48, 0.75, 0.25, 0.36)
                   - 1.7 * mound(u, v, 0.06, 0.76, 0.27, 0.42)
                   - 3.5 * mound(x, y, 141, 334, 13, 5.1))
        raised = shelf + rel + texture
        # Changes go continuously to zero before the existing shelf and nearby small islands.
        cap = np.clip((1.32 - radius) / 0.16, 0, 1)
        window = np.minimum.reduce(np.broadcast_arrays(x - WINDOW[0], WINDOW[2] - x,
                                                        y - WINDOW[1], WINDOW[3] - y))
        cap = np.minimum(cap, np.clip(window / 2.5, 0, 1))
        surface = surface + np.maximum(raised - surface, 0) * cap**2 * (3 - 2 * cap)
    return surface


def slope(sampler, points, step=0.55):
    dx, dy = np.array([step, 0]), np.array([0, step])
    return np.hypot(sampler.sample(points + dx) - sampler.sample(points - dx),
                    sampler.sample(points + dy) - sampler.sample(points - dy)) / (step * 2)


def terrain_stats(sampler, bounds, shape):
    x, y, X, Y = bounds
    axes = np.meshgrid(np.arange(x, X, 0.5), np.arange(y, Y, 0.5))
    xy = np.stack(axes, axis=-1).reshape(-1, 2)
    z = sampler.sample(xy)
    inside = z > SEA_LEVEL + 0.06
    if shape is not None:
        inside &= contains_xy(shape, xy[:, 0], xy[:, 1])
    grade = slope(sampler, xy[inside])
    return {"height_p50_p90_p98": np.quantile(z[inside], (0.5, 0.9, 0.98)).round(3).tolist(),
            "slope_p50_p85_p95": np.quantile(grade, (0.5, 0.85, 0.95)).round(3).tolist(),
            "peak": round(float(z[inside].max()), 3)}


def add_flora(path, sampler, islands):
    import flora

    original_bytes = path.read_bytes()
    stock = flora.parse(original_bytes)
    require(flora.pack(stock) == original_bytes, "WSE flora did not round-trip")
    points = flora.positions(stock)
    names = np.asarray(stock["names"])
    land = unary_union(islands)
    require(not contains_xy(land, points[:, 0], points[:, 1]).any(), "Existing placed flora on the new relief")
    donors = {}
    for species in (BEECH, ACACIA):
        sample = (names == species) & (points[:, 0] > 235) & (points[:, 0] < 345) & (points[:, 1] > 350) & (points[:, 1] < 430)
        donors[species] = stock["rec"][sample]
        require(len(donors[species]), f"Missing local sample: {species}")
    rng = np.random.default_rng(6251)
    left, bottom, right, top = land.bounds
    spacing = 0.81
    xy = np.stack(np.meshgrid(np.arange(left, right, spacing), np.arange(bottom, top, spacing)), -1).reshape(-1, 2)
    xy += rng.uniform(-0.15, 0.15, xy.shape)
    inland = land.buffer(-1.6)
    xy = xy[contains_xy(inland, xy[:, 0], xy[:, 1])]
    ground = sampler.sample(xy)
    grades = slope(sampler, xy)
    densities = np.zeros(len(xy))
    for x, y, width, density in GROVES:
        density = density * np.exp(-(((xy[:, 0] - x) / width)**2 + ((xy[:, 1] - y) / (0.68 * width))**2))
        densities = np.maximum(densities, density)
    densities *= 0.92 + 0.30 * np.sin(xy[:, 0] * 0.58 + xy[:, 1] * 0.49)
    clearing = np.zeros(len(xy), dtype=bool)
    for _, _, target, _, _, radius in SITE_GUIDES:
        clearing |= np.linalg.norm(xy - target, axis=1) < radius
    planted = (rng.random(len(xy)) < densities) & (grades < 0.73) & (ground > SEA_LEVEL + 0.75) & ~clearing
    chosen = np.flatnonzero(planted)
    require(210 <= len(chosen) <= 1000, "Grove density is outside the local reference range")
    records = np.empty(len(chosen), dtype=flora.REC)
    species = []
    for i, j in enumerate(chosen):
        kind = ACACIA if xy[j, 1] < 320 and ground[j] < 4.8 and rng.random() < 0.07 else BEECH
        samples = donors[kind]
        donor = samples[rng.integers(0, len(samples))]
        records[i] = donor
        records[i]["m"][3, :3] = (*xy[j], ground[j])
        species.append(kind)
    new = {"names": stock["names"] + species, "rec": np.concatenate((stock["rec"], records))}
    binary = flora.pack(new)
    path.write_bytes(binary)
    replay = flora.read(path)
    require(flora.pack(replay) == binary and flora.pack({"names": replay["names"][:len(names)],
            "rec": replay["rec"][:len(names)]}) == original_bytes, "Original flora was changed")
    trees = xy[chosen]
    return trees, Counter(species)


def settlement_sites(sampler, islands, faces, mesh, trees):
    land_faces = [(i, p, g) for i, p, g in faces if g in (1, 4, 20)]
    coastal_ids = largest_sea_component(mesh)
    water = [(i, p) for i, p, g in faces if g == COASTAL_SEA and i in coastal_ids]
    index = STRtree([poly for _, poly, _ in land_faces])
    forest = STRtree([Point(*p) for p in trees])
    results = []
    for ident, name, guide, role, island_idx, radius in SITE_GUIDES:
        island = islands[island_idx]
        local = np.arange(-radius + 1, radius, 0.55)
        grid = np.stack(np.meshgrid(local, local), -1).reshape(-1, 2)
        grid = grid[np.linalg.norm(grid, axis=1) < radius - 1] + guide
        grid = grid[contains_xy(island.buffer(-1.65), grid[:, 0], grid[:, 1])]
        grade = slope(sampler, grid)
        elev = sampler.sample(grid)
        choices = []
        for n, xy in enumerate(grid):
            point = Point(*xy)
            if grade[n] > 0.50 or elev[n] < SEA_LEVEL + 0.9 or len(forest.query(point, predicate="dwithin", distance=1.85)):
                continue
            hits = [j for j in index.query(point, predicate="within") if land_faces[j][2] == 1]
            if not hits:
                continue
            pitch = slope(sampler, xy + np.array([[-1, 0], [1, 0], [0, -1], [0, 1], [0, 0]]))
            if np.max(pitch) > 0.57:
                continue
            priority = float(np.linalg.norm(xy - guide) * 0.32 + np.max(pitch) * 2.1)
            choices.append((priority, tuple(xy), elev[n], int(land_faces[hits[0]][0]), float(np.max(pitch))))
        require(choices, f"No clear dry approach for the future site {name}")
        gate_offset = 1.1 if role == "port town" else 0.7
        for _, position, z, face, max_grade in sorted(choices):
            distances = np.linalg.norm(np.asarray([choice[1] for choice in choices]) - position, axis=1)
            approaches = [choices[i] for i in np.argsort(distances) if gate_offset <= distances[i] <= 3.0]
            if approaches:
                break
        require(approaches, f"No dry secondary marker for the future site {name}")
        port = None
        if role == "port town":
            candidates = []
            for sea_id, polygon in water:
                point = polygon.representative_point()
                depth = SEA_LEVEL - sampler.sample([point.coords[0]])[0]
                distance = point.distance(Point(*position))
                if 2 < distance < 16 and depth > 0.48 and 0.7 < island.distance(point) < 7:
                    candidates.append((distance, point.x, point.y, sea_id, depth))
            require(candidates, f"No navigable water position for {name}")
            _, x, y, sea_id, depth = min(candidates)
            port = {"xy": [round(x, 2), round(y, 2)], "face": sea_id, "depth": round(float(depth), 2)}
            approaches.sort(key=lambda row: np.hypot(row[1][0] - x, row[1][1] - y))
        gate = approaches[0]
        results.append({"id": ident, "name": name, "role": role, "island": island_idx + 1,
                        "position_xyz": [*map(lambda n: round(float(n), 2), position), round(float(z), 2)],
                        "position_face": face, "gate_xy": [round(n, 2) for n in gate[1]], "gate_face": gate[3],
                        "local_max_slope": round(max_grade, 3), "port": port})
    return results


def draw_landscape(previous, revised, trees, sites, shores):
    from worldmap import resample

    left, bottom, right, top = 109, 279, 225, 402
    width, height = 450, 479
    canvas = Image.new("RGB", (940, 555), "#18232b")
    draw = ImageDraw.Draw(canvas)
    dx = (right - left) / (width - 1)
    dy = (top - bottom) / (height - 1)
    for offset, world, title in ((14, previous, "Рельеф версии 0.5.1"), (476, revised, "Острова версии 0.6.1")):
        z = resample(world.heights, left / world.cell, right / world.cell,
                     top / world.cell, bottom / world.cell, width, height)
        gy, gx = np.gradient(z, dy, dx)
        shade = np.clip(1 + 0.52 * gx - 0.48 * gy, 0.52, 1.25)
        colors = np.empty((*z.shape, 3), dtype=float)
        colors[:] = (38, 74, 101)
        shallow = np.clip((z - 1.0) / 1.57, 0, 1)
        colors += shallow[..., None] * np.array([20, 24, 17])
        land = z >= SEA_LEVEL
        grass = np.clip((z - SEA_LEVEL - 0.25) / 1.16, 0, 1)
        rock = np.clip((np.hypot(gx, gy) - 0.38) / 0.98 + (z - 7.9) * 0.074, 0, 0.77)
        land_color = (1 - grass[..., None]) * np.array([207, 182, 132]) + grass[..., None] * np.array([126, 146, 84])
        land_color = (1 - rock[..., None]) * land_color + rock[..., None] * np.array([174, 166, 152])
        colors[land] = (land_color * shade[..., None])[land]
        canvas.paste(Image.fromarray(np.clip(colors, 0, 255).astype(np.uint8)), (offset, 42))
        draw.text((offset, 11), title, font=font(21), fill="#f5f0e7")

    def pixel(x, y):
        return 476 + (x - left) / dx, 42 + (top - y) / dy

    for x, y in trees:
        a, b = pixel(x, y)
        draw.ellipse((a - 1.2, b - 1.3, a + 1.2, b + 1.3), fill="#284935")
    for i, site in enumerate(sites, 1):
        x, y = pixel(*site["position_xyz"][:2])
        draw.ellipse((x - 7, y - 7, x + 7, y + 7), fill="#f3cc77", outline="#4f4836")
        draw.text((x, y), str(i), font=font(11), anchor="mm", fill="#0f181b")
        if site["port"]:
            a, b = pixel(*site["port"]["xy"])
            draw.line(((x, y), (a, b)), fill="#b7e0ed", width=1)
            draw.ellipse((a - 3, b - 3, a + 3, b + 3), fill="#b7e0ed")
    for shore in shores:
        x, y = pixel(*shore["landing_xy"])
        draw.polygon(((x, y - 4), (x + 4, y), (x, y + 4), (x - 4, y)), fill="#ffffff")
    draw.text((476, 529), "Цифры — будущие поселения. Белые ромбы — высадка.", font=font(14), fill="#d6dfe4")
    canvas.save(PREVIEW)


def build(game, sdk):
    NavMesh, WorldMap = load_sdk(sdk)
    check_install(game)
    with TemporaryDirectory(prefix="fcw-vlandia-landscape-", dir=ROOT) as temp:
        parent = Path(temp)
        scene, former = parent / "working", parent / "before"
        scene.mkdir()
        former.mkdir()
        manifest, baseline = baseline_scene(scene, BASE, BASE_REPORT)
        baseline_scene(former, PREVIOUS, PREVIOUS_REPORT)
        world, previous = WorldMap(str(scene)), WorldMap(str(former))
        reference_sampler = GroundSampler(world)
        stats = {name: terrain_stats(reference_sampler, bounds, None) for name, bounds in REFERENCE}
        terrain = rewrite_terrain(scene, world, coastal_relief)
        sampler = GroundSampler(world)
        contours = land_contours(sampler, WINDOW)
        islands = [next(shape for shape in contours.geoms if shape.contains(Point(*xy))) for xy in CENTRES]
        require(islands[0] != islands[1] and islands[0].distance(islands[1]) >= 6.0, "The sea passage is too narrow")
        old_islets = [(142, 354), (171, 368)]
        require(all(islands[0].contains(Point(*p)) for p in old_islets), "The former northern islets must be merged")
        trees, counts = add_flora(scene / "flora.bin", sampler, islands)
        # The campaign's forest movement modifier only applies inside established groves.
        grove_index = STRtree([Point(*p) for p in trees])

        def forest_at(point):
            return len(grove_index.query(point, predicate="dwithin", distance=2.3)) >= 4

        original = NavMesh(scene / "navmesh.bin")
        mesh = NavMesh(scene / "navmesh.bin")
        outline, cut, perimeter = nearby_face_cut(mesh, sampler)
        faces, details, shores = rebuild_sea(mesh, sampler, outline, cut, perimeter, forest_at)
        verify_route_mesh(original, mesh, faces, outline, perimeter, shores)
        require(any(g == 4 for _, _, g in faces), "No island forest terrain")
        sites = settlement_sites(sampler, islands, faces, mesh, trees)
        mesh.save(scene / "navmesh.bin")
        require(NavMesh(scene / "navmesh.bin").payload() == mesh.payload(), "Island navigation did not round trip")
        assets, textures = packed_heightmaps(game, world, parent, coastal_relief, VERSION)
        draw_landscape(previous, world, trees, sites, shores)
        for entry, island in zip(shores, islands):
            entry["relief"] = terrain_stats(sampler, island.bounds, island)
        report = {"base_zip_sha256": baseline["archive_sha256"], "islands": shores,
                  "min_water_gap": round(islands[0].distance(islands[1]), 2),
                  "reference_relief": stats, "sea_mesh": details, "height_nodes": terrain, "heightmaps": textures,
                  "flora": counts, "forest_area": round(sum(p.area for _, p, g in faces if g == 4), 2),
                  "settlement_candidates": sites, "game_test": "pending"}
        package(ARCHIVE, scene, manifest, "v" + VERSION, "ISLANDS LANDSCAPE", report, assets)
        REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        print(f"{ARCHIVE.name}: {sum(counts.values())} trees, {len(sites)} surveyed sites", flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--sdk", type=Path, required=True)
    parser.add_argument("--game", type=Path, default=GAME)
    args = parser.parse_args()
    build(args.game, args.sdk)
