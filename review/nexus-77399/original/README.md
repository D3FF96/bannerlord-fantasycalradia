# Fantasy Calradia Reforged By D3FF — local build tools

For Beta 0.9.0, Bannerlord 1.5.7 and War Sails 1.3.7.

These tools assemble the New Race compatibility preset, Fantasy Calradia Races, Fantasy Calradia World, Retinues, and the Spells of the Old Realms compatibility adaptation on your own PC. The input archives and asset data come from your own Nexus downloads and game installation. The tools write Vortex-installable ZIPs to the `output` folder. The game must be closed during installation and deployment.

The race and world support files are in the `races-support` and `world-support` folders. Keep those folders beside the builder scripts.

## Install with one command

1. Install [Python 3.11](https://www.python.org/downloads/), [Git for Windows](https://git-scm.com/download/win), [7-Zip](https://www.7-zip.org/) and [.NET SDK 10](https://dotnet.microsoft.com/download). Vortex already includes a usable 7-Zip.
2. In Vortex, install the collection and deploy it once so World Map Expanded, original SOTOR, Harmony, UIExtenderEx and MCM are present in the game folder.
3. Download the original [New Race 1.4.5 file 62044](https://www.nexusmods.com/mountandblade2bannerlord/mods/6505?tab=files&file_id=62044) and leave the archive in Downloads or in the Vortex downloads folder. Do not unpack or rename it into a different archive.
4. Extract this tools archive to an ordinary working directory.
5. Double-click `Install.bat`.

The installer finds the game, 7-Zip, the original New Race archive and the original SOTOR files, downloads the two pinned source repositories, creates a local Python environment, and builds all five packages. If a required file is missing, it prints the download link and asks for the path.

When the build finishes, import these files from the `output` folder into Vortex:

- `NewRace-1.4.5-BL1.5.7-VanillaBody-CustomWeight-local-r4.zip`
- `FantasyCalradia-Races-0.9.0-LOCAL.zip`
- `FantasyCalradia-World-0.9.0-LOCAL.zip`
- `Retinues-local-BL1.5.7-459762b.zip`
- `SOTOR-3.7.1-BL1.5.7-FC-LOCAL.zip`

Enable the generated packages in the collection profile. Disable the original SOTOR package, because the generated module keeps the same module ID. Then deploy and sort the load order.

If the installed SOTOR module was already replaced by the generated package, the installer uses the original Nexus archive from the Vortex downloads folder.

## Manual build

Use this only if you need to rebuild a single package or the installer cannot find a path.

```powershell
git clone https://github.com/theartur2000/bannerlord-editor-free-sdk.git .\editor-free-sdk
git -C .\editor-free-sdk checkout 211907728117ec836998b72908f84238a2d179c2
git clone https://github.com/bolaft/bannerlord-retinues.git .\retinues-source
git -C .\retinues-source checkout 459762b575a26fc0685f827810aed24484b2bd72
py -3.11 -m venv .\build-env
.\build-env\Scripts\python.exe -m pip install -r .\requirements-world.txt
.\build-env\Scripts\python.exe .\build_all.py --game "D:\Games\Mount & Blade II Bannerlord" --new-race "C:\Downloads\New Race original.7z" --sevenzip "C:\Program Files\7-Zip\7z.exe" --editor-sdk .\editor-free-sdk --retinues-source .\retinues-source --sotor-module "D:\Games\Mount & Blade II Bannerlord\Modules\SOTOR" --out .\output
```

`build_all.py` needs the original unmodified SOTOR module. After the generated SOTOR package has been deployed, point `--sotor-module` at a freshly extracted original copy, or run `Install.bat` again.

Individual builders remain available as `build_new_race_local.py`, `build_races.py`, `build_world.py`, `build_retinues.py` and `build_sotor.py`.

World Map Expanded must be the exact [file 73836](https://www.nexusmods.com/mountandblade2bannerlord/mods/14911?tab=files&file_id=73836), internal module WarSailsExpanded v0.12.10. Original SOTOR must be [file 69575](https://www.nexusmods.com/mountandblade2bannerlord/mods/12303?tab=files&file_id=69575).

## Credits

- New Race — zeroas136977.
- World Map Expanded — ztl0926.
- Spells of the Old Realms — Arkenfagen.
- Retinues — bolaft.
- Bannerlord Editor-Free SDK — theartur2000 and contributors.
- Fantasy Calradia — D3FF, developed with AI assistance.
