# Core Imperialis - Migration Roadmap

## Current objective

Complete Core Imperialis as part of Phase 01 of the [collection-wide roadmap](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/ROADMAP.md). The initial public Workshop release is Phase 02 after all existing modules except Undying Legions have been restored. Core is the current migration priority.

## Completed milestones

| Migration milestone | Status |
| --- | --- |
| 29.6 - Cogitator and conditional patches | Accepted within tested scope |
| 29.7 - Garage doors | Accepted; remaining extended paths documented |
| 29.8 - Shared XML ownership | Accepted; remaining cross-module duplicates tracked |
| 29.9 - Wall inheritance conflict | Investigated; no external mods modified |
| 29.10 - Indoctrination Chamber | Accepted within tested scope |
| 29.11 - CE audit, WeaponSwitch and maintained equipment/parry | Accepted within tested scope; CE conversion gaps and persistence tests retained |
| 29.12 - Texture and gameplay compatibility | ShieldApparel accepted 22/22; painter preserved |
| 29.12.9 - General legacy apparel restriction review | Deferred to collection Phase 03 |
| 29.12.10 - Documentation | Current documentation update |

## 29.13 - Essential lifecycle and serialization

- [ ] Verify essential Cogitator transactions, hauling, research eligibility, destruction/minification and persistence; record optional or exceptional paths not exercised.
- [ ] Verify Chamber natural completion, transport cancellation and occupied destruction, including save/load where relevant.
- [ ] Verify garage passage and pathfinding when Vehicle Framework is active; retain optional multi-map, forbidden-transfer and exceptional rollback limitations if not exercised.
- [ ] Verify dedicated equipment/parry persistence and cooldown serialization; evaluate projectile reflection and secondary effects as warranted.
- [ ] Verify essential minimal Core gameplay without CE, and optional integrations where supported by fixtures.
- [ ] Classify outstanding native warnings and other startup errors according to evidence and severity. Fix demonstrated release blockers, not unrelated third-party issues.

Use isolated saves/configuration and targeted runtime tests. Do not repeat accepted ShieldApparel tests without a relevant change.

## 29.14 - Structure, build and metadata standardization

- [ ] Inventory actual Core project paths, source, output and load folders.
- [ ] Align repository layout, shared resource ownership, directory naming, conditional integrations, Git ignore rules and line endings with the collection standard, without changing historical behavior.
- [ ] Standardize shared MSBuild properties and unified Core build commands.
- [ ] Verify a clean build and reproducible distribution in the current environment; no external game or Harmony assemblies in the package.
- [ ] Review About.xml dependencies, load order, description, version support, continuation branding and actual dependency links.
- [ ] Preserve original author metadata and identify individual contributors and component rights from reliable original records.

## 29.15 - Core migration completion and release candidate

- [ ] Resolve remaining Core-specific release-blocking defects.
- [ ] Complete clean installation, essential save/load and minimal Framework + Core acceptance checks.
- [ ] Record known limitations without claiming complete CE or historical-save compatibility.
- [ ] Complete README, notices, verified license information and release package review.
- [ ] Commit source and distribution separately, publish and integrate into staging in a streamlined operation.
- [ ] Record accepted Core baseline and proceed to remaining module migrations.
- [ ] Promote the tested collection to stable branches and publish in collection Phase 02, once permissions and release gates are satisfied.

## Cross-module follow-up

Shared definitions and generic behavior should not be duplicated across modules. Address remaining duplicate apparel, sound and projectile groups during the owning module migrations; preserve differing projectile balance and references. Review Hammer trench component compatibility and the CE shared vehicle stormbolter conversion upstream where appropriate. Ensure all other GrimWorld modules explicitly require Framework and Core.

## Post-release order

1. Phase 03: remaining legacy code modernization and technical debt.
2. Phase 04: foundational Genetics Framework.
3. Phase 05: Undying Legions restoration, subject to permissions.
4. Phase 06: genetic and biological updates to existing modules. Shared genes and implants belong in Core, generic technical functionality in Framework and faction-specific content in respective modules.
5. Phase 07: optional Psychic Framework.
6. Phase 08: legacy quests and Deathwatch restoration.
7. Phase 09: further expansions.

Bug fixes, localization and compatibility maintenance continue throughout. No guaranteed release dates.
