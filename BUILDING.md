# Building Core Imperialis

## Requirements

- .NET 10 SDK (current development environment: 10.0.400).
- A local RimWorld 1.7 installation with the required game assemblies.
- Harmony, referenced externally from its installed distribution.
- A compatible compiled GrimWorld Framework continuation.
- Git and Bash (Git Bash on Windows).

Core references the compiled GrimWorld Framework assembly across repositories rather than using a cross-repository MSBuild project reference.

Build the required Framework revision first, following its [build instructions](https://github.com/HarrowKrodarius/GrimWorld-Framework/blob/staging/BUILDING.md).

Do not distribute RimWorld game assemblies, Harmony or copies of other external dependencies with Core Imperialis.

## Maintained projects

| Component | Project |
| --- | --- |
| Core Imperialis | `Source/Core-Imperialis/Core_Imperialis.csproj` |
| Mine Extensions | `Source/Mine-Extensions/Mine-Extensions.csproj` |
| Shared build configuration | `Source/Directory.Build.props` |
| Unified build entry point | `Source/build.sh` |

Both maintained projects target .NET 10.

The shared build configuration enables deterministic compilation, embedded debugging information and XML documentation generation.

Project outputs are generated in their respective `bin/Release` directories before being distributed to the active RimWorld version directory.

Generated `bin`, `obj` and IDE files must not be committed.

## Repository layout

```text
Core-Imperialis/
├── 1.5/
├── 1.6/
├── 1.7/
│   ├── Assemblies/
│   ├── Defs/
│   ├── Dormant/
│   ├── Mods/
│   └── Patches/
├── About/
├── Common/
│   ├── Languages/
│   ├── Mods/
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

Historical version directories are retained and must not be modified by the RimWorld 1.7 build process.

Shared localization, sounds and textures are organized under `Common`.

`WeaponTweakData` remains at the repository root to preserve existing external integration behavior until its loading requirements and ownership are established.

## Build commands

Execute the following commands from the Core Imperialis repository root.

### Standard build

```bash
bash Source/build.sh
```

Builds both maintained projects and distributes their validated outputs to `1.7/Assemblies`.

### Full rebuild

```bash
bash Source/build.sh --rebuild
```

Recompiles both maintained projects and distributes their outputs.

### Build without distribution

```bash
bash Source/build.sh --build-only
```

Compiles and validates project outputs without replacing the active RimWorld assemblies.

For a full rebuild without distribution:

```bash
bash Source/build.sh --rebuild --build-only
```

Use this mode when investigating compiler output, comparing assembly changes or assessing reproducibility before installing a candidate distribution.

### Verify the existing distribution

```bash
bash Source/build.sh --verify
```

Verifies the existing distribution against the generated project outputs without compiling or replacing files.

Verification requires the corresponding project outputs to be available.

Do not combine `--verify` with build options.

### Help

```bash
bash Source/build.sh --help
```

Displays the supported build options.

## External reference paths

The build system supports the following environment overrides:

| Variable | Purpose |
| --- | --- |
| `RimWorldPath` | Local RimWorld installation |
| `HarmonyPath` | Full path to the external 0Harmony.dll assembly |
| `GrimWorldFrameworkPath` | GrimWorld Framework assembly directory |

The default paths are intended for the established local development layout.

Inspect `Source/Directory.Build.props`, the maintained project files and `Source/build.sh` when adapting the build to another installation.

The current development environment has been verified. Other installation layouts and combinations of path overrides have not been comprehensively tested.

## Runtime distribution

The active RimWorld 1.7 distribution contains exactly six files:

```text
1.7/Assemblies/
├── Core_Imperialis.deps.json
├── Core_Imperialis.dll
├── Core_Imperialis.xml
├── Mine-Extensions.deps.json
├── Mine-Extensions.dll
└── Mine-Extensions.xml
```

| Artifact type | Expected count |
| --- | ---: |
| Managed assemblies | 2 |
| XML documentation | 2 |
| Dependency manifests | 2 |
| Total | 6 |

The build script requires an existing distribution with the expected six-file inventory, including when using `--build-only`.

It does not initialize an empty distribution or automatically delete unexpected files.

Unexpected files must be investigated rather than removed blindly.

## Safe distribution replacement

Close RimWorld before replacing its active assemblies.

Preserve a recoverable copy of the complete previously accepted six-file distribution before installing a new candidate.

Both maintained projects must compile successfully, and their expected outputs must be validated before distribution.

The copy operation is not transactional if interrupted. If distribution fails partway through, inspect the resulting files and recover from the appropriate backup before launching RimWorld.

Do not automatically restore an older backup over newer accepted development work.

## Reproducible builds

The shared build configuration uses:

- Deterministic compilation.
- Embedded debugging information.
- Generated XML documentation.
- Optimized Release compilation.
- Revision-independent informational versions.
- Disabled SourceLink and untracked source embedding.
- Explicit external references without private runtime copies.
- LF line endings for maintained source and build files.

Two full build-only rebuilds of the standardized source produced six byte-identical candidate artifacts in the established development environment.

This establishes reproducibility under those tested conditions, not universal reproducibility across different machines, SDK versions or dependency revisions.

A reproducible build does not by itself establish gameplay compatibility.

## Validation

Review source changes and compare meaningful assembly differences before replacing an accepted runtime distribution.

The standard verification command is:

```bash
bash Source/build.sh --verify
```

To inspect the active distribution checksums:

```bash
find 1.7/Assemblies -type f -print0 |
    sort -z |
    xargs -0 sha256sum
```

Git canonical text representations and working-tree line endings may differ. Investigate actual semantic or binary differences rather than treating LF/CRLF warnings alone as build failures.

Use the existing RuntimeTestRunner for automated startup and targeted integration checks where applicable. RuntimeTestRunner is a separate development tool and is not included in the public Core distribution.

Preserve original saves and configurations during testing. Use isolated runtime profiles and dedicated test saves.

Previously accepted gameplay tests do not need to be repeated unless a relevant source, resource or dependency change introduces a new regression risk.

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

Preserve original namespaces, assembly identities, defNames, package IDs, serialized keys, balance values and contributor attribution.

Commit source, configuration, resource and documentation changes separately from generated runtime distribution changes.

Integrate accepted changes into the appropriate migration and staging branches. Stable `main` remains unchanged until release readiness and maintainer approval.

See [ROADMAP.md](ROADMAP.md) for the current migration scope and outstanding work.