# Nexus security review — Local Build Tools

**Nexus author:** D3FFLP

**Quarantined file:** [Fantasy Calradia — Local Build Tools 0.9.2, file 77399](https://www.nexusmods.com/mountandblade2bannerlord/mods/15766?tab=files&file_id=77399)

**SHA-256:** `ab40b336c43e92ebf9e1825ab49e5464159232d7db0fbd588bde745b761935b9`

## Existing VirusTotal result

The VirusTotal report linked from Nexus was inspected on 22 December 2026. Its Detection page showed **0 of 67 security vendors flagged the file as malicious**. The report lists archive and behavior tags including `contains-pe`, `detect-debug-environment` and `long-sleeps`. These tags are displayed report metadata. The exact Nexus internal check that triggered quarantine is unknown and requires staff review.

- [VirusTotal result for the exact archive SHA-256](https://www.virustotal.com/gui/file/ab40b336c43e92ebf9e1825ab49e5464159232d7db0fbd588bde745b761935b9/detection)
- [Nexus quarantine policy and manual review procedure](https://help.nexusmods.com/article/117-why-has-my-mod-been-quarantined)

## Original uploaded version 0.9.2

The uploaded ZIP contains Python source, a batch launcher invoking Python, two author-owned .NET DLLs and ordinary data/asset files. The [original member inventory](review/nexus-77399/original-file-manifest.json) records every member's SHA-256 and the corresponding source path. The historical launcher and changed Python files are included for direct source review. The C# projects and embedded resource inputs corresponding to the two compiled DLLs are supplied in `local-build-tools/authored-source`.

## Source review candidate 0.9.4

The newer local builder source is available in `local-build-tools`. All 108 original members of the 0.9.4 review ZIP correspond to the [review inventory](local-build-tools-0.9.4-inventory.json). The additional C# projects and resources in the repository provide source for every author-owned assembly distributed with the collection.

The review candidate compiles the two formerly included author-owned assemblies on the player's PC. It uses Python source directly for installation, with no executable launcher or nested conventional archive. The source for the historical batch launcher is retained separately for inspection. The author has requested staff review and retained the quarantined file.

## Verification

- All seven authored managed assemblies compiled without warnings or errors using .NET SDK 10 and the pinned game dependencies.
- The method-body comparisons found 1,570 matching methods, no changed, added or removed methods against the corresponding release assemblies. Embedded resource content matched byte-for-byte.
- The four core output ZIPs passed integrity verification and retained the published data. The Races and World ZIPs passed their 27-member and 15-member checks. The World package test used the previously verified map-stage payload; the map generation code is unchanged.
- The local vendor builder separately verified 57 XML/XSLT trees, compiled 29 XSLT files and reproduced nine DLLs byte-for-byte. The customized Encounters DLL is the remaining exception to the vendor reconstruction workflow.
- Full clean-profile gameplay validation is pending.

The source and build steps are supplied so Nexus staff can independently inspect the implementation. No authentication keys are required for the local builders. The tools use the player's own game and mod archives, the named Git repositories and the pinned build dependencies.
