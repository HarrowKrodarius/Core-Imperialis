# GrimWorld 40,000 - Core Imperialis [Unofficial Continuation]

For the most up-to-date information regarding migration progress, planned features, compatibility fixes, known issues and upcoming development, please consult the [GrimWorld Development Board](https://github.com/users/HarrowKrodarius/projects/2). The development board is the primary source for current development status across the GrimWorld collection.

![GrimWorld Core Imperialis - Unofficial Continuation](About/Preview.png)

![RimWorld](https://img.shields.io/badge/RimWorld-1.7-orange)
![Version](https://img.shields.io/badge/Version-1.0.0-blue)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)
![Status](https://img.shields.io/badge/Status-Active_Development-green)
![Continuation](https://img.shields.io/badge/Continuation-Unofficial-yellow)
![License](https://img.shields.io/badge/License-CC_BY--NC--SA_4.0-lightgrey)

## About

Core Imperialis provides the shared Imperial content foundation of the GrimWorld 40,000 collection.

This project is an independently maintained unofficial continuation by Harrow Krodarius, preserving and restoring the original GrimWorld Team's work for RimWorld 1.7.

The current development priority is restoring, migrating and standardizing the existing GrimWorld collection.

Core Imperialis is part of collection Phase 01. The initial collection-wide Steam Workshop release is planned for Phase 02, following restoration and acceptance of the existing content modules, excluding Undying Legions.

## Content

Core provides shared Imperial infrastructure, resources, equipment and research, including:

- Corpse starch.
- GrimWorld medkits.
- Imperial recreation furniture.
- Shared Imperial ammunition and equipment.
- Adamantium, Auramite and Ceramite.
- Traders that can include content from compatible installed modules.
- Cogitator research and STC fragment progression.
- Indoctrination Chamber functionality.
- Shared garage buildings.
- Optional vehicle-related content.
- Shared gameplay definitions and resources used by dependent GrimWorld modules.

Faction-specific content remains in its respective module.

Reusable technical machinery belongs in GrimWorld Framework, while shared Imperial gameplay, definitions and resources belong in Core Imperialis.

## Collection architecture

GrimWorld is maintained as a modular collection.

```text
Harmony
└── GrimWorld Framework
    └── Core Imperialis
        └── GrimWorld content modules
```

Core Imperialis additionally requires Vanilla Expanded Framework.

GrimWorld Framework is independently loadable and must not require Core Imperialis.

Every other GrimWorld content module is expected to explicitly require both GrimWorld Framework and Core Imperialis, with additional dependencies declared only where necessary.

Optional integrations remain conditional.

## Requirements

| Dependency | Requirement |
| --- | --- |
| RimWorld 1.7 | Current supported development target |
| [GrimWorld Framework continuation](https://github.com/HarrowKrodarius/GrimWorld-Framework) | Required |
| [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) | Required by Framework |
| [Vanilla Expanded Framework](https://steamcommunity.com/sharedfiles/filedetails/?id=2023507013) | Required by Core |
| Vehicle Framework | Optional integration |
| Combat Extended | Optional integration |

Package ID: `Grimworld.Core`

GrimWorld Framework package ID: `Grimworld.Framework`

Original package IDs are preserved to maintain dependency relationships and reduce unnecessary compatibility changes.

## Installation

Core Imperialis is currently distributed through its development repository.

Install compatible development revisions of GrimWorld Framework and Core Imperialis in the RimWorld Mods directory.

Load Harmony and the required frameworks before Core Imperialis. Dependent GrimWorld content modules must load after Core.

Respect the additional dependency and load-order constraints declared in each module's `About.xml`.

Do not enable the original and continuation distributions simultaneously when they share the same package ID.

The active RimWorld 1.7 Framework dependency points to the unofficial continuation repository. Historical dependency metadata is retained for reference.

No continuation Steam Workshop ID has been assigned.

Back up your saves before replacing mods or updating game versions.

## Combat Extended compatibility

Combat Extended supports RimWorld 1.7.

Compatibility for most existing GrimWorld modules is currently provided through patches maintained by the Combat Extended team.

Core Imperialis aims to preserve compatibility with those existing integrations without unnecessarily duplicating or replacing upstream conversion patches.

The existence of upstream support for an original GrimWorld module does not establish that every continuation revision has been independently tested or is free of compatibility issues.

Known compatibility investigations include:

- Vehicle turret ammunition conversion gaps in dependent modules.
- Selected melee weapon conversion gaps.
- Shared vehicle stormbolter conversion ownership.
- Module-specific ammunition and projectile definitions.

These issues will be reviewed within the appropriate consuming module migrations and upstream compatibility work.

Native optional Combat Extended support may be introduced in the future where appropriate, while avoiding duplicate or conflicting patches.

Combat Extended will remain optional.

References:

- [Combat Extended supported third-party mods](https://github.com/CombatExtended-Continued/CombatExtended/blob/Development/SupportedThirdPartyMods.md)
- [GrimWorld collection compatibility documentation](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/COMPATIBILITY.md)

## RimWorld 1.7 migration

### Completed within tested scope

- Migrated the maintained Core Imperialis and Mine-Extensions source projects to .NET 10.
- Corrected Cogitator ingredient aggregation, exact consumption, progress, power handling, research eligibility and state management.
- Corrected conditional mod detection and research placeholders through shared Framework functionality.
- Consolidated garage jobs, designations and shared definitions into Framework while retaining six Core garage building variants.
- Reviewed the third-party wall inheritance conflict without editing external mods.
- Consolidated shared apparel and sound ownership.
- Modernized folder-based audio definitions.
- Removed duplicate Indoctrination Chamber localization.
- Restored Indoctrination Chamber integration through Framework while retaining its Core buildings, research and textures.
- Audited texture loading and removed redundant identical vehicle cabinet textures.
- Reviewed Combat Extended patch ownership and compatibility gaps.
- Preserved original gameplay identifiers, namespaces, package IDs and serialized keys.

### Repository standardization

- Standardized the maintained source project layout.
- Flattened the Mine-Extensions source project structure.
- Introduced shared deterministic MSBuild configuration.
- Introduced a unified build and distribution script.
- Removed obsolete tracked development artifacts.
- Established explicit LF handling for maintained source and build files.
- Consolidated shared localization, sounds and textures under `Common`.
- Preserved external weapon animation configuration in `WeaponTweakData`.
- Standardized active Framework dependency metadata.
- Removed the original Workshop publication identifier from the active continuation.
- Preserved historical version directories and conditional vehicle integration configuration.

The resource consolidation relocated ten existing files without changing their contents or filenames.

Two full build-only rebuilds of the standardized source produced six byte-identical candidate artifacts in the established development environment.

Candidate assembly comparison and automated runtime acceptance have completed successfully within the defined validation scope.

## Runtime validation

Previously accepted Core and Framework testing includes:

| Component | Accepted scope |
| --- | --- |
| Cogitator | Corrected implementation and targeted gameplay coverage |
| Garage doors | Six variants, 28/29 advanced checks and 20/20 save/load checks |
| Indoctrination Chamber | Initial, edge-case and regression testing within accepted scope |
| WeaponSwitch | Standalone, non-CE, full-modlist and targeted equipment testing |
| Equipment restrictions and parry | Targeted gameplay and Harmony registration checks |
| ShieldApparel | 22/22 manual gameplay checks, including save/load |
| Framework and Core startup | 35/35 automated checks against the previously accepted distribution |
| Standardized Core distribution | 39/39 automated checks, including 20/20 in-game assertions |

Framework additionally provides the restored native Waylith painter and multi-apparel painting functionality.

These results apply to the distributions and scenarios that were actually tested.

They do not establish complete compatibility with every external mod, historical save or optional integration.

The standardized Core assembly candidate passed 39 of 39 automated runtime checks, including 20 of 20 in-game assertions, with zero detected error markers.

## Known limitations and deferred investigations

The following areas retain documented limitations or deferred validation:

- Exceptional Cogitator transaction, hauling and lifecycle paths.
- Garage passage and pathfinding with actual consuming vehicle modules.
- Extended garage multi-map and exceptional rollback behavior.
- Natural Indoctrination Chamber completion, transport cancellation and occupied destruction.
- Optional WeaponSwitch ammunition retention, delayed switching and exceptional cache behavior.
- Dedicated equipment/parry persistence and cooldown serialization.
- Projectile reflection and exceptional secondary effects.
- Module-specific Combat Extended compatibility gaps.
- External weapon animation configuration ownership.
- Historical version runtime compatibility.

Deferred checks are not equivalent to passed tests.

The standardized distribution preserves both managed assembly identities and dependency references. Decompiled IL is identical to the previously accepted distribution.

All ten relocated resource files remain byte-identical. Direct playback of relocated weapon audio, the relocated Cogitator translations and Vanquisher ammunition textures with Vehicle Framework active were not individually exercised during the final startup test. These checks remain available for relevant consuming module validation.

Previously accepted gameplay scenarios will not be repeated unless a relevant change or demonstrated regression requires them.

Remaining legacy Framework modernization is scheduled after the initial collection-wide release unless a release-blocking defect is demonstrated.

## Repository structure

```text
Core-Imperialis/
├── 1.5/
├── 1.6/
├── 1.7/
│   ├── Assemblies/
│   ├── Defs/          # by definition type, e.g. ThingDefs_Buildings/Security
│   ├── Dormant/       # retained, not loaded
│   ├── Mods/
│   │   ├── CombatExtended/
│   │   ├── LWD/
│   │   └── Vehicles/
│   └── Patches/
├── About/
├── Common/
│   ├── Languages/
│   ├── Mods/
│   │   └── Vehicles/  # vehicle textures and sounds
│   ├── Sounds/
│   └── Textures/
├── Source/
│   ├── Core-Imperialis/
│   ├── Mine-Extensions/
│   ├── Directory.Build.props
│   └── build.sh
├── WeaponTweakData/
├── LoadFolders.xml
├── BUILDING.md
├── LICENSE
├── NOTICE.md
├── README.md
└── ROADMAP.md
```

The active RimWorld 1.7 configuration loads:

- Repository root.
- `Common`.
- `1.7`.
- `Common/Mods/Vehicles` and `1.7/Mods/Vehicles`, when Vehicle Framework is active.
- `1.7/Mods/CombatExtended`, when Combat Extended is active.
- `1.7/Mods/LWD`, when Layered Wall Destruction is active.

The historical 1.6 load configuration is retained.

Historical version directories remain preserved, but RimWorld 1.7 is the only active migration and supported development target.

The original 1.5 archive configuration included `Common`. Historical runtime compatibility following resource consolidation has not been independently validated.

The active assembly distribution contains:

- `Core_Imperialis.dll`
- `Mine-Extensions.dll`
- Corresponding XML documentation files.
- Corresponding dependency manifests.

The expected distribution contains six files.

## Building

Core Imperialis uses a unified build entry point.

From the repository root:

```bash
bash Source/build.sh
```

For a complete rebuild:

```bash
bash Source/build.sh --rebuild
```

To build without replacing active assemblies:

```bash
bash Source/build.sh --build-only
```

To verify an existing distribution:

```bash
bash Source/build.sh --verify
```

Close RimWorld and preserve the previously accepted distribution before replacing active assemblies.

See [BUILDING.md](BUILDING.md) for requirements, supported options, dependency configuration and validation procedures.

## Development workflow

Development follows four stages:

1. Investigation.
2. Implementation.
3. Build and validation.
4. Commit and integration.

Development tasks use independent step numbering:

```text
Module - Type: Task - Step XX: Action
```

Each distinct task starts at Step 01.

Historical migration milestone numbers are retained for traceability, but continuous 29.x.x development numbering is no longer used.

Development branches contain scoped changes. Accepted changes are integrated into the appropriate migration and staging branches.

Stable `main` remains protected until release readiness and maintainer approval.

Source, configuration and resource changes are committed separately from generated runtime distribution changes.

See [ROADMAP.md](ROADMAP.md) for the current development scope.

## Development and release status

Core Imperialis remains in active development.

The source layout, build system, resource organization and dependency metadata have been standardized.

The standardized Core migration candidate has passed technical acceptance within the defined scope. Integration is tracked through the development and staging branch history.

The initial public Workshop release will take place during collection Phase 02, following restoration of the remaining existing content modules within the approved release scope.

Functioning legacy Framework systems will remain available until their scheduled modernization unless a demonstrated defect requires earlier work.

The collection-wide development plan is available in the [Framework roadmap](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/ROADMAP.md).

No release dates are guaranteed.

## Credits and licensing

Full credit for the original Core Imperialis source, systems, artwork, definitions and assets belongs to the original GrimWorld Team and its respective contributors.

Harrow Krodarius is responsible for the unofficial continuation's migration, compatibility corrections, repository standardization and ongoing maintenance.

Individual component authorship and applicable redistribution permissions must be reviewed before public distribution.

The Original GrimWorld Team publishes its modules under Creative Commons Attribution-NonCommercial-ShareAlike 4.0 International. Material covered by that license remains subject to its terms; continuation adaptations of that material use the same license to the extent that the maintainer holds the necessary rights. This does not establish blanket permission for third-party assets, historical assemblies or underlying intellectual property.

See [LICENSE](LICENSE) and [NOTICE.md](NOTICE.md).

This non-commercial community continuation is not affiliated with, sponsored by or endorsed by the original GrimWorld Team, Ludeon Studios or Games Workshop.

Warhammer 40,000 and associated intellectual property belong to their respective rights holders.

AI-assisted tools are used for debugging, implementation assistance, documentation and testing procedures.

The maintainer reviews changes and remains responsible for development and release decisions. AI assistance does not alter original contributor attribution.

## Project links

- [Original Core Imperialis repository](https://github.com/GrimWorld-40-000/Core-Imperialis)
- [Unofficial Core Imperialis continuation](https://github.com/HarrowKrodarius/Core-Imperialis)
- [GrimWorld Framework continuation](https://github.com/HarrowKrodarius/GrimWorld-Framework)
- [Core Imperialis issue tracker](https://github.com/HarrowKrodarius/Core-Imperialis/issues)
- [Collection module directory](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/MODULES.md)
- [Collection compatibility list](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/COMPATIBILITY.md)
- [Collection development roadmap](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/ROADMAP.md)

---

**Preserve. Restore. Modernize. Expand.**

*Unofficially continued by Harrow Krodarius.*
