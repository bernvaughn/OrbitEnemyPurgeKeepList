#!/usr/bin/env python3
"""Check that csproj, manifest.json and CHANGELOG.md agree on the version."""
import argparse
import json
import re
import struct
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
CSPROJ = ROOT / "src/OrbitEnemyPurgeKeepList/OrbitEnemyPurgeKeepList.csproj"


def csproj_version():
    node = ET.parse(CSPROJ).getroot().find(".//Version")
    return node.text.strip() if node is not None and node.text else None


def changelog_version():
    for line in (ROOT / "CHANGELOG.md").read_text(encoding="utf-8").splitlines():
        if line.startswith("## "):
            v = line[3:].split(" - ")[0].strip()
            return v.strip("[]").lstrip("v")
    return None


def main():
    p = argparse.ArgumentParser()
    p.add_argument("--tag", help="git tag; must equal v<version>")
    args = p.parse_args()
    manifest = json.loads((ROOT / "manifest.json").read_text(encoding="utf-8"))
    versions = {
        "csproj": csproj_version(),
        "manifest.json": manifest.get("version_number"),
        "CHANGELOG.md": changelog_version(),
    }
    errors = []
    if len(set(versions.values())) != 1 or None in versions.values():
        errors.append("version mismatch: " + ", ".join(f"{k}={v}" for k, v in versions.items()))
    version = versions["csproj"]
    if args.tag and args.tag != f"v{version}":
        errors.append(f"tag {args.tag} does not match v{version}")
    if not re.fullmatch(r"[A-Za-z0-9_]+", manifest.get("name", "")):
        errors.append("manifest name must match [A-Za-z0-9_]+")
    if len(manifest.get("description", "")) > 250:
        errors.append("manifest description is over 250 characters")
    icon = (ROOT / "icon.png").read_bytes()
    if icon[:8] != b"\x89PNG\r\n\x1a\n" or struct.unpack(">II", icon[16:24]) != (256, 256):
        errors.append("icon.png must be a 256x256 PNG")
    if errors:
        for e in errors:
            print("ERROR:", e, file=sys.stderr)
        return 1
    print(version)
    return 0


if __name__ == "__main__":
    sys.exit(main())
