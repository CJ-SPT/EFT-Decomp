"""Regression checks for formatter tolerance without changing identity checks."""
import unittest

from recovery_source_checks import code_tokens,extract_body


def sample():
    return '''[Token(
    Token = "0x06000001"
)]
[Address(
    RVA = "0x1234",
    Offset = "0x234"
)]
public int Example()
{
    // Reimplemented token=0x06000001 nativeRVA=0x1234.
    // Evidence: evidence/example.json.
    return rotation == ItemRotation.Horizontal
        ? size
        : new IntVec2(size.Y, size.X);
}'''


class SourceFormattingChecks(unittest.TestCase):
    def test_wrapped_attribute_and_statement(self):
        statement,_=extract_body(sample(),'0x06000001','0x1234','evidence/example.json')
        self.assertEqual(code_tokens(statement),code_tokens('return rotation == ItemRotation.Horizontal ? size : new IntVec2(size.Y, size.X);'))

    def test_nested_arithmetic_blocks(self):
        text=sample().replace('return rotation == ItemRotation.Horizontal\n        ? size\n        : new IntVec2(size.Y, size.X);','int x = ammoAccr;\n    if (x > 0)\n    {\n        return 100f / unchecked(x + 100);\n    }\n    return ((float)unchecked(-x) + 100f) / 100f;')
        statement,_=extract_body(text,'0x06000001','0x1234','evidence/example.json')
        self.assertEqual(code_tokens(statement),code_tokens('int x=ammoAccr;if(x>0){return 100f/unchecked(x+100);}return((float)unchecked(-x)+100f)/100f;'))

    def test_identity_mutations_rejected(self):
        for text in [sample().replace('RVA = "0x1234"','RVA = "0x4321"'),sample().replace('"0x06000001"','"0x06000002"'),sample().replace('evidence/example.json.','evidence/other.json.'),sample().replace('[Address(', '[Token(Token = "0x06000001")]\n[Address(')]:
            with self.subTest(text=text),self.assertRaises(ValueError):
                extract_body(text,'0x06000001','0x1234','evidence/example.json')

    def test_next_member_before_body_rejected(self):
        text=sample().replace('public int Example()', '[Token(Token = "0x06000002")]\npublic int Example()')
        with self.assertRaises(ValueError):extract_body(text,'0x06000001','0x1234','evidence/example.json')

    def test_lexeme_boundaries_not_erased(self):
        for a,b in [('return value;','returnvalue;'),('x <= 0','x < = 0'),('100f','100 f'),('x-y','x+y'),('x << 2','x << 3'),('a && b','b && a')]:
            with self.subTest(a=a,b=b):self.assertNotEqual(code_tokens(a),code_tokens(b))

    def test_strings_and_extra_comments_not_normalized(self):
        for text in ['return "a b";',"return 'a';",'return value; // another body','return /* comment */ value;']:
            with self.subTest(text=text),self.assertRaises(ValueError):code_tokens(text)

    def test_unterminated_body_rejected(self):
        with self.assertRaises(ValueError):extract_body(sample()[:-1],'0x06000001','0x1234','evidence/example.json')

    def test_separate_dummy_and_original_tokens(self):
        text=sample().replace('// Reimplemented token=0x06000001','// Reimplemented token=0x06000002')
        statement,_=extract_body(text,'0x06000001','0x1234','evidence/example.json','0x06000002')
        self.assertTrue(code_tokens(statement))


if __name__=='__main__':unittest.main()
