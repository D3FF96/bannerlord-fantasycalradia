"""Build an alternate NAV TEST 7 with larger islands south of Vlandia."""
import argparse
from collections import defaultdict, deque
import json
from pathlib import Path
import re
import struct
from tempfile import TemporaryDirectory
from uuid import NAMESPACE_URL, uuid5
import xml.etree.ElementTree as ET

from lz4.block import compress
import numpy as np
from PIL import Image, ImageDraw
from shapely import STRtree, make_valid, unary_union
from shapely.geometry import LineString, Point, Polygon, box
from triangle import triangulate

from build_coastal_navigation import BEACH, COASTAL_SEA, OPEN_SEA, SEA_LEVEL, largest_sea_component
from build_island_prototype import TEXTURES, source_texture
from build_navigation_probe import GAME, ROOT, check_install, load_sdk, require
from build_regional_navigation import LAND_GROUPS
from build_seam_navigation import GroundSampler, edge_key
from build_western_navigation import ARCHIVE as BASE, REPORT as BASE_REPORT, baseline_scene, package
from survey_navigation import font, settlement_positions


ARCHIVE = ROOT.parent / "FantasyCalradia-WorldExpansion-0.5.1-islands-test.zip"
REPORT = ROOT / "vlandian-islands-validation.json"
PREVIEW = ROOT / "vlandian-islands-map.png"
ISLANDS = ((155, 363, 37, 19.5, 30), (148, 309, 23, 15, -79))
CENTRES = tuple(island[:2] for island in ISLANDS)
LAND = 1
SHORE = SEA_LEVEL + 0.055
WINDOW = (94, 275, 201, 407)


def island_heights(x, y, original):
    surface = original
    for number, (cx, cy, radius_x, radius_y, rotation) in enumerate(ISLANDS):
        theta = np.deg2rad(rotation)
        u = ((x - cx) * np.cos(theta) + (y - cy) * np.sin(theta)) / radius_x
        v = (-(x - cx) * np.sin(theta) + (y - cy) * np.cos(theta)) / radius_y
        angle = np.arctan2(v, u)
        rim = 1 + 0.095 * np.sin(3 * angle + number * 1.8) + 0.055 * np.cos(5 * angle - 0.45)
        distance = np.hypot(u, v) / rim
        top = SEA_LEVEL + 8.7 * np.tanh(1.15 * (1 - distance))
        top -= 2.15 * np.exp(-((u + 0.12)**2 / 0.13 + (v + 0.14)**2 / 0.40))
        top += 1.15 * np.exp(-((u - 0.31)**2 / 0.09 + (v - 0.22)**2 / 0.24))
        # Merge into the original seabed with zero displacement at the outer margin.
        taper = np.clip((1.43 - distance) / 0.11, 0, 1)
        surface = surface + np.maximum(top - surface, 0) * taper**2 * (3 - 2 * taper)
    return surface


def rewrite_terrain(scene, world, height_field=island_heights):
    from terrain import TAGS, Terrain, assemble, join_nodes, png_decode, png_encode

    filename = scene / "terrain.bin"
    terrain = Terrain(filename)
    before = terrain.height_pngs()
    nodes = list(before)
    info = world.info
    vertical = info["max"] - info["min"]
    node_axes = np.linspace(0, info["node_size"], 257)
    changes = {}
    for i, source in enumerate(before):
        row, col = divmod(i, info["nx"])
        left, bottom = col * info["node_size"], row * info["node_size"]
        node = box(left, bottom, left + info["node_size"], bottom + info["node_size"])
        if not node.intersects(box(*WINDOW)):
            continue
        old = png_decode(source)
        require(old.shape == (257, 257), "Island terrain needs full-resolution source nodes")
        old_z = info["min"] + old.astype(float) * vertical / 65535
        new = height_field(node_axes[None, :] + left, node_axes[:, None] + bottom, old_z)
        raw = np.rint((new - info["min"]) * 65535 / vertical).astype("<u2")
        if np.array_equal(raw, old):
            continue
        y, x = np.nonzero(raw != old)
        require(box(*WINDOW).covers(box(left + node_axes[x].min(), bottom + node_axes[y].min(),
                                        left + node_axes[x].max(), bottom + node_axes[y].max())),
                "Island terrain lies outside the matching texture patch")
        nodes[i] = png_encode(raw)
        changes[(col, row)] = (float(new.min()), float(new.max()), int(np.count_nonzero(raw != old)))
    require(changes, "No island terrain change")
    parts = {tag: ([terrain.raw(tag)] if tag == "MIDX" else terrain.node_blobs(tag)) for tag in TAGS}
    parts["HGHT"] = [struct.pack("<I", len(png)) + png for png in nodes]
    source_other_chunks = {tag: terrain.raw(tag) for tag in TAGS if tag != "HGHT"}
    filename.write_bytes(assemble(parts, terrain.version, {tag: terrain.prefix(tag) for tag in TAGS},
                                  lz4=lambda data: compress(data, store_size=False)))
    revised = Terrain(filename)
    require(revised.height_pngs() == nodes, "Terrain height samples failed binary round-trip")
    require(all(revised.raw(tag) == body for tag, body in source_other_chunks.items()),
            "Non-height terrain data was changed")
    heights = join_nodes(revised.height_nodes(), info["nx"], info["ny"])
    world._z = info["min"] + heights.astype(float) * vertical / 65535

    # Update bounds for terrain culling while preserving the original scene serialization.
    scene_path = scene / "scene.xscene"
    text = scene_path.read_bytes()
    start = text.index(b"<terrain ")
    end = text.index(b"</terrain>", start)
    visited = set()

    def node_metadata(match):
        data = match[0]
        key = tuple(int(match[1+i]) for i in range(2))
        if key not in changes:
            return data
        visited.add(key)
        low, high, _ = changes[key]
        data = re.sub(rb'\bmin_height="[^"]+"', f'min_height="{low - 0.001:.3f}"'.encode(), data)
        return re.sub(rb'\bmax_height="[^"]+"', f'max_height="{high + 0.001:.3f}"'.encode(), data)

    region = re.sub(rb'<node idx="(\d+)" idy="(\d+)"[^>]+>', node_metadata, text[start:end])
    require(visited == set(changes), "Could not update new height bounds in the scene")
    scene_path.write_bytes(text[:start] + region + text[end:])
    require(ET.parse(scene_path).getroot().find("terrain") is not None, "Invalid scene XML")
    return [{"node_xy": key, "min": value[0], "max": value[1], "samples_changed": value[2]}
            for key, value in sorted(changes.items())]


def packed_heightmaps(game, world, output, height_field=island_heights, version="0.5.1"):
    import tpac
    import tpac_pack

    base = game / "Modules/NavalDLC/AssetPackages"
    files, records = {}, []
    lower, upper = world.info["min"], world.info["max"]
    vertical = upper - lower
    for name, package_name, size in TEXTURES:
        original_path = base / package_name
        original_asset = tpac_pack.read_package(original_path, data=False)
        original_item = next(item for item in original_asset["items"] if item["name"] == name.encode())
        old = source_texture(original_path, name, size)
        # Native samples use north-first rows and a half-texel offset.
        x = (np.arange(size) + 0.5) * world.size[0] / size
        y = world.size[1] - (np.arange(size) + 0.5) * world.size[1] / size
        left, bottom, right, top = WINDOW
        cols = np.flatnonzero((left <= x) & (x <= right))
        rows = np.flatnonzero((bottom <= y) & (y <= top))
        window = np.ix_(rows, cols)
        original = lower + old[window].astype(float) * vertical / 65535
        new = height_field(x[cols][None, :], y[rows][:, None], original)
        revised = old.copy()
        revised[window] = np.rint((new - lower) * 65535 / vertical).astype("<u2")
        pixels = revised.tobytes()

        # Keep the installed texture name and resource GUID with inline client data.
        record, _ = tpac.parse_tex_record(original_item["record"], 0)
        record["unk8"] = tpac._pixel_hash(pixels)
        old_record = original_item["record"]
        old_hash = tpac.parse_tex_record(old_record, 0)[0]["unk8"]
        require(old_record.count(old_hash) == 1, f"Missing source texture pixel hash for {name}")
        original_item["record"] = old_record.replace(old_hash, record["unk8"], 1)
        guid = uuid5(NAMESPACE_URL, f"fantasycalradia/{version}/{name}").bytes_le
        with original_path.open("rb") as source:
            for entry in original_item["entries"]:
                require(entry["raw"] == len(pixels), f"Unexpected client texture payload for {name}")
                source.seek(entry["off"])
                payload = source.read(entry["stored"])
                old_pixels = payload if entry["raw"] == entry["stored"] else tpac.lz4_decompress(payload, entry["raw"])
                old_representation = np.frombuffer(old_pixels, "<u2").reshape(size, size)
                converted = old_representation.copy()
                native_z = lower + old_representation[window].astype(float) * vertical / 65535
                converted[window] = np.rint((height_field(x[cols][None, :], y[rows][:, None], native_z)
                                             - lower) * 65535 / vertical).astype("<u2")
                entry["data"] = converted.tobytes() if entry["raw"] == entry["stored"] else compress(
                    converted.tobytes(), store_size=False)
                entry["stored"] = len(entry["data"])
        asset_path = output / (name + ".tpac")
        with asset_path.open("wb") as file:
            tpac_pack.write_package(file, guid, [original_item], lambda _, entry: entry["data"],
                                    ver=original_asset["version"])
        fields, roundtrip = tpac.tex_pixels(asset_path)
        require(roundtrip == pixels and fields["format"] == "R16_UNORM", f"Invalid texture {name}")
        points = np.vstack((np.tile(x[cols], len(rows)), np.repeat(y[rows], len(cols)))).T
        ground = GroundSampler(world).sample(points).reshape(len(rows), len(cols))
        lifted = revised[window] != old[window]
        errors = np.abs(ground - (lower + revised[window].astype(float) * vertical / 65535))
        require(np.percentile(errors[lifted], 99) < 0.6, f"Terrain and visual pixels are misaligned: {name}")
        files["AssetPackages/" + asset_path.name] = asset_path.read_bytes()
        records.append({"name": name, "size": size, "samples_changed": int(lifted.sum()),
                        "height_difference_p99": round(float(np.percentile(errors[lifted], 99)), 4)})
    return files, records


def land_contours(sampler, bounds):
    left, bottom, right, top = bounds
    spacing = 1.0
    x, y = np.arange(left, right + spacing, spacing), np.arange(bottom, top + spacing, spacing)
    xy = np.stack(np.meshgrid(x, y), axis=-1)
    z = sampler.sample(xy.reshape(-1, 2)).reshape(xy.shape[:2]) - SHORE
    fields = (z[:-1, :-1], z[:-1, 1:], z[1:, 1:], z[1:, :-1])
    dry = np.count_nonzero(np.asarray(fields) > 0, axis=0)
    cells = []
    for j, i in zip(*np.nonzero(dry)):
        corners = xy[[j, j, j + 1, j + 1], [i, i + 1, i + 1, i]]
        heights = z[[j, j, j + 1, j + 1], [i, i + 1, i + 1, i]]
        if dry[j, i] == 4:
            cells.append(Polygon(corners))
            continue
        for ids in ([0, 1, 2], [0, 2, 3]):
            points, levels = corners[ids], heights[ids]
            clipped = []
            for a, b, h1, h2 in zip(points, np.roll(points, -1, axis=0), levels, np.roll(levels, -1)):
                if h1 > 0:
                    clipped.append(a)
                if (h1 > 0) != (h2 > 0):
                    clipped.append(np.round((a * h2 - b * h1) / (h2 - h1), 7))
            if len(clipped) >= 3:
                cells.append(Polygon(clipped))
    return unary_union(cells)


def nearby_face_cut(mesh, sampler):
    polygons = [make_valid(Polygon(mesh.vertices[list(v), :2])) for v, _ in mesh.faces]
    index = STRtree(polygons)
    footprint = land_contours(sampler, WINDOW)
    islands = [next(part for part in footprint.geoms if part.contains(Point(center))) for center in CENTRES]
    bound = unary_union(islands).buffer(6.5)
    chosen = set(index.query(bound, predicate="intersects"))
    # Take all faces of any old island touched by the new shore, leaving the outer seam at sea.
    coast = {i for i, g in enumerate(mesh.face_group) if g not in (COASTAL_SEA, OPEN_SEA)}
    contacts = defaultdict(set)
    for i, (_, edges) in enumerate(mesh.faces):
        for edge in edges:
            contacts[edge].add(i)
    queue = deque(sorted(chosen))
    while queue:
        face = queue.popleft()
        for edge in mesh.faces[face][1]:
            owners = contacts[edge]
            adjacent = owners if len(owners) > 2 else (owners & coast if face in coast else set())
            next_faces = adjacent - chosen
            chosen.update(next_faces)
            queue.extend(sorted(next_faces))
    require(all(mesh.face_group[face] in (7, 13, 14, COASTAL_SEA, OPEN_SEA) for face in chosen),
            "Island cut would edit original walkable land or a river")
    outline = unary_union([polygons[i] for i in chosen])
    require(outline.geom_type == "Polygon" and outline.contains(unary_union(islands)),
            "New islands do not fit inside the established sailing area")
    require(not any(outline.buffer(7).covers(Point(x, y)) for _, x, y in settlement_positions()),
            "An existing settlement is close to the rebuilt coast")
    perimeter = {}
    for face in chosen:
        for edge in mesh.faces[face][1]:
            owners = contacts[edge]
            if len(owners & chosen) == 1:
                other = owners - chosen
                require(len(other) <= 1 and all(mesh.face_group[i] in (7, 13, 14, COASTAL_SEA, OPEN_SEA) for i in other),
                        f"Island patch reaches active land at edge {edge}: {[(i, mesh.face_group[i]) for i in other]}")
                perimeter[edge] = next(iter(other), None)
                line = LineString(mesh.vertices[mesh.edges[edge], :2])
                require(line.distance(unary_union(islands)) > 2, "New land is too close to a preserved sailing edge")
    return outline, chosen, perimeter


def triangulate_coast(outline, land, mesh, perimeter):
    boundary_points = {}
    for edge in perimeter:
        for vertex in mesh.edges[edge]:
            xy = tuple(float(p) for p in mesh.vertices[vertex, :2])
            require(xy not in boundary_points or boundary_points[xy] == vertex, "Duplicate perimeter coordinate")
            boundary_points[xy] = int(vertex)
    points, point_ids, segments = [], {}, []

    def add_point(xy):
        if xy not in point_ids:
            point_ids[xy] = len(points)
            points.append(xy)
        return point_ids[xy]

    def add_loop(ring):
        ids = [add_point(tuple(xy)) for xy in list(ring.coords)[:-1]]
        segments.extend(zip(ids, ids[1:] + ids[:1]))

    for loop in [outline.exterior, *outline.interiors]:
        require(all(tuple(xy) in boundary_points for xy in list(loop.coords)[:-1]), "Outer cut split an existing edge")
        add_loop(loop)
    for part in land:
        for loop in [part.exterior, *part.interiors]:
            add_loop(loop)
    left, bottom, right, top = outline.bounds
    seam = outline.boundary.union(unary_union(land).boundary)
    for y in range(int(bottom) + 2, int(top), 3):
        for x in range(int(left) + 2, int(right), 3):
            point = Point(x, y)
            if outline.contains(point) and seam.distance(point) > 0.9:
                add_point((x, y))
    data = {"vertices": np.array(points), "segments": np.array(segments)}
    if outline.interiors:
        data["holes"] = np.array([Polygon(hole).representative_point().coords[0] for hole in outline.interiors])
    grid = triangulate(data, "pQ")
    require(len(grid["vertices"]) == len(points), "Coastline constraints intersect")
    require(np.array_equal(grid["vertices"], data["vertices"]), "Triangulator remapped boundary vertices")
    return grid["vertices"], grid["triangles"], boundary_points


def rebuild_sea(mesh, sampler, outline, old_cut, perimeter, forest_at=None):
    coast = land_contours(sampler, tuple(map(int, (np.floor(outline.bounds[0]), np.floor(outline.bounds[1]),
                                                   np.ceil(outline.bounds[2]), np.ceil(outline.bounds[3])))))
    contours = [p.simplify(0.14, preserve_topology=True) for p in coast.geoms if p.area > 0.10]
    land = [p for p in contours if outline.covers(p)]
    # A neighboring untouched island may graze the cut where its stock shore is approximated.
    require(all(outline.intersection(p).area < 0.2 for p in contours if p not in land),
            "New coast crosses an unchanged sea edge")
    surface = unary_union(land)
    xy, triangles, boundary_points = triangulate_coast(outline, land, mesh, perimeter)
    vertex_ids = []
    heights = np.maximum(sampler.sample(xy), SEA_LEVEL + 0.25)
    added_vertices = []
    for xy_pair, z in zip(xy, heights):
        point = tuple(xy_pair)
        if point in boundary_points:
            vertex_ids.append(boundary_points[point])
        else:
            vertex_ids.append(len(mesh.vertices) + len(added_vertices))
            added_vertices.append((*point, z))
    mesh.vertices = np.vstack((mesh.vertices, np.array(added_vertices, dtype="<f4")))
    edge_ids = {edge_key(*mesh.edges[e]): e for e in perimeter}
    patches = sorted(old_cut)
    shore = surface.boundary
    original_templates = {g: mesh.face_group.index(g) for g in (LAND, 4, BEACH, COASTAL_SEA, OPEN_SEA)}
    attrs = ("face_kind", "face_zero", "face_group", "face_flags", "face_value", "face_end")
    templates = {g: tuple(getattr(mesh, field)[i] for field in attrs) for g, i in original_templates.items()}
    faces = []
    area = defaultdict(float)
    shoreline_edges = defaultdict(set)
    new_edges = []
    for n, triangle in enumerate(triangles):
        ring = tuple(vertex_ids[v] for v in triangle)
        points = mesh.vertices[list(ring), :2]
        polygon = Polygon(points)
        require(polygon.area > 1e-5 and polygon.exterior.is_ccw, "Invalid triangle at the rebuilt coast")
        ocean = not surface.contains(polygon.centroid)
        coast_contact = polygon.boundary.intersection(shore.buffer(1e-4)).length
        if ocean:
            group = COASTAL_SEA if shore.distance(polygon.centroid) < 11 else OPEN_SEA
        elif coast_contact > 0.5:
            group = BEACH
        else:
            group = 4 if forest_at and forest_at(polygon.centroid) else LAND
        if ocean:
            sample = np.vstack((points, (points + np.roll(points, 1, axis=0)) / 2, polygon.centroid.coords[0]))
            require(sampler.sample(sample).max() < SEA_LEVEL + 0.36, "A sea polygon crosses exposed ground")
        face = patches[n] if n < len(patches) else len(mesh.faces)
        eids = []
        for a, b in zip(ring, ring[1:] + ring[:1]):
            pair = edge_key(a, b)
            if pair not in edge_ids:
                edge_ids[pair] = len(mesh.edges) + len(new_edges)
                new_edges.append(pair)
            e = edge_ids[pair]
            eids.append(e)
            shoreline_edges[e].add(group)
        for field, value in zip(attrs, templates[group]):
            collection = getattr(mesh, field)
            if n < len(patches):
                collection[face] = value
            else:
                collection.append(value)
        if n < len(patches):
            mesh.faces[face] = (ring, tuple(eids))
        else:
            mesh.faces.append((ring, tuple(eids)))
        area["sea" if ocean else "land"] += polygon.area
        faces.append((face, polygon, group))
    require(len(faces) >= len(patches), "Remeshing cannot preserve baseline face IDs outside the cut")
    mesh.edges = np.vstack((mesh.edges, np.asarray(new_edges, dtype="<i4")))
    mesh.edge_extra = np.vstack((mesh.edge_extra, np.tile([-1, -1, -1, 0], (len(new_edges), 1))))
    require(abs(sum(area.values()) - outline.area) < 0.003, "New triangles did not tile the original sea cut")
    require(abs(area["land"] - surface.area) < 0.003, "New triangles do not follow the coastline")
    report = {"replaced_original_faces": len(old_cut), "new_face_count": len(faces),
              "land_area": round(area["land"], 2), "sailing_area": round(area["sea"], 2)}
    result = []
    for center in CENTRES:
        island = next(p for p in land if p.contains(Point(center)))
        beach_entries = []
        for edge, groups in shoreline_edges.items():
            if not groups.intersection(LAND_GROUPS) or COASTAL_SEA not in groups:
                continue
            midpoint = mesh.vertices[mesh.edges[edge], :2].mean(axis=0)
            if Point(midpoint).distance(island.boundary) < 0.0002:
                beach_entries.append(midpoint)
        require(beach_entries and island.area > (1100 if center == CENTRES[0] else 700),
                "Island too small or no landing from coastal water")
        entry = min(beach_entries, key=lambda xy_: (np.linalg.norm(xy_ - np.array([200, 344])), *xy_))
        result.append({"centre_xy": center, "area": round(island.area, 2),
                       "shore_edges": len(beach_entries), "landing_xy": tuple(round(float(v), 2) for v in entry),
                       "bounds": list(island.bounds)})
    require(surface.distance(Point(187, 350)) > 1, "East sailing approach to the islands is blocked")
    return faces, report, result


def verify_route_mesh(original, mesh, faces, cut, perimeter, shoreline):
    edited = {i for i, _, _ in faces}
    old_data = np.arange(len(original.faces))
    require(all(original.faces[i] == mesh.faces[i] and original.face_group[i] == mesh.face_group[i]
                for i in old_data if i not in edited), "An unrelated face was changed")
    require(np.array_equal(original.vertices, mesh.vertices[:len(original.vertices)]), "Original vertices changed")
    require(np.array_equal(original.edges, mesh.edges[:len(original.edges)]), "Original edges changed")
    require(unary_union([p for _, p, _ in faces]).symmetric_difference(cut).area < 0.003,
            "New navigation overlaps an old route or leaves holes in the cut")
    edge_uses = defaultdict(list)
    for i, (verts, edges) in enumerate(mesh.faces):
        for a, b, edge in zip(verts, verts[1:] + verts[:1], edges):
            if i in edited:
                require(edge_key(a, b) == edge_key(*mesh.edges[edge]), "Rebuilt face uses the wrong edge")
            edge_uses[edge].append((i, a, b))
    for edge, uses in edge_uses.items():
        if any(i in edited for i, _, _ in uses):
            if edge in perimeter and perimeter[edge] is None:
                require(len(uses) == 1 and mesh.face_group[uses[0][0]] in (COASTAL_SEA, OPEN_SEA),
                        "The outer map boundary moved")
                continue
            require(len(uses) == 2, "Missing connection in the rebuilt sea")
            (_, a, b), (_, c, d) = uses
            require((a, b) == (d, c), "Bad winding in the rebuilt sea")
    old_sea, new_sea = largest_sea_component(original), largest_sea_component(mesh)
    require((old_sea - edited).issubset(new_sea), "A previously connected sea route was cut off")
    require(all(i in new_sea for i, _, g in faces if g in (COASTAL_SEA, OPEN_SEA)),
            "A new sea face is isolated")
    land_faces = {i for i, _, g in faces if g in LAND_GROUPS}
    by_island = [next(i for i, p, g in faces if g in LAND_GROUPS and p.covers(Point(d["centre_xy"])))
                 for d in shoreline]
    for centre in by_island:
        reached, queue = {centre}, deque([centre])
        sea = set()
        while queue:
            current = queue.popleft()
            for edge in mesh.faces[current][1]:
                for i, _, _ in edge_uses[edge]:
                    if i in land_faces and i not in reached:
                        reached.add(i)
                        queue.append(i)
                    if i in new_sea:
                        sea.add(i)
        require(sea and all(p not in reached for p in by_island if p != centre),
                "The island is inaccessible, or the two main islands are not separate")


def draw_islands(before, after, records):
    from worldmap import resample

    left, bottom, right, top = 110, 276, 245, 405
    width, height = 495, 473
    canvas = Image.new("RGB", (1046, 550), "#19212b")
    draw = ImageDraw.Draw(canvas)
    for offset, base, caption in ((18, before, "Рельеф до расширения"),
                                  (531, after.heights, "Два острова в тестовой сборке")):
        z = resample(base, left / after.cell, right / after.cell, top / after.cell, bottom / after.cell, width, height)
        colors = np.empty((*z.shape, 3), dtype=np.uint8)
        colors[:] = (45, 81, 110)
        colors[(z > 1.55) & (z < SEA_LEVEL)] = (59, 109, 128)
        colors[(z >= SEA_LEVEL) & (z < SEA_LEVEL + 0.60)] = (191, 172, 132)
        land = z >= SEA_LEVEL + 0.60
        colors[land] = np.clip(np.array([96, 122, 77]) + (z[land, None] - 3.2) * 10, 0, 255)
        canvas.paste(Image.fromarray(colors), (offset, 48))
        draw.text((offset, 13), caption, font=font(21), fill="#f4f0e7")
    for n, island in enumerate(records, 1):
        x, y = island["landing_xy"]
        a = 531 + (x - left) / (right - left) * width
        b = 48 + (top - y) / (top - bottom) * height
        draw.ellipse((a - 8, b - 8, a + 8, b + 8), fill="#f8d071", outline="#55350f")
        draw.text((a - 3, b - 6), str(n), font=font(11), fill="#18212a")
    draw.text((531, 526), "Жёлтые точки — места для проверки высадки.", font=font(15), fill="#d8e0ea")
    canvas.save(PREVIEW)


def build(game, sdk):
    NavMesh, WorldMap = load_sdk(sdk)
    check_install(game)
    with TemporaryDirectory(prefix="fcw-archipelago-", dir=ROOT) as temp:
        root = Path(temp)
        scene = root / "baseline"
        scene.mkdir()
        manifest, baseline = baseline_scene(scene, BASE, BASE_REPORT)
        world = WorldMap(str(scene))
        previous_heights = world.heights
        terrain = rewrite_terrain(scene, world)
        original = NavMesh(scene / "navmesh.bin")
        mesh = NavMesh(scene / "navmesh.bin")
        sampler = GroundSampler(world)
        outline, old_cut, perimeter = nearby_face_cut(mesh, sampler)
        faces, details, shores = rebuild_sea(mesh, sampler, outline, old_cut, perimeter)
        verify_route_mesh(original, mesh, faces, outline, perimeter, shores)
        mesh.save(scene / "navmesh.bin")
        readback = NavMesh(scene / "navmesh.bin")
        require(readback.payload() == mesh.payload(), "Could not re-read the island mesh")
        assets, textures = packed_heightmaps(game, world, root)
        draw_islands(previous_heights, world, shores)
        report = {"base_zip_sha256": baseline["archive_sha256"], "islands": shores,
                  "sea_mesh": details, "height_nodes": terrain, "heightmaps": textures,
                  "distance_caches": "existing WSE for movement test", "game_test": "pending"}
        package(ARCHIVE, scene, manifest, "v0.5.1", "ISLANDS TEST", report, assets)
        REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        print(f"{ARCHIVE.name}: {details['land_area']} square units across the rebuilt archipelago")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--sdk", type=Path, required=True)
    parser.add_argument("--game", type=Path, default=GAME)
    args = parser.parse_args()
    build(args.game, args.sdk)
