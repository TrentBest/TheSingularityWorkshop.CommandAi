#!/usr/bin/env python3
"""Check that every local source/evidence link in the requirement matrix resolves.

This is a navigation and evidence-presence check only. It does not infer whether
a linked test proves the requirement or whether the requirement is semantically complete.
"""
from __future__ import annotations

import re
import sys
from pathlib import Path

if len(sys.argv) != 2:
    raise SystemExit("usage: verify_traceability_links.py <traceability-matrix.md>")

matrix = Path(sys.argv[1]).resolve()
if not matrix.is_file():
    raise SystemExit(f"Traceability matrix not found: {matrix}")

content = matrix.read_text(encoding="utf-8")
lines = content.splitlines()
header_index = next(
    (i for i, line in enumerate(lines) if line.strip().startswith("| Requirement / invariant")),
    None,
)
if header_index is None:
    raise SystemExit("Traceability matrix table header was not found.")

failures: list[str] = []
checked_links = 0
checked_rows = 0

for line_number, line in enumerate(lines[header_index + 2 :], start=header_index + 3):
    if not line.lstrip().startswith("|"):
        break
    cells = [cell.strip() for cell in line.strip().strip("|").split("|")]
    if len(cells) < 4:
        failures.append(f"line {line_number}: expected four traceability columns")
        continue

    # The source and evidence cells are columns 2 and 3 (zero-based).
    row_links: list[str] = []
    for cell in cells[1:3]:
        row_links.extend(re.findall(r"\[[^\]]+\]\(([^)]+)\)", cell))

    local_links = [
        target for target in row_links
        if not target.startswith(("http://", "https://", "mailto:", "#"))
    ]
    if not local_links:
        failures.append(f"line {line_number}: no local source or verification link")
        continue

    checked_rows += 1
    has_test_or_example = False
    for target in local_links:
        path_text = target.split("#", 1)[0]
        target_path = (matrix.parent / path_text).resolve()
        checked_links += 1
        if not target_path.is_file():
            failures.append(f"line {line_number}: broken local link {target}")
            continue
        relative_parts = target_path.relative_to(matrix.parents[1]).parts
        if any(part in {"tests", "examples"} for part in relative_parts):
            has_test_or_example = True

    if not has_test_or_example:
        failures.append(
            f"line {line_number}: verification evidence must link to a test or example"
        )

if checked_rows == 0:
    failures.append("no requirement rows were checked")

if failures:
    print("Requirement traceability link check failed:")
    for failure in failures:
        print(f"  - {failure}")
    raise SystemExit(1)

print(
    f"Validated {checked_rows} requirement rows and {checked_links} local links; "
    "each row points to test or example evidence. Semantic coverage remains a review responsibility."
)
