"""Compile the two author-owned modules on the player's PC from visible source."""

from __future__ import annotations

import gzip
import hashlib
import json
from pathlib import Path
import shutil
import subprocess


SOURCE = Path(__file__).resolve().parent / "authored-source"
PROJECTS = {
    "Races": ("Races.csproj", "FantasyCalradia.Races.dll"),
    "NavigationTools": ("NavigationTools.csproj", "FantasyCalradia.NavigationTools.dll"),
}


def build(game, category, workspace):
    project_name, binary_name = PROJECTS[category]
    manifest = json.loads((SOURCE / "source-sha256.json").read_text(encoding="utf-8"))
    for member, expected in manifest.items():
        if hashlib.sha256((SOURCE / member).read_bytes()).hexdigest() != expected:
            raise ValueError(f"Authored source checksum changed: {member}")
    project = SOURCE / category / project_name
    resources = workspace / "resources"
    resources.mkdir(parents=True, exist_ok=True)
    if category == "Races":
        for path in (SOURCE / "resources").glob("*.xml"):
            shutil.copyfile(path, resources / path.name)
        data = (SOURCE / "resources/tival.bin").read_bytes()
        (resources / "tival.gz").write_bytes(gzip.compress(data, compresslevel=7, mtime=0))
    artifacts = workspace / "managed-build"
    subprocess.run(["dotnet", "build", str(project), "-c", "Release",
                    "--artifacts-path", str(artifacts), f"-p:GameDir={game}",
                    f"-p:BannerlordDir={game}", f"-p:FcResourceDir={resources}",
                    "-p:NuGetAudit=false", "-p:DebugType=None", "-p:DebugSymbols=false"], check=True)
    binary = artifacts / "bin" / project.stem / "release" / binary_name
    if not binary.is_file():
        raise FileNotFoundError(f"Expected compiled module {binary}")
    return binary.read_bytes()
