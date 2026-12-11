"""Static recovery data and helpers for RenderStack bounding search."""
import hashlib
from pathlib import Path
import re
import subprocess
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
FILENAME = 'RenderStackStructure/Core/Collections/FastBoundingSearch.cs'
BEHAVIOR = {
    0x1A0C: 'Return the existing hit-index array.',
    0x1A0D: 'Read the current hit count.',
    0x1A0E: 'Clamp logical capacity to at least sixty-four, select inverse-specific finite padding, allocate aligned bound streams and hit storage, fill padded storage and then initialize count to zero.',
    0x1A0F: 'Dispose bound streams before hit storage.',
    0x1A10: 'Reject null destination and destination logical capacity smaller than source capacity. Copy active bounds, pad any prior destination tail, publish count and copy cached hits.',
    0x1A11: 'Return negative one at capacity; otherwise write bounds before incrementing count and returning the old index.',
    0x1A12: 'Reject index outside unsigned count range, then update existing bounds without invalidating cached hits.',
    0x1A13: 'Reject arrays exceeding logical capacity, transpose through WriteAll, pad removed tail and publish count. Preserve stale cached hits.',
    0x1A14: 'Reject invalid unsigned index; move the final record into its slot, pad the old final slot and decrement count.',
    0x1A15: 'Pad the entire stream stride and set count to zero, preserving cached hits.',
    0x1A16: 'Return the existing result slice prefix.',
    0x1A17: 'Clear hit count for empty searches; otherwise reset writer chunk completion, query padded groups and publish hit count after query, then return the result view.',
    0x1A18: 'Empty searches clear hits and return the incoming dependency. Otherwise schedule one job below 65536 items or 32768-item chunks at and above it, with batch size one.',
    0x1A19: 'Publish null output before capacity test. Grow to max(required, wrapped doubled capacity), publish new instance before copying, preserve allocator/inverse mode, copy old data and hits, then dispose the old instance.',
    0x1A1A: 'Return arithmetic right shift by three of wrapped count plus seven.',
    0x1A1B: 'Return 255 for any true inverse flag, otherwise zero.',
    0x1A1C: 'Forward through the retained Burst direct-call dispatcher; its pointer-cache helpers have a separate bounding-burst proof.',
    0x1A1D: 'Forward query arguments through the retained Burst direct-call dispatcher.',
    0x1A1F: 'Process twice the requested eight-record group range as four-record lanes. Form ordered inclusive masks; x-axis all-reject shortcut emits all four lanes for any nonzero inverse mask. Otherwise combine y/z masks, XOR inverse bits and preserve speculative Store4 writes and ascending selected indices.',
    0x1A20: 'Transpose caller-counted AABB records into six bound streams without changing count or padding.',
    0x1A21: 'Shipped managed fallback masks inverse bits to four and calls the outlined SSE kernel, statically compared to QuerySse2. No erased AVX intrinsic expression or compiled Burst implementation is claimed.',
    0x1A22: 'Store both stream pointers and broadcast the point into all eight float lanes using the original v256 constructor API.',
    0x1A24: 'Query the complete group range and publish count after query completion.',
    0x1A25: 'Query one 4096-group chunk into its 32768-index output partition, clamp last group to total groups and forward its count to the hit-writer completion callback.',
    0x1A2C: 'When Burst is enabled, request a function pointer and invoke a nonzero Cdecl pointer; otherwise use the managed writer fallback. Pointer initialization has a separate bounding-burst proof.',
    0x1A33: 'When Burst is enabled, request a function pointer and invoke a nonzero Cdecl pointer; otherwise use the managed query fallback. Pointer initialization has a separate bounding-burst proof.',
}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8',newline='\n')
    if result.returncode:
        raise ValueError(f'verification command failed: {log}')
    return result.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(item) for item in value]
    if isinstance(value, dict):
        return {key: shape(item) for key, item in value.items() if key not in {'token', 'body'}}
    return value


def compare_sse_clone(native):
    def instructions(bodies, predicate):
        return [i for b in sorted(bodies, key=lambda b: int(b['va'], 16)) if predicate(b)
                for i in b['instructions'] if i['mnemonic'] != 'Nop']
    left = instructions(native['nativeBodies'], lambda b: '0x06001A1F' in b['originalTokens'])
    right = instructions(native['dependencyBodies'], lambda b: b['ownerEntryVA'] == '0x184A91990')
    if len(left) != 366 or len(right) != 366:
        raise ValueError('outlined SSE instruction count differs')
    stack = re.compile(r'\[(rsp(?:[+-][0-9A-Fa-f]+h?)?|rax-[0-9A-Fa-f]+h?)\]')
    slots, reverse = {}, {}
    for a, b in zip(left, right):
        aa, bb = stack.findall(a['text']), stack.findall(b['text'])
        if len(aa) != len(bb):
            raise ValueError('outlined SSE operand structure differs')
        for x, y in zip(aa, bb):
            if (x in slots and slots[x] != y) or (y in reverse and reverse[y] != x):
                raise ValueError('outlined SSE stack-slot mapping is inconsistent')
            slots[x], reverse[y] = y, x
    def canonical(instruction, rows, side):
        if instruction['flow'] in ('ConditionalBranch', 'UnconditionalBranch'):
            target = instruction['nearTarget']
            index = next((i for i, row in enumerate(rows) if row['address'] >= target), None)
            if index is None:
                raise ValueError('outlined SSE branch target absent')
            return (instruction['mnemonic'], instruction['flow'], index)
        text = instruction['text']
        if re.fullmatch(r'(sub|add) rsp,[0-9A-Fa-f]+h', text):
            text = text.split(',')[0] + ',STACK_FRAME'
        text = stack.sub(lambda m: '[slot:' + (m[1] if side == 'left' else reverse[m[1]]) + ']', text)
        return instruction['mnemonic'], instruction['flow'], text
    for a, b in zip(left, right):
        if canonical(a, left, 'left') != canonical(b, right, 'right'):
            raise ValueError('outlined SSE instruction operands or CFG differ')
    return {'status': 'passed', 'selectedEntryVA': '0x184A8A830', 'calledOutlinedEntryVA': '0x184A91990',
            'nonNopInstructionsPerBody': len(left), 'branchesCompared': sum(i['flow'] in ('ConditionalBranch', 'UnconditionalBranch') for i in left),
            'stackSlotMapping': slots, 'stackFrameBytes': {'selected': 56, 'outlined': 40},
            'scope': 'Every non-NOP mnemonic, flow kind, non-stack operand and branch target ordinal matches after the explicit consistent one-to-one stack-slot mapping and stack-allocation normalization. This is static equivalence of the two shipped fallback kernels, not compiled Burst proof.'}


def guard_ranges(native):
    binary=Path(native['binary']['path']).read_bytes();metadata=Path(native['metadata']['path']).read_bytes()
    for body in native['nativeBodies']+native['dependencyBodies']:
        raw=bytes.fromhex(body['bytesHex']);offset=body['fileOffset']
        if binary[offset:offset+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=body['sha256'] or int(body['endExclusive'],16)-int(body['va'],16)!=len(raw):
            raise ValueError('retained original native byte range differs')
    for row in native['floatConstants']+[native['signMask']]:
        raw=bytes.fromhex(row['bytesHex']);offset=row['fileOffset']
        if binary[offset:offset+len(raw)]!=raw:raise ValueError('retained native data constant differs')
    for row in native['parameterDefaults']:
        if row['dataIndex']<0:continue
        raw=bytes.fromhex(row['rawBytes']);offset=row['metadataFileOffset']
        if metadata[offset:offset+len(raw)]!=raw:raise ValueError('retained native metadata default differs')
