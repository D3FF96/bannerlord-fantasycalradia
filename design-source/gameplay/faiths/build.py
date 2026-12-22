"""Build the Fantasy Calradia lore overlay for Faiths of Calradia 1.0.35."""

import argparse
from hashlib import file_digest
import json
from pathlib import Path
import re
from tempfile import TemporaryDirectory
import xml.etree.ElementTree as ET
from zipfile import ZIP_DEFLATED, ZipFile


SOURCE = Path(__file__).resolve().parent
FAITH_FIELDS = {
    "name", "clergy", "place", "place_minor", "place_holy", "priest_name",
    "priest_name_female", "realm_name", "profane_label", "profane_line", "profane_fallen",
    "tenet", "description",
}
GRADES = ("lukewarm", "practising", "devout")
VARIABLE = re.compile(r"\{[A-Z_]+\}")
KEY = re.compile(r"\{=(fc_faith_[A-Za-z_0-9]+)\}")


def require(condition, message):
    if not condition:
        raise ValueError(message)


def load(name):
    return json.loads((SOURCE / name).read_text(encoding="utf-8"))


def xml(node):
    ET.indent(node)
    return ET.tostring(node, encoding="utf-8", xml_declaration=True)


def overlay(stock):
    authored = load("faiths.json")
    prayers = load("prayers.json")
    rights = load("rites_and_sites.json")
    faiths = {node.attrib["id"]: node for node in stock.findall("Faith")}
    require(authored.keys() == faiths.keys(), "Faith IDs differ from the installed 1.0.35 data")
    require(prayers.keys() == {ident for ident, f in faiths.items() if f.findall("Pray")},
            "Faiths with prayers differ from the installed data")
    sites = {node.attrib["settlement"] for node in stock.findall("HolySites/HolySite")}
    require(rights["sites"].keys() == sites, "Holy site IDs differ from the installed data")
    rites = {node.attrib["id"]: node for node in faiths["heavens"].findall("Rite")}
    require(rights["rites"].keys() == rites.keys(), "Imperial rite IDs differ from the installed data")

    root = ET.Element("Faiths")
    localization = ET.Element("base", type="string")
    strings = ET.SubElement(localization, "strings")
    keys = set()

    def translate(key, pair):
        require(isinstance(pair, list) and len(pair) == 2 and all(isinstance(s, str) and s.strip() for s in pair),
                f"Missing bilingual text: {key}")
        english, russian = pair
        require(sorted(VARIABLE.findall(english)) == sorted(VARIABLE.findall(russian)),
                f"Variables differ in English and Russian: {key}")
        key = "fc_faith_" + key
        require(key not in keys, f"Duplicate localization key: {key}")
        keys.add(key)
        ET.SubElement(strings, "string", id=key, text=russian)
        return "{=" + key + "}" + english

    def set_text(node, prefix, fields):
        for field, text in fields.items():
            localized = translate(prefix + "_" + field, text)
            if field == "description":
                node.text = localized
            else:
                node.set(field, localized)

    for ident, fields in authored.items():
        require({"name", "clergy", "description"} <= fields.keys() <= FAITH_FIELDS,
                f"Unexpected fields for {ident}")
        for attr in ("priest_name", "priest_name_female", "realm_name", "profane_line", "profane_fallen"):
            if attr in fields:
                original = faiths[ident].get(attr, "")
                require(set(VARIABLE.findall(original)) <= set(VARIABLE.findall(fields[attr][0])),
                        f"Missing original placeholder in {ident}/{attr}")
        faith = ET.SubElement(root, "Faith", id=ident, change="true")
        set_text(faith, ident, fields)
        if ident == "heavens":
            for rite, data in rights["rites"].items():
                require(data.keys() == {"name", "description"}, f"Invalid rite fields: {rite}")
                attributes = {k: v for k, v in rites[rite].attrib.items() if k != "name"}
                set_text(ET.SubElement(faith, "Rite", attributes), "rite_" + rite, data)
        if ident in prayers:
            slots = [(node.attrib["grade"], node.attrib["n"]) for node in faiths[ident].findall("Pray")]
            require(slots == [(grade, n) for grade in GRADES for n in ("1", "2")],
                    f"Unexpected prayer slots: {ident}")
            faith.set("clear", "Pray")
            for (grade, n), pair in zip(slots, prayers[ident], strict=True):
                ET.SubElement(faith, "Pray", grade=grade, n=n,
                              text=translate(f"{ident}_pray_{grade}_{n}", pair))

    for ident, fields in rights["sites"].items():
        require(fields.keys() == {"name", "relic", "description"}, f"Invalid holy site fields: {ident}")
        set_text(ET.SubElement(root, "HolySite", settlement=ident, change="true"), "site_" + ident, fields)
    references = KEY.findall(ET.tostring(root, encoding="unicode"))
    require(len(references) == len(keys) and set(references) == keys, "Localization references do not match")
    return root, localization


def build(game, out):
    modules = game / "Modules"
    for ident, expected in (("Native", "v1.5.7"), ("NavalDLC", "v1.3.7"), ("FaithsOfCalradia", "v1.0.35")):
        manifest = ET.parse(modules / ident / "SubModule.xml").getroot()
        require(manifest.find("Version").get("value") == expected, f"Expected {ident} {expected}")
    official_faiths = ET.parse(modules / "FaithsOfCalradia/ModuleData/faiths.xml").getroot()
    extra, russian = overlay(official_faiths)
    manifest_path = SOURCE / "SubModule.xml"
    manifest = ET.parse(manifest_path).getroot()
    ident = manifest.find("Id").get("value")
    version = manifest.find("Version").get("value").removeprefix("v")
    language = ET.Element("LanguageData", id="Русский")
    ET.SubElement(language, "LanguageFile", xml_path="RU/fc_faiths_ru.xml")
    contents = {
        "SubModule.xml": manifest_path.read_bytes(),
        "ModuleData/faiths_extra.xml": xml(extra),
        "ModuleData/Languages/RU/language_data.xml": xml(language),
        "ModuleData/Languages/RU/fc_faiths_ru.xml": xml(russian),
    }

    out.mkdir(parents=True, exist_ok=True)
    package = out / f"{ident}-{version}.zip"
    prefix = f"Modules/{ident}/"
    with TemporaryDirectory(prefix="fc-faiths-", dir=out) as temp:
        draft = Path(temp) / package.name
        with ZipFile(draft, "w", compression=ZIP_DEFLATED) as archive:
            for path, data in contents.items():
                archive.writestr(prefix + path, data)
        with ZipFile(draft) as archive:
            require(archive.testzip() is None and set(archive.namelist()) == {prefix + path for path in contents},
                    "ZIP contents do not match the module layout")
            for path in archive.namelist():
                ET.fromstring(archive.read(path))
        draft.replace(package)
    with package.open("rb") as stream:
        print(f"{package}  SHA256 {file_digest(stream, 'sha256').hexdigest()}")
    print(f"{len(extra.findall('Faith'))} faiths, {len(extra.findall('Faith/Rite'))} rites, "
          f"{len(extra.findall('HolySite'))} holy sites, {len(extra.findall('Faith/Pray'))} prayers, "
          f"{len(russian.findall('strings/string'))} localized entries")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game", type=Path, required=True)
    parser.add_argument("--out", type=Path, default=SOURCE.parent / "packages")
    args = parser.parse_args()
    build(args.game.resolve(), args.out.resolve())
