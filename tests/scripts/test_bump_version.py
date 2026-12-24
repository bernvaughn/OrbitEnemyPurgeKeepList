"""Tests for scripts/bump_version.py. Run: python3 -m unittest discover -s tests/scripts"""
import shutil
import sys
import tempfile
import unittest
from pathlib import Path

REPO = Path(__file__).resolve().parent.parent.parent
sys.path.insert(0, str(REPO / "scripts"))

import bump_version  # noqa: E402
import check_version  # noqa: E402

VERSION_FILES = [
    "src/OrbitEnemyPurgeKeepList/OrbitEnemyPurgeKeepList.csproj",
    "manifest.json",
    "CHANGELOG.md",
    "thunderstore.toml",
]
FILES = VERSION_FILES + ["icon.png"]
DATE = "2026-12-25"


class BumpVersionTest(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.root = Path(tmp.name)
        for f in FILES:
            dest = self.root / f
            dest.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(REPO / f, dest)
        # Start every test from a known 1.0.0 repo with an Unreleased entry.
        for f in VERSION_FILES[:2] + VERSION_FILES[3:]:
            p = self.root / f
            p.write_text(_set_version(p.read_text(encoding="utf-8")), encoding="utf-8")
        log = self.root / "CHANGELOG.md"
        log.write_text("# Changelog\n\n## Unreleased\n\n- New thing.\n\n## 1.0.0\n\n- First.\n", encoding="utf-8")

    def snapshot(self):
        return {f: (self.root / f).read_bytes() for f in VERSION_FILES}

    def run_bump(self, kind):
        return bump_version.bump(self.root, kind, DATE)

    def test_patch_minor_major(self):
        for kind, want in [("patch", "1.0.1"), ("minor", "1.1.0"), ("major", "2.0.0")]:
            with self.subTest(kind):
                self.setUp()
                self.assertEqual(self.run_bump(kind), want)
                self.assertEqual(check_version.csproj_version(self.root), want)

    def test_every_version_file_changes(self):
        before = self.snapshot()
        self.run_bump("patch")
        after = self.snapshot()
        for f in VERSION_FILES:
            self.assertNotEqual(before[f], after[f], f)
        self.assertEqual(check_version.check(self.root), [])

    def test_changelog_heading_and_entry(self):
        self.run_bump("patch")
        text = (self.root / "CHANGELOG.md").read_text(encoding="utf-8")
        self.assertEqual(text.count("## 1.0.1 - 2026-12-25"), 1)
        self.assertNotIn("Unreleased", text)
        self.assertLess(text.index("## 1.0.1"), text.index("- New thing."))
        self.assertLess(text.index("- New thing."), text.index("## 1.0.0"))

    def test_second_run_fails_and_changes_nothing(self):
        self.run_bump("patch")
        before = self.snapshot()
        with self.assertRaises(bump_version.BumpError):
            self.run_bump("patch")
        self.assertEqual(before, self.snapshot())
        self.assertEqual((self.root / "CHANGELOG.md").read_text().count("## 1.0.1"), 1)

    def test_empty_unreleased_fails(self):
        (self.root / "CHANGELOG.md").write_text("# Changelog\n\n## Unreleased\n\n## 1.0.0\n\n- First.\n")
        before = self.snapshot()
        with self.assertRaises(bump_version.BumpError):
            self.run_bump("patch")
        self.assertEqual(before, self.snapshot())

    def test_missing_unreleased_fails(self):
        (self.root / "CHANGELOG.md").write_text("# Changelog\n\n## 1.0.0\n\n- First.\n")
        with self.assertRaises(bump_version.BumpError):
            self.run_bump("patch")

    def test_mismatch_before_bump_fails(self):
        p = self.root / "manifest.json"
        p.write_text(p.read_text().replace('"1.0.0"', '"0.9.0"'))
        before = self.snapshot()
        with self.assertRaises(bump_version.BumpError):
            self.run_bump("patch")
        self.assertEqual(before, self.snapshot())

    def test_cli_prints_only_version(self):
        rc = bump_version.main(["minor", "--root", str(self.root), "--date", DATE])
        self.assertEqual(rc, 0)
        self.assertEqual(check_version.csproj_version(self.root), "1.1.0")


def _set_version(text):
    import re

    text = re.sub(r"<Version>[^<]*</Version>", "<Version>1.0.0</Version>", text)
    text = re.sub(r'("version_number"\s*:\s*")[^"]*"', r'\g<1>1.0.0"', text)
    return re.sub(r'(?m)^(versionNumber\s*=\s*")[^"]*"', r'\g<1>1.0.0"', text)


if __name__ == "__main__":
    unittest.main()
