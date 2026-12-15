# GrimWorld 40,000 - Core Imperialis [Unofficial Continuation]

![GrimWorld Core Imperialis - Unofficial Continuation](About/Preview.png)

![RimWorld](https://img.shields.io/badge/RimWorld-1.7-orange)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Status](https://img.shields.io/badge/Status-Active_Development-green)
![Continuation](https://img.shields.io/badge/Continuation-Unofficial-yellow)

## About

Core Imperialis provides the shared Imperial content foundation of the GrimWorld 40,000 collection. It is an independently maintained unofficial continuation by Harrow Krodarius, preserving the original GrimWorld Team's work.

The current development priority is restoring Core Imperialis for RimWorld 1.7, before migrating the other existing content modules. The initial collection-wide Steam Workshop release is Phase 02, following restoration and standardization of the existing collection excluding Undying Legions.

## Content

Core provides shared Imperial infrastructure, resources, equipment and research, including:

- Corpse starch, medkits and Imperial recreation furniture.
- Shared ammunition and materials, including Adamantium, Auramite and Ceramite.
- Traders that can include content from installed compatible modules.
- Cogitator research and Indoctrination Chamber functionality.
- Shared garage buildings, vehicle-related content and equipment definitions.

Faction-specific content remains in its respective module. Reusable technical machinery belongs in Framework; shared Imperial gameplay and definitions belong here.

## Requirements and installation

| Dependency | Requirement |
| --- | --- |
| RimWorld 1.7 | Current target |
| [GrimWorld Framework continuation](https://github.com/HarrowKrodarius/GrimWorld-Framework) | Required |
| [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) | Required by Framework |
| [Vanilla Expanded Framework](https://steamcommunity.com/sharedfiles/filedetails/?id=2023507013) | Required by Core |
| Vehicle Framework | Optional integration, conditionally loaded |
| Combat Extended | Optional; compatibility primarily maintained by the Combat Extended team |

Combat Extended supports RimWorld 1.7. Combat Extended compatibility for most existing GrimWorld modules is currently provided by patches maintained by the Combat Extended team. Core Imperialis aims to preserve compatibility with these existing patches. Native support may be introduced in the future and will remain optional. See the [collection-wide compatibility documentation](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/COMPATIBILITY.md) for supported modules and current limitations.

Package ID: `Grimworld.Core`. Framework retains `Grimworld.Framework`. Every other GrimWorld content module is expected to explicitly require both. Existing metadata is corrected during the individual migrations.

Install compatible development revisions of Framework and Core in the RimWorld Mods directory. Load Harmony and the required frameworks before Core, then load compatible dependent modules after Core. Respect additional load-order constraints in About.xml. Do not enable original and continuation distributions with duplicate package IDs simultaneously. The current metadata still contains original Framework download links; update them to the continuation's release links during release preparation. No continuation Workshop ID has been assigned in this documentation.

Back up saves before replacing mods or updating game versions. Historical version directories are retained; only 1.7 is the active migration target.

## RimWorld 1.7 migration

### Completed within tested scope

- Migrated the available Core and Mine-Extensions source projects to .NET 10.
- Corrected Cogitator ingredient aggregation and exact consumption, progress, power, research eligibility and state handling. Extended transaction and lifecycle paths remain to be tested.
- Corrected conditional mod detection and research placeholders through shared Framework functionality. Current matching is OR-based; unsupported `Logic="All"` behavior has not been introduced.
- Consolidated garage jobs, designations and shared definitions into Framework while retaining six Core garage building variants. Advanced garage testing passed 28/29 checks; save/load passed 20/20.
- Reviewed the third-party wall inheritance conflict without editing external mods.
- Consolidated shared apparel and sound ownership; modernized folder-based audio definitions and removed duplicate chamber localization.
- Restored Indoctrination Chamber behavior through Framework, retaining Core buildings, research and textures. Targeted in-game testing passed within scope.
- Audited texture loading and removed redundant identical vehicle cabinet textures.
- Reviewed CE patch ownership and compatibility gaps. CE conversion patches remain owned by the CE project; no blanket restoration of removed vanilla ammunition or local takeover of those patches.

The Framework migration also includes reconstructed WeaponSwitch and ShieldApparelFix, corrected equipment restrictions and parry, and a working native Waylith painter. ShieldApparel passed 22/22 manual gameplay checks; the accepted Framework build reproduced all 50 files in the current environment. These results do not establish full Core or collection compatibility.

### Outstanding release work

Essential Cogitator, Chamber and equipment serialization/lifecycle checks, release build and metadata standardization, dependency validation, final minimal startup/gameplay testing and contributor/redistribution review remain. See [ROADMAP.md](ROADMAP.md).

Known full-mod startup findings include CE turret ammunition and melee conversion gaps in other consuming modules, an unresolved shared vehicle stormbolter CE conversion question, and unrelated or unattributed third-party and native warnings. The observed installed CE version is not evidence of official 1.7 support. The Hammer trench component issue belongs to its consuming module migration. Do not attribute all full-mod startup errors or native allocation warnings to Core, or claim all are independently established as preexisting.

## Repository structure

Current LoadFolders.xml activates the repository root, `Common` and `1.7`, plus `1.7/Mods/Vehicles` only when Vehicle Framework is active. The historical 1.6 configuration is retained. The 1.7 assembly directory currently contains Core_Imperialis and Mine-Extensions, with XML documentation and dependency metadata (six files).

Standardize the structure and build configuration during Phase 01, using the [collection repository standard](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/ROADMAP.md#repository-and-file-structure-standard). Preserve historical load behavior, defNames, package IDs, serialized state and balance. Shared assets should not be relocated without verifying all affected load paths.

See [BUILDING.md](BUILDING.md) for developer notes. The unified Core build entry point and final line-ending policy remain to be completed.

## Development and release status

Core is in active development, not a released Workshop continuation. The accepted source baseline before this documentation update is `5e341b381e0be400c74d3845fde97433079e1795` on `feature/rimworld-1.7-migration`. Framework's accepted baseline is `5b5aad5349ef36645f0400eeaaac29e8d051106d` on `staging`.

Functioning legacy Framework assemblies will be retained until after the initial collection release unless a release-blocking defect is demonstrated. No painter rewrite is planned. The broader roadmap is available in the [Framework roadmap](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/ROADMAP.md).

## Credits and licensing

Full credit for the original Core Imperialis source, systems, artwork, definitions and assets belongs to the original GrimWorld Team and its respective contributors. Harrow Krodarius is responsible for this unofficial continuation's migration, compatibility corrections and maintenance. Individual component authorship and applicable redistribution permissions must be reviewed before publication; no unverified individual credits or module-wide license are asserted here. See [NOTICE.md](NOTICE.md).

This non-commercial community continuation is not affiliated with or endorsed by the original GrimWorld Team, Ludeon Studios or Games Workshop. Warhammer 40,000 intellectual property belongs to its respective rights holders.

AI-assisted tools, including ChatGPT, are used for debugging, implementation assistance, documentation and testing procedures. The maintainer reviews changes and remains responsible for development and release decisions. AI assistance does not alter original contributor attribution.

## Project links

- [Original Core Imperialis](https://github.com/GrimWorld-40-000/Core-Imperialis)
- [Unofficial Core Imperialis continuation](https://github.com/HarrowKrodarius/Core-Imperialis)
- [Framework continuation](https://github.com/HarrowKrodarius/GrimWorld-Framework)
- [Core issue tracker](https://github.com/HarrowKrodarius/Core-Imperialis/issues)
- [Collection module directory](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/MODULES.md)
- [Collection compatibility list](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/COMPATIBILITY.md)

**Preserve. Restore. Modernize. Expand.**

*Unofficially continued by Harrow Krodarius.*
