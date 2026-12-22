import argparse
from collections import Counter
from pathlib import Path
import re
import xml.etree.ElementTree as ET
from xml.sax.saxutils import quoteattr

from adornian_ru import NAMES
from female_troops_ru import ENGLISH_RENAMES, MCM, TROOPS
from master_smith_ru import STRINGS
from sotor_names import BOOK_VALUES, INGREDIENTS, RARITY, RELICS, RELIC_GEAR, enchant_title


TAG = re.compile(r"\{=([^}]+)}(.*)", re.DOTALL)
VARIABLE = re.compile(r"\{[A-Z_][A-Z_0-9]*}")


def read(path):
    return path.read_text(encoding="utf-8-sig")


def emit(output, relative, xml):
    ET.fromstring(xml)
    target = output / relative
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(xml, encoding="utf-8", newline="\n")


def get_strings(path):
    result = {}
    for entry in ET.parse(path).findall(".//string"):
        key = entry.attrib["id"]
        if key in result:
            raise ValueError(f"{path}: duplicate key {key}")
        result[key] = entry.attrib["text"]
    return result


def russian_files(output, module, filename, strings):
    relative = Path(module) / "ModuleData/Languages/RU"
    emit(output, relative / "language_data.xml", f"""<?xml version="1.0" encoding="utf-8"?>
<LanguageData id="Русский" name="Русский" subtitle_extension="ru" supported_iso="ru,rus,ru-ru,ru-md" under_development="false" text_processor="TaleWorlds.Localization.TextProcessor.LanguageProcessors.RussianTextProcessor">
  <LanguageFile xml_path="RU/{filename}" />
</LanguageData>
""")
    emit(output, relative / filename, language_document(strings))


def language_document(strings):
    lines = [f'    <string id={quoteattr(key)} text={quoteattr(value)} />'
             for key, value in sorted(strings.items())]
    return ('<?xml version="1.0" encoding="utf-8"?>\n<base type="string">\n'
            '  <tags><tag language="Русский" /></tags>\n  <strings>\n' +
            "\n".join(lines) + '\n  </strings>\n</base>\n')


def check_translation(english, russian):
    if english.keys() != russian.keys():
        raise ValueError(f"Missing keys {english.keys() - russian.keys()}, unexpected keys {russian.keys() - english.keys()}")
    for key, text in english.items():
        if Counter(VARIABLE.findall(text)) != Counter(VARIABLE.findall(russian[key])):
            raise ValueError(f"{key}: translation modifies substitutions")


def rewrite_elements(xml, tag, identifier, updates):
    seen = set()

    def update(match):
        elem = match[0]
        found = re.search(rf'\b{identifier}\s*=\s*"([^"]+)"', elem)
        if found is None or found[1] not in updates:
            return elem
        key = found[1]
        if key in seen:
            raise ValueError(f"Duplicate {identifier} {key}")
        seen.add(key)
        for attribute, value in updates[key].items():
            elem, count = re.subn(rf'\b{attribute}\s*=\s*"[^"]*"',
                                  lambda _: f"{attribute}={quoteattr(str(value), {chr(34): '&quot;'})}",
                                  elem, count=1)
            if count != 1:
                raise ValueError(f"Missing {attribute} in {key}")
        return elem

    result = re.sub(rf"<{tag}\b[^>]*>", update, xml)
    if seen != updates.keys():
        raise ValueError(f"Could not edit {updates.keys() - seen}")
    return result


def female(modules, output):
    module = "FemaleTroopsAndBandits"
    data = Path(module) / "ModuleData"
    english, russian = {}, {}
    for path in sorted((modules / data).glob("*.xml")):
        updates = {}
        for node in ET.parse(path).getroot():
            if node.tag not in ("NPCCharacter", "Item"):
                continue
            unit = node.attrib["id"]
            _, name = TAG.fullmatch(node.attrib["name"]).groups()
            name = ENGLISH_RENAMES.get(unit, name)
            key = "fc_ftr_name_" + unit.replace("-", "_")
            if key in english:
                raise ValueError(f"Duplicate female troop name key {key}")
            english[key] = name
            russian[key] = TROOPS[unit]
            updates[unit] = {"name": "{=" + key + "}" + name}
        if updates:
            tag = "Item" if path.name == "ftr_items.xml" else "NPCCharacter"
            emit(output, data / path.name, rewrite_elements(read(path), tag, "id", updates))

    if len(english) != len(TROOPS):
        raise ValueError(f"Used {len(english)} of {len(TROOPS)} female troop and item translations")
    names_count = len(english)
    english.update(get_strings(modules / data / "Languages/EN/ftr_strings_en.xml"))
    russian.update({f"ftr_mcm_{key}": text for key, text in MCM.items()})
    check_translation(english, russian)
    russian_files(output, module, "ftr_strings_ru.xml", russian)
    print(f"{module}: {names_count} troop/item names and {len(MCM)} MCM strings")


def master_smith(modules, output):
    module = "MasterSmith"
    english = get_strings(modules / module / "ModuleData/Languages/EN/std_module_strings_xml.xml")
    # All four bundled DLL call sites set PRICE only. GOLD occurs in the older XML template.
    english["MS_NOT_ENOUGH_GOLD"] = "Not enough gold! (Need {PRICE})"
    russian = {"MS_" + key: text for key, text in STRINGS.items()}
    check_translation(english, russian)
    russian_files(output, module, "master_smith_ru.xml", russian)
    print(f"{module}: {len(russian)} strings")


def adornian(modules, output):
    module = "adornian_armory"
    relative = Path(module) / "ModuleData/items.xml"
    path = modules / relative
    edits, english, russian = {}, {}, {}
    for item in ET.parse(path).getroot().findall("Item"):
        item_id = item.attrib["id"]
        key = "fc_adornian_" + item_id
        match = TAG.fullmatch(item.attrib["name"])
        name = match[2] if match else item.attrib["name"]
        english[key] = name
        russian[key] = NAMES[item_id.removeprefix("adr_")]
        edits[item_id] = {"name": "{=" + key + "}" + name}
    if len(russian) != len(NAMES):
        raise ValueError(f"{module}: used {len(russian)} of {len(NAMES)} translations")
    check_translation(english, russian)
    emit(output, relative, rewrite_elements(read(path), "Item", "id", edits))
    russian_files(output, module, "adornian_ru.xml", russian)
    print(f"{module}: {len(russian)} item names")


def sotor_gear(modules, output, data, russian):
    seen = set()
    count = 0
    for filename in ("sotor_skeleton_armors_tiers.xml", "sotor_skeleton_weapons_full.xml", "sotor_skeleton_mounts.xml"):
        relative = data / "items" / filename
        path = modules / relative
        edits = {"Item": {}, "CraftedItem": {}}
        for node in ET.parse(path).getroot():
            key, original = TAG.fullmatch(node.attrib["name"]).groups()
            name, _, variant = original.rpartition(" ")
            prefix = name if variant.isdecimal() else original
            if prefix not in RELIC_GEAR:
                continue
            en, ru = RELIC_GEAR[prefix]
            if variant.isdecimal():
                roman = ("I", "II", "III", "IV")[int(variant) - 1]
                en += f" ({roman})"
                ru += f" ({roman})"
            edits[node.tag][node.attrib["id"]] = {"name": "{=" + key + "}" + en}
            russian[key] = ru
            seen.add(prefix)
            count += 1
        data_xml = read(path)
        for tag, replacements in edits.items():
            if replacements:
                data_xml = rewrite_elements(data_xml, tag, "id", replacements)
        emit(output, relative, data_xml)
    if seen != RELIC_GEAR.keys():
        raise ValueError(f"SOTOR equipment names missing: {RELIC_GEAR.keys() - seen}")
    return count


def sotor(modules, output):
    data = Path("SOTOR/ModuleData")
    book = data / "items/sotor_blueprint_books.xml"
    ingredient = data / "items/sotor_ingredients.xml"
    traits = data / "tor_custom_xmls/sotor_itemtraits.xml"
    russian_path = data / "Languages/RU/sotor_strings.xml"
    english_path = data / "sotor_strings.xml"
    old_russian = get_strings(modules / russian_path)
    old_english = get_strings(modules / english_path)
    updated_russian = {}
    book_edits, trait_edits = {}, {}
    trait_by_id = {node.attrib["ItemTraitStringId"]: node for node in ET.parse(modules / traits).getroot()}

    for node in ET.parse(modules / book).getroot():
        item = node.attrib["id"]
        enc = item.removeprefix("sotor_book_")
        key, original = TAG.fullmatch(node.attrib["name"]).groups()
        trait_key, old_name = TAG.fullmatch(trait_by_id[enc].attrib["ItemTraitName"]).groups()
        if old_name != original:
            raise ValueError(f"{item}: book and its enchantment name differ in source")
        en, ru = enchant_title(enc, original, old_russian.get(key, old_russian.get(trait_key)))
        book_edits[item] = {"name": "{=" + key + "}Tome: " + en,
                            "value": BOOK_VALUES[int(node.attrib["value"])]}
        trait_edits[enc] = {"ItemTraitName": "{=" + trait_key + "}" + en}
        updated_russian[key] = "Трактат «" + ru.strip("«»") + "»"
        updated_russian[trait_key] = ru

    ingredient_edits = {}
    for suffix, (en, ru, value) in INGREDIENTS.items():
        item = "sotor_tradegood_" + suffix
        key = "sotor_item_" + item
        ingredient_edits[item] = {"name": "{=" + key + "}" + en, "value": value}
        updated_russian[key] = ru

    new_items = []
    for suffix, (en, ru, value, mesh) in RELICS.items():
        key = "fc_sotor_" + suffix
        item = ET.Element("Item", {"id": key, "name": "{=" + key + "}" + en, "mesh": mesh,
                                   "weight": "0.5", "item_category": "jewelry", "Type": "Goods",
                                   "is_merchandise": "false", "value": str(value)})
        ET.SubElement(item, "Flags", Civilian="false")
        ET.indent(item, space="  ", level=1)
        new_items.append("  " + ET.tostring(item, encoding="unicode"))
        updated_russian[key] = ru

    english_edits = {}
    for key, (en, ru) in RARITY.items():
        original_key, old_en = TAG.fullmatch(old_english[key]).groups()
        if original_key != key:
            raise ValueError(f"Unexpected localization id {original_key}")
        check_translation({key: old_en}, {key: ru})
        english_edits[key] = {"text": "{=" + key + "}" + en}
        updated_russian[key] = ru

    gear_count = sotor_gear(modules, output, data, updated_russian)
    original_ru_path = modules / russian_path
    pending_ru = {key: text for key, text in updated_russian.items() if key not in old_russian}
    existing_ru = {key: {"text": text} for key, text in updated_russian.items() if key in old_russian}
    russian_xml = rewrite_elements(read(original_ru_path), "string", "id", existing_ru)
    new_ru = "".join(f'    <string id={quoteattr(key)} text={quoteattr(text)} />\n'
                     for key, text in sorted(pending_ru.items()))
    russian_xml = russian_xml.replace("</strings>", new_ru + "  </strings>", 1)

    emit(output, book, rewrite_elements(read(modules / book), "Item", "id", book_edits))
    emit(output, traits, rewrite_elements(read(modules / traits), "ItemTrait", "ItemTraitStringId", trait_edits))
    ingredient_xml = rewrite_elements(read(modules / ingredient), "Item", "id", ingredient_edits)
    ingredient_xml = ingredient_xml.replace("same meshes (carved to Assets/sotor_ingredients_pack7.tpac), same weights and values.",
                                            "existing meshes and Fantasy Calradia prices.")
    emit(output, ingredient, ingredient_xml.replace("</Items>", "\n" + "\n".join(new_items) + "\n</Items>", 1))
    emit(output, english_path, rewrite_elements(read(modules / english_path), "string", "id", english_edits))
    emit(output, russian_path, russian_xml)
    print(f"SOTOR: {len(book_edits)} books and related enchantments, {len(ingredient_edits)} reagents, "
          f"{len(new_items)} relics, {gear_count} equipment names")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("modules", type=Path, help="Baseline game Modules folder")
    parser.add_argument("output", type=Path, help="Candidate files laid out by existing module ID")
    args = parser.parse_args()
    female(args.modules, args.output)
    master_smith(args.modules, args.output)
    adornian(args.modules, args.output)
    sotor(args.modules, args.output)


if __name__ == "__main__":
    main()
