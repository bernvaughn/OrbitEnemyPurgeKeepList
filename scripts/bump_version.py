#!/usr/bin/env python3
"""Raise the version in every file check_version.py reads, and date the changelog entry.

Usage: bump_version.py {patch,minor,major} [--root DIR] [--date YYYY-MM-DD]

Changelog text goes under a top "## Unreleased" heading. The bump renames that
heading to "## X.Y.Z - YYYY-MM-DD". It does not add a new empty Unreleased section.
Prints only the new version on stdout. Changes nothing if any check fails.
"""
import argparse
import datetime
import re
import sys
from pathlib import Path

import check_version

ROOT = Path(__file__).resolve().parent.parent

TEXT_FILES = {
    "csproj": (check_version.CSPROJ.relative_to(check_version.ROOT), r"(<Version>)[^<]*(</Version>)"),
    "manifest": (Path("manifest.json"), r'("version_number"\s*:\s*")[^"]*(")'),
    "toml": (Path("thunderstore.toml"), r'(?m)^(versionNumber\s*=\s*")[^"]*(")'),
}


class BumpError(Exception):
    pass


def next_version(current, bump):
    m = re.fullmatch(r"(\d+)\.(\d+)\.(\d+)", current or "")
    if not m:
        raise BumpError(f"cannot read a MAJOR.MINOR.PATCH version from {current!r}")
    major, minor, patch = map(int, m.groups())
    if bump == "major":
        return f"{major + 1}.0.0"
    if bump == "minor":
        return f"{major}.{minor + 1}.0"
    return f"{major}.{minor}.{patch + 1}"


def bump_changelog(text, version, date):
    lines = text.split("\n")
    heads = [i for i, line in enumerate(lines) if line.startswith("## ")]
    if not heads or lines[heads[0]].strip().lower() != "## unreleased":
        raise BumpError("CHANGELOG.md must start with a '## Unreleased' section")
    end = heads[1] if len(heads) > 1 else len(lines)
    if not any(line.strip() for line in lines[heads[0] + 1 : end]):
        raise BumpError("the '## Unreleased' section in CHANGELOG.md is empty")
    for i in heads[1:]:
        if lines[i][3:].split(" - ")[0].strip().strip("[]").lstrip("v") == version:
            raise BumpError(f"CHANGELOG.md already has a heading for {version}")
    lines[heads[0]] = f"## {version} - {date}"
    return "\n".join(lines)


def bump(root, kind, date):
    errors = check_version.check(root)
    if errors:
        raise BumpError("version check failed before the bump: " + "; ".join(errors))
    new = next_version(check_version.csproj_version(root), kind)
    outputs = {}
    for rel, pattern in TEXT_FILES.values():
        text = (root / rel).read_text(encoding="utf-8")
        result, n = re.subn(pattern, lambda m: m.group(1) + new + m.group(2), text)
        if n != 1:
            raise BumpError(f"expected one version in {rel}, found {n}")
        outputs[rel] = result
    log = root / "CHANGELOG.md"
    outputs[log.relative_to(root)] = bump_changelog(log.read_text(encoding="utf-8"), new, date)
    for rel, text in outputs.items():
        (root / rel).write_text(text, encoding="utf-8")
    errors = check_version.check(root)
    if errors:
        raise BumpError("version check failed after the bump: " + "; ".join(errors))
    return new


def main(argv=None):
    p = argparse.ArgumentParser()
    p.add_argument("bump", choices=["patch", "minor", "major"])
    p.add_argument("--root", type=Path, default=ROOT)
    p.add_argument("--date", default=datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%d"))
    args = p.parse_args(argv)
    try:
        print(bump(args.root, args.bump, args.date))
    except BumpError as e:
        print("ERROR:", e, file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
