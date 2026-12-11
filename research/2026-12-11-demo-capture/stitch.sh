#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
FPS="${FPS:-60}"
FRAMES_ROOT="${FRAMES_ROOT:-/mnt/d/SFM/demo-capture/frames}"
OUT_DIR="${OUT_DIR:-$SCRIPT_DIR/output}"
FONT="/usr/share/fonts/opentype/montserrat/Montserrat-Bold.otf"
if [[ ! -f "$FONT" ]]; then
  FONT="/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
fi

ORIG_MENU="$FRAMES_ROOT/original/clip1_menu"
ORIG_BEACH="$FRAMES_ROOT/original/clip2_beach"
REBUILT_MENU="$FRAMES_ROOT/rebuilt/clip1_menu"
REBUILT_BEACH="$FRAMES_ROOT/rebuilt/clip2_beach"

for d in "$ORIG_MENU" "$ORIG_BEACH" "$REBUILT_MENU" "$REBUILT_BEACH"; do
  if [[ ! -d "$d" ]] || [[ -z "$(ls -A "$d"/*.png 2>/dev/null)" ]]; then
    echo "Missing PNG frames in: $d" >&2
    exit 1
  fi
done

mkdir -p "$OUT_DIR/screenshots"

ORIG_MENU_COUNT=$(ls -1 "$ORIG_MENU"/frame_*.png | wc -l)
REBUILT_MENU_COUNT=$(ls -1 "$REBUILT_MENU"/frame_*.png | wc -l)
MENU_N=$(( ORIG_MENU_COUNT < REBUILT_MENU_COUNT ? ORIG_MENU_COUNT : REBUILT_MENU_COUNT ))

ORIG_BEACH_COUNT=$(ls -1 "$ORIG_BEACH"/frame_*.png | wc -l)
REBUILT_BEACH_COUNT=$(ls -1 "$REBUILT_BEACH"/frame_*.png | wc -l)
BEACH_N=$(( ORIG_BEACH_COUNT < REBUILT_BEACH_COUNT ? ORIG_BEACH_COUNT : REBUILT_BEACH_COUNT ))

echo "Stitching @ ${FPS}fps: menu=${MENU_N} frames, beach=${BEACH_N} frames -> $OUT_DIR"

# 1. Side-by-side (1600x530 = 44px top header + two 800x450 panels + 36px bottom caption bar, ~8-10 MB @ 60fps)
SBS_OUT="$OUT_DIR/original-vs-rebuilt-sbs.mp4"
ffmpeg -y -hide_banner -loglevel warning \
  -thread_queue_size 256 -framerate "$FPS" -i "$ORIG_MENU/frame_%05d.png" \
  -thread_queue_size 256 -framerate "$FPS" -i "$ORIG_BEACH/frame_%05d.png" \
  -thread_queue_size 256 -framerate "$FPS" -i "$REBUILT_MENU/frame_%05d.png" \
  -thread_queue_size 256 -framerate "$FPS" -i "$REBUILT_BEACH/frame_%05d.png" \
  -filter_complex "
    [0:v]trim=end_frame=${MENU_N},setpts=PTS-STARTPTS,fade=t=out:st=$(awk "BEGIN{printf \"%.3f\", (${MENU_N}-12)/${FPS}}"):d=0.20[om];
    [1:v]trim=end_frame=${BEACH_N},setpts=PTS-STARTPTS,fade=t=in:st=0:d=0.25[ob];
    [om][ob]concat=n=2:v=1:a=0,scale=800:450:flags=lanczos[orig];

    [2:v]trim=end_frame=${MENU_N},setpts=PTS-STARTPTS,fade=t=out:st=$(awk "BEGIN{printf \"%.3f\", (${MENU_N}-12)/${FPS}}"):d=0.20[rm];
    [3:v]trim=end_frame=${BEACH_N},setpts=PTS-STARTPTS,fade=t=in:st=0:d=0.25[rb];
    [rm][rb]concat=n=2:v=1:a=0,scale=800:450:flags=lanczos[reb];

    [orig][reb]hstack=inputs=2,pad=1600:530:0:44:color=#111318,
      drawbox=x=799:y=0:w=2:h=494:color=#ffffff@0.55:t=fill,
      drawtext=fontfile=${FONT}:text='ORIGINAL  (Compiled IL2CPP Build)':fontcolor=#f3f4f6:fontsize=18:x=(800-text_w)/2:y=13,
      drawtext=fontfile=${FONT}:text='REBUILT  (SFM Recovered Unity Project)':fontcolor=#7dd3fc:fontsize=18:x=800+(800-text_w)/2:y=13,
      drawbox=x=0:y=494:w=1600:h=36:color=#0b0d12:t=fill,
      drawtext=fontfile=${FONT}:text='Main Menu  —  3D Backdrop, UI & Localization':fontcolor=#e5e7eb:fontsize=15:x=(1600-text_w)/2:y=505:enable='lt(t,2.0)',
      drawtext=fontfile=${FONT}:text='Beach  —  URP Shaders, Lighting & Cinemachine':fontcolor=#e5e7eb:fontsize=15:x=(1600-text_w)/2:y=505:enable='between(t,2.0,3.5)',
      drawtext=fontfile=${FONT}:text='Movement & Parkour  —  UOP1.StateMachine & Physics':fontcolor=#e5e7eb:fontsize=15:x=(1600-text_w)/2:y=505:enable='between(t,3.5,8.1)',
      drawtext=fontfile=${FONT}:text='Combat  —  Animations, State Transitions & VFX':fontcolor=#e5e7eb:fontsize=15:x=(1600-text_w)/2:y=505:enable='between(t,8.1,10.3)',
      drawtext=fontfile=${FONT}:text='Inventory UI  —  Addressables, Tabs & Localization':fontcolor=#e5e7eb:fontsize=15:x=(1600-text_w)/2:y=505:enable='between(t,10.3,12.7)',
      drawtext=fontfile=${FONT}:text='1\:1 Frame-Locked Replay  (SFM Clean-Room Recovery)':fontcolor=#e5e7eb:fontsize=15:x=(1600-text_w)/2:y=505:enable='gte(t,12.7)'
    [v]
  " \
  -map "[v]" -c:v libx264 -preset slow -crf 26 -pix_fmt yuv420p -movflags +faststart \
  "$SBS_OUT"

# 2. Split-screen wipe (1280x720 single frame, vertical divider sweeping smoothly between Original and Rebuilt)
WIPE_OUT="$OUT_DIR/original-vs-rebuilt-wipe.mp4"
ffmpeg -y -hide_banner -loglevel warning \
  -thread_queue_size 256 -framerate "$FPS" -i "$ORIG_MENU/frame_%05d.png" \
  -thread_queue_size 256 -framerate "$FPS" -i "$ORIG_BEACH/frame_%05d.png" \
  -thread_queue_size 256 -framerate "$FPS" -i "$REBUILT_MENU/frame_%05d.png" \
  -thread_queue_size 256 -framerate "$FPS" -i "$REBUILT_BEACH/frame_%05d.png" \
  -filter_complex "
    [0:v]trim=end_frame=${MENU_N},setpts=PTS-STARTPTS,fade=t=out:st=$(awk "BEGIN{printf \"%.3f\", (${MENU_N}-12)/${FPS}}"):d=0.20[om];
    [1:v]trim=end_frame=${BEACH_N},setpts=PTS-STARTPTS,fade=t=in:st=0:d=0.25[ob];
    [om][ob]concat=n=2:v=1:a=0,format=rgba[orig];

    [2:v]trim=end_frame=${MENU_N},setpts=PTS-STARTPTS,fade=t=out:st=$(awk "BEGIN{printf \"%.3f\", (${MENU_N}-12)/${FPS}}"):d=0.20[rm];
    [3:v]trim=end_frame=${BEACH_N},setpts=PTS-STARTPTS,fade=t=in:st=0:d=0.25[rb];
    [rm][rb]concat=n=2:v=1:a=0,format=rgba[reb];

    [reb]geq=r='if(lt(abs(X-(640+460*sin(2*PI*T/7.0))),2),255,r(X,Y))':g='if(lt(abs(X-(640+460*sin(2*PI*T/7.0))),2),255,g(X,Y))':b='if(lt(abs(X-(640+460*sin(2*PI*T/7.0))),2),255,b(X,Y))':a='if(gte(X, 640 + 460*sin(2*PI*T/7.0) - 2), 255, 0)'[reb_masked];
    [orig][reb_masked]overlay=shortest=1,format=yuv420p,
      drawbox=x=16:y=670:w=228:h=34:color=#0b0d12@0.75:t=fill,
      drawtext=fontfile=${FONT}:text='ORIGINAL  (IL2CPP)':fontcolor=#f3f4f6:fontsize=16:x=28:y=679,
      drawbox=x=1016:y=670:w=248:h=34:color=#0b0d12@0.75:t=fill,
      drawtext=fontfile=${FONT}:text='REBUILT  (SFM Unity)':fontcolor=#7dd3fc:fontsize=16:x=1028:y=679
    [v]
  " \
  -map "[v]" -c:v libx264 -preset slow -crf 26 -pix_fmt yuv420p -movflags +faststart \
  "$WIPE_OUT"

# 3. Animated WebP previews (auto-play natively inside GitHub README.md)
ffmpeg -y -hide_banner -loglevel warning -i "$WIPE_OUT" \
  -vf "fps=15,scale=800:-1:flags=lanczos" -c:v libwebp_anim -q:v 68 -compression_level 4 -loop 0 \
  "$OUT_DIR/original-vs-rebuilt-wipe.webp"
ffmpeg -y -hide_banner -loglevel warning -i "$SBS_OUT" \
  -vf "fps=15,scale=1000:-1:flags=lanczos" -c:v libwebp_anim -q:v 68 -compression_level 4 -loop 0 \
  "$OUT_DIR/original-vs-rebuilt-sbs.webp"

# 4. Key side-by-side comparison PNG screenshots
make_still() {
  local name="$1"
  local left="$2"
  local right="$3"
  local caption="$4"
  if [[ ! -f "$left" || ! -f "$right" ]]; then
    return
  fi
  ffmpeg -y -hide_banner -loglevel warning \
    -i "$left" -i "$right" \
    -filter_complex "
      [0:v]scale=960:540:flags=lanczos[l];
      [1:v]scale=960:540:flags=lanczos[r];
      [l][r]hstack=inputs=2,pad=1920:620:0:44:color=#111318,
        drawbox=x=959:y=0:w=2:h=584:color=#ffffff@0.55:t=fill,
        drawtext=fontfile=${FONT}:text='ORIGINAL  (Compiled IL2CPP Build)':fontcolor=#f3f4f6:fontsize=20:x=(960-text_w)/2:y=12,
        drawtext=fontfile=${FONT}:text='REBUILT  (SFM Recovered Unity Project)':fontcolor=#7dd3fc:fontsize=20:x=960+(960-text_w)/2:y=12,
        drawbox=x=0:y=584:w=1920:h=36:color=#0b0d12:t=fill,
        drawtext=fontfile=${FONT}:text='${caption}':fontcolor=#e5e7eb:fontsize=16:x=(1920-text_w)/2:y=594
    " \
    -frames:v 1 -update 1 "$OUT_DIR/screenshots/${name}.png"
}

f_idx() {
  printf "frame_%05d.png" "$(awk "BEGIN{printf \"%d\", $1 * ${FPS}}")"
}

make_still "01-main-menu"      "$ORIG_MENU/$(f_idx 1.0)"   "$REBUILT_MENU/$(f_idx 1.0)"   "Main Menu — 3D Backdrop, UI & Localization"
make_still "02-beach-shaders"  "$ORIG_BEACH/$(f_idx 1.0)"  "$REBUILT_BEACH/$(f_idx 1.0)"  "Beach — URP Water, Foliage & Lighting"
make_still "03-jump-parkour"   "$ORIG_BEACH/$(f_idx 4.25)" "$REBUILT_BEACH/$(f_idx 4.25)" "Beach — Running Jump & StateMachine"
make_still "04-combat-swing"   "$ORIG_BEACH/$(f_idx 6.60)" "$REBUILT_BEACH/$(f_idx 6.60)" "Beach — Melee Attack & VFX"
make_still "05-inventory-ui"   "$ORIG_BEACH/$(f_idx 9.80)" "$REBUILT_BEACH/$(f_idx 9.80)" "Inventory UI — Addressables & Localization"

ls -lh "$SBS_OUT" "$WIPE_OUT" "$OUT_DIR/screenshots/"*.png
