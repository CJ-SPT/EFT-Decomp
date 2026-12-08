"""Formatting-tolerant identity checks for the reviewed string-free bodies.

Whitespace may change; C# lexemes, original metadata associations and provenance
comments must not. This intentionally is not a general C# parser or normalizer.
"""
import re
import textwrap

TOKEN = re.compile(r'\[\s*Token\s*\(\s*Token\s*=\s*"(0x[0-9A-Fa-f]+)"\s*\)\s*\]')
ADDRESS = re.compile(r'\[\s*Address\s*\(\s*RVA\s*=\s*"(0x[0-9A-Fa-f]+)"')
FIELD_OFFSET = re.compile(r'\[\s*FieldOffset\s*\(\s*Offset\s*=\s*"(0x[0-9A-Fa-f]+)"')
LEXEMES = re.compile(
    r'@?[A-Za-z_][A-Za-z_0-9]*|0[xX][0-9A-Fa-f]+[uUlL]*|'
    r'(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)(?:[eE][+-]?[0-9]+)?[fFdDmMuUlL]*|'
    r'==|!=|<=|>=|&&|\|\||<<|>>|\+\+|--|=>|\?\?|\?\.|\S'
)


def code_tokens(statement):
    if any(value in statement for value in ('"', "'", '//', '/*', '*/')):
        raise ValueError('Only reviewed string-free, comment-free statements may ignore whitespace')
    return LEXEMES.findall(statement)


def token_attribute(text, token):
    matches = [match for match in TOKEN.finditer(text) if int(match[1], 16) == int(token, 16)]
    if len(matches) != 1:
        raise ValueError('Original token absent or ambiguous: ' + token)
    return matches[0]


def extract_body(text, token, rva, evidence, provenance_token=None):
    attribute = token_attribute(text, token)
    start = text.find('{', attribute.end())
    if start < 0:
        raise ValueError('Body absent after original token: ' + token)
    header = text[attribute.end():start]
    addresses = ADDRESS.findall(header)
    if len(addresses) != 1 or int(addresses[0], 16) != int(rva, 16) or TOKEN.search(header):
        raise ValueError('Original token/address association differs: ' + token)
    cursor, depth = start + 1, 1
    while depth and cursor < len(text):
        depth += (text[cursor] == '{') - (text[cursor] == '}')
        cursor += 1
    if depth:
        raise ValueError('Unterminated reviewed body: ' + token)
    lines = textwrap.dedent(text[start + 1:cursor - 1]).strip().splitlines()
    expected = [
        '// Reimplemented token=' + (provenance_token or token) + ' nativeRVA=' + rva + '.',
        '// Evidence: ' + evidence + '.',
    ]
    if lines[:2] != expected:
        raise ValueError('Body provenance comments differ: ' + token)
    statement = '\n'.join(lines[2:]).strip()
    code_tokens(statement)
    return statement, header
