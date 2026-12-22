"""Rebuild the expanded map using a player's own pinned game and WSE files."""

import argparse
import csv
import hashlib
import json
from pathlib import Path
import re
import shutil
import subprocess
import sys
from tempfile import TemporaryDirectory
from zipfile import ZIP_DEFLATED, ZipFile

from lxml import etree
from build_authored_modules import build as compile_module


SOURCE = Path(__file__).resolve().parent
STAGES = (
    "build_regional_navigation.py",
    "build_coastal_navigation.py",
    "build_seam_navigation.py",
    "build_western_navigation.py",
    "build_vlandian_islands.py",
    "build_seam_audit.py",
    "build_island_landscape.py",
)
MAP_ARCHIVE = "FantasyCalradia-WorldExpansion-0.6.1-islands-landscape.zip"


def build_settlement_census(game, workspace):
    modules = game / "Modules"
    parser = etree.XMLParser(resolve_entities=False, no_network=True)
    sandbox = etree.parse(str(modules / "SandBox/ModuleData/settlements.xml"), parser).getroot()
    dlc = etree.parse(str(modules / "NavalDLC/ModuleData/settlements.xml"), parser).getroot()
    wse = modules / "WarSailsExpanded/ModuleData"
    additions = etree.parse(str(wse / "wse_settlements.xml"), parser).getroot()
    merged = etree.Element("Settlements")
    dlc_by_id = {node.get("id"): node for node in dlc}
    sandbox_ids = {node.get("id") for node in sandbox}
    for node in sandbox:
        merged.append(dlc_by_id[node.get("id")])
    for node in list(dlc):
        if node.get("id") not in sandbox_ids:
            merged.append(node)
    merged.extend(additions)
    transform = etree.XSLT(etree.parse(str(wse / "wse_settlements.xslt"), parser))
    settlements = transform(merged).getroot()
    fields = ("id", "name", "culture", "owner", "posX", "posY")
    with (workspace / "settlement-positions-after-xslt.csv").open("w", encoding="utf-8-sig", newline="") as stream:
        writer = csv.DictWriter(stream, fieldnames=fields)
        writer.writeheader()
        for node in settlements.findall("Settlement"):
            row = {field: node.get(field, "") for field in fields}
            row["name"] = re.sub(r"^\{=[^}]+\}", "", row["name"])
            writer.writerow(row)


def package_world(workspace, destination, game):
    expected = json.loads((SOURCE / "expected-world-members.json").read_text(encoding="utf-8"))
    hashes = {}
    support = SOURCE / "world-support"
    if not support.is_dir():
        raise ValueError("Missing world-support folder")
    binary_member = "Modules/FantasyCalradiaNavigationTools/bin/Win64_Shipping_Client/FantasyCalradia.NavigationTools.dll"
    binary = compile_module(game, "NavigationTools", workspace)
    expected[binary_member] = hashlib.sha256(binary).hexdigest()
    with ZipFile(destination, "w", compression=ZIP_DEFLATED) as result:
        with ZipFile(workspace / MAP_ARCHIVE) as source:
            for member in source.namelist():
                if member in hashes:
                    raise ValueError(f"Duplicate member: {member}")
                data = source.read(member)
                result.writestr(member, data)
                hashes[member] = hashlib.sha256(data).hexdigest()
        for path in sorted(support.rglob("*")):
            if not path.is_file():
                continue
            member = path.relative_to(support).as_posix()
            if member in hashes:
                raise ValueError(f"Duplicate member: {member}")
            data = path.read_bytes()
            result.writestr(member, data)
            hashes[member] = hashlib.sha256(data).hexdigest()
        if binary_member in hashes:
            raise ValueError(f"Duplicate member: {binary_member}")
        result.writestr(binary_member, binary)
        hashes[binary_member] = hashlib.sha256(binary).hexdigest()
    with ZipFile(destination) as result:
        if bad_member := result.testzip():
            raise ValueError(f"Archive CRC error: {bad_member}")
    return {
        "expected_count": len(expected),
        "generated_count": len(hashes),
        "matching_count": sum(expected.get(name) == digest for name, digest in hashes.items()),
        "missing_members": sorted(expected.keys() - hashes.keys()),
        "extra_members": sorted(hashes.keys() - expected.keys()),
        "changed_members": sorted(name for name in hashes.keys() & expected.keys() if hashes[name] != expected[name]),
        "generated_sha256": hashes,
    }


def build(game, sdk, output):
    output.mkdir(parents=True, exist_ok=True)
    with TemporaryDirectory(prefix="fc-world-build-", dir=output) as temp:
        workspace = Path(temp)
        scripts = workspace / "world-expansion"
        shutil.copytree(SOURCE / "world-expansion", scripts)
        build_settlement_census(game, scripts)
        for stage in STAGES:
            print(f"Building {stage}", flush=True)
            subprocess.run([sys.executable, str(scripts / stage), "--game", str(game), "--sdk", str(sdk)], check=True)
        candidate = workspace / "FantasyCalradia-World-0.9.0-LOCAL.zip"
        report = package_world(workspace, candidate, game)
        (output / "world-rebuild-result.json").write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
        if report["missing_members"] or report["extra_members"] or report["changed_members"]:
            raise ValueError("Generated files differ from Beta 0.9.0. See world-rebuild-result.json.")
        final = output / candidate.name
        candidate.replace(final)
        print(f"Verified {report['matching_count']} files: {final}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game", type=Path, required=True)
    parser.add_argument("--sdk", type=Path, required=True)
    parser.add_argument("--out", type=Path, required=True)
    args = parser.parse_args()
    build(args.game.resolve(), args.sdk.resolve(), args.out.resolve())
