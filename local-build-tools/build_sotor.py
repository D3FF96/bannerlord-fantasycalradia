"""Rebuild the tested SOTOR compatibility changes from the original module."""

import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import sys
from tempfile import TemporaryDirectory
from zipfile import ZIP_DEFLATED, ZipFile


SOURCE = Path(__file__).resolve().parent
SOTOR_SOURCE = SOURCE / "sotor-source"
sys.path.insert(0, str(SOTOR_SOURCE))
import balance
import build_local_edits


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def build(game, original, output, verify_only=False):
    expected = json.loads((SOURCE / "expected-sotor-files.json").read_text(encoding="utf-8"))
    for member, hashes in expected.items():
        if digest(original / member) != hashes["input"]:
            raise ValueError(f"Expected original SOTOR v3.7.1 Nexus file 69575: {member}")
    output.mkdir(parents=True, exist_ok=True)
    with TemporaryDirectory(prefix="fc-sotor-build-", dir=output) as temp:
        workspace = Path(temp)
        candidate = workspace / "generated"
        # The existing author scripts expect a module directory named SOTOR.
        if original.name != "SOTOR":
            raise ValueError("Select the original SOTOR module directory")
        build_local_edits.sotor(original.parent, candidate)
        balance.build(original, candidate)
        generated = candidate / "SOTOR"
        manifest = (original / "SubModule.xml").read_bytes()
        old_name = b'<Name value="Spells of the Old Realms"/>'
        if manifest.count(old_name) != 1:
            raise ValueError("Unexpected original SOTOR manifest")
        (generated / "SubModule.xml").write_bytes(manifest.replace(old_name, b'<Name value="Spells of the Old Realms (BL 1.5.7 Local)"/>'))
        projects = SOTOR_SOURCE / "managed"
        artifacts = workspace / "compiled"
        for project, configuration in ((projects / "ModuleCompatibility.csproj", "Release"),
                                       (projects / "sotor-loot/RelicRewards.csproj", "Debug")):
            subprocess.run(["dotnet", "build", str(project), "-c", configuration, "--artifacts-path", str(artifacts),
                            f"-p:GameDir={game}", "-p:NuGetAudit=false"], check=True)
        tool = artifacts / "bin/ModuleCompatibility/release/ModuleCompatibility.dll"
        rewards = artifacts / "bin/RelicRewards/debug/RelicRewards.dll"
        intermediate = workspace / "compatible.dll"
        relative = "bin/Win64_Shipping_Client/SOTOR.dll"
        binary = generated / relative
        binary.parent.mkdir(parents=True, exist_ok=True)
        subprocess.run(["dotnet", str(tool), str(game), "sotor", str(original / relative), str(intermediate)], check=True)
        subprocess.run(["dotnet", str(tool), str(game), "sotor-loot", str(intermediate), str(rewards), str(binary)], check=True)
        result = {member: digest(generated / member) for member in expected}
        mismatches = [member for member, sha in result.items() if sha != expected[member]["output"]]
        report = {"verified_changed_files": len(expected) - len(mismatches), "expected_files": len(expected), "mismatches": mismatches}
        (output / "sotor-rebuild-result.json").write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
        if mismatches:
            raise ValueError("SOTOR output differs from the verified Beta 0.9.0. See sotor-rebuild-result.json.")
        if verify_only:
            print(f"Verified {len(expected)} SOTOR file changes from the original source.")
            return
        if not (original / "Assets").is_dir():
            raise ValueError("Select a complete original SOTOR module, including its Assets directory")
        local = workspace / "SOTOR-3.7.1-BL1.5.7-FC-LOCAL.zip"
        with ZipFile(local, "w", compression=ZIP_DEFLATED, compresslevel=1) as archive:
            for file in sorted(original.rglob("*")):
                if not file.is_file() or file.name == "__folder_managed_by_vortex":
                    continue
                member = file.relative_to(original).as_posix()
                if member in expected:
                    file = generated / member
                archive.write(file, "Modules/SOTOR/" + member)
            if not any(member.startswith("Modules/SOTOR/AssetSources/") for member in archive.namelist()):
                archive.writestr("Modules/SOTOR/AssetSources/README.txt", "Keep this directory for Bannerlord's loose asset loader.\n")
        with ZipFile(local) as archive:
            if bad := archive.testzip():
                raise ValueError(f"Archive CRC error: {bad}")
            for member, sha in result.items():
                if hashlib.sha256(archive.read("Modules/SOTOR/" + member)).hexdigest() != sha:
                    raise ValueError(f"Archive changed generated file: {member}")
        final = output / local.name
        local.replace(final)
        print(f"Verified {len(expected)} changes: {final}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game", type=Path, required=True)
    parser.add_argument("--source-module", type=Path, required=True)
    parser.add_argument("--out", type=Path, required=True)
    parser.add_argument("--verify-only", action="store_true", help="Verify only the changed files without packaging assets")
    args = parser.parse_args()
    build(args.game.resolve(), args.source_module.resolve(), args.out.resolve(), args.verify_only)
