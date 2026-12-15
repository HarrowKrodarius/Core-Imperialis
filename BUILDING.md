# Building Core Imperialis

## Requirements

- .NET 10 SDK (current development environment: 10.0.400).
- Local RimWorld 1.7 installation and the appropriate referenced game assemblies.
- A compatible compiled GrimWorld Framework continuation. Core references its compiled assembly across repositories, not a cross-repository MSBuild project reference.
- Git and Bash (Git Bash on Windows).
- Other references as specified by the actual project files; review them before finalizing the build.

Close RimWorld before rebuilding active assemblies. Do not distribute game assemblies, Harmony or copies of other external dependencies.

## Current source and output inventory

| Component | Source / distribution |
| --- | --- |
| Core_Imperialis | `Source/Core-Imperialis/Core_Imperialis.csproj` |
| Mine-Extensions | Second maintained C# project; confirm its exact project path during build finalization |
| Active output | `1.7/Assemblies/` |
| Expected inventory | 2 DLLs, 2 XML documentation files, 2 dependency manifests |

The accepted development build has six output files. This is not a claim that the final unified build configuration is already complete.

## Build preparation

Build the accepted Framework revision first, following its [build instructions](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/BUILDING.md). From the Core repository root, inventory the actual project paths before building:

```bash
find Source -type f -name '*.csproj' -not -path '*/obj/*' -not -path '*/bin/*'
```

The known Core project can be built with:

```bash
dotnet build Source/Core-Imperialis/Core_Imperialis.csproj -c Release
```

Inspect project output settings and dependency paths first; do not assume the command alone builds both projects or produces the complete distribution. Build Mine-Extensions using its verified project path. The unified `Source/build.sh`, shared MSBuild metadata and final output checks will be standardized in migration step 29.14.

## Verification

Preserve the accepted distribution before rebuilding. Review the complete output inventory, assembly references and checksums; investigate unexpected changes before committing. For the six-file runtime inventory:

```bash
find 1.7/Assemblies -type f -print0 | sort -z | xargs -0 sha256sum
```

Reproducibility is assessed using identical inputs and the same development environment. Check Git canonical and runtime text representations separately if line endings differ. Do not manually edit generated metadata to hide discrepancies. Do not commit generated bin/obj or IDE files.

Compile and validate changed functionality, preserve historical versions and original saves, commit source and distribution separately, and integrate into staging only after acceptance. See [ROADMAP.md](ROADMAP.md).
