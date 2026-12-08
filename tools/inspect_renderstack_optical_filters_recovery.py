"""Strict original/native/actual-source optical-filters proof; no engine execution."""
import ast,copy,hashlib,json,re,struct,subprocess,xml.etree.ElementTree as ET
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_runtime_startup import StartupPE
from inspect_metadata107 import read_header,determine_widths,schemas,make_struct
from inspect_registration import METADATA_FIELDS
from inspect_renderstack_optical_filters import constant_value
from inspect_renderstack_registered_types import guard_registered_types
from inspect_renderstack_optical_filters import collect,validate_fragments,bind_icall_caches,CANONICAL_ICALLS
from inspect_renderstack_optical_filters_dependencies import collect_required_apis,guard_required_apis,api_type_name
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_optical_filters import BODIES,SOURCES,INITIALIZERS,FIELD_INITIALIZERS,NATIVE,PROOF
from recover_renderstack_volumes import member_body,normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-optical-filters/VerifyRenderStackOpticalFilters.csproj'
FIELD_ALIASES={'0x040000FD': ('<0>__Normalize', '_003C0_003E__Normalize'), '0x0400021D': ('<Mask>k__BackingField', 'Mask__BackingField'), '0x0400021E': ('<Size>k__BackingField', 'Size__BackingField'), '0x0400035C': ('<IsEnabled>k__BackingField', 'IsEnabled__BackingField'), '0x0400038B': ('<IsEnabled>k__BackingField', 'IsEnabled__BackingField'), '0x04000418': ('<0>__Normalize', '_003C0_003E__Normalize')}
TYPE_ALIASES={'0x0200002B':('<>O','_003C_003EO'),'0x02000085':('<>O','_003C_003EO')}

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
    if contract is None:return None
    if contract['kind']=='GENERICINST':name=type_name(contract['definition'])+'<'+','.join(type_name(t)for t in contract['arguments'])+'>'
    elif contract['kind']=='SZARRAY':name=type_name(contract['element'])+'[]'
    elif 'declaringType'in contract:name=type_name(contract['declaringType'])+'/'+contract['name']
    elif 'name'in contract:name=(contract.get('namespace','')+'.'if contract.get('namespace')else '')+contract['name']
    else:raise ValueError('Unbound selected native type '+str(contract))
    return name+('&'if contract.get('byref')else '')


def body_normalized(value):
    return re.sub(r',(?=})','',normalized(value))

def contracts(out,native):
    template=ROOT/'tools/read_global_events_contracts.ps1';script=template.read_text(encoding='utf-8-sig')
    prefix=r'''function OriginalToken($value) {
    $tokens=@($value.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute'} | ForEach-Object {
        $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object {$_.Argument.Value}
    })
    if($tokens.Count -eq 0) {return $null}
    if($tokens.Count -ne 1) {throw 'Original TokenAttribute absent or ambiguous'}
    return ('0x{0:X8}' -f [Convert]::ToUInt32($tokens[0],16))
}
'''
    script=script.replace('function Attrs($value) {',prefix+'function Attrs($value) {')
    old='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    new="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @("+','.join("'"+t['logicalTypeName']+"'"for t in native['declarations'])+','+','.join("'"+t['logicalTypeName'].replace('/<>O','/_003C_003EO')+"'"for t in native['declarations']if t['name']=='<>O')+') } | ForEach-Object {'
    if script.count(old)!=1:raise ValueError('Contract selection template changed')
    script=script.replace(old,new)
    for old,new in [
        ("name=$t.FullName;token=", "name=$t.FullName;originalToken=(OriginalToken $t);token="),
        ("parent=$t.BaseType.FullName;interfaces=", "packingSize=[int]$t.PackingSize;classSize=[int]$t.ClassSize;parent=$t.BaseType.FullName;interfaces="),
        ("implementationFlags=[int]$_.ImplAttributes;parameters=", "implementationFlags=[int]$_.ImplAttributes;overrides=@($_.Overrides | ForEach-Object FullName);returnFlags=[int]$_.MethodReturnType.Attributes;returnAttributes=(Attrs $_.MethodReturnType);parameters="),
        ("signature=$_.FullName;token=", "signature=$_.FullName;originalToken=(OriginalToken $_);token="),
        ("[ordered]@{name=$_.Name;type=$_.FieldType.FullName;flags=", "[ordered]@{originalToken=(OriginalToken $_);name=$_.Name;type=$_.FieldType.FullName;flags="),
        ("[ordered]@{name=$_.Name;type=$_.PropertyType.FullName;flags=", "[ordered]@{originalToken=(OriginalToken $_);name=$_.Name;type=$_.PropertyType.FullName;flags="),
        ("[ordered]@{name=$_.Name;type=$_.EventType.FullName;flags=", "[ordered]@{originalToken=(OriginalToken $_);name=$_.Name;type=$_.EventType.FullName;flags=")]:
        if script.count(old)!=1:raise ValueError('Contract annotation template changed')
        script=script.replace(old,new)
    helper=out/'read-contracts.ps1';helper.write_text(script,encoding='utf-8',newline='\n');target=out/'contracts.json'
    assembly=ROOT/'out/managed/VerifyRenderStackOpticalFilters/Release/net9.0/GameAssembly.RenderStackOpticalFilters.Verification.dll'
    assembly_id=identity(assembly);helper_id=identity(helper)
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(target)],out/'contracts.log')
    target_id=identity(target);original,recovered=consumed_json(target_id);counts=compare_contracts(original,recovered,native)
    for row in [assembly_id,helper_id,target_id]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Cecil inspection input/output changed: '+row['path'])
    return original,recovered,{'status':'passed',**counts,'retainedContracts':target_id,'derivedReader':helper_id,'readerTemplate':identity(template),
        'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'verifierAssembly':assembly_id,'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        'exactFieldIdentifierAliases':FIELD_ALIASES,'exactTypeIdentifierAliases':TYPE_ALIASES,'scope':'Complete original native/Cecil/source logical identities, names/signatures, type/member/parameter/return flags, attributes/defaults, properties/interfaces and field layouts. Only two exact compiler cache type and six cache/backing-field names use legal aliases; five implicit Shader ID cctor tokens are restored after exact IL and BeforeFieldInit guards. No flags are masked.'}



def constant_equal(a,b,kind):
    if a is None or b is None:return a is b
    if kind=='R4':return struct.pack('<f',a)==struct.pack('<f',b)
    return a==b


def initializer_guards(record):
    mask=next(t for t in record['types']if t['name']=='RenderStackStructure.ImageEffects.TextureMaskStructure.TextureMask')
    ctor=next(m for m in mask['methods']if '::.ctor('in m['signature'])
    code=[re.sub(r'^IL_[0-9a-fA-F]+: ','',v)for v in ctor['body']]
    holder='System.Collections.Generic.HashSet`1<RenderStackStructure.ImageEffects.TextureMaskStructure.ITextureMaskHolder>'
    if code[:5]!=['ldarg.0','newobj System.Void '+holder+'::.ctor()','stfld '+holder+' '+mask['name']+'::_textureMaskHolders','ldarg.0','call System.Void System.Object::.ctor()']:raise ValueError('Original holder-set construction/publication prefix differs')
    for rid,(name,fields)in INITIALIZERS.items():
        owner=next(t for t in record['types']if t['name'].rsplit('.',1)[-1]==name)
        method=next(m for m in owner['methods']if '::.cctor()'in m['signature'])
        if method['originalToken']is not None or not owner['flags']&0x100000:raise ValueError('Implicit Shader initializer token/BeforeFieldInit differs')
        expected=[]
        for field,literal in fields.items():expected+=['ldstr "'+literal+'"','call System.Int32 UnityEngine.Shader::PropertyToID(System.String)','stsfld System.Int32 '+owner['name']+'::'+field]
        code=[re.sub(r'^IL_[0-9a-fA-F]+: ','',v)for v in method['body']]
        if code!=expected+['ret']:raise ValueError('Full ordered Shader initializer IL differs')
        method['originalToken']=f'0x{0x06000000|rid:08X}'
    for name in [key for key in SOURCES if key.endswith('Profile')]:
        owner=next(t for t in record['types']if t['name'].rsplit('.',1)[-1]==name)
        ctor=next(m for m in owner['methods']if '::.ctor('in m['signature']);code=[re.sub(r'^IL_[0-9a-fA-F]+: ','',v)for v in ctor['body']]
        expected=[]
        for field,value in FIELD_INITIALIZERS.get(name,{}).items():
            expected.append('ldarg.0')
            if value.endswith('f'):
                expected+=['ldc.r4 '+str(float(value[:-1])).removesuffix('.0'),'stfld System.Single '+owner['name']+'::'+field]
            elif value=='3':expected+=['ldc.i4.3','stfld System.Int32 '+owner['name']+'::'+field]
            elif value=='new Vector2(0.5f, 0.5f)':expected+=['ldc.r4 0.5','ldc.r4 0.5','newobj System.Void UnityEngine.Vector2::.ctor(System.Single,System.Single)','stfld UnityEngine.Vector2 '+owner['name']+'::'+field]
            elif value=='AnimationCurve.EaseInOut(0f, 0f, 1f, 1f)':expected+=['ldc.r4 0','ldc.r4 0','ldc.r4 1','ldc.r4 1','call UnityEngine.AnimationCurve UnityEngine.AnimationCurve::EaseInOut(System.Single,System.Single,System.Single,System.Single)','stfld UnityEngine.AnimationCurve '+owner['name']+'::'+field]
            else:raise ValueError('Unreviewed selected profile initializer expression')
        effect=name[:-7]
        expected+=['ldarg.0','call System.Void RenderStackStructure.Data.ImageEffectProfile`1<'+owner['name'].rsplit('.',1)[0]+'.'+effect+'>::.ctor()','ret']
        if code!=expected:raise ValueError('Full profile initialization/base constructor order differs')


def compare_contracts(original,recovered,native):
    original=copy.deepcopy(original);recovered=copy.deepcopy(recovered);initializer_guards(recovered)
    if original['identity']!='RenderStack, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null':raise ValueError('Original assembly identity differs')
    by_token={f"0x{t['token']:08X}":t for t in native['declarations']}
    def signature(t,m):return type_name(m['returnTypeContract'])+' '+t['logicalTypeName']+'::'+m['name']+'('+','.join(type_name(p['typeContract'])for p in m['parameters'])+')'
    for record in [original,recovered]:
        if len(record['types'])!=15 or len({t['originalToken']for t in record['types']})!=15:raise ValueError('Type token inventory differs')
        for t in record['types']:
            n=by_token[t['originalToken']]
            parent=type_name(n['parentTypeContract'])
            expected_name=n['logicalTypeName']
            alias=TYPE_ALIASES.get(t['originalToken'])
            if alias and record is recovered:expected_name=expected_name.rsplit('/',1)[0]+'/'+alias[1]
            if t['name']!=expected_name or t['flags']!=n['flags']or t['parent']!=parent or t['interfaces']!=[type_name(v)for v in n['interfaceTypeContracts']]or t['genericParameters']or n['genericContainerIndex']!=-1:raise ValueError('Native type identity/parent/interface/flags differ')
            t['name']=n['logicalTypeName']
            methods={f"0x{m['token']:08X}":m for m in n['methods']}
            if len(t['methods'])!=len(methods)or len({m['originalToken']for m in t['methods']})!=len(methods):raise ValueError('Method token inventory differs')
            for m in t['methods']:
                row=methods[m['originalToken']]
                if row['declaringType']!=n['typeDefinitionIndex']or row['genericContainerIndex']!=-1 or row['genericParameters']or row['genericContainer']is not None:raise ValueError('Native method owner/generic container differs')
                if m['signature']!=signature(n,row)or m['flags']!=row['flags']or m['implementationFlags']!=row['iflags']or m['genericParameters']or m['overrides']or m['returnFlags']!=0 or m['returnAttributes']:raise ValueError('Native method token/owner/signature/flags differs')
                if len(m['parameters'])!=len(row['parameters']):raise ValueError('Parameter count differs')
                for p,np in zip(m['parameters'],row['parameters']):
                    if p['name']!=np['name']or p['type']!=type_name(np['typeContract'])or p['flags']!=int(np['typeContract']['attrs'],16)or p['hasConstant']:raise ValueError('Native parameter flags/default/signature differs')
            fields={f"0x{f['token']:08X}":f for f in n['fields']}
            if len(t['fields'])!=len(fields)or len({f['originalToken']for f in t['fields']})!=len(fields):raise ValueError('Field token inventory differs')
            for f in t['fields']:
                token=f['originalToken'];row=fields[token];name=FIELD_ALIASES[token][record is recovered]if token in FIELD_ALIASES else row['name']
                if f['name']!=name or f['type']!=type_name(row['typeContract'])or f['flags']!=int(row['typeContract']['attrs'],16)or f['hasConstant']!=('default'in row)or not constant_equal(f['constant'],row.get('default',{}).get('value'),row['typeContract']['kind']):raise ValueError('Native field identity/flags/default differs')
                f['name']=row['name']
            properties={f"0x{p['token']:08X}":p for p in n['properties']};seen=set()
            for p in t['properties']:
                token=p['originalToken']
                if token in seen:raise ValueError('Duplicate property token')
                seen.add(token);row=properties[token]
                if p['name']!=row['name']or p['type']!=type_name(row['typeContract'])or p['flags']!=row['attrs']:raise ValueError('Native property identity/type differs')
                for role,key in [('get','getterToken'),('set','setterToken')]:
                    target=next((m for m in n['methods']if m['token']==row[key]),None)
                    if p[role]!=(signature(n,target)if target else None):raise ValueError('Native property accessor differs')
            if seen!=set(properties)or t['events']or n['events']:raise ValueError('Property/event inventory differs')
        record['types'].sort(key=lambda t:t['originalToken'])
        for t in record['types']:
            for key in ['methods','fields','properties','events']:t[key].sort(key=lambda r:r['originalToken'])
    if shape(original['types'])!=shape(recovered['types']):raise ValueError('Strict original/source declarations differ')
    return {'types':15,'methods':78,'fields':59,'properties':sum(len(t['properties'])for t in native['declarations']),'events':0}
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
        kinds = {'I4': 8, 'U4': 9, 'R4': 12, 'R8': 13, 'BOOLEAN': 2, 'STRING': 14}
        decoded, end = constant_value(value, 0, kinds[kind])
        if end != len(value) or (struct.pack('<f', decoded) != struct.pack('<f', row['value']) if kind == 'R4' else decoded != row['value']):
            raise ValueError('Original constant decoded value differs')

    retained = {k: consumed_json(native[k]) for k in ['retainedNativeAnalysis', 'retainedSupportAnalysis', 'retainedCallBindings', 'retainedExceptionAnalysis']}
    bodies = retained['retainedNativeAnalysis']; support = retained['retainedSupportAnalysis']; calls = retained['retainedCallBindings']
    validate_fragments(bodies, {number(r['targetVA']) for r in native['externalTailTransfers']})
    validate_fragments(support)
    icalls = native['internalCallBindings']; dependencies = {'nativeBodies':[]}
    for row in bodies + support + retained['retainedExceptionAnalysis'] + [native['noNormalReturnHelper']] + icalls['nativeWrapperRegions'] + icalls['keys'] + native['selectedDataConstants'] + dependencies['nativeBodies']:
        raw(row)
    for row in native['nativeContainers'] + dependencies['nativeBodies']:
        if 'unwindBytesHex' in row:
            function = pe.function(number(row.get('ownerEntryVA', row['va'])))
            if not function or not function[2] or pe.offset(function[2]) != row['unwindFileOffset']:
                raise ValueError('Original code-to-unwind pointer association differs')
            raw(row, offset='unwindFileOffset', key='unwindBytesHex', digest='unused')
    for context in native['exceptionContracts']:
        # The selected original methods currently have no language-handler EH.
        # Refuse a changed schema rather than silently dropping handler tables.
        raise ValueError('New render-optical-filters language-handler EH requires an explicit raw table guard: ' + str(context))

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
                scalar(f['default'],f['typeContract']['kind'])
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
    if {int(k['va'],16)for k in icalls['keys']}!=set(CANONICAL_ICALLS)or bind_icall_caches(bodies,icalls)!=native['internalCallCacheBindings']:raise ValueError('Exact optical-filters ICALL/cache identity replay differs')
    for key in icalls['keys']:
        api=key['canonicalOriginalApi'];expected=CANONICAL_ICALLS[int(key['va'],16)]
        matches={(w['registeredEntryVA'],m['methodIndex'])for w in key['registeredWrapperMatches']for m in w['methods']if(m['declaringType'],m['method'])==expected}
        if(api['declaringType'],api['method'])!=expected or matches!={(key['canonicalWrapperEntryVA'],api['methodIndex'])}:raise ValueError('Exact canonical optical-filters API/wrapper association differs')
        pointer(api['pointerFileOffset'],key['canonicalWrapperEntryVA'])
        cache=next(r for r in native['internalCallCacheBindings']if r['lookupStringVA']==key['va'])
        if key['canonicalWrapperEntryVA']not in {r['ownerEntryVA']for r in cache['registeredWrapperLookupSites']}:raise ValueError('Canonical optical-filters wrapper lacks cache/resolver/dispatch closure')
    types=guard_registered_types(native,pe,metadata,registration);checked+=types['checkedRawRanges']
    return bodies,checked,{'status':'passed','originalVirtualInterfaceRows':inherited_slots,'canonicalIcalls':2,'nativeTypeDescriptorUses':types['nativeTypeDescriptorUses'],'originalRegisteredTypeBindings':types['originalRegisteredTypeBindings'],
        'scope':'Current raw module/generic registrations, metadata identities/defaults/slots, complete selected caller/support/wrapper code, data and cache closures; inherited BCL slots and external engine/BCL implementations are not new game-body claims.'}


def validate_source(native,texts):
    method_owners={m['token']:(t,m)for t in native['declarations']for m in t['methods']}
    bodies=consumed_json(native['retainedNativeAnalysis'])
    def entries(method):
        return{int(b['ownerEntryVA'],16)-0x180000000 for b in bodies if any(x['methodDefinitionIndex']==method['methodIndex']for x in b['mappings'])}
    addresses=[]
    for low,(name,expected)in BODIES.items():
        token=0x06000000|low;text=texts[name];begin,start,end=member_body(text,token);lines=text[start+1:end-1].strip().splitlines()
        if[l.strip()for l in lines[:2]]!=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.',f'// Evidence: {PROOF}.']or body_normalized('\n'.join(lines[2:]))!=body_normalized(expected):raise ValueError('Reviewed optical-filters body/provenance differs: '+hex(token))
        annotation=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[begin:start]);registered=entries(method_owners[token][1])
        if not annotation or int(annotation[1],16)not in registered:raise ValueError('Source Address/original native entry association differs')
        addresses.append({'originalToken':f'0x{token:08X}','sourceRva':annotation[1]})
    leaf=consumed_json(identity(ROOT/'evidence/renderstack-leaf-accessors-recovery.json'))
    old_tokens=set(method_owners)-{0x06000000|low for low in BODIES}- {0x06000000|low for low in INITIALIZERS}
    if len(old_tokens)!=25:raise ValueError('Exact retained leaf inventory differs')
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
        if source_fields(text)!=expected:raise ValueError('Exact original source field Token/identifier association differs: '+name)
        for t in owners:
            for f in t['fields']:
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
    return{'status':'passed','sourceMethodAddresses':addresses,'sourceFields':field_rows,'retainedPriorLeaves':25,'implicitInitializers':5}


def native_contracts(native,bodies):
    if native['summary']!={'types':15,'methods':78,'fields':59,'genericMappings':0,'nativeEntryBodies':68,'nativeFragmentRanges':71}or native['parameterDefaults']or native['exceptionContracts']or native['genericContexts']:raise ValueError('Exact optical native inventory/EH/defaults differs')
    usages={int(x['va'],16):x for x in native['metadataUsageSlots']};initializers=[]
    for rid,(name,fields)in INITIALIZERS.items():
        method=next(m for t in native['declarations']for m in t['methods']if m['token']==0x06000000|rid)
        code=sorted({i['address']:i for b in bodies if any(m['methodDefinitionIndex']==method['methodIndex']for m in b['mappings'])for i in b['instructions']}.values(),key=lambda i:i['address']);seen=[]
        for index,i in enumerate(code):
            if i.get('nearTarget')!=0x1854BF930:continue
            literal=next((usages[j['memoryAddress']]['literal']for j in reversed(code[:index])if j.get('memoryAddress')in usages and'literal'in usages[j['memoryAddress']]),None)
            store=next((j for j in code[index+1:index+6]if re.fullmatch(r'mov \[rdx(?:\+[0-9A-F]+h?)?\],eax',j['text'])),None)
            if not store:raise ValueError('Original Shader ID publication absent')
            offset=re.search(r'\+([0-9A-F]+)h?',store['text']);seen.append((literal,int(offset[1],16)if offset else 0))
        if seen!=[(value,index*4)for index,value in enumerate(fields.values())]:raise ValueError('Original Shader ID literal/field/order differs')
        initializers.append({'originalToken':f'0x{0x06000000|rid:08X}','fields':seen})
    profiles=[]
    for name,fields in FIELD_INITIALIZERS.items():
        if not name.endswith('Profile'):continue
        t=next(t for t in native['declarations']if t['name']==name);m=next(m for m in t['methods']if m['name']=='.ctor')
        code=sorted({i['address']:i for b in bodies if any(x['methodDefinitionIndex']==m['methodIndex']for x in b['mappings'])for i in b['instructions']}.values(),key=lambda i:i['address']);texts=[i['text']for i in code]
        for field,value in fields.items():
            offset=next(f['nativeOffset']for f in t['fields']if f['name']==field);bits=struct.unpack('<I',struct.pack('<f',float(value[:-1])))[0]
            if f'mov dword ptr [rbx+{offset:X}h],{bits:X}h'not in texts:raise ValueError('Original optical profile scalar default differs')
        enabled=next((i['address']for i in code if i['text']=='mov byte ptr [rbx+20h],1'),None);base=next((i['address']for i in code if i.get('nearTarget')==0x185507030),None)
        stores=[i['address']for i in code if i['text'].startswith('mov dword ptr [rbx+')]
        if enabled is None or base is None or not max(stores)<enabled<base:raise ValueError('Original optical profile default/base order differs')
        profiles.append({'originalToken':f"0x{m['token']:08X}",'defaultsBeforeBaseEnabled':True})
    empty=[]
    for token in [0x0600019F,0x0600031B]:
        method=next(m for t in native['declarations']for m in t['methods']if m['token']==token)
        code=[i for b in bodies if any(x['methodDefinitionIndex']==method['methodIndex']for x in b['mappings'])for i in b['instructions']]
        if [i['text']for i in code]!=['ret 0']or method['iflags']!=0:raise ValueError('Ordinary empty setter/dispose witness differs')
        empty.append(f'0x{token:08X}')
    literals={row['va']:row['bytesHex']for row in native['selectedDataConstants']}
    if literals!={'0x186A1F308':'0000803f','0x186A1FC88':'0000b443','0x186A1FC08':'00003443','0x186A1EC60':'0000203e'}:raise ValueError('Original optical scalar literal inventory differs')
    return {'status':'passed','canonicalIcalls':2,'nativeShaderInitializers':initializers,'nativeProfileDefaults':profiles,'ordinaryEmptyMethods':empty,'exactScalarLiterals':literals,'scope':'Original selected complete CFGs, metadata contracts,13 ordered shader-ID stores, two nondefault profile initialization prefixes and genuine empty setter/shared-material disposal; no engine/BCL implementation claim.'}


def recheck(records):
    for r in records:
        if identity(Path(r['path']))['sha256']!=r['sha256']:raise ValueError('Consumed input changed: '+r['path'])


def validate_project(project=None):
    project=ET.parse(ROOT/PROJECT).getroot()if project is None else project
    shared=['Core/ImageEffectContext.cs','Core/VolumeValue.cs','Core/IImageEffect.cs','Core/RenderResult.cs','Data/ImageEffectProfile.cs','Data/ImageEffectProfileBase.cs','Utils/TargetPool.cs','Utils/RenderStackUtils.cs']
    expected={(ROOT/'src/RenderStack'/p).resolve()for p in SOURCES.values()}|{(ROOT/'src/RenderStack/RenderStackStructure'/p).resolve()for p in shared}
    source_root=(ROOT/'src/RenderStack').resolve();actual=[]
    for item in project.iter('Compile'):
        path=((ROOT/PROJECT).parent/item.attrib['Include']).resolve()
        if path.is_relative_to(source_root):actual.append(path)
    if len(actual)!=len(set(actual))or set(actual)!=expected or len(expected)!=21:raise ValueError('Exact21 actual original source compile links differ')
    return {'status':'passed','actualSourceFiles':21,'ownedSources':13,'sourcePaths':[str(p)for p in sorted(expected)],'scope':'Every selected source and eight shared actual game dependencies compile directly from their unchanged source paths. Recording fixtures supply only external boundaries.'}


def negatives(original,recovered,native,texts,bodies,apis,out):
    passed=[];frozen=json.dumps([original,recovered,native,texts,bodies,apis],sort_keys=True)
    def reject(label,fn):
        try:fn()
        except(ValueError,KeyError,IndexError,StopIteration,struct.error):passed.append(label);return
        raise ValueError('Optical proof mutant accepted: '+label)
    def typ(record,token):return next(t for t in record['types']if t['originalToken']==token)
    def method(record,token):return next(m for t in record['types']for m in t['methods']if m['originalToken']==token)
    compare_contracts(original,recovered,native)
    validate_project()
    for label,change in [
        ('type flags',lambda r:typ(r,'0x0200002A').__setitem__('flags',1)),
        ('type token association',lambda r:typ(r,'0x0200002D').__setitem__('originalToken','0x02000087')),
        ('method token association',lambda r:method(r,'0x060000EB').__setitem__('originalToken','0x060000EA')),
        ('method flags',lambda r:method(r,'0x06000380').__setitem__('flags',1)),
        ('method return flags',lambda r:method(r,'0x060000E8').__setitem__('returnFlags',1)),
        ('type layout',lambda r:typ(r,'0x0200002D').__setitem__('packingSize',8)),
        ('field token',lambda r:typ(r,'0x0200002D')['fields'][0].__setitem__('originalToken','0x04000001')),
        ('field flags',lambda r:typ(r,'0x0200002D')['fields'][0].__setitem__('flags',0)),
        ('exact cache type alias',lambda r:typ(r,'0x0200002B').__setitem__('name','WrongCache')),
        ('exact cache field alias',lambda r:typ(r,'0x0200002B')['fields'][0].__setitem__('name','WrongNormalizer')),
        ('backing field alias',lambda r:next(f for f in typ(r,'0x0200004E')['fields']if f['name']=='Mask__BackingField').__setitem__('name','WrongMask')),
        ('generic parent',lambda r:typ(r,'0x0200002C').__setitem__('parent','System.Object')),
        ('settings interface',lambda r:typ(r,'0x0200002D').__setitem__('interfaces',[])),
        ('ref parameter',lambda r:method(r,'0x06000389')['parameters'][0].__setitem__('type','System.Object')),
        ('literal exact bits',lambda r:next(f for f in typ(r,'0x02000084')['fields']if f['name']=='ONE_OVER_BASE_SIZE').__setitem__('constant',0.16)),
        ('implicit initializer extra IL',lambda r:next(m for m in typ(r,'0x0200002A')['methods']if'::.cctor()'in m['signature'])['body'].insert(0,'IL_0000: nop')),
        ('implicit initializer fake Token',lambda r:next(m for m in typ(r,'0x02000084')['methods']if'::.cctor()'in m['signature']).__setitem__('originalToken','0x06000381')),
        ('profile initialization order',lambda r:method(r,'0x060002F4')['body'].reverse()),
        ('property accessor',lambda r:typ(r,'0x0200002A')['properties'][0].__setitem__('get',None)),
        ('empty holder interface flags',lambda r:typ(r,'0x0200004D').__setitem__('flags',1)),
        ('holder-set initialization order',lambda r:method(r,'0x060001A4')['body'].reverse()),
    ]:
        changed=copy.deepcopy(recovered);change(changed);reject(label,lambda:compare_contracts(original,changed,native))
    for label,name,before,after in [
        ('source RVA','Vintage','RVA = "0x49FD710"','RVA = "0x49FD760"'),
        ('source field offset','FisheyeSettings','Offset = "0x8"','Offset = "0xC"'),
        ('NaN skip branch','Grayscale','amount <= 0f','!(amount > 0f)'),
        ('material constructor shader','Fisheye','new Material(profile.Shader)','new Material(null)'),
        ('hue snapshot','HueFocus','new Vector4(hue, _profile.Boost','new Vector4(_profile.Hue / 360f, _profile.Boost'),
        ('overlay finite size','TextureMask','!float.IsInfinity(size)','true'),
        ('static literal','TextureMask','Shader.PropertyToID("_CameraAspect")','Shader.PropertyToID("_Wrong")'),
        ('profile scalar default','FisheyeProfile','_intensity = 1f','_intensity = 0.8f'),
        ('prior leaf marker','FisheyeProfile','evidence/renderstack-leaf-accessors-recovery.json.','evidence/wrong.json.'),
    ]:
        if before not in texts[name]:raise ValueError('Source negative fixture absent: '+label)
        changed=dict(texts);changed[name]=changed[name].replace(before,after);reject(label,lambda:validate_source(native,changed))
    changed=copy.deepcopy(native);changed['declarations'][0]['token']^=1;reject('native type raw row',lambda:guard_raw(changed))
    changed=copy.deepcopy(native);changed['selectedDataConstants'][0]['bytesHex']=f"{int(changed['selectedDataConstants'][0]['bytesHex'][:2],16)^1:02x}"+changed['selectedDataConstants'][0]['bytesHex'][2:];reject('native scalar bytes',lambda:guard_raw(changed))
    changed=copy.deepcopy(bodies);changed[0]['instructions'].pop(0);reject('native CFG entry',lambda:validate_fragments(changed,{number(r['targetVA'])for r in native['externalTailTransfers']}))
    for label,change in [
        ('native primitive kind',lambda n:next(m for t in n['declarations']for m in t['methods']if m['token']==0x060000E6)['returnTypeContract'].__setitem__('kind','I4')),
        ('native return type index',lambda n:next(m for t in n['declarations']for m in t['methods']if m['token']==0x060000E8)['returnTypeContract'].__setitem__('index',0)),
        ('native parameter byref',lambda n:next(m for t in n['declarations']for m in t['methods']if m['token']==0x06000389)['parameters'][0]['typeContract'].__setitem__('byref',False)),
        ('native field descriptor attrs',lambda n:n['declarations'][0]['fields'][0]['typeContract'].__setitem__('attrs','0x0000')),
    ]:
        changed=copy.deepcopy(native);change(changed);reject(label,lambda:guard_raw(changed))
    changed=copy.deepcopy(native);selected=next(m for t in changed['declarations']for m in t['methods']if m['token']==0x060000E6);selected['returnTypeContract']=copy.deepcopy(next(m for t in changed['declarations']for m in t['methods']if m['token']==0x06000378)['returnTypeContract']);reject('coherent registered descriptor metadata backlink',lambda:guard_registered_types(changed))
    record=consumed_json(apis['requiredApiEvidence'])
    for label,change in [
        ('SDK source signature',lambda r:r['apis'][0].__setitem__('requiredSignature','Invented')),
        ('SDK caller Token',lambda r:r['apis'][0]['requiredSourceCalls'][0].__setitem__('callerOriginalToken','0x06000000')),
        ('SDK caller signature',lambda r:r['apis'][0]['requiredSourceCalls'][0].__setitem__('callerSignature','Invented')),
        ('SDK negative IL offset',lambda r:r['apis'][0]['requiredSourceCalls'][0].__setitem__('ilOffset',-1)),
        ('SDK duplicate IL site',lambda r:r['apis'][0]['requiredSourceCalls'].append(copy.deepcopy(r['apis'][0]['requiredSourceCalls'][0]))),
        ('SDK optional parameter',lambda r:next(row for row in r['apis']if row['parameters'])['parameters'][0].__setitem__('hasConstant',True)),
    ]:
        changed=copy.deepcopy(record);change(changed);path=out/(label.replace(' ','-')+'.json');path.write_text(json.dumps(changed)+'\n',encoding='utf-8',newline='\n');reject(label,lambda:guard_required_apis(native,path))
    compare_contracts(original,recovered,native)
    for label,change in [
        ('project missing actual source',lambda p:next(g for g in p if g.tag=='ItemGroup').remove(next(i for i in p.iter('Compile')if 'Fisheye.cs'in i.attrib['Include']))),
        ('project source replaced by fixture',lambda p:next(i for i in p.iter('Compile')if 'Fisheye.cs'in i.attrib['Include']).set('Include','OpticalFixtures.cs')),
        ('project duplicate actual source',lambda p:next(g for g in p if g.tag=='ItemGroup').append(copy.deepcopy(next(i for i in p.iter('Compile')if 'Fisheye.cs'in i.attrib['Include'])))),
    ]:
        changed=ET.parse(ROOT/PROJECT).getroot();change(changed);reject(label,lambda:validate_project(changed))
    if json.dumps([original,recovered,native,texts,bodies,apis],sort_keys=True)!=frozen:raise ValueError('Optical proof mutated original consumed records')
    return {'status':'passed','guards':passed,'rawInputsUnchanged':True}


def permanent_inputs():
    paths=readers([Path(__file__),ROOT/'tools/inspect_renderstack_optical_filters.py',ROOT/'tools/recover_renderstack_optical_filters.py'])
    paths+=[ROOT/PROJECT,ROOT/'Directory.Build.props',ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'evidence/registration-feasibility.json',ROOT/'evidence/renderstack-leaf-accessors-recovery.json',ROOT/'src/RenderStack/.type-reference-map.json',GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll']
    paths+=[p for p in (ROOT/'tools/verify-renderstack-optical-filters').glob('*')if p.is_file()]
    paths+=[ROOT/'tools/verify-renderstack-antialiasing-integration/Prepare.py']
    paths+=[ROOT/'tools/verify-renderstack-camera-resources'/name for name in ['Fixtures.cs','CameraFixtures.cs','RenderUtilsFixtures.cs']]
    for item in ET.parse(ROOT/PROJECT).getroot().iter('Compile'):
        path=(ROOT/PROJECT).parent/item.attrib['Include']
        if 'out/renderstack-optical-filters/fixtures'not in path.as_posix():paths.append(path)
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    paths+=[header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h',header.parent/'vm-utils/BlobReader.cpp',header.parent/'utils/MemoryRead.cpp']
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule','mscorlib','System.Core','RenderStack']:paths.append(GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'))
    paths+=[ROOT/'out/animation-reference-inputs'/name for name in ['Il2CppDummyDll.dll','UnityEngine.CoreModule.dll','UnityEngine.AnimationModule.dll','reference-provenance.json']]
    return list(dict.fromkeys(p.resolve()for p in paths))


def main():
    out=ROOT/'out/renderstack-optical-filters/final';out.mkdir(parents=True,exist_ok=True)
    before=[identity(p)for p in permanent_inputs()];by_path={r['path']:r for r in before}
    run(['python',str(ROOT/'tools/verify-renderstack-optical-filters/Prepare.py')],out/'fixture-prepare.log')
    fixture_inputs=[identity(p)for p in (ROOT/'out/renderstack-optical-filters/fixtures').glob('Derived*.cs')]
    native=collect();native_id=identity(ROOT/NATIVE)
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]+[native['internalCallBindings']['completeWrapperDecoder']]
    bodies,raw_count,raw_checks=guard_raw(native);semantic=native_contracts(native,bodies);project_links=validate_project()
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()};source_checks=validate_source(native,texts)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'-c',config,'--verbosity','quiet'],log);marker=re.search(r'^RENDERSTACK_OPTICAL_FILTERS_OK checks=(\d+)$',output,re.M)
        if not marker or re.search(r'\bwarning [A-Z]+\d+:',output):raise ValueError('Actual-source verifier missing or warned')
        runs.append({'configuration':config,'status':'passed','checks':int(marker[1]),'log':identity(log)})
    recheck(fixture_inputs);generated+=fixture_inputs
    original,recovered,contract=contracts(out,native)
    assembly=ROOT/'out/managed/VerifyRenderStackOpticalFilters/Release/net9.0/GameAssembly.RenderStackOpticalFilters.Verification.dll'
    apis=collect_required_apis(assembly,out,native);mutants=negatives(original,recovered,native,texts,bodies,apis,out)
    methods=[];reviewed=[]
    promoted={**BODIES,**{low:(name,';\n'.join('Shader.PropertyToID("'+literal+'") -> '+field for field,literal in fields.items()))for low,(name,fields)in INITIALIZERS.items()}}
    for low,(name,body)in promoted.items():
        token=0x06000000|low;t=next(t for t in native['declarations']if any(m['token']==token for m in t['methods']));m=next(m for m in t['methods']if m['token']==token)
        spans=[{k:b[k]for k in ['va','rva','fileOffset','endExclusive','sha256','ownerEntryVA']}for b in bodies if any(x['methodDefinitionIndex']==m['methodIndex']for x in b['mappings'])]
        if not spans:raise ValueError('Promoted body lacks registered native entry')
        methods.append({'originalToken':f'0x{token:08X}','dummyToken':f'0x{token:08X}','declaringType':t['logicalTypeName'],'methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex'],'method':m['name'],'sourceFile':SOURCES[name],'nativeRvas':sorted({f"0x{number(s['ownerEntryVA'])-0x180000000:X}"for s in spans}),'nativeBodies':spans,'body':body,'status':'managed-verified'})
    for t in native['declarations']:
        name=t['name']if t['name']!='<>O'else t['logicalTypeName'].rsplit('/',1)[0].rsplit('.',1)[-1]
        reviewed.append({'declaringType':t['logicalTypeName'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':SOURCES[name],'fieldCount':t['field_count'],'methodCount':t['method_count'],'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
    if len(methods)!=53 or len(reviewed)!=15:raise ValueError('Promotion inventory differs')
    consumed=before+generated+[native_id,contract['retainedContracts'],contract['derivedReader'],contract['verifierAssembly'],apis['requiredApiEvidence'],apis['reader']]+apis['inputs']
    recheck(consumed);guard_raw(native);native_contracts(native,bodies);validate_source(native,texts);compare_contracts(original,recovered,native);guard_required_apis(native,apis['requiredApiEvidence']['path']);recheck(consumed)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'53 new optical-filter bodies across13 actual sources including five implicit ID initializers;25 original leaves independently rebound without duplicate promotion.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_id,'proofTool':by_path[str(Path(__file__).resolve())],'methods':methods,'reviewedTypes':reviewed,
        'sourceFiles':[{'sourceFile':p,'sha256':by_path[str((ROOT/'src/RenderStack'/p).resolve())]['sha256']}for p in SOURCES.values()],
        'counts':{'newMethods':53,'retainedLeaves':25,'completeTypes':15,'declarationTypes':15,'declarationMethods':78,'fields':59,'properties':30,'nativeEntries':68,'nativeFragments':71,'checkedRawRanges':raw_count},
        'contractComparison':{**contract,'sourceBindings':source_checks,'nativeSemanticBindings':semantic,'requiredExternalApis':apis,'rawBindings':raw_checks,'actualSourceCompilation':project_links},'mutationGuards':mutants,
        'managedVerification':{'project':PROJECT,'runs':runs,'sourceInputs':before,'fixtureBoundary':'21 actual source files compile unchanged:13 owned sources plus ImageEffectContext,VolumeValue,generic profile/base,IImageEffect,RenderResult,TargetPool,RenderStackUtils. Engine/FeatureContext/curve factory/math/resources/commands are recording boundaries. Actual source is never rewritten for verification. No native/GPU code executes.'},
        'generatedInputsRechecked':generated,'inputConsistency':'Permanent original/source/tool/project/parent-fixture inputs captured before collection. Derived fixtures, decoder/Cecil/API outputs and consumed verifier DLL identities captured before use and rechecked after final raw/source/contract/API replay immediately before publication.',
        'reviewDecisions':['Vintage normalizes the volume before material allocation; Fisheye allocates material before reading its profile settings. Missing enabled Vintage LUT throws before amount normalization. Texture identity equality uses raw reference identity, including destroyed engine objects.','Fisheye and HueFocus skip disabled inputs; Vintage, TextureMask and Grayscale Render retain their observed independent gating. Grayscale skips nonpositive amount or missing material; NaN draws and disposal is genuinely empty for its shared profile material.','Fisheye captures source width then rereads source height and Current settings, preserving native multiplication association with5/32. HueFocus retains its hue/range snapshot while boost/amount remain live after the first uniform callback.','TextureMask IsEnabled derives from holder count or overlay; its setter is genuinely empty. Overlay validates finite positive size, publishes its flag before uniforms and rereads that live flag after callbacks. ApplySettings captures the material receiver before engine getters and rereads mask height/width, camera aspect and stretch at observed points.','All five implicit ID initializers preserve exact ordered IL and original BeforeFieldInit. Two cache type and six cache/backing-field aliases are exact. The empty marker interface receives no concrete-body promotion.'],
        'limitations':['No original native/client/Unity/GPU execution, shader/pixel output, full rendering or engine ABI compatibility is established.','Engine liveness/resources/materials/commands and curve factory results are controlled boundaries. Host scalar math covers observed finite/NaN/signed-zero cases without general CRT/CPU/FP-mode equivalence.','Managed failure and reentry tests cover observed caller publication/order. Arbitrary concurrency, invalid native memory and allocation failure internals remain outside the proof.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':'passed','methods':53,'types':15,'checks':runs[0]['checks'],'guards':len(mutants['guards']),'rawRanges':raw_count,'apis':apis['requiredApiCount']}))


if __name__=='__main__':main()
