# Build instructions

## Requirements

- Windows, Bannerlord **1.5.7** and War Sails **1.3.7**.
- Python 3.11, Git, 7-Zip and .NET SDK 10. The C# mod projects target .NET Framework 4.7.2.
- Vortex with Bannerlord (BUTR), pinned Harmony, SOTOR, UIExtenderEx, Calradia Remembers and the collection's other dependencies deployed.
- Original pinned Nexus downloads and game archives for local asset reconstruction. Use the exact source links printed by the local builder.

## Core author packages

Open PowerShell in this repository. Substitute your own installed game path.

```powershell
py -3.11 build_core.py --game "D:\Games\Mount & Blade II Bannerlord" --out .\output-core
```

The build produces four archives containing the five locally compiled assemblies and their associated author data. The build references the game's local DLLs and the installed dependency modules. It verifies ZIP integrity and checks whether the editable module data matches the original release. Build metadata can change the byte hash of a rebuilt DLL. The method bodies and embedded resources of the seven author-owned assemblies were compared with the released binaries during preparation of this source snapshot.

## Local reconstruction tools

Follow the [complete local builder guide](local-build-tools/README.md). After the original dependencies have been installed and deployed through Vortex, run:

```powershell
cd local-build-tools
py -3.11 install.py --check
py -3.11 install.py
```

This workflow compiles the Races and NavigationTools assemblies, prepares the New Race preset, expanded world, Retinues, SOTOR adaptation and local vendor compatibility packages. It creates seven local Vortex-installable ZIPs. See the builder guide for instructions on selecting optional mods, disabling the two original replacement packages, and resolving the overlay's deployment rules.

The installer downloads only the named pinned Git repositories and listed build dependencies. It reads original local game and downloaded mod files. Build outputs are written to dedicated output folders. Game deployment is performed by the player through Vortex.

## Design inputs

`design-source` contains editable scene `.blend` files, procedural geometry generators, the heraldry generator and its original symbol art, and the faith data and generator. The current build uses the reproduced binary scene buffers and editable XML/JSON in the source snapshot. These supplementary inputs are for further authoring; their historical generation entrypoints are separate from the verified release build. Their dependencies include NumPy, Pillow and, for the heraldry generator, `ispc_texcomp` and the player's local game asset descriptors.

## Publish a source repository

The source directory is ready to commit. Do not copy downloaded dependency archives, game files, build output, credentials or save data into a GitHub repository. The provided `.gitignore` excludes common generated output.

For GitHub Desktop, create a repository from this folder, commit the source and publish it under your GitHub account. Alternatively, create a new empty repository on GitHub and run these commands from this folder, using its actual URL:

```powershell
git init -b main
git add .
git commit -m "Publish Fantasy Calradia source review snapshot"
git remote add origin https://github.com/YOUR-USERNAME/FantasyCalradiaReforged.git
git push -u origin main
```

Once the repository is accessible to reviewers, share the URL to `SECURITY-REVIEW.md` in your existing Nexus support correspondence.
