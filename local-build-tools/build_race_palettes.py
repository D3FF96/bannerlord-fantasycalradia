"""Generate local skin variants from the user's installed New Race dependency."""

import argparse
from copy import deepcopy
from pathlib import Path
import xml.etree.ElementTree as ET
from zipfile import ZIP_DEFLATED, ZipFile


MODULE = "FantasyCalradiaRacePalettes"
ALIASES = {
    "fc_northern_orc": ("orc", (0.72, 0.81, 0.94), (0.92, 0.97, 1.00), "0xFFDCEAFF"),
    "fc_amber_demon": ("demon", (0.53, 0.27, 0.07), (0.91, 0.65, 0.31), None),
    "fc_high_elf": ("elf", (0.63, 0.43, 0.31), (1.00, 0.90, 0.76), "0xFFFFE9CF"),
    "fc_dark_elf": ("elf", (0.27, 0.26, 0.40), (0.65, 0.60, 0.76), "0xFFC5BBE2"),
}
EXTRA_APPEARANCE = {
    "hair_meshes": {"hair_male_g_d", "hair_male_g_k", "hair_male_g_l", "hair_male_g_p", "hair_male_h_a",
                    "hair_male_h_b", "hair_male_h_c", "female_hair_z_e", "female_hair_z_f", "female_hair_z_g",
                    "female_hair_z_h", "female_hair_z_i"},
    "eyebrow_meshes": {"male_eyebrow_2", "male_eyebrow_5", "male_eyebrow_8", "female_eyebrow_2",
                       "female_eyebrow_4", "female_eyebrow_6"},
}


def xml(root):
    ET.indent(root)
    return ET.tostring(root, encoding="utf-8", xml_declaration=True)


def module_data(game, module=MODULE, donor_module=None):
    modules = game / "Modules"
    donor = (donor_module or modules / "New_Race") / "ModuleData"
    if ET.parse(donor.parent / "SubModule.xml").find("Version").get("value") != "v1.4.5":
        raise ValueError("This generator expects the current New Race 1.4.5 dependency")

    manifest = ET.Element("Module")
    for key, value in (("Name", "Fantasy Calradia - Local Race Palettes"), ("Id", module), ("Version", "v0.1.0"),
                       ("SingleplayerModule", "true"), ("MultiplayerModule", "false")):
        ET.SubElement(manifest, key, value=value)
    dependencies = ET.SubElement(manifest, "DependedModules")
    order = ET.SubElement(manifest, "DependedModuleMetadatas")
    for dependency in ("Native", "SandBoxCore", "Sandbox", "New_Race"):
        ET.SubElement(dependencies, "DependedModule", Id=dependency)
        ET.SubElement(order, "DependedModuleMetadata", id=dependency, order="LoadBeforeThis")
    ET.SubElement(manifest, "SubModules")
    entries = ET.SubElement(manifest, "Xmls")
    for kind, filename in (("Monsters", "fc_race_monsters"),):
        node = ET.SubElement(entries, "XmlNode")
        ET.SubElement(node, "XmlName", id=kind, path=filename)
        modes = ET.SubElement(node, "IncludedGameTypes")
        for mode in ("Campaign", "CampaignStoryMode"):
            ET.SubElement(modes, "GameType", value=mode)

    solution = ET.Element("base", type="solution")
    for key, path in (("outputDirectory", "../MBModule/MBModule/"), ("XMLDirectory", "../WOTS/Modules/" + module + "/"),
                      ("ModuleAssemblyDirectory", "../WOTS/bin/")):
        ET.SubElement(solution, key).text = path
    for identifier, filename, kind in (("soln_skins", "fc_race_skins", "skin"),
                                       ("soln_monsters", "fc_race_monsters", "monster"),
                                       ("soln_action_sets", "fc_race_actions", "action_set")):
        ET.SubElement(solution, "file", id=identifier, name=f"ModuleData/{filename}.xml", type=kind)

    skins = ET.Element("skins")
    monsters = ET.Element("Monsters")
    actions = ET.Element("action_sets")
    human = {node.get("name"): node for node in
             ET.parse(modules / "Native/ModuleData/skins.xml").findall("./race[@id='human']/skin")}
    for alias, (race, dark, light, tint) in ALIASES.items():
        source = ET.parse(donor / f"skins-{race}.xml").find(f"./race[@id='{race}']")
        if source is None or len(source.findall("skin")) != 10:
            raise ValueError(f"Unexpected skin templates for {race}")
        source.set("id", alias)
        for profile in source.findall("skin"):
            name = profile.get("name")
            if name in {"man", "woman"}:
                for section, allowed in EXTRA_APPEARANCE.items():
                    target = profile.find(section)
                    existing = {mesh.get("name") for mesh in target}
                    target.extend(deepcopy(mesh) for mesh in human[name].find(section)
                                  if mesh.get("name") in allowed - existing)
            points = profile.findall("./skin_color_gradient_points/skin_color_gradient_point")
            if len(points) < 2:
                raise ValueError(f"Missing gradient for {race}")
            for index, point in enumerate(points):
                position = index / (len(points) - 1)
                point.set("point", ", ".join(f"{high + (low - high) * position:.4f}"
                                            for low, high in zip(dark, light, strict=True)))
            if tint is not None:
                faces = profile.findall("./face_textures/face_texture")
                if not faces:
                    raise ValueError(f"Missing {alias} face textures for {profile.get('name')}")
                for face in faces:
                    face.set("color", tint)
        skins.append(source)

        for monster in ET.parse(donor / f"monsters-{race}.xml").getroot().findall("Monster"):
            base = monster.get("id")
            if base != race and not base.startswith(race + "_"):
                raise ValueError(f"Unexpected monster {base}")
            ET.SubElement(monsters, "Monster", id=alias + base[len(race):], base_monster=base)

        for action in ET.parse(donor / f"action_sets-{race}.xml").getroot().findall("action_set"):
            base = action.get("id")
            if not base.startswith("as_" + race + "_"):
                raise ValueError(f"Unexpected action set {base}")
            ET.SubElement(actions, "action_set", id="as_" + alias + base[len(race) + 3:], base_set=base)

    titles = {"fc_northern_orc": ("Northern Orc", "Северный орк"), "fc_amber_demon": ("Amber Demon", "Янтарный демон"),
              "fc_high_elf": ("High Elf", "Высший эльф"), "fc_dark_elf": ("Dark Elf", "Тёмный эльф")}
    russian = ET.Element("base", type="string")
    strings = ET.SubElement(russian, "strings")
    languages = ET.Element("LanguageData", id="Русский", name="Русский", subtitle_extension="ru",
                           supported_iso="ru,rus,ru-ru,ru-md", under_development="false",
                           text_processor="TaleWorlds.Localization.TextProcessor.LanguageProcessors.RussianTextProcessor")
    ET.SubElement(languages, "LanguageFile", xml_path="RU/fc_race_names_ru.xml")
    for alias, (_, ru) in titles.items():
        key = alias + "_title"
        ET.SubElement(strings, "string", id=key, text=ru)

    return {"SubModule.xml": manifest, "ModuleData/project.mbproj": solution, "ModuleData/fc_race_skins.xml": skins,
            "ModuleData/fc_race_monsters.xml": monsters, "ModuleData/fc_race_actions.xml": actions,
            "ModuleData/Languages/RU/language_data.xml": languages,
            "ModuleData/Languages/RU/fc_race_names_ru.xml": russian}


def build(game, out):
    data = module_data(game)
    out.mkdir(parents=True, exist_ok=True)
    package = out / f"{MODULE}-0.1.0-local.zip"
    with ZipFile(package, "w", compression=ZIP_DEFLATED) as archive:
        for name, root in data.items():
            archive.writestr(f"Modules/{MODULE}/{name}", xml(root))
    with ZipFile(package) as archive:
        if archive.testzip() is not None or len(archive.namelist()) != len(data):
            raise ValueError("Invalid archive")
        for member in archive.namelist():
            ET.fromstring(archive.read(member))
    print(package)


if __name__ == "__main__":
    args = argparse.ArgumentParser(description=__doc__)
    args.add_argument("--game", type=Path, required=True)
    args.add_argument("--out", type=Path, default=Path(__file__).resolve().parent / "local")
    options = args.parse_args()
    build(options.game.resolve(), options.out.resolve())
