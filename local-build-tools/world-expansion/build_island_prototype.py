"""Build a separate, untested original island over the NAV TEST 5 map."""
import argparse
import json
from pathlib import Path
from tempfile import TemporaryDirectory
from zipfile import ZipFile
import xml.etree.ElementTree as ET

import numpy as np
from PIL import Image, ImageDraw
from shapely import STRtree, box, make_valid
from shapely.geometry import Point, Polygon

from build_navigation_probe import (
    GAME, MODULE, ROOT, SCENE_FILES, check_install, checksum, load_sdk, require,
    verified_archive, verify_mesh,
)
from build_regional_navigation import (
    STEP, apply_sections, components, corners, find_join, mesh_area, mesh_boundary,
)
from build_coastal_navigation import ARCHIVE as COAST_ARCHIVE, COASTAL_SEA, REPORT as COAST_REPORT, SEA_LEVEL
from build_coastal_navigation import largest_sea_component
from survey_navigation import font


CENTER = (80.0, 360.0)
RADII = (17.0, 21.0)
AMPLITUDE = 10.5
SEA_WINDOW = (52, 100, 328, 392)
SAIL_NAV_Z = SEA_LEVEL + 0.255
PLAIN = 1
TEXTURES = (
    ("main_map_physics_heightmap", "pack_6.tpac", 2048),
    ("world_map_heightmap", "pack_14.tpac", 4096),
)
ARCHIVE = ROOT.parent / "FantasyCalradia-WorldExpansion-0.3.1-island-prototype.zip"
REPORT = ROOT / "island-prototype-validation.json"


def uplift(x, y):
    """Original island with an indented eastern shore and a low southern saddle."""
    dx = (x - CENTER[0]) / RADII[0]
    dy = (y - CENTER[1]) / RADII[1]
    angle = np.arctan2(dy, dx)
    rim = 1 + 0.095 * np.sin(3 * angle + 0.9) + 0.045 * np.sin(5 * angle + 1.2)
    distance = np.hypot(dx, dy) / rim
    hill = np.maximum(0, 1 - distance**2)**2
    cove = 1 - 0.32 * np.exp(-((dx - 0.59)**2 / 0.052 + (dy + 0.10)**2 / 0.10))
    return AMPLITUDE * hill * cove


class RaisedSeabed:
    def __init__(self, world):
        self.world = world

    def height_at(self, x, y):
        return self.world.height_at(x, y) + float(uplift(x, y))


class IslandNavHeight(RaisedSeabed):
    def height_at(self, x, y):
        return max(SAIL_NAV_Z, super().height_at(x, y))


def safe_water_join(ring, terrain):
    a, b, d, c = ring
    for u in (0, 0.25, 0.5, 0.75, 1):
        start = a + (b - a) * u
        end = c + (d - c) * u
        for t in (0, 0.25, 0.5, 0.75, 1):
            if terrain.height_at(*(start + (end - start) * t)) >= SEA_LEVEL - 0.3:
                return False
    return True


def original_surface_clear(old_mesh, coast_area):
    original_index = STRtree([make_valid(Polygon(old_mesh.vertices[list(v), :2])) for v, _ in old_mesh.faces])
    require(not len(original_index.query(coast_area, predicate="intersects")),
            "The new island relief touches an existing WSE polygon")
    return original_index


def island_mesh(mesh, terrain):
    actual = RaisedSeabed(terrain)
    xs = np.linspace(CENTER[0] - RADII[0] * 1.15, CENTER[0] + RADII[0] * 1.15, 236)
    ys = np.linspace(CENTER[1] - RADII[1] * 1.15, CENTER[1] + RADII[1] * 1.15, 236)
    active = uplift(xs[None, :], ys[:, None]) > 0.05
    row, col = np.nonzero(active)
    footprint = box(xs[col].min(), ys[row].min(), xs[col].max(), ys[row].max())
    old_index = original_surface_clear(mesh, footprint)
    left, right, bottom, top = SEA_WINDOW
    candidates = [(x, y) for x in range(left, right, STEP) for y in range(bottom, top, STEP)]
    cell_polygons = [Polygon(corners(cell)) for cell in candidates]
    hits, _ = old_index.query(cell_polygons, predicate="intersects")
    blocked = set(hits)
    cell_set = [cell for i, cell in enumerate(candidates) if i not in blocked]
    center_cell = tuple(STEP * int(v // STEP) for v in CENTER)
    section = next((part for part in components(cell_set) if center_cell in part), None)
    require(section is not None, "The original island grid is disconnected")

    # Keep ships out of any tile containing land. The four-unit shoreline is a first pass.
    groups = {}
    for cell in section:
        x, y = cell
        heights = [actual.height_at(x + u, y + v)
                   for u in range(STEP + 1) for v in range(STEP + 1)]
        groups[cell] = PLAIN if max(heights) >= SEA_LEVEL else COASTAL_SEA
    dry_cells = {c for c, group in groups.items() if group == PLAIN}
    require(dry_cells and len(list(components(dry_cells))) == 1, "Island shape does not form one land component")
    require(groups[center_cell] == PLAIN, "Island centre does not rise above the water")
    grid = STRtree([Polygon(corners(cell)) for cell in sorted(section)])
    # Open-sea polygons are wider than the usual settlement-side faces.
    edge_values, edge_index = mesh_boundary(mesh, largest_sea_component(mesh), max_length=24)
    result = find_join(section, mesh, old_index, grid, [], edge_values, edge_index,
                       actual, terrain_check=safe_water_join)
    require(result is not None, "The island cannot be reached from the existing sea mesh")
    edge, anchor, ring, connector = result
    details = apply_sections(
        mesh, [("Тестовый остров у западной кромки", groups.__getitem__, section, edge, anchor, ring, connector)],
        IslandNavHeight(terrain), connector_group=COASTAL_SEA,
    )[0]
    details["dry_area"] = len(dry_cells) * STEP**2
    details["sailing_area"] = len(section - dry_cells) * STEP**2 + connector.area
    details["land_xy"] = list(CENTER)
    details["elevation_from_terrain"] = actual.height_at(*CENTER)
    details["test_xy"] = details["entry_xy"]
    return details, dry_cells, footprint


def source_texture(package, name, size):
    import tpac
    import tpac_pack

    metadata = tpac_pack.read_package(package, data=False)
    item = next(x for x in metadata["items"] if x["name"] in (name, name.encode()))
    record, _ = tpac.parse_tex_record(item["record"], 0)
    require((record["w"], record["h"], record["format"]) == (size, size, "R16_UNORM"),
            f"Unexpected source texture dimensions: {name}")
    entry = next(e for e in item["entries"] if e["rest"][16:32] == tpac.TEX_PIXELS)
    with package.open("rb") as file:
        file.seek(entry["off"])
        pixels = file.read(entry["stored"])
    if entry["stored"] != entry["raw"]:
        pixels = tpac.lz4_decompress(pixels, entry["raw"])
    return np.frombuffer(pixels[:size * size * 2], "<u2").reshape(size, size)


def texture_patches(game, terrain, footprint, output):
    import pngio
    import tpac

    lo, hi = terrain.info["min"], terrain.info["max"]
    min_x, min_y, max_x, max_y = footprint.bounds
    root = game / "Modules/NavalDLC/AssetPackages"
    files = {}
    report = []
    for name, package, size in TEXTURES:
        old = source_texture(root / package, name, size)
        x = np.arange(size) * terrain.size[0] / size
        y = np.arange(size - 1, -1, -1) * terrain.size[1] / size
        col = np.flatnonzero((x >= min_x - 1) & (x <= max_x + 1))
        row = np.flatnonzero((y >= min_y - 1) & (y <= max_y + 1))
        target = np.ix_(row, col)
        old_floor = old[target].astype(float) / 65535 * (hi - lo) + lo
        require(old_floor.max() <= SEA_LEVEL - 0.6, "Active War Sails asset already has land in the island footprint")
        delta = uplift(x[col][None, :], y[row][:, None])
        values = old[target].astype(float) + delta * 65535 / (hi - lo)
        require(values.max() < 65535, "The island exceeds the shipped height range")
        revised = old.copy()
        revised[target] = np.rint(values).astype(np.uint16)
        source_png = output / (name + ".png")
        # Texture source metadata is PNG; TPAC pixels themselves retain all 16 bits.
        pngio.write_png(source_png, (revised >> 8).astype(np.uint8))
        rgba = np.zeros((size, size, 4), dtype=np.float32)
        rgba[..., 0] = revised / np.float32(65535)
        rgba[..., 3] = 1
        assets = output / "Assets"
        caches = output / "RuntimeDataCache"
        tex, cache, _ = tpac.write_texture(source_png, name=name, fmt="r16", mips=False, usage="heightmap",
                                           out_dir=assets, rdc_dir=caches, image=rgba)
        fields, blob = tpac.tex_pixels(tex, rdc_dir=caches)
        require(np.array_equal(np.frombuffer(blob, "<u2").reshape(size, size), revised),
                f"Height texture did not round trip: {name}")
        require(fields["rdc_h1_ok"] and fields["rdc_h2_ok"], f"Invalid cache hash for {name}")
        files[f"Assets/{Path(tex).name}"] = Path(tex).read_bytes()
        files[f"RuntimeDataCache/{Path(cache).name}"] = Path(cache).read_bytes()
        report.append({"name": name, "source": package, "size": size,
                       "pixels_changed": int(np.count_nonzero(revised != old)),
                       "peak_height": round(float(np.max(revised[target]) / 65535 * (hi - lo) + lo), 3)})
    return files, report


def draw_island(terrain, region, cells):
    from worldmap import resample

    width, height = 510, 475
    left, right, bottom, top = SEA_WINDOW
    right += 8  # Show the connection and a little of the established shipping lane.
    x = np.linspace(left, right, width)
    y = np.linspace(top, bottom, height)
    z = resample(terrain.heights, left / terrain.cell, right / terrain.cell,
                 top / terrain.cell, bottom / terrain.cell, width, height)
    z += uplift(x[None, :], y[:, None])
    colors = np.empty((height, width, 3), dtype=np.uint8)
    colors[:] = (37, 76, 102)
    colors[(z > 1.7) & (z <= SEA_LEVEL)] = (67, 117, 133)
    colors[(z > SEA_LEVEL) & (z < 3.2)] = (203, 185, 144)
    above = z >= 3.2
    colors[above] = np.clip(np.array([106, 132, 98]) + (z[above, None] - 3.2) * 5, 0, 255)
    canvas = Image.new("RGB", (550, 565), "#19212b")
    canvas.paste(Image.fromarray(colors), (20, 50))
    draw = ImageDraw.Draw(canvas)
    draw.text((20, 12), "Западное море — прототип нового острова", font=font(21), fill="#f4f0e7")
    def point(x, y):
        return 20 + (x - left) / (right - left) * width, 50 + (top - y) / (top - bottom) * height
    for cx, cy in cells:
        draw.rectangle([point(cx, cy + STEP), point(cx + STEP, cy)], outline="#8d9d76")
    tx, ty = point(*region["entry_xy"])
    draw.ellipse((tx - 5, ty - 5, tx + 5, ty + 5), fill="#f8d071")
    draw.text((20, 535), "Превью высот. Точка справа — выход к судоходной сетке.", font=font(15), fill="#cbd1d8")
    canvas.save(ROOT / "island-prototype-map.png")


def build(game, sdk):
    NavMesh, WorldMap = load_sdk(sdk)
    check_install(game)
    expected = json.loads(COAST_REPORT.read_text(encoding="utf-8"))
    require(checksum(COAST_ARCHIVE.read_bytes()) == expected["archive_sha256"], "NAV TEST 5 baseline changed")
    with TemporaryDirectory(prefix="fcw-island-", dir=ROOT) as work:
        temp = Path(work)
        scene = temp / "SceneObj/Main_map"
        scene.mkdir(parents=True)
        module_prefix = f"Modules/{MODULE}/"
        with ZipFile(COAST_ARCHIVE) as source:
            for name in SCENE_FILES:
                (scene / name).write_bytes(source.read(module_prefix + f"SceneObj/Main_map/{name}"))
            manifest = ET.fromstring(source.read(module_prefix + "SubModule.xml"))

        terrain = WorldMap(str(scene))
        original = NavMesh(scene / "navmesh.bin")
        modified = NavMesh(scene / "navmesh.bin")
        region, dry_cells, footprint = island_mesh(modified, terrain)
        additions = mesh_area(modified, range(len(original.faces), len(modified.faces)))
        require(additions.intersection(mesh_area(original, range(len(original.faces)))).area < 0.0001,
                "New island polygons overlap NAV TEST 5 polygons")
        verify_mesh(original, modified)
        dry = mesh_area(modified, [i for i in range(len(original.faces), len(modified.faces))
                                   if modified.face_group[i] == PLAIN])
        require(dry.contains(Point(CENTER)) and dry.area == region["dry_area"], "Invalid island land geometry")
        modified.save(scene / "navmesh.bin")
        require(NavMesh(scene / "navmesh.bin").payload() == modified.payload(), "Island mesh did not round trip")

        assets, texture_report = texture_patches(game, terrain, footprint, temp)
        draw_island(terrain, region, dry_cells)
        manifest.find("Name").set("value", "Fantasy Calradia - World Expansion ISLAND PROTOTYPE")
        manifest.find("Version").set("value", "v0.3.1")
        files = {module_prefix + "SubModule.xml": ET.tostring(manifest, encoding="utf-8", xml_declaration=True)}
        files.update({module_prefix + "SceneObj/Main_map/" + name: (scene / name).read_bytes()
                      for name in SCENE_FILES})
        files.update({module_prefix + name: data for name, data in assets.items()})
        tmp_archive = temp / ARCHIVE.name
        verified_archive(tmp_archive, files)
        tmp_archive.replace(ARCHIVE)

    report = {
        "archive": ARCHIVE.name,
        "archive_sha256": checksum(ARCHIVE.read_bytes()),
        "base_zip_sha256": expected["archive_sha256"],
        "files_sha256": {path: checksum(data) for path, data in files.items()},
        "island": region,
        "textures": texture_report,
        "original_navmesh_preserved": True,
        "visual_shader_and_sailing": "pending a separate game test",
        "deployed": False,
    }
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(f"Original island prototype at {CENTER}: {region['dry_area']} square map units, asset verification passed")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--sdk", required=True, type=Path)
    parser.add_argument("--game", type=Path, default=GAME)
    args = parser.parse_args()
    build(args.game, args.sdk)
