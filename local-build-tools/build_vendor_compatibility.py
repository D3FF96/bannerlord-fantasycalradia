"""Reconstruct tested vendor adaptations from the pinned original downloads.

This is the source candidate for the next local builder release. The original
Encounters DLL is retained until its customized scene changes have a verified
source implementation.
"""

from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path, PurePosixPath
import subprocess
import tempfile
from zipfile import ZIP_DEFLATED, ZipFile, is_zipfile

from vendor_xml_recipe import apply_xml

ROOT = Path(__file__).resolve().parent
SOURCE = ROOT / 'vendor-source'
OVERLAY = 'FantasyCalradia-Compatibility-Vendor-LOCAL.zip'
BESI = 'FantasyCalradia-BESI-LOCAL.zip'
BESI_MODULE = 'Modules/BannerlordExpanded.SettlementInteractions/'


def sha256(data):
    return hashlib.sha256(data).hexdigest()


def archive_hash(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()


def locate_archives(manifest, game, directories):
    candidates = [p for directory in directories if directory.is_dir() for p in directory.iterdir()
                  if p.is_file() and p.suffix.lower() in {'.zip', '.7z', '.rar'}]
    selected = {}
    for name, metadata in manifest['archives'].items():
        if metadata['optional'] and not (game / 'Modules' / metadata['module']).is_dir():
            continue
        exact = [p for p in candidates if p.name == name and p.stat().st_size == metadata['size']]
        same_size = [p for p in candidates if p.stat().st_size == metadata['size'] and p not in exact]
        archive = next((p for p in exact + same_size if archive_hash(p) == metadata['sha256']), None)
        if archive is None:
            raise FileNotFoundError(f"Missing original {name}. Download {metadata['url']}")
        selected[name] = archive
    return selected


def read_member(archive, member, sevenzip):
    if is_zipfile(archive):
        with ZipFile(archive) as source:
            return source.read(member)
    return subprocess.run([str(sevenzip), 'x', '-so', '-spd', str(archive), member],
                          check=True, stdout=subprocess.PIPE, stderr=subprocess.PIPE).stdout


def write_zip(path, entries):
    with ZipFile(path, 'w', compression=ZIP_DEFLATED) as result:
        for name, data in sorted(entries.items()):
            safe = PurePosixPath(name)
            if safe.is_absolute() or '..' in safe.parts or safe.parts[0] != 'Modules':
                raise ValueError(f'Unsafe output member {name}')
            result.writestr(name, data)
    with ZipFile(path) as result:
        if result.testzip() is not None or len(result.namelist()) != len(entries):
            raise ValueError(f'ZIP integrity failure: {path.name}')
        for name, data in entries.items():
            if sha256(result.read(name)) != sha256(data):
                raise ValueError(f'ZIP output mismatch: {name}')


def build(game, directories, sevenzip, output):
    manifest = json.loads((SOURCE / 'recipes.json').read_text(encoding='utf-8'))
    selected = locate_archives(manifest, game, directories)
    output.mkdir(parents=True, exist_ok=True)
    generated = {}
    for entry in manifest['xml']:
        if entry['archive'] in selected:
            original = read_member(selected[entry['archive']], entry['member'], sevenzip)
            generated[entry['path']] = apply_xml(original, entry)
    with tempfile.TemporaryDirectory(prefix='fc-vendor-build-', dir=output) as temp:
        workspace = Path(temp)
        artifacts = workspace / 'compiled'
        subprocess.run(['dotnet', 'build', str(ROOT / 'sotor-source/managed/ModuleCompatibility.csproj'),
                        '-c', 'Release', '--artifacts-path', str(artifacts), f'-p:GameDir={game}',
                        '-p:NuGetAudit=false'], check=True)
        tool = artifacts / 'bin/ModuleCompatibility/release/ModuleCompatibility.dll'
        for index, entry in enumerate(manifest['binaries']):
            if entry['archive'] not in selected:
                continue
            data = read_member(selected[entry['archive']], entry['member'], sevenzip)
            if sha256(data) != entry['source_sha256']:
                raise ValueError(f"Incorrect original DLL: {entry['path']}")
            if entry['operation'] != 'rename':
                before, after = workspace / f'{index}-original.dll', workspace / f'{index}-output.dll'
                before.write_bytes(data)
                command = ['dotnet', str(tool), str(game), entry['operation'], str(before)]
                if entry['operation'] == 'bannerslide-defaults':
                    command.append(str(SOURCE / 'appearance.json'))
                subprocess.run([*command, str(after)], check=True)
                data = after.read_bytes()
            if sha256(data) != entry['target_sha256']:
                raise ValueError(f"DLL reconstruction mismatch: {entry['path']}")
            generated[entry['path']] = data
        for entry in manifest['additions']:
            if entry['archive'] not in selected:
                continue
            data = (SOURCE / entry['file']).read_bytes()
            if sha256(data) != entry['sha256']:
                raise ValueError(f"Authored event data mismatch: {entry['file']}")
            generated[entry['path']] = data

        # Settlement Interactions needs a complete local replacement because
        # the original DLL is renamed, rather than left beside the generated one.
        besi_entry = next(e for e in manifest['binaries'] if e['path'].startswith(BESI_MODULE))
        besi_files = {}
        original_root = besi_entry['member'].split('/bin/', 1)[0] + '/'
        with ZipFile(selected[besi_entry['archive']]) as original:
            for name in original.namelist():
                if name.startswith(original_root) and not name.endswith('/') and name != besi_entry['member']:
                    besi_files[BESI_MODULE + name[len(original_root):]] = original.read(name)
        for name in [name for name in generated if name.startswith(BESI_MODULE)]:
            besi_files[name] = generated.pop(name)
        write_zip(workspace / BESI, besi_files)
        write_zip(workspace / OVERLAY, generated)
        (workspace / BESI).replace(output / BESI)
        (workspace / OVERLAY).replace(output / OVERLAY)

    unresolved = [e for e in manifest['unresolved'] if e['archive'] in selected]
    report = {'selected_original_archives': len(selected), 'verified_overlay_files': len(generated),
              'verified_besi_files': len(besi_files), 'unresolved': unresolved}
    (output / 'vendor-rebuild-result.json').write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(f'Created {OVERLAY} and {BESI}; verified {len(generated)} overlay and {len(besi_files)} replacement files.')
    if unresolved:
        print('Candidate limitation: the original Encounters DLL is retained. See vendor-rebuild-result.json.')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--game', type=Path, required=True)
    parser.add_argument('--archive-dir', type=Path, action='append', required=True)
    parser.add_argument('--sevenzip', type=Path, required=True)
    parser.add_argument('--out', type=Path, required=True)
    args = parser.parse_args()
    build(args.game.resolve(), [p.resolve() for p in args.archive_dir], args.sevenzip.resolve(), args.out.resolve())
