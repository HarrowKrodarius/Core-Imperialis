# Changelog

Player-facing changes to Core Imperialis (GrimWorld Unofficial). Versions follow the
[release standard](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/RELEASING.md).

## 1.0.0 - not yet released

First release of the unofficial continuation, for RimWorld 1.7. It continues the
original GrimWorld Team's last 1.6 version.

### New

- Apparel categories per faction in storage and bill filters: Adeptus Astartes, Primarchs,
  Adeptus Custodes, Sisters of Silence, Masters of Mankind and Astra Militarum. Space
  Marine gear is sorted by armour mark, Astra Militarum gear by regiment.

### Compatibility

- RimWorld 1.7. Requires GrimWorld Framework and Vanilla Expanded Framework.
- With Combat Extended, GrimWorld ammunition can be made at the imperium loading bench,
  which had no working recipes before.
- With [FSF] Complex Jobs, the Imperial furnace belongs to Refine.
- The Layered Wall Destruction patch loads again when that mod is active.
- With Vehicle Framework, the shared vehicle storm bolter names and links its ammunition.

### Fixes

- Cogitator: study requirements, saving and job handling. It no longer studies
  research that is disabled.
- Patches for Biotech and other mods now recognise them by package ID.
- Removed duplicate garage door, tool cabinet and translation entries.
