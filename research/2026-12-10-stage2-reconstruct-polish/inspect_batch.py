#!/usr/bin/env python3
"""Inspect a class-reconstruct batch directory for pass/fail stats, agent notes, and errors."""
import json
import pathlib
import sys

batch = pathlib.Path(sys.argv[1])
summary = json.loads((batch / "summary.json").read_text(encoding="utf-8"))
print(f"Batch: {summary['batchId']} | assembly={summary['assembly']} | status={summary['status']} | counts={summary['counts']}")

total_notes = 0
rate_limit_hits = []
for t in summary["tasks"]:
    w = t.get("worker") or {}
    c = t.get("check") or {}
    f = t.get("files") or {}
    tdir = batch / t["directory"]
    notes_file = f.get("notes")
    notes = []
    if notes_file and (tdir / notes_file).is_file():
        raw = (tdir / notes_file).read_text(encoding="utf-8").strip()
        if raw:
            try:
                parsed = json.loads(raw)
                notes = parsed if isinstance(parsed, list) else [parsed]
            except json.JSONDecodeError:
                notes = [json.loads(line) for line in raw.splitlines() if line.strip()]
            total_notes += len(notes)

    # Check stderr / stdout for quota/429
    stderr_txt = (tdir / f["stderr"]).read_text(encoding="utf-8", errors="ignore") if f.get("stderr") and (tdir / f["stderr"]).is_file() else ""
    if any(k in stderr_txt.lower() for k in ("429", "rate limit", "quota", "too many requests")):
        rate_limit_hits.append((t["fullType"], stderr_txt[:200]))

    status = t["status"]
    warns = c.get("semanticWarnings", 0)
    print(
        f"  [{t['index']+1:2d}] {t['fullType']:55s} | {status:11s} | {t['durationMs']/1000:5.1f}s"
        f" | steps={w.get('steps')} | tools={w.get('toolCalls')} | warns={warns} | notes={len(notes) if isinstance(notes, list) else (1 if notes else 0)}"
    )
    if notes:
        if isinstance(notes, list):
            for n in notes:
                print(f"       NOTE: {n}")
        else:
            print(f"       NOTE: {notes}")
    if status != "passed":
        check_path = tdir / (f.get("check") or "check.json")
        if check_path.is_file():
            cd = json.loads(check_path.read_text(encoding="utf-8"))
            print(f"       CHECK: artifacts={cd.get('artifacts')} compile={cd.get('compileErrors')} contract={cd.get('contractMismatches')} semantic={cd.get('semanticMismatches')}")
            for key in ("errors", "diagnostics", "compileDiagnostics", "contractIssues", "semanticIssues", "artifactIssues"):
                vals = cd.get(key)
                if vals:
                    print(f"         {key}: {vals[:4]}")
        if stderr_txt.strip():
            print(f"       STDERR: {stderr_txt.strip()[:300]}")
    elif warns:
        check_path = tdir / (f.get("check") or "check.json")
        if check_path.is_file():
            cd = json.loads(check_path.read_text(encoding="utf-8"))
            for key in ("warnings", "semanticWarningsList", "semanticIssues"):
                vals = cd.get(key)
                if vals:
                    print(f"       WARN ({key}): {vals[:3]}")

print(f"\nTotal agent notes: {total_notes} | Rate-limit hits: {len(rate_limit_hits)}")
for ft, msg in rate_limit_hits:
    print(f"  RATE_LIMIT {ft}: {msg}")
