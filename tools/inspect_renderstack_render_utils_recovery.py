"""Strict original/native/source contracts for the complete render utility closure."""
import copy,hashlib,json,re,struct,sys,xml.etree.ElementTree as ET
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_runtime_startup import StartupPE
from inspect_metadata107 import read_header,determine_widths,schemas,make_struct
from inspect_registration import METADATA_FIELDS
from inspect_type_contracts import constant_value
from inspect_renderstack_render_utils import collect,validate_fragments,bind_icall_caches,CANONICAL_ICALLS,guard_field_rva_blobs,collect_required_apis,guard_required_apis
from inspect_renderstack_camera_resources_recovery import run,shape
from inspect_renderstack_camera_renderer_recovery import type_name as base_type_name
from recover_renderstack_volumes import member_body,normalized
from recover_renderstack_render_utils import BODIES
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
SOURCE='RenderStackStructure/Utils/RenderStackUtils.cs'
NATIVE='evidence/renderstack-render_utils-native.json'
PROOF='evidence/renderstack-render_utils-recovery.json'
PROJECT='tools/verify-renderstack-render-utilities/VerifyRenderStackRenderUtilities.csproj'
PREFIX='RenderStackStructure.Utils.RenderStackUtils'
NEW=set(range(0x1294,0x12A9))-{0x12A4,0x12A5}
OLD={0x12A4,0x12A5,0x12A9}
NULL_DEFAULTS={(0x0600129E,'prop'),(0x0600129F,'prop'),(0x0600129F,'viewport'),(0x060012A0,'viewport'),(0x060012A3,'properties')}


def read_contracts(out):
    template=ROOT/'tools/read_global_events_contracts.ps1';text=template.read_text(encoding='utf-8-sig')
    prefix=r'''function OriginalToken($value) {
    $tokens=@($value.CustomAttributes | Where-Object {$_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute'} | ForEach-Object {
        $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object {$_.Argument.Value}
    })
    if($tokens.Count -eq 0) {return $null}
    if($tokens.Count -ne 1) {throw 'Original TokenAttribute association is absent or ambiguous'}
    return ('0x{0:X8}' -f [Convert]::ToUInt32($tokens[0],16))
}
'''
    text=text.replace('function Attrs($value) {',prefix+'function Attrs($value) {')
    before='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @('RenderStackStructure.Utils.RenderStackUtils','RenderStackStructure.Utils.RenderStackUtils/USE_PROJ') } | ForEach-Object {"
    if text.count(before)!=1:raise ValueError('Cecil type template changed')
    text=text.replace(before,after)
    before='genericParameters=(Generics $t);attributes=(Attrs $t)'
    if text.count(before)!=1:raise ValueError('Cecil type layout template changed')
    text=text.replace(before,'packingSize=[int]$t.PackingSize;classSize=[int]$t.ClassSize;'+before)
    before='implementationFlags=[int]$_.ImplAttributes;parameters='
    if text.count(before)!=1:raise ValueError('Cecil return contract template changed')
    text=text.replace(before,'implementationFlags=[int]$_.ImplAttributes;returnAttributes=(Attrs $_.MethodReturnType);returnFlags=[int]$_.MethodReturnType.Attributes;parameters=')
    for kind in ['Property','Event']:
        before='[ordered]@{name=$_.Name;type=$_.'+kind+'Type.FullName;flags='
        after='[ordered]@{originalToken=(OriginalToken $_);name=$_.Name;type=$_.'+kind+'Type.FullName;flags='
        if text.count(before)!=1:raise ValueError('Cecil property/event identity template changed')
        text=text.replace(before,after)
    before="name=$t.FullName;token=('0x{0:X8}' -f $t.MetadataToken.ToUInt32());"
    after="name=$t.FullName;originalToken=(OriginalToken $t);token=('0x{0:X8}' -f $t.MetadataToken.ToUInt32());"
    if text.count(before)!=1:raise ValueError('Cecil type identity template changed')
    text=text.replace(before,after)
    before="signature=$_.FullName;token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    after="signature=$_.FullName;originalToken=(OriginalToken $_);token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    if text.count(before)!=1:raise ValueError('Cecil method identity template changed')
    text=text.replace(before,after)
    before='[ordered]@{name=$_.Name;type=$_.FieldType.FullName;flags='
    after='[ordered]@{originalToken=(OriginalToken $_);name=$_.Name;type=$_.FieldType.FullName;flags='
    if text.count(before)!=1:raise ValueError('Cecil field identity template changed')
    text=text.replace(before,after)
    before='parameters=(Params $_);genericParameters=(Generics $_);attributes=(Attrs $_);body='
    if text.count(before)!=1:raise ValueError('Cecil overrides template changed')
    text=text.replace(before,'overrides=@($_.Overrides | ForEach-Object FullName);'+before)
    before='references=@($assembly.MainModule.AssemblyReferences | ForEach-Object FullName)'
    constants="""references=@($assembly.MainModule.AssemblyReferences | ForEach-Object FullName)
            engineConstants=@($assembly.MainModule.GetTypes() | Where-Object { $_.IsEnum -and $_.FullName -in @('UnityEngine.MeshTopology','UnityEngine.HideFlags','UnityEngine.Rendering.MeshUpdateFlags','UnityEngine.Rendering.RenderBufferLoadAction','UnityEngine.Rendering.RenderBufferStoreAction','UnityEngine.Rendering.BuiltinRenderTextureType','UnityEngine.Rendering.CommandBufferExecutionFlags','UnityEngine.Rendering.RTClearFlags','UnityEngine.Rendering.RenderTextureSubElement') } | ForEach-Object {
                [ordered]@{name=$_.FullName;fields=@($_.Fields | Where-Object HasConstant | ForEach-Object {[ordered]@{name=$_.Name;value=$_.Constant}})}
            })"""
    if text.count(before)!=1:raise ValueError('Cecil engine literal template changed')
    text=text.replace(before,constants)
    before='engineConstants=@('
    arrays="""initializedArrays=@($assembly.MainModule.GetTypes() | Where-Object FullName -eq 'RenderStackStructure.Utils.RenderStackUtils' | ForEach-Object {$_.Methods} | ForEach-Object {
                $method=$_
                foreach($instruction in $method.Body.Instructions) {
                    if($instruction.OpCode.Code -eq [Mono.Cecil.Cil.Code]::Ldtoken -and $instruction.Operand -is [Mono.Cecil.FieldReference]) {
                        $field=$instruction.Operand.Resolve()
                        if($field.InitialValue.Length -gt 0) {[ordered]@{originalMethodToken=(OriginalToken $method);field=$field.FullName;bytesHex=[Convert]::ToHexString($field.InitialValue).ToLowerInvariant()}}
                    }
                }
            })
            engineConstants=@("""
    if text.count(before)!=1:raise ValueError('Cecil initialized data template changed')
    text=text.replace(before,arrays)
    helper=out/'read-selected-contracts.ps1';helper.write_text(text,encoding='utf-8',newline='\n')
    path=out/'selected-contracts.json'
    assembly=ROOT/'out/managed/VerifyRenderStackRenderUtilities/Release/net9.0/GameAssembly.RenderStackRenderUtilities.Verification.dll'
    global CONTRACT_INPUTS
    CONTRACT_INPUTS=[identity(helper),identity(assembly)]
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(path)],out/'contract-reader.log')
    raw=path.read_bytes();record=identity(path)
    if hashlib.sha256(raw).hexdigest()!=record['sha256']:raise ValueError('Contract output changed at consumption')
    CONTRACT_INPUTS.append(record)
    for row in CONTRACT_INPUTS:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Contract input changed during consumption')
    return json.loads(raw.decode('utf-8-sig'))


def type_name(c):
    primitives={'VOID':'Void','BOOLEAN':'Boolean','I4':'Int32','U4':'UInt32','R4':'Single','R8':'Double','I':'IntPtr','U':'UIntPtr'}
    if c['kind']in primitives and(c.get('namespace'),c.get('name'))!=('System',primitives[c['kind']]):raise ValueError('Native primitive kind/name differs')
    if c['kind']=='PTR':return type_name(c['element'])+'*'+('&'if c.get('byref')else '')
    if c['kind']=='GENERICINST':return type_name(c['definition'])+'<'+','.join(type_name(v)for v in c['arguments'])+'>'+('&'if c.get('byref')else '')
    return base_type_name(c)


def owner_name(t):return PREFIX if t['token']==0x020002C2 else PREFIX+'/USE_PROJ'


def generics(before,after,container=None,owner=None):
    if len(before)!=len(after):raise ValueError('Native/original generic arity differs')
    if after and(not container or container['ownerIndex']!=owner or container['type_argc']!=len(after)or not container['is_method']):raise ValueError('Native generic container owner/kind/arity differs')
    for i,(p,q)in enumerate(zip(before,after)):
        if p['name']!=q['name']or p['flags']!=q['flags']or p['constraints']!=[type_name(c)for c in q['constraints']]or q['num']!=i or q['genericParameterIndex']!=container['genericParameterStart']+i:raise ValueError('Native/original generic name/flags/constraints/index differs')


def bind_native(original,native):
    original_types={t['originalToken']:t for t in original['types']};bindings=[];field_bindings=[]
    reference=json.loads((ROOT/'src/RenderStack/.type-reference-map.json').read_text());reference={int(r['originalToken'],16):r for r in reference['types']}
    for t in native['declarations']:
        token=f"0x{t['token']:08X}";prior=original_types.get(token);owner=owner_name(t);mapped=reference.get(t['token'])
        if not prior or not mapped or prior['name']!=owner or mapped['name']!=owner or mapped['primarySourcePath']!=SOURCE or prior['flags']!=t['flags']:raise ValueError('Native/original/map type token/owner/flags differ')
        parent=type_name(t['parentTypeContract'])
        if t['token']==0x020002C3:
            # GlobalMetadata.cpp sets enum element/cast class from parentIndex,
            # then explicitly replaces the runtime parent with enum_class.
            if not(t['bitfield']&2)or parent!='System.Int32'or type_name(t['fields'][0]['typeContract'])!=parent or t['fields'][0]['name']!='value__':raise ValueError('Exact original enum underlying/runtime-parent binding differs')
            parent='System.Enum'
        if prior['parent']!=parent or prior['interfaces']!=[type_name(c)for c in t['interfaceTypeContracts']]:raise ValueError('Native/original type hierarchy differs')
        if prior['genericParameters']or t['genericContainerIndex']!=-1:raise ValueError('Selected static class/enum unexpectedly generic')
        methods={m['originalToken']:m for m in prior['methods']};fields={f['originalToken']:f for f in prior['fields']};signatures={}
        for m in t['methods']:
            method_token=f"0x{m['token']:08X}";p=methods.get(method_token)
            signature=type_name(m['returnTypeContract'])+' '+owner+'::'+m['name']+'('+','.join(type_name(q['typeContract'])for q in m['parameters'])+')'
            if not p or p['signature']!=signature or p['flags']!=m['flags']or p['implementationFlags']!=m['iflags']or p['returnFlags']!=int(m['returnTypeContract']['attrs'],16):raise ValueError('Native/original method token/owner/return/signature/flags differ')
            generics(p['genericParameters'],m['genericParameters'],m['genericContainer'],m['methodIndex'])
            variables={g['genericParameterIndex']:g for g in m['genericParameters']}
            def check_variable(c):
                if c['kind']in ('VAR','MVAR'):
                    g=variables.get(c['genericParameterIndex'])
                    if c['kind']!='MVAR'or not g or c.get('name')!=g['name']or c.get('genericParameterNumber')!=g['num']or g['ownerIndex']!=m['genericContainerIndex']:raise ValueError('Native method variable kind/owner/name/index differs')
                for key in ['element','definition','declaringType']:
                    if key in c:check_variable(c[key])
                for c in c.get('arguments',[]):check_variable(c)
            check_variable(m['returnTypeContract'])
            if len(p['parameters'])!=len(m['parameters']):raise ValueError('Native/original parameter arity differs')
            for a,b in zip(p['parameters'],m['parameters']):
                check_variable(b['typeContract'])
                if a['name']!=b['name']or a['flags']!=int(b['typeContract']['attrs'],16):raise ValueError('Native/original parameter names/flags differ')
            signatures[m['token']]=signature
            bindings.append({'originalToken':method_token,'dummyToken':p['token'],'declaringType':owner,'methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalSignature':signature})
        for f in t['fields']:
            p=fields.get(f"0x{f['token']:08X}")
            if not p or(p['name'],p['type'],p['flags'])!=(f['name'],type_name(f['typeContract']),int(f['typeContract']['attrs'],16)):raise ValueError('Native/original field token/owner/type/flags differ')
            if 'default'in f and(not p['hasConstant']or p['constant']!=f['default']['value']):raise ValueError('Native/original field constant differs')
            field_bindings.append({'originalToken':f"0x{f['token']:08X}",'declaringType':owner,'field':f['name'],'type':type_name(f['typeContract']),'flags':p['flags'],'nativeOffset':f['nativeOffset']})
        for p in t['properties']:
            before=next((q for q in prior['properties']if q['originalToken']==f"0x{p['token']:08X}"),None)
            if not before or(before['name'],before['type'],before['flags'],before['get'],before['set'])!=(p['name'],type_name(p['typeContract']),p['attrs'],signatures.get(p['getterToken']),signatures.get(p['setterToken'])):raise ValueError('Native/original property token/type/accessor differs')
    if len(original_types)!=2 or len(bindings)!=22 or len(field_bindings)!=7:raise ValueError('Complete original declaration inventory differs')
    return bindings,field_bindings


def exact_initializer(method):
    expected=['ldstr "_MainTex"','call System.Int32 UnityEngine.Shader::PropertyToID(System.String)',
        'stsfld System.Int32 '+PREFIX+'::MainTexId','ldc.i4.0',
        'stsfld '+PREFIX+'/USE_PROJ '+PREFIX+'::UseProj','ret']
    actual=[re.sub(r'^IL_[0-9A-Fa-f]+:\s*','',line)for line in method['body']]
    if method['signature']!='System.Void '+PREFIX+'::.cctor()'or method['flags']!=6289 or method['implementationFlags']!=0 or actual!=expected:raise ValueError('Exact ordered six-op implicit initializer differs')


def compare_contracts(original,recovered,native):
    methods,fields=bind_native(original,native);a=copy.deepcopy(original);b=copy.deepcopy(recovered);repairs=[]
    old={t['originalToken']:t for t in a['types']};new={t['originalToken']:t for t in b['types']}
    if set(old)!=set(new)or len(old)!=2:raise ValueError('Exact source type token inventory differs')
    enum=new['0x020002C3'];underlying=next((f for f in enum['fields']if f['name']=='value__'),None)
    if not underlying or underlying['originalToken']is not None or(underlying['type'],underlying['flags'],underlying['hasConstant'],underlying['attributes'])!=('System.Int32',1542,False,[]):raise ValueError('Exact compiler-owned enum backing field representation differs')
    underlying['originalToken']='0x0400126B'
    old_cctor=next(m for m in old['0x020002C2']['methods']if m['originalToken']=='0x060012A9')
    cctors=[m for m in new['0x020002C2']['methods']if m['signature']=='System.Void '+PREFIX+'::.cctor()']
    if len(cctors)!=1 or cctors[0]['originalToken']is not None:raise ValueError('Exact compiler-owned initializer token representation differs')
    exact_initializer(cctors[0]);cctors[0]['originalToken']='0x060012A9'
    if not old['0x020002C2']['flags']&0x100000 or not new['0x020002C2']['flags']&0x100000:raise ValueError('Original BeforeFieldInit flag was removed')
    defaults={(int(p['originalMethodToken'],16),p['parameter']):p for p in native['parameterDefaults']}
    if len(defaults)!=10 or {k for k,p in defaults.items()if p['dataIndex']==-1}!=NULL_DEFAULTS:raise ValueError('Exact original optional default inventory differs')
    for t in a['types']:
        for m in t['methods']:
            for p in m['parameters']:
                key=int(m['originalToken'],16),p['name']
                if key not in defaults:
                    if p['hasConstant']:raise ValueError('Original unexpected parameter Constant')
                    continue
                row=defaults[key]
                if p['flags']!=0x1010:raise ValueError('Original default parameter flags differ')
                if key in NULL_DEFAULTS:
                    if p['hasConstant']or row['value']is not None or row['rawBytes']or row['metadataFileOffset']is not None:raise ValueError('Exact missing DummyDLL null Constant repair differs')
                    p['hasConstant']=True;p['constant']=None
                    repairs.append({'originalMethodToken':m['originalToken'],'parameter':p['name'],'originalFlags':0x1010,'dummyConstantPresent':False,'sourceConstant':None,'nativeDefaultRow':row})
                elif not p['hasConstant']or p['constant']!=row['value']:raise ValueError('Existing original default Constant differs')
    for token,p in old.items():
        q=new[token]
        for category,key in [('methods','signature'),('fields','name'),('properties','name'),('events','name')]:
            owners={v['originalToken']:v[key]for v in p[category]}
            if len(owners)!=len(p[category])or len(q[category])!=len(p[category])or any(owners.get(v['originalToken'])!=v[key]for v in q[category]):raise ValueError('Per-declaration tokenÃƒÆ’Ã†â€™Ãƒâ€ Ã¢â‚¬â„¢ÃƒÆ’Ã¢â‚¬Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã‚Â ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬ÃƒÂ¢Ã¢â‚¬Å¾Ã‚Â¢ÃƒÆ’Ã†â€™Ãƒâ€ Ã¢â‚¬â„¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€¦Ã‚Â¡ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã†â€™Ãƒâ€ Ã¢â‚¬â„¢ÃƒÆ’Ã¢â‚¬Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã†â€™Ãƒâ€ Ã¢â‚¬â„¢ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã¢â‚¬Â¦Ãƒâ€šÃ‚Â¡ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€ Ã¢â‚¬â„¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â‚¬Å¡Ã‚Â¬Ãƒâ€¦Ã‚Â¡ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â ÃƒÆ’Ã†â€™Ãƒâ€ Ã¢â‚¬â„¢ÃƒÆ’Ã¢â‚¬Â ÃƒÂ¢Ã¢â€šÂ¬Ã¢â€žÂ¢ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã†â€™Ãƒâ€ Ã¢â‚¬â„¢ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã¢â‚¬Â¦Ãƒâ€šÃ‚Â¡ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã†â€™Ãƒâ€ Ã¢â‚¬â„¢ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã†â€™Ãƒâ€šÃ‚Â¢ÃƒÆ’Ã‚Â¢ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡Ãƒâ€šÃ‚Â¬ÃƒÆ’Ã¢â‚¬Â¦Ãƒâ€šÃ‚Â¾ÃƒÆ’Ã†â€™ÃƒÂ¢Ã¢â€šÂ¬Ã…Â¡ÃƒÆ’Ã¢â‚¬Å¡Ãƒâ€šÃ‚Â¢owner/signature association differs')
            for record in [p,q]:record[category].sort(key=lambda v:v[key])
        if shape(p)!=shape(q):raise ValueError('Strict complete original/source declaration differs: '+p['name'])
    return {'types':2,'methods':22,'fields':7,'properties':2,'nativeOriginalMethodBindings':methods,'nativeOriginalFieldBindings':fields,'missingNullConstantRepairs':repairs,
        'compilerOwnedRepresentations':[{'originalToken':'0x0400126B','declaringType':PREFIX+'/USE_PROJ','field':'value__','reason':'C# emits the exact enum underlying field without an applicable source Token annotation.'},
            {'originalToken':'0x060012A9','signature':old_cctor['signature'],'reason':'C# field initializers retain BeforeFieldInit and exact six-op ordered body; original Token/Address remain in source comment and prior camera-resources proof ownership.'}]}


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
    icalls = native['internalCallBindings']; dependencies = native['matrixBoundaries']
    validate_fragments(dependencies['nativeRegions'])
    for row in bodies + support + retained['retainedExceptionAnalysis'] + [native['noNormalReturnHelper']] + icalls['nativeWrapperRegions'] + icalls['keys'] + native['selectedDataConstants'] + dependencies['initialRegions'] + dependencies['nativeRegions'] + dependencies['dataConstants']:
        raw(row)
    for row in native['nativeContainers'] + dependencies['initialRegions'] + dependencies['nativeRegions']:
        if 'unwindBytesHex' in row:
            function = pe.function(number(row.get('ownerEntryVA', row['va'])))
            if not function or not function[2] or pe.offset(function[2]) != row['unwindFileOffset']:
                raise ValueError('Original code-to-unwind pointer association differs')
            raw(row, offset='unwindFileOffset', key='unwindBytesHex', digest='unused')
    for context in native['exceptionContracts']:
        # The selected original methods currently have no language-handler EH.
        # Refuse a changed schema rather than silently dropping handler tables.
        raise ValueError('New render-utility language-handler EH requires an explicit raw table guard: ' + str(context))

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
    if {c['originalToken']for c in native['genericContexts']}!={'0x060012A6','0x060012A7'}:raise ValueError('Exact original generic context owner inventory differs')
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
                if t['token']!=0x020002C3 or f['default']['typeIndex']!=t['parentIndex']:raise ValueError('Unexpected enum underlying constant binding')
                scalar(f['default'],'I4')
        for m in t['methods']:
            original_method=metadata_row('methods',m['methodIndex'])
            if any(m[k]!=original_method[k]for k in original_method)or m['slot']!=65535 or not m['flags']&0x10:raise ValueError('Selected static original method row/slot differs')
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
    matrix=native['matrixBoundaries'];layout=matrix['layout']
    offsets=raw(layout['fieldOffsetTable']);size=raw(layout['sizeRecord'])
    for row in [layout['fieldOffsetTable'],layout['sizeRecord']]:
        raw(row,offset='registrationPointerFileOffset',key='registrationPointerBytesHex',digest='unused')
    if struct.unpack_from('<II',size)!=(80,64)or list(struct.unpack('<'+'i'*len(layout['fields']),offsets))!=[f['nativeOffset']for f in layout['fields']]:raise ValueError('Original Matrix4x4 size/field offsets differ')
    required={f'm{r}{c}':16+(c*4+r)*4 for r in range(4)for c in range(4)}
    actual={f['name']:f['nativeOffset']for f in layout['fields']}
    if any(actual.get(k)!=v for k,v in required.items()):raise ValueError('Original column-major Matrix4x4 layout differs')
    if {int(k['va'],16)for k in icalls['keys']}!=set(CANONICAL_ICALLS)or bind_icall_caches(bodies,icalls)!=native['internalCallCacheBindings']:raise ValueError('Exact utility ICALL/cache identity replay differs')
    for key in icalls['keys']:
        api=key['canonicalOriginalApi'];expected=CANONICAL_ICALLS[int(key['va'],16)]
        matches={(w['registeredEntryVA'],m['methodIndex'])for w in key['registeredWrapperMatches']for m in w['methods']if(m['declaringType'],m['method'])==expected}
        if(api['declaringType'],api['method'])!=expected or matches!={(key['canonicalWrapperEntryVA'],api['methodIndex'])}:raise ValueError('Exact canonical utility API/wrapper association differs')
        pointer(api['pointerFileOffset'],key['canonicalWrapperEntryVA'])
        cache=next(r for r in native['internalCallCacheBindings']if r['lookupStringVA']==key['va'])
        if key['canonicalWrapperEntryVA']not in {r['ownerEntryVA']for r in cache['registeredWrapperLookupSites']}:raise ValueError('Canonical utility wrapper lacks cache/resolver/dispatch closure')
    return bodies,checked,{'status':'passed','inheritedEnumRuntimeSlots':inherited_slots,'matrixBoxedSize':80,'matrixNativeSize':64,'matrixFieldOffsets':required,'canonicalIcalls':16,
        'scope':'Current raw module/generic registrations, metadata identities/defaults/slots, complete caller/support/wrapper/matrix data and cache closures; inherited enum slots and external engine/BCL implementations are not new game-body claims.'}


def body_normalized(value):return re.sub(r',(?=})','',normalized(value))


def guard_source(native,text,bodies_expected):
    if set(bodies_expected)!=NEW or 'UNRECOVERED IL2CPP BODY'in text:raise ValueError('Exact supported19/full source inventory differs')
    bodies=consumed_json(native['retainedNativeAnalysis']);records=[]
    for low,expected in bodies_expected.items():
        token=0x06000000|low;begin,start,end=member_body(text,token);lines=text[start+1:end-1].strip().splitlines()
        if [s.strip()for s in lines[:2]]!=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.','// Evidence: '+PROOF+'.']:raise ValueError('Exact method source provenance differs')
        actual='\n'.join(lines[2:])
        if body_normalized(actual)!=body_normalized(expected):raise ValueError('Reviewed utility body differs: '+f'0x{token:08X}')
        method=next(m for t in native['declarations']for m in t['methods']if m['token']==token)
        entries={number(b['ownerEntryVA'])-0x180000000 for b in bodies if any(x['methodDefinitionIndex']==method['methodIndex']for x in b['mappings'])}
        if not entries:raise ValueError('Recovered utility lacks original registered entry')
        annotation=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[begin:start])
        if low in (0x12A6,0x12A7):
            if annotation or method['genericContainerIndex']<0:raise ValueError('Generic utility acquired invented source Address')
        elif not annotation or int(annotation[1],16)not in entries:raise ValueError('Utility Address does not bind exact original registered entry')
        records.append({'originalToken':f'0x{token:08X}','sourceAddressRva':annotation[1]if annotation else None,'registeredEntryRvas':[f'0x{r:X}'for r in sorted(entries)]})
    for low,name in [(0x12A4,'ReleaseAndDestroyRt'),(0x12A5,'SafeDestroy')]:
        _,start,end=member_body(text,0x06000000|low)
        if '// Evidence: evidence/renderstack-camera-resources-recovery.json.'not in text[start:end]or '// Reimplemented token='+f'0x{0x06000000|low:08X}'not in text[start:end]:raise ValueError('Prior lifetime helper ownership changed')
    if '// Original generated static initializer: token=0x060012A9, nativeRVA=0x4B79AD0.'not in text or '// Evidence: evidence/renderstack-camera-resources-recovery.json.'not in text[text.index('// Original generated static initializer:'):]:raise ValueError('Prior implicit initializer ownership changed')
    field_records=[]
    for t in native['declarations']:
        for f in t['fields']:
            if f['name']=='value__':continue
            match=re.search(r'\[Token\(Token = "0x0*'+f"{f['token']:X}"+r'"\)\]([^\[]*(?:\[(?!Token\()[^\]]*\][^\[]*)*)',text)
            if not match:raise ValueError('Original utility source field annotation absent')
            offsets=re.findall(r'FieldOffset\(Offset = "(0x[0-9a-fA-F]+)"\)',match[1]);literal=bool(int(f['typeContract']['attrs'],16)&0x40)
            if literal:
                if offsets:raise ValueError('Literal enum acquired source offset')
            elif len(offsets)!=1 or int(offsets[0],16)!=f['nativeOffset']:raise ValueError('Original utility field-offset association differs')
            field_records.append({'originalToken':f"0x{f['token']:08X}",'name':f['name'],'sourceOffset':None if literal else int(offsets[0],16),'nativeOffset':f['nativeOffset']})
    if len(field_records)!=6:raise ValueError('Explicit source field-token inventory differs')
    # Reference-type null constants use attributes; nullable-value constants
    # require legal C# '= null' syntax (CS1908 rejects that attribute there).
    for low,param in [(0x129E,'prop'),(0x129F,'prop'),(0x12A3,'properties')]:
        begin,start,_=member_body(text,0x06000000|low)
        if not re.search(r'\[Optional\]\s*\[DefaultParameterValue\(null\)\]\s*MaterialPropertyBlock\s+'+param+r'\b',text[begin:start]):raise ValueError('Exact reference-type null source default representation differs')
    for low in [0x129F,0x12A0]:
        begin,start,_=member_body(text,0x06000000|low)
        if not re.search(r'Rect\?\s+viewport\s*=\s*null',text[begin:start])or 'DefaultParameterValue(null)] Rect?'in text[begin:start]:raise ValueError('Exact nullable viewport source null default differs')
    return records,field_records


def guard_engine_literals(recovered,native):
    original={e['name']:{v['name']:v['value']for v in e['values']}for e in native['engineEnumLiterals']};bindings=[]
    for enum in recovered['engineConstants']:
        if enum['name']not in original:raise ValueError('Unknown selected fixture enum')
        for value in enum['fields']:
            if original[enum['name']].get(value['name'])!=value['value']:raise ValueError('Selected fixture enum differs from original literal')
            bindings.append({'type':enum['name'],**value})
    needed={('UnityEngine.MeshTopology','Triangles'):0,('UnityEngine.Rendering.RenderBufferLoadAction','DontCare'):2,
        ('UnityEngine.Rendering.RenderBufferStoreAction','Store'):0,('UnityEngine.Rendering.RenderTextureSubElement','Default'):3}
    actual={(b['type'],b['name']):b['value']for b in bindings}
    if any(actual.get(k)!=v for k,v in needed.items()):raise ValueError('Original used engine literal inventory incomplete')
    return bindings


def guard_initialized_arrays(recovered,native):
    expected={'0x0600129C':245,'0x0600129D':242};result=[]
    arrays=recovered['initializedArrays']
    if len(arrays)!=2 or {r['originalMethodToken']for r in arrays}!=set(expected):raise ValueError('Exact source initialized-array inventory differs')
    for row in arrays:
        original=next(b['fieldRva']['blob']for b in native['fieldRvaBlobs']if b['fieldRva']['fieldRefIndex']==expected[row['originalMethodToken']])
        value=bytes.fromhex(row['bytesHex'])
        if value!=bytes.fromhex(original['bytesHex'])or hashlib.sha256(value).hexdigest()!=original['sha256']:raise ValueError('Compiled mesh initializer differs from original usage7 bytes')
        result.append({**row,'originalFieldRefIndex':expected[row['originalMethodToken']],'sizeBytes':len(value),'sha256':hashlib.sha256(value).hexdigest(),'nativeBlob':original})
    return result


def permanent_inputs():
    project=ROOT/PROJECT;folder=project.parent
    paths=[Path(__file__),project,ROOT/'Directory.Build.props',ROOT/'src/RenderStack/.type-reference-map.json',ROOT/'evidence/registration-feasibility.json',
        ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'tools/recover_renderstack_render_utils.py',
        ROOT/'tools/inspect_renderstack_render_utils.py',ROOT/'tools/inspect_renderstack_render_utils_eh.py']
    paths += [(folder/c.attrib['Include']).resolve()for c in ET.parse(project).getroot().iter('Compile')]
    paths += [Path(m.__file__)for m in list(sys.modules.values())if getattr(m,'__file__',None)and Path(m.__file__).suffix=='.py'and Path(m.__file__).resolve().is_relative_to(ROOT/'tools')]
    paths += [GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll']
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        paths += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    paths += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll')for name in ['Unity.Collections','mscorlib']]
    paths += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    paths += [header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h',
        header.parent/'vm-utils/BlobReader.cpp',header.parent/'vm-utils/BlobReader.h',header.parent/'utils/MemoryRead.cpp',header.parent/'utils/MemoryRead.h']
    return list(dict.fromkeys(p.resolve()for p in paths))


def guards(original,recovered,native,text,out):
    checks=[];unchanged=json.dumps([original,recovered],sort_keys=True)
    def reject(label,work):
        try:work()
        except(ValueError,KeyError,IndexError,TypeError):checks.append({'name':label,'status':'passed'});return
        raise ValueError('Negative control accepted: '+label)
    def typ(r,token):return next(t for t in r['types']if t['originalToken']==token)
    def method(r,token):return next(m for t in r['types']for m in t['methods']if m['originalToken']==token)
    def native_method(r,token):return next(m for t in r['declarations']for m in t['methods']if m['token']==int(token,16))
    def mutation(label,side,change):
        a,b,n=copy.deepcopy(original),copy.deepcopy(recovered),copy.deepcopy(native);change({'original':a,'source':b,'native':n}[side]);reject(label,lambda:compare_contracts(a,b,n))
    compare_contracts(original,recovered,native)
    mutation('source BeforeFieldInit removed','source',lambda r:typ(r,'0x020002C2').__setitem__('flags',typ(r,'0x020002C2')['flags']&~0x100000))
    mutation('source type annotation owner swapped','source',lambda r:typ(r,'0x020002C3').__setitem__('originalToken','0x020002C2'))
    mutation('source method flags changed','source',lambda r:method(r,'0x06001294').__setitem__('flags',0))
    mutation('source method iflags changed','source',lambda r:method(r,'0x06001294').__setitem__('implementationFlags',1))
    mutation('source return attributes changed','source',lambda r:method(r,'0x06001294').__setitem__('returnAttributes',['invented']))
    mutation('source method token swapped','source',lambda r:method(r,'0x06001294').__setitem__('originalToken','0x06001295'))
    mutation('source field token swapped','source',lambda r:typ(r,'0x020002C2')['fields'][0].__setitem__('originalToken','0x04001269'))
    mutation('source property token swapped','source',lambda r:typ(r,'0x020002C2')['properties'][0].__setitem__('originalToken','0x17000732'))
    mutation('source generic constraints changed','source',lambda r:method(r,'0x060012A6')['genericParameters'][0].__setitem__('constraints',[]))
    mutation('native generic container owner changed','native',lambda r:native_method(r,'0x060012A6')['genericContainer'].__setitem__('ownerIndex',0))
    mutation('native MVAR number changed','native',lambda r:native_method(r,'0x060012A6')['parameters'][0]['typeContract']['arguments'][0].__setitem__('genericParameterNumber',2))
    mutation('native return type identity changed','native',lambda r:native_method(r,'0x06001294')['returnTypeContract'].__setitem__('name','Int32'))
    mutation('native parameter flags changed','native',lambda r:native_method(r,'0x0600129E')['parameters'][-1]['typeContract'].__setitem__('attrs','0x0010'))
    mutation('original method token swapped','original',lambda r:method(r,'0x06001294').__setitem__('originalToken','0x06001295'))
    mutation('original field token swapped','original',lambda r:typ(r,'0x020002C2')['fields'][0].__setitem__('originalToken','0x04001269'))
    mutation('source null default changed','source',lambda r:method(r,'0x0600129E')['parameters'][-1].__setitem__('constant',0))
    mutation('source null HasDefault removed','source',lambda r:method(r,'0x0600129E')['parameters'][-1].__setitem__('flags',0x10))
    mutation('native null default sentinel changed','native',lambda r:next(p for p in r['parameterDefaults']if p['dataIndex']==-1).__setitem__('dataIndex',0))
    mutation('native null default fabricated address','native',lambda r:next(p for p in r['parameterDefaults']if p['dataIndex']==-1).__setitem__('metadataFileOffset',0))
    mutation('source enum backing flags changed','source',lambda r:typ(r,'0x020002C3')['fields'][0].__setitem__('flags',0))
    for label,change in [('initializer constant changed',lambda m:m['body'].__setitem__(3,'IL_0010: ldc.i4.1')),('initializer opcode order changed',lambda m:m['body'].__setitem__(0,'IL_0000: ret'))]:
        b=copy.deepcopy(recovered);cctor=next(m for t in b['types']for m in t['methods']if '::.cctor()'in m['signature']);change(cctor)
        reject(label,lambda:compare_contracts(original,b,native))
        cctor['originalToken']='0x060012A9';reject(label+' after logical token binding',lambda:exact_initializer(cctor))
    for label,old,new in [('source body changed','return Time.time;','return 0f;'),('source RVA changed','RVA = "'+guard_source(native,text,BODIES)[0][0]['sourceAddressRva']+'"','RVA = "0x1"'),
        ('source field offset changed','Offset = "0x10"','Offset = "0x18"'),('source reference null attributes removed','[DefaultParameterValue(null)]',''),
        ('source nullable null syntax changed','Rect? viewport = null','Rect? viewport = default(Rect)')]:
        altered=text.replace(old,new,1)
        if altered==text:raise ValueError('Negative source mutation missed: '+label)
        reject(label,lambda:guard_source(native,altered,BODIES))
    n=copy.deepcopy(native);n['fieldRvaBlobs'][0]['kind']=4;reject('FieldRva usage kind changed',lambda:guard_field_rva_blobs(n))
    n=copy.deepcopy(native);n['fieldRvaBlobs'][0]['fieldRva']['blob']['bytesHex']='ff'+n['fieldRvaBlobs'][0]['fieldRva']['blob']['bytesHex'][2:];reject('FieldRva blob changed',lambda:guard_field_rva_blobs(n))
    b=copy.deepcopy(recovered);b['initializedArrays'][0]['bytesHex']='00';reject('compiled mesh data changed',lambda:guard_initialized_arrays(b,native))
    b=copy.deepcopy(recovered);b['engineConstants'][0]['fields'][0]['value']=999;reject('fixture literal changed',lambda:guard_engine_literals(b,native))
    n=copy.deepcopy(native);n['nativeContainers'][0]['unwindBytesHex']='00';reject('native unwind bytes changed',lambda:guard_raw(n))
    n=copy.deepcopy(native);n['internalCallBindings']['keys'][0]['canonicalOriginalApi']['method']='invented';reject('canonical ICALL API changed',lambda:guard_raw(n))
    n=copy.deepcopy(native);n['parameterDefaults'][0]['parameterIndex']+=1;reject('native default metadata owner changed',lambda:guard_raw(n))
    n=copy.deepcopy(native);n['genericContexts'][0]['entries'][0]['slot']=1;reject('native RGCTX slot owner changed',lambda:guard_raw(n))
    compare_contracts(original,recovered,native)
    if json.dumps([original,recovered],sort_keys=True)!=unchanged:raise ValueError('Contract comparison mutated raw pairs')
    return checks


def recheck(records):
    for row in records:
        current=identity(Path(row['path']))
        if current['sha256']!=row['sha256']or current['bytes']!=row.get('bytes',row.get('sizeBytes')):raise ValueError('Consumed input changed: '+row['path'])


def main():
    out=ROOT/'out/renderstack-render_utils/final';out.mkdir(parents=True,exist_ok=True)
    before=[identity(p)for p in permanent_inputs()]
    native=collect();native_identity=identity(ROOT/NATIVE)
    if native['summary']!={'types':2,'methods':22,'fields':7,'genericMappings':8,'nativeEntryBodies':26,'nativeFragmentRanges':26}:raise ValueError('Native selected inventory differs')
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]
    generated+=native['matrixBoundaries']['decoderInputs']+[native['internalCallBindings']['decoder'],native['internalCallBindings']['completeWrapperDecoder']]
    recheck(before+generated+[native_identity]);bodies,ranges,raw_evidence=guard_raw(native);data=guard_field_rva_blobs(native)
    text=(ROOT/'src/RenderStack'/SOURCE).read_text();source_addresses,source_offsets=guard_source(native,text,BODIES)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',config,'--verbosity','quiet'],log)
        match=re.search(r'^RENDERSTACK_RENDER_UTILITIES_OK checks=(\d+)$',output,re.M)
        if not match or int(match[1])!=483:raise ValueError('Actual-source marker/count differs')
        dll=ROOT/('out/managed/VerifyRenderStackRenderUtilities/'+config+'/net9.0/GameAssembly.RenderStackRenderUtilities.Verification.dll')
        record=identity(dll);generated.append(record);runs.append({'configuration':config,'status':'passed','checks':483,'log':identity(log),'verifierAssembly':record})
    original,recovered=read_contracts(out);contract=compare_contracts(original,recovered,native)
    literals=guard_engine_literals(recovered,native);arrays=guard_initialized_arrays(recovered,native)
    negative=guards(original,recovered,native,text,out)
    apis=collect_required_apis(ROOT/'out/managed/VerifyRenderStackRenderUtilities/Release/net9.0/GameAssembly.RenderStackRenderUtilities.Verification.dll',out/'required-apis',native)
    if apis['requiredApiCount']!=57:raise ValueError('Exact required SDK API inventory differs')
    generated+=CONTRACT_INPUTS+apis['inputs']+[apis['reader'],apis['requiredApiEvidence']]+data['inputs']
    bindings={b['originalToken']:b for b in contract['nativeOriginalMethodBindings']};methods=[];reviewed=[]
    for t in native['declarations']:
        reviewed.append({'declaringType':owner_name(t),'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':SOURCE,
            'fieldCount':len(t['fields']),'methodCount':len(t['methods']),'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
        for m in t['methods']:
            low=m['token']&0xffffff
            if low not in NEW:continue
            token=f"0x{m['token']:08X}"
            regions=[{k:b[k]for k in ['va','ownerEntryVA','rva','fileOffset','endExclusive','sha256']}for b in bodies if any(r['methodDefinitionIndex']==m['methodIndex']for r in b['mappings'])]
            if not regions:raise ValueError('Promoted method lacks native registered body')
            methods.append({**bindings[token],'sourceFile':SOURCE,'method':m['name'],'nativeRvas':sorted({f"0x{number(b['ownerEntryVA'])-0x180000000:X}"for b in regions}),'nativeBodies':regions,
                'body':BODIES[low],'sourceBodyNormalizedSha256':hashlib.sha256(body_normalized(BODIES[low]).encode()).hexdigest(),'status':'managed-verified'})
    if len(methods)!=19 or len(reviewed)!=2:raise ValueError('Exact promotion/type inventory differs')
    recheck(before+generated+[native_identity])
    if guard_raw(native)[1]!=ranges or guard_field_rva_blobs(native)!=data or guard_required_apis(native,apis['requiredApiEvidence']['path'])['bindings']!=apis['bindings']:raise ValueError('Final raw/data/API replay differs')
    loaded=[Path(m.__file__).resolve()for m in list(sys.modules.values())if getattr(m,'__file__',None)and Path(m.__file__).suffix=='.py'and Path(m.__file__).resolve().is_relative_to(ROOT/'tools')]
    if set(loaded)-{Path(i['path']).resolve()for i in before}:raise ValueError('New unsnapshotted proof import dependency')
    recheck(before+generated+[native_identity])
    source_input=next(r for r in before if Path(r['path']).resolve()==(ROOT/'src/RenderStack'/SOURCE).resolve())
    tool_input=next(r for r in before if Path(r['path']).resolve()==Path(__file__).resolve())
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_identity,'proofTool':tool_input,
        'scope':'19 newly recovered render utility methods. Complete two original selected types; three previously reviewed lifetime/static-initializer bodies retain camera-resources proof ownership. No native/client/Unity/GPU execution.',
        'methods':methods,'reviewedTypes':reviewed,'sourceFiles':[{'sourceFile':SOURCE,'sha256':source_input['sha256']}],
        'counts':{'newMethods':19,'originalMethods':22,'types':2,'fields':7,'completeTypes':2,'priorReviewedMethods':3,'unknownBodies':0},
        'contractComparison':{'status':'passed','scope':'Strict native-to-original-Cecil-to-actual-source type/member token, owner, full signature, flags, iflags, attributes, defaults, generic constraints, fields/properties and field offsets. No blanket flag/attribute normalization.',**contract,
            'sourceAddressBindings':source_addresses,'sourceFieldOffsetBindings':source_offsets,'originalDerivedEngineLiterals':literals,'compiledMeshInitializerData':arrays,
            'requiredExternalApis':apis,'negativeGuardChecks':negative,'retainedContracts':identity(out/'selected-contracts.json')},
        'managedVerification':{'project':PROJECT,'runs':runs,'scope':'Unmodified actual RenderStackUtils source linked with explicit engine/GPU/native-array/list/transform/math boundaries. Checks cover data and command/callback/failure/publication order; fixtures do not reimplement external engines.'},
        'verificationInputs':before,'generatedInputsRechecked':generated,'currentRawRangesChecked':ranges+data['checkedDataRanges'],'rawRangeEvidence':raw_evidence,'fieldRvaEvidence':data,
        'inputConsistency':'Permanent source/writer/project/fixtures/imported tools/SDK/header/PE/metadata/registration/original DLLs/Cecil/Iced/template/Prepare/raw+derived annotation identities captured before native collection. Generated native decoders/reports and compiled DLLs/readers/contracts/API JSON captured at consumption, then all rechecked before publication.',
        'reviewDecisions':[
            'Projection helpers retain original camera getter order, half-width/half-height scalar divisions and near/far reads. Perspective helper always reads and offsets nonJitteredProjectionMatrix before UseProj selection; TR_1 returns cameraProjection*translation, TR_2 returns translation*cameraProjection, and other modes return the offset matrix.',
            'Fullscreen-triangle cache publishes after new mesh/name initialization and before vertex/UV/index/upload calls; failed geometry setup leaves partial cache visible. Destroyed Unity objects trigger retry through engine truth semantics. Quad/cube vertex, UV, index, bounds and naming operations retain original allocation/call order; two compiled initialized-array blobs exactly match original usage7 data.',
            'Blit overloads retain all command ordering, exact original default values, target load/store/depth constants, viewport conditional calls, global texture binding, draw and optional clear order. Failed commands add no invented restoration cleanup.',
            'DisposeIfCreated overloads test original IsCreated and conditionally call Dispose without assigning default back to the ref; ref identity, call order, allocation failures and publication remain visible to maintained checks.',
            'Exactly five optional null constants omitted by DummyDLL extraction are restored from original parameterDefaultValues dataIndex=-1 rows. Three reference parameters use Optional/DefaultParameterValue attributes; two Nullable<Rect> parameters require legal source =null syntax. Flags0x1010 remain unchanged.',
            'The enum implicit value__ field is bound by exact type/flags/owner; its compiler source annotation is absent. The implicit cctor remains BeforeFieldInit, exact six-op ordered initialization, and prior proof ownership. Installed original SDK enum construction interprets parentIndex as the underlying cast/element class before runtime parent becomes System.Enum.'
        ],
        'limitations':[
            'No original binary, client, Unity native ICALL, driver/GPU or engine allocator execution. API presence, original registrations/cache identity/layouts and game source control flow are established; complete external implementation equivalence is unclaimed.',
            'Host matrices and command/native-container fixtures expose selected observable call/data/failure semantics. Original external matrix/FPU/CRT/BCL/engine allocation, float exceptional-bit behavior and unsupported concurrent/external mutation remain external boundaries.',
            'Original FieldRva7 routes use precise current metadata fieldRef/field/default/type/size bytes and checked installed SDK semantics. Initial matrix/native helper pdata and bounded direct closures are retained; external runtime/ICALL implementations are neither promoted nor claimed fully reimplemented.',
            'Whole-type completion applies only to the two selected original game types; compiler-generated private initialized-array fields belong to the verifier representation and do not add game type/body promotions.'
        ]}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':'passed','methods':19,'completeTypes':2,'checksPerConfiguration':483,'negativeGuards':len(negative),'rawRanges':ranges+data['checkedDataRanges'],'output':PROOF}))


if __name__=='__main__':main()
