"""Strict original/native/actual-source color-correction proof; no engine execution."""
import ast,copy,hashlib,json,re,struct,subprocess,xml.etree.ElementTree as ET
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_runtime_startup import StartupPE
from inspect_metadata107 import read_header,determine_widths,schemas,make_struct
from inspect_registration import METADATA_FIELDS
from inspect_type_contracts import constant_value
from inspect_renderstack_color_correction import collect,validate_fragments,bind_icall_caches,CANONICAL_ICALLS
from inspect_renderstack_color_correction_dependencies import collect_required_apis,guard_required_apis,api_type_name
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_color_correction import BODIES,SOURCES,INITIALIZERS,FIELD_INITIALIZERS,NATIVE,PROOF
from recover_renderstack_volumes import member_body,normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-color-correction/VerifyRenderStackColorCorrection.csproj'
FIELD_ALIASES={f'0x{token:08X}':('<0>__Normalize','_003C0_003E__Normalize')for token in [0x0400000A,0x0400001C,0x0400002B]}
TYPE_ALIASES={f'0x{token:08X}':('<>O','_003C_003EO')for token in [0x02000006,0x0200000A,0x0200000E]}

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
    new="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName.StartsWith('ImageEffects.ColorCorrectionLutStructure.') -or $_.FullName.StartsWith('ImageEffects.ColorCorrectionCurvesStructure.') -or $_.FullName.StartsWith('ImageEffects.BcgStructure.') -or $_.FullName -eq 'RenderStackStructure.ImageEffects.ColorCorrectionStructure.RgbCurves' } | ForEach-Object {"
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
    assembly=ROOT/'out/managed/VerifyRenderStackColorCorrection/Release/net9.0/GameAssembly.RenderStackColorCorrection.Verification.dll'
    assembly_id=identity(assembly);helper_id=identity(helper)
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(target)],out/'contracts.log')
    target_id=identity(target);original,recovered=consumed_json(target_id);counts=compare_contracts(original,recovered,native)
    for row in [assembly_id,helper_id,target_id]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Cecil inspection input/output changed: '+row['path'])
    return original,recovered,{'status':'passed',**counts,'retainedContracts':target_id,'derivedReader':helper_id,'readerTemplate':identity(template),
        'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'verifierAssembly':assembly_id,'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        'exactFieldIdentifierAliases':FIELD_ALIASES,'exactTypeIdentifierAliases':TYPE_ALIASES,'scope':'Complete original native/Cecil/source logical identities, names/signatures, type/member/parameter/return flags, attributes/defaults, properties/interfaces and field layouts. Only three exact compiler method-group cache holder and field names use legal aliases; three implicit Shader ID cctor tokens are restored after exact IL and BeforeFieldInit guards. No flags are masked.'}



def constant_equal(a,b,kind):
    if a is None or b is None:return a is b
    if kind=='R4':return struct.pack('<f',a)==struct.pack('<f',b)
    return a==b


def initializer_guards(record):
    for rid,(name,fields)in INITIALIZERS.items():
        owner=next(t for t in record['types']if t['name'].rsplit('.',1)[-1]==name)
        method=next(m for m in owner['methods']if '::.cctor()'in m['signature'])
        if method['originalToken']is not None or not owner['flags']&0x100000:raise ValueError('Implicit Shader initializer token/BeforeFieldInit differs')
        code=[re.sub(r'^IL_[0-9a-fA-F]+: ','',v)for v in method['body']];expected=[]
        for field,literal in fields.items():expected+=['ldstr "'+literal+'"','call System.Int32 UnityEngine.Shader::PropertyToID(System.String)','stsfld System.Int32 '+owner['name']+'::'+field]
        if code!=expected+['ret']:raise ValueError('Exact Shader initializer IL differs')
        method['originalToken']=f'0x{0x06000000|rid:08X}'
    for name,fields in FIELD_INITIALIZERS.items():
        owner=next(t for t in record['types']if t['name'].rsplit('.',1)[-1]==name)
        ctor=next(m for m in owner['methods']if '::.ctor('in m['signature']);code=[re.sub(r'^IL_[0-9a-fA-F]+: ','',v)for v in ctor['body']]
        if name.endswith('Profile'):
            if len(code)!=len(fields)*3+3:raise ValueError('Profile initializer operation count differs')
            for index,(field,value)in enumerate(fields.items()):
                load,number,store=code[index*3:index*3+3]
                if load!='ldarg.0'or not number.startswith('ldc.r4 ')or struct.pack('<f',float(number[7:]))!=struct.pack('<f',float(value[:-1]))or store!='stfld System.Single '+owner['name']+'::'+field:raise ValueError('Exact profile field defaults/order differs')
            effect=name[:-7]
            if code[-3:]!=['ldarg.0','call System.Void RenderStackStructure.Data.ImageEffectProfile`1<'+owner['name'].rsplit('.',1)[0]+'.'+effect+'>::.ctor()','ret']:raise ValueError('Profile defaults/base constructor order differs')
        else:
            expected=['ldarg.0','ldc.i4 1024','newarr UnityEngine.Color','stfld UnityEngine.Color[] '+owner['name']+'::_curvePixels','ldarg.0','ldc.i4.1','stfld System.Boolean '+owner['name']+'::_curvesDirty','ldarg.0','call System.Void System.Object::.ctor()']
            if code[:9]!=expected:raise ValueError('Curves array/dirty/base initializer order differs')


def compare_contracts(original,recovered,native):
    original=copy.deepcopy(original);recovered=copy.deepcopy(recovered);initializer_guards(recovered)
    if original['identity']!='RenderStack, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null':raise ValueError('Original assembly identity differs')
    by_token={f"0x{t['token']:08X}":t for t in native['declarations']}
    def signature(t,m):return type_name(m['returnTypeContract'])+' '+t['logicalTypeName']+'::'+m['name']+'('+','.join(type_name(p['typeContract'])for p in m['parameters'])+')'
    for record in [original,recovered]:
        if len(record['types'])!=13 or len({t['originalToken']for t in record['types']})!=13:raise ValueError('Type token inventory differs')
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
    return {'types':13,'methods':61,'fields':62,'properties':sum(len(t['properties'])for t in native['declarations']),'events':0}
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
        kinds = {'I4': 8, 'U4': 9, 'R4': 12, 'R8': 13, 'BOOLEAN': 2}
        decoded, end = constant_value(value, 0, kinds[kind])
        if end != len(value) or (struct.pack('<f', decoded) != struct.pack('<f', row['value']) if kind == 'R4' else decoded != row['value']):
            raise ValueError('Original constant decoded value differs')

    retained = {k: consumed_json(native[k]) for k in ['retainedNativeAnalysis', 'retainedSupportAnalysis', 'retainedCallBindings', 'retainedExceptionAnalysis']}
    bodies = retained['retainedNativeAnalysis']; support = retained['retainedSupportAnalysis']; calls = retained['retainedCallBindings']
    validate_fragments(bodies, {number(r['targetVA']) for r in native['externalTailTransfers']})
    validate_fragments(support)
    icalls = native['internalCallBindings']; dependencies = native['mathDependencies']
    for row in bodies + support + retained['retainedExceptionAnalysis'] + [native['noNormalReturnHelper']] + icalls['nativeWrapperRegions'] + icalls['keys'] + native['selectedDataConstants'] + dependencies['nativeBodies'] + native['textureConstructorBoundaries']['nativeRegions']:
        raw(row)
    for row in native['nativeContainers'] + dependencies['nativeBodies'] + native['textureConstructorBoundaries']['nativeRegions']:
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
    for api in native['mathDependencies']['originalApis']:
        m=metadata_row('methods',api['methodIndex']);owner=metadata_row('typeDefinitions',m['declaringType'])
        image=next(im for im in images if im['typeStart']<=m['declaringType']<im['typeStart']+im['typeCount']);module=modules[metadata_string(image['nameIndex'])]
        position=pe.offset(number(module['methodPointers']))+((m['token']&0xFFFFFF)-1)*8
        if position!=api['pointerFileOffset']or api['originalToken']!=f"0x{m['token']:08X}"or api['returnTypeContract']['index']!=m['returnType']or api['method']!=metadata_string(m['nameIndex'])or api['declaringType']!=metadata_string(owner['namespaceIndex'])+'.'+metadata_string(owner['nameIndex']):raise ValueError('Original numeric API metadata/module declaration association differs')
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
                scalar(f['default'],'R4')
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
    if {int(k['va'],16)for k in icalls['keys']}!=set(CANONICAL_ICALLS)or bind_icall_caches(bodies,icalls)!=native['internalCallCacheBindings']:raise ValueError('Exact color-correction ICALL/cache identity replay differs')
    for key in icalls['keys']:
        api=key['canonicalOriginalApi'];expected=CANONICAL_ICALLS[int(key['va'],16)]
        matches={(w['registeredEntryVA'],m['methodIndex'])for w in key['registeredWrapperMatches']for m in w['methods']if(m['declaringType'],m['method'])==expected}
        if(api['declaringType'],api['method'])!=expected or matches!={(key['canonicalWrapperEntryVA'],api['methodIndex'])}:raise ValueError('Exact canonical color-correction API/wrapper association differs')
        pointer(api['pointerFileOffset'],key['canonicalWrapperEntryVA'])
        cache=next(r for r in native['internalCallCacheBindings']if r['lookupStringVA']==key['va'])
        if key['canonicalWrapperEntryVA']not in {r['ownerEntryVA']for r in cache['registeredWrapperLookupSites']}:raise ValueError('Canonical color-correction wrapper lacks cache/resolver/dispatch closure')
    return bodies,checked,{'status':'passed','originalVirtualInterfaceRows':inherited_slots,'canonicalIcalls':1,
        'scope':'Current raw module/generic registrations, metadata identities/defaults/slots, complete caller/support/wrapper/texture constructor/numeric data and cache closures; inherited BCL slots and external engine/BCL implementations are not new game-body claims.'}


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
    if len(old_tokens)!=19:raise ValueError('Exact retained leaf inventory differs')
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
    return{'status':'passed','sourceMethodAddresses':addresses,'sourceFields':field_rows,'retainedPriorLeaves':19,'implicitInitializers':3}


def native_contracts(native,bodies):
    if native['summary']!={'types':13,'methods':61,'fields':62,'genericMappings':0,'nativeEntryBodies':53,'nativeFragmentRanges':56}or native['parameterDefaults']or native['exceptionContracts']:raise ValueError('Exact color-correction original inventory/EH/defaults differs')
    sites=bind_icall_caches(bodies,native['internalCallBindings'])
    if sites!=native['internalCallCacheBindings']:raise ValueError('Canonical ICALL cache/resolver/dispatch replay differs')
    usages={int(u['va'],16):u for u in native['metadataUsageSlots']};initializers=[]
    for rid,(name,fields)in INITIALIZERS.items():
        method=next(m for t in native['declarations']for m in t['methods']if m['token']==0x06000000|rid)
        code=sorted([i for b in bodies if any(m['methodDefinitionIndex']==method['methodIndex']for m in b['mappings'])for i in b['instructions']],key=lambda i:i['address'])
        seen=[]
        for index,instruction in enumerate(code):
            if instruction.get('nearTarget')!=0x1854BF930:continue
            literal=next((usages[j['memoryAddress']]['literal']for j in reversed(code[:index])if j.get('memoryAddress')in usages and'literal'in usages[j['memoryAddress']]),None)
            store=next((j for j in code[index+1:index+6]if re.fullmatch(r'mov \[rdx(?:\+[0-9A-F]+h?)?\],eax',j['text'])),None)
            if not store:raise ValueError('Native Shader ID field publication differs')
            offset=re.search(r'\+([0-9A-F]+)h?',store['text']);seen.append((literal,int(offset[1],16)if offset else 0))
        if seen!=[(literal,index*4)for index,literal in enumerate(fields.values())]:raise ValueError('Original native Shader initializer literal/field/order differs')
        initializers.append({'originalToken':f'0x{0x06000000|rid:08X}','fields':seen})
    profile_initializers=[]
    for low,name in [(0x12,'ColorCorrectionLutProfile'),(0x26,'ColorCorrectionCurvesProfile'),(0x38,'BrightnessContrastGammaProfile')]:
        owner=next(t for t in native['declarations']if t['name']==name);method=next(m for m in owner['methods']if m['token']==0x06000000|low)
        code=sorted([i for b in bodies if any(m['methodDefinitionIndex']==method['methodIndex']for m in b['mappings'])for i in b['instructions']],key=lambda i:i['address'])
        stores=[]
        for instruction in code:
            match=re.fullmatch(r'mov dword ptr \[rbx\+([0-9A-F]+)h\],([0-9A-F]+)h',instruction['text'])
            if match:stores.append((int(match[1],16),int(match[2],16)))
        expected=[(next(f['nativeOffset']for f in owner['fields']if f['name']==field),struct.unpack('<I',struct.pack('<f',float(value[:-1])))[0])for field,value in FIELD_INITIALIZERS[name].items()]
        base_enabled=next((i['address']for i in code if i['text']=='mov byte ptr [rbx+20h],1'),None)
        tail=next((i['address']for i in code if i.get('nearTarget')==0x185507030),None)
        if stores!=expected or base_enabled is None or tail is None or not max(i['address']for i in code if i['text'].startswith('mov dword ptr [rbx+'))<base_enabled<tail:raise ValueError('Original profile default writes/base-enabled/ScriptableObject order differs')
        profile_initializers.append({'originalToken':f'0x{0x06000000|low:08X}','fields':stores,'baseEnabledBeforeScriptableObject':True})
    numeric=native['mathDependencies'];conversions={int(b['va'],16):b for b in numeric['nativeBodies']}
    if set(conversions)!={0x1806E3C60,0x1806B5498,0x1806B95A8,0x1847B7E30,0x1854F2F20,0x1854F3470}:raise ValueError('Original floor/sqrt numeric boundary inventory differs')
    if not any('cvttsd2si'in i['text']for i in conversions[0x1806E3C60]['instructions']):raise ValueError('Original float64 CVTT floor conversion absent')
    public={a['methodIndex']:a for a in native['textureConstructorBoundaries']['apis']}
    if set(public)!={151288,151290,151375,151376}:raise ValueError('Original public/internal texture constructor bridge differs')
    return{'status':'passed','canonicalIcallKeys':1,'inlinedCurveEvaluateSites':3,'nativeInitializers':initializers,'numericBoundary':'Original float32 width sqrt then float64 floor/CVTTSD2SI invalid-result contract; host fixture is explicitly bounded, no CRT/FPU/NaN payload equivalence.','textureConstructorBridgeMethods':sorted(public),'profileInitializers':profile_initializers}


def recheck(records):
    for row in records:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Color-correction consumed input changed: '+row['path'])


def negatives(original,recovered,native,texts,bodies,apis,out):
    passed=[]
    def rejects(label,fn):
        try:fn()
        except(ValueError,KeyError,IndexError,StopIteration,struct.error):passed.append(label);return
        raise ValueError('Mutation guard accepted '+label)
    def owner(record,token):return next(t for t in record['types']if t['originalToken']==token)
    def method(record,token):return next(m for t in record['types']for m in t['methods']if m['originalToken']==token)
    for label,change in[
        ('BeforeFieldInit',lambda r:owner(r,'0x02000005').__setitem__('flags',1)),
        ('type logical token',lambda r:owner(r,'0x02000008').__setitem__('originalToken','0x0200000C')),
        ('method token association',lambda r:method(r,'0x06000009').__setitem__('originalToken','0x0600000A')),
        ('method flags',lambda r:method(r,'0x06000511').__setitem__('flags',6)),
        ('field token association',lambda r:owner(r,'0x02000008')['fields'][1].__setitem__('originalToken','0x04000012')),
        ('exact compiler type alias',lambda r:owner(r,'0x02000006').__setitem__('name','ImageEffects.ColorCorrectionLutStructure.ColorCorrectionLut/OtherCache')),
        ('exact compiler field alias',lambda r:owner(r,'0x02000006')['fields'][0].__setitem__('name','OtherNormalizer')),
        ('profile generic parent',lambda r:owner(r,'0x02000007').__setitem__('parent','System.Object')),
        ('interface owner',lambda r:owner(r,'0x020000B9').__setitem__('interfaces',[])),
        ('ref parameter flags',lambda r:method(r,'0x06000014')['parameters'][0].__setitem__('type','ImageEffects.ColorCorrectionLutStructure.ColorCorrectionLutSettings')),
        ('constant exact bits',lambda r:next(f for f in owner(r,'0x02000010')['fields']if f['name']=='MinGamma').__setitem__('constant',0.2)),
        ('implicit cctor extra operation',lambda r:next(m for m in owner(r,'0x02000005')['methods']if '::.cctor()'in m['signature'])['body'].insert(0,'IL_0000: nop')),
        ('implicit cctor fake Token',lambda r:next(m for m in owner(r,'0x02000009')['methods']if '::.cctor()'in m['signature']).__setitem__('originalToken','0x0600001F')),
        ('profile default/base order',lambda r:method(r,'0x06000012')['body'].reverse()),
        ('curve allocation/dirty order',lambda r:method(r,'0x06000019')['body'].__setitem__(1,'IL_0001: ldc.i4 768')),
        ('property token association',lambda r:owner(r,'0x02000005')['properties'][0].__setitem__('originalToken','0x17000002')),
        ('return flags',lambda r:method(r,'0x0600050D').__setitem__('returnFlags',1)),
    ]:
        changed=copy.deepcopy(recovered);change(changed);rejects(label,lambda:compare_contracts(original,changed,native))
    for label,name,before,after in[
        ('source original RVA','ColorCorrectionLut','RVA = "0x49ED3E0"','RVA = "0x49ED430"'),
        ('source field offset','RgbCurves','Offset = "0x8"','Offset = "0x4"'),
        ('LUT flatten orientation','ColorCorrectionLut','(dimension - j - 1)','(dimension - j)'),
        ('curve dirty clear ordering','ColorCorrectionCurves','_currentDirty = false;','_currentDirty = true;'),
        ('BCG current receiver','BrightnessContrastGamma','ref _value.Current','ref VolumeValue.Current'),
        ('static property literal','BrightnessContrastGamma','Shader.PropertyToID("_BCG")','Shader.PropertyToID("_Wrong")'),
        ('profile default','ColorCorrectionLutProfile','_lutLerpAmount = 0.6f','_lutLerpAmount = 0.5f'),
        ('prior leaf provenance','ColorCorrectionLutProfile','evidence/renderstack-leaf-accessors-recovery.json.','evidence/wrong.json.'),
    ]:
        if before not in texts[name]:raise ValueError('Source mutation anchor absent: '+label)
        changed=dict(texts);changed[name]=changed[name].replace(before,after);rejects(label,lambda:validate_source(native,changed))
    changed=copy.deepcopy(native);changed['internalCallBindings']['keys'][0]['canonicalOriginalApi']['method']='EvaluateAlias';rejects('canonical ICALL API identity',lambda:guard_raw(changed))
    changed=copy.deepcopy(native);changed['internalCallCacheBindings'][0]['matchedCacheVA']='0x0';rejects('ICALL shared lazy cache',lambda:native_contracts(changed,bodies))
    changed=copy.deepcopy(bodies);changed[0]['instructions'].pop(0);rejects('native CFG entry ownership',lambda:validate_fragments(changed,{int(r['targetVA'],16)for r in native['externalTailTransfers']}))
    changed=copy.deepcopy(native);row=changed['selectedDataConstants'][0];raw=bytearray.fromhex(row['bytesHex']);raw[0]^=1;row['bytesHex']=raw.hex();rejects('raw native constant range',lambda:guard_raw(changed))
    changed=copy.deepcopy(native);changed['declarations'][0]['fields'][0]['nativeOffset']+=4;rejects('original field registration layout',lambda:guard_raw(changed))
    changed=copy.deepcopy(native);next(f for t in changed['declarations']for f in t['fields']if f.get('default',{}).get('value')==2.0)['default']['value']=3.0;rejects('original scalar default value',lambda:guard_raw(changed))
    changed=copy.deepcopy(native);changed['textureConstructorBoundaries']['apis'].pop();rejects('public/internal texture bridge',lambda:native_contracts(changed,bodies))
    required=consumed_json(apis['requiredApiEvidence'])
    for label,change in[
        ('invented SDK API',lambda r:r['apis'][0].__setitem__('originalSignature','System.Void UnityEngine.Texture3D::InventedDispose()')),
        ('SDK method flags',lambda r:r['apis'][0].__setitem__('flags',0)),
        ('missing actual SDK call owner',lambda r:r.__setitem__('actualSourceOwnerCount',12)),
    ]:
        changed=copy.deepcopy(required);change(changed);path=out/(label.replace(' ','-')+'.json');path.write_text(json.dumps(changed)+'\n',encoding='utf-8',newline='\n');rejects(label,lambda:guard_required_apis(native,path))
    changed=copy.deepcopy(apis['requiredApiEvidence']);changed['sha256']='0'*64;rejects('consumed artifact identity',lambda:consumed_json(changed))
    return{'status':'passed','guards':passed,'scope':'Every negative uses an independent fresh in-memory copy or separate temporary API JSON. Original module/source/contracts/current evidence are never mutated.'}


def permanent_inputs():
    paths=readers([Path(__file__),ROOT/'tools/inspect_renderstack_color_correction.py',ROOT/'tools/recover_renderstack_color_correction.py'])
    paths+=[ROOT/PROJECT,ROOT/'Directory.Build.props',ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'evidence/registration-feasibility.json',ROOT/'evidence/renderstack-leaf-accessors-recovery.json',GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll']
    paths+=[p for p in (ROOT/'tools/verify-renderstack-color-correction').glob('*')if p.is_file()]
    paths+=[ROOT/'tools/verify-renderstack-camera-resources'/name for name in ['Fixtures.cs','CameraFixtures.cs','RenderUtilsFixtures.cs']]
    for item in ET.parse(ROOT/PROJECT).getroot().iter('Compile'):
        path=(ROOT/PROJECT).parent/item.attrib['Include']
        if 'out/renderstack-color-correction/fixtures'not in path.as_posix():paths.append(path)
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    paths+=[header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h',header.parent/'vm-utils/BlobReader.cpp',header.parent/'utils/MemoryRead.cpp']
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule','mscorlib','RenderStack']:
        paths.append(GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'))
    paths+=[ROOT/'out/animation-reference-inputs'/name for name in ['Il2CppDummyDll.dll','UnityEngine.CoreModule.dll','UnityEngine.AnimationModule.dll','reference-provenance.json']]
    return list(dict.fromkeys(p.resolve()for p in paths))


def main():
    out=ROOT/'out/renderstack-color-correction/final';out.mkdir(parents=True,exist_ok=True)
    before=[identity(p)for p in permanent_inputs()];by_path={r['path']:r for r in before}
    native=collect();native_id=identity(ROOT/NATIVE)
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]+[native['internalCallBindings']['completeWrapperDecoder']]+native['textureConstructorBoundaries']['decoderInputs']+native['mathDependencies']['additionalDecoderInputs']
    bodies,raw_count,raw_evidence=guard_raw(native);native_checks=native_contracts(native,bodies)
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()};source_checks=validate_source(native,texts)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',config,'--verbosity','quiet'],log);match=re.search(r'^RENDERSTACK_COLOR_CORRECTION_OK checks=(\d+)$',output,re.M)
        if not match:raise ValueError('Actual-source color-correction behavioral marker absent')
        runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    generated+=[identity(p)for p in (ROOT/'out/renderstack-color-correction/fixtures').glob('Derived*.cs')]
    original,recovered,contract=contracts(out,native)
    assembly=ROOT/'out/managed/VerifyRenderStackColorCorrection/Release/net9.0/GameAssembly.RenderStackColorCorrection.Verification.dll'
    apis=collect_required_apis(assembly,out,native);mutants=negatives(original,recovered,native,texts,bodies,apis,out)
    methods=[]
    recovered_bodies={**BODIES,**{low:(name,';\n'.join('Shader.PropertyToID("'+literal+'") -> '+field for field,literal in fields.items()))for low,(name,fields)in INITIALIZERS.items()}}
    for low,(name,body)in recovered_bodies.items():
        token=0x06000000|low;t=next(t for t in native['declarations']if any(m['token']==token for m in t['methods']));m=next(m for m in t['methods']if m['token']==token)
        ranges=[{k:b[k]for k in ['va','rva','fileOffset','endExclusive','sha256','ownerEntryVA']}for b in bodies if any(x['methodDefinitionIndex']==m['methodIndex']for x in b['mappings'])]
        if not ranges:raise ValueError('Recovered original method lacks registered native body')
        methods.append({'originalToken':f'0x{token:08X}','dummyToken':f'0x{token:08X}','methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex'],'declaringType':t['logicalTypeName'],'method':m['name'],'sourceFile':SOURCES[name],'nativeRvas':sorted({r['rva']for r in ranges}),'nativeBodies':ranges,'body':body,'sourceBodyNormalizedSha256':hashlib.sha256(body_normalized(body).encode()).hexdigest(),'status':'managed-verified'})
    if len(methods)!=42:raise ValueError('Exact new color-correction promotion inventory differs')
    reviewed=[]
    for t in native['declarations']:
        name=t['name']if t['name']!='<>O'else t['logicalTypeName'].rsplit('/',1)[0].rsplit('.',1)[-1]
        reviewed.append({'declaringType':t['logicalTypeName'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':SOURCES[name],'fieldCount':t['field_count'],'methodCount':t['method_count'],'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
    final_inputs=before+generated+[native_id,contract['retainedContracts'],contract['derivedReader'],contract['verifierAssembly'],apis['requiredApiEvidence'],apis['reader']]+apis['inputs']
    recheck(final_inputs);guard_raw(native);validate_source(native,texts);recheck(final_inputs)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'42 new color-correction/LUT/curves/BCG/RgbCurves bodies in ten actual source files, including three implicit Shader initializers. Nineteen prior leaf bodies/annotations remain unchanged and independently rebound; no duplicate promotion.','binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_id,'proofTool':by_path[str(Path(__file__).resolve())],'methods':methods,'reviewedTypes':reviewed,
        'sourceFiles':[{'sourceFile':path,'sha256':by_path[str((ROOT/'src/RenderStack'/path).resolve())]['sha256']}for path in SOURCES.values()],
        'counts':{'newMethods':42,'completeTypes':13,'completeClasses':9,'completeStructs':4,'declarationTypes':13,'declarationMethods':61,'fields':62,'retainedPriorLeaves':19,'properties':contract['properties'],'nativeEntries':53,'nativeFragments':56,'canonicalIcallKeys':1,'languageHandlerEhContexts':0,'unknownSelectedBodies':0,'actualSourceFiles':16},
        'contractComparison':contract,'nativeContracts':native_checks,'nativeRawContracts':raw_evidence,'sourceContracts':source_checks,'requiredApiContracts':apis,'mutationGuards':mutants,'currentRawRangesChecked':raw_count,'generatedInputs':generated,
        'managedVerification':{'project':PROJECT,'runs':runs,'sourceInputs':before,'fixtureBoundary':'Sixteen actual linked game sources execute together: all ten owned color/RgbCurves files, VolumeValue<T>, ImageEffectProfile<T>/base, IImageEffect, RenderResult and RenderStackUtils. Unity object liveness, textures/pixels/materials/curves/command buffers/Shader, CameraPurpose and ImageEffectContext are explicit recording/failure boundaries. Fixture derivation changes external fixtures only and never adapts game sources. No original native/client/engine/GPU execution.'},
        'verificationInputConsistency':'All permanent transitive tools, writers, actual linked sources/project/tests/fixture templates/props, original PE/metadata/registration/SDK/game assemblies/Cecil/Iced/headers and annotation preparation inputs are captured before collection. Native/decoder/fixture/contract/API generated identities are checked before consumption and again after both managed runs, strict contracts and fresh-copy negatives; current raw ranges/CFG/source are rebound, then every identity is checked immediately before publication. Source/proof hashes use the captured immutable identities.',
        'representations':{'compilerCacheTypeAliases':TYPE_ALIASES,'compilerCacheFieldAliases':FIELD_ALIASES,'implicitInitializers':[f'0x{0x06000000|low:08X}'for low in INITIALIZERS],'refReadonlyDependency':'Only original VolumeValue<T>.get_Current token0x060019C9 may use the compiler-required InAttribute modreq around its exact original T& return. Source raw signatures and exact original byref token remain recorded; no general modifier removal.','structSourceOffsets':'Serialized source offsets omit the sixteen-byte native boxed object header; original field registration offsets are independently compared.'},
        'reviewDecisions':['LUT validation uses first-height capture followed by Unity liveness and a fresh height/width floor(sqrt(width)) comparison; loose non-square widths can pass. Conversion retains original checked-array failure order and inverted green-row indexing.','LUT Render copies the entire Current settings before texture-width/material calls. Curves snapshot RGB references only in ApplyCurrent, then reread each channel during callbacks and evaluate all three before any pixel writes. BCG retains the Current receiver but rereads profile coefficients after the first vector upload.','VolumeValue disposal precedes all destruction; materials/texture fields remain stored. Constructor and upload failures expose publication order without added rollback.'],
        'limitations':['No original native/Unity/GPU/client execution, shader output, full engine implementation, renderer completion or ABI compatibility claim.','Texture allocation, pixel upload, engine liveness and graphics calls are explicit recording fixtures. AnimationCurve.Evaluate/Linear fixture values are selected boundary results; original interpolation/tangents/wrap modes are not reimplemented or claimed equivalent.','Mathf clamp/max fixtures retain tested finite/NaN/signed-zero branch contracts; sqrt/floor fixtures retain selected width and CVTT invalid-result behavior. Original CRT/FPU mode, NaN payloads, overflow allocation and arbitrary native-memory behavior remain external.','Current selected native methods have no language-handler EH. Managed failure/reentry checks validate recovered partial effects; arbitrary concurrency and IL2CPP runtime exception machinery remain external.','The only declaration aliases are three exact original compiler cache holder/field names. Three cctors use ordered field initializers with exact emitted IL to preserve BeforeFieldInit; no original declaration flags are weakened.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'output':PROOF,'newMethods':42,'completeTypes':13,'checksPerConfiguration':runs[0]['checks'],'mutationGuards':len(mutants['guards']),'rawRanges':raw_count,'requiredApis':apis['requiredApiCount'],'status':'passed'}))


if __name__=='__main__':main()
