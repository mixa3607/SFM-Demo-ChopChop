#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "$SCRIPT_DIR/../../../.." && pwd)"

if [[ -z "${UNITY_PROJECT_DIR:-}" ]]; then
  GAME_LOCAL_YAML="$REPO_ROOT/game.local.yaml"
  if [[ -f "$GAME_LOCAL_YAML" ]]; then
    UNITY_PROJECT_DIR="$(awk '
      /^unityProject:/ { in_sec=1; next }
      in_sec && /^[^[:space:]]/ { in_sec=0 }
      in_sec && /^[[:space:]]+localDir:/ {
        sub(/^[[:space:]]+localDir:[[:space:]]*/, "")
        gsub(/\r$/, "")
        gsub(/^["'\'']|["'\'']$/, "")
        print
        exit
      }
    ' "$GAME_LOCAL_YAML")"
  fi
fi

if [[ -z "${UNITY_PROJECT_DIR:-}" || ! -d "$UNITY_PROJECT_DIR" ]]; then
  echo "Unity project directory not found. Set UNITY_PROJECT_DIR or configure unityProject.localDir in game.local.yaml." >&2
  exit 1
fi

UNITY_VERSION="$(awk -F': ' '/^m_EditorVersion:/ { gsub(/\r/, "", $2); print $2; exit }' "$UNITY_PROJECT_DIR/ProjectSettings/ProjectVersion.txt")"
if [[ -z "${UNITY_EXE:-}" ]]; then
  for candidate in \
    "/mnt/c/Program Files/Unity/Hub/Editor/${UNITY_VERSION}/Editor/Unity.exe" \
    "/mnt/d/Program Files/Unity/Hub/Editor/${UNITY_VERSION}/Editor/Unity.exe"; do
    if [[ -f "$candidate" ]]; then
      UNITY_EXE="$candidate"
      break
    fi
  done
fi

if [[ -z "${UNITY_EXE:-}" || ! -f "$UNITY_EXE" ]]; then
  echo "Unity ${UNITY_VERSION} executable not found. Set UNITY_EXE=/path/to/Unity.exe." >&2
  exit 1
fi

WIN_PROJECT="$(wslpath -w "$UNITY_PROJECT_DIR")"
BUNDLE_OUT="${BUNDLE_OUT:-$SCRIPT_DIR/Sfm.Mods.ChefsWardrobe/assets/chefs_wardrobe.bundle}"
mkdir -p "$(dirname "$BUNDLE_OUT")"
WIN_BUNDLE_OUT="$(wslpath -w "$BUNDLE_OUT")"

LOG_DIR="${LOGS_DIR:-$UNITY_PROJECT_DIR/Logs}"
mkdir -p "$LOG_DIR"
LOG_FILE="$LOG_DIR/build-mod-chefs-wardrobe.log"
WIN_LOG_FILE="$(wslpath -w "$LOG_FILE")"

find_unity_pids() {
  local escaped="${WIN_PROJECT//\'/\'\'}"
  powershell.exe -NoProfile -NonInteractive -InputFormat None -Command "
    \$ErrorActionPreference = 'Stop'
    Get-CimInstance Win32_Process -Filter \"Name = 'Unity.exe'\" |
      Where-Object { \$_.CommandLine -like '*${escaped}*' } |
      ForEach-Object { \$_.ProcessId }
  " </dev/null | tr -d '\r' | sed '/^$/d'
}

pids="$(find_unity_pids || true)"
if [[ -n "$pids" ]]; then
  echo "Unity Editor is already running for $WIN_PROJECT (PID: $pids). Close or stop it first." >&2
  exit 1
fi

echo "Building Chef's Wardrobe AssetBundle with Unity ${UNITY_VERSION}..."
echo "  Project: $WIN_PROJECT"
echo "  Output:  $WIN_BUNDLE_OUT"
echo "  Log:     $LOG_FILE"

set +e
(
  cd "$UNITY_PROJECT_DIR"
  UNITY_MCP_DISABLE=1 WSLENV="${WSLENV:+$WSLENV:}UNITY_MCP_DISABLE" "$UNITY_EXE" \
    -batchmode \
    -quit \
    -projectPath "$WIN_PROJECT" \
    -executeMethod Sfm.Editor.SfmModAssetBundles.BuildChefsWardrobe \
    -sfmBundleOut "$WIN_BUNDLE_OUT" \
    -logFile "$WIN_LOG_FILE"
)
unity_rc=$?
set -e

echo "unity_exit_code=$unity_rc"
grep -E "\[SfmModBundles\]|error CS[0-9]+:|Shader error" "$LOG_FILE" | head -n 80 || true

if [[ "$unity_rc" -ne 0 ]]; then
  echo "Unity AssetBundle build failed (exit code $unity_rc). See $LOG_FILE." >&2
  exit "$unity_rc"
fi

if [[ ! -s "$BUNDLE_OUT" ]]; then
  echo "Expected AssetBundle output missing or empty: $BUNDLE_OUT" >&2
  exit 1
fi

bundle_bytes="$(stat -c%s "$BUNDLE_OUT")"
echo "Verified AssetBundle: $BUNDLE_OUT (${bundle_bytes} bytes)"
