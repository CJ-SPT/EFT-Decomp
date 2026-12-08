"""Exercise real metadata preparation, caching, and refusal to alter unknown data."""
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import tempfile
import unittest

ROOT = Path(__file__).resolve().parent.parent
SCRIPT = ROOT / "tools/Prepare-AnimationReferences.ps1"
SOURCE = (ROOT / "../../IL2CPP Dump/DummyDll").resolve()
NAMES = ["UnityEngine.AnimationModule", "UnityEngine.CoreModule", "Il2CppDummyDll"]


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


class ReferencePreparationTests(unittest.TestCase):
    def setUp(self):
        self.path = Path(tempfile.mkdtemp(prefix="animation-ref-test-", dir=ROOT / "out")).resolve()

    def tearDown(self):
        if not self.path.is_relative_to((ROOT / "out").resolve()):
            raise ValueError("test cleanup escaped project out")
        shutil.rmtree(self.path)

    def run_script(self, dest, source=SOURCE):
        return subprocess.run(["pwsh", "-NoProfile", "-File", str(SCRIPT), "-InputDirectory", str(source),
            "-OutputDirectory", str(dest)], capture_output=True, text=True, timeout=30)

    def test_prepare_cache_hashes_and_unchanged_originals(self):
        hashes = {n: sha(SOURCE / (n + ".dll")) for n in NAMES}
        dest = self.path / "refs"
        first = self.run_script(dest)
        self.assertEqual(first.returncode, 0, first.stderr)
        proof = json.loads((dest / "reference-provenance.json").read_text())
        for row, name in zip(proof["references"], NAMES):
            self.assertEqual(row["source"]["sha256"], hashes[name])
            self.assertEqual(row["derived"]["sha256"], sha(dest / (name + ".dll")))
            self.assertTrue(row["retargetedBclScopes"])
            self.assertTrue(all(s.split(",")[0] in {"System.Private.CoreLib", "mscorlib", "System", "System.Core", "System.Runtime"}
                for s in row["retargetedBclScopes"]))
        before = {p.name: (sha(p), p.stat().st_mtime_ns) for p in dest.iterdir()}
        second = self.run_script(dest)
        self.assertEqual(second.returncode, 0, second.stderr)
        self.assertIn("CURRENT", second.stdout)
        self.assertEqual(before, {p.name: (sha(p), p.stat().st_mtime_ns) for p in dest.iterdir()})
        self.assertEqual(hashes, {n: sha(SOURCE / (n + ".dll")) for n in NAMES})

    def test_reject_changed_owned_dll(self):
        dest = self.path / "refs"
        self.assertEqual(self.run_script(dest).returncode, 0)
        target = dest / (NAMES[0] + ".dll")
        target.write_bytes(b"modified outside preparer")
        result = self.run_script(dest)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("modified outside preparer", result.stderr)
        self.assertEqual(target.read_bytes(), b"modified outside preparer")

    def test_reject_unowned_dll(self):
        target = self.path / (NAMES[0] + ".dll")
        target.write_bytes(b"human data")
        result = self.run_script(self.path)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("unowned", result.stderr)
        self.assertEqual(target.read_bytes(), b"human data")

    def test_reject_outside_out(self):
        target = ROOT / "src/__animation_reference_guard_no_output"
        self.assertFalse(target.exists())
        result = self.run_script(target)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("under project out", result.stderr)
        self.assertFalse(target.exists())

    def test_reject_source_overwrite(self):
        result = self.run_script(self.path, self.path)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("cannot be overwritten", result.stderr)


if __name__ == "__main__":
    unittest.main()
