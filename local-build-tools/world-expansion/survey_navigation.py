"""Survey unmeshed terrain in WSE and draw a map for the Aserai playtest."""
import argparse
from collections import deque
import csv
import json
import math
from pathlib import Path
import xml.etree.ElementTree as ET

import numpy as np
from PIL import Image, ImageDraw, ImageFont

from build_navigation_probe import GAME, ROOT, check_install, load_sdk


RESOLUTION = 768
MIN_HEIGHT = 1.5
MAX_GRADE = 0.6
MIN_COMPONENT_CELLS = 120
# Native TerrainType values that normally allow dry-land travel.
DRY_GROUPS = (1, 2, 3, 4, 5, 6, 13, 14, 15, 16, 17, 20)


def settlement_positions():
    with (ROOT / "settlement-positions-after-xslt.csv").open(encoding="utf-8-sig") as source:
        return [
            (row["name"], float(row["posX"]), float(row["posY"]))
            for row in csv.DictReader(source) if row["posX"] and row["posY"]
        ]


def map_bounds(scene):
    entities = ET.parse(scene / "scene.xscene").find("entities")
    return tuple(
        tuple(float(v) for v in entities.find(f"./game_entity[@name='{key}']/transform").get("position").split(",")[:2])
        for key in ("border_min", "border_max")
    )


def cardinal_neighbors(row, col, height, width):
    if row > 0:
        yield row - 1, col
    if row + 1 < height:
        yield row + 1, col
    if col > 0:
        yield row, col - 1
    if col + 1 < width:
        yield row, col + 1


def classify_components(eligible, groups, xs, ys, settlements):
    pending = eligible.copy()
    records = []
    palette = np.zeros(eligible.shape, dtype=np.uint8)
    dry = np.isin(groups, DRY_GROUPS)
    height, width = eligible.shape
    for seed in zip(*np.nonzero(eligible)):
        if not pending[seed]:
            continue
        pending[seed] = False
        queue = deque([seed])
        cells = [seed]
        land_border = set()
        river_or_sea_border = False
        while queue:
            row, col = queue.popleft()
            for rc in cardinal_neighbors(row, col, height, width):
                if pending[rc]:
                    pending[rc] = False
                    queue.append(rc)
                    cells.append(rc)
                elif dry[rc]:
                    land_border.add(rc)
                elif groups[rc] in (11, 18, 19, 25):
                    river_or_sea_border = True
        if len(cells) < MIN_COMPONENT_CELLS:
            continue
        rows, cols = tuple(np.asarray(cells).T)
        palette[rows, cols] = 1 if land_border else 2
        center = float(xs[cols].mean()), float(ys[rows].mean())
        closest = sorted(settlements, key=lambda site: math.hypot(site[1] - center[0], site[2] - center[1]))
        records.append({
            "cells": len(cells),
            "estimated_area_map_units_squared": round(len(cells) * (xs[1] - xs[0]) * (ys[1] - ys[0])),
            "center_xy": [round(v, 1) for v in center],
            "bounds_xy": [[round(float(values.min()), 1), round(float(values.max()), 1)]
                          for values in (xs[cols], ys[rows])],
            "samples_touching_land_mesh": len(land_border),
            "samples_touching_river_or_sea_mesh": river_or_sea_border,
            "closest_settlements_to_center": [site[0] for site in closest[:3]],
            "contains_aserai_probe": bool(np.any((np.abs(xs[cols] - 475) < 2) & (np.abs(ys[rows] - 56) < 2))),
        })
    records.sort(key=lambda record: -record["cells"])
    return records, palette


def font(size):
    return ImageFont.truetype("segoeui.ttf", size)


def terrain_colors(heights, types):
    shade = np.clip((heights - 1.5) * 2, 0, 55)[..., None]
    rgb = np.clip(np.array([123, 103, 79]) + shade, 0, 255).astype(np.uint8)
    rgb[heights < MIN_HEIGHT] = [48, 71, 92]
    rgb[np.isin(types, DRY_GROUPS)] = [112, 133, 115]
    rgb[np.isin(types, (11, 18, 19, 22, 25))] = [50, 99, 129]
    rgb[types == 7] = [91, 84, 80]
    return rgb


def draw_overview(heights, types, components, bounds, size):
    rgb = terrain_colors(heights, types)
    rgb[components == 1] = [225, 184, 108]
    rgb[components == 2] = [182, 137, 198]
    rgb = Image.fromarray(rgb[::-1]).resize((768, 768))
    canvas = Image.new("RGB", (810, 895), "#19212b")
    canvas.paste(rgb, (21, 53))
    draw = ImageDraw.Draw(canvas)
    draw.text((21, 13), "WarSailsExpanded — обзор границ навигации", font=font(23), fill="#f4f0e7")
    def point(x, y):
        return round(21 + x / size[0] * 768), round(53 + (1 - y / size[1]) * 768)
    (x_min, y_min), (x_max, y_max) = bounds
    draw.rectangle([point(x_min, y_max), point(x_max, y_min)], outline="#e0e0e0", width=1)
    x, y = point(475, 56)
    draw.ellipse((x - 5, y - 5, x + 5, y + 5), outline="#ffffff", width=2)
    draw.text((x + 9, y - 22), "Аскар, тест 3", font=font(15), fill="#ffffff",
              stroke_width=2, stroke_fill="#19212b")
    items = (("#708573", "Сухопутная сетка"), ("#e1b86c", "Кандидаты у сетки"),
             ("#b689c6", "Отдельные кандидаты"))
    for index, (color, label) in enumerate(items):
        x = 21 + index * 245
        draw.rectangle((x, 838, x + 15, 853), fill=color)
        draw.text((x + 22, 833), label, font=font(17), fill="#f4f0e7")
    draw.text((21, 863), "Контур обозначает границы сцены. Цветные участки требуют проверки в игре.",
              font=font(15), fill="#cbd1d8")
    canvas.save(ROOT / "navigation-overview.png")


def draw_probe(heights, types, size, probe, settlements):
    bounds = (370, 510, 36, 130)
    left, right, bottom, top = bounds
    width, height = 910, 610
    rows, cols = heights.shape
    x_idx = np.clip(np.round(np.linspace(left, right, width) / size[0] * cols - 0.5).astype(int), 0, cols - 1)
    y_idx = np.clip(np.round(np.linspace(top, bottom, height) / size[1] * rows - 0.5).astype(int), 0, rows - 1)
    region = terrain_colors(heights[np.ix_(y_idx, x_idx)], types[np.ix_(y_idx, x_idx)])
    canvas = Image.new("RGB", (950, 720), "#19212b")
    canvas.paste(Image.fromarray(region), (20, 51))
    draw = ImageDraw.Draw(canvas)
    draw.text((20, 12), "Южнее Аскара — сухопутный проход для теста 3", font=font(23), fill="#f4f0e7")
    def point(x, y):
        return round(20 + (x - left) / (right - left) * width), round(51 + (top - y) / (top - bottom) * height)
    a, b = probe["origin_xyz"]
    c, d = probe["polygon_vertices_xyz"][-2:]
    draw.polygon([point(*v[:2]) for v in (a, b, d, c)], fill="#f8d071", outline="#fff4de", width=2)
    names = {"Askar": "Аскар", "Zafarin": "Зафарин"}
    for label, x, y in settlements:
        if label not in names:
            continue
        sx, sy = point(x, y)
        draw.ellipse((sx - 4, sy - 4, sx + 4, sy + 4), fill="#ffffff")
        draw.text((sx + 9, sy - 19), names[label], font=font(19), fill="#ffffff", stroke_width=2, stroke_fill="#19212b")
    x, y = point(*probe["destination_xy"])
    draw.line((x + 7, y, x + 101, y - 36), width=2, fill="#ffffff")
    draw.text((x + 109, y - 48), "Цель движения", font=font(18), fill="#ffffff",
              stroke_width=2, stroke_fill="#19212b")
    draw.text((20, 673), "Жёлтая полоса — новая сетка. Синий цвет — река и водная навигация.",
              font=font(17), fill="#cbd1d8")
    canvas.save(ROOT / "navigation-test3-map.png")


def run(game, sdk):
    _, WorldMap = load_sdk(sdk)
    from worldmap import resample

    _, scene = check_install(game)
    world = WorldMap(str(scene))
    width, height = world.size
    xs = (np.arange(RESOLUTION) + 0.5) * (width / RESOLUTION)
    ys = (np.arange(RESOLUTION) + 0.5) * (height / RESOLUTION)
    heights = resample(world.heights, xs[0] / world.cell, xs[-1] / world.cell,
                       ys[0] / world.cell, ys[-1] / world.cell, RESOLUTION, RESOLUTION)
    groups = world.terrain_types(RESOLUTION)
    y_grade, x_grade = np.gradient(heights, height / RESOLUTION, width / RESOLUTION)
    bounds = map_bounds(scene)
    low, high = bounds
    inside = ((xs[None, :] >= low[0]) & (xs[None, :] <= high[0])
              & (ys[:, None] >= low[1]) & (ys[:, None] <= high[1]))
    eligible = (groups == 0) & inside & (heights >= MIN_HEIGHT) & (np.hypot(x_grade, y_grade) <= MAX_GRADE)
    settlements = settlement_positions()
    records, palette = classify_components(eligible, groups, xs, ys, settlements)
    probe = json.loads((ROOT / "navigation-test3-validation.json").read_text(encoding="utf-8"))["probe"]
    draw_probe(heights, groups, world.size, probe, settlements)
    draw_overview(heights, groups, palette, bounds, world.size)
    report = {
        "purpose": "Terrain candidates for inspection; land by height only, not confirmation of walkability or shoreline",
        "resolution": RESOLUTION,
        "terrain_min_height_map_units": MIN_HEIGHT,
        "max_grade": MAX_GRADE,
        "min_component_cells": MIN_COMPONENT_CELLS,
        "regions": records,
    }
    (ROOT / "navigation-survey.json").write_text(json.dumps(report, indent=2, ensure_ascii=False) + "\n",
                                                 encoding="utf-8")
    print(f"{len(records)} candidate regions; {sum(r['samples_touching_land_mesh'] > 0 for r in records)} touch land mesh")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--sdk", required=True, type=Path)
    parser.add_argument("--game", type=Path, default=GAME)
    args = parser.parse_args()
    run(args.game, args.sdk)
