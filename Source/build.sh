#!/usr/bin/env bash

# GrimWorld 40,000 - Core Imperialis
# Unified build and assembly verification script.
#
# Maintainer: Harrow Krodarius
# Original content: Original GrimWorld Team

set -euo pipefail
export LC_ALL=C

#region Configuration

SOURCE_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SOURCE_DIR/.." && pwd)"

cd "$ROOT_DIR"

ACTIVE_DIR="1.7/Assemblies"

REBUILD=false
VERIFY_ONLY=false
BUILD_ONLY=false

PROJECTS=(
    "Source/Core-Imperialis/Core_Imperialis.csproj"
    "Source/Mine-Extensions/Mine-Extensions.csproj"
)

ASSEMBLIES=(
    "Core_Imperialis"
    "Mine-Extensions"
)

EXTENSIONS=(
    "dll"
    "xml"
    "deps.json"
)

#endregion

#region Argument Handling

show_help() {
    cat <<'HELP'
GrimWorld Core Imperialis Build System

Usage:
    bash Source/build.sh [options]

Options:
    --rebuild       Recompile both maintained projects.
    --verify        Verify distribution without compiling.
    --build-only    Compile without updating the distribution.
    --help, -h      Display this help message.

Environment overrides:
    RimWorldPath             RimWorld installation directory.
    HarmonyPath              Full path to 0Harmony.dll.
    GrimWorldFrameworkPath   Framework assembly directory.

Examples:
    bash Source/build.sh
    bash Source/build.sh --rebuild
    bash Source/build.sh --verify
    bash Source/build.sh --rebuild --build-only

Close RimWorld before updating the active distribution.

Historical 1.5 and 1.6 assemblies are not modified.
External game, Harmony and Framework assemblies are not distributed.
HELP
}

while [[ $# -gt 0 ]]; do
    case "$1" in
        --rebuild)
            REBUILD=true
            ;;
        --verify)
            VERIFY_ONLY=true
            ;;
        --build-only)
            BUILD_ONLY=true
            ;;
        --help|-h)
            show_help
            exit 0
            ;;
        *)
            echo "ERROR: Unknown argument: $1" >&2
            exit 1
            ;;
    esac

    shift
done

if [[ "$VERIFY_ONLY" == true ]] &&
   [[ "$REBUILD" == true || "$BUILD_ONLY" == true ]]; then
    echo "ERROR: --verify cannot be combined with build options." >&2
    exit 1
fi

#endregion

#region Utility Functions

print_section() {
    echo
    echo "=================================================="
    echo " $1"
    echo "=================================================="
}

fail() {
    echo "ERROR: $1" >&2
    exit 1
}

#endregion

#region Dependency Validation

validate_dependencies() {
    print_section "VALIDATING BUILD DEPENDENCIES"

    command -v dotnet >/dev/null 2>&1 ||
        fail ".NET SDK not found."

    dotnet --version

    local rimworld="${RimWorldPath:-$ROOT_DIR/../..}"

    local harmony="${HarmonyPath:-$rimworld/../../workshop/content/294100/2009463077/1.7/Assemblies/0Harmony.dll}"

    local framework="${GrimWorldFrameworkPath:-$ROOT_DIR/../GrimWorld-Framework/1.7/Assemblies}"

    if command -v cygpath >/dev/null 2>&1; then
        rimworld="$(cygpath -u "$rimworld")"
        harmony="$(cygpath -u "$harmony")"
        framework="$(cygpath -u "$framework")"
    fi

    local assembly

    for assembly in Assembly-CSharp.dll UnityStubs.dll Waylith.dll; do
        [[ -s "$rimworld/$assembly" ]] ||
            fail "Missing game assembly: $rimworld/$assembly"

        echo "[PASS] $assembly"
    done

    [[ -s "$harmony" ]] ||
        fail "Harmony assembly not found: $harmony"

    echo "[PASS] Harmony"

    [[ -s "$framework/GrimWorld_Framework.dll" ]] ||
        fail "Compiled GrimWorld Framework assembly not found."

    echo "[PASS] GrimWorld Framework"

    [[ -f Source/Directory.Build.props ]] ||
        fail "Shared build configuration missing."

    local project

    for project in "${PROJECTS[@]}"; do
        [[ -f "$project" ]] ||
            fail "Missing project: $project"

        echo "[PASS] $project"
    done
}

#endregion

#region Distribution Verification

verify_distribution() {
    print_section "VERIFYING ACTIVE DISTRIBUTION"

    [[ -d "$ACTIVE_DIR" ]] ||
        fail "Active assembly directory missing."

    local assembly extension expected actual

    for assembly in "${ASSEMBLIES[@]}"; do
        for extension in "${EXTENSIONS[@]}"; do
            [[ -s "$ACTIVE_DIR/$assembly.$extension" ]] ||
                fail "Missing or empty artifact: $assembly.$extension"

            echo "[PASS] $assembly.$extension"
        done
    done

    expected="$(
        for assembly in "${ASSEMBLIES[@]}"; do
            for extension in "${EXTENSIONS[@]}"; do
                printf '%s\n' "$assembly.$extension"
            done
        done | sort
    )"

    actual="$(
        find "$ACTIVE_DIR" -mindepth 1 -printf '%P\n' |
            sort
    )"

    if [[ "$expected" != "$actual" ]]; then
        diff -u \
            <(printf '%s\n' "$expected") \
            <(printf '%s\n' "$actual") || true

        fail "Unexpected active distribution inventory."
    fi

    echo "[PASS] Exactly six distribution artifacts."
    echo "[PASS] No bundled external assemblies."

    print_section "DISTRIBUTION SHA256 HASHES"

    find "$ACTIVE_DIR" -type f -print0 |
        sort -z |
        xargs -0 sha256sum
}

#endregion

#region Compilation

build_projects() {
    local project
    local arguments

    for project in "${PROJECTS[@]}"; do
        arguments=(
            build
            "$project"
            --configuration Release
        )

        if [[ "$REBUILD" == true ]]; then
            arguments+=(--no-incremental)
        fi

        print_section "BUILDING $(basename "$project")"

        dotnet "${arguments[@]}"
    done
}

verify_build_outputs() {
    print_section "VERIFYING COMPILED ARTIFACTS"

    local index output assembly extension

    for index in "${!PROJECTS[@]}"; do
        output="$(dirname "${PROJECTS[$index]}")/bin/Release"
        assembly="${ASSEMBLIES[$index]}"

        for extension in "${EXTENSIONS[@]}"; do
            [[ -s "$output/$assembly.$extension" ]] ||
                fail "Missing build artifact: $output/$assembly.$extension"

            echo "[PASS] $assembly.$extension"
        done
    done
}

distribute_projects() {
    print_section "UPDATING ACTIVE DISTRIBUTION"

    local index output assembly extension source target

    for index in "${!PROJECTS[@]}"; do
        output="$(dirname "${PROJECTS[$index]}")/bin/Release"
        assembly="${ASSEMBLIES[$index]}"

        for extension in "${EXTENSIONS[@]}"; do
            source="$output/$assembly.$extension"
            target="$ACTIVE_DIR/$assembly.$extension"

            cp -f -- "$source" "$target"

            cmp -s "$source" "$target" ||
                fail "Distributed artifact differs from build output: $target"

            echo "[PASS] Distributed $assembly.$extension"
        done
    done
}

#endregion

#region Entry Point

print_section "GRIMWORLD CORE IMPERIALIS BUILD SYSTEM"

echo "Repository: $ROOT_DIR"
echo "Configuration: Release"
echo "Full rebuild: $REBUILD"
echo "Verification only: $VERIFY_ONLY"
echo "Build only: $BUILD_ONLY"

if [[ "$VERIFY_ONLY" == true ]]; then
    verify_distribution

    print_section "VERIFICATION SUCCESSFUL"
    exit 0
fi

validate_dependencies

# Reject unexpected distribution files before compiling.
verify_distribution

# Compile both projects before replacing any distributed files.
build_projects
verify_build_outputs

if [[ "$BUILD_ONLY" == true ]]; then
    print_section "BUILD SUCCESSFUL"

    echo "Compiled projects: ${#PROJECTS[@]}"
    echo "Active distribution was not updated."

    exit 0
fi

distribute_projects
verify_distribution

print_section "BUILD SUCCESSFUL"

echo "Compiled projects: ${#PROJECTS[@]}"
echo "Maintained assemblies: ${#ASSEMBLIES[@]}"
echo "Active distribution: $ACTIVE_DIR"

#endregion
