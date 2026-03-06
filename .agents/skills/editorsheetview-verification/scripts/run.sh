#!/usr/bin/env bash

set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT=""

if command -v git >/dev/null 2>&1; then
  if REPO_ROOT="$(git -C "$SCRIPT_DIR" rev-parse --show-toplevel 2>/dev/null)"; then
    :
  else
    REPO_ROOT=""
  fi
fi

if [[ -z "$REPO_ROOT" ]]; then
  REPO_ROOT="$(cd "$SCRIPT_DIR/../../../.." && pwd)"
fi

get_project_unity_version() {
  local root_path="$1"
  local project_version_file="$root_path/ProjectSettings/ProjectVersion.txt"
  if [[ ! -f "$project_version_file" ]]; then
    echo "editorsheetview-verification: ProjectVersion.txt was not found at $project_version_file." >&2
    exit 1
  fi

  local version
  version="$(sed -n 's/^m_EditorVersion:[[:space:]]*//p' "$project_version_file" | head -n 1)"
  if [[ -z "$version" ]]; then
    echo "editorsheetview-verification: m_EditorVersion was not found in $project_version_file." >&2
    exit 1
  fi

  printf '%s\n' "$version"
}

get_unity_hub_install_roots() {
  local roots=()
  local secondary_install_path_file="${HOME}/Library/Application Support/UnityHub/secondaryInstallPath.json"

  if [[ -f "$secondary_install_path_file" ]]; then
    local secondary_install_path
    secondary_install_path="$(tr -d '\r\n"' < "$secondary_install_path_file")"
    if [[ -n "$secondary_install_path" ]]; then
      roots+=("$secondary_install_path")
    fi
  fi

  roots+=(
    "/Applications/Unity/Hub/Editor"
    "${HOME}/Applications/Unity/Hub/Editor"
  )

  printf '%s\n' "${roots[@]}"
}

resolve_unity_editor_path() {
  local root_path="$1"
  local explicit_unity_path="${2:-}"
  if [[ -n "$explicit_unity_path" ]]; then
    printf '%s\n' "$explicit_unity_path"
    return 0
  fi

  local unity_version
  unity_version="$(get_project_unity_version "$root_path")"

  local install_root
  while IFS= read -r install_root; do
    [[ -z "$install_root" ]] && continue
    local candidate_path="$install_root/$unity_version/Unity.app/Contents/MacOS/Unity"
    if [[ -x "$candidate_path" ]]; then
      printf '%s\n' "$candidate_path"
      return 0
    fi
  done < <(get_unity_hub_install_roots)

  echo "editorsheetview-verification: Unity editor for version $unity_version could not be resolved from Unity Hub install paths. Set UNITY_EDITOR_PATH or pass it as the first argument." >&2
  exit 1
}

UNITY_PATH="$(resolve_unity_editor_path "$REPO_ROOT" "${UNITY_EDITOR_PATH:-${1:-}}")"
TEST_PLATFORM="${2:-EditMode}"
TEST_FILTER="${3:-}"
RESULTS_PATH="${4:-}"
LOG_PATH="${5:-}"

if [[ ! -x "$UNITY_PATH" ]]; then
  echo "editorsheetview-verification: Unity executable was not found at $UNITY_PATH." >&2
  exit 1
fi

if [[ -z "$RESULTS_PATH" ]]; then
  RESULTS_DIR="$REPO_ROOT/TestResults"
  mkdir -p "$RESULTS_DIR"
  RESULTS_PATH="TestResults/${TEST_PLATFORM}-results.xml"
fi

if [[ -z "$LOG_PATH" ]]; then
  LOG_DIR="$REPO_ROOT/Temp/Codex/TestResults"
  mkdir -p "$LOG_DIR"
  LOG_PATH="Temp/Codex/TestResults/${TEST_PLATFORM}-unity.log"
fi

ARGS=(
  -batchmode
  -nographics
  -projectPath "$REPO_ROOT"
  -runTests
  -testPlatform "$TEST_PLATFORM"
  -testResults "$RESULTS_PATH"
  -logFile "$LOG_PATH"
)

if [[ -n "$TEST_FILTER" ]]; then
  ARGS+=(-testFilter "$TEST_FILTER")
fi

echo "Running Unity tests with editor: $UNITY_PATH"
echo "Project path: $REPO_ROOT"
echo "Test platform: $TEST_PLATFORM"
echo "Results path: $RESULTS_PATH"
echo "Log path: $LOG_PATH"
if [[ -n "$TEST_FILTER" ]]; then
  echo "Test filter: $TEST_FILTER"
fi

(
  cd "$REPO_ROOT"
  "$UNITY_PATH" "${ARGS[@]}"
)

echo "editorsheetview-verification: test results written to $RESULTS_PATH"
