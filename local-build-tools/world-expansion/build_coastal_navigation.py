"""Extend NAV TEST 4 with mainland passages and land reachable from the sea."""
import argparse
from collections import defaultdict, deque
import json
from pathlib import Path
from tempfile import TemporaryDirectory
from zipfile import ZipFile
import xml.etree.ElementTree as ET

import numpy as np

from build_navigation_probe import (
    GAME, MODULE, ROOT, SCENE_FILES, check_install, checksum, load_sdk, require,
    verified_archive, verify_mesh,
)
from build_regional_navigation import (
    apply_sections, build_sections, check_coverage, draw_regions,
)
from survey_navigation import map_bounds


SEA_LEVEL = 2.57  # The large snapped water plane in the pinned WSE scene.
COASTAL_SEA = 18
OPEN_SEA = 19
BEACH = 20

BASE_REPORT = ROOT / "navigation-test4-validation.json"
ARCHIVE = ROOT.parent / "FantasyCalradia-WorldExpansion-0.3.0-nav-test5.zip"
REPORT = ROOT / "navigation-test5-validation.json"
OUTPUT = ROOT / "experimental/navigation-test5"

MAINLAND = (
    ("Юго-запад Асерая", (56, 332, 12, 252), 2),
    ("Южная окраина Асерая", (532, 752, 12, 92), 2),
    ("Северо-восток Асерая", (760, 988, 12, 392), 2),
    ("Восточная окраина Хузаитов", (892, 988, 400, 676), 5),
    ("Восточное пограничье", (840, 988, 684, 936), 5),
    ("Севернее Брунмарка", (624, 832, 844, 936), 4),
    ("Севернее Икерслунда", (424, 616, 848, 936), 4),
)

COASTS = (
    ("Юго-западный полуостров", (56, 332, 12, 252), 2),
    ("Западные острова", (116, 348, 260, 504), 1),
    ("Северо-западное побережье", (424, 616, 848, 936), 4),
)


def largest_sea_component(mesh):
    candidates = {i for i, group in enumerate(mesh.face_group) if group in (COASTAL_SEA, OPEN_SEA)}
    edge_owners = defaultdict(list)
    for i in candidates:
        for edge in mesh.faces[i][1]:
            edge_owners[edge].append(i)
    largest = set()
    while candidates:
        seed = min(candidates)
        candidates.remove(seed)
        queue = deque([seed])
        found = {seed}
        while queue:
            for edge in mesh.faces[queue.popleft()][1]:
                for face in edge_owners[edge]:
                    if face in candidates:
                        candidates.remove(face)
                        found.add(face)
                        queue.append(face)
        if len(found) > len(largest):
            largest = found
    return largest


def shallow_landing(ring, terrain):
    """The land end must be dry and the beach transition above the sea floor."""
    a, b, d, c = ring
    for u in np.linspace(0, 1, 5):
        sea = a + (b - a) * u
        land = c + (d - c) * u
        points = [sea + (land - sea) * t for t in np.linspace(0, 1, 5)]
        heights = np.array([terrain.height_at(*p) for p in points])
        if heights[0] < SEA_LEVEL - 1.15 or heights[2] < SEA_LEVEL - 0.35 or heights[-1] < SEA_LEVEL + 0.30:
            return False
        # The visible dry part cannot have a cliff or sink back under the water.
        landing_heights = np.maximum(heights, SEA_LEVEL + 0.20)
        spacing = np.linalg.norm(sea - land) / 4
        if np.max(np.abs(np.diff(landing_heights))) > spacing * 0.60:
            return False
    return True


def materialize_baseline(temp, scene):
    report = json.loads(BASE_REPORT.read_text(encoding="utf-8"))
    archive_path = ROOT.parent / report["archive"]
    require(checksum(archive_path.read_bytes()) == report["archive_sha256"], "NAV TEST 4 ZIP does not match its report")
    with ZipFile(archive_path) as archive:
        for name in SCENE_FILES:
            path = f"Modules/{MODULE}/SceneObj/Main_map/{name}"
            data = archive.read(path)
            require(checksum(data) == report["files_sha256"][path], f"Wrong test4 baseline: {name}")
            if name != "navmesh.bin":
                require(data == (scene / name).read_bytes(), f"Installed WSE changed: {name}")
            (temp / name).write_bytes(data)
        manifest_file = f"Modules/{MODULE}/SubModule.xml"
        return ET.fromstring(archive.read(manifest_file)), report


def build(game, sdk):
    NavMesh, WorldMap = load_sdk(sdk)
    from worldmap import resample

    source, scene = check_install(game)
    with TemporaryDirectory(prefix="fcw-nav-test5-", dir=ROOT) as temp:
        place = Path(temp)
        baseline = place / "baseline"
        baseline.mkdir()
        manifest, baseline_report = materialize_baseline(baseline, scene)
        terrain = WorldMap(str(baseline))
        original = NavMesh(baseline / "navmesh.bin")
        mesh = NavMesh(baseline / "navmesh.bin")
        bounds = map_bounds(baseline)
        dry, dry_rejected = build_sections(mesh, terrain, resample, bounds, sectors=MAINLAND,
                                           min_height=SEA_LEVEL + 0.35)
        dry_regions = apply_sections(mesh, dry, terrain) if dry else []
        sea = largest_sea_component(mesh)
        coast_faces = {i for i in sea if mesh.face_group[i] == COASTAL_SEA}
        coast, coast_rejected = build_sections(mesh, terrain, resample, bounds, sectors=COASTS,
                                               anchor_faces=coast_faces, min_height=SEA_LEVEL + 0.35,
                                               terrain_check=shallow_landing)
        coast_regions = apply_sections(mesh, coast, terrain, connector_group=BEACH) if coast else []
        regions = dry_regions + coast_regions
        require(regions, "No further walkable terrain could be attached to the current map")

        manifest.find("Name").set("value", "Fantasy Calradia - World Expansion NAV TEST 5")
        manifest.find("Version").set("value", "v0.3.0")
        prefix = f"Modules/{MODULE}/"
        files = {prefix + "SubModule.xml": ET.tostring(manifest, encoding="utf-8", xml_declaration=True)}
        encoded = place / "navmesh.bin"
        mesh.save(encoded)
        restored = NavMesh(encoded)
        verify_mesh(original, restored)
        require(restored.payload() == mesh.payload(), "NAV TEST 5 mesh failed encoding round trip")
        coverage = check_coverage(original, restored, sum(r["additional_area"] for r in regions))
        coverage["nav_test4_land_area"] = coverage.pop("wse_land_area")
        require(all(r["anchor_terrain_type"] == COASTAL_SEA and r["connector_terrain_type"] == BEACH
                    for r in coast_regions), "Invalid coast template")
        for name in SCENE_FILES:
            files[prefix + "SceneObj/Main_map/" + name] = (
                encoded.read_bytes() if name == "navmesh.bin" else (baseline / name).read_bytes())
        live_caches = {
            kind: checksum((source / f"ModuleData/DistanceCaches/settlements_distance_cache_{kind}.bin").read_bytes())
            for kind in baseline_report["source_distance_cache_sha256"]
        }
        require(live_caches == baseline_report["source_distance_cache_sha256"], "The baseline WSE caches changed")
        archive = place / ARCHIVE.name
        verified_archive(archive, files)
        draw_regions(terrain, dry + coast, bounds, resample, title="World Expansion — новые районы NAV TEST 5",
                     output=ROOT / "navigation-test5-map.png")
        for name, data in files.items():
            path = OUTPUT / name
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_bytes(data)
        archive.replace(ARCHIVE)

    report = {
        "archive": ARCHIVE.name,
        "archive_sha256": checksum(ARCHIVE.read_bytes()),
        "base_zip_sha256": baseline_report["archive_sha256"],
        "files_sha256": {path: checksum(data) for path, data in files.items()},
        "coverage": coverage,
        "added_faces": len(mesh.faces) - len(original.faces),
        "mainland_regions": dry_regions,
        "coastal_regions": coast_regions,
        "unattached_mainland_cells": dict(dry_rejected),
        "unattached_coastal_cells": dict(coast_rejected),
        "distance_cache_sha256_preserved": live_caches,
        "settlements_added": 0,
        "game_test": "pending",
    }
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    ARCHIVE.with_suffix(".zip.sha256").write_text(f"{report['archive_sha256']}  {ARCHIVE.name}\n", encoding="ascii")
    print(f"Test 5: {len(dry_regions)} mainland and {len(coast_regions)} coastal patches")
    print(f"Added dry area {coverage['added_land_area']}, total {coverage['expanded_land_area']}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--sdk", type=Path, required=True)
    parser.add_argument("--game", type=Path, default=GAME)
    args = parser.parse_args()
    build(args.game, args.sdk)
