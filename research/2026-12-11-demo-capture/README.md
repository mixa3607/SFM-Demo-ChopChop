# 1:1 Original vs Rebuilt Demo Capture

Deterministic, frame-locked comparison capture driving both the compiled IL2CPP baseline and the SFM-recovered Unity standalone build through the same scripted gameplay scenario, then stitching 1:1 side-by-side and wipe videos plus still frames with `ffmpeg`.

## How it works

- **Shared scenario driver** ([`src/Shared/DemoCaptureCore.cs`](src/Shared/DemoCaptureCore.cs)) runs identically in both builds:
  - Locks `Time.captureFramerate` (default `60` FPS), fixed `1280x720` windowed resolution, highest quality level, and `UnityEngine.Random.InitState`.
  - Records Clip 1 (`MainMenu`, `2.0s`), pauses capture during the in-memory New Game transition to `Beach` (without modifying `save.chop` on disk), stops the intro cutscene, positions Hamlet on the main sunlit beach beside `PotOverFire`, settles Cinemachine damping, and records Clip 2 (`Beach`, `14.0s`: scenic orbit, sprint, jump, 3-hit melee combo, inventory open/tab switch/close, closing sprint & strike).
  - Writes PNG frame sequences via `ScreenCapture.CaptureScreenshot` to Windows NTFS (`D:\SFM\demo-capture\frames\{original,rebuilt}`) and logs final coordinates to `done.txt` to verify trajectory parity.
- **Two thin loaders**:
  - [`src/DemoCapture.Il2Cpp/`](src/DemoCapture.Il2Cpp/DemoCapture.Il2Cpp.csproj) — BepInEx 6 IL2CPP plugin loaded into an isolated copy of `profiles/baseline` (no gameplay mods, no `UnityExplorer`).
  - [`src/DemoCapture.Mono/`](src/DemoCapture.Mono/DemoCapture.Mono.csproj) — Unity Doorstop 4 entrypoint loaded directly into an isolated copy of `Builds/StandaloneWindows64` without modifying the Unity project.
- **Immutability**: neither `original/files/`, `profiles/baseline/`, `Builds/StandaloneWindows64/`, nor `save.chop` is modified; large data folders are mounted via read-only NTFS junctions under `D:\SFM\demo-capture\`.

## Usage

Run the full build + dual capture + `ffmpeg` stitch (default `60` FPS):

```bash
./research/2026-12-11-demo-capture/run-capture.sh
```

Fast iteration at `30` FPS, or re-stitching existing frames after tweaking labels/bitrate in [`stitch.sh`](stitch.sh):

```bash
FPS=30 ./research/2026-12-11-demo-capture/run-capture.sh
FPS=60 ./research/2026-12-11-demo-capture/run-capture.sh --only-stitch
```

## Outputs

Generated under `output/`:

- `original-vs-rebuilt-sbs.mp4` & `original-vs-rebuilt-sbs.webp` — 1:1 side-by-side (`1600x530`, 60 FPS MP4 + animated WebP preview) with header labels and phase captions.
- `original-vs-rebuilt-wipe.mp4` & `original-vs-rebuilt-wipe.webp` — `1280x720` single-frame comparison with a moving vertical wipe seam (60 FPS MP4 + animated WebP preview).
- `screenshots/*.png` — 5 key 1:1 side-by-side comparison frames (`MainMenu`, `Beach`, `Jump`, `Combat`, `Inventory UI`).
