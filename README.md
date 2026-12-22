# Fantasy Calradia Reforged By D3FF

Source review and development snapshot for Beta 0.9.0, Mount & Blade II: Bannerlord 1.5.7 and War Sails 1.3.7. The collection extends Calradia with fantasy peoples, regional troop rosters, magic, politics, invasions, roleplay integration, a larger navigable world and an experimental custom campaign.

- [Nexus author modules](https://www.nexusmods.com/mountandblade2bannerlord/mods/15766)
- [Build instructions](BUILDING.md)
- [Security review evidence](SECURITY-REVIEW.md)
- [Source inventory for quarantined Nexus file 77399](review/nexus-77399/README.md)

## Modules and source locations

| Module | Source |
| --- | --- |
| Races, regional populations and recruitment | `local-build-tools/authored-source/Races` |
| Gameplay, magic, invasions, independence and quests | `local-build-tools/authored-source/Gameplay` |
| Calradia Remembers integration and biographies | `local-build-tools/authored-source/AI` |
| Compatibility fixes and localization | `local-build-tools/authored-source/Compatibility` |
| Commoner dialogue and companion recruitment | `local-build-tools/authored-source/CommonerDialogues` |
| Custom Campaign and The Open Roads | `local-build-tools/authored-source/CustomCampaign` |
| World expansion, navigation and War Sails topography | `local-build-tools/world-expansion` and `local-build-tools/authored-source/NavigationTools` |
| Heraldry, troop equipment, faiths, localization and settlement data | `module-data`, `local-build-tools/races-support` and `local-build-tools/world-support` |
| Local compatibility builders | `local-build-tools`, including `vendor-source` and `sotor-source` |
| Editable authored scene meshes, heraldry illustrations and design generators | `design-source` |

`build_core.py` compiles the five managed assemblies distributed in the four published author packages, including the separate Commoner Dialogues assembly. The local builders compile the Races and NavigationTools assemblies, reproduce the required asset adaptations from exact original downloads, and create the local vendor compatibility packages. The included module data comes from the author release packages, including the public AI data.

## Status

This snapshot is prepared for moderator source review and development. The Local Build Tools 0.9.2 file is quarantined pending Nexus staff review. The newer 0.9.4 review candidate is source-based and has passed local compilation and package checks. The public collection still requires a clean-profile campaign test. The vendor builder retains the original Encounters of Calradia DLL while its customized dialogue and scene changes await a verified source implementation.

## Credits and repository contents

Created and curated by D3FF with AI-assisted development. TaleWorlds game libraries and separately distributed community mods are required from their original sources. Original credits and pinned source references are documented in the local builder instructions; the builder derives the required compatibility data on the player's PC. The standalone DCC local port and private test overlays are excluded from this public source snapshot.

The repository includes editable code, author-created resources and reproducible transformation instructions. Copyright and redistribution permissions for upstream projects remain with their respective authors. A repository license has not yet been selected.
