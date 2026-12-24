#!/usr/bin/env python3
"""Check that csproj, manifest.json, thunderstore.toml and CHANGELOG.md agree on the version."""
import argparse
import json
import re
import struct
import sys
import tomllib
import zipfile
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
CSPROJ = ROOT / "src/OrbitEnemyPurgeKeepList/OrbitEnemyPurgeKeepList.csproj"


def csproj_version(root=ROOT):
    csproj = root / CSPROJ.relative_to(ROOT)
    node = ET.parse(csproj).getroot().find(".//Version")
    return node.text.strip() if node is not None and node.text else None


def changelog_version(root=ROOT):
    for line in (root / "CHANGELOG.md").read_text(encoding="utf-8").splitlines():
        if line.startswith("## ") and line[3:].strip().lower() != "unreleased":
            v = line[3:].split(" - ")[0].strip()
            return v.strip("[]").lstrip("v")
    return None


def read_toml(root):
    with (root / "thunderstore.toml").open("rb") as f:
        return tomllib.load(f)


def zip_name(root=ROOT):
    pkg = read_toml(root)["package"]
    return f"{pkg['namespace']}-{pkg['name']}-{pkg['versionNumber']}.zip"


def check(root=ROOT, tag=None, zip_path=None):
    """Return a list of error strings. An empty list means all checks passed."""
    manifest = json.loads((root / "manifest.json").read_text(encoding="utf-8"))
    toml = read_toml(root)
    pkg = toml.get("package", {})
    publish = toml.get("publish", {})
    versions = {
        "csproj": csproj_version(root),
        "manifest.json": manifest.get("version_number"),
        "CHANGELOG.md": changelog_version(root),
        "thunderstore.toml": pkg.get("versionNumber"),
    }
    errors = []
    if len(set(versions.values())) != 1 or None in versions.values():
        errors.append("version mismatch: " + ", ".join(f"{k}={v}" for k, v in versions.items()))
    version = versions["csproj"]
    if tag and tag != f"v{version}":
        errors.append(f"tag {tag} does not match v{version}")
    if not re.fullmatch(r"[A-Za-z0-9_]+", manifest.get("name", "")):
        errors.append("manifest name must match [A-Za-z0-9_]+")
    if pkg.get("name") != manifest.get("name"):
        errors.append(f"thunderstore.toml name {pkg.get('name')} != manifest name {manifest.get('name')}")
    if publish.get("communities") != ["lethal-company"]:
        errors.append("thunderstore.toml publish.communities must be [\"lethal-company\"]")
    if not publish.get("categories", {}).get("lethal-company"):
        errors.append("thunderstore.toml publish.categories.lethal-company must not be empty")
    if len(manifest.get("description", "")) > 250:
        errors.append("manifest description is over 250 characters")
    icon = (root / "icon.png").read_bytes()
    if icon[:8] != b"\x89PNG\r\n\x1a\n" or struct.unpack(">II", icon[16:24]) != (256, 256):
        errors.append("icon.png must be a 256x256 PNG")
    if zip_path:
        zip_path = Path(zip_path)
        want = zip_name(root)
        if zip_path.name != want:
            errors.append(f"zip file name {zip_path.name} != {want}")
        try:
            with zipfile.ZipFile(zip_path) as z:
                zm = json.loads(z.read("manifest.json"))
        except (OSError, KeyError, zipfile.BadZipFile, ValueError) as e:
            errors.append(f"cannot read manifest.json from zip: {e}")
        else:
            if zm.get("name") != pkg.get("name"):
                errors.append(f"zip manifest name {zm.get('name')} != {pkg.get('name')}")
            if zm.get("version_number") != pkg.get("versionNumber"):
                errors.append(
                    f"zip manifest version {zm.get('version_number')} != {pkg.get('versionNumber')}"
                )
    return errors


def main():
    p = argparse.ArgumentParser()
    p.add_argument("--tag", help="git tag; must equal v<version>")
    p.add_argument("--zip", help="built zip; name and manifest must match thunderstore.toml")
    args = p.parse_args()
    errors = check(ROOT, args.tag, args.zip)
    if errors:
        for e in errors:
            print("ERROR:", e, file=sys.stderr)
        return 1
    print(csproj_version())
    return 0


if __name__ == "__main__":
    sys.exit(main())
