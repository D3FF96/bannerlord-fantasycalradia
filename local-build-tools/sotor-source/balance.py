"""Apply the first Fantasy Calradia balance pass to the installed SOTOR XML."""

import argparse
from pathlib import Path
import re
import xml.etree.ElementTree as ET


# Spell rank, Winds, cooldown in seconds, individual learning price in denars.
SPELLS = {
    "Dart": (1, 4, 12, 450),
    "WardOfArrows": (1, 6, 40, 750),
    "MinorHeal": (1, 8, 85, 650),
    "FoetidCloud": (1, 6, 25, 800),
    "EnchantWeapon": (1, 6, 30, 650),
    "CinderBlast": (2, 10, 25, 2800),
    "LightningBolt": (2, 10, 28, 3200),
    "Fireball": (3, 21, 52, 7400),
    "HealingLight": (3, 21, 75, 7200),
    "ChainLightning": (3, 29, 65, 9000),
    "SummonSkeleton": (2, 18, 60, 4600),
    "GraveCall": (4, 37, 120, 16600),
    "FlameStorm": (4, 41, 100, 17500),
    "CometOfCasandora": (4, 44, 115, 19500),
}

SUMMONS = {
    "SummonSkeleton": ("summon_skeleton", "sotor_skeleton_warrior", 6,
                       "Raise six skeleton warriors to fight for you."),
    "GraveCall": ("summon_gravecall", "sotor_grave_guard_warrior", 9,
                  "Raise nine grave guards to fight for you."),
}

ABILITY_PATH = Path("tor_custom_xmls/tor_abilitytemplates.xml")
EFFECT_PATH = Path("tor_custom_xmls/tor_triggeredeffects.xml")
PRICES_PATH = Path("sotor_spell_prices.xml")


def replace_attributes(xml, element, ident, changes):
    header = rf'<{element}\b[^>]*\bStringID="{re.escape(ident)}"[^>]*>'

    def replace(match):
        tag = match[0]
        for key, value in changes.items():
            tag, count = re.subn(rf'(\b{key}=")[^"]*(")', lambda attr: f"{attr[1]}{value}{attr[2]}", tag)
            if count != 1:
                raise ValueError(f"{element} {ident}: expected one {key} attribute")
        return tag

    xml, count = re.subn(header, replace, xml)
    if count != 1:
        raise ValueError(f"Expected one {element} with StringID={ident}")
    return xml


def build(module, candidate):
    version = ET.parse(module / "SubModule.xml").getroot().find("Version").get("value")
    if version != "v3.7.0":
        raise ValueError(f"Review balance for installed SOTOR {version}")
    module_data = module / "ModuleData"
    ability = (module_data / ABILITY_PATH).read_bytes().decode("utf-8")
    effects = (module_data / EFFECT_PATH).read_bytes().decode("utf-8")
    names = {node.get("StringID"): node for node in ET.fromstring(ability).findall("AbilityTemplate")}
    triggers = {node.get("StringID"): node for node in ET.fromstring(effects).findall("TriggeredEffectTemplate")}
    price_xml = (module_data / PRICES_PATH).read_bytes().decode("utf-8")
    parser = ET.XMLParser(target=ET.TreeBuilder(insert_comments=True))
    prices = ET.fromstring(price_xml, parser=parser)
    spells = prices.find("Spells")
    if prices.tag != "SpellPrices" or spells is None:
        raise ValueError("Unexpected SOTOR spell-price XML")
    for ident, (rank, winds, cooldown, cost) in SPELLS.items():
        node = names[ident]
        if node.get("AbilityType") != "Spell" or node.get("SpellTier") != str(rank):
            raise ValueError(f"Spell rank or type changed for {ident}")
        attributes = {"WindsOfMagicCost": winds, "CoolDown": cooldown}
        if ident in SUMMONS:
            trigger_id, troop, count, text = SUMMONS[ident]
            if node.get("TriggeredEffectID") != trigger_id or triggers[trigger_id].get("TroopIdToSummon") != troop:
                raise ValueError(f"Summon target changed for {ident}")
            attributes["TooltipDescription"] = text
            effects = replace_attributes(effects, "TriggeredEffectTemplate", trigger_id, {"NumberToSummon": count})
        ability = replace_attributes(ability, "AbilityTemplate", ident, attributes)
        overrides = spells.findall(f"Spell[@id='{ident}']")
        if len(overrides) > 1:
            raise ValueError(f"Duplicate price overrides for {ident}")
        override = overrides[0] if overrides else ET.SubElement(spells, "Spell", id=ident)
        override.set("cost", str(cost))

    ET.indent(spells, space="  ", level=1)
    price_block = ET.tostring(spells, encoding="unicode").rstrip()
    if "\r\n" in price_xml:
        price_block = price_block.replace("\n", "\r\n")
    price_xml, count = re.subn(r"<Spells\b[^>]*>.*?</Spells>", lambda _: price_block, price_xml, flags=re.DOTALL)
    if count != 1:
        raise ValueError("Expected one Spells section in the installed prices")
    output = candidate / "SOTOR" / "ModuleData"
    for rel, data in ((ABILITY_PATH, ability.encode("utf-8")), (EFFECT_PATH, effects.encode("utf-8")),
                      (PRICES_PATH, price_xml.encode("utf-8"))):
        ET.fromstring(data)
        path = output / rel
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_bytes(data)
    print(f"Validated {len(SPELLS)} spells and {len(SUMMONS)} summon templates")


if __name__ == "__main__":
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("sotor", type=Path)
    cli.add_argument("candidate", type=Path)
    args = cli.parse_args()
    build(args.sotor, args.candidate)
