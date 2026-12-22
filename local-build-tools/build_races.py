"""Assemble the race module from its own content and locally installed assets."""

import argparse
import hashlib
import json
from pathlib import Path
from tempfile import TemporaryDirectory
from zipfile import ZIP_DEFLATED, ZipFile

from build_race_palettes import module_data, xml
from northern_orc_materials import create
from build_authored_modules import build as compile_module


SOURCE = Path(__file__).resolve().parent
MODULE = "FantasyCalradiaRaces"
PREFIX = "Modules/" + MODULE + "/"


def build(game, output, donor_module=None):
    output.mkdir(parents=True, exist_ok=True)
    palette = module_data(game, MODULE, donor_module)
    orc = palette["ModuleData/fc_race_skins.xml"].find("race[@id='fc_northern_orc']")
    assets, _ = create(game, orc, donor_module)
    generated = {PREFIX + "AssetPackages/fc_northern_orc.tpac": assets}
    for member in ("project.mbproj", "fc_race_actions.xml", "fc_race_skins.xml", "fc_race_monsters.xml"):
        path = "ModuleData/" + member
        generated[PREFIX + path] = xml(palette[path])
    expected = json.loads((SOURCE / "expected-races-members.json").read_text(encoding="utf-8"))
    support = SOURCE / "races-support"
    if not support.is_dir():
        raise ValueError("Missing races-support folder")
    with TemporaryDirectory(prefix="fc-races-build-", dir=output) as temp:
        workspace = Path(temp)
        candidate = workspace / "FantasyCalradia-Races-0.9.0-LOCAL.zip"
        binary_member = PREFIX + "bin/Win64_Shipping_Client/FantasyCalradia.Races.dll"
        generated[binary_member] = compile_module(game, "Races", workspace)
        expected[binary_member] = hashlib.sha256(generated[binary_member]).hexdigest()
        with ZipFile(candidate, "w", compression=ZIP_DEFLATED) as result:
            for path in sorted(support.rglob("*")):
                if path.is_file():
                    result.writestr(path.relative_to(support).as_posix(), path.read_bytes())
            for member, data in generated.items():
                result.writestr(member, data)
        with ZipFile(candidate) as result:
            if bad_member := result.testzip():
                raise ValueError(f"Archive CRC error: {bad_member}")
            hashes = {member: hashlib.sha256(result.read(member)).hexdigest() for member in result.namelist()}
        report = {
            "expected_count": len(expected),
            "generated_count": len(hashes),
            "matching_count": sum(expected.get(name) == digest for name, digest in hashes.items()),
            "missing_members": sorted(expected.keys() - hashes.keys()),
            "extra_members": sorted(hashes.keys() - expected.keys()),
            "changed_members": sorted(name for name in hashes.keys() & expected.keys() if hashes[name] != expected[name]),
        }
        (output / "races-rebuild-result.json").write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
        if hashes != expected:
            raise ValueError("Generated files differ from Beta 0.9.0. See races-rebuild-result.json.")
        final = output / candidate.name
        candidate.replace(final)
        print(f"Verified {report['matching_count']} files: {final}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game", type=Path, required=True)
    parser.add_argument("--out", type=Path, required=True)
    parser.add_argument("--new-race-zip", type=Path, help="Use a locally verified New Race preset archive before Vortex deployment")
    args = parser.parse_args()
    if args.new_race_zip:
        with TemporaryDirectory(prefix="fc-race-input-") as temp:
            source = Path(temp)
            with ZipFile(args.new_race_zip) as archive:
                for member in archive.namelist():
                    path = Path(member)
                    if path.is_absolute() or ".." in path.parts or path.parts[:2] != ("Modules", "New_Race"):
                        raise ValueError(f"Invalid New Race archive member: {member}")
                if bad_member := archive.testzip():
                    raise ValueError(f"New Race archive CRC failed: {bad_member}")
                archive.extractall(source)
            build(args.game.resolve(), args.out.resolve(), source / "Modules/New_Race")
    else:
        build(args.game.resolve(), args.out.resolve())
