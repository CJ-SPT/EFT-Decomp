"""Compile actual promoted leaf statements in isolated verification fixtures."""
import hashlib
import json
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT/'tools'))
from inspect_renderstack_leaf_accessors import TOKEN, normalize, source_fields

SCALARS = {'BOOLEAN': 'bool', 'U1': 'byte', 'I1': 'sbyte', 'U2': 'ushort', 'I2': 'short',
           'CHAR': 'char', 'I4': 'int', 'U4': 'uint', 'I8': 'long', 'U8': 'ulong', 'R4': 'float', 'R8': 'double',
           'STRING': 'string', 'SZARRAY': 'object[]', 'CLASS': 'object', 'OBJECT': 'object', 'GENERICINST': 'object'}


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def fixture_type(row, returns=False):
    field = row.get('field')
    if returns and row['pattern']['kind'] == 'signed-zero-predicate':
        return 'bool'
    if returns and row['pattern']['kind'] == 'field-setter':
        return 'void'
    if field and field['kind'] == 'VALUETYPE':
        return 'LeafEnum_'+field['storageKind']
    return SCALARS[row['returnKind'] if returns else field['kind']]


def main():
    proof_path = ROOT/'evidence/renderstack-leaf-accessors-recovery.json'
    proof = json.loads(proof_path.read_text())
    directory = ROOT/'src/RenderStack'
    sources = {}
    for identity in proof['sourceFiles']:
        relative = identity['sourceFile']
        path = (directory/relative).resolve()
        if not path.is_relative_to(directory.resolve()) or digest(path) != identity['afterSha256']:
            raise ValueError('Promoted source changed: '+relative)
        text = path.read_bytes().decode('utf-8-sig')
        sources[relative] = (text, source_fields(text))
    lines = ['// TEST FIXTURES ONLY. Bodies below are extracted from actual promoted game source.',
             '// Fixture fields/types provide isolated scalar/reference memory, not game implementations.',
             'namespace GameAssembly.LeafVerification {']
    enum_kinds = sorted({row['field']['storageKind'] for row in proof['methods'] if row.get('field') and row['field']['kind']=='VALUETYPE'})
    lines += ['public enum LeafEnum_'+kind+' : '+SCALARS[kind]+' { Zero = 0 }' for kind in enum_kinds]
    manifest = []
    for index, row in enumerate(proof['methods']):
        text, fields = sources[row['sourceFile']]
        expression = (r'(?m)^[ \t]*// Reimplemented token='+re.escape(row['originalToken'])+r' nativeRVA='+re.escape(row['nativeRva'])+r'\.\r?\n'
                      r'[ \t]*// Evidence: evidence/renderstack-leaf-accessors-recovery\.json\.\r?\n[ \t]*(?P<body>[^\r\n]+;)\r?$')
        matches = list(re.finditer(expression, text))
        if len(matches) != 1 or matches[0]['body'].strip() != row['statement']:
            raise ValueError('Promoted statement differs: '+row['originalToken'])
        previous = list(TOKEN.finditer(text[:matches[0].start()]))
        if not previous or normalize(previous[-1][1]) != row['originalToken']:
            raise ValueError('Original method Token annotation differs: '+row['originalToken'])
        name = 'NativeLeafCase'+str(index)+'__'
        field = row.get('field')
        field_name = field['sourceName'] if field else None
        while name == (field_name or '').lstrip('@'):
            name += '_'
        invoke, guard = '__InvokeRecoveredLeaf', '__UnrelatedState'
        while invoke == (field_name or '').lstrip('@'):
            invoke += '_'
        while guard == (field_name or '').lstrip('@'):
            guard += '_'
        lines.append('public sealed class '+name+' {')
        lines.append('public int '+guard+' = 0x13579BDF;')
        if field:
            if fields.get(field['token']) != field_name:
                raise ValueError('Original field Token/name association differs: '+row['originalToken'])
            lines.append('public '+fixture_type(row)+' '+field_name+';')
        args = fixture_type(row)+' value' if row['pattern']['kind']=='field-setter' else ''
        lines.append('public '+fixture_type(row, True)+' '+invoke+'('+args+') { '+matches[0]['body'].strip()+' }')
        raw = None
        if field and field['storageKind']=='BOOLEAN':
            raw = '__BooleanRaw'
            while (field_name or '').lstrip('@').startswith(raw):
                raw += '_'
            lines.append('public void '+raw+'Write(byte bits) { global::System.Runtime.CompilerServices.Unsafe.As<bool, byte>(ref this.'+field_name+') = bits; }')
            lines.append('public byte '+raw+'Read() { return global::System.Runtime.CompilerServices.Unsafe.As<bool, byte>(ref this.'+field_name+'); }')
            if row['pattern']['kind']=='field-setter':
                lines.append('public void '+raw+'Invoke(byte bits) { bool value = false; global::System.Runtime.CompilerServices.Unsafe.As<bool, byte>(ref value) = bits; this.'+invoke+'(value); }')
            else:
                lines.append('public byte '+raw+'Invoke() { bool value = this.'+invoke+'(); return global::System.Runtime.CompilerServices.Unsafe.As<bool, byte>(ref value); }')
        lines.append('}')
        manifest.append({**row, 'fixtureType': 'GameAssembly.LeafVerification.'+name, 'invoke': invoke, 'guard': guard, 'rawBoolean': raw})
    lines.append('}')
    output = ROOT/'out/renderstack-leaf-accessors/verification'
    output.mkdir(parents=True, exist_ok=True)
    (output/'RecoveredLeaves.g.cs').write_text('\n'.join(lines)+'\n')
    (output/'fixtures.json').write_text(json.dumps(manifest, indent=2)+'\n')
    print('ACTUAL_LEAF_STATEMENTS_EXTRACTED methods='+str(len(manifest)))


if __name__ == '__main__':
    main()
