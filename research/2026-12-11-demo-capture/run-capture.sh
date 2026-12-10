#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
FPS="${FPS:-60}"
WORK_ROOT_WSL="/mnt/d/SFM/demo-capture"
WORK_ROOT_WIN='D:\SFM\demo-capture'

BASELINE_WSL="/mnt/d/SFM/ChopChop-profiles/profiles/baseline"
BASELINE_WIN='D:\SFM\ChopChop-profiles\profiles\baseline'
REBUILT_WSL="/mnt/d/PROJECTS/GITHUB/mixa3607--SFM-Demo-ChopChop/Builds/StandaloneWindows64"
REBUILT_WIN='D:\PROJECTS\GITHUB\mixa3607--SFM-Demo-ChopChop\Builds\StandaloneWindows64'

SKIP_BUILD=0
ONLY_STITCH=0
for arg in "$@"; do
  case "$arg" in
    --skip-build) SKIP_BUILD=1 ;;
    --only-stitch) ONLY_STITCH=1 ;;
    *) echo "Unknown arg: $arg" >&2; exit 2 ;;
  esac
done

if [[ "$ONLY_STITCH" -eq 1 ]]; then
  FPS="$FPS" FRAMES_ROOT="$WORK_ROOT_WSL/frames" "$SCRIPT_DIR/stitch.sh"
  exit 0
fi

if [[ "$SKIP_BUILD" -eq 0 ]]; then
  echo "==> Building DemoCapture.Il2Cpp and DemoCapture.Mono..."
  dotnet build "$SCRIPT_DIR/src/DemoCapture.Il2Cpp/DemoCapture.Il2Cpp.csproj" -c Release -v minimal
  dotnet build "$SCRIPT_DIR/src/DemoCapture.Mono/DemoCapture.Mono.csproj" -c Release -v minimal
fi

IL2CPP_DLL="$SCRIPT_DIR/src/DemoCapture.Il2Cpp/bin/Release/net6.0/DemoCapture.Il2Cpp.dll"
MONO_DLL="$SCRIPT_DIR/src/DemoCapture.Mono/bin/Release/net472/DemoCapture.Mono.dll"

echo "==> Staging isolated NTFS run directories under $WORK_ROOT_WSL..."
mkdir -p "$WORK_ROOT_WSL/frames"

# Clean previous staging dirs (remove junctions safely on Windows side first)
powershell.exe -NoProfile -NonInteractive -Command "\$ErrorActionPreference='Stop'; foreach (\$p in @('$WORK_ROOT_WIN\original-run\ChopChop_Data','$WORK_ROOT_WIN\original-run\dotnet','$WORK_ROOT_WIN\rebuilt-run\Chop Chop_Data','$WORK_ROOT_WIN\rebuilt-run\MonoBleedingEdge')) { if (Test-Path \$p) { cmd /c rmdir \"\$p\" | Out-Null } }" < /dev/null
rm -rf "$WORK_ROOT_WSL/original-run" "$WORK_ROOT_WSL/rebuilt-run" "$WORK_ROOT_WSL/frames/original" "$WORK_ROOT_WSL/frames/rebuilt"
mkdir -p "$WORK_ROOT_WSL/original-run/BepInEx/plugins" "$WORK_ROOT_WSL/rebuilt-run"

# Stage Original (IL2CPP) + Rebuilt (Mono) run dirs fast on Windows NTFS
powershell.exe -NoProfile -NonInteractive -Command "\$ErrorActionPreference='Stop'; foreach (\$f in @('ChopChop.exe','GameAssembly.dll','UnityPlayer.dll','baselib.dll','winhttp.dll','doorstop_config.ini','.doorstop_version')) { Copy-Item \"$BASELINE_WIN\\\$f\" '$WORK_ROOT_WIN\original-run\' -Force }; foreach (\$d in @('core','config','interop')) { \$src = \"$BASELINE_WIN\BepInEx\\\$d\"; if (Test-Path \$src) { Copy-Item \$src \"$WORK_ROOT_WIN\original-run\BepInEx\\\$d\" -Recurse -Force } }; foreach (\$f in @('Chop Chop.exe','UnityPlayer.dll','UnityCrashHandler64.exe')) { Copy-Item \"$REBUILT_WIN\\\$f\" '$WORK_ROOT_WIN\rebuilt-run\' -Force }; Copy-Item '$BASELINE_WIN\winhttp.dll' '$WORK_ROOT_WIN\rebuilt-run\winhttp.dll' -Force; cmd /c mklink /J '$WORK_ROOT_WIN\original-run\ChopChop_Data' '$BASELINE_WIN\ChopChop_Data' | Out-Null; cmd /c mklink /J '$WORK_ROOT_WIN\original-run\dotnet' '$BASELINE_WIN\dotnet' | Out-Null; cmd /c mklink /J '$WORK_ROOT_WIN\rebuilt-run\Chop Chop_Data' '$REBUILT_WIN\Chop Chop_Data' | Out-Null; cmd /c mklink /J '$WORK_ROOT_WIN\rebuilt-run\MonoBleedingEdge' '$REBUILT_WIN\MonoBleedingEdge' | Out-Null" < /dev/null

cp "$IL2CPP_DLL" "$WORK_ROOT_WSL/original-run/BepInEx/plugins/DemoCapture.Il2Cpp.dll"
cp "$MONO_DLL" "$WORK_ROOT_WSL/rebuilt-run/DemoCapture.Mono.dll"

cat > "$WORK_ROOT_WSL/rebuilt-run/doorstop_config.ini" <<'EOF'
[General]
enabled = true
target_assembly = DemoCapture.Mono.dll
redirect_output_log = false
ignore_disable_switch = false

[UnityMono]
dll_search_path_override =
debug_enabled = false
debug_suspend = false
EOF

run_game() {
  local label="$1"
  local exe_win="$2"
  local cwd_win="$3"
  local out_win="$WORK_ROOT_WIN\\frames\\$label"
  local out_wsl="$WORK_ROOT_WSL/frames/$label"

  echo "==> Running scripted capture: $label (@ ${FPS}fps)..."
  mkdir -p "$out_wsl"

  powershell.exe -NoProfile -NonInteractive -Command "\$ErrorActionPreference='Stop'; \$env:SFM_DEMO_OUT_DIR='$out_win'; \$env:SFM_DEMO_LABEL='$label'; \$env:SFM_DEMO_FPS='$FPS'; \$p=Start-Process -FilePath '$exe_win' -WorkingDirectory '$cwd_win' -ArgumentList '-screen-fullscreen','0','-screen-width','1280','-screen-height','720' -PassThru; if (-not \$p.WaitForExit(180000)) { Write-Error 'Capture timed out after 180s'; \$p.Kill(); exit 1 }; exit \$p.ExitCode" < /dev/null

  if [[ ! -f "$out_wsl/done.txt" ]]; then
    echo "ERROR: $label did not produce done.txt! Last log lines:" >&2
    tail -n 30 "$out_wsl/capture.log" 2>/dev/null || true
    tail -n 30 "$out_wsl/doorstop-boot.log" 2>/dev/null || true
    exit 1
  fi
  echo "--- $label summary ---"
  cat "$out_wsl/done.txt"
}

run_game "original" "$WORK_ROOT_WIN\\original-run\\ChopChop.exe" "$WORK_ROOT_WIN\\original-run"
run_game "rebuilt"  "$WORK_ROOT_WIN\\rebuilt-run\\Chop Chop.exe" "$WORK_ROOT_WIN\\rebuilt-run"

echo "==> Stitching comparison videos and screenshots..."
FPS="$FPS" FRAMES_ROOT="$WORK_ROOT_WSL/frames" "$SCRIPT_DIR/stitch.sh"
echo "==> Done! Outputs in $SCRIPT_DIR/output/"
