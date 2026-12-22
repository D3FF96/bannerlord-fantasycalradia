"""Compile and package Fantasy Calradia's author-owned core modules locally."""

from __future__ import annotations

import argparse
import gzip
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import tempfile
from zipfile import ZIP_DEFLATED, ZipFile


ROOT = Path(__file__).resolve().parent
SOURCE = ROOT / "local-build-tools/authored-source"
PROJECTS = (
    ("Gameplay", "Gameplay.csproj", "FantasyCalradia.Battania.dll"),
    ("AI", "AI.csproj", "FantasyCalradia.AI.dll"),
    ("Compatibility", "Compatibility.csproj", "FantasyCalradia.Compatibility.dll"),
    ("CommonerDialogues", "FantasyCalradia.CommonerDialogues.csproj", "FantasyCalradia.CommonerDialogues.dll"),
    ("CustomCampaign", "FantasyCalradia.CustomCampaign.csproj", "FantasyCalradia.CustomCampaign.dll"),
)


def sha256(data):
    return hashlib.sha256(data).hexdigest()


def prepare_resources(workspace):
    resources = workspace / "resources"
    resources.mkdir()
    for path in (SOURCE / "resources").glob("*.xml"):
        shutil.copyfile(path, resources / path.name)
    for name, level in (("tival", 7), ("Breaches", 7), ("Arenas", 9)):
        data = (SOURCE / "resources" / (name + ".bin")).read_bytes()
        (resources / (name + ".gz")).write_bytes(gzip.compress(data, compresslevel=level, mtime=0))
    return resources


def compile_projects(game, resources, artifacts):
    binaries = {}
    for folder, project_name, binary_name in PROJECTS:
        project = SOURCE / folder / project_name
        subprocess.run([
            "dotnet", "build", str(project), "-c", "Release", "--artifacts-path", str(artifacts),
            f"-p:GameDir={game}", f"-p:FcResourceDir={resources}",
            f"-p:ChapterText={resources / 'ChapterText.xml'}",
            f"-p:CompanionNameData={resources / 'CompanionNames.xml'}",
            "-p:NuGetAudit=false", "-p:DebugType=None", "-p:DebugSymbols=false",
        ], check=True)
        binary = artifacts / "bin" / project.stem / "release" / binary_name
        if not binary.is_file():
            raise FileNotFoundError(f"Expected compiled module {binary}")
        binaries[binary_name] = binary.read_bytes()
    return binaries


def package_modules(binaries, manifest, output):
    reports = {}
    for group, info in manifest.items():
        template = ROOT / "module-data" / group
        entries = {path.relative_to(template).as_posix(): path.read_bytes()
                   for path in template.rglob("*") if path.is_file()}
        data_hashes = {path: sha256(data) for path, data in entries.items()}
        for member in info["dll_members"]:
            entries[member] = binaries[Path(member).name]
        candidate = output / info["published_archive"]
        with ZipFile(candidate, "w", compression=ZIP_DEFLATED) as archive:
            for name, data in sorted(entries.items()):
                archive.writestr(name, data)
        with ZipFile(candidate) as archive:
            if archive.testzip() is not None or set(archive.namelist()) != entries.keys():
                raise ValueError(f"ZIP integrity failure: {candidate.name}")
            for name, data in entries.items():
                if sha256(archive.read(name)) != sha256(data):
                    raise ValueError(f"ZIP member mismatch: {name}")
        reports[group] = {
            "archive": candidate.name,
            "member_count": len(entries),
            "published_data_identical": data_hashes == info["data_sha256"],
            "dll_sha256": {name: sha256(entries[name]) for name in info["dll_members"]},
        }
    return reports


def build(game, output):
    output.mkdir(parents=True, exist_ok=True)
    manifest = json.loads((ROOT / "core-module-manifest.json").read_text(encoding="utf-8"))
    with tempfile.TemporaryDirectory(prefix="fc-core-build-", dir=output) as temp:
        workspace = Path(temp)
        resources = prepare_resources(workspace)
        binaries = compile_projects(game, resources, workspace / "artifacts")
        reports = package_modules(binaries, manifest, output)
    (output / "core-build-result.json").write_text(json.dumps(reports, indent=2) + "\n", encoding="utf-8")
    print(f"Compiled and verified {len(binaries)} assemblies in {len(reports)} local packages.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game", type=Path, required=True, help="Bannerlord 1.5.7 installation with pinned dependencies deployed")
    parser.add_argument("--out", type=Path, default=ROOT / "output-core")
    args = parser.parse_args()
    build(args.game.resolve(), args.out.resolve())
