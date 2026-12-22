"""Read resource names and descriptors from Bannerlord TPAC headers without unpacking assets."""

from dataclasses import dataclass
from struct import pack, unpack
from uuid import UUID


METAMESH = UUID("a08f8b97-197c-4bea-b95b-53846cae834e").bytes_le


@dataclass(frozen=True)
class Resource:
    kind: bytes
    guid: bytes
    version: int
    name: str
    metadata: bytes
    checksum: bytes
    segments: tuple[bytes, ...]
    references: bytes


def read_resources(path, kinds=None, names=None, descriptors=False):
    with path.open("rb") as stream:
        magic, version, _, count, offset, _ = unpack("<4sI16sIII", stream.read(36))
        if magic != b"TPAC" or version not in {1, 2}:
            raise ValueError(f"Unsupported TPAC header in {path}")
        for _ in range(count):
            kind, guid = unpack("<16s16s", stream.read(32))
            resource_version = unpack("<I", stream.read(4))[0] if version == 2 else 0
            size = unpack("<I", stream.read(4))[0]
            if size > 65535:
                raise ValueError(f"Invalid TPAC resource name in {path}")
            name = stream.read(size).decode("utf-8")
            wanted = (kinds is None or kind in kinds) and (names is None or name in names)
            metadata_size = unpack("<Q", stream.read(8))[0]
            if wanted and descriptors:
                metadata = stream.read(metadata_size)
                checksum = stream.read(8)
            else:
                stream.seek(metadata_size + 8, 1)
                metadata = checksum = b""
            count_segments = unpack("<I", stream.read(4))[0]
            if wanted and descriptors:
                segments = tuple(stream.read(69) for _ in range(count_segments))
            else:
                stream.seek(69 * count_segments, 1)
                segments = ()
            count_references = unpack("<I", stream.read(4))[0]
            if wanted and descriptors:
                references = stream.read(48 * count_references)
            else:
                stream.seek(48 * count_references, 1)
                references = b""
            if stream.tell() > offset + 36:
                raise ValueError(f"TPAC resource index extended into payload in {path}")
            if wanted:
                yield Resource(kind, guid, resource_version, name, metadata, checksum, segments, references)


def write_resources(package_guid, assets):
    """Write descriptors with the supplied segment bytes in their original storage formats."""
    def descriptor(resource, contents, cursor):
        segments = []
        for header, data in zip(resource.segments, contents, strict=True):
            _, size, compressed_size, owner, kind, unknown, number, storage = unpack("<QQQ16s16sQIB", header)
            if len(data) != compressed_size:
                raise ValueError(f"Invalid segment length for {resource.name}")
            segments.append(pack("<QQQ16s16sQIB", cursor, size, compressed_size, owner, kind, unknown, number, storage))
            cursor += len(data)
        name = resource.name.encode("utf-8")
        return (resource.kind + resource.guid + pack("<II", resource.version, len(name)) + name +
                pack("<Q", len(resource.metadata)) + resource.metadata + resource.checksum +
                pack("<I", len(segments)) + b"".join(segments) +
                pack("<I", len(resource.references) // 48) + resource.references), cursor

    offset = sum(len(descriptor(asset, pixels, 0)[0]) for asset, pixels in assets)
    cursor = offset + 36
    output = [pack("<4sI16sIII", b"TPAC", 2, package_guid, len(assets), offset, 0)]
    payloads = []
    for asset, pixels in assets:
        record, cursor = descriptor(asset, pixels, cursor)
        output.append(record)
        payloads.extend(pixels)
    return b"".join(output + payloads)
