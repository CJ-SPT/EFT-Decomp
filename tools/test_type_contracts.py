"""Unit checks for metadata constants; optional real-artifact graph corruption.

python tools/test_type_contracts.py
python tools/test_type_contracts.py --game-root ../..
"""
import argparse
import copy
import json
from pathlib import Path
import struct
import sys
import unittest

import inspect_type_contracts as contracts
from inspect_registration import PE


class CompressedConstantTests(unittest.TestCase):
    def test_uint_boundaries_and_wire_byte_order(self):
        fixtures = [("00", 0), ("7f", 127), ("8080", 128), ("bfff", 16383),
                    ("c0004000", 16384), ("dfffffff", 0x1FFFFFFF),
                    ("f078563412", 0x12345678), ("fe", 0xFFFFFFFE), ("ff", 0xFFFFFFFF)]
        for raw, expected in fixtures:
            with self.subTest(raw=raw):
                data = bytes.fromhex(raw)
                self.assertEqual(contracts.compressed_uint(data, 0), (expected, len(data)))

    def test_signed_values_and_integer_extremes(self):
        fixtures = [("00", 0), ("01", -1), ("02", 1), ("03", -2),
                    ("7e", 63), ("7f", -64), ("8080", 64), ("8081", -65),
                    ("fe", 2147483647), ("ff", -2147483648)]
        for raw, expected in fixtures:
            with self.subTest(raw=raw):
                data = bytes.fromhex(raw)
                self.assertEqual(contracts.compressed_int(data, 0), (expected, len(data)))

    def test_signed_offset_does_not_consume_following_constant(self):
        self.assertEqual(contracts.compressed_int(bytes.fromhex("990123"), 1), (-1, 2))

    def test_truncated_formats_are_rejected(self):
        for raw in ("", "80", "c000", "c00000", "f0000000"):
            with self.subTest(raw=raw), self.assertRaises(ValueError):
                contracts.compressed_uint(bytes.fromhex(raw), 0)

    def test_reserved_prefixes_are_rejected(self):
        for prefix in (0xE0, 0xEF, 0xF1, 0xFD):
            with self.subTest(prefix=prefix), self.assertRaisesRegex(ValueError, "invalid compressed integer prefix"):
                contracts.compressed_uint(bytes([prefix]), 0)

    def test_default_scalar_encodings(self):
        self.assertEqual(contracts.constant_value(bytes.fromhex("00005041"), 0, 12), (13.0, 4))
        self.assertEqual(contracts.constant_value(bytes.fromhex("0000803f"), 0, 12), (1.0, 4))
        self.assertEqual(contracts.constant_value(bytes.fromhex("ffff"), 0, 6), (-1, 2))
        self.assertEqual(contracts.constant_value(bytes.fromhex("ff"), 0, 5), (255, 1))

    def test_truncated_scalar_rejected(self):
        with self.assertRaisesRegex(ValueError, "constant exceeds"):
            contracts.constant_value(b"\0\0\0", 0, 12)

    def test_unimplemented_scalar_type_is_explicit(self):
        with self.assertRaisesRegex(ValueError, "not supported"):
            contracts.constant_value(b"\0", 0, 0x1D)


class RealArtifactCorruptionTests(unittest.TestCase):
    game_root = None

    @classmethod
    def setUpClass(cls):
        if cls.game_root is None:
            raise unittest.SkipTest("use --game-root to run real-artifact graph corruption checks")
        project = Path(__file__).resolve().parent.parent
        cls.pe = PE(cls.game_root / "GameAssembly.dll")
        cls.metadata = (cls.game_root / "EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat").read_bytes()
        cls.reg = json.loads((project / "evidence/registration-feasibility.json").read_text())

    def mutated_pe(self, offset, fmt, *values):
        pe = copy.copy(self.pe)
        pe.data = bytearray(pe.data)
        struct.pack_into(fmt, pe.data, offset, *values)
        return pe

    def test_unregistered_generic_argument_is_detected(self):
        field = self.reg["metadataRegistrationCandidates"][0]["fields"]["genericInsts"]
        inst = self.pe.q(field["fileOffset"])
        p = self.pe.offset(inst, 16)
        argv = self.pe.q(p + 8)
        pe = self.mutated_pe(self.pe.offset(argv, 8), "<Q", 0)
        result = contracts.Contracts(pe, self.metadata, self.reg, {})
        self.assertTrue(any("arg 0 not a registered type" in error for error in result.errors))

    def test_bad_startup_definition_index_is_detected(self):
        field = self.reg["metadataRegistrationCandidates"][0]["fields"]["types"]
        for i in range(field["count"]):
            p = self.pe.offset(self.pe.q(field["fileOffset"] + i * 8), 16)
            kind = struct.unpack_from("<I", self.pe.data, p + 8)[0] >> 16 & 255
            if kind in contracts.DEFINITION_KINDS:
                break
        pe = self.mutated_pe(p, "<Q", 0x7FFFFFFF)
        result = contracts.Contracts(pe, self.metadata, self.reg, {})
        result.validate()
        self.assertTrue(any("invalid definition 2147483647" in error for error in result.errors))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(add_help=False)
    parser.add_argument("--game-root", type=Path)
    parsed, remaining = parser.parse_known_args()
    RealArtifactCorruptionTests.game_root = parsed.game_root
    unittest.main(argv=[sys.argv[0]] + remaining, verbosity=2)
