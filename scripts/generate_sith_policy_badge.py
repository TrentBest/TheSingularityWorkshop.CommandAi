#!/usr/bin/env python3
"""Generate the repository's truthful Sith branch-policy badge and evidence JSON.

The permanent policy is exactly two branches: development and master.
This script never creates, deletes, or moves branches.
"""
from __future__ import annotations

import html
import json
import sys
from datetime import datetime, timezone
from pathlib import Path

REQUIRED = ["development", "master"]


def render_svg(status: str, count: int, detail: str) -> str:
    if status == "COMPLIANT":
        headline = "THE DUEL CONTINUES"
        accent = "#36d399"
        scene = """
        <g class="duel">
          <path d="M13 72 Q48 83 83 72" fill="none" stroke="#64748b" stroke-width="1.5"/>
          <path d="M24 70 L29 52 L36 48 L43 56 L45 72 Z" fill="#cbd5e1" stroke="#f8fafc"/>
          <path d="M31 49 L28 40 L36 35 L43 41 L41 50 Z" fill="#e2e8f0"/>
          <path d="M59 72 L61 55 L68 48 L76 53 L81 72 Z" fill="#7c879b" stroke="#cbd5e1"/>
          <path d="M61 48 L60 39 L68 34 L76 40 L73 50 Z" fill="#94a3b8"/>
          <path d="M37 48 L57 29 M66 47 L45 28" stroke="#f43f5e" stroke-width="3.5" stroke-linecap="round"/>
          <circle cx="48" cy="29" r="3" fill="#fff"/>
        </g>"""
    else:
        headline = "THE TRAINING GROUND IS EMPTY"
        accent = "#ff4d6d"
        scene = """
        <g>
          <ellipse cx="48" cy="68" rx="37" ry="10" fill="#111827" stroke="#ff4d6d" stroke-opacity=".65" stroke-width="1.5"/>
          <ellipse cx="48" cy="68" rx="25" ry="6" fill="none" stroke="#64748b" stroke-dasharray="2 4" opacity=".65"/>
          <path d="M15 60 L19 43 L23 60 M73 60 L77 43 L81 60" fill="none" stroke="#64748b" stroke-width="2"/>
          <path d="M19 43 L23 43 M77 43 L81 43" stroke="#94a3b8" stroke-width="2"/>
        </g>"""
    safe_headline = html.escape(headline)
    safe_detail = html.escape(detail)
    return f"""<svg xmlns="http://www.w3.org/2000/svg" width="440" height="104" viewBox="0 0 440 104" role="img" aria-labelledby="title desc">
  <title id="title">Sith Policy: {status}</title>
  <desc id="desc">{safe_headline}. {safe_detail}. Exactly master and development are required.</desc>
  <defs>
    <linearGradient id="metal" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#252b3a"/><stop offset="1" stop-color="#090d17"/></linearGradient>
    <filter id="glow"><feGaussianBlur stdDeviation="3.5" result="blur"/><feMerge><feMergeNode in="blur"/><feMergeNode in="SourceGraphic"/></feMerge></filter>
  </defs>
  <style>
    .arena {{ transform-origin:48px 61px; animation:breathe 4s ease-in-out infinite; }}
    .duel {{ transform-origin:48px 57px; animation:clash 2.8s ease-in-out infinite alternate; }}
    @keyframes breathe {{ 0%,100% {{ opacity:.7; }} 50% {{ opacity:1; }} }}
    @keyframes clash {{ from {{ transform:translateX(-2px) rotate(-2deg); }} to {{ transform:translateX(2px) rotate(2deg); }} }}
    @media (prefers-reduced-motion:reduce) {{ .arena,.duel {{ animation:none; }} }}
  </style>
  <rect x="1" y="1" width="438" height="102" rx="14" fill="url(#metal)" stroke="{accent}" stroke-opacity=".8" stroke-width="1.5"/>
  <g class="arena">
    <path d="M7 75 Q48 95 89 75 L89 83 Q48 101 7 83 Z" fill="#0b1020" stroke="{accent}" stroke-opacity=".5"/>
    <ellipse cx="48" cy="65" rx="42" ry="23" fill="none" stroke="{accent}" stroke-width="1.2" stroke-dasharray="3 4" opacity=".75"/>
    {scene}
  </g>
  <text x="108" y="31" fill="#f8fafc" font-family="Segoe UI,Arial,sans-serif" font-size="13" font-weight="700" letter-spacing="2">THE SINGULARITY WORKSHOP</text>
  <text x="108" y="56" fill="{accent}" font-family="Segoe UI,Arial,sans-serif" font-size="15" font-weight="800" letter-spacing=".4">{safe_headline}</text>
  <text x="108" y="77" fill="#cbd5e1" font-family="Segoe UI,Arial,sans-serif" font-size="11">{safe_detail}</text>
  <text x="420" y="94" fill="#64748b" text-anchor="end" font-family="Segoe UI,Arial,sans-serif" font-size="8">SITH POLICY · LIVE EVALUATION</text>
</svg>
"""


def main() -> int:
    if len(sys.argv) != 5:
        raise SystemExit("usage: generate_sith_policy_badge.py BRANCHES_JSON REPOSITORY RUN_ID COMMIT")
    branches = json.loads(sys.argv[1])
    if not isinstance(branches, list) or not all(isinstance(x, str) for x in branches):
        raise SystemExit("branch inventory must be a JSON array of strings")
    branches = sorted(set(branches))
    status = "COMPLIANT" if branches == REQUIRED else "NON-COMPLIANT"
    count = len(branches)
    detail = "2 branches · master + development" if status == "COMPLIANT" else f"{count} branches · exactly 2 required"
    run_id = sys.argv[3]
    evidence_path = Path("assets/sith-policy.json")
    previous = {}
    if evidence_path.exists():
        try:
            previous = json.loads(evidence_path.read_text(encoding="utf-8"))
        except (OSError, json.JSONDecodeError):
            previous = {}
    unchanged = previous.get("actual_branches") == branches and previous.get("status") == status
    evidence = {
        "repository": sys.argv[2],
        "policy": "exactly-master-and-development",
        "required_branches": REQUIRED,
        "actual_branches": branches,
        "branch_count": count,
        "status": status,
        "evaluated_at": previous.get("evaluated_at") if unchanged else datetime.now(timezone.utc).isoformat(timespec="seconds"),
        "workflow_run": previous.get("workflow_run") if unchanged else f"https://github.com/{sys.argv[2]}/actions/runs/{run_id}",
        "triggering_commit": previous.get("triggering_commit") if unchanged else sys.argv[4],
    }
    Path("assets").mkdir(parents=True, exist_ok=True)
    evidence_path.write_text(json.dumps(evidence, indent=2) + "\n", encoding="utf-8")
    Path("assets/sith-policy.svg").write_text(render_svg(status, count, detail), encoding="utf-8")
    print(f"Sith Policy: {status} ({count} branches)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
