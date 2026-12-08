"""Malformed-input and address-boundary checks for the offline PE reader."""
import struct
import tempfile
from pathlib import Path
import unittest

from inspect_registration import PE, references, validate_output


class RegistrationReaderTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.path = Path(self.temp.name) / "fixture.dll"
        self.data = bytearray(0x400)
        self.data[:2] = b"MZ"
        struct.pack_into("<I", self.data, 0x3c, 0x80)
        self.data[0x80:0x84] = b"PE\0\0"
        struct.pack_into("<HH", self.data, 0x84, 0x8664, 1)
        struct.pack_into("<H", self.data, 0x94, 0xf0)
        struct.pack_into("<H", self.data, 0x98, 0x20b)
        struct.pack_into("<Q", self.data, 0xb0, 0x180000000)
        struct.pack_into("<8sIIIIIIHHI", self.data, 0x188, b".text", 0x400, 0x1000,
                         0x200, 0x200, 0, 0, 0, 0, 0x60000020)

    def load(self):
        self.path.write_bytes(self.data)
        return PE(self.path)

    def test_file_backed_extent_includes_last_byte_only(self):
        pe = self.load()
        self.assertEqual(pe.offset(0x1800011ff), 0x3ff)
        with self.assertRaises(ValueError):
            pe.offset(0x1800011ff, 2)
        with self.assertRaises(ValueError):
            pe.offset(0x180001200)  # Virtual tail must not read unrelated file bytes.

    def test_non_amd64_image_rejected(self):
        struct.pack_into("<H", self.data, 0x84, 0x14c)
        with self.assertRaises(ValueError):
            self.load()

    def test_section_past_eof_rejected(self):
        struct.pack_into("<I", self.data, 0x198, 0x300)
        with self.assertRaises(ValueError):
            self.load()

    def test_rip_lea_and_immediate_store_destinations(self):
        # LEA RCX,[RIP+0x79] -> 0x180001080; MOV [RIP+0x2f2],RCX -> virtual tail.
        self.data[0x200:0x20e] = bytes.fromhex("488d0d7900000048890df2020000")
        pe = self.load()
        refs = references(pe, [], [{"va": "0x180001080"}])
        self.assertEqual(refs[0]["targetVA"], "0x180001080")
        self.assertEqual(refs[0]["immediateStore"]["destinationVA"], "0x180001300")
        self.assertIsNone(refs[0]["immediateStore"]["destinationFileOffset"])

    def test_output_must_stay_under_project_artifacts(self):
        with self.assertRaises(ValueError):
            validate_output(self.path, [])
        output = Path(__file__).resolve().parent.parent / "out" / "fixture.json"
        validate_output(output, [])
        with self.assertRaises(ValueError):
            validate_output(output, [output])


if __name__ == "__main__":
    unittest.main()
