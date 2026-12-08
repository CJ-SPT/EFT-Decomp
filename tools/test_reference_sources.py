"""Safety and visibility checks for generated declaration references."""
import json
from pathlib import Path
import tempfile
import unittest
import xml.etree.ElementTree as ET

import generate_reference_sources as generator


class ReferenceGenerationTests(unittest.TestCase):
    def test_marker_index_uses_explicit_dummy_token(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            path = root / "Type.cs"
            path.write_text('[Token(Token = "0x2000002")]\nthrow new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x12 member");')
            markers, tokens = generator.source_index(root)
            self.assertEqual(markers, {"0x06000007": ["Type.cs"]})
            self.assertEqual(tokens, {"0x02000002"})

    def test_output_cannot_escape_root(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            with self.assertRaisesRegex(ValueError, "escapes"):
                generator.inside(root / ".." / "outside.txt", root)

    def test_human_edit_is_rejected(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            path = root / "Type.cs"
            path.write_text("original")
            ledger = {"generator": generator.GENERATOR, "files": {"Type.cs": generator.sha(path)}}
            generator.write_json(root / ".generation-ledger.json", ledger)
            path.write_text("human change")
            with self.assertRaisesRegex(ValueError, "changed or removed"):
                generator.read_ledger(root)

    def test_publish_checks_edits_made_after_initial_audit(self):
        with tempfile.TemporaryDirectory() as directory:
            project = Path(directory)
            reference = project / "src"
            existing = reference / "Example" / "Type.cs"
            existing.parent.mkdir(parents=True)
            existing.write_text("generated old")
            ledger = {"generator": generator.GENERATOR, "files": {"Example/Type.cs": generator.sha(existing)}}
            stage = project / "out"
            stage.mkdir()
            source = stage / "Type.cs"
            source.write_text("generated new")
            existing.write_text("human edit during export")
            with self.assertRaisesRegex(ValueError, "changed during"):
                generator.publish({"assembly": "Example"}, stage, [source], project, ledger)
            self.assertEqual(existing.read_text(), "human edit during export")

    def test_normalized_projects_preserve_assembly_and_avoid_framework_downloads(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            (root / "Il2CppDummyDll.dll").touch()
            (root / "UnityEngine.CoreModule.dll").touch()
            xml = generator.project_xml("Original.Name", {"references": [{"name": "mscorlib"}, {"name": "UnityEngine.CoreModule"}]}, root, root / "reference")
            project = ET.fromstring(xml.split("\n", 1)[1])
            self.assertEqual(project.findtext("PropertyGroup/TargetFramework"), "netstandard2.1")
            self.assertEqual(project.findtext("PropertyGroup/AssemblyName"), "Original.Name")
            self.assertEqual(project.findtext("PropertyGroup/GenerateTargetFrameworkAttribute"), "false")
            refs = [r.attrib["Include"] for r in project.findall("ItemGroup/Reference")]
            self.assertNotIn("mscorlib", refs)
            self.assertIn("UnityEngine.CoreModule", refs)
            self.assertNotIn("ProjectReference", xml)
            self.assertIn("**/*.il", xml)

    def test_stale_generated_fragments_are_removed_only_when_unchanged(self):
        with tempfile.TemporaryDirectory() as directory:
            project = Path(directory)
            reference = project / "src"
            old = reference / "Example" / "_ExplicitMembers" / "old.cs"
            old.parent.mkdir(parents=True)
            old.write_text("old generated fragment")
            ledger = {"generator": generator.GENERATOR, "files": {"Example/_ExplicitMembers/old.cs": generator.sha(old)}}
            stage = project / "out"
            stage.mkdir()
            source = stage / "Type.cs"
            source.write_text("new complete type view")
            generator.publish({"assembly": "Example"}, stage, [source], project, ledger)
            self.assertFalse(old.exists())
            self.assertNotIn("Example/_ExplicitMembers/old.cs", ledger["files"])
            self.assertTrue((reference / "Example/Type.cs").is_file())

    def test_stale_human_edited_fragment_is_preserved(self):
        with tempfile.TemporaryDirectory() as directory:
            project = Path(directory)
            old = project / "src" / "Example" / "old.cs"
            old.parent.mkdir(parents=True)
            old.write_text("generated")
            ledger = {"generator": generator.GENERATOR, "files": {"Example/old.cs": generator.sha(old)}}
            old.write_text("human correction")
            stage = project / "out"
            stage.mkdir()
            with self.assertRaisesRegex(ValueError, "changed; refusing removal"):
                generator.publish({"assembly": "Example"}, stage, [], project, ledger)
            self.assertEqual(old.read_text(), "human correction")

    def test_compiler_helpers_remain_explicit_in_project_export(self):
        self.assertIn("LocalFunctions=false", generator.SETTINGS)
        self.assertIn("GetterOnlyAutomaticProperties=false", generator.SETTINGS)
        self.assertIn("RecordClasses=false", generator.SETTINGS)
        self.assertIn("RecordStructs=false", generator.SETTINGS)

    def test_ordinary_business_body_cannot_use_compiler_fragment_fallback(self):
        types = {"EFT.Player": {"name": "Player", "fullName": "EFT.Player"}}
        self.assertFalse(generator.compiler_member({"declaringType": "EFT.Player", "method": "System.Void EFT.Player::Move()"}, types))
        self.assertTrue(generator.compiler_member({"declaringType": "EFT.Player", "method": "System.Void EFT.Player::<Move>g__Helper|0_0()"}, types))

    def test_reviewed_directory_is_excluded_from_generator_ownership(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            human = root / "Original" / "Type.cs"
            human.parent.mkdir()
            human.write_text("generated old")
            ledger = {"generator": generator.GENERATOR, "files": {"Original/Type.cs": generator.sha(human)}}
            generator.write_json(root / ".generation-ledger.json", ledger)
            generator.write_json(root / "Original/.source-status.json", {"assembly": "Original", "role": "reviewed"})
            human.write_text("reviewed implementation")
            self.assertEqual(generator.read_ledger(root)["files"], {})

    def test_mixed_protected_files_and_status_are_not_generator_owned(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            folder = root / "Original"
            folder.mkdir()
            human = folder / "Type.cs"
            human.write_text("generated")
            status = folder / ".source-status.json"
            generator.write_json(status, {"assembly": "Original", "role": "declaration"})
            ledger = {"generator": generator.GENERATOR, "files": {
                "Original/Type.cs": generator.sha(human), "Original/.source-status.json": generator.sha(status)}}
            generator.write_json(root / ".generation-ledger.json", ledger)
            human.write_text("partly reviewed")
            generator.write_json(status, {"assembly": "Original", "role": "mixed", "protectedFiles": ["Type.cs"]})
            self.assertEqual(generator.read_ledger(root)["files"], {})

    def test_mixed_map_refresh_preserves_reviewed_body_and_counts_unknowns(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            folder = root / "Original"
            folder.mkdir()
            body = folder / "Type.cs"
            body.write_text('return 42;\nthrow new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000002 token=0x6000002 RVA=0x20");')
            record = {"assembly": "Original", "role": "mixed", "protectedFiles": ["Type.cs"],
                "reviewedMembers": {"0x06000001": {"dummyToken": "0x06000001", "sourceFile": "Type.cs",
                    "status": "managed-verified", "evidence": ["proof.json"]}}, "coverage": {}}
            generator.write_json(folder / ".source-status.json", record)
            generator.write_json(folder / ".unrecovered-methods.json", {"methods": [
                {"originalToken": "0x6000001", "dummyToken": "0x06000001", "status": "unrecovered-explicit-throw"},
                {"originalToken": "0x6000002", "dummyToken": "0x06000002", "status": "unrecovered-explicit-throw"}]})
            ledger = {"generator": generator.GENERATOR, "files": {}}
            generator.merge_mixed_metadata(root, record, ledger)
            self.assertEqual(record["coverage"]["verifiedUnrecoveredMethodMarkers"], 1)
            self.assertEqual(record["coverage"]["reviewedMemberCount"], 1)
            rows = json.loads((folder / ".unrecovered-methods.json").read_text())["methods"]
            self.assertEqual(rows[0]["status"], "reviewed")
            self.assertEqual(rows[0]["reviewStatus"], "managed-verified")
            self.assertEqual(body.read_text().splitlines()[0], "return 42;")
            self.assertNotIn("Original/Type.cs", ledger["files"])
            self.assertNotIn("Original/.source-status.json", ledger["files"])
            # Refreshing twice must preserve the reviewed identity and counts.
            generator.merge_mixed_metadata(root, record, ledger)
            self.assertEqual(record["coverage"]["reviewedMemberCount"], 1)


if __name__ == "__main__":
    unittest.main(verbosity=2)
