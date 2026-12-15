#!/usr/bin/env python3
"""Verify that compiler-emitted public type documentation has indexed guides and UML companions.

The compiler XML documentation file is the source of truth for the set of documented
public types. This check does not infer semantic relationships or generate diagrams.
"""
from __future__ import annotations

import re
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

if len(sys.argv) != 4:
    raise SystemExit(
        "usage: verify_public_type_docs.py <compiler-xml> <type-index.md> <uml-directory>"
    )

xml_path, index_path, uml_dir = map(Path, sys.argv[1:])
if not xml_path.is_file():
    raise SystemExit(f"Compiler XML documentation file not found: {xml_path}")
if not index_path.is_file() or not uml_dir.is_dir():
    raise SystemExit("Type index or UML directory is missing.")

root = ET.parse(xml_path).getroot()
type_ids = sorted({
    member.attrib["name"][2:]
    for member in root.findall("./members/member")
    if member.attrib.get("name", "").startswith("T:")
})
if not type_ids:
    raise SystemExit(f"No public type documentation entries found in {xml_path}")

names = [type_id.rsplit(".", 1)[-1].replace("`", "") for type_id in type_ids]
if len(names) != len(set(names)):
    raise SystemExit("Public type names are ambiguous by simple name; use explicit mappings.")

index_text = index_path.read_text(encoding="utf-8")
indexed = {
    Path(target.split("#", 1)[0]).stem
    for target in re.findall(r"\[[^\]]+\]\(([^)]+\.md)(?:#[^)]*)?\)", index_text)
    if not target.startswith(("http://", "https://"))
}
expected = set(names)
missing_guides = sorted(expected - indexed)
stale_guides = sorted(indexed - expected)
missing_uml = sorted(
    name for name in names
    if not (uml_dir / f"{name}UML.md").is_file()
)
if missing_guides or stale_guides or missing_uml:
    print("Public API documentation inventory failed:")
    if missing_guides:
        print("  Missing type-index entries:", ", ".join(missing_guides))
    if stale_guides:
        print("  Indexed names without compiler public-type entries:", ", ".join(stale_guides))
    if missing_uml:
        print("  Missing per-type UML companions:", ", ".join(missing_uml))
    raise SystemExit(1)

print(
    f"Validated {len(names)} compiler-emitted public type entries against "
    "the type index and per-type UML companions."
)
