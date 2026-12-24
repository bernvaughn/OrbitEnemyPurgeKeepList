"""Tests for scripts/check_version.py. Run: python3 -m unittest discover -s tests/scripts"""
import json
import shutil
import sys
import tempfile
import unittest
import zipfile
from pathlib import Path

REPO = Path(__file__).resolve().parent.parent.parent
sys.path.insert(0, str(REPO / "scripts"))

import check_version  # noqa: E402

FILES = [
    "src/OrbitEnemyPurgeKeepList/OrbitEnemyPurgeKeepList.csproj",
    "manifest.json",
    "CHANGELOG.md",
    "thunderstore.toml",
    "icon.png",
]


class CheckVersionTest(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.root = Path(tmp.name)
        for f in FILES:
            dest = self.root / f
            dest.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(REPO / f, dest)

    def edit(self, name, old, new):
        p = self.root / name
        text = p.read_text(encoding="utf-8")
        self.assertIn(old, text)
        p.write_text(text.replace(old, new), encoding="utf-8")

    def make_zip(self, name=None, manifest=None):
        name = name or check_version.zip_name(self.root)
        manifest = manifest or json.loads((self.root / "manifest.json").read_text())
        path = self.root / name
        with zipfile.ZipFile(path, "w") as z:
            z.writestr("manifest.json", json.dumps(manifest))
        return path

    def test_real_repo_passes(self):
        self.assertEqual(check_version.check(REPO), [])

    def test_toml_version_mismatch_fails(self):
        self.edit("thunderstore.toml", 'versionNumber = "', 'versionNumber = "9.')
        self.assertTrue(any("version mismatch" in e for e in check_version.check(self.root)))

    def test_toml_name_mismatch_fails(self):
        self.edit("thunderstore.toml", 'name = "OrbitEnemyPurgeKeepList"', 'name = "Other"')
        self.assertTrue(any("name" in e for e in check_version.check(self.root)))

    def test_matching_zip_passes(self):
        self.assertEqual(check_version.check(self.root, zip_path=self.make_zip()), [])

    def test_wrong_zip_file_name_fails(self):
        z = self.make_zip(name="bernvaughn-OrbitEnemyPurgeKeepList-9.9.9.zip")
        self.assertTrue(any("zip file name" in e for e in check_version.check(self.root, zip_path=z)))

    def test_wrong_zip_namespace_fails(self):
        z = self.make_zip(name="someone-OrbitEnemyPurgeKeepList-0.1.5.zip")
        self.assertTrue(any("zip file name" in e for e in check_version.check(self.root, zip_path=z)))

    def test_zip_manifest_wrong_version_fails(self):
        m = json.loads((self.root / "manifest.json").read_text())
        m["version_number"] = "9.9.9"
        z = self.make_zip(manifest=m)
        self.assertTrue(any("zip manifest version" in e for e in check_version.check(self.root, zip_path=z)))

    def test_zip_manifest_wrong_name_fails(self):
        m = json.loads((self.root / "manifest.json").read_text())
        m["name"] = "Other"
        z = self.make_zip(manifest=m)
        self.assertTrue(any("zip manifest name" in e for e in check_version.check(self.root, zip_path=z)))

    def test_wrong_community_fails(self):
        self.edit("thunderstore.toml", 'communities = ["lethal-company"]', 'communities = ["risk-of-rain-2"]')
        self.assertTrue(any("communities" in e for e in check_version.check(self.root)))

    def test_empty_categories_fail(self):
        p = self.root / "thunderstore.toml"
        text = p.read_text()
        p.write_text(text[: text.index("lethal-company = [\"mods\"")] + "lethal-company = []\n")
        self.assertTrue(any("categories" in e for e in check_version.check(self.root)))

    def test_unreleased_heading_is_ignored(self):
        self.edit("CHANGELOG.md", "# Changelog\n", "# Changelog\n\n## Unreleased\n\n- New thing.\n")
        self.assertEqual(check_version.check(self.root), [])

    def test_tag_mismatch_fails(self):
        self.assertTrue(any("tag" in e for e in check_version.check(self.root, tag="v9.9.9")))


if __name__ == "__main__":
    unittest.main()
