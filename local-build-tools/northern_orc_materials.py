"""Create local northern-orc mesh variants with their own skin material tint."""

from io import BytesIO
from struct import calcsize, pack_into, unpack
from uuid import NAMESPACE_URL, UUID, uuid5

from tpac_index import METAMESH, Resource, read_resources, write_resources


PREFIX = "fc_ice_"
MATERIAL = UUID("1db01393-6902-4f19-83ba-b37a39830717").bytes_le
MESH_ATTRIBUTES = ("face_meta_mesh", "body_meta_mesh", "hands_mesh", "legs_mesh")
TINT = (0.62, 0.86, 1.19, 1.0)


def unique(name):
    return uuid5(NAMESPACE_URL, "fantasycalradia/northern-orcs/" + name).bytes_le


def factor_color_offset(data):
    stream = BytesIO(data)

    def read(format):
        format = "<" + format
        return unpack(format, stream.read(calcsize(format)))

    def skip_string():
        stream.seek(read("I")[0], 1)

    def skip_strings():
        for _ in range(read("I")[0]):
            skip_string()

    read("I16sII")
    skip_strings()
    read("I")
    skip_strings()
    skip_string()
    read("16s")
    stream.seek(read("I")[0] * 20 + 4, 1)
    skip_strings()
    offset = stream.tell() + 48
    if offset + 16 > len(data):
        raise ValueError("Invalid material color offset")
    return offset


def create(game, orc, donor_module=None):
    mods = game / "Modules"
    donor = (donor_module or mods / "New_Race") / "Assets"
    requested_meshes = {skin.get(attr) for skin in orc for attr in MESH_ATTRIBUTES if skin.get(attr)}
    named_materials = {face.get(attr) for face in orc.iter("face_texture")
                       for attr in ("name", "lod_material") if face.get(attr)}
    meshes, materials = {}, {}
    for path in donor.rglob("*.tpac"):
        for asset in read_resources(path, kinds={METAMESH, MATERIAL}):
            if asset.kind == METAMESH and asset.name in requested_meshes or asset.kind == MATERIAL and (
                asset.name in named_materials or "orc" in asset.name):
                descriptor = next(read_resources(path, kinds={asset.kind}, names={asset.name}, descriptors=True))
                if descriptor.kind == METAMESH:
                    meshes[asset.name] = (descriptor, path)
                else:
                    materials[asset.name] = descriptor
    missing_materials = named_materials - materials.keys()
    for path in (mods / "Native/AssetPackages").glob("*.tpac"):
        if not missing_materials:
            break
        for asset in read_resources(path, kinds={MATERIAL}, names=missing_materials, descriptors=True):
            materials[asset.name] = asset
        missing_materials = named_materials - materials.keys()
    if missing_materials:
        raise ValueError(f"Missing northern orc materials: {sorted(missing_materials)}")
    materials = {name: asset for name, asset in materials.items() if name in named_materials or
                 any(asset.guid in mesh.metadata for mesh, _ in meshes.values())}

    output = []
    material_guids = {}
    for name, asset in sorted(materials.items()):
        if asset.segments or asset.references:
            raise ValueError(f"Unexpected skin material layout: {name}")
        metadata = bytearray(asset.metadata)
        pack_into("<4f", metadata, factor_color_offset(metadata), *TINT)
        guid = unique("material/" + name)
        material_guids[asset.guid] = guid
        output.append((Resource(asset.kind, guid, asset.version, PREFIX + name, bytes(metadata), bytes(8), (), b""), ()))

    def replace(data, mapping):
        for old, new in mapping.items():
            if old != bytes(16):
                data = data.replace(old, new)
        return data

    for name, (asset, path) in sorted(meshes.items()):
        if not any(old in asset.metadata for old in material_guids):
            continue
        guid = unique("mesh/" + name)
        owned = {asset.guid: guid}
        for segment in asset.segments:
            owner = segment[24:40]
            if owner != asset.guid and owner in asset.metadata:
                owned[owner] = unique("mesh/" + name + "/" + owner.hex())
        mapping = material_guids | owned
        metadata = replace(asset.metadata, mapping)
        seg_headers = tuple(segment[:24] + owned.get(segment[24:40], segment[24:40]) + segment[40:] for segment in asset.segments)
        with path.open("rb") as source:
            contents = []
            for segment in asset.segments:
                offset, _, size = unpack("<QQQ", segment[:24])
                source.seek(offset)
                contents.append(source.read(size))
        output.append((Resource(asset.kind, guid, asset.version, PREFIX + name, metadata, bytes(8), seg_headers,
                                replace(asset.references, mapping)), tuple(contents)))

    converted = {entry.name.removeprefix(PREFIX) for entry, _ in output if entry.kind == METAMESH}
    if not {"new_head_male_orc", "new_head_female_orc_vb", "new_body_male_orc", "new_body_female_orc2",
            "new_hands_male_orc", "new_hands_female_orc"} <= converted:
        raise ValueError("Adult northern orc models are incomplete")
    for skin in orc:
        for attr in MESH_ATTRIBUTES:
            name = skin.get(attr)
            if name in converted:
                skin.set(attr, PREFIX + name)
        for face in skin.iter("face_texture"):
            for attr in ("name", "lod_material"):
                name = face.get(attr)
                if name in materials:
                    face.set(attr, PREFIX + name)
    return write_resources(unique("package"), output), {"blue_materials": len(materials), "blue_meshes": len(converted)}
