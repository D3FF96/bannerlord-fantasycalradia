"""Compile the upstream Retinues BL15 target from the user's Git checkout."""

import argparse
import json
from pathlib import Path
import shutil
import subprocess
import sys
from tempfile import TemporaryDirectory
import xml.etree.ElementTree as ET
from zipfile import ZIP_DEFLATED, ZipFile


COMMIT = "459762b575a26fc0685f827810aed24484b2bd72"


def build(source, game, output):
    revision = subprocess.check_output(["git", "-C", str(source), "rev-parse", "HEAD"], text=True).strip()
    if revision != COMMIT:
        raise ValueError(f"Expected Retinues commit {COMMIT}")
    output.mkdir(parents=True, exist_ok=True)
    with TemporaryDirectory(prefix="fc-retinues-build-", dir=output) as temp:
        work = Path(temp)
        repo = work / "retinues"
        repo.mkdir()
        source_zip = work / "source.zip"
        subprocess.run(["git", "-C", str(source), "archive", "--format=zip", "--output=" + str(source_zip), COMMIT], check=True)
        with ZipFile(source_zip) as archive:
            archive.extractall(repo)
        project = repo / "src/Retinues/Retinues.csproj"
        references = work / "references"
        references.mkdir()
        game_references = [game / "bin/Win64_Shipping_Client"] + [
            game / "Modules" / module / "bin/Win64_Shipping_Client" for module in ("SandBox", "SandBoxCore", "Native")
        ]
        for reference in ET.parse(project).getroot().iter("Reference"):
            hint = reference.findtext("HintPath", "")
            if "ReferenceRoot" not in hint:
                continue
            name = reference.get("Include") + ".dll"
            original = next((folder / name for folder in game_references if (folder / name).is_file()), None)
            if original is None:
                raise ValueError(f"Installed reference missing: {name}")
            shutil.copyfile(original, references / name)
        subprocess.run(["dotnet", "build", str(project), "-c", "Release", "-p:BL=15", f"-p:BannerlordGameDir={game}",
                        f"-p:ReferenceRoot={references}", "-p:DeployToGame=false", "--verbosity:minimal"], check=True)
        for extra in ([], ["--suffix", "_BL14"]):
            subprocess.run([sys.executable, "-X", "utf8", str(repo / "tpl/render_prefabs.py"), "--version", "15", *extra], check=True)
        subprocess.run([sys.executable, "-X", "utf8", str(repo / "loc/strings.py"), "--module", "Retinues"], check=True)
        module = work / "Modules/Retinues"
        shutil.copytree(repo / "xml/Retinues", module / "ModuleData")
        shutil.copytree(repo / "loc/Retinues/Languages", module / "ModuleData/Languages")
        shutil.copytree(repo / "gui/Retinues", module / "GUI")
        shutil.copyfile(repo / "src/Retinues/SubModule.BL15.xml", module / "SubModule.xml")
        binary = module / "bin/Win64_Shipping_Client/Retinues.dll"
        binary.parent.mkdir(parents=True)
        shutil.copyfile(repo / "out/bin/Retinues/Release/Retinues.dll", binary)
        manifest = ET.parse(module / "SubModule.xml").getroot()
        if manifest.find("Id").get("value") != "Retinues":
            raise ValueError("Invalid Retinues module manifest")
        for registration in manifest.iter("XmlName"):
            if not (module / "ModuleData" / (registration.get("path") + ".xml")).is_file():
                raise ValueError(f"Missing XML registration: {registration.attrib}")
        for file in module.rglob("*.xml"):
            ET.parse(file)
        if not list((module / "GUI/PrefabExtensions").rglob("*_BL14.xml")):
            raise ValueError("Missing BL14-compatible GUI layouts")
        files = sorted(file for file in module.rglob("*") if file.is_file())
        candidate = work / "Retinues-local-BL1.5.7-459762b.zip"
        with ZipFile(candidate, "w", compression=ZIP_DEFLATED) as archive:
            for file in files:
                archive.write(file, file.relative_to(work).as_posix())
        with ZipFile(candidate) as archive:
            if bad_member := archive.testzip():
                raise ValueError(f"Archive CRC error: {bad_member}")
        final = output / candidate.name
        candidate.replace(final)
        report = {"commit": COMMIT, "module_version": manifest.find("Version").get("value"), "members": len(files),
                  "game_deployment": False, "archive": final.name}
        (output / "retinues-rebuild-result.json").write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
        print(f"Built and validated {len(files)} files: {final}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", type=Path, required=True)
    parser.add_argument("--game", type=Path, required=True)
    parser.add_argument("--out", type=Path, required=True)
    args = parser.parse_args()
    build(args.source.resolve(), args.game.resolve(), args.out.resolve())
