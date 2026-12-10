#!/usr/bin/env python3
"""Run AndresTraks/HlslDecompiler, bo3b/3Dmigoto cmd_Decompiler, and etnlgd/HLSLDecompiler
across all extracted DXBC blobs and report success rates, errors, and output sizes.
"""

from __future__ import annotations

import json
import os
import pathlib
import shutil
import subprocess
import sys
import tempfile
import time

BASE = pathlib.Path("/home/mixa3607/REPOS/mixa3607/SFM-Demo-ChopChop/research/2026-12-10-shader-recovery")
DXBC_ROOT = BASE / "dxbc"
ANDRESTRAKS_DLL = BASE / "tools/andrestraks/bin/Release/net8.0/HlslDecompiler.dll"
MIGOTO_EXE = BASE / "tools/3dmigoto/extracted/cmd_Decompiler/cmd_Decompiler.exe"
ETNLGD_EXE = BASE / "tools/etnlgd/extracted/HLSLDecompiler/cmd_Decompiler.exe"


def run_andrestraks(dxbc_files: list[pathlib.Path]) -> dict:
    t0 = time.time()
    env = dict(os.environ, DOTNET_ROLL_FORWARD="Major")
    ok = fail = 0
    errors = []
    for f in dxbc_files:
        out_path = f.with_suffix(".andrestraks.hlsl")
        out_path.unlink(missing_ok=True)
        res = subprocess.run(
            ["dotnet", str(ANDRESTRAKS_DLL), "-o", str(out_path), str(f)],
            env=env,
            capture_output=True,
            text=True,
            timeout=15,
        )
        if res.returncode == 0 and out_path.exists() and out_path.stat().st_size > 0:
            ok += 1
        else:
            fail += 1
            msg = (res.stderr or res.stdout).strip().splitlines()
            errors.append((str(f.relative_to(DXBC_ROOT)), msg[0] if msg else f"exit={res.returncode}"))
    return {"ok": ok, "fail": fail, "sec": round(time.time() - t0, 2), "errors": errors}


def run_cmd_decompiler(exe: pathlib.Path, suffix: str, dxbc_files: list[pathlib.Path]) -> dict:
    """Batch-run a Windows cmd_Decompiler.exe via PowerShell into a scratch dir so outputs don't collide."""
    t0 = time.time()
    ok = fail = 0
    errors = []
    # cmd_Decompiler.exe runs natively on Windows; copy files into a temp NTFS dir? Actually WSL path works via \\wsl.localhost or copy to C:\Temp\sfm-dxbc
    win_scratch = pathlib.Path("/mnt/c/Users/mixa3607/AppData/Local/Temp/sfm-dxbc-bench")
    if win_scratch.exists():
        shutil.rmtree(win_scratch)
    win_scratch.mkdir(parents=True, exist_ok=True)
    # Copy exe + any sibling dlls into win_scratch/_bin
    bin_dir = win_scratch / "_bin"
    shutil.copytree(exe.parent, bin_dir)
    w_exe = subprocess.check_output(["wslpath", "-w", str(bin_dir / exe.name)], text=True).strip()

    ps_lines = [f'$exe = "{w_exe}"']
    mapping = []
    for idx, f in enumerate(dxbc_files):
        tmp_in = win_scratch / f"s_{idx:03d}.bin"
        shutil.copy2(f, tmp_in)
        w_in = subprocess.check_output(["wslpath", "-w", str(tmp_in)], text=True).strip()
        ps_lines.append(f'& $exe -D "{w_in}" *> "{w_in}.log"')
        mapping.append((f, tmp_in))

    ps_file = win_scratch / "run.ps1"
    ps_file.write_text("\n".join(ps_lines) + "\n", encoding="utf-8")
    w_ps = subprocess.check_output(["wslpath", "-w", str(ps_file)], text=True).strip()
    subprocess.run(
        ["powershell.exe", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", w_ps],
        stdin=subprocess.DEVNULL,
        check=False,
    )

    for orig_f, tmp_in in mapping:
        hlsl_tmp = tmp_in.with_suffix(".hlsl")
        out_path = orig_f.with_suffix(f".{suffix}.hlsl")
        out_path.unlink(missing_ok=True)
        if hlsl_tmp.exists() and hlsl_tmp.stat().st_size > 0:
            txt = hlsl_tmp.read_text(encoding="utf-8", errors="replace")
            if "Error" in txt[:200] or "Unhandled" in txt[:200]:
                fail += 1
                errors.append((str(orig_f.relative_to(DXBC_ROOT)), txt.splitlines()[0]))
            else:
                out_path.write_text(txt, encoding="utf-8")
                ok += 1
        else:
            fail += 1
            log_p = pathlib.Path(str(tmp_in) + ".log")
            msg = log_p.read_text(encoding="utf-8", errors="ignore").strip().splitlines() if log_p.exists() else []
            errors.append((str(orig_f.relative_to(DXBC_ROOT)), msg[0] if msg else "no .hlsl output"))

    shutil.rmtree(win_scratch, ignore_errors=True)
    return {"ok": ok, "fail": fail, "sec": round(time.time() - t0, 2), "errors": errors}


def main() -> int:
    dxbc_files = sorted(DXBC_ROOT.rglob("*.dxbc"))
    print(f"Benchmarking 3 decompilers across {len(dxbc_files)} DXBC blobs (16 custom URP shaders)...")

    r_at = run_andrestraks(dxbc_files)
    print(f"AndresTraks/HlslDecompiler: ok={r_at['ok']}/{len(dxbc_files)}, fail={r_at['fail']}, time={r_at['sec']}s")
    for fn, err in r_at["errors"][:10]:
        print(f"  [AT FAIL] {fn}: {err}")

    r_3d = run_cmd_decompiler(MIGOTO_EXE, "3dmigoto", dxbc_files)
    print(f"bo3b/3Dmigoto v1.4.10:      ok={r_3d['ok']}/{len(dxbc_files)}, fail={r_3d['fail']}, time={r_3d['sec']}s")
    for fn, err in r_3d["errors"][:10]:
        print(f"  [3D FAIL] {fn}: {err}")

    r_et = run_cmd_decompiler(ETNLGD_EXE, "etnlgd", dxbc_files)
    print(f"etnlgd/HLSLDecompiler v0.2: ok={r_et['ok']}/{len(dxbc_files)}, fail={r_et['fail']}, time={r_et['sec']}s")
    for fn, err in r_et["errors"][:10]:
        print(f"  [ET FAIL] {fn}: {err}")

    report = {"total": len(dxbc_files), "andrestraks": r_at, "3dmigoto": r_3d, "etnlgd": r_et}
    (BASE / "tool_benchmark.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    return 0


if __name__ == "__main__":
    sys.exit(main())
