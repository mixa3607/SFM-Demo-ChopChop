# BepInEx `bepinex-libs` Extraction Timeout on Chop Chop v1.0

## Question and inputs

Why did `./extracted/bepinex-libs/extract.sh` time out after 300 seconds waiting for BepInEx chainloader initialization on *Chop Chop* v1.0 (`Unity 2020.3.17f1`, Windows x64 IL2CPP)?

Relevant inputs and artifacts:

- Game baseline: `original/files/` (`ChopChop.exe`, `UnityPlayer.dll`, `GameAssembly.dll`, verified via `./original/check.sh`: 76 files match `original/manifest.json`)
- BepInEx payload: `mods/BepInEx--BepInEx/output/payload/` (built from submodule commit `dbc82f05b8ea34833de5b6a723eb60dd8398e0b1`, UnityDoorstop `v4.6.0`, Dobby `v1.0.5`, mini-coreclr `6.0.7`)
- Recipe: `extracted/bepinex-libs/extract.sh`
- Retained failed run directory: `extracted/bepinex-libs/.extract.q0IKSl/`
- Windows Unity player log: `/mnt/c/Users/mixa3607/AppData/LocalLow/Unity Technologies/Chop Chop/Player.log`

## Commands and probes

```bash
./extracted/bepinex-libs/extract.sh
./tools/sfm-tools.sh profile status extracted/bepinex-libs/.extract.q0IKSl/profile
file original/files/ChopChop.exe original/files/UnityPlayer.dll original/files/GameAssembly.dll mods/BepInEx--BepInEx/output/payload/winhttp.dll
objdump -p original/files/UnityPlayer.dll
objdump -d mods/BepInEx--BepInEx/output/payload/winhttp.dll
```

## Observations and evidence

1. **Profile sync and launch succeeded**:
   - `sfm-tools profile sync` copied 303 files cleanly into `extracted/bepinex-libs/.extract.q0IKSl/profile/.run/`, including `winhttp.dll`, `.doorstop_version`, `doorstop_config.ini`, `dotnet/coreclr.dll`, and `BepInEx/core/*` (`BepInEx.Unity.IL2CPP.dll`, `dobby.dll`, etc.).
   - `sfm-tools profile run` launched `ChopChop.exe` on Windows via `Start-Process` from the WSL UNC path `\\wsl.localhost\Ubuntu\home\mixa3607\REPOS\mixa3607\SFM-Demo-ChopChop\extracted\bepinex-libs\.extract.q0IKSl\profile\.run` (`PID=41092`).
   - The process remained running for the full 300 seconds, hit `Timed out after 300s waiting for BepInEx initialization.`, and was cleanly terminated by the cleanup trap (`profile status` reports `NotRunning`).

2. **BepInEx produced no runtime output**:
   - After the 300s run, `.extract.q0IKSl/profile/.run/BepInEx/` contains only `core/`.
   - Neither `BepInEx/LogOutput.log`, `BepInEx/interop/`, `BepInEx/config/`, nor any Doorstop log file was created.

3. **Static PE and Doorstop binary inspection**:
   - `ChopChop.exe`, `UnityPlayer.dll`, `GameAssembly.dll`, and `winhttp.dll` are all PE32+ x86-64 binaries.
   - `ChopChop.exe` imports `UnityPlayer.dll` and `KERNEL32.dll`.
   - `UnityPlayer.dll` directly imports `WINHTTP.dll` and `KERNEL32.dll!GetProcAddress` (not delay-loaded).
   - `GameAssembly.dll` exports both `il2cpp_init` and `il2cpp_init_utf16` (243 exports total).
   - `UnityPlayer.dll` resolves `il2cpp_init` (`0x1808c10e1` -> `0x181a0f7b0`) and `il2cpp_init_utf16` (`0x1808c1116` -> `0x181a0f7b8`), and loads `0x181a0f7b0` (`il2cpp_init`) at `0x1808ca936`.
   - `winhttp.dll` (UnityDoorstop `4.6.0.0`) IAT-hooks `GetProcAddress` on `UnityPlayer` (`kernel32.dll`) to intercept `"il2cpp_init"`, then runs its CoreCLR bootstrap (`0x18000387c`), which loads `dotnet\coreclr.dll` and calls `coreclr_initialize` (`APP_PATHS`, `Doorstop Domain`). Every early failure branch in `0x18000387c` returns silently without writing a log file.

4. **Unity `Player.log` shows Addressables failures on the WSL UNC path**:
   - `/mnt/c/Users/mixa3607/AppData/LocalLow/Unity Technologies/Chop Chop/Player.log` (timestamp `2026-12-10 01:01`) confirms Unity `2020.3.17f1 (a4537701e4ab)` started from `//wsl.localhost/Ubuntu/home/mixa3607/REPOS/mixa3607/SFM-Demo-ChopChop/extracted/bepinex-libs/.extract.q0IKSl/profile/.run/ChopChop_Data`.
   - Immediately after startup, Unity failed to open every Addressables bundle with both relative and UNC paths:
     - `Unable to open archive file: //wsl.localhost/Ubuntu/.../.extract.q0IKSl/profile/.run/ChopChop_Data/StreamingAssets/aa/StandaloneWindows64/logicscriptableobjects_assets_all_d33af7bd16a987bed492330afc7cb9bf.bundle` (UNC path length: 248 chars)
     - `RemoteProviderException : Invalid path in AssetBundleProvider: '//wsl.localhost/Ubuntu/.../StreamingAssets/aa\StandaloneWindows64\...'`
     - `Unable to open archive file: StreamingAssets/aa/StandaloneWindows64/musictracks_assets_assets/audio/music/music_beach.wav_6405c89694c155d88af7b2cd4d389ee5.bundle`
   - This ended with `NullReferenceException` at `InitializationLoader.LoadMainMenu`, leaving the process alive without progressing past initialization.

5. **Control run on local Windows NTFS succeeded completely**:
   - Copying the exact same `.extract.q0IKSl/profile/.run/` directory to `C:\Users\mixa3607\Desktop\.run` (`/mnt/c/Users/mixa3607/Desktop/.run`) and launching `ChopChop.exe` directly on Windows resolved **both** failures at once:
     - The BepInEx console window opened immediately (it did not appear when launched from `\\wsl.localhost\Ubuntu\...`).
     - `BepInEx/LogOutput.log` recorded a clean full bootstrap (`BepInEx 6.0.0-dev`, commit `dbc82f05`, Unity `2020.3.17f1`, `.NET 6.0.7`), downloaded `https://unity.bepinex.dev/libraries/2020.3.17.zip`, ran Cpp2IL (37,988 methods in ~2.1s) and `Il2CppInteropGen`, and reached `Chainloader startup complete`.
     - `BepInEx/interop/` produced 95 files, including `Assembly-CSharp.dll`, `Il2Cppmscorlib.dll`, and `assembly-hash.txt` (`fa9b02c5990c738a84aed8e6a95b0fd5`).
     - Unity's `Player.log` dropped from 431 lines of `RemoteProviderException` + `NullReferenceException` to 13 clean lines with zero Addressables errors.

6. **Cross-filesystem mtime quantization between WSL `ext4` and Windows `NTFS`**:
   - Comparing `stat --printf "%d:%i %h %s %y\n"` on `original/files/ChopChop.exe` (`ext4`) vs `/mnt/c/Users/mixa3607/Desktop/.run/ChopChop.exe` (`NTFS` via `drvfs`):
     - `ext4`: `2026-12-10 00:29:59.007773258 +0500`
     - `ntfs`: `2026-12-10 00:29:59.007773300 +0500` (+42 ns, rounded to NTFS 100 ns `FILETIME` tick).
   - `FileEntryHandler.Matches` previously compared `stat %y` strings verbatim (`actual.Modified == source.Modified`), which would miss incremental matches on every sync to NTFS and recopy all 303 files over 9p.

## Hypotheses (unverified)

1. **Why Doorstop/BepInEx silently skipped initialization on `\\wsl.localhost\...`**:
   - Launching from the WSL2 UNC path (`\\wsl.localhost\Ubuntu\...`) breaks either local `winhttp.dll` proxy loading/path parsing in UnityDoorstop `4.6.0` or CoreCLR (`mini-coreclr 6.0.7`) initialization over UNC paths.
2. **Why Addressables failed on `\\wsl.localhost\...`**:
   - Unity `2020.3.17f1` + Addressables `1.19.4` rejects/mishandles `//wsl.localhost/...` paths (`Invalid path in AssetBundleProvider`).

## Conclusions and resolution

- **Root cause isolated**: The built BepInEx payload (`dbc82f05`, UnityDoorstop `v4.6.0`, mini-coreclr `6.0.7`) is compatible with *Chop Chop* v1.0 (`Unity 2020.3.17f1`). Both the BepInEx silent no-op and the Unity Addressables failure are caused specifically by launching `ChopChop.exe` from a WSL2 UNC path (`\\wsl.localhost\Ubuntu\...`).
- **Accepted solution**:
  1. Add optional `profiles.localDir` (`null` default in `game.yaml`; set to `/mnt/d/SFM/ChopChop-profiles` in `game.local.yaml`).
  2. In `sfm-tools profile`, when `profiles.localDir` is set, map any repo profile deterministically to `<profiles.localDir>/<repo-relative-profile-path>` (keeping `<profileDir>/.run` when `null`). This avoids naming collisions across both persistent `profiles/*` and temporary extractor profiles while keeping Windows paths well below `MAX_PATH` (~169–198 chars including the longest 126-char Addressables bundle).
  3. Include `runDir` in the YAML output of `sfm-tools profile sync|run|status|stop` so recipes like `extracted/bepinex-libs/extract.sh` read BepInEx artifacts from the actual run directory and clean it up on success.
  4. Compare file modification timestamps in `FileMetadataReader`/`FileEntryHandler` with a 1-tick NTFS tolerance (`|actual - source| <= 100 ns`) instead of exact `%y` string equality, preserving incremental copy sync across `ext4` -> `NTFS` without risking missed same-size edits.
