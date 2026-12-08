"""Read the original creation path's bounded MSVC FH4 exception contract.

Format: https://github.com/light-tech/MSCpp/blob/master/include/msvc/ehdata4_export.h
This accepts only the observed non-separated one-try/one-handler shape.
"""
import hashlib
import struct
from inspect_runtime_startup import decode


def inspect_creation_catch(pe, contracts, output, iced):
    begin, end, unwind = pe.function(0x184B50810)
    regions = []

    def retain(offset, size, role):
        raw = pe.data[offset:offset + size]
        if len(raw) != size:
            raise ValueError('truncated FH4 metadata region')
        regions.append({'role': role, 'fileOffset': offset, 'sizeBytes': size,
            'bytesHex': raw.hex(), 'sha256': hashlib.sha256(raw).hexdigest()})

    def compressed(cursor):
        first = pe.data[cursor]
        length = (1 if first & 1 == 0 else 2 if first & 3 == 1
                  else 3 if first & 7 == 3 else 4 if first & 15 == 7 else 5)
        raw = pe.data[cursor:cursor + length]
        if len(raw) != length:
            raise ValueError('truncated FH4 compressed integer')
        value = (int.from_bytes(raw, 'little') >> length if length < 5
                 else int.from_bytes(raw[1:], 'little'))
        return value, cursor + length

    u = pe.offset(unwind, 4)
    version_flags, _, codes, _ = struct.unpack_from('<BBBB', pe.data, u)
    if version_flags != 0x19:
        raise ValueError('original creation function EH flags differ')
    pointer = u + 4 + ((codes + 1) // 2) * 4
    handler_rva, info_rva = struct.unpack_from('<II', pe.data, pointer)
    retain(u, pointer + 8 - u, 'unwind codes, handler RVA and FuncInfo4 pointer')
    f = pe.offset(pe.base + info_rva, 13)
    if pe.data[f] != 0x38:
        raise ValueError('unsupported FH4 function header')
    unwind_map, try_map, ip_map = struct.unpack_from('<iii', pe.data, f + 1)
    retain(f, 13, 'FH4 function info')
    cursor = pe.offset(pe.base + try_map)
    start = cursor
    count, cursor = compressed(cursor)
    low, cursor = compressed(cursor)
    high, cursor = compressed(cursor)
    catch_high, cursor = compressed(cursor)
    handlers = struct.unpack_from('<i', pe.data, cursor)[0]
    cursor += 4
    if count != 1 or (low, high, catch_high) != (0, 0, 1):
        raise ValueError('original typed catch scope differs')
    retain(start, cursor - start, 'single FH4 try block')
    cursor = pe.offset(pe.base + handlers)
    start = cursor
    count, cursor = compressed(cursor)
    header = pe.data[cursor]
    cursor += 1
    adjectives, cursor = compressed(cursor)
    type_rva = struct.unpack_from('<i', pe.data, cursor)[0]
    cursor += 4
    catch_object, cursor = compressed(cursor)
    catch_rva = struct.unpack_from('<i', pe.data, cursor)[0]
    cursor += 4
    continuation, cursor = compressed(cursor)
    if count != 1 or header != 0x17 or adjectives != 8 or catch_object != 0x40:
        raise ValueError('original FH4 handler shape differs')
    if pe.base + catch_rva != 0x185AA5840 or begin + continuation != 0x184B50A8F:
        raise ValueError('original catch filter/continuation differs')
    retain(start, cursor - start, 'single FH4 handler descriptor')
    type_offset = pe.offset(pe.base + type_rva, 16)
    name_end = pe.data.index(0, type_offset + 16, type_offset + 128)
    type_name = pe.data[type_offset + 16:name_end].decode('ascii')
    if type_name != '.?AUIl2CppExceptionWrapper@@':
        raise ValueError('native catch wrapper RTTI differs')
    retain(type_offset, name_end + 1 - type_offset, 'native wrapper RTTI descriptor')
    cursor = pe.offset(pe.base + ip_map)
    start = cursor
    count, cursor = compressed(cursor)
    if count > 32:
        raise ValueError('unexpected creation IP/state map size')
    ip, states = begin, []
    for _ in range(count):
        delta, cursor = compressed(cursor)
        encoded_state, cursor = compressed(cursor)
        ip += delta
        states.append({'va': f'0x{ip:X}', 'state': encoded_state - 1})
    retain(start, cursor - start, 'FH4 instruction/state map')
    wrapper = pe.function(pe.base + catch_rva)
    decoded, _, helper = decode(pe, [wrapper], output, iced)
    offset = pe.offset(wrapper[0], wrapper[1] - wrapper[0])
    retain(offset, wrapper[1] - wrapper[0], 'managed type-filter catch funclet')
    slot = 0x187333BE0
    encoded = pe.q(pe.offset(slot, 8))
    kind, index = (encoded >> 29) & 7, (encoded & 0x1fffffff) >> 1
    if encoded >> 32 or not encoded & 1 or kind not in (1, 2):
        raise ValueError('catch filter type slot encoding differs')
    caught = contracts.describe_type(index)
    if caught.get('name') != 'MissingDependencyException' or caught.get('namespace') != '':
        raise ValueError('managed catch filter type differs')
    parent = contracts.tables['typeDefinitions'][caught['typeDefinitionIndex']]['declaringTypeIndex']
    caught_owner = contracts.describe_type(parent)
    if (caught_owner.get('name') != 'RenderStackVolumeProperty'
            or caught_owner.get('namespace') != 'RenderStackStructure.Volumes'):
        raise ValueError('managed catch type owner differs')
    retain(pe.offset(slot, 8), 8, 'original managed catch-type usage slot')
    return {'entryVA': f'0x{begin:X}', 'handlerVA': f'0x{pe.base + handler_rva:X}',
        'catchFuncletVA': f'0x{pe.base + catch_rva:X}',
        'catchContinuationVA': f'0x{begin + continuation:X}',
        'nativeCatchType': type_name, 'managedCaughtType': caught,
        'managedCaughtTypeOwner': caught_owner,
        'managedTypeUsageSlot': {'va': f'0x{slot:X}', 'encoded': f'0x{encoded:X}',
            'kind': kind, 'index': index},
        'tryLowState': low, 'tryHighState': high, 'catchHighState': catch_high,
        'instructionStates': states, 'rawRegions': regions,
        'catchFuncletInstructions': decoded[0]['instructions'], 'decoderHelper': str(helper),
        'formatReference': 'https://github.com/light-tech/MSCpp/blob/master/include/msvc/ehdata4_export.h',
        'interpretation': 'Native EH catches Il2CppExceptionWrapper by reference; its filter checks the original managed MissingDependencyException type, continues into the cache/error handler when compatible, and rethrows other managed exceptions.',
        'limitations': ['Static native EH and type-filter facts only; no original exception path was executed.',
            'Compatibility/rethrow helper roles are inferred from retained filter control flow and the original managed type slot.']}
