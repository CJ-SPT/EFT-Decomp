"""Read original VolumeValue<T>.Current readonly return/property attributes.

Pass the already bound inspect_type_contracts.Contracts and RenderStack image.
This helper performs no writes or target execution. It preserves exact metadata
range identities while decoding constructor references and empty argument lists.
"""
import hashlib
import struct

from inspect_type_contracts import compressed_uint


def collect_current_readonly_attributes(contracts, image):
    metadata = contracts.metadata
    tables = contracts.tables
    if image['name'] != 'RenderStack.dll':
        raise ValueError('Readonly attribute reader requires the original RenderStack image')
    owners = [(i, tables['typeDefinitions'][i]) for i in
              range(image['typeStart'], image['typeStart'] + image['typeCount'])
              if tables['typeDefinitions'][i]['namespace'] == 'RenderStackStructure.Core'
              and tables['typeDefinitions'][i]['name'] == 'VolumeValue`1']
    if len(owners) != 1:
        raise ValueError('Original VolumeValue<T> owner is absent or ambiguous')
    owner_index, owner = owners[0]
    properties = [(i, tables['properties'][i]) for i in
                  range(owner['propertyStart'], owner['propertyStart'] + owner['property_count'])
                  if tables['properties'][i]['name'] == 'Current']
    if len(properties) != 1:
        raise ValueError('Original Current property is absent or ambiguous')
    property_index, prop = properties[0]
    if prop['token'] != 0x1700094E or not 0 <= prop['get'] < owner['method_count'] or prop['set'] != -1:
        raise ValueError('Original Current property/getter association differs')
    # Serialized property accessors are local indices within their owning type.
    method_index = owner['methodStart'] + prop['get']
    method = tables['methods'][method_index]
    return_contract = contracts.describe_type(method['returnType'])
    if (method_index != 124426 or method['token'] != 0x060019C9
            or method['name'] != 'get_Current' or method['declaringType'] != owner_index
            or method['returnParameterToken'] != 0x08001116
            or return_contract['kind'] != 'VAR' or not return_contract['byref']):
        raise ValueError('Original Current return/member identity differs')
    ranges = contracts.meta['sections']['attributeDataRanges']
    data = contracts.meta['sections']['attributeData']
    wanted = {method['returnParameterToken'], prop['token']}
    selected = {}
    getter_has_range = False
    for index in range(image['customAttributeStart'], image['customAttributeStart'] + image['customAttributeCount']):
        table_offset = ranges['offset'] + index * 8
        token, start = struct.unpack_from('<II', metadata, table_offset)
        if token == method['token']:
            getter_has_range = True
        if token not in wanted:
            continue
        if token in selected or index + 1 >= ranges['count']:
            raise ValueError('Readonly attribute owner is duplicated or lacks an end range')
        end = struct.unpack_from('<II', metadata, table_offset + 8)[1]
        if not 0 <= start < end <= data['size']:
            raise ValueError('Readonly attribute payload extent is invalid')
        offset = data['offset'] + start
        blob = metadata[offset:data['offset'] + end]
        count, cursor = compressed_uint(blob, 0)
        if count != 1 or cursor + 4 > len(blob):
            raise ValueError('Readonly owner must have exactly one bounded attribute')
        encoded = struct.unpack_from('<I', blob, cursor)[0]
        cursor += 4
        ctor_index = (encoded & 0x1FFFFFFE) >> 1
        if encoded >> 29 != 3 or not encoded & 1 or not 0 <= ctor_index < len(tables['methods']):
            raise ValueError('Readonly constructor is not an encoded method definition')
        ctor = tables['methods'][ctor_index]
        declaring = tables['typeDefinitions'][ctor['declaringType']]
        if (ctor_index != 113024 or ctor['name'] != '.ctor' or ctor['parameterCount'] != 0
                or declaring['namespace'] != 'System.Runtime.CompilerServices'
                or declaring['name'] != 'IsReadOnlyAttribute'):
            raise ValueError('Readonly attribute constructor identity differs')
        counts = []
        for _ in range(3):
            value, cursor = compressed_uint(blob, cursor)
            counts.append(value)
        if counts != [0, 0, 0] or cursor != len(blob):
            raise ValueError('Readonly attribute has unexpected arguments or trailing bytes')
        selected[token] = {
            'ownerToken': f'0x{token:08X}', 'rangeIndex': index,
            'rangeTableFileOffset': table_offset, 'dataStart': start, 'dataEndExclusive': end,
            'metadataFileOffset': offset, 'sizeBytes': len(blob), 'rawBytes': blob.hex(),
            'sha256': hashlib.sha256(blob).hexdigest(),
            'encodedConstructorIndex': f'0x{encoded:08X}', 'constructorMethodIndex': ctor_index,
            'constructorDeclaringTypeDefinitionIndex': ctor['declaringType'],
            'constructor': declaring['namespace'] + '.' + declaring['name'] + '::.ctor',
            'constructorArgumentCount': counts[0], 'namedFieldCount': counts[1], 'namedPropertyCount': counts[2]}
    if set(selected) != wanted or getter_has_range:
        raise ValueError('Original return/property readonly attribute coverage differs')
    return {'scope': 'Original metadata readonly attributes on the Current return parameter and property; no native execution.',
            'metadataSha256': hashlib.sha256(metadata).hexdigest(),
            'typeDefinitionIndex': owner_index, 'propertyIndex': property_index,
            'propertyToken': f"0x{prop['token']:08X}", 'getterMethodIndex': method_index,
            'getterMethodToken': f"0x{method['token']:08X}", 'returnTypeContract': return_contract,
            'getterMethodHasAttributeRange': False,
            'returnParameter': selected[method['returnParameterToken']], 'property': selected[prop['token']],
            'conclusion': 'Both the original return parameter and property explicitly carry IsReadOnlyAttribute. An extracted DLL signature lacking its readonly return modifier is incomplete metadata evidence.'}
