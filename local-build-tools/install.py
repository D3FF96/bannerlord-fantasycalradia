"""One-step console installer for the Fantasy Calradia local builders."""

from __future__ import annotations

import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET


SOURCE = Path(__file__).resolve().parent
NEW_RACE_SHA256 = "20452c8c81755057f2ce814612b62a22edb69a803b0cf00a6037deace862b783"
SDK_URL = "https://github.com/theartur2000/bannerlord-editor-free-sdk.git"
SDK_COMMIT = "211907728117ec836998b72908f84238a2d179c2"
RETINUES_URL = "https://github.com/bolaft/bannerlord-retinues.git"
RETINUES_COMMIT = "459762b575a26fc0685f827810aed24484b2bd72"
NEW_RACE_URL = "https://www.nexusmods.com/mountandblade2bannerlord/mods/6505?tab=files&file_id=62044"
SOTOR_URL = "https://www.nexusmods.com/mountandblade2bannerlord/mods/12303?tab=files&file_id=69575"
WSE_URL = "https://www.nexusmods.com/mountandblade2bannerlord/mods/14911?tab=files&file_id=73836"
OUTPUT_PACKAGES = (
    "NewRace-1.4.5-BL1.5.7-VanillaBody-CustomWeight-local-r4.zip",
    "FantasyCalradia-Races-0.9.0-LOCAL.zip",
    "FantasyCalradia-World-0.9.0-LOCAL.zip",
    "Retinues-local-BL1.5.7-459762b.zip",
    "SOTOR-3.7.1-BL1.5.7-FC-LOCAL.zip",
    "FantasyCalradia-Compatibility-Vendor-LOCAL.zip",
    "FantasyCalradia-BESI-LOCAL.zip",
)
ARCHIVE_SUFFIXES = {".7z", ".zip", ".rar"}
SKIP_ARCHIVE_MARKERS = (
    "fantasycalradia",
    "newrace-1.4.5-bl1.5.7-vanillabody-customweight-local",
    "retinues-local",
    "sotor-3.7.1-bl1.5.7-fc-local",
)


class InstallError(Exception):
    pass


def say(message=""):
    print(message, flush=True)


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def module_version(path):
    return ET.parse(path / "SubModule.xml").getroot().find("Version").attrib["value"]


def run(command, cwd=None, check=True, quiet=False):
    completed = subprocess.run(
        command,
        cwd=cwd,
        text=True,
        stdout=subprocess.DEVNULL if quiet else None,
        stderr=subprocess.DEVNULL if quiet else None,
    )
    if check and completed.returncode != 0:
        raise InstallError(f"Command failed: {' '.join(map(str, command))}")
    return completed


def capture(command):
    completed = subprocess.run(command, capture_output=True, text=True)
    return completed.returncode, completed.stdout.strip(), completed.stderr.strip()


def which(name):
    found = shutil.which(name)
    return Path(found) if found else None


def existing(paths):
    for path in paths:
        if path and Path(path).exists():
            return Path(path)
    return None


def ask_path(prompt):
    while True:
        raw = input(prompt).strip().strip('"')
        if not raw:
            raise InstallError("No path was entered.")
        path = Path(raw).expanduser()
        if path.exists():
            return path
        say(f"Path not found: {path}")


def find_python():
    candidates = []
    py_launcher = which("py")
    if py_launcher:
        for version in ("3.11", "3.12", "3.13"):
            code, stdout, _ = capture([str(py_launcher), f"-{version}", "-c", "import sys; print(sys.executable)"])
            if code == 0 and stdout:
                candidates.append(Path(stdout))
    for name in ("python", "python3"):
        found = which(name)
        if found:
            candidates.append(found)
    seen = set()
    for executable in candidates:
        resolved = executable.resolve()
        if resolved in seen or not resolved.is_file():
            continue
        seen.add(resolved)
        code, stdout, _ = capture([str(resolved), "-c", "import sys; print(f'{sys.version_info[0]}.{sys.version_info[1]}')"])
        if code != 0:
            continue
        major, minor = (int(part) for part in stdout.split("."))
        if (major, minor) >= (3, 11):
            return resolved, stdout
    raise InstallError("Python 3.11 or newer is required. Install it from https://www.python.org/downloads/ and enable the py launcher.")


def find_git():
    git = which("git")
    if git:
        return git
    fallback = existing([
        Path(r"C:\Program Files\Git\cmd\git.exe"),
        Path(r"C:\Program Files (x86)\Git\cmd\git.exe"),
    ])
    if fallback:
        return fallback
    raise InstallError("Git is required. Install Git for Windows from https://git-scm.com/download/win")


def find_dotnet():
    dotnet = which("dotnet")
    if not dotnet:
        fallback = Path(r"C:\Program Files\dotnet\dotnet.exe")
        dotnet = fallback if fallback.is_file() else None
    if not dotnet:
        raise InstallError(".NET SDK 10 is required. Install it from https://dotnet.microsoft.com/download")
    code, stdout, stderr = capture([str(dotnet), "--list-sdks"])
    text = stdout or stderr
    if code != 0 or not re.search(r"^10\.", text, re.MULTILINE):
        raise InstallError(".NET SDK 10 is required for the SOTOR compatibility build. Installed SDKs:\n" + (text or "(none)"))
    return dotnet


def vortex_roots():
    roots = []
    for variable in ("ProgramFiles", "ProgramFiles(x86)", "LOCALAPPDATA"):
        base = os.environ.get(variable)
        if base:
            roots.append(Path(base) / "Vortex")
            roots.append(Path(base) / "Black Tree Gaming Ltd" / "Vortex")
    for drive in "CDEFG":
        roots.append(Path(f"{drive}:\\Vortex"))
    return roots


def find_sevenzip():
    candidates = [
        which("7z"),
        Path(r"C:\Program Files\7-Zip\7z.exe"),
        Path(r"C:\Program Files (x86)\7-Zip\7z.exe"),
    ]
    for root in vortex_roots():
        candidates.append(root / "resources" / "app.asar.unpacked" / "node_modules" / "7z-bin" / "win32" / "7z.exe")
    found = existing(candidates)
    if found:
        return found
    raise InstallError("7-Zip is required. Install it from https://www.7-zip.org/ or install Vortex, which includes 7-Zip.")


def steam_libraries():
    libraries = []
    try:
        import winreg
    except ImportError:
        return libraries
    steam_roots = []
    for hive, key in (
        (winreg.HKEY_CURRENT_USER, r"Software\Valve\Steam"),
        (winreg.HKEY_LOCAL_MACHINE, r"SOFTWARE\WOW6432Node\Valve\Steam"),
        (winreg.HKEY_LOCAL_MACHINE, r"SOFTWARE\Valve\Steam"),
    ):
        try:
            with winreg.OpenKey(hive, key) as handle:
                value = winreg.QueryValueEx(handle, "SteamPath" if hive == winreg.HKEY_CURRENT_USER else "InstallPath")[0]
                steam_roots.append(Path(value))
        except OSError:
            continue
    for steam in steam_roots:
        libraries.append(steam)
        vdf = steam / "steamapps" / "libraryfolders.vdf"
        if not vdf.is_file():
            continue
        text = vdf.read_text(encoding="utf-8", errors="ignore")
        for match in re.findall(r'"path"\s+"([^"]+)"', text):
            libraries.append(Path(match.replace("\\\\", "\\")))
    unique = []
    seen = set()
    for library in libraries:
        resolved = library.resolve() if library.exists() else library
        if resolved not in seen:
            seen.add(resolved)
            unique.append(library)
    return unique


def game_candidates():
    candidates = []
    env = os.environ.get("BANNERLORD_GAME_DIR")
    if env:
        candidates.append(Path(env))
    for library in steam_libraries():
        candidates.append(library / "steamapps" / "common" / "Mount & Blade II Bannerlord")
    for drive in "CDEFG":
        candidates.extend([
            Path(f"{drive}:\\Games\\Mount & Blade II Bannerlord"),
            Path(f"{drive}:\\SteamLibrary\\steamapps\\common\\Mount & Blade II Bannerlord"),
            Path(f"{drive}:\\Program Files (x86)\\Steam\\steamapps\\common\\Mount & Blade II Bannerlord"),
        ])
    unique = []
    seen = set()
    for candidate in candidates:
        key = str(candidate).lower()
        if key not in seen:
            seen.add(key)
            unique.append(candidate)
    return unique


def is_supported_game(path):
    try:
        package_info = (path / "package_info.txt").read_text(encoding="utf-8", errors="ignore")
        return (
            (path / "bin" / "Win64_Shipping_Client" / "Bannerlord.exe").is_file()
            and "PC@v1.5.7" in package_info
            and module_version(path / "Modules" / "Native") == "v1.5.7"
            and module_version(path / "Modules" / "NavalDLC") == "v1.3.7"
        )
    except (OSError, ET.ParseError, AttributeError):
        return False


def find_game(explicit=None, interactive=True):
    if explicit:
        game = Path(explicit).expanduser().resolve()
        if not is_supported_game(game):
            raise InstallError(f"Expected Bannerlord 1.5.7 and War Sails 1.3.7 in {game}")
        return game
    matches = [path.resolve() for path in game_candidates() if path.is_dir() and is_supported_game(path)]
    if len(matches) == 1:
        return matches[0]
    if len(matches) > 1:
        say("Several Bannerlord 1.5.7 installations were found:")
        for index, path in enumerate(matches, 1):
            say(f"  {index}. {path}")
        if not interactive:
            raise InstallError("Pass --game with the Bannerlord installation to use.")
        choice = input("Choose the installation number: ").strip()
        if choice.isdigit() and 1 <= int(choice) <= len(matches):
            return matches[int(choice) - 1]
        raise InstallError("No valid installation was selected.")
    if not interactive:
        raise InstallError("Bannerlord 1.5.7 with War Sails 1.3.7 was not found. Pass --game.")
    say("Bannerlord was not found automatically.")
    game = ask_path("Enter the Bannerlord folder path: ").resolve()
    if not is_supported_game(game):
        raise InstallError(f"Expected Bannerlord 1.5.7 and War Sails 1.3.7 in {game}")
    return game


def download_roots():
    roots = [
        SOURCE,
        Path.home() / "Downloads",
        Path.home() / "Desktop",
    ]
    appdata = os.environ.get("APPDATA")
    if appdata:
        vortex_game = Path(appdata) / "Vortex" / "downloads" / "mountandblade2bannerlord"
        vortex_downloads = Path(appdata) / "Vortex" / "downloads"
        roots.append(vortex_game if vortex_game.is_dir() else vortex_downloads)
    unique = []
    seen = set()
    for root in roots:
        if root.is_dir():
            resolved = root.resolve()
            if resolved not in seen:
                seen.add(resolved)
                unique.append(resolved)
    return unique


def iter_archives(roots, max_depth=3):
    for root in roots:
        for dirpath, dirnames, filenames in os.walk(root):
            relative = Path(dirpath).relative_to(root)
            depth = 0 if str(relative) == "." else len(relative.parts)
            if depth >= max_depth:
                dirnames[:] = []
            dirnames[:] = [name for name in dirnames if name.lower() not in {".git", "node_modules", "__pycache__", "build-env"}]
            for filename in filenames:
                path = Path(dirpath) / filename
                if path.suffix.lower() in ARCHIVE_SUFFIXES:
                    yield path


def looks_like_generated_archive(path):
    name = path.name.lower()
    return any(marker in name for marker in SKIP_ARCHIVE_MARKERS)


def find_new_race(explicit=None, interactive=True):
    if explicit:
        archive = Path(explicit).expanduser().resolve()
        if not archive.is_file():
            raise InstallError(f"New Race archive not found: {archive}")
        if sha256(archive) != NEW_RACE_SHA256:
            raise InstallError("That file is not the original New Race 1.4.5 archive, Nexus file 62044.")
        return archive
    say("Looking for the original New Race archive...")
    candidates = []
    for archive in iter_archives(download_roots()):
        if looks_like_generated_archive(archive):
            continue
        try:
            size = archive.stat().st_size
        except OSError:
            continue
        if size < 50 * 1024 * 1024:
            continue
        candidates.append(archive)
    preferred = [
        archive for archive in candidates
        if any(token in archive.name.lower() for token in ("new race", "new_race", "newrace", "6505"))
    ]
    ordered = preferred + [archive for archive in candidates if archive not in preferred]
    seen = set()
    for archive in ordered:
        resolved = archive.resolve()
        if resolved in seen:
            continue
        seen.add(resolved)
        say(f"  checking {archive.name}")
        if sha256(archive) == NEW_RACE_SHA256:
            return resolved
    if not interactive:
        raise InstallError(
            "Original New Race archive was not found. Download Nexus file 62044 and pass --new-race.\n" + NEW_RACE_URL
        )
    say("Original New Race archive was not found in Downloads or Vortex downloads.")
    say("Download it from:")
    say(NEW_RACE_URL)
    archive = ask_path("Enter the original New Race archive path: ").resolve()
    if sha256(archive) != NEW_RACE_SHA256:
        raise InstallError("That file is not the original New Race 1.4.5 archive, Nexus file 62044.")
    return archive


def sotor_expected():
    return json.loads((SOURCE / "expected-sotor-files.json").read_text(encoding="utf-8"))


def is_original_sotor(module):
    if not module or not (module / "SubModule.xml").is_file() or not (module / "Assets").is_dir():
        return False
    return is_original_sotor_files(module, sotor_expected())


def sotor_module_candidates(game):
    candidates = [game / "Modules" / "SOTOR"]
    appdata = os.environ.get("APPDATA")
    if appdata:
        staging = Path(appdata) / "Vortex" / "mountandblade2bannerlord" / "mods"
        if staging.is_dir():
            candidates.extend(path / "Modules" / "SOTOR" for path in staging.iterdir() if path.is_dir())
            candidates.extend(path / "SOTOR" for path in staging.iterdir() if path.is_dir())
    return candidates


def archive_member_names(sevenzip, archive):
    code, stdout, _ = capture([str(sevenzip), "l", "-slt", str(archive)])
    if code != 0:
        return []
    names = []
    for line in stdout.splitlines():
        if line.startswith("Path = "):
            names.append(line[7:].replace("/", "\\"))
    return names


def archive_contains_sotor(sevenzip, archive):
    return any(name.lower().endswith("sotor\\submodule.xml") for name in archive_member_names(sevenzip, archive))


def sotor_archive_prefixes(sevenzip, archive):
    prefixes = []
    for name in archive_member_names(sevenzip, archive):
        lowered = name.lower()
        if lowered.endswith("sotor\\submodule.xml"):
            prefixes.append(name[: -len("SubModule.xml")])
    unique = []
    for prefix in prefixes:
        if prefix not in unique:
            unique.append(prefix)
    return unique


def verify_sotor_archive(sevenzip, archive):
    expected = sotor_expected()
    prefixes = sotor_archive_prefixes(sevenzip, archive)
    if not prefixes:
        return False
    with tempfile.TemporaryDirectory(prefix="fc-sotor-check-") as temp:
        root = Path(temp)
        for prefix in prefixes:
            members = [prefix + member.replace("/", "\\") for member in expected]
            run([str(sevenzip), "x", "-y", "-bso0", "-bsp0", f"-o{root}", str(archive), *members], check=False, quiet=True)
            module = root / prefix.rstrip("\\")
            if is_original_sotor_files(module, expected):
                return True
    return False


def is_original_sotor_files(module, expected):
    try:
        return all(sha256(module / member) == hashes["input"] for member, hashes in expected.items())
    except OSError:
        return False


def extract_original_sotor(sevenzip, archive, destination):
    if destination.exists():
        shutil.rmtree(destination)
    destination.mkdir(parents=True)
    run([str(sevenzip), "x", "-y", f"-o{destination}", str(archive)])
    for candidate in (destination / "SOTOR", destination / "Modules" / "SOTOR"):
        if is_original_sotor(candidate):
            return candidate
    nested = list(destination.rglob("SOTOR/SubModule.xml"))
    for manifest in nested:
        if is_original_sotor(manifest.parent):
            return manifest.parent
    raise InstallError(f"Extracted archive is not the original SOTOR file 69575: {archive}")


def find_sotor_archive(sevenzip):
    preferred = []
    others = []
    for archive in iter_archives(download_roots()):
        name = archive.name.lower()
        if looks_like_generated_archive(archive):
            continue
        if "sotor" in name or "spells of the old realms" in name or "12303" in name:
            preferred.append(archive)
        elif archive.stat().st_size > 200 * 1024 * 1024:
            others.append(archive)
    for archive in preferred + others:
        if archive_contains_sotor(sevenzip, archive) and verify_sotor_archive(sevenzip, archive):
            return archive.resolve()
    return None


def find_sotor(game, sevenzip, explicit=None, interactive=True, extract=True):
    if explicit:
        module = Path(explicit).expanduser().resolve()
        if module.is_file():
            if not extract:
                return module
            return extract_original_sotor(sevenzip, module, SOURCE / "work" / "sotor-original")
        if is_original_sotor(module):
            return module
        raise InstallError("The selected SOTOR folder is not the original unmodified file 69575.")
    for candidate in sotor_module_candidates(game):
        if is_original_sotor(candidate):
            return candidate.resolve()
    cached = SOURCE / "work" / "sotor-original"
    for candidate in (cached / "SOTOR", cached / "Modules" / "SOTOR"):
        if is_original_sotor(candidate):
            return candidate.resolve()
    archive = find_sotor_archive(sevenzip)
    if archive:
        say(f"Installed SOTOR is already adapted or missing. Using original archive: {archive.name}")
        if not extract:
            return archive
        return extract_original_sotor(sevenzip, archive, cached)
    if not interactive:
        raise InstallError(
            "Original SOTOR file 69575 was not found. Install the original module or keep its Nexus archive, then retry.\n"
            + SOTOR_URL
        )
    say("Original SOTOR files were not found.")
    say("Install or download the original file from:")
    say(SOTOR_URL)
    selected = ask_path("Enter the original SOTOR module folder or archive path: ").resolve()
    if selected.is_file():
        return extract_original_sotor(sevenzip, selected, cached)
    if is_original_sotor(selected):
        return selected
    raise InstallError("The selected SOTOR folder is not the original unmodified file 69575.")


def check_deployed_dependencies(game):
    missing = []
    wse = game / "Modules" / "WarSailsExpanded"
    try:
        if module_version(wse) != "v0.12.10":
            missing.append(f"World Map Expanded v0.12.10 is not deployed. Install {WSE_URL} and deploy it in Vortex.")
    except (OSError, ET.ParseError, AttributeError):
        missing.append(f"World Map Expanded is not deployed. Install {WSE_URL} and deploy it in Vortex.")
    harmony = game / "Modules" / "Bannerlord.Harmony" / "bin" / "Win64_Shipping_Client" / "Mono.Cecil.dll"
    if not harmony.is_file():
        missing.append("Harmony is not deployed. Enable Bannerlord.Harmony and deploy the current Vortex profile.")
    if missing:
        raise InstallError("\n".join(missing))


def ensure_repo(git, url, destination, commit):
    if not (destination / ".git").is_dir():
        if destination.exists():
            raise InstallError(f"{destination} exists but is not a Git checkout.")
        say(f"Downloading {url}")
        run([str(git), "clone", url, str(destination)])
    code, revision, _ = capture([str(git), "-C", str(destination), "rev-parse", "HEAD"])
    if code == 0 and revision == commit:
        return
    say(f"Selecting pinned commit {commit[:12]} in {destination.name}")
    run([str(git), "-C", str(destination), "fetch", "--tags", "origin"])
    run([str(git), "-C", str(destination), "checkout", "--force", commit])
    code, revision, _ = capture([str(git), "-C", str(destination), "rev-parse", "HEAD"])
    if revision != commit:
        raise InstallError(f"Could not select commit {commit} in {destination}")


def ensure_venv(python):
    venv = SOURCE / "build-env"
    venv_python = venv / "Scripts" / "python.exe"
    if not venv_python.is_file():
        say("Creating the local Python environment...")
        run([str(python), "-m", "venv", str(venv)])
    say("Installing Python packages used by the world builder...")
    run([str(venv_python), "-m", "pip", "install", "--upgrade", "pip"])
    run([str(venv_python), "-m", "pip", "install", "-r", str(SOURCE / "requirements-world.txt")])
    return venv_python


def open_folder(path):
    try:
        os.startfile(path)  # noqa: S606 - player-facing Windows installer
    except OSError:
        say(f"Output folder: {path}")


def parse_args():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game", type=Path, help="Bannerlord installation folder")
    parser.add_argument("--new-race", type=Path, help="Original New Race archive, Nexus file 62044")
    parser.add_argument("--sotor", type=Path, help="Original SOTOR module folder or archive")
    parser.add_argument("--archive-dir", type=Path, action="append", default=[], help="Additional directory containing original vendor archives")
    parser.add_argument("--out", type=Path, default=SOURCE / "output", help="Folder for the generated ZIP files")
    parser.add_argument("--check", action="store_true", help="Only verify prerequisites and inputs")
    parser.add_argument("--yes", action="store_true", help="Do not ask for confirmation")
    return parser.parse_args()


def main():
    args = parse_args()
    interactive = sys.stdin.isatty() and not args.yes and not args.check
    say("Fantasy Calradia local builders")
    say("This prepares seven local packages from your own game files and Nexus downloads.")
    say()

    problems = []
    python = python_version = git = sevenzip = dotnet = game = new_race = sotor = None
    try:
        python, python_version = find_python()
    except InstallError as error:
        problems.append(str(error))
    try:
        git = find_git()
    except InstallError as error:
        problems.append(str(error))
    try:
        sevenzip = find_sevenzip()
    except InstallError as error:
        problems.append(str(error))
    try:
        dotnet = find_dotnet()
    except InstallError as error:
        problems.append(str(error))
    try:
        game = find_game(args.game, interactive=interactive)
        check_deployed_dependencies(game)
    except InstallError as error:
        problems.append(str(error))
    try:
        new_race = find_new_race(args.new_race, interactive=interactive)
    except InstallError as error:
        problems.append(str(error))
    if game and sevenzip:
        try:
            sotor = find_sotor(game, sevenzip, args.sotor, interactive=interactive, extract=not args.check)
        except InstallError as error:
            problems.append(str(error))
    archive_roots = [*download_roots(), *args.archive_dir]
    if new_race:
        archive_roots.append(new_race.parent)
    archive_dirs = sorted({path.parent for path in iter_archives(archive_roots)} | {p.resolve() for p in archive_roots if p.is_dir()})
    if game:
        from build_vendor_compatibility import locate_archives, SOURCE as VENDOR_SOURCE
        try:
            recipe = json.loads((VENDOR_SOURCE / "recipes.json").read_text(encoding="utf-8"))
            selected = locate_archives(recipe, game, archive_dirs)
            say(f"Vendor originals: {len(selected)} verified archives")
        except (FileNotFoundError, ValueError) as error:
            problems.append(str(error))
    say()
    say(f"Python:     {python or 'missing'}{f' ({python_version})' if python_version else ''}")
    say(f"Git:        {git or 'missing'}")
    say(f"7-Zip:      {sevenzip or 'missing'}")
    say(f".NET:       {dotnet or 'missing'}")
    say(f"Game:       {game or 'missing'}")
    say(f"New Race:   {new_race or 'missing'}")
    say(f"SOTOR:      {sotor or 'missing'}")
    say(f"Output:     {args.out.resolve()}")
    say()
    if problems:
        raise InstallError("\n\n".join(problems))

    if args.check:
        say("Prerequisite check passed.")
        return 0

    if interactive:
        answer = input("Start the build? [Y/n] ").strip().lower()
        if answer not in {"", "y", "yes"}:
            say("Cancelled.")
            return 1

    sdk = SOURCE / "editor-free-sdk"
    retinues = SOURCE / "retinues-source"
    ensure_repo(git, SDK_URL, sdk, SDK_COMMIT)
    ensure_repo(git, RETINUES_URL, retinues, RETINUES_COMMIT)
    venv_python = ensure_venv(python)
    output = args.out.resolve()
    output.mkdir(parents=True, exist_ok=True)
    run([
        str(venv_python), str(SOURCE / "build_all.py"),
        "--game", str(game),
        "--new-race", str(new_race),
        "--sevenzip", str(sevenzip),
        "--editor-sdk", str(sdk),
        "--retinues-source", str(retinues),
        "--sotor-module", str(sotor),
        "--out", str(output),
        *[arg for directory in archive_dirs for arg in ("--archive-dir", str(directory))],
    ])
    missing = [name for name in OUTPUT_PACKAGES if not (output / name).is_file()]
    if missing:
        raise InstallError("Build finished without these packages: " + ", ".join(missing))
    say()
    say("The seven local packages are ready:")
    for name in OUTPUT_PACKAGES:
        say(f"  {output / name}")
    say()
    say("Import those ZIP files into Vortex, enable them in the collection profile,")
    say("disable the original SOTOR and BE Settlement Interactions packages.")
    say("Set the generated Compatibility Vendor package to load AFTER its conflicting originals.")
    say("Deploy and sort the load order. Read vendor-rebuild-result.json for the candidate limitation.")
    open_folder(output)
    return 0


if __name__ == "__main__":
    try:
        sys.exit(main())
    except InstallError as error:
        say()
        say("Installation stopped:")
        say(str(error))
        sys.exit(1)
    except KeyboardInterrupt:
        say()
        say("Cancelled.")
        sys.exit(1)
