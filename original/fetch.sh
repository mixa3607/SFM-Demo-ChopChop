#!/usr/bin/env bash
set -euo pipefail
cd -- "$(dirname -- "${BASH_SOURCE[0]}")"

tag="baseline-v1.0"
asset="ChopChop-v1.0-win64-il2cpp.zip"
url="https://github.com/mixa3607/SFM-Demo-ChopChop/releases/download/${tag}/${asset}"
sha256="cc6261acc2a28db4864b2c2192513ac01aa30928d9593cc4cecd38df40b6455b"

force=0
for arg in "$@"; do
    case "$arg" in
        --force)
            force=1
            ;;
        -h|--help)
            echo "Usage: ./original/fetch.sh [--force]"
            echo "Download and verify original/files/ from pinned GitHub Release ${tag}."
            exit 0
            ;;
        *)
            echo "Unknown argument: $arg" >&2
            exit 2
            ;;
    esac
done

if [[ -e files && "$force" -ne 1 ]]; then
    echo "original/files/ already exists; verifying against manifest.json..."
    exec ./check.sh
fi

work="$(mktemp -d .fetch.XXXXXX)"
trap 'rm -rf -- "$work"' EXIT

curl -fsSL --retry 3 -o "$work/$asset" "$url"
echo "$sha256  $work/$asset" | sha256sum -c -

mkdir -p "$work/files"
python3 - "$work/$asset" "$work/files" <<'PY'
from pathlib import Path
import sys
import zipfile

archive_path = Path(sys.argv[1])
dest_root = Path(sys.argv[2]).resolve()

with zipfile.ZipFile(archive_path, "r") as zf:
    for info in zf.infolist():
        target = (dest_root / info.filename).resolve()
        if target != dest_root and dest_root not in target.parents:
            sys.exit(f"FAIL: unsafe archive entry path: {info.filename}")
        if info.is_dir():
            target.mkdir(parents=True, exist_ok=True)
            continue
        target.parent.mkdir(parents=True, exist_ok=True)
        with zf.open(info, "r") as src, target.open("wb") as dst:
            dst.write(src.read())
PY

chmod 755 "$work/files/ChopChop.exe" "$work/files/UnityCrashHandler64.exe"

if [[ -e files ]]; then
    rm -rf -- files
fi
mv -- "$work/files" files

./check.sh
echo "Installed Chop Chop v1.0 baseline in $(pwd)/files"
