# Core Imperialis - Development Roadmap

## Current objective

The restoration of Core Imperialis for RimWorld 1.7 (Phase 01) is complete. Version 1.0.0 was released on 2026-12-22: [Steam Workshop page](https://steamcommunity.com/sharedfiles/filedetails/?id=3860693770), part of the [GrimWorld Unofficial collection](https://steamcommunity.com/sharedfiles/filedetails/?id=3860700249).

Current work is maintenance and bug fixes. The order of new work across the collection is in the [collection-wide roadmap](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/main/ROADMAP.md#current-order-of-work).

## Development workflow

All development tasks follow four stages:

1. Investigation.
2. Implementation.
3. Build and validation.
4. Commit and integration.

Investigation must establish actual ownership, implementation behavior and relevant compatibility requirements before changes are made.

Implementation should preserve existing functionality unless a demonstrated defect or approved feature requires a change.

Validation should use reproducible builds, relevant automated checks and targeted gameplay testing.

Accepted gameplay tests do not need to be repeated without a relevant change.

Source, configuration and resource changes are committed separately from generated runtime distribution changes.

Accepted changes are integrated into the appropriate migration and staging branches.

Stable `main` remains unchanged until release readiness and maintainer approval.

## Development task naming

Development tasks use the following naming convention:

```text
Module - Type: Task - Step XX: Action
```

Examples:

```text
Core Imperialis - Refactor: Repository Standardization - Step 01: Review shared resources
Core Imperialis - Fix: Cogitator - Step 01: Investigate reported issue
Core Imperialis - Feature: Shared Imperial Infrastructure - Step 01: Define requirements
```

Each distinct task starts at Step 01.

Step counters increment only within their respective task.

Development types include:

| Type | Purpose |
| --- | --- |
| Feature | New functionality |
| Fix | Correction of an existing defect |
| Refactor | Structural improvement without unnecessary gameplay changes |
| Migration | Game version or dependency migration |
| Compatibility | Integration with another module or external mod |
| Documentation | Documentation and project information |
| Test | Targeted validation and testing |
| Hotfix | Urgent corrective work |
| Experiment | Isolated exploratory development |
| Release | Release preparation and publication |

The historical continuous 29.x.x numbering was retired after checkpoint 29.14.6.

Existing historical milestone references remain preserved for traceability.

Collection roadmap phases are independent of development task numbering.

## Historical migration milestones

| Migration milestone | Status |
| --- | --- |
| 29.1 - Repository audit | Completed |
| 29.2 - Version and dependency inventory | Completed |
| 29.3 - Repository cleanup | Completed within migration scope |
| 29.4 - Source and assembly analysis | Completed |
| 29.5 - .NET 10 migration | Completed within accepted scope |
| 29.6 - Cogitator and conditional patches | Accepted within tested scope |
| 29.7 - Garage doors | Accepted; extended integration paths retained |
| 29.8 - Shared XML ownership | Accepted; cross-module follow-up retained |
| 29.9 - Wall inheritance conflict | Investigated; no external mods modified |
| 29.10 - Indoctrination Chamber | Accepted within tested scope |
| 29.11 - CE audit, WeaponSwitch and equipment/parry | Accepted within tested scope |
| 29.12 - Texture and gameplay compatibility | Accepted within tested scope |
| 29.12.9 - General legacy apparel restriction modernization | Deferred to collection Phase 03 |
| 29.12.10 - Documentation | Completed |
| 29.13 - Lifecycle and serialization review | Closed within accepted scope; limitations retained |
| 29.14.1–29.14.6 - Source and build standardization | Completed |
| Remaining 29.14 scope | Continued under Repository Standardization |
| Remaining 29.15 scope | Continued under the new development workflow |

Historical milestones describe the work completed and accepted during the migration.

They do not imply that every possible runtime scenario was exercised.

## Current development task

### Core Imperialis - Refactor: Repository Standardization

Development branch:

```text
refactor/core-standardization
```

The task continues the previously completed source and build standardization work.

#### Stage 1 - Investigation

- [x] Review maintained source project paths.
- [x] Review unified build configuration.
- [x] Review root and Common resource ownership.
- [x] Review resource collisions and historical loading configuration.
- [x] Review conditional vehicle resource paths.
- [x] Review external weapon animation configuration ownership requirements.
- [x] Review active dependency metadata.
- [x] Review existing contributor and licensing notices.

#### Stage 2 - Implementation

- [x] Standardize maintained source project layout.
- [x] Flatten Mine-Extensions source structure.
- [x] Establish shared deterministic MSBuild configuration.
- [x] Establish unified build and distribution commands.
- [x] Remove obsolete tracked development artifacts.
- [x] Standardize maintained source line endings.
- [x] Consolidate shared localization, sounds and textures.
- [x] Preserve historical version directories.
- [x] Preserve external WeaponTweakData at the repository root.
- [x] Update active Framework dependency links.
- [x] Update Core metadata description.
- [x] Preserve original package IDs, credits and historical dependency metadata.
- [x] Update repository build documentation and development roadmap.

#### Stage 3 - Build and validation

- [x] Compile both maintained projects successfully.
- [x] Verify reproducible candidate builds in the established environment.
- [x] Verify byte-identical relocated resources.
- [x] Verify historical version directories remain unchanged.
- [x] Compare meaningful candidate assembly differences against the previously accepted distribution.
- [x] Confirm assembly identities and dependency references remain appropriate.
- [x] Preserve the recoverable six-file accepted runtime distribution.
- [x] Install the standardized runtime distribution.
- [x] Verify the complete active distribution using the unified build script.
- [x] Perform targeted automated startup and integration validation using RuntimeTestRunner.
- Targeted resource checks retained for relevant consuming module validation; no broad gameplay repetition required.

Previously accepted gameplay tests remain valid for their tested scope and do not require automatic repetition.

#### Stage 4 - Commit and integration

Integrate the accepted Core candidate using separate source and runtime distribution commits.

Publish the development branch and integrate it into the Core migration branch, followed by staging. Actual commit and integration status is recorded in Git history.

After successful integration, proceed to the remaining existing GrimWorld module migrations.

Stable main promotion is not part of this task.

## Accepted gameplay and runtime coverage

| Component | Accepted scope |
| --- | --- |
| Cogitator | Corrected implementation and targeted gameplay validation |
| Conditional patches | Minimal, full and settings-based validation |
| Garage doors | Six variants, 28/29 advanced checks and 20/20 save/load checks |
| Shared XML definitions | Standalone and integration validation |
| Indoctrination Chamber | Initial, edge-case and regression validation |
| WeaponSwitch | Standalone, non-CE, full-modlist and targeted equipment validation |
| Equipment restrictions and parry | Targeted gameplay checks and verified Harmony registrations |
| ShieldApparel | 22/22 manual gameplay checks, including save/load |
| Framework and Core startup | 35/35 automated checks against the previously accepted distribution |
| Standardized Core distribution | 39/39 automated checks, including 20/20 in-game assertions |

The standardized Core distribution passed its separate automated acceptance run: 39/39 total checks, including 20/20 in-game assertions, with zero detected error markers.

Deferred tests must not be represented as passed tests.

## Deferred investigations and limitations

The following work is retained for targeted follow-up when a relevant defect, consuming module migration or scheduled modernization requires it.

### Cogitator

- Exceptional transaction rollback.
- Late hauling after cancellation.
- Extended minification and destruction paths.
- Additional research eligibility and save/load scenarios.
- Exceptional job and user interface behavior.

### Garage doors

- Actual vehicle passage and pathfinding during vehicle-consuming module migrations.
- Multi-map behavior.
- Forbidden-state transfer.
- Exceptional replacement and rollback behavior.

### Indoctrination Chamber

- Natural completion.
- Transport cancellation.
- Occupied destruction.
- Additional persistence coverage where warranted.

### WeaponSwitch

- Optional ammunition retention across different ammunition sets.
- Delayed switching jobs.
- Historical nested cache behavior.
- Exceptional rollback and disposal paths.

### Equipment restrictions and parry

- Dedicated persistence and cooldown serialization validation.
- Projectile reflection behavior.
- Exceptional secondary effects.
- Module-specific equipment restriction consumers.

### Legacy Framework systems

General legacy apparel restriction modernization and other functioning retained legacy systems are scheduled for collection Phase 03.

Do not reconstruct or replace functioning legacy systems during Core finalization unless a demonstrated release-blocking defect requires it.

### Historical versions

Historical version directories remain preserved.

The active migration target is RimWorld 1.7.

Historical runtime compatibility following shared resource consolidation has not been independently tested.

## Cross-module follow-up

Shared definitions and reusable technical behavior should not be unnecessarily duplicated across the collection.

Address remaining cross-module ownership and compatibility issues during the appropriate consuming module migrations.

### Shared definitions

- Review remaining duplicate apparel definitions.
- Review remaining duplicate sound definitions.
- Resolve differing projectile definitions using distinct identifiers where necessary.
- Preserve projectile balance and existing references.
- Review shared vehicle stormbolter conversion ownership.
- Preserve original defNames and package IDs unless a justified compatibility correction requires otherwise.

### External weapon animation configuration

Core currently retains external weapon animation configuration under `WeaponTweakData`.

The existing files principally reference Angels of Death and an external Warhammer genetics module.

Their loading behavior and appropriate ownership must be established before relocating or removing them.

Do not blindly transfer external compatibility files into Common or another content module.

### Module-specific compatibility

- Review the Hammer of the Imperium trench component during its migration.
- Review module-specific vehicle ammunition and turret integration.
- Review module-specific melee weapon compatibility.
- Review optional integration metadata and conditional loading.
- Ensure all other GrimWorld content modules explicitly require Framework and Core.

### Combat Extended

Combat Extended supports RimWorld 1.7.

Existing Combat Extended conversion patches remain owned and maintained upstream by the Combat Extended project.

Review compatibility gaps in the appropriate consuming modules and contribute upstream where appropriate.

Do not blindly restore removed vanilla ammunition or duplicate existing conversion patches.

Native optional Combat Extended support may be introduced in the future without conflicting with upstream compatibility.

## Collection roadmap

### Phase 01 - Existing collection restoration

Status: Complete.

The existing GrimWorld collection was restored, migrated and standardized. The original Undying Legions module was not restored.

Scope included:

- RimWorld 1.7 compatibility.
- Maintained source migration.
- Repository and directory standardization.
- Shared resource and definition ownership.
- Dependency metadata.
- Unified and reproducible build infrastructure.
- Targeted runtime validation.
- Contributor attribution and documentation.

### Phase 02 - Initial Steam Workshop release

Status: Complete; version 1.0.0 of all ten modules was released on 2026-12-22.

Release requirements included:

- Accepted module distributions.
- Appropriate dependency declarations.
- Verified release package contents.
- Preservation of original contributor attribution.
- Review of applicable licensing and redistribution permissions.
- Continuation-specific Workshop publication metadata.
- Promotion of accepted releases to stable branches.

Do not publish to the original Workshop items.

### Phase 03 - Legacy modernization and technical debt

Modernize remaining functioning legacy components and address deferred technical debt.

Prioritize demonstrated defects, maintainability and appropriate regression coverage.

### Phase 04 - Genetics and Constructs Framework

Develop a separate Genetics and Constructs Framework. Its first version is built together with the Necrons (Phase 05).

Generic genetic systems belong in the dedicated framework, while shared Imperial genes and implants belong in Core and faction-specific content belongs in its respective module.

### Phase 05 - Necrons, built from scratch

Build a new Necron faction from scratch, with its own faction core (Core-Necrodermis). The earlier plan to restore the original Undying Legions module was dropped on 2026-12-23, and none of its content is used. See the [Necron roadmap](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/main/NECRONS.md).

The Necrons do not use Core Imperialis, which stays Imperium-only.

### Phase 06 - Advanced genetic updates

Expand genetic and biological functionality across the existing GrimWorld content modules.

Preserve appropriate ownership and dependency boundaries.

### Phase 07 - Optional Psychic Framework

Develop a separate optional Psychic Framework.

Avoid unnecessary mandatory dependencies for modules that do not require psychic systems.

### Phase 08 - Legacy quests and Deathwatch restoration

Review and restore legacy quest functionality and Deathwatch content where technically appropriate and permitted.

### Phase 09 - Future expansions

Develop additional GrimWorld content and systems following restoration and modernization of the original collection.

## Licensing and publication safeguards

Preserve all applicable original contributor notices and attribution.

Public source availability does not independently establish redistribution permission.

The Framework's licensing terms must not automatically be applied to Core Imperialis or other modules.

Review original module licensing, individual component rights and artwork permissions before public distribution.

See [NOTICE.md](NOTICE.md).

## Ongoing maintenance

Bug fixes, localization, compatibility maintenance and documentation improvements continue throughout all collection phases.

Development priorities may change when a demonstrated release-blocking defect or dependency requirement warrants it.

No guaranteed release dates are provided.

---

**Preserve. Restore. Modernize. Expand.**
## Standardized Core candidate acceptance

Acceptance date: 2026-12-16.

| Validation | Result |
| --- | --- |
| Maintained projects | 2 successfully compiled |
| Reproducible candidate artifacts | 6/6 |
| Relocated resources | 10/10 byte-identical |
| Managed assembly identities | 2/2 preserved |
| Managed dependency references | Unchanged |
| Decompiled IL | Identical |
| Runtime distribution | 6/6 verified |
| Automated runtime checks | 39/39 passed |
| In-game assertions | 20/20 passed |
| Unexpected error markers | 0 |
| Expected active modules | 11/11 |
| Original configuration and saves | Unchanged |

RuntimeTestRunner profile: `framework-core`.

Acceptance specification: `core-imperialis` with candidate-specific hashes
and conditional vehicle definition assertions.

Acceptance run ID: `3c3c8eab7158474aa368c65d8e38d044`.

Accepted assembly SHA256 checksums:

```text
Core_Imperialis.dll
d59d2aadc4634fa86f8175e1bbfe0609ec5bbd5779ea94b538e4779ed3379980

Mine-Extensions.dll
d345c532c7132e997404f9599d4177ae7d1c12aedd1a990abbd3c23e939e8c39
```

The reusable Core runtime specification retains the assembly identity
and required definition checks without restricting optional vehicle
integration or future assembly checksums.

Direct validation of the relocated localization, weapon audio playback
and Vanquisher ammunition textures remains available for targeted
follow-up during relevant consuming module migrations.

Historical version runtime compatibility, deferred exceptional gameplay
paths and public redistribution permissions remain outside this
technical acceptance scope.
