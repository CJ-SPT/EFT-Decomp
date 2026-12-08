"""Find exact RenderStack native leaf accessors and bind existing source fields.

Only straight-line, fully matched native bytes ending in RET are selected.
This collector does not modify source or infer nontrivial method behavior.
"""
import argparse
from collections import Counter
import json
from pathlib import Path
import re
import struct

from inspect_registration import PE, fingerprint
from inspect_runtime_startup import decode
from inspect_simple_methods import identify, reference_type
from inspect_type_contracts import Contracts

ROOT = Path(__file__).resolve().parents[1]
EXCLUDED = {
    'RenderStackStructure/Utils/GpuCopyRangeBuilder.cs',
    'RenderStackStructure/Utils/GpuCopyRange.cs',
    'RenderStackStructure/Utils/HaltonSeq.cs',
    *('RenderStackStructure/Volumes/'+name+'.cs' for name in (
        'VolumeParameter', 'VolumeLinearParameter', 'VolumeFloat', 'VolumeVector2',
        'VolumeVector4', 'VolumeColor', 'VolumePropertyMask')),
}
TOKEN = re.compile(r'\[Token(?:Attribute)?\s*\(\s*Token\s*=\s*"(0x[0-9a-fA-F]+)"\s*\)\s*\]')
THROW = re.compile(r'(?P<indent>[ \t]*)throw new (?:System\.)?NotImplementedException\("UNRECOVERED IL2CPP BODY dummyToken=(?P<token>0x[0-9A-Fa-f]+)[^"\r\n]*"\);(?P<cr>\r?)')


def normalize(value):
    return f"0x{int(value, 16):08X}"


def source_fields(content):
    result = {}
    for match in TOKEN.finditer(content):
        value = int(match[1], 16)
        if value >> 24 != 4:
            continue
        tail = content[match.end():]
        end = tail.find(";")
        if end < 0 or end > 2048:
            continue
        declaration = tail[:end + 1]
        plain = re.sub(r'\[[^\]]*\]', '', declaration)
        # Initializers belong to construction; only the declared identifier is
        # needed for the separately bound native leaf/field association. Keep
        # rejecting property and method prefixes instead of parsing their RHS.
        if "=" in plain:
            prefix, _, initializer = plain.partition("=")
            if initializer.lstrip().startswith(">"):
                continue
            plain = prefix.rstrip() + ";"
        if "{" in plain or "}" in plain or "=" in plain:
            continue
        name = re.search(r'(?P<name>@?[A-Za-z_][A-Za-z_0-9]*)\s*;\s*$', plain)
        if name and re.search(r'\b(?:public|private|protected|internal)\b', plain):
            result[normalize(match[1])] = name['name']
    return result


def primitive_kind(contracts, description):
    if description['kind'] != 'VALUETYPE':
        return description['kind']
    index = description.get('typeDefinitionIndex')
    if index is None:
        return None
    owner = contracts.tables['typeDefinitions'][index]
    if not owner['bitfield'] & 2:
        return None
    for row in contracts.tables['fields'][max(0, owner['fieldStart']):owner['fieldStart']+owner['field_count']]:
        if row['name'] == 'value__':
            return contracts.describe_type(row['typeIndex'])['kind']
    return None


def storage_matches(contracts, storage, description):
    kind = primitive_kind(contracts, description)
    return ((storage == 'reference' and reference_type(description))
            or (storage == 'I4' and kind in ('I4', 'U4'))
            or (storage == 'U1' and kind in ('BOOLEAN', 'U1'))
            or (storage == 'U2' and kind in ('U2', 'CHAR'))
            or kind == storage)


def collect(project, game, namespace_prefix=None, reviewed=None):
    registration_path = project / 'evidence/registration-feasibility.json'
    registration = json.loads(registration_path.read_text())
    binary = game / 'GameAssembly.dll'
    metadata = game / 'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat'
    if fingerprint(binary)['sha256'] != registration['binary']['sha256'] or fingerprint(metadata)['sha256'] != registration['metadata']['sha256']:
        raise ValueError('native input identities differ from reviewed registration')
    pe = PE(binary)
    header = Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    kinds = {int(value, 16): name for name, value in re.findall(r'IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9A-Fa-f]+)', header.read_text())}
    contracts = Contracts(pe, metadata.read_bytes(), registration, kinds)
    module = contracts.modules['RenderStack.dll']
    image_index = next(i for i, row in enumerate(contracts.meta['images']) if row['name'] == 'RenderStack.dll')
    pointers = pe.offset(int(module['methodPointers'], 16), module['methodPointerCount']*8)
    directory = project / 'src/RenderStack'
    mapping = json.loads((directory/'.unrecovered-methods.json').read_text())
    by_token = {normalize(row['originalToken']): row for row in mapping['methods']}
    cache = {}
    candidates, rejected = [], Counter()
    def source(path):
        if path not in cache:
            resolved = (directory/path).resolve()
            if not resolved.is_relative_to(directory.resolve()):
                raise ValueError('source path escapes assembly directory')
            content = resolved.read_bytes().decode('utf-8-sig')
            throws = {}
            for match in THROW.finditer(content):
                throws.setdefault(normalize(match['token']), []).append(match)
            cache[path] = (content, source_fields(content), throws, fingerprint(resolved))
        return cache[path]
    def exact_type(index):
        row = contracts.types[index]
        return row['kind'], row['byref'], row['unionValue']
    for owner_index, owner in enumerate(contracts.tables['typeDefinitions']):
        if owner['imageIndex'] != image_index or owner['bitfield'] & 1 or owner['genericContainerIndex'] >= 0:
            continue
        if namespace_prefix and not owner['namespace'].startswith(namespace_prefix):
            continue
        if any(char in owner['name'] for char in '<>`'):
            continue
        fields = []
        count = owner['field_count']
        if count:
            offset_pointer = pe.q(contracts.reg_fields['fieldOffsets']['offset'] + owner_index*8)
            offsets = pe.offset(offset_pointer, count*4)
            for local in range(count):
                row = contracts.tables['fields'][owner['fieldStart']+local]
                desc = contracts.describe_type(row['typeIndex'])
                if int(desc['attrs'], 16) & 0x10:
                    continue
                fields.append({**row, 'type': desc, 'nativeOffset': struct.unpack_from('<i', pe.data, offsets+local*4)[0],
                               'fieldOffsetEntryFileOffset': offsets+local*4})
        for index in range(max(0, owner['methodStart']), owner['methodStart']+owner['method_count']):
            method = contracts.tables['methods'][index]
            if method['flags'] & 0x10 or method['genericContainerIndex'] >= 0 or method['parameterCount'] > 1 or method['name'] in ('.ctor', '.cctor'):
                continue
            original_token = f"0x{method['token']:08X}"
            entry = by_token.get(original_token)
            if not entry or (reviewed is None and entry['status'] != 'unrecovered-explicit-throw') or (reviewed is not None and original_token not in reviewed):
                continue
            path = entry.get('primarySourcePath')
            if not path or path in EXCLUDED or set(Path(path).parts) & {'_ExplicitMembers', '_MetadataOnlyIL', '_ExplicitTypes'}:
                continue
            slot = (method['token'] & 0xFFFFFF)-1
            if not 0 <= slot < module['methodPointerCount']:
                raise ValueError('original token exceeds original module slots')
            address = pe.q(pointers+slot*8)
            if not address:
                continue
            offset = pe.offset(address, 32)
            pattern = identify(pe.data[offset:offset+32])
            if not pattern:
                continue
            content, names, throws, source_identity = source(path)
            occurrence = throws.get(normalize(entry['dummyToken']), [])
            existing = None
            if reviewed is not None:
                expression = (r'(?m)^[ \t]*// Reimplemented token='+re.escape(original_token)+r' nativeRVA='+re.escape(f'0x{address-pe.base:X}')+r'\.\r?\n'
                              r'[ \t]*// Evidence: evidence/renderstack-leaf-accessors-recovery\.json\.\r?\n[ \t]*(?P<body>[^\r\n]+;)\r?$')
                occurrences = list(re.finditer(expression, content))
                if len(occurrences) != 1 or occurrence:
                    raise ValueError('reviewed source body is absent/ambiguous: '+original_token)
                position = occurrences[0].start()
                existing = occurrences[0]['body'].strip()
            elif len(occurrence) == 1:
                position = occurrence[0].start()
            else:
                rejected['missing-or-ambiguous-source-marker'] += 1
                continue
            preceding = list(TOKEN.finditer(content[:position]))
            if not preceding or normalize(preceding[-1][1]) != original_token:
                raise ValueError('source original method annotation differs: '+original_token)
            annotations = content[preceding[-1].end():position]
            source_rva = re.search(r'\[Address(?:Attribute)?\([^\]]*?RVA\s*=\s*"(0x[0-9A-Fa-f]+)"', annotations)
            if not source_rva or int(source_rva[1],16) != address-pe.base:
                raise ValueError('source RVA annotation differs from module slot: '+original_token)
            returns = contracts.describe_type(method['returnType'])
            if returns['byref']:
                continue
            statement, field = None, None
            if pattern['kind'] == 'constant':
                if method['parameterCount']:
                    continue
                value = pattern['value']
                if returns['kind'] == 'BOOLEAN' and value in (0, 1):
                    statement = 'return ' + ('true' if value else 'false') + ';'
                elif returns['kind'] in ('I4', 'U4') and pattern['storage'] != 'BOOLEAN':
                    statement = 'return ' + str(value if returns['kind'] == 'I4' else value & 0xFFFFFFFF) + ('u' if returns['kind'] == 'U4' else '') + ';'
                elif reference_type(returns) and value == 0 and pattern['storage'] == 'integer-or-reference':
                    statement = 'return null;'
            else:
                setter = pattern['kind'] == 'field-setter'
                predicate = pattern['kind'] == 'signed-zero-predicate'
                if setter:
                    if method['parameterCount'] != 1 or returns['kind'] != 'VOID' or not re.search(r'\bset\s*\{\s*$', content[:position]):
                        continue
                    parameter = contracts.tables['parameters'][method['parameterStart']]
                    desired_index = parameter['typeIndex']
                elif predicate:
                    if method['parameterCount'] or returns['kind'] != 'BOOLEAN':
                        continue
                    desired_index = None
                else:
                    if method['parameterCount']:
                        continue
                    desired_index = method['returnType']
                matching = [row for row in fields if row['nativeOffset'] == pattern['offset'] and storage_matches(contracts, pattern['storage'], row['type'])
                            and (row['type']['kind'] == 'I4' if desired_index is None else exact_type(row['typeIndex']) == exact_type(desired_index))]
                if len(matching) != 1:
                    rejected['field-owner-offset-type-not-unique'] += 1
                    continue
                field = matching[0]
                field_token = f"0x{field['token']:08X}"
                emitted = names.get(field_token)
                if not emitted:
                    rejected['field-not-readable-in-existing-primary-source'] += 1
                    continue
                if setter and int(field['type']['attrs'], 16) & 0x20:
                    continue
                field = {**field, 'token': field_token, 'sourceName': emitted, 'storageKind': primitive_kind(contracts, field['type'])}
                statement = 'this.'+emitted+' = value;' if setter else 'return this.'+emitted+(' <= 0;' if predicate else ';')
            if statement is None:
                continue
            if existing is not None and existing != statement:
                raise ValueError('reviewed source no longer matches native leaf semantics: '+original_token)
            end = offset+pattern['length']
            candidates.append({'assembly': 'RenderStack', 'declaringType': (owner['namespace']+'.' if owner['namespace'] else '')+owner['name'],
                'typeDefinitionIndex': owner_index, 'methodIndex': index, 'method': method['name'], 'originalToken': original_token,
                'dummyToken': normalize(entry['dummyToken']), 'sourceFile': path, 'sourceBefore': source_identity,
                'native': {'va': f'0x{address:X}', 'rva': f'0x{address-pe.base:X}', 'fileOffset': offset, 'bytesHex': pe.data[offset:end].hex(), 'length': pattern['length']},
                'pattern': pattern, 'returnType': returns, 'field': field, 'statement': statement, 'status': 'native-reviewed-proposal'})
    return pe, {'schemaVersion': 1, 'scope': 'Ordinary instance leaf bodies in selected game source; excluded generic/struct/compiler owners.',
                'binary': fingerprint(binary), 'metadata': fingerprint(metadata), 'registration': fingerprint(registration_path),
                'inspector': fingerprint(Path(__file__)),
                'sourceInputs': [fingerprint(path) for path in [Path(__file__), project/'tools/inspect_simple_methods.py',
                    project/'tools/inspect_type_contracts.py', project/'tools/inspect_registration.py', project/'tools/inspect_metadata107.py',
                    project/'tools/inspect_runtime_startup.py', header, game/'BepInEx/core/Iced.dll', project/'config/source-scope.json']],
                'namespacePrefix': namespace_prefix, 'candidates': candidates,
                'summary': {'candidates': len(candidates), 'sourceFiles': len({row['sourceFile'] for row in candidates}),
                            'patterns': dict(Counter(row['pattern']['kind'] for row in candidates)), 'rejections': dict(rejected)}}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--namespace-prefix')
    parser.add_argument('--verify', type=Path, help='Rebind every published recovered leaf to the current original artifacts and actual source.')
    args = parser.parse_args()
    proof = json.loads(args.verify.read_text()) if args.verify else None
    selected = {row['originalToken']: row for row in proof['methods']} if proof else None
    pe, report = collect(ROOT, ROOT.parent.parent, args.namespace_prefix, selected)
    if proof:
        if {row['originalToken'] for row in report['candidates']} != selected.keys():
            raise ValueError('one or more published leaf recoveries cannot be rebound')
        for row in report['candidates']:
            original = selected[row['originalToken']]
            current_field = row.get('field')
            expected_field = original.get('field')
            if bool(current_field) != bool(expected_field):
                raise ValueError('published field/body association changed')
            if current_field and any(current_field[key] != expected_field[key] for key in ('token','sourceName','nativeOffset','storageKind')):
                raise ValueError('published field metadata/source binding changed')
            for current, recorded in [(row['dummyToken'], original['dummyToken']), (row['methodIndex'], original['methodIndex']),
                (row['sourceFile'], original['sourceFile']), (row['statement'], original['statement']),
                (row['native']['rva'], original['nativeRva']), (row['native']['bytesHex'], original['bytesHex'])]:
                if current != recorded:
                    raise ValueError('published native/member/source association changed')
    output = ROOT / 'out/renderstack-leaf-accessors'
    output.mkdir(parents=True, exist_ok=True)
    ranges = sorted({(int(row['native']['va'], 16), int(row['native']['va'], 16)+row['native']['length'], 0) for row in report['candidates']})
    decoded, path, helper = decode(pe, ranges, output/'native', ROOT.parent.parent/'BepInEx/core/Iced.dll')
    by_address = {job['address']:job['instructions'] for job in decoded}
    for begin, end, _ in ranges:
        instructions = by_address[begin]
        if not instructions or sum(item['length'] for item in instructions) != end-begin or instructions[-1]['flow'] != 'Return' or any(item['flow']!='Next' for item in instructions[:-1]):
            raise ValueError('selected native body is not a complete straight-line instruction stream ending in RET')
    report['decoderOutput'] = fingerprint(path)
    report['decoderHelper'] = fingerprint(helper)
    report['decodedUniqueBodies'] = len(decoded)
    if not proof:
        (output/'candidates.json').write_text(json.dumps(report, indent=2)+'\n')
    print(json.dumps(report['summary']))
    if proof:
        print('PUBLISHED_LEAF_NATIVE_SOURCE_BINDINGS_OK methods='+str(len(selected)))


if __name__ == '__main__':
    main()
