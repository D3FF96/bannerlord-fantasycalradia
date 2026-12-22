"""Build the Fantasy Calradia heraldry module from its own handoffs and local engine descriptors."""

import argparse
from hashlib import blake2b
from io import BytesIO
from pathlib import Path
from struct import pack, unpack_from, pack_into
import sys
from uuid import NAMESPACE_URL, UUID, uuid5
import xml.etree.ElementTree as ET
from zipfile import ZIP_DEFLATED, ZipFile

from PIL import Image, ImageOps
from ispc_texcomp import BC7EncSettings, RGBASurface, compress_blocks_bc7

SOURCE = Path(__file__).resolve().parent
sys.path.insert(0, str(SOURCE.parent / "races/battania-pilot"))
from tpac_index import Resource, read_resources

ID = "FantasyCalradiaHeraldry"
VERSION = "0.1.1"
MATERIAL = "fc_medieval_sigils"
UI_ATLAS = "ui_fc_sigils"
GROUP_ID = 2483
FIRST_ICON = 48240
FIRST_COLOR = 48200
PALETTE = (
    "23364B", "355572", "719DB5", "ADD1D8", "233E38", "3E5946", "6D7446", "9C9C64",
    "45312D", "723D34", "98473F", "552D42", "655A72", "836580", "322B43", "27282B",
    "C29B54", "A66A43", "C28459", "DEC189", "CAC4B4", "E9DFCA", "A6BAC2", "92998D",
)
PIXEL_TYPE = UUID("70ee4e2c-79e4-4b2d-8d54-d53ecd2a559c").bytes_le


def keyed(name):
    return uuid5(NAMESPACE_URL, "fantasycalradia/heraldry/" + name).bytes_le


def sized(data):
    return pack("<I", len(data)) + data


def xml(root):
    ET.indent(root)
    return ET.tostring(root, encoding="utf-8", xml_declaration=True)


def load_marks(source):
    marks = []
    for path in sorted(source.glob("[0-9][0-9]-*.png")):
        luminance = Image.open(path).convert("L")
        alpha = luminance.point(lambda value: max(0, min(255, round((value - 26) * 255 / 209))))
        bounds = alpha.getbbox()
        if bounds is None or min(bounds[2] - bounds[0], bounds[3] - bounds[1]) < 90:
            raise ValueError(f"No legible mask in {path}")
        marks.append(alpha.crop(bounds))
    if len(marks) != 16:
        raise ValueError(f"Expected 16 PhotoCraft slice exports, got {len(marks)}")
    return marks


def atlas(marks, cell, color):
    canvas = Image.new("RGBA", (4 * cell, 4 * cell), (255, 255, 255, 0))
    for index, mask in enumerate(marks):
        alpha = ImageOps.contain(mask, (round(cell * 0.80),) * 2, Image.Resampling.LANCZOS)
        tile = Image.new("RGBA", alpha.size, color)
        tile.putalpha(alpha)
        canvas.paste(tile, (index % 4 * cell + (cell - tile.width) // 2,
                            index // 4 * cell + (cell - tile.height) // 2))
    return canvas


def texture_resource(name, template, image, source):
    if template.metadata[:4] != pack("<I", 3) or template.metadata.count(b"BC7") != 1:
        raise ValueError("Unexpected texture descriptor in the installed game")
    start = 24
    old_length = unpack_from("<I", template.metadata, start)[0]
    old_end = start + 4 + old_length
    metadata = bytearray(template.metadata)
    # The base size is the third field after the optional file flags.
    pos = old_end + 8 + 1 + 4
    nflags = unpack_from("<I", metadata, pos)[0]
    pos += 4
    for _ in range(nflags):
        pos += 4 + unpack_from("<I", metadata, pos)[0]
    pos += 5
    pack_into("<II", metadata, pos, image.width, image.height)
    metadata[old_end:old_end+8] = blake2b(image.tobytes(), digest_size=8).digest()
    metadata[start:old_end] = sized(source.encode("ascii"))
    surface = RGBASurface(image.tobytes(), image.width, image.height)
    contents = compress_blocks_bc7(surface, BC7EncSettings.from_profile("alpha_basic"))
    if len(contents) != image.width * image.height:
        raise ValueError("Unexpected BC7 payload size")
    resource = Resource(template.kind, keyed(name), 0, name, bytes(metadata), bytes(8), template.segments, b"")
    return resource, contents


def tpac(resource_payloads):
    def descriptor(resource, content, cursor):
        segments = []
        for original in resource.segments:
            seg_type = original[40:56]
            segments.append(pack("<QQQ16s16sQIB", cursor, len(content), len(content), resource.guid, seg_type, 0, 0, 0))
            cursor += len(content)
        record = (resource.kind + resource.guid + pack("<I", resource.version) + sized(resource.name.encode("ascii")) +
                  pack("<Q", len(resource.metadata)) + resource.metadata + bytes(8) + pack("<I", len(segments)) +
                  b"".join(segments) + pack("<I", 0))
        return record, cursor

    offset = sum(len(descriptor(asset, pixels, 0)[0]) for asset, pixels in resource_payloads)
    cursor = offset + 36
    header = pack("<4sI16sIII", b"TPAC", 2, keyed("archive"), len(resource_payloads), offset, 0)
    records, payload = [], []
    for asset, pixels in resource_payloads:
        record, cursor = descriptor(asset, pixels, cursor)
        records.append(record)
        payload.extend(pixels for _ in asset.segments)
    return header + b"".join(records + payload)


def banner_data(game):
    root = ET.Element("base", type="string")
    data = ET.SubElement(root, "BannerIconData")
    group = ET.SubElement(data, "BannerIconGroup", id=str(GROUP_ID),
                          name="{=fc_heraldry_sigils}Fantasy Calradia", is_pattern="false")
    colors = ET.SubElement(data, "BannerColors")
    stock = {tag: set() for tag in ("Icon", "Background", "BannerIconGroup", "Color")}
    for mod in (game / "Modules").iterdir():
        src = mod / "ModuleData/banner_icons.xml"
        if src.is_file() and mod.name != ID:
            for entry in ET.parse(src).iter():
                if entry.tag in stock:
                    stock[entry.tag].add(entry.get("id"))
    if str(GROUP_ID) in stock["BannerIconGroup"]:
        raise ValueError("Another installed module uses our banner category")
    for slot in range(16):
        ident = str(FIRST_ICON + slot)
        if ident in stock["Icon"] | stock["Background"]:
            raise ValueError(f"Banner icon ID already used: {ident}")
        ET.SubElement(group, "Icon", id=ident, material_name=MATERIAL, texture_index=str(slot))
    for number, hexcode in enumerate(PALETTE):
        ident = str(FIRST_COLOR + number)
        if ident in stock["Color"]:
            raise ValueError(f"Banner color ID already used: {ident}")
        ET.SubElement(colors, "Color", id=ident, hex="0xFF" + hexcode,
                      player_can_choose_for_sigil="true", player_can_choose_for_background="true")
    return root


def sprites():
    root = ET.Element("SpriteData")
    category = ET.SubElement(ET.SubElement(root, "SpriteCategories"), "SpriteCategory")
    ET.SubElement(category, "Name").text = UI_ATLAS
    ET.SubElement(category, "AlwaysLoad")
    ET.SubElement(category, "SpriteSheetCount").text = "1"
    ET.SubElement(category, "SpriteSheetSize", ID="1", Width="512", Height="512")
    parts = ET.SubElement(root, "SpriteParts")
    definitions = ET.SubElement(root, "Sprites")
    for i in range(16):
        part = ET.SubElement(parts, "SpritePart")
        for tag, value in (("SheetID", 1), ("Name", FIRST_ICON + i), ("Width", 128), ("Height", 128),
                           ("SheetX", i % 4 * 128), ("SheetY", i // 4 * 128), ("CategoryName", UI_ATLAS)):
            ET.SubElement(part, tag).text = str(value)
        sprite = ET.SubElement(definitions, "GenericSprite")
        for tag in ("Name", "SpritePartName"):
            ET.SubElement(sprite, tag).text = str(FIRST_ICON + i)
    return root


def build(game, source, out):
    mods = game / "Modules"
    for mod, version in (("Native", "v1.5.7"), ("NavalDLC", "v1.3.7")):
        if ET.parse(mods / mod / "SubModule.xml").find("Version").get("value") != version:
            raise ValueError(f"Unexpected {mod} version")
    packages = mods / "Native/AssetPackages"
    base = list(read_resources(packages / "core.tpac", names={"custom_banner_icons_16"}, descriptors=True))
    texture = next(asset for asset in base if asset.segments)
    material = next(asset for asset in base if not asset.segments)
    preview = next(read_resources(packages / "gauntlet_ui.tpac", names={"ui_bannericons_1"}, descriptors=True))
    marks = load_marks(source)
    render = atlas(marks, 512, (0, 255, 0, 255))
    icons = atlas(marks, 128, (255, 255, 255, 255))
    atlas_asset = texture_resource(MATERIAL, texture, render,
                                   f"$BASE/Modules/{ID}/AssetSources/BannerIcons/{MATERIAL}.dds")
    ui_asset = texture_resource(UI_ATLAS + "_1", preview, icons,
                                f"$BASE/Modules/{ID}/AssetSources/GauntletUI/{UI_ATLAS}_1.png")
    if material.metadata.count(texture.guid) != 1:
        raise ValueError("Unexpected diffuse slot in the installed banner material")
    material = Resource(material.kind, keyed(MATERIAL + "/material"), 0, MATERIAL,
                        material.metadata.replace(texture.guid, atlas_asset[0].guid), bytes(8), (), b"")
    archive = tpac((atlas_asset, ui_asset, (material, b"")))
    manifest = ET.Element("Module")
    for tag, value in (("Id", ID), ("Name", "Fantasy Calradia - Heraldry"), ("Version", "v" + VERSION),
                       ("SingleplayerModule", "true"), ("MultiplayerModule", "false")):
        ET.SubElement(manifest, tag, value=value)
    dependencies = ET.SubElement(manifest, "DependedModules")
    for mod in ("Native", "SandBoxCore", "Sandbox", "NavalDLC"):
        ET.SubElement(dependencies, "DependedModule", Id=mod)
    ET.SubElement(manifest, "SubModules")
    nodes = ET.SubElement(manifest, "Xmls")
    ET.SubElement(ET.SubElement(nodes, "XmlNode"), "XmlName", id="BannerIcons", path="banner_icons")
    language = ET.Element("LanguageData", id="Русский", name="Русский", supported_iso="ru,rus,ru-ru")
    ET.SubElement(language, "LanguageFile", xml_path="RU/fc_heraldry_ru.xml")
    ru = ET.Element("base", type="string")
    ET.SubElement(ET.SubElement(ru, "strings"), "string", id="fc_heraldry_sigils", text="Фэнтезийная Калрадия")
    files = {"SubModule.xml": xml(manifest), "ModuleData/banner_icons.xml": xml(banner_data(game)),
             f"GUI/{ID}SpriteData.xml": xml(sprites()), "AssetPackages/fc_heraldry.tpac": archive,
             "ModuleData/Languages/RU/language_data.xml": xml(language),
             "ModuleData/Languages/RU/fc_heraldry_ru.xml": xml(ru)}
    out.mkdir(parents=True, exist_ok=True)
    target = out / f"{ID}-{VERSION}.zip"
    with ZipFile(target, "w", ZIP_DEFLATED) as bundle:
        for name, blob in files.items():
            bundle.writestr(f"Modules/{ID}/{name}", blob)
    with ZipFile(target) as bundle:
        if bundle.testzip() is not None:
            raise ValueError("Heraldry ZIP CRC failed")
    original = BytesIO()
    render.save(original, "PNG")
    (source.parent / "banner-atlas-2048.png").write_bytes(original.getvalue())
    print(target)


if __name__ == "__main__":
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--game", required=True, type=Path)
    cli.add_argument("--source", type=Path, default=SOURCE.parent / "art/second-pass/sigils")
    cli.add_argument("--out", type=Path, default=SOURCE.parent / "packages")
    args = cli.parse_args()
    build(args.game, args.source, args.out)
