"""Build a local Vortex package from Nexus file 62044 and installed Bannerlord 1.5.7."""

import argparse
from hashlib import file_digest
import json
from pathlib import Path
import subprocess
from tempfile import TemporaryDirectory
import xml.etree.ElementTree as ET
from zipfile import ZIP_DEFLATED, ZipFile


SOURCE_SHA256 = "20452c8c81755057f2ce814612b62a22edb69a803b0cf00a6037deace862b783"
ARCHIVE_ROOT = Path("New_Race_NewUnderwear")
BASE = ARCHIVE_ROOT / "New_Race_Base" / "New_Race"
PRESET = ARCHIVE_ROOT / "VanillaBody_CustomWeight" / "New_Race"
ZIP_ROOT = "Modules/New_Race/"
OUTPUT_NAME = "NewRace-1.4.5-BL1.5.7-VanillaBody-CustomWeight-local-r4.zip"
ASSET_SOURCES_MARKER = "AssetSources/README.txt"
LEGACY_NATIVE_SPRITES = "GUI/NativeSpriteData.xml"
ELF_SKIN = "ModuleData/skins-elf.xml"
BLUE_ELF_POINTS = (
    "0.3, 0.4, 0.5", "0.2, 0.3, 0.4", "0.1, 0.2, 0.3",
    "0.3, 0.4, 0.4", "0.2, 0.3, 0.3", "0.1, 0.2, 0.2",
)
WOOD_ELF_POINTS = (
    "0.97, 0.88, 0.79", "0.91, 0.81, 0.68", "0.84, 0.74, 0.61",
    "0.76, 0.64, 0.49", "0.68, 0.54, 0.39", "0.58, 0.45, 0.32",
)


def sha256(path):
    with path.open("rb") as stream:
        return file_digest(stream, "sha256").hexdigest()


def xml(path):
    return ET.parse(path).getroot()


def module_version(path):
    return xml(path / "SubModule.xml").find("Version").attrib["value"]


def module_files(path):
    return {
        file.relative_to(path).as_posix(): file
        for file in path.rglob("*")
        if file.is_file() and file.suffix.lower() not in {".ptemp", ".rtemp"}
    }


def adapt_actions(files, native):
    stock_sets = {entry.attrib["id"] for entry in xml(native / "action_sets.xml").findall("action_set")}
    generated = {}
    race_ids = []
    removed_native_duplicates = 0
    registered_aliases = set()
    for path in sorted(files):
        if not path.startswith("ModuleData/action_sets-") or not path.endswith(".xml"):
            continue
        variant = Path(path).stem.split("-", 1)[1]
        skin = xml(files[f"ModuleData/skins-{variant}.xml"])
        race = skin.find("race").attrib["id"]
        race_ids.append(race)
        aliases = ET.Element("action_sets")
        for old_set in xml(files[path]).findall("action_set"):
            identifier = old_set.attrib["id"]
            if identifier in stock_sets:
                removed_native_duplicates += 1
                continue
            native_id = identifier.replace(f"as_{race}_", "as_human_", 1)
            if native_id not in stock_sets or identifier in registered_aliases:
                raise ValueError(f"Invalid animation mapping {identifier} -> {native_id}")
            # All seven presets use the human skeleton. Keep each race ID while
            # inheriting the matching current action set and its War Sails animations.
            ET.SubElement(aliases, "action_set", id=identifier, base_set=native_id)
            registered_aliases.add(identifier)
        ET.indent(aliases)
        generated[path] = ET.tostring(aliases, encoding="utf-8", xml_declaration=True)
    if len(set(race_ids)) != 7 or len(generated) != 7:
        raise ValueError(f"Expected seven distinct New Race IDs, found {race_ids}")
    return generated, race_ids, len(registered_aliases), removed_native_duplicates


def adapt_elf_skin(path):
    parser = ET.XMLParser(target=ET.TreeBuilder(insert_comments=True))
    root = ET.parse(path, parser=parser).getroot()
    variants = root.findall("race[@id='elf']/skin")
    if len(variants) != 10:
        raise ValueError("Unexpected elf skin variant count")
    for variant in variants:
        points = variant.findall("skin_color_gradient_points/skin_color_gradient_point")
        if len(points) != 30 or tuple(point.get("point") for point in points[:6]) != BLUE_ELF_POINTS:
            raise ValueError(f"Unexpected elf palette for {variant.get('name')}")
        # Keep the palette positions and mesh references used by existing faces.
        for point, replacement in zip(points[:6], WOOD_ELF_POINTS):
            point.set("point", replacement)
        for face in variant.findall("face_textures/face_texture"):
            if face.get("color") == "0xFFCAD3E0":
                face.set("color", "0xFFFFFFFF")
    return ET.tostring(root, encoding="utf-8", xml_declaration=True), len(variants)


def verify_zip(path, filenames):
    with ZipFile(path) as package:
        expected = {ZIP_ROOT + name for name in filenames}
        if len(package.namelist()) != len(expected) or set(package.namelist()) != expected:
            raise ValueError("The ZIP does not contain the selected module layout")
        if not package.read(ZIP_ROOT + ASSET_SOURCES_MARKER):
            raise ValueError("Vortex needs a file to deploy the AssetSources directory")
        if ZIP_ROOT + LEGACY_NATIVE_SPRITES in expected:
            raise ValueError("New Race must use the installed game's Native sprite atlases")
        if bad_entry := package.testzip():
            raise ValueError(f"ZIP CRC check failed: {bad_entry}")
        for member in sorted(expected):
            if Path(member).suffix.lower() in {".xml", ".xslt", ".mbproj"}:
                ET.fromstring(package.read(member))


def build(source, game, sevenzip, out):
    if sha256(source) != SOURCE_SHA256:
        raise ValueError("Expected the original New Race 1.4.5 archive from Nexus, file 62044")
    modules = game / "Modules"
    game_version = module_version(modules / "Native")
    dlc_version = module_version(modules / "NavalDLC")
    if (game_version, dlc_version) != ("v1.5.7", "v1.3.7"):
        raise ValueError(f"Expected Bannerlord 1.5.7 and War Sails 1.3.7, found {game_version}, {dlc_version}")

    out.mkdir(parents=True, exist_ok=True)
    destination = out / OUTPUT_NAME
    with TemporaryDirectory(prefix="new-race-1.5.7-", dir=out) as temporary:
        staging = Path(temporary)
        subprocess.run(
            [str(sevenzip), "x", "-bd", "-bso0", "-bsp0", "-y", f"-o{staging}", str(source),
             str(BASE), str(PRESET)],
            check=True,
        )
        files = module_files(staging / BASE)
        files.update(module_files(staging / PRESET))
        # The donor's copy describes older packing coordinates for Native UI sheets.
        # Keep the FaceGen prefab, which uses sprites available in Bannerlord 1.5.7.
        files.pop(LEGACY_NATIVE_SPRITES)
        # The original 7z has an empty AssetSources directory. Bannerlord uses
        # it to select loose Assets; Vortex deploys files, so keep it nonempty.
        marker = staging / "asset-sources-readme.txt"
        marker.write_text("Keep this directory for Bannerlord's loose Assets loader.\n", encoding="utf-8")
        files[ASSET_SOURCES_MARKER] = marker
        module = xml(files["SubModule.xml"])
        if module.find("Id").attrib["value"] != "New_Race":
            raise ValueError("Unexpected module ID in the selected preset")
        declared = {f.attrib["name"] for f in xml(files["ModuleData/project.mbproj"]).findall("file")}
        declared.update(f"ModuleData/{node.attrib['path']}.xml" for node in module.iter("XmlName"))
        declared.add("bin/Win64_Shipping_Client/New_Race.dll")
        if missing := declared - files.keys():
            raise ValueError(f"Incomplete module: {sorted(missing)}")
        generated, races, alias_count, duplicate_count = adapt_actions(files, modules / "Native/ModuleData")
        generated[ELF_SKIN], elf_skin_variants = adapt_elf_skin(files[ELF_SKIN])
        temporary_zip = staging / OUTPUT_NAME
        with ZipFile(temporary_zip, "w", compression=ZIP_DEFLATED, compresslevel=1) as package:
            for name, file in sorted(files.items()):
                if name in generated:
                    package.writestr(ZIP_ROOT + name, generated[name])
                else:
                    package.write(file, ZIP_ROOT + name)
        verify_zip(temporary_zip, files)
        report = {
            "nexus_file_id": 62044,
            "source_archive_sha256": SOURCE_SHA256,
            "bannerlord": game_version,
            "war_sails": dlc_version,
            "body_preset": PRESET.parent.name,
            "module_id": "New_Race",
            "race_ids": races,
            "animation_alias_count": alias_count,
            "removed_native_action_set_duplicates": duplicate_count,
            "archive_member_count": len(files),
            "asset_tpac_files": sum(name.lower().endswith(".tpac") for name in files),
            "rdc_files": sum(name.lower().endswith(".rdc") for name in files),
            "loose_assets_marker": ASSET_SOURCES_MARKER,
            "excluded_legacy_ui_catalog": LEGACY_NATIVE_SPRITES,
            "warm_elf_skin_variants": elf_skin_variants,
            "dll_sha256": sha256(files["bin/Win64_Shipping_Client/New_Race.dll"]),
            "package_name": OUTPUT_NAME,
            "package_sha256": sha256(temporary_zip),
            "sandbox_tested": False,
        }
        temporary_zip.replace(destination)
    (out / "new-race-validation.json").write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    print(destination)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path)
    parser.add_argument("--game", type=Path, required=True)
    parser.add_argument("--sevenzip", type=Path, required=True)
    parser.add_argument("--out", type=Path, default=Path(__file__).with_name("local"))
    args = parser.parse_args()
    build(args.source.resolve(), args.game.resolve(), args.sevenzip.resolve(), args.out.resolve())
