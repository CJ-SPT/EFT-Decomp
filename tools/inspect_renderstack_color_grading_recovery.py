"""Native-backed full color-grading closure proof, static originals only."""
import ast,copy,hashlib,json,re,struct,subprocess,sys,xml.etree.ElementTree as ET
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_runtime_startup import StartupPE
from inspect_metadata107 import read_header,determine_widths,schemas,make_struct
from inspect_registration import METADATA_FIELDS
from inspect_type_contracts import constant_value as scalar_constant_value
from inspect_renderstack_color_grading import collect,validate_fragments,bind_icall_caches,CANONICAL_ICALLS,constant_value
from inspect_renderstack_color_grading_apis import collect_required_apis,check_apis
from inspect_renderstack_color_grading_contracts import read_contracts,compare_contracts,negative_guards as declaration_guards
from inspect_renderstack_registered_types import guard_registered_types
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_color_grading import BODIES,SOURCES,INITIALIZERS,FIELD_INITIALIZERS,NATIVE,PROOF
from recover_renderstack_volumes import member_body,normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-color-grading/VerifyRenderStackColorGrading.csproj'
FIELD_ALIASES={'0x04000597':('<0>__Normalize','_003C0_003E__Normalize')}
TYPE_ALIASES={'0x020000B2':('<>O','_003C_003EO')}

def shape(value):
    if isinstance(value,list):return[shape(v)for v in value]
    if isinstance(value,dict):return{k:shape(v)for k,v in value.items()if k not in {'token','body'}}
    return value


def run(command,log):
    result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(result.stdout+result.stderr,encoding='utf-8',newline='\n')
    if result.returncode:raise ValueError('Verification failed: '+str(log)+'\n'+result.stdout+result.stderr)
    return result.stdout

def readers(paths):
    pending=list(paths);found=set()
    while pending:
        p=pending.pop().resolve()
        if p in found:continue
        found.add(p)
        for node in ast.walk(ast.parse(p.read_text(encoding='utf-8-sig'))):
            names=[node.module]if isinstance(node,ast.ImportFrom)else[n.name for n in node.names]if isinstance(node,ast.Import)else[]
            for name in names:
                candidate=ROOT/'tools'/((name or '').split('.')[0]+'.py')
                if candidate.is_file()and candidate.resolve()not in found:pending.append(candidate)
    return sorted(found)

def type_name(contract):
    if contract['kind']=='GENERICINST':name=type_name(contract['definition'])+'<'+','.join(type_name(t)for t in contract['arguments'])+'>'
    elif contract['kind']=='SZARRAY':name=type_name(contract['element'])+'[]'
    elif 'declaringType'in contract:name=type_name(contract['declaringType'])+'/'+contract['name']
    elif 'name'in contract:name=(contract.get('namespace','')+'.'if contract.get('namespace')else '')+contract['name']
    else:raise ValueError('Unbound selected native type '+str(contract))
    return name+('&'if contract.get('byref')else '')


def body_normalized(value):
    return re.sub(r',(?=})','',normalized(value))

def number(value):return int(value,0)if isinstance(value,str)else value


def consumed_json(record):
    raw=Path(record['path']).read_bytes()
    if hashlib.sha256(raw).hexdigest()!=record['sha256']:raise ValueError('Retained artifact changed at consumption')
    return json.loads(raw.decode('utf-8-sig'))


def guard_raw(native):
    """Return (entry fragments, checked byte-range count, layout/dispatch evidence)."""
    binary_path = Path(native['binary']['path'])
    pe = StartupPE(binary_path)
    binary = pe.data
    metadata = Path(native['metadata']['path']).read_bytes()
    if hashlib.sha256(binary).hexdigest() != native['binary']['sha256'] or hashlib.sha256(metadata).hexdigest() != native['metadata']['sha256']:
        raise ValueError('Original module/metadata identity differs')
    registration = consumed_json(native['registration'])
    if registration['binary']['sha256'] != native['binary']['sha256'] or registration['metadata']['sha256'] != native['metadata']['sha256']:
        raise ValueError('Frozen registration input identity differs')
    fields = registration['metadataRegistrationCandidates'][0]['fields']
    generic_pointers = registration['codeRegistrationCandidates'][0]['fields']['genericMethodPointers']
    sections = read_header(metadata); widths, _ = determine_widths(sections, fields['types']['count'])
    metadata_schemas = schemas(widths)
    def metadata_row(table, index):
        decoder, names = make_struct(metadata_schemas[table], widths); section = sections[table]
        if not 0 <= index < section['count'] or section['size'] != section['count'] * decoder.size:
            raise ValueError('Original metadata table index/stride differs')
        result = {}
        for (name, kind), value in zip(names, decoder.unpack_from(metadata, section['offset'] + index * decoder.size)):
            result[name] = -1 if kind.startswith('@') and value == (1 << (8 * widths[kind[1:]])) - 1 else value
        return result
    def metadata_string(index):
        section = sections['strings']; begin = section['offset'] + index
        end = metadata.find(b'\0', begin, section['offset'] + section['size'])
        if not 0 <= index < section['size'] or end < 0:
            raise ValueError('Original metadata name outside string section')
        return metadata[begin:end].decode('utf-8')
    images = [metadata_row('images', i) for i in range(sections['images']['count'])]
    modules = {m['name']: m for m in registration['codeRegistrationCandidates'][0]['modules']}
    checked = 0

    def raw(row, data=binary, offset='fileOffset', key='bytesHex', digest='sha256'):
        nonlocal checked
        value = bytes.fromhex(row[key]); position = row[offset]
        if not isinstance(position, int) or position < 0 or position + len(value) > len(data) or data[position:position + len(value)] != value:
            raise ValueError('Retained original byte range differs: ' + str((position, key)))
        if digest in row and hashlib.sha256(value).hexdigest() != row[digest]:
            raise ValueError('Retained original range digest differs')
        if value and offset == 'fileOffset' and 'va' in row and pe.offset(number(row['va']), len(value)) != position:
            raise ValueError('Original range virtual/file address association differs')
        if key == 'bytesHex' and 'endExclusive' in row and number(row['endExclusive']) - number(row['va']) != len(value):
            raise ValueError('Retained original code extent differs')
        checked += 1
        return value

    def pointer(position, target):
        nonlocal checked
        if not isinstance(position, int) or position < 0 or position + 8 > len(binary) or struct.unpack_from('<Q', binary, position)[0] != number(target):
            raise ValueError('Original method/registration pointer differs')
        checked += 1

    metadata_registration = registration['metadataRegistrationCandidates'][0]
    for index, (name, stride) in enumerate(METADATA_FIELDS):
        position = pe.offset(number(metadata_registration['va']), 128) + index * 16
        count, target = struct.unpack_from('<QQ', binary, position)
        if count != fields[name]['count'] or target != number(fields[name]['pointer']) or (count and pe.offset(target, count * stride) != fields[name]['fileOffset']):
            raise ValueError('Original metadata registration count/table pointer differs')
        checked += 1
    code_registration = registration['codeRegistrationCandidates'][0]
    count, target = struct.unpack_from('<QQ', binary, pe.offset(number(code_registration['va']), 32) + 16)
    if count != generic_pointers['count'] or target != number(generic_pointers['pointer']) or pe.offset(target, count * 8) != generic_pointers['fileOffset']:
        raise ValueError('Original generic method pointer registration differs')
    checked += 1

    def scalar(row, kind):
        value = raw(row, metadata, offset='metadataFileOffset', key='rawBytes', digest='unused')
        if row.get('dataIndex', -1) >= 0 and row['metadataFileOffset'] != sections['fieldAndParameterDefaultValueData']['offset'] + row['dataIndex']:
            raise ValueError('Original constant data-index association differs')
        kinds = {'I4': 8, 'U4': 9, 'R4': 12, 'R8': 13, 'BOOLEAN': 2,'STRING':14}
        decoded, end = constant_value(value, 0, kinds[kind])
        if end != len(value) or (struct.pack('<f', decoded) != struct.pack('<f', row['value']) if kind == 'R4' else decoded != row['value']):
            raise ValueError('Original constant decoded value differs')

    retained = {k: consumed_json(native[k]) for k in ['retainedNativeAnalysis', 'retainedSupportAnalysis', 'retainedCallBindings', 'retainedExceptionAnalysis']}
    bodies = retained['retainedNativeAnalysis']; support = retained['retainedSupportAnalysis']; calls = retained['retainedCallBindings']
    validate_fragments(bodies, {number(r['targetVA']) for r in native['externalTailTransfers']})
    validate_fragments(support)
    icalls = native['internalCallBindings']; dependencies = native['mathDependencies']
    for row in bodies + support + retained['retainedExceptionAnalysis'] + [native['noNormalReturnHelper']] + icalls['nativeWrapperRegions'] + icalls['keys'] + native['selectedDataConstants'] + dependencies['initialRegions']+dependencies['nativeRegions']+dependencies['dataConstants']+native['textureConstructorBoundaries']['initialRegions']+native['textureConstructorBoundaries']['nativeRegions']:
        raw(row)
    for row in native['nativeContainers'] + dependencies['initialRegions']+dependencies['nativeRegions']+dependencies['dataConstants']+native['textureConstructorBoundaries']['initialRegions']+native['textureConstructorBoundaries']['nativeRegions']:
        if 'unwindBytesHex' in row:
            function = pe.function(number(row.get('ownerEntryVA', row['va'])))
            if not function or not function[2] or pe.offset(function[2]) != row['unwindFileOffset']:
                raise ValueError('Original code-to-unwind pointer association differs')
            raw(row, offset='unwindFileOffset', key='unwindBytesHex', digest='unused')
    for context in native['exceptionContracts']:
        # The selected original methods currently have no language-handler EH.
        # Refuse a changed schema rather than silently dropping handler tables.
        raise ValueError('New render-color-correction language-handler EH requires an explicit raw table guard: ' + str(context))

    mappings = [m for body in bodies for m in body['mappings']] + calls['direct'] + calls['generic']
    for row in mappings:
        pointer(row['pointerFileOffset'], row.get('nativeVA', row.get('va')))
        method_index = row.get('methodDefinitionIndex', row.get('methodIndex'))
        declaration = metadata_row('methods', method_index); owner = metadata_row('typeDefinitions', declaration['declaringType'])
        if row['method'] != metadata_string(declaration['nameIndex']):
            raise ValueError('Original called method definition/name differs')
        owner_name = metadata_string(owner['nameIndex']); namespace = metadata_string(owner['namespaceIndex'])
        if ('type' in row and row['type'] not in {owner_name, namespace + '.' + owner_name}) or ('namespace' in row and row['namespace'] != namespace):
            raise ValueError('Original called method declaring type identity differs')
        image = next(im for im in images if im['typeStart'] <= declaration['declaringType'] < im['typeStart'] + im['typeCount'])
        image_name = metadata_string(image['nameIndex'])
        if 'image' in row and row['image'] != image_name:
            raise ValueError('Original called method image owner differs')
        if 'methodSpecBytesHex' not in row:
            position = pe.offset(number(modules[image_name]['methodPointers'])) + ((declaration['token'] & 0xFFFFFF) - 1) * 8
            if row['pointerFileOffset'] != position:
                raise ValueError('Original called module token-to-pointer association differs')
            continue
        spec = raw(row, offset='methodSpecFileOffset', key='methodSpecBytesHex', digest='unused')
        mapping = raw(row, offset='genericMappingFileOffset', key='genericMappingBytesHex', digest='unused')
        method, class_inst, method_inst = struct.unpack('<iii', spec)
        spec_index, pointer_index, invoker, adjustor = struct.unpack('<iiii', mapping)
        registered_index=row.get('genericMethodPointerIndex',(row['pointerFileOffset']-generic_pointers['fileOffset'])//8)
        if method != row.get('methodDefinitionIndex', row.get('methodIndex')) or spec_index != row['methodSpecIndex'] or pointer_index != registered_index:
            raise ValueError('Original generic method/spec/mapping association differs')
        if row['methodSpecFileOffset'] != fields['methodSpecs']['fileOffset'] + spec_index * 12 or row['pointerFileOffset'] != generic_pointers['fileOffset'] + pointer_index * 8:
            raise ValueError('Original generic table/pointer index differs')
        if (row['genericMappingFileOffset'] - fields['genericMethodTable']['fileOffset']) % 16:
            raise ValueError('Original generic mapping row is unaligned')
        if 'invokerIndex' in row and (invoker, adjustor) != (row['invokerIndex'], row['adjustorIndex']):
            raise ValueError('Original generic invoker/adjustor differs')
        for label, index in [('class', class_inst), ('method', method_inst)]:
            arguments = row.get(label + 'Arguments', row.get('typeArguments' if label == 'class' else 'methodArguments', []))
            if index < 0:
                if arguments:
                    raise ValueError('Arguments supplied for absent generic instantiation')
                continue
            position = fields['genericInsts']['fileOffset'] + index * 8
            if not 0 <= index < fields['genericInsts']['count']:
                raise ValueError('Generic instantiation index exceeds original table')
            instance = struct.unpack_from('<Q', binary, position)[0]; pointer(position, instance)
            inst_offset = pe.offset(instance, 16)
            count, types_pointer = struct.unpack_from('<I4xQ', binary, inst_offset)
            if count != len(arguments):
                raise ValueError('Original generic argument count differs')
            for i, argument in enumerate(arguments):
                argument_pointer = struct.unpack_from('<Q', binary, pe.offset(types_pointer, count * 8) + i * 8)[0]
                expected_pointer = struct.unpack_from('<Q', binary, fields['types']['fileOffset'] + argument['index'] * 8)[0]
                if argument_pointer != expected_pointer:
                    raise ValueError('Original generic argument type pointer differs')
                pointer(pe.offset(types_pointer, count * 8) + i * 8, expected_pointer)

    for usage in native['metadataUsageSlots']:
        value = number(usage['encoded']); position = pe.offset(number(usage['va']), 8)
        pointer(position, value)
        if usage['kind'] != value >> 29 or usage['index'] != (value & 0x1FFFFFFE) >> 1 or not value & 1:
            raise ValueError('Original metadata usage kind/index/tag differs')
    for api in native['mathDependencies']['apis']:
        m=metadata_row('methods',api['methodIndex']);owner=metadata_row('typeDefinitions',m['declaringType'])
        image=next(im for im in images if im['typeStart']<=m['declaringType']<im['typeStart']+im['typeCount']);module=modules[metadata_string(image['nameIndex'])]
        position=pe.offset(number(module['methodPointers']))+((m['token']&0xFFFFFF)-1)*8
        if position!=api['pointerFileOffset']or api['originalToken']!=f"0x{m['token']:08X}"or api['returnTypeContract']['index']!=m['returnType']or api['name']!=metadata_string(m['nameIndex'])or api['owner']!=metadata_string(owner['namespaceIndex'])+'.'+metadata_string(owner['nameIndex']):raise ValueError('Original numeric API metadata/module declaration association differs')
        raw(api,offset='pointerFileOffset',key='pointerBytesHex',digest='unused');pointer(position,api['nativeVA'])
    context_module=pe.offset(number(modules['RenderStack.dll']['va']),96)
    range_count,range_pointer,definition_count,definition_pointer=struct.unpack_from('<QQQQ',binary,context_module+64)
    range_offset=pe.offset(range_pointer,range_count*12);definition_offset=pe.offset(definition_pointer,definition_count*16)
    if native['genericContexts']:raise ValueError('Selected non-generic declarations unexpectedly have RGCTX ranges')
    for context in native['genericContexts']:
        if context['moduleRangePointerFileOffset']!=context_module+72 or context['moduleDefinitionPointerFileOffset']!=context_module+88:raise ValueError('Original RGCTX module registration pointer owner differs')
        if not range_offset<=context['rangeFileOffset']<range_offset+range_count*12 or(context['rangeFileOffset']-range_offset)%12:raise ValueError('Original RGCTX range registration position differs')
        raw(context, offset='rangeFileOffset', key='rangeBytesHex', digest='unused')
        for name in ['moduleRangePointer','moduleDefinitionPointer']:
            raw(context,offset=name+'FileOffset',key=name+'BytesHex',digest='unused')
        token,start,count=struct.unpack('<Iii',bytes.fromhex(context['rangeBytesHex']))
        if token!=int(context['originalToken'],16)or count!=len(context['entries'])or not 0<=start<=start+count<=definition_count:raise ValueError('Original RGCTX range owner/arity differs')
        for slot,entry in enumerate(context['entries']):
            if entry['slot']!=slot or entry['definitionFileOffset']!=definition_offset+(start+slot)*16:raise ValueError('Original RGCTX definition slot/address differs')
            value=raw(entry,offset='definitionFileOffset',key='definitionBytesHex')
            kind,data_va=struct.unpack('<I4xQ',value)
            index=struct.unpack_from('<i',binary,pe.offset(data_va,4))[0]
            checked+=1
            if(kind,index)!=(entry['kind'],entry['index']):raise ValueError('Original RGCTX kind/index pointer differs')
            if kind in(1,2)and entry['type']['index']!=index:raise ValueError('Original RGCTX type index differs')
            if kind==3:
                mi,ci,mii=struct.unpack_from('<iii',binary,fields['methodSpecs']['fileOffset']+index*12)
                checked+=1
                if mi!=entry['method']['methodIndex']:raise ValueError('Original RGCTX MethodSpec target differs')

    inherited_slots=[]
    for t in native['declarations']:
        original_type=metadata_row('typeDefinitions',t['typeDefinitionIndex'])
        if any(t[k]!=original_type[k]for k in original_type):raise ValueError('Selected original type row differs')
        table=t['fieldOffsetTableEvidence'];values=raw(table)
        raw(table,offset='registrationPointerFileOffset',key='registrationPointerBytesHex',digest='unused')
        if table['registrationPointerFileOffset']!=fields['fieldOffsets']['fileOffset']+t['typeDefinitionIndex']*8:raise ValueError('Selected original field registration row differs')
        pointer(table['registrationPointerFileOffset'],table['va'])
        if list(struct.unpack('<'+'i'*len(t['fields']),values))!=[f['nativeOffset']for f in t['fields']]:raise ValueError('Selected original field offsets differ')
        for f in t['fields']:
            original_field=metadata_row('fields',f['fieldIndex'])
            if any(f[k]!=original_field[k]for k in original_field):raise ValueError('Selected original field row differs')
            if 'default'in f:
                scalar(f['default'],'I4'if t['bitfield']&2 else f['typeContract']['kind'])
        for m in t['methods']:
            original_method=metadata_row('methods',m['methodIndex'])
            if any(m[k]!=original_method[k]for k in original_method):raise ValueError('Selected original method row/slot differs')
        # Enum inherited slots/interface offsets describe the SDK's underlying
        # Int32 cast class; they are retained without promoting BCL methods.
        for section_name,start,count,stride in [('vtableMethods',t['vtableStart'],t['vtable_count'],4),('interfaceOffsets',t['interfaceOffsetsStart'],t['interface_offsets_count'],8)]:
            if not count:continue
            position=sections[section_name]['offset']+start*stride;value=metadata[position:position+count*stride]
            row={'metadataFileOffset':position,'bytesHex':value.hex(),'sha256':hashlib.sha256(value).hexdigest(),'section':section_name,'ownerToken':f"0x{t['token']:08X}"}
            raw(row,metadata,offset='metadataFileOffset');inherited_slots.append(row)
    defaults_by_parameter={r['parameterIndex']:r for r in (metadata_row('parameterDefaultValues',i)for i in range(sections['parameterDefaultValues']['count']))}
    for t in native['declarations']:
        for m in t['methods']:
            for i,p in enumerate(m['parameters']):
                actual=metadata_row('parameters',m['parameterStart']+i);checked+=1
                if any(p[k]!=actual[k]for k in actual)or p['name']!=metadata_string(actual['nameIndex']):raise ValueError('Original parameter token/type/name association differs')
            if m['genericContainerIndex']<0:continue
            container=metadata_row('genericContainers',m['genericContainerIndex']);checked+=1
            if container!=m['genericContainer']:raise ValueError('Original method generic container bytes differ')
            for g in m['genericParameters']:
                actual=metadata_row('genericParameters',g['genericParameterIndex']);checked+=1
                if any(g[k]!=actual[k]for k in actual)or g['name']!=metadata_string(actual['nameIndex']):raise ValueError('Original generic parameter metadata differs')
                width=widths['typeIndex'];position=sections['genericParameterConstraints']['offset']+g['constraintsStart']*width
                values=[int.from_bytes(metadata[position+i*width:position+(i+1)*width],'little')for i in range(g['constraintsCount'])];checked+=1
                if values!=[c['index']for c in g['constraints']]:raise ValueError('Original generic constraint type indices differ')
    for row in native['parameterDefaults']:
        actual=defaults_by_parameter.get(row['parameterIndex']);checked+=1
        method=next(m for t in native['declarations']for m in t['methods']if f"0x{m['token']:08X}"==row['originalMethodToken'])
        param_index=row['parameterIndex']-method['parameterStart']
        if not actual or any(row[k]!=actual[k]for k in actual)or not 0<=param_index<len(method['parameters']):raise ValueError('Original parameter default row/owner association differs')
        parameter=method['parameters'][param_index]
        if parameter['name']!=row['parameter']or f"0x{parameter['token']:08X}"!=row['originalParameterToken']or parameter['typeContract']!=row['parameterType']:raise ValueError('Original parameter default token/type association differs')
        if row['dataIndex']==-1:
            if row['value']is not None or row['rawBytes']or row['metadataFileOffset']is not None:raise ValueError('Original known-null default has fabricated data address')
        elif row['dataIndex']<0:raise ValueError('Unreviewed negative default sentinel')
        else:scalar(row,row['constantType']['kind'])
    for enum in native['engineEnumLiterals']:
        for row in enum['values']:scalar(row,'I4')
    for api in native['externalApiContracts']:
        raw(api['declaringTypeRecord'],metadata,offset='metadataFileOffset')
        raw(api['metadataMethodRecord'],metadata,offset='metadataFileOffset')
        if api['metadataMethodRecord']['index']!=api['methodIndex']or api['metadataMethodRecord']['table']!='methods':raise ValueError('Original external API metadata index differs')
        m=metadata_row('methods',api['methodIndex'])
        if any(api[k]!=m[k]for k in m):raise ValueError('Original external API method row differs')
        if 'nativeEntry'in api:
            entry=api['nativeEntry'];raw(entry,offset='pointerFileOffset',key='pointerBytesHex',digest='unused');pointer(entry['pointerFileOffset'],entry['va'])
    for layout in native['externalLayouts']:
        ti=layout['typeDefinitionIndex'];table=layout['fieldOffsetTable'];values=raw(table)
        raw(layout['typeRecord'],metadata,offset='metadataFileOffset')
        for entry in [table,layout['sizeRecord']]:raw(entry,offset='registrationPointerFileOffset',key='registrationPointerBytesHex',digest='unused')
        if table['registrationPointerFileOffset']!=fields['fieldOffsets']['fileOffset']+ti*8 or layout['sizeRecord']['registrationPointerFileOffset']!=fields['typeDefinitionsSizes']['fileOffset']+ti*8:raise ValueError('Original SDK layout registration association differs')
        if list(struct.unpack('<'+'i'*len(layout['fields']),values))!=[f['nativeOffset']for f in layout['fields']]:raise ValueError('Original SDK field offset table differs')
        raw(layout['sizeRecord'])
        for f in layout['fields']:
            raw(f['metadataRecord'],metadata,offset='metadataFileOffset');actual=metadata_row('fields',f['fieldIndex'])
            if any(f[k]!=actual[k]for k in actual)or f['name']!=metadata_string(actual['nameIndex']):raise ValueError('Original SDK layout field metadata identity differs')
    for row in native['externalApiParameterDefaultRows']:
        raw(row['metadataRow'],metadata,offset='metadataFileOffset');actual=metadata_row('parameterDefaultValues',row['metadataRow']['index'])
        if any(row[k]!=actual[k]for k in actual):raise ValueError('Original external parameter default metadata row differs')
        if row['dataIndex']==-1:
            if row['value']is not None or row['rawBytes']or row['metadataFileOffset']is not None:raise ValueError('Known-null external default representation differs')
        else:
            value=raw(row,metadata,offset='metadataFileOffset',key='rawBytes',digest='unused')
            pointer_position=fields['types']['fileOffset']+row['typeIndex']*8;type_pointer=struct.unpack_from('<Q',binary,pointer_position)[0]
            kind=(struct.unpack_from('<I',binary,pe.offset(type_pointer,16)+8)[0]>>16)&255;decoded,end=constant_value(value,0,kind)
            if end!=len(value)or decoded!=row['value']or row['metadataFileOffset']!=sections['fieldAndParameterDefaultValueData']['offset']+row['dataIndex']:raise ValueError('External parameter default decoded data/index differs')
    if {int(k['va'],16)for k in icalls['keys']}!=set(CANONICAL_ICALLS)or bind_icall_caches(bodies,icalls)!=native['internalCallCacheBindings']:raise ValueError('Exact color-correction ICALL/cache identity replay differs')
    for key in icalls['keys']:
        api=key['canonicalOriginalApi'];expected=CANONICAL_ICALLS[int(key['va'],16)]
        matches={(w['registeredEntryVA'],m['methodIndex'])for w in key['registeredWrapperMatches']for m in w['methods']if(m['declaringType'],m['method'])==expected}
        if(api['declaringType'],api['method'])!=expected or matches!={(key['canonicalWrapperEntryVA'],api['methodIndex'])}:raise ValueError('Exact canonical color-correction API/wrapper association differs')
        pointer(api['pointerFileOffset'],key['canonicalWrapperEntryVA'])
        cache=next(r for r in native['internalCallCacheBindings']if r['lookupStringVA']==key['va'])
        if key['canonicalWrapperEntryVA']not in {r['ownerEntryVA']for r in cache['registeredWrapperLookupSites']}:raise ValueError('Canonical color-correction wrapper lacks cache/resolver/dispatch closure')
    return bodies,checked,{'status':'passed','originalVirtualInterfaceRows':inherited_slots,'canonicalIcalls':8,
        'scope':'Current raw module/generic registrations, metadata identities/defaults/slots, complete caller/support/wrapper/texture constructor/numeric data and cache closures; inherited BCL slots and external engine/BCL implementations are not new game-body claims.'}


def source_field_identifiers(text):
    # Bound each logical declaration first. Tooltip text contains semicolons;
    # remove complete attributes before finding the declaration terminator.
    tokens=list(re.finditer(r'\[Token\(Token = "(0x[0-9A-Fa-f]+)"\)\]',text));result={}
    for index,match in enumerate(tokens):
        token=int(match[1],16)
        if token>>24!=4:continue
        tail=text[match.end():tokens[index+1].start()if index+1<len(tokens)else len(text)]
        plain=re.sub(r'\[[^\]]*\]','',tail);end=plain.find(';')
        if end<0:continue
        declaration=plain[:end+1].split('=',1)[0].rstrip().rstrip(';').rstrip()
        if '('in declaration or '{'in declaration or not re.search(r'\b(public|private|internal|protected)\b',declaration):continue
        name=re.search(r'([A-Za-z_][A-Za-z_0-9]*)$',declaration)
        if name:result[f'0x{token:08X}']=name[1]
    return result


def validate_source(native,texts):
    method_owners={m['token']:(t,m)for t in native['declarations']for m in t['methods']}
    bodies=consumed_json(native['retainedNativeAnalysis'])
    def entries(method):
        return{int(b['ownerEntryVA'],16)-0x180000000 for b in bodies if any(x['methodDefinitionIndex']==method['methodIndex']for x in b['mappings'])}
    addresses=[]
    for low,(name,expected)in BODIES.items():
        token=0x06000000|low;text=texts[name];begin,start,end=member_body(text,token);lines=text[start+1:end-1].strip().splitlines()
        if[l.strip()for l in lines[:2]]!=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.',f'// Evidence: {PROOF}.']or body_normalized('\n'.join(lines[2:]))!=body_normalized(expected):raise ValueError('Reviewed color-correction body/provenance differs: '+hex(token))
        annotation=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[begin:start]);registered=entries(method_owners[token][1])
        if not annotation or int(annotation[1],16)not in registered:raise ValueError('Source Address/original native entry association differs')
        addresses.append({'originalToken':f'0x{token:08X}','sourceRva':annotation[1]})
    leaf=consumed_json(identity(ROOT/'evidence/renderstack-leaf-accessors-recovery.json'))
    old_tokens=set(method_owners)-{0x06000000|low for low in BODIES}- {0x06000000|low for low in INITIALIZERS}
    if len(old_tokens)!=15:raise ValueError('Exact retained leaf inventory differs')
    for token in old_tokens:
        rows=[m for m in leaf['methods']if int(m['originalToken'],16)==token]
        if len(rows)!=1:raise ValueError('Prior reviewed leaf token binding absent or ambiguous')
        row=rows[0];t,m=method_owners[token];name=t['name'];text=texts[name];begin,start,end=member_body(text,token)
        lines=text[start+1:end-1].strip().splitlines();annotation=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[begin:start])
        if row['declaringType']!=t['logicalTypeName']or row['methodIndex']!=m['methodIndex']or row['sourceFile']!=SOURCES[name]or not annotation or int(annotation[1],16)!=int(row['nativeRva'],16)or int(annotation[1],16)not in entries(m):raise ValueError('Prior leaf logical/source/native association differs')
        if[l.strip()for l in lines[:2]]!=[f'// Reimplemented token=0x{token:08X} nativeRVA={annotation[1]}.','// Evidence: evidence/renderstack-leaf-accessors-recovery.json.']or body_normalized('\n'.join(lines[2:]))!=body_normalized(row['statement']):raise ValueError('Prior reviewed leaf body/marker changed')
        matched=[b for b in bodies if int(b['va'],16)-0x180000000==int(row['nativeRva'],16)]
        raw=bytes.fromhex(row['bytesHex'])
        if not matched or not any(bytes.fromhex(b['bytesHex']).startswith(raw)for b in matched):raise ValueError('Prior reviewed leaf original raw body differs')
        field=next(f for f in t['fields']if f['token']==int(row['field']['token'],16))
        if(field['name'],field['nativeOffset'])!=(row['field']['name'],row['field']['nativeOffset']):raise ValueError('Prior reviewed leaf original field differs')
        addresses.append({'originalToken':f'0x{token:08X}','sourceRva':annotation[1],'priorLeaf':True})
    field_rows=[]
    for name,text in texts.items():
        owners=[t for t in native['declarations']if t['name']==name or t['name']=='<>O'and t['logicalTypeName'].rsplit('/',1)[0].rsplit('.',1)[-1]==name]
        expected={f"0x{f['token']:08X}":FIELD_ALIASES.get(f"0x{f['token']:08X}",(f['name'],f['name']))[1]for t in owners for f in t['fields']}
        if name=='ECorrectionMode':
            expected={k:v for k,v in expected.items()if v!='value__'}
            actual={}
            for field_token,field_name in expected.items():
                if re.search(r'\[Token\(Token = "0x0*'+format(int(field_token,16),'X')+r'"\)\]\s*'+field_name+r'\s*,',text):actual[field_token]=field_name
        else:actual=source_field_identifiers(text)
        if actual!=expected:raise ValueError('Exact original source field Token/identifier association differs: '+name)
        for t in owners:
            for f in t['fields']:
                if f['name']=='value__':continue
                part=re.search(r'\[Token\(Token = "0x0*'+format(f['token'],'X')+r'"\)\]([^\[]*(?:\[(?!Token\()[^\]]*\][^\[]*)*)',text)
                offsets=re.findall(r'FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)',part[1])if part else[]
                literal=bool(int(f['typeContract']['attrs'],16)&0x40)
                expected_offset=f['nativeOffset']-(16 if t['bitfield']&1 and not int(f['typeContract']['attrs'],16)&0x10 else 0)
                if literal:
                    if offsets:raise ValueError('Literal constant acquired a source field offset')
                elif len(offsets)!=1 or int(offsets[0],16)!=expected_offset:raise ValueError('Original native boxed/source field offset differs')
                field_rows.append({'originalToken':f"0x{f['token']:08X}",'name':expected[f"0x{f['token']:08X}"],'nativeOffset':f['nativeOffset'],'sourceOffset':None if literal else expected_offset})
        if 'UNRECOVERED IL2CPP BODY'in text:raise ValueError('Selected original source body remains unresolved')
    for low,(name,fields)in INITIALIZERS.items():
        text=texts[name];token=0x06000000|low;registered=entries(method_owners[token][1])
        marker=re.findall(r'// Original initializer token=0x'+format(token,'08X')+r' nativeRVA=(0x[0-9A-Fa-f]+); field initializers preserve BeforeFieldInit\.',text)
        if len(marker)!=1 or int(marker[0],16)not in registered or 'static '+name+'()'in text:raise ValueError('Implicit initializer original Token/RVA/representation differs')
        for field,literal in fields.items():
            if text.count('private static readonly int '+field+' = Shader.PropertyToID("'+literal+'");')!=1:raise ValueError('Exact Shader property initializer differs')
        addresses.append({'originalToken':f'0x{token:08X}','sourceRva':marker[0],'implicitInitializer':True})
    for name,fields in FIELD_INITIALIZERS.items():
        for field,value in fields.items():
            if not re.search(r'\b'+re.escape(field)+r'\s*=\s*'+re.escape(value)+r';',texts[name]):raise ValueError('Exact profile/effect field initializer differs')
    return{'status':'passed','sourceMethodAddresses':addresses,'sourceFields':field_rows,'retainedPriorLeaves':15,'implicitInitializers':1}


def native_contracts(native,bodies):
    if native['summary']!={'types':8,'methods':51,'fields':82,'genericMappings':0,'nativeEntryBodies':51,'nativeFragmentRanges':53}or native['parameterDefaults']or native['exceptionContracts']:raise ValueError('Exact color-grading native inventory/EH/defaults differs')
    sites=bind_icall_caches(bodies,native['internalCallBindings'])
    if sites!=native['internalCallCacheBindings']:raise ValueError('Exact selected ICALL cache/resolver/dispatch differs')
    usages={int(u['va'],16):u for u in native['metadataUsageSlots']};seen=[]
    method=next(m for t in native['declarations']for m in t['methods']if m['token']==0x060004E9)
    code=sorted([i for b in bodies if any(m['methodDefinitionIndex']==method['methodIndex']for m in b['mappings'])for i in b['instructions']],key=lambda i:i['address'])
    for index,i in enumerate(code):
        if i.get('nearTarget')!=0x1854BF930:continue
        literal=next((usages[j['memoryAddress']]['literal']for j in reversed(code[:index])if j.get('memoryAddress')in usages and'literal'in usages[j['memoryAddress']]),None)
        store=next((j for j in code[index+1:index+6]if re.fullmatch(r'mov \[rdx(?:\+[0-9A-F]+h?)?\],eax',j['text'])),None)
        if not store:raise ValueError('Native shader-ID publication differs')
        offset=re.search(r'\+([0-9A-F]+)h?',store['text']);seen.append((literal,int(offset[1],16)if offset else 0))
    if seen!=[(literal,index*4)for index,literal in enumerate(INITIALIZERS[0x4E9][1].values())]:raise ValueError('Exact native shader-ID literal/order/field differs')
    layouts={t['name']:t for t in native['externalLayouts']}
    for name,size,fields in [('UnityEngine.Vector3',(28,12),{'x':16,'y':20,'z':24}),('UnityEngine.Vector4',(32,16),{'x':16,'y':20,'z':24,'w':28}),('UnityEngine.Color',(32,16),{'r':16,'g':20,'b':24,'a':28})]:
        layout=layouts[name];actual={f['name']:f['nativeOffset']for f in layout['fields']}
        if struct.unpack_from('<II',bytes.fromhex(layout['sizeRecord']['bytesHex']))!=size or any(actual.get(k)!=v for k,v in fields.items()):raise ValueError('Original SDK numeric layout differs')
    public=next(a for a in native['textureConstructorBoundaries']['apis']if a['methodIndex']==151289);internal=next(a for a in native['textureConstructorBoundaries']['apis']if a['methodIndex']==151288)
    if len(public['parameters'])!=5 or public['parameters'][3]['typeContract']['kind']!='I4'or public['flags']&7!=6 or internal['flags']&7!=3:raise ValueError('Original public integer-mip texture API bridge differs')
    code=[i for b in native['textureConstructorBoundaries']['nativeRegions']if b['ownerEntryVA']==public['nativeVA']for i in b['instructions']]
    if sum(i.get('nearTarget')==int(internal['nativeVA'],16)for i in code)!=1:raise ValueError('Public texture API does not bind exact underlying eight-argument constructor')
    return{'status':'passed','canonicalIcalls':8,'selectedIcallSites':sum(len(r['selectedCallerLookupSites'])for r in sites),'shaderInitializers':seen,'numericApiDeclarations':len(native['mathDependencies']['apis']),'numericClosedFragments':len(native['mathDependencies']['nativeRegions']),'sdkLayouts':len(layouts),'texturePublicApiToken':public['originalToken'],'textureAllocationApiToken':internal['originalToken'],'scope':'Original selected complete CFGs and exact cache/key/wrapper associations; scalar constants, named numeric/equality/hash wrappers, original SDK layouts and integer-mip texture wrapper route. Engine/runtime implementations remain explicit test boundaries.'}


def recheck(rows):
    for row in rows:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Grading input changed: '+row['path'])


def extra_guards(original,recovered,native,texts,bodies,api_path,out):
    passed=[]
    def rejects(label,action):
        try:action()
        except(ValueError,KeyError,IndexError,StopIteration,struct.error):passed.append({'name':label,'status':'passed'});return
        raise ValueError('Grading negative accepted '+label)
    for label,name,before,after in[
        ('source RVA','ColorCorrection','RVA = "0x4AA3820"','RVA = "0x4AA49D0"'),
        ('prior leaf marker','ColorCorrectionProfile','evidence/renderstack-leaf-accessors-recovery.json.','evidence/wrong.json.'),
        ('curve callback array snapshot','ColorCorrection','Color[] pixels = _curvePixels;','Color[] pixels = null;'),
        ('curve upload flags','ColorCorrection','_curvesTexture.Apply(false, false);','_curvesTexture.Apply(true, false);'),
        ('grading snapshot','ColorCorrection','ColorCorrectionSettings current = _value.Current;','ref readonly ColorCorrectionSettings current = ref _value.Current;'),
        ('LUT failure before clamps','ColorCorrectionSettings','Color correction LUT is missing','Wrong LUT failure'),
        ('live curve hash length','ColorCorrectionHelper','i < curve.length','i < 1'),
        ('profile default','ColorCorrectionProfile','_contrast = 1f','_contrast = 0f'),
    ]:
        if before not in texts[name]:raise ValueError('Source negative anchor absent: '+label)
        changed=dict(texts);changed[name]=changed[name].replace(before,after);rejects(label,lambda:validate_source(native,changed))
    for key,value in [('kind','I4'),('attrs','0x0001'),('byref',True),('index',0)]:
        n=copy.deepcopy(native);m=next(m for t in n['declarations']for m in t['methods']if m['token']==0x060004EF);m['returnTypeContract'][key]=value;rejects('fresh native descriptor '+key,lambda:guard_registered_types(n))
    n=copy.deepcopy(native);method=next(m for t in n['declarations']for m in t['methods']if m['token']==0x060004EF);method['returnType']=next(m['returnType']for t in n['declarations']for m in t['methods']if m['token']==0x060004F4);rejects('native metadata return index backlink',lambda:guard_registered_types(n))
    n=copy.deepcopy(native);n['internalCallBindings']['keys'][0]['canonicalOriginalApi']['method']='Alias';rejects('canonical ICALL identity',lambda:guard_raw(n))
    n=copy.deepcopy(native);n['internalCallCacheBindings'][0]['matchedCacheVA']='0x0';rejects('shared ICALL cache',lambda:native_contracts(n,bodies))
    n=copy.deepcopy(native);n['selectedDataConstants'][0]['bytesHex']='00'*len(bytes.fromhex(n['selectedDataConstants'][0]['bytesHex']));rejects('raw scalar constant',lambda:guard_raw(n))
    n=copy.deepcopy(native);n['externalLayouts'][0]['fields'][0]['nativeOffset']+=4;rejects('SDK field offset registration',lambda:guard_raw(n))
    required=consumed_json(identity(api_path))
    for label,change in[
        ('SDK API caller token',lambda a:a['apis'][0]['requiredSourceCalls'][0].__setitem__('callerOriginalToken','0x06000000')),
        ('SDK field caller token',lambda a:a['fields'][0]['requiredSourceCalls'][0].__setitem__('callerOriginalToken','0x06000000')),
        ('SDK field flags',lambda a:a['fields'][0].__setitem__('flags',0)),
        ('SDK method flags',lambda a:a['apis'][0].__setitem__('flags',0)),
        ('native-backed null default flags',lambda a:next(p for r in a['apis']if r['originalToken']=='0x0600129E'for p in r['parameters']if p['name']=='prop').__setitem__('flags',0)),
    ]:
        changed=copy.deepcopy(required);change(changed);path=out/(label.replace(' ','-')+'.json');path.write_text(json.dumps(changed)+'\n',encoding='utf-8',newline='\n');rejects(label,lambda:check_apis(native,path))
    record=identity(api_path);record['sha256']='0'*64;rejects('consumed identity',lambda:consumed_json(record))
    return passed


def permanent_inputs():
    paths=readers([Path(__file__),ROOT/'tools/inspect_renderstack_color_grading.py',ROOT/'tools/recover_renderstack_color_grading.py'])
    paths+=[ROOT/PROJECT,ROOT/'Directory.Build.props',ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/inspect_renderstack_color_grading_apis.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'evidence/registration-feasibility.json',ROOT/'evidence/renderstack-leaf-accessors-recovery.json',ROOT/'src/RenderStack/.type-reference-map.json',GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll']
    paths+=[p for p in (ROOT/'tools/verify-renderstack-color-grading').glob('*')if p.is_file()]
    paths+=[ROOT/'tools/verify-renderstack-camera-resources'/name for name in ['Fixtures.cs','CameraFixtures.cs','RenderUtilsFixtures.cs']]+[ROOT/'tools/verify-renderstack-color-correction/Fixtures.cs']
    for item in ET.parse(ROOT/PROJECT).getroot().iter('Compile'):paths.append((ROOT/PROJECT).parent/item.attrib['Include'])
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    paths+=[header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h',header.parent/'vm-utils/BlobReader.cpp',header.parent/'utils/MemoryRead.cpp']
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule','mscorlib','RenderStack']:paths.append(GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'))
    paths+=[ROOT/'out/animation-reference-inputs'/name for name in ['Il2CppDummyDll.dll','UnityEngine.CoreModule.dll','UnityEngine.AnimationModule.dll','reference-provenance.json']]
    return sorted(set(p.resolve()for p in paths))


def main():
    out=ROOT/'out/renderstack-color-grading/final';out.mkdir(parents=True,exist_ok=True)
    before=[identity(p)for p in permanent_inputs()];captured={r['path']:r for r in before}
    native=collect();native_id=identity(ROOT/NATIVE)
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]+[native['internalCallBindings']['completeWrapperDecoder']]+native['mathDependencies']['decoderInputs']+native['textureConstructorBoundaries']['decoderInputs']
    bodies,raw_count,raw_evidence=guard_raw(native);types=guard_registered_types(native);native_checks=native_contracts(native,bodies)
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()};source=validate_source(native,texts);runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'-c',config,'--verbosity','quiet'],log);match=re.search(r'^RENDERSTACK_COLOR_GRADING_OK checks=(\d+)$',output,re.M)
        if not match:raise ValueError('Focused actual-source behavioral marker absent')
        runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    assembly=ROOT/'out/managed/VerifyRenderStackColorGrading/Release/net9.0/GameAssembly.RenderStackColorGrading.Verification.dll'
    original,recovered,contract_inputs=read_contracts(out,native,assembly);contract=compare_contracts(original,recovered,native)
    apis=collect_required_apis(assembly,out,native);guards=declaration_guards(original,recovered,native);guards['guards']+=extra_guards(original,recovered,native,texts,bodies,Path(apis['requiredApiEvidence']['path']),out)
    methods=[]
    for token in sorted({0x06000000|low for low in BODIES}|{0x06000000|low for low in INITIALIZERS}):
        binding=next(m for m in contract['nativeOriginalMethodBindings']if m['originalToken']==f'0x{token:08X}');t=next(t for t in native['declarations']if any(m['token']==token for m in t['methods']));m=next(m for m in t['methods']if m['token']==token)
        name=t['name'];ranges=[b for b in bodies if any(r['methodDefinitionIndex']==m['methodIndex']for r in b['mappings'])]
        if not ranges:raise ValueError('New original method lacks a registered native body')
        methods.append({**binding,'method':m['name'],'sourceFile':SOURCES[name],'nativeRvas':sorted({f'0x{int(b["ownerEntryVA"],16)-0x180000000:X}'for b in ranges}),'nativeBodies':[{k:b[k]for k in ['va','rva','ownerEntryVA','endExclusive','fileOffset','sha256']}for b in ranges],'status':'managed-verified'})
    if len(methods)!=36:raise ValueError('Exact new-only36 body inventory differs')
    reviewed=[]
    for t in native['declarations']:
        name='ColorCorrection'if t['name']=='<>O'else t['name'];reviewed.append({'declaringType':t['logicalTypeName'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':SOURCES[name],'fieldCount':t['field_count'],'methodCount':t['method_count'],'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
    final_inputs=before+generated+[native_id]+contract_inputs+apis['inputs']+[apis['requiredApiEvidence']]
    recheck(final_inputs);guard_raw(native);guard_registered_types(native);validate_source(native,texts);compare_contracts(original,recovered,native);check_apis(native,Path(apis['requiredApiEvidence']['path']));recheck(final_inputs)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'Full remaining color-grading family closure:36 new bodies,15 unchanged prior leaves,8 complete logical types in7 source files. Frozen RgbCurves is linked actual dependency only and never repromoted.','binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_id,'proofTool':captured[str(Path(__file__).resolve())],'methods':methods,'reviewedTypes':reviewed,'sourceFiles':[{'sourceFile':path,'sha256':captured[str((ROOT/'src/RenderStack'/path).resolve())]['sha256']}for path in SOURCES.values()],
        'counts':{'newMethods':36,'completeTypes':8,'declarationTypes':8,'declarationMethods':51,'fields':82,'properties':23,'retainedPriorLeaves':15,'nativeEntries':51,'nativeFragments':53,'actualSourceFiles':14,'languageHandlerEhContexts':0,'unknownSelectedBodies':0},
        'contractComparison':{'status':'passed',**contract,'consumedInputs':contract_inputs},'registeredTypes':types,'nativeContracts':native_checks,'nativeRawContracts':raw_evidence,'sourceContracts':source,'requiredApiContracts':apis,'mutationGuards':guards,'currentRawRangesChecked':raw_count+types['checkedRawRanges'],'generatedInputs':generated,
        'managedVerification':{'project':PROJECT,'runs':runs,'sourceInputs':before,'fixtureBoundary':'Fourteen actual game files execute together:seven selected, frozen RgbCurves, actual VolumeValue<T>, generic profile/base, IImageEffect/RenderResult and full RenderStackUtils. External Unity object/material/propertyblock/texture/curve/command/math and ImageEffectContext/CameraPurpose are explicit recording/value/failure boundaries. Fixture preparation only derives external fixtures and never adapts game source.'},
        'verificationInputConsistency':'All transitive tools/writer/contract/API/descriptor readers, actual source/project/tests/fixture templates/generated external fixtures/props, original PE/metadata/registration/SDK/game/DummyDLL/Cecil/Iced/runtime headers and annotation preparation inputs are hashed before collection. Every consumed DLL/reader/JSON is byte-bound before parsing and all identities are checked after managed and negative tests, then again immediately after final raw/type/source/Cecil/API replay. Publication source/proof hashes use pre-captured immutable rows. Mutable unrecovered ledgers are never hashed.',
        'reviewDecisions':['Current settings copy precedes propertyblock.Clear and mode dispatch; invalid modes throw parameterless ArgumentOutOfRangeException after Clear. All three wheel vectors upload whenever grading is nonneutral, including UseWheels=false.','Dirty flags clear at observed points: currentDirty before Current access, curvesDirty only after successful Apply(false,false). Curve values remain unclamped; each sample captures its array before callbacks while green/blue and the next sample reread live fields. Upload captures texture/array before width/height; Apply rereads the texture field.','LUT liveness validation precedes all normalization writes. Settings use raw LUT/RGB identities, scalar/Color typed NaN equality and exact component-wise Vector4.Equals semantics. Curve hashing uses initial-length seed, live loop length, unchecked multiply31 and original float hash canonicalization.','Three distinct Linear profile curves and all defaults publish before generic/base construction. Value/current subscription precedes material allocation; material publication precedes propertyblock construction. Dispose clears value events, destroys material then current texture and finally clears only pixel storage.'],
        'limitations':['No original native/client/engine/GPU code executes; no shader output, complete Unity implementation, native ABI or arbitrary concurrency claim.','AnimationCurve interpolation, engine allocation/graphics/liveness and frame context are explicit controlled boundaries. Host CLR float equality/hash behavior is tested against original scalar/bit contracts for selected values, not claimed equivalent to the entire original CLR.','Numeric fixtures retain selected scalar clamp/max/Approximately and vector/color comparison contracts. Approximately uses the explicitly selected nonflush subnormal floor; original FP/MXCSR mode, dynamic Mathf initialization, signaling-NaN payloads and full SDK runtime equivalence remain unclaimed. Original numeric wrappers/class-init/field/table context is retained separately.','Selected original methods have no language-handler EH. Meaningful failure/reentry tests preserve observed partial effects without inventing cleanup; external runtime exception and initialization machinery remain boundaries.','Only one compiler cache type/field alias, one implicit12-ID initializer and the enum value__ token use documented narrow representation exceptions. All original method/type/field flags/defaults/attributes remain exact.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':'passed','newMethods':36,'completeTypes':8,'checksPerConfiguration':runs[0]['checks'],'negativeGuards':len(guards['guards']),'rawRanges':report['currentRawRangesChecked'],'requiredApis':apis['requiredApiCount'],'fieldApis':len(apis['fieldBindings']),'output':PROOF}))


if __name__=='__main__':main()
