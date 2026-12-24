#!/usr/bin/env python3
"""Stage the Thunderstore package and write dist/<owner>-<name>-<version>.zip."""
import shutil
import subprocess
import sys
import zipfile
from pathlib import Path

from check_version import zip_name

ROOT = Path(__file__).resolve().parent.parent
NAME = "OrbitEnemyPurgeKeepList"
DLL = ROOT / f"src/{NAME}/bin/Release/netstandard2.1/{NAME}.dll"
DLL_DEST = f"BepInEx/plugins/{NAME}/{NAME}.dll"
TOP = ["manifest.json", "icon.png", "README.md", "CHANGELOG.md", "LICENSE"]


def main():
    res = subprocess.run([sys.executable, str(ROOT / "scripts/check_version.py")],
                         capture_output=True, text=True)
    sys.stderr.write(res.stderr)
    if res.returncode:
        return res.returncode
    version = res.stdout.strip()
    if not DLL.is_file():
        print(f"ERROR: missing {DLL}; run make build first", file=sys.stderr)
        return 1
    stage = ROOT / "dist/package"
    shutil.rmtree(stage, ignore_errors=True)
    stage.mkdir(parents=True)
    for f in TOP:
        shutil.copy2(ROOT / f, stage / f)
    (stage / DLL_DEST).parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(DLL, stage / DLL_DEST)
    expected = sorted(TOP + [DLL_DEST])
    zip_path = ROOT / "dist" / zip_name(ROOT)
    zip_path.unlink(missing_ok=True)
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for rel in expected:
            z.write(stage / rel, rel)
    with zipfile.ZipFile(zip_path) as z:
        actual = sorted(z.namelist())
    if actual != expected:
        print(f"ERROR: zip entries {actual} != {expected}", file=sys.stderr)
        return 1
    print(zip_path)
    return 0


if __name__ == "__main__":
    sys.exit(main())
