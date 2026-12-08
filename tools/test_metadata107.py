"""Corruption checks against an actual metadata-107 fixture; never edits it.

Usage: python tools/test_metadata107.py <isolated-probe/global-metadata.dat>
"""
import struct
import sys
import unittest
from pathlib import Path

import inspect_metadata107 as reader


class Metadata107CorruptionTests(unittest.TestCase):
    fixture = None

    def mutation(self, offset, fmt, *values):
        result = bytearray(self.fixture)
        struct.pack_into(fmt, result, offset, *values)
        return bytes(result)

    def section_header(self, name):
        return 8 + 12 * reader.SECTIONS.index(name)

    def test_valid_fixture_has_no_relationship_errors(self):
        report = reader.inspect(self.fixture)
        self.assertEqual(report["validation"]["status"], "passed")
        self.assertGreater(report["counts"]["methods"], 0)

    def test_truncated_header(self):
        with self.assertRaisesRegex(reader.MetadataError, "truncated header"):
            reader.inspect(self.fixture[:reader.HEADER_SIZE - 1])

    def test_wrong_magic(self):
        with self.assertRaisesRegex(reader.MetadataError, "unsupported magic"):
            reader.inspect(self.mutation(0, "<I", 0))

    def test_wrong_version(self):
        with self.assertRaisesRegex(reader.MetadataError, "unsupported version"):
            reader.inspect(self.mutation(4, "<i", 39))

    def test_negative_extent(self):
        with self.assertRaisesRegex(reader.MetadataError, "invalid section extent"):
            reader.inspect(self.mutation(self.section_header("methods"), "<i", -1))

    def test_truncated_file(self):
        with self.assertRaisesRegex(reader.MetadataError, "invalid section extent"):
            reader.inspect(self.fixture[:-1])

    def test_overlapping_tables(self):
        sections = reader.read_header(self.fixture)
        with self.assertRaisesRegex(reader.MetadataError, "overlapping sections"):
            reader.inspect(self.mutation(self.section_header("methods"), "<i", sections["strings"]["offset"]))

    def test_impossible_serialized_stride(self):
        sections = reader.read_header(self.fixture)
        size = sections["parameters"]["size"]
        with self.assertRaisesRegex(reader.MetadataError, "ambiguous/inconsistent|serialized stride"):
            reader.inspect(self.mutation(self.section_header("parameters") + 4, "<i", size - 1))

    def test_inconsistent_native_types_count(self):
        with self.assertRaisesRegex(reader.MetadataError, "inconsistent with table strides"):
            reader.inspect(self.fixture, types_count=1)

    def test_out_of_bounds_name(self):
        sections = reader.read_header(self.fixture)
        damaged = self.mutation(sections["methods"]["offset"], "<i", sections["strings"]["size"])
        report = reader.inspect(damaged)
        self.assertEqual(report["validation"]["status"], "failed")
        self.assertTrue(any("nameIndex" in e for e in report["validation"]["relationshipErrors"]))

    def test_wrong_declaring_type(self):
        sections = reader.read_header(self.fixture)
        widths, _ = reader.determine_widths(sections, None)
        # nameIndex is the first int32, followed by compressed declaringType.
        fmt = {1: "<B", 2: "<H", 4: "<I"}[widths["typeDefinitionIndex"]]
        damaged = self.mutation(sections["methods"]["offset"] + 4, fmt, sections["typeDefinitions"]["count"] - 1)
        report = reader.inspect(damaged)
        self.assertEqual(report["validation"]["status"], "failed")
        self.assertTrue(any("declaringType disagrees" in e for e in report["validation"]["relationshipErrors"]))

    def test_output_outside_project_is_rejected(self):
        with self.assertRaisesRegex(reader.MetadataError, "output must resolve inside"):
            reader.validate_outputs([Path(__file__).resolve().parent / "result.json"], [])

    def test_output_cannot_overwrite_input(self):
        project = Path(__file__).resolve().parent.parent
        protected = project / "out" / "input.dat"
        with self.assertRaisesRegex(reader.MetadataError, "overwrite a source input"):
            reader.validate_outputs([protected], [protected])

    def test_output_paths_cannot_alias(self):
        project = Path(__file__).resolve().parent.parent
        with self.assertRaisesRegex(reader.MetadataError, "must be distinct"):
            reader.validate_outputs([project / "out" / "result.json", project / "out" / "nested" / ".." / "result.json"], [])

    def test_symlink_escape_is_rejected(self):
        import tempfile
        project = Path(__file__).resolve().parent.parent
        with tempfile.TemporaryDirectory(dir=project / "out", prefix="metadata-reader-test-") as inside:
            with tempfile.TemporaryDirectory(prefix="metadata-reader-external-") as outside:
                link = Path(inside) / "redirect"
                try:
                    link.symlink_to(Path(outside), target_is_directory=True)
                except OSError as error:
                    self.skipTest(f"host cannot create test symlink: {error}")
                with self.assertRaisesRegex(reader.MetadataError, "output must resolve inside"):
                    reader.validate_outputs([link / "result.json"], [])


if __name__ == "__main__":
    if len(sys.argv) != 2:
        raise SystemExit(__doc__)
    Metadata107CorruptionTests.fixture = Path(sys.argv.pop()).read_bytes()
    unittest.main(verbosity=2)
