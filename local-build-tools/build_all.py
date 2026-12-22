"""Build all local Fantasy Calradia dependencies in a single workflow."""

import argparse
from pathlib import Path
import subprocess
import sys

from build_new_race_local import OUTPUT_NAME


SOURCE = Path(__file__).resolve().parent


def run(script, *args):
    subprocess.run([sys.executable, str(SOURCE / script), *map(str, args)], check=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game", type=Path, required=True)
    parser.add_argument("--new-race", type=Path, required=True)
    parser.add_argument("--sevenzip", type=Path, required=True)
    parser.add_argument("--editor-sdk", type=Path, required=True)
    parser.add_argument("--retinues-source", type=Path, required=True)
    parser.add_argument("--sotor-module", type=Path, required=True, help="Original, unmodified SOTOR module directory")
    parser.add_argument("--archive-dir", type=Path, action="append", default=[], help="Directory containing pinned vendor archives; repeat as needed")
    parser.add_argument("--out", type=Path, required=True)
    args = parser.parse_args()
    game = args.game.resolve()
    output = args.out.resolve()
    run("build_new_race_local.py", args.new_race.resolve(), "--game", game, "--sevenzip", args.sevenzip.resolve(), "--out", output)
    run("build_races.py", "--game", game, "--new-race-zip", output / OUTPUT_NAME, "--out", output)
    run("build_world.py", "--game", game, "--sdk", args.editor_sdk.resolve(), "--out", output)
    run("build_retinues.py", "--game", game, "--source", args.retinues_source.resolve(), "--out", output)
    run("build_sotor.py", "--game", game, "--source-module", args.sotor_module.resolve(), "--out", output)
    if args.archive_dir:
        archive_args = [arg for directory in args.archive_dir for arg in ("--archive-dir", directory.resolve())]
        run("build_vendor_compatibility.py", "--game", game, "--sevenzip", args.sevenzip.resolve(), "--out", output, *archive_args)
    print(f"Local installation packages are available in {output}.")
