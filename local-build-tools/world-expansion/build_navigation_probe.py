"""Build the first map-only World Expansion test against the deployed WSE map."""
import argparse
from collections import Counter
from hashlib import sha256
import json
from pathlib import Path
import subprocess
import sys
from tempfile import TemporaryDirectory
import xml.etree.ElementTree as ET
from zipfile import ZIP_DEFLATED, ZipFile, ZipInfo

import numpy as np

from build_experimental import GAME, ROOT


WORLD_MODULE = "FantasyCalradiaWorldExpansion"
MODULE = "FantasyCalradiaWorldExpansionNavTest"
KIT_COMMIT = "211907728117ec836998b72908f84238a2d179c2"
SOURCE_NAVMESH = "656b20fa966f80deb85183d7539160f12c7beed88591c90bd620de266badfb47"
ATTACH_FACE = 8496
ATTACH_EDGE = 19493
PROBE_DEPTHS = (3, 6, 9, 12)
SCENE_FILES = (
    "atmosphere.xml", "flora.bin", "flowmap.dds", "navmesh.bin",
    "river_triangles.bin", "scene.xscene", "terrain.bin",
)
DISTANCE_TYPES = ("Default", "Naval", "All")
ARCHIVE = ROOT.parent / "FantasyCalradia-WorldExpansion-0.1.1-nav-test3.zip"
OUTPUT = ROOT / "experimental" / "navigation-test3"


def checksum(data):
    return sha256(data).hexdigest()


def require(condition, message):
    if not condition:
        raise ValueError(message)


def load_sdk(checkout):
    sdk_dir = checkout.resolve() / "sdk"
    require((sdk_dir / "worldmap.py").is_file(), f"SDK source missing in {checkout}")
    revision = subprocess.check_output(["git", "-C", str(checkout), "rev-parse", "HEAD"], text=True).strip()
    require(revision == KIT_COMMIT, f"Expected Editor-Free SDK commit {KIT_COMMIT}; received {revision}")
    sys.path.insert(0, str(sdk_dir))
    from navmesh import NavMesh
    from worldmap import WorldMap
    return NavMesh, WorldMap


def check_install(game):
    modules = game / "Modules"
    require("PC@v1.5.7" in (game / "package_info.txt").read_text(), "Bannerlord 1.5.7 required")
    for module, version in (("NavalDLC", "v1.3.7"), ("WarSailsExpanded", "v0.12.10")):
        manifest = ET.parse(modules / module / "SubModule.xml")
        require(manifest.find("Version").get("value") == version, f"{module} {version} required")
    source = modules / "WarSailsExpanded"
    scene = source / "SceneObj" / "Main_map"
    require(checksum((scene / "navmesh.bin").read_bytes()) == SOURCE_NAVMESH,
            "Deployed WSE mesh differs from the audited World Map Expanded baseline")
    return source, scene


def signed_turns(polygon):
    edges = np.roll(polygon, -1, axis=0) - polygon
    next_edges = np.roll(edges, -1, axis=0)
    return edges[:, 0] * next_edges[:, 1] - edges[:, 1] * next_edges[:, 0]


def overlaps(a, b):
    """Check positive-area intersection of convex XY polygons, allowing shared edges."""
    for polygon in (a, b):
        sides = np.roll(polygon, -1, axis=0) - polygon
        for axis in sides[:, ::-1] * [-1, 1]:
            av, bv = a @ axis, b @ axis
            if max(av.min(), bv.min()) >= min(av.max(), bv.max()) - 1e-6:
                return False
    return True


def nearby_faces(mesh, start):
    min_x, max_x = np.min(start[:, 0]), np.max(start[:, 0])
    min_y, max_y = np.min(start[:, 1]) - PROBE_DEPTHS[-1], np.max(start[:, 1])
    for vertices, _ in mesh.faces:
        xy = mesh.vertices[list(vertices), :2]
        if (xy[:, 0].max() >= min_x and xy[:, 0].min() <= max_x
                and xy[:, 1].max() >= min_y and xy[:, 1].min() <= max_y):
            yield xy


def add_probe(mesh, terrain):
    edge_uses = Counter(edge for _, edges in mesh.faces for edge in edges)
    vertices, edges = mesh.faces[ATTACH_FACE]
    require(edge_uses[ATTACH_EDGE] == 1 and mesh.face_group[ATTACH_FACE] == 2,
            "Expected a one-sided desert edge on the south bank")
    edge_position = edges.index(ATTACH_EDGE)
    left = vertices[edge_position]
    right = vertices[(edge_position + 1) % len(vertices)]
    start = mesh.vertices[[left, right]].copy()
    original_vertex_count = len(mesh.vertices)
    original_edge_count = len(mesh.edges)
    existing = list(nearby_faces(mesh, start))
    added_vertices, added_edges, added_faces = [], [], []
    edge_ids = {tuple(sorted(edge)): i for i, edge in enumerate(mesh.edges.tolist())}

    for depth in PROBE_DEPTHS:
        xy = start[:, :2] - [0, depth]
        next_left = original_vertex_count + len(added_vertices)
        next_right = next_left + 1
        added_vertices.extend((x, y, terrain.height_at(x, y)) for x, y in xy)
        ring = (right, left, next_left, next_right)
        polygon = np.array([
            mesh.vertices[i, :2] if i < original_vertex_count
            else added_vertices[i - original_vertex_count][:2] for i in ring
        ])
        require(np.all(signed_turns(polygon) > 0), "Added face is not convex and counterclockwise")
        require(not any(overlaps(polygon, face) for face in existing), "Added face overlaps the mesh")
        existing.append(polygon)
        ring_edges = []
        for a, b in zip(ring, ring[1:] + ring[:1]):
            pair = tuple(sorted((a, b)))
            if pair not in edge_ids:
                edge_ids[pair] = original_edge_count + len(added_edges)
                added_edges.append((a, b))
            edge = edge_ids[pair]
            edge_uses[edge] += 1
            require(edge_uses[edge] <= 2, "New face adds a third user to an edge")
            ring_edges.append(edge)
        added_faces.append((ring, tuple(ring_edges)))
        left, right = next_left, next_right

    require(edge_uses[ATTACH_EDGE] == 2, "Probe is isolated from the WSE mesh")
    require(all(set(a[1]) & set(b[1]) for a, b in zip(added_faces, added_faces[1:])),
            "Probe faces do not form a continuous strip")
    mesh.vertices = np.vstack((mesh.vertices, np.asarray(added_vertices, dtype="<f4")))
    mesh.edges = np.vstack((mesh.edges, np.asarray(added_edges, dtype="<i4")))
    mesh.edge_extra = np.vstack((mesh.edge_extra, np.tile([-1, -1, -1, 0], (len(added_edges), 1))))
    mesh.faces.extend(added_faces)
    for field in ("face_kind", "face_zero", "face_group", "face_flags", "face_value", "face_end"):
        values = getattr(mesh, field)
        values.extend([values[ATTACH_FACE]] * len(added_faces))
    return {
        "faces_added": len(added_faces),
        "vertices_added": len(added_vertices),
        "edges_added": len(added_edges),
        "attachment_face": ATTACH_FACE,
        "attachment_edge": ATTACH_EDGE,
        "origin_xyz": start.tolist(),
        "polygon_vertices_xyz": np.asarray(added_vertices).tolist(),
        "destination_xy": (start[:, :2].mean(axis=0) - [0, PROBE_DEPTHS[-1] - 2]).tolist(),
    }


def verify_mesh(original, modified):
    vertices, edges, faces = len(original.vertices), len(original.edges), len(original.faces)
    require(np.array_equal(modified.vertices[:vertices], original.vertices), "Original vertices changed")
    require(np.array_equal(modified.edges[:edges], original.edges), "Original edges changed")
    require(np.array_equal(modified.edge_extra[:edges], original.edge_extra), "Original edge data changed")
    require(modified.faces[:faces] == original.faces, "Original face topology changed")
    for field in ("face_kind", "face_zero", "face_group", "face_flags", "face_value", "face_end"):
        require(getattr(modified, field)[:faces] == getattr(original, field), f"Original {field} changed")
    require(modified.trailer == original.trailer and modified.prefix == original.prefix,
            "Mesh header or trailer changed")


def manifest_bytes():
    tree = ET.parse(ROOT / "experimental" / "Modules" / WORLD_MODULE / "SubModule.xml")
    module = tree.getroot()
    module.find("Name").set("value", "Fantasy Calradia - World Expansion NAV TEST 3")
    module.find("Version").set("value", "v0.1.1")
    module.find("Id").set("value", MODULE)
    module.remove(module.find("Xmls"))
    require(module.find("Id").get("value") == MODULE
            and module.find('./DependedModules/DependedModule[@Id="WarSailsExpanded"]') is not None,
            "Invalid World Expansion module ID or dependency")
    return ET.tostring(module, encoding="utf-8", xml_declaration=True)


def verified_archive(path, files):
    with ZipFile(path, "w", compression=ZIP_DEFLATED, compresslevel=6) as archive:
        for name, data in sorted(files.items()):
            entry = ZipInfo(name, (2026, 11, 27, 0, 0, 0))
            archive.writestr(entry, data, compress_type=ZIP_DEFLATED, compresslevel=6)
    with ZipFile(path) as archive:
        require(archive.testzip() is None, "Archive CRC check failed")
        require(sorted(archive.namelist()) == sorted(files), "Unexpected or duplicate ZIP entries")
        for name, data in files.items():
            require(archive.read(name) == data, f"ZIP byte mismatch: {name}")
            if name.endswith((".xml", ".xscene")):
                ET.fromstring(data)


def build(game, sdk):
    NavMesh, WorldMap = load_sdk(sdk)
    source, scene = check_install(game)
    cache_hashes = {
        kind: checksum((source / "ModuleData" / "DistanceCaches" /
                        f"settlements_distance_cache_{kind}.bin").read_bytes())
        for kind in DISTANCE_TYPES
    }
    original = NavMesh(scene / "navmesh.bin")
    modified = NavMesh(scene / "navmesh.bin")
    probe = add_probe(modified, WorldMap(str(scene)))
    verify_mesh(original, modified)
    contents = {f"Modules/{MODULE}/SubModule.xml": manifest_bytes()}
    scene_prefix = f"Modules/{MODULE}/SceneObj/Main_map/"
    for name in SCENE_FILES:
        contents[scene_prefix + name] = modified.tobytes() if name == "navmesh.bin" else (scene / name).read_bytes()

    with TemporaryDirectory(prefix="fcw-nav-test3-", dir=ROOT) as tmp:
        temp = Path(tmp)
        mesh_file = temp / "navmesh.bin"
        mesh_file.write_bytes(contents[scene_prefix + "navmesh.bin"])
        replay = NavMesh(mesh_file)
        verify_mesh(original, replay)
        require(replay.payload() == modified.payload(), "Written mesh did not round-trip")
        temporary_archive = temp / ARCHIVE.name
        verified_archive(temporary_archive, contents)
        for name, data in contents.items():
            target = OUTPUT / name
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(data)
        temporary_archive.replace(ARCHIVE)

    report = {
        "archive": ARCHIVE.name,
        "zip_sha256": checksum(ARCHIVE.read_bytes()),
        "source_navmesh_sha256": SOURCE_NAVMESH,
        "source_mesh_path": str((scene / "navmesh.bin").resolve()),
        "required_sdk_commit": KIT_COMMIT,
        "source_distance_cache_sha256": cache_hashes,
        "files_sha256": {name: checksum(data) for name, data in contents.items()},
        "probe": probe,
        "settlements_added": 0,
        "distance_caches": "Original WSE caches used for this dead-end probe; regeneration pending",
        "static_checks": "passed",
        "game_test": "pending user test",
    }
    (ROOT / "navigation-test3-validation.json").write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    ARCHIVE.with_suffix(".zip.sha256").write_text(f"{report['zip_sha256']}  {ARCHIVE.name}\n", encoding="ascii")
    return report


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--sdk", required=True, type=Path, help=f"Editor-Free SDK checkout at {KIT_COMMIT}")
    parser.add_argument("--game", type=Path, default=GAME)
    args = parser.parse_args()
    result = build(args.game, args.sdk)
    print(f"{result['archive']} | static checks passed | {result['probe']['faces_added']} new navigation faces")
