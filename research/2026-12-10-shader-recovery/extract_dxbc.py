#!/usr/bin/env python3
"""Extract D3D11 DXBC subprograms, full VS/PS parameter layouts, key keyword variants
(base, _MAIN_LIGHT_SHADOWS, LIGHTMAP_ON, FOG_EXP2, FOG_LINEAR, _ADDITIONAL_LIGHTS,
and custom feature keywords), and 3Dmigoto v1.4.10 decompiled + symbol-annotated HLSL
for all 16 custom URP shaders.
"""

from __future__ import annotations

import base64
import json
import pathlib
import shutil
import sqlite3
import struct
import subprocess
import sys
import lz4.block

REPO_ROOT = pathlib.Path("/home/mixa3607/REPOS/mixa3607/SFM-Demo-ChopChop")
DB_PATH = REPO_ROOT / "extracted/unity-assets/output/unity-assets.sqlite"
PRIMARY_ROOT = REPO_ROOT / "extracted/unity-assets/output"
BASE = REPO_ROOT / "research/2026-12-10-shader-recovery"
OUT_ROOT = BASE / "dxbc"
MIGOTO_EXE = BASE / "tools/3dmigoto/extracted/cmd_Decompiler/cmd_Decompiler.exe"


class BinReader:
    def __init__(self, data: bytes, pos: int = 0) -> None:
        self.data = data
        self.pos = pos

    def u32(self) -> int:
        v = struct.unpack_from("<I", self.data, self.pos)[0]
        self.pos += 4
        return v

    def i32(self) -> int:
        v = struct.unpack_from("<i", self.data, self.pos)[0]
        self.pos += 4
        return v

    def sstr(self) -> str:
        n = self.u32()
        s = self.data[self.pos : self.pos + n].decode("utf-8", errors="replace")
        self.pos += (n + 3) & ~3
        return s

    def remaining(self) -> int:
        return len(self.data) - self.pos


def parse_subprogram_entry(chunk: bytes) -> dict:
    """Parse Unity 2020.3 ShaderSubProgram binary blob entry."""
    r = BinReader(chunk)
    version = r.u32()
    program_type = r.u32()
    _stats_alu = r.u32()
    _stats_tex = r.u32()
    _stats_flow = r.u32()
    _tier_or_flags = r.u32()

    gkw_cnt = r.u32()
    global_kws = [r.sstr() for _ in range(gkw_cnt)]
    lkw_cnt = r.u32()
    local_kws = [r.sstr() for _ in range(lkw_cnt)]

    code_len = r.u32()
    code = chunk[r.pos : r.pos + code_len]
    r.pos += (code_len + 3) & ~3

    dxbc_pos = code.find(b"DXBC")
    dxbc = b""
    if dxbc_pos >= 0 and dxbc_pos + 28 <= len(code):
        dxbc_size = struct.unpack_from("<I", code, dxbc_pos + 24)[0]
        dxbc = code[dxbc_pos : dxbc_pos + dxbc_size]

    params = parse_params_tail(chunk, r.pos)
    return {
        "version": version,
        "programType": program_type,
        "globalKeywords": global_kws,
        "localKeywords": local_kws,
        "dxbc": dxbc,
        "params": params,
    }


def parse_params_tail(chunk: bytes, start: int) -> dict:
    """Parse Unity 2020.3 ShaderSubProgram parameter metadata after program code (VS & PS)."""
    r = BinReader(chunk, start)
    out: dict = {
        "channels": [],
        "constantBuffers": [],
        "textures": [],
        "cbBindings": [],
        "buffers": [],
        "uavs": [],
    }
    try:
        _src_map = r.u32()
        ch_count = r.u32()
        for _ in range(ch_count):
            src_ch = r.i32()
            dst_ch = r.i32()
            out["channels"].append([src_ch, dst_ch])

        cb_count = r.u32()
        for _ in range(cb_count):
            name = r.sstr()
            size = r.i32()
            field_count = r.u32()
            fields = []
            for _ in range(field_count):
                fname = r.sstr()
                ftype = r.i32()
                rows = r.i32()
                cols = r.i32()
                array_size = r.i32()
                _unk_flag = r.i32()
                offset = r.i32()
                fields.append(
                    {
                        "name": fname,
                        "offset": offset,
                        "reg": f"{offset // 16}",
                        "compOffset": (offset % 16) // 4,
                        "rows": rows,
                        "cols": cols,
                        "arraySize": array_size,
                        "type": ftype,
                    }
                )
            matrix_count = r.u32()
            matrices = []
            for _ in range(matrix_count):
                mname = r.sstr()
                mtype = r.i32()
                rows = r.i32()
                cols = r.i32()
                array_size = r.i32()
                _unk_flag = r.i32()
                offset = r.i32()
                matrices.append(
                    {
                        "name": mname,
                        "offset": offset,
                        "reg": f"{offset // 16}",
                        "rows": rows,
                        "cols": cols,
                        "arraySize": array_size,
                    }
                )
            if name or fields or matrices:
                out["constantBuffers"].append(
                    {
                        "name": name,
                        "size": size,
                        "fields": fields,
                        "matrices": matrices,
                    }
                )

        if r.remaining() >= 4:
            bind_count = r.u32()
            for _ in range(bind_count):
                bname = r.sstr()
                bkind = r.i32()
                if bkind == 0:
                    tex_slot = r.i32()
                    samp_slot = r.i32()
                    dim = r.i32()
                    out["textures"].append(
                        {"name": bname, "tSlot": tex_slot, "sSlot": samp_slot, "dim": dim}
                    )
                elif bkind == 1:
                    cb_slot = r.i32()
                    _extra = r.i32()
                    out["cbBindings"].append({"name": bname, "cbSlot": cb_slot})
                elif bkind == 2:
                    slot = r.i32()
                    _extra = r.i32()
                    out["buffers"].append({"name": bname, "slot": slot})
                elif bkind == 3:
                    slot = r.i32()
                    _extra = r.i32()
                    out["uavs"].append({"name": bname, "slot": slot})
                else:
                    out["parseNote"] = f"Stopped at unknown binding kind={bkind} name={bname}"
                    break
    except Exception as exc:
        out["parseError"] = f"{type(exc).__name__}: {exc} (at pos={r.pos}/{len(chunk)})"
    return out


def decompress_platform_blob(shader_json: dict, platform_idx: int = 0) -> bytes:
    raw = base64.b64decode(shader_json["m_CompressedBlob"])
    offsets = shader_json["m_Offsets"][platform_idx]
    clens = shader_json["m_CompressedLengths"][platform_idx]
    dlens = shader_json["m_DecompressedLengths"][platform_idx]
    parts = []
    for off, clen, dlen in zip(offsets, clens, dlens):
        parts.append(lz4.block.decompress(raw[off : off + clen], uncompressed_size=dlen))
    return b"".join(parts)


def read_blob_entry(dec: bytes, blob_index: int) -> bytes:
    off, length, _seg = struct.unpack_from("<III", dec, 4 + blob_index * 12)
    return dec[off : off + length]


def pick_variants(subprogs: list[dict], name_indices: dict[str, int], pass_index: int) -> list[tuple[str, dict]]:
    """Pick base variant + minimal variants for key lighting/fog/lightmap keywords
    (on pass 0) + every custom feature keyword combination."""
    if not subprogs:
        return []
    inv_names = {v: k for k, v in name_indices.items()}
    standard_kws = {
        "FOG_LINEAR", "FOG_EXP", "FOG_EXP2",
        "INSTANCING_ON", "DOTS_INSTANCING_ON",
        "LIGHTMAP_ON", "DIRLIGHTMAP_COMBINED", "LIGHTMAP_SHADOW_MIXING",
        "SHADOWS_SHADOWMASK", "_MAIN_LIGHT_SHADOWS", "_MAIN_LIGHT_SHADOWS_CASCADE",
        "_ADDITIONAL_LIGHTS", "_ADDITIONAL_LIGHTS_VERTEX", "_ADDITIONAL_LIGHT_SHADOWS",
        "_SHADOWS_SOFT", "_SAMPLE_GI", "_SCREEN_SPACE_OCCLUSION",
        "_MIXED_LIGHTING_SUBTRACTIVE", "_CASTING_PUNCTUAL_LIGHT_SHADOW",
    }

    def kw_list(sp: dict) -> list[str]:
        idxs = list(sp.get("m_GlobalKeywordIndices", [])) + list(sp.get("m_LocalKeywordIndices", []))
        return sorted(inv_names.get(i, f"kw_{i}") for i in idxs)

    picked: list[tuple[str, dict]] = []
    seen_blobs: set[int] = set()

    def add(tag: str, sp: dict) -> None:
        bi = sp["m_BlobIndex"]
        if bi not in seen_blobs:
            seen_blobs.add(bi)
            picked.append((tag, sp))

    # 1. Base variant + every custom feature keyword combination (minimal total keywords)
    by_feature: dict[tuple[str, ...], tuple[int, dict]] = {}
    for sp in subprogs:
        kws = kw_list(sp)
        feats = tuple(k for k in kws if k not in standard_kws)
        prev = by_feature.get(feats)
        if prev is None or len(kws) < prev[0]:
            by_feature[feats] = (len(kws), sp)

    for feats, (_, sp) in sorted(by_feature.items(), key=lambda x: (len(x[0]), x[0])):
        tag = "base" if not feats else "feat_" + "__".join(feats)
        add(tag, sp)

    # 2. On Pass 0, also extract minimal isolated variants for key URP branches
    #    so nothing (shadows, lightmaps, fog, additional lights) is ever guessed!
    if pass_index == 0:
        key_branches = [
            "_MAIN_LIGHT_SHADOWS",
            "LIGHTMAP_ON",
            "FOG_EXP2",
            "FOG_LINEAR",
            "_ADDITIONAL_LIGHTS",
        ]
        for target_kw in key_branches:
            best = None
            for sp in subprogs:
                kws = kw_list(sp)
                if target_kw not in kws:
                    continue
                # Prefer variants without INSTANCING_ON and with fewest extra keywords
                penalty = (10 if "INSTANCING_ON" in kws else 0) + (5 if "DOTS_INSTANCING_ON" in kws else 0) + len(kws)
                if best is None or penalty < best[0]:
                    best = (penalty, sp)
            if best is not None:
                add(f"kw_{target_kw}", best[1])

    return picked


def decompile_all_3dmigoto(dxbc_files: list[pathlib.Path]) -> None:
    if not dxbc_files:
        return
    win_scratch = pathlib.Path("/mnt/c/Users/mixa3607/AppData/Local/Temp/sfm-dxbc-extract")
    if win_scratch.exists():
        shutil.rmtree(win_scratch)
    win_scratch.mkdir(parents=True, exist_ok=True)
    bin_dir = win_scratch / "_bin"
    shutil.copytree(MIGOTO_EXE.parent, bin_dir)
    w_exe = subprocess.check_output(["wslpath", "-w", str(bin_dir / MIGOTO_EXE.name)], text=True).strip()

    ps_lines = [f'$exe = "{w_exe}"']
    mapping = []
    for idx, f in enumerate(dxbc_files):
        tmp_in = win_scratch / f"s_{idx:04d}.bin"
        shutil.copy2(f, tmp_in)
        w_in = subprocess.check_output(["wslpath", "-w", str(tmp_in)], text=True).strip()
        ps_lines.append(f'& $exe -D "{w_in}" *> $null')
        mapping.append((f, tmp_in))

    ps_file = win_scratch / "run.ps1"
    ps_file.write_text("\n".join(ps_lines) + "\n", encoding="utf-8")
    w_ps = subprocess.check_output(["wslpath", "-w", str(ps_file)], text=True).strip()
    subprocess.run(
        ["powershell.exe", "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", w_ps],
        stdin=subprocess.DEVNULL,
        check=True,
    )

    ok = fail = 0
    for orig_f, tmp_in in mapping:
        hlsl_tmp = tmp_in.with_suffix(".hlsl")
        dst = orig_f.with_suffix(".3dmigoto.hlsl")
        if hlsl_tmp.exists() and hlsl_tmp.stat().st_size > 0:
            dst.write_text(hlsl_tmp.read_text(encoding="utf-8", errors="replace"), encoding="utf-8")
            ok += 1
        else:
            fail += 1
    shutil.rmtree(win_scratch, ignore_errors=True)
    print(f"3Dmigoto v1.4.10 decompiled: ok={ok}/{len(dxbc_files)}, fail={fail}")


def main() -> int:
    if OUT_ROOT.exists():
        shutil.rmtree(OUT_ROOT)
    OUT_ROOT.mkdir(parents=True, exist_ok=True)

    con = sqlite3.connect(DB_PATH)
    rows = con.execute(
        "SELECT name, json_path, fallback_name FROM shaders "
        "WHERE name LIKE 'UOP1/%' OR name LIKE 'Shader Graphs/%' "
        "GROUP BY name ORDER BY name"
    ).fetchall()

    dxbc_files: list[pathlib.Path] = []
    parse_errs = 0
    vs_cbs_found = 0

    for name, json_path, fallback in rows:
        jp = PRIMARY_ROOT / json_path
        data = json.loads(jp.read_text(encoding="utf-8"))
        slug = name.replace("/", "__").replace(" ", "_")
        sdir = OUT_ROOT / slug
        sdir.mkdir(parents=True, exist_ok=True)

        dec = decompress_platform_blob(data, 0)
        pf = data["m_ParsedForm"]
        ss0 = pf["m_SubShaders"][0]

        props = []
        for pr in pf["m_PropInfo"]["m_Props"]:
            props.append(
                {
                    "name": pr["m_Name"],
                    "desc": pr["m_Description"],
                    "type": pr["m_Type"],
                    "flags": pr["m_Flags"],
                    "def": [
                        pr["m_DefValue_0_"],
                        pr["m_DefValue_1_"],
                        pr["m_DefValue_2_"],
                        pr["m_DefValue_3_"],
                    ],
                    "defTex": pr["m_DefTexture"],
                }
            )

        passes_meta = []
        for pi, pa in enumerate(ss0["m_Passes"]):
            st = pa["m_State"]
            ni = pa.get("m_NameIndices", {})
            pass_entry = {
                "index": pi,
                "name": st.get("m_Name", ""),
                "type": pa.get("m_Type"),
                "tags": st.get("m_Tags", {}).get("m_Tags", {}),
                "cull": st.get("m_Culling"),
                "zWrite": st.get("m_ZWrite"),
                "zTest": st.get("m_ZTest"),
                "rtBlend0": st.get("m_RtBlend0"),
                "alphaToMask": st.get("m_AlphaToMask"),
                "keywords": sorted(ni.keys()),
                "vpCount": len(pa["m_ProgVertex"]["m_SubPrograms"]),
                "fpCount": len(pa["m_ProgFragment"]["m_SubPrograms"]),
                "variants": [],
            }

            for stage, prog_key in (("vs", "m_ProgVertex"), ("ps", "m_ProgFragment")):
                picked = pick_variants(pa[prog_key]["m_SubPrograms"], ni, pi)
                for tag, sp in picked:
                    entry = parse_subprogram_entry(read_blob_entry(dec, sp["m_BlobIndex"]))
                    if "parseError" in entry["params"]:
                        parse_errs += 1
                    if stage == "vs" and entry["params"]["constantBuffers"]:
                        vs_cbs_found += 1
                    fname = f"p{pi}_{stage}_{tag}.dxbc"
                    dxbc_path = sdir / fname
                    dxbc_path.write_bytes(entry["dxbc"])
                    dxbc_files.append(dxbc_path)
                    pass_entry["variants"].append(
                        {
                            "stage": stage,
                            "tag": tag,
                            "blobIndex": sp["m_BlobIndex"],
                            "globalKeywords": entry["globalKeywords"],
                            "localKeywords": entry["localKeywords"],
                            "dxbcFile": fname,
                            "hlslFile": fname.replace(".dxbc", ".3dmigoto.annotated.hlsl"),
                            "dxbcBytes": len(entry["dxbc"]),
                            "params": entry["params"],
                        }
                    )
            passes_meta.append(pass_entry)

        meta = {
            "name": name,
            "fallback": fallback,
            "defaultTextures": data.get("m_DefaultTextures", {}),
            "nonModifiableTextures": data.get("m_NonModifiableTextures", {}),
            "props": props,
            "passes": passes_meta,
        }
        (sdir / "meta.json").write_text(json.dumps(meta, indent=2), encoding="utf-8")
        p0_tags = [v["tag"] for v in passes_meta[0]["variants"] if v["stage"] == "ps"]
        print(f"  {name:34s} | props={len(props):2d} | p0_ps_variants={p0_tags}")

    print(f"Total DXBC extracted: {len(dxbc_files)}, parseErrors={parse_errs}, VS_with_CBs={vs_cbs_found}")
    decompile_all_3dmigoto(dxbc_files)
    return 0


if __name__ == "__main__":
    sys.exit(main())
