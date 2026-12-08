"""Failure guards for the volume evidence collector and source binding."""
import unittest

from inspect_renderstack_volumes import validate_fragments
from recover_renderstack_volumes import member_body, normalized


class VolumeEvidenceGuards(unittest.TestCase):
    @staticmethod
    def body(instructions):
        return {'ownerEntryVA': '0x1000', 'instructions': instructions}

    @staticmethod
    def instruction(address, flow, target=None):
        row = {'address': address, 'length': 1, 'flow': flow}
        if target is not None:
            row['nearTarget'] = target
        return row

    def test_split_native_branch_retains_both_edges(self):
        validate_fragments([
            self.body([self.instruction(0x1000, 'ConditionalBranch', 0x1010), self.instruction(0x1001, 'Return')]),
            self.body([self.instruction(0x1010, 'Return')]),
        ])

    def test_missing_conditional_target_is_rejected(self):
        with self.assertRaisesRegex(ValueError, 'branch'):
            validate_fragments([self.body([self.instruction(0x1000, 'ConditionalBranch', 0x1010), self.instruction(0x1001, 'Return')])])

    def test_missing_split_fallthrough_is_rejected(self):
        with self.assertRaisesRegex(ValueError, 'fallthrough'):
            validate_fragments([self.body([self.instruction(0x1000, 'Call')])])

    def test_duplicate_instruction_ownership_is_rejected(self):
        with self.assertRaisesRegex(ValueError, 'overlapping'):
            validate_fragments([self.body([self.instruction(0x1000, 'Return')])] * 2)

    def test_terminal_indirect_dispatch_needs_no_fallthrough(self):
        validate_fragments([self.body([self.instruction(0x1000, 'IndirectBranch')])])

    def test_source_guard_preserves_string_whitespace(self):
        self.assertNotEqual(normalized('throw new Exception("a b");'), normalized('throw new Exception("ab");'))
        self.assertEqual(normalized('return F( 1, 2, );'), normalized('return F(1,2);'))

    def test_source_guard_binds_the_selected_token(self):
        text = '[Token(Token = "0x6000FF0")] int A() { return 1; }\n[Token(Token = "0x6000FF2")] int B() { return 2; }'
        _, start, end = member_body(text, 0x6000FF2)
        self.assertEqual(text[start:end], '{ return 2; }')
        with self.assertRaisesRegex(ValueError, 'absent'):
            member_body(text, 0x6000FF1)


if __name__ == '__main__':
    unittest.main()
