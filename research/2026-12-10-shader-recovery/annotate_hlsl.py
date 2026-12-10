#!/usr/bin/env python3
"""Annotate 3Dmigoto decompiled .hlsl files with Unity constant buffer variable names
and texture/sampler names from meta.json.
"""

from __future__ import annotations

import json
import pathlib
import re

DXBC_ROOT = pathlib.Path("/home/mixa3607/REPOS/mixa3607/SFM-Demo-ChopChop/research/2026-12-10-shader-recovery/dxbc")

COMP_NAMES = "xyzw"


def build_symbol_tables(params: dict) -> tuple[dict[tuple[int, int], list[str]], dict[int, str], dict[int, str]]:
    """Return:
      cb_map[(cbSlot, regIdx)] -> list of 'name[.comp]' entries
      tex_map[tSlot] -> texture name
      cb_names[cbSlot] -> cbuffer name
    """
    cb_by_name = {cb["name"]: cb for cb in params.get("constantBuffers", [])}
    cb_map: dict[tuple[int, int], list[str]] = {}
    cb_names: dict[int, str] = {}

    for b in params.get("cbBindings", []):
        slot = b["cbSlot"]
        name = b["name"]
        cb_names[slot] = name
        cb = cb_by_name.get(name)
        if not cb:
            continue
        for f in cb.get("fields", []):
            base_reg = f["offset"] // 16
            comp_off = (f["offset"] % 16) // 4
            cols = max(1, f.get("cols", 1))
            rows = max(1, f.get("rows", 1))
            arr = max(1, f.get("arraySize", 0))
            if arr > 1:
                cb_map.setdefault((slot, base_reg), []).append(f"{f['name']}[0..{arr-1}]")
            else:
                if cols == 4 and comp_off == 0 and rows == 1:
                    label = f["name"]
                elif rows == 1:
                    swiz = COMP_NAMES[comp_off : comp_off + cols]
                    label = f"{f['name']}(.{swiz})"
                else:
                    label = f"{f['name']}({rows}x{cols})"
                cb_map.setdefault((slot, base_reg), []).append(label)
        for m in cb.get("matrices", []):
            base_reg = m["offset"] // 16
            rows = max(1, m.get("rows", 4))
            for r in range(rows):
                cb_map.setdefault((slot, base_reg + r), []).append(f"{m['name']}[row{r}]")

    tex_map: dict[int, str] = {}
    for t in params.get("textures", []):
        tex_map[t["tSlot"]] = t["name"]

    return cb_map, tex_map, cb_names


def annotate_text(hlsl: str, params: dict) -> str:
    cb_map, tex_map, cb_names = build_symbol_tables(params)

    header = ["// === Unity Symbol Table (from ShaderSubProgram metadata) ==="]
    for slot in sorted(tex_map):
        header.append(f"//   t{slot} / s{slot}_s = {tex_map[slot]}")
    for slot in sorted(cb_names):
        header.append(f"//   cb{slot} = {cb_names[slot]}")
        regs = sorted(reg for (s, reg) in cb_map if s == slot)
        for reg in regs:
            header.append(f"//     cb{slot}[{reg}] = {', '.join(cb_map[(slot, reg)])}")
    header.append("// ==========================================================")

    cb_pat = re.compile(r"\bcb(\d+)\[(\d+)\]")
    cb_dyn_pat = re.compile(r"\bcb(\d+)\[[^\]+]*\+(\d+)\]")
    tex_pat = re.compile(r"\bt(\d+)\.Sample")

    out_lines = list(header)
    for line in hlsl.splitlines():
        notes = []
        for m in tex_pat.finditer(line):
            ts = int(m.group(1))
            if ts in tex_map:
                notes.append(f"t{ts}={tex_map[ts]}")
        for m in cb_pat.finditer(line):
            slot, reg = int(m.group(1)), int(m.group(2))
            if (slot, reg) in cb_map:
                notes.append(f"cb{slot}[{reg}]={','.join(cb_map[(slot, reg)])}")
        for m in cb_dyn_pat.finditer(line):
            slot, base_reg = int(m.group(1)), int(m.group(2))
            if (slot, base_reg) in cb_map:
                notes.append(f"cb{slot}[+{base_reg}]={','.join(cb_map[(slot, base_reg)])}")
        if notes:
            # Deduplicate preserving order
            uniq = list(dict.fromkeys(notes))
            out_lines.append(f"{line}  // {'; '.join(uniq)}")
        else:
            out_lines.append(line)

    return "\n".join(out_lines) + "\n"


def main() -> None:
    count = 0
    for sdir in sorted(DXBC_ROOT.iterdir()):
        if not sdir.is_dir():
            continue
        meta_path = sdir / "meta.json"
        if not meta_path.exists():
            continue
        meta = json.loads(meta_path.read_text(encoding="utf-8"))
        for pa in meta["passes"]:
            for v in pa["variants"]:
                src = sdir / v["dxbcFile"].replace(".dxbc", ".3dmigoto.hlsl")
                if not src.exists():
                    continue
                dst = sdir / v["dxbcFile"].replace(".dxbc", ".3dmigoto.annotated.hlsl")
                dst.write_text(annotate_text(src.read_text(encoding="utf-8"), v["params"]), encoding="utf-8")
                count += 1
    print(f"Annotated {count} 3Dmigoto HLSL files.")


if __name__ == "__main__":
    main()
