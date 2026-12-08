"""Bind original RenderStack coordination metadata/native bodies to actual managed source."""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import sys
import xml.etree.ElementTree as ET
from inspect_buffers_recovery import identity
from inspect_renderstack_coordination import collect,validate_fragments,bind_icall_caches
from inspect_renderstack_camera_resources_recovery import run,shape,native_type_name
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_coordination import BODIES,SOURCE,NATIVE,PROOF
from recover_renderstack_volumes import member_body,normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-coordination/VerifyRenderStackCoordination.csproj'
OWNER_NAMES=['RenderStackStructure.Core.RenderStack','RenderStackStructure.Core.RenderStack/<>c__DisplayClass47_0']
ALIASES={'RenderStackStructure.Core.RenderStack/_003C_003Ec__DisplayClass47_0':'RenderStackStructure.Core.RenderStack/<>c__DisplayClass47_0'}
OLD_LEAVES={0x1923:'return this._profile;',0x1925:'return this._volumeSystem;'}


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
    selection=OWNER_NAMES+[name for name in ALIASES if name.startswith('RenderStackStructure.')and'/'in name]
    if len(selection)!=3 or len(set(selection))!=3:raise ValueError('Exact original/source type selection differs')
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @("+','.join("'"+name+"'" for name in selection)+") } | ForEach-Object {"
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
    helper=out/'read-selected-contracts.ps1';helper.write_text(text,encoding='utf-8',newline='\n')
    path=out/'selected-contracts.json'
    assembly=ROOT/'out/managed/VerifyRenderStackCoordination/Release/net9.0/GameAssembly.RenderStackCoordination.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(path)],out/'contract-reader.log')
    return json.loads(path.read_text(encoding='utf-8-sig'))


def owner_name(t):
    if t['token']==0x020003C2:
        if t['name']!='<>c__DisplayClass47_0' or t['namespace'] or t['declaringTypeIndex']!=64474:
            raise ValueError('Exact original generated closure owner differs')
        return OWNER_NAMES[1]
    if t['token']!=0x020003C1 or t['name']!='RenderStack' or t['namespace']!='RenderStackStructure.Core' or t['declaringTypeIndex']!=-1:
        raise ValueError('Unexpected selected native owner')
    return OWNER_NAMES[0]


def type_name(c):
    kind=c['kind']
    if kind in ('VAR','MVAR'):
        if not c.get('name')or 'genericParameterIndex'not in c or 'genericParameterNumber'not in c:
            raise ValueError('Native generic parameter name/index/number is not bound')
        name=c['name']
    elif kind=='SZARRAY':name=type_name(c['element'])+'[]'
    elif kind=='GENERICINST':name=type_name(c['definition'])+'<'+','.join(type_name(t)for t in c['arguments'])+'>'
    elif 'declaringType'in c:name=type_name(c['declaringType'])+'/'+c['name']
    elif 'name'in c:name=(c.get('namespace','')+'.'if c.get('namespace')else '')+c['name']
    else:raise ValueError('Unbound selected native type contract: '+str(c))
    return name+('&'if c.get('byref')else '')


def bind_native(original,native):
    originals={t['originalToken']:t for t in original['types']};bindings=[]
    if len(originals)!=2 or len(original['types'])!=2 or len(native['declarations'])!=2:
        raise ValueError('Original type token inventory differs')
    native_types={t['token']:t for t in native['declarations']}
    if set(native_types)!={0x020003C1,0x020003C2}or native_types[0x020003C1]['byvalTypeIndex']!=native_types[0x020003C2]['declaringTypeIndex']:
        raise ValueError('Native nested-owner declaration backlink differs')
    field_count=0;abstract_count=0;generic_count=0
    for t in native['declarations']:
        token=f"0x{t['token']:08X}";old=originals.get(token);owner=owner_name(t)
        if not old or old['name']!=owner or old['flags']!=t['flags']:raise ValueError('Native type token/owner/flags differ')
        if t.get('genericContainerIndex')!=-1 or old['genericParameters']:raise ValueError('Unexpected selected generic type')
        if 'parentTypeContract' not in t or 'interfaceTypeContracts' not in t or 'declaringTypeContract' not in t:
            raise ValueError('Native parent/interface/declaring-owner contracts are absent')
        if old['parent']!=(type_name(t['parentTypeContract']) if t['parentTypeContract'] else None):raise ValueError('Native parent type differs')
        if old['interfaces']!=[type_name(c)for c in t['interfaceTypeContracts']] or len(old['interfaces'])!=t['interfaces_count']:
            raise ValueError('Native interface inventory/type differs')
        if t['declaringTypeIndex']>=0:
            if t['declaringTypeContract']['index']!=t['declaringTypeIndex'] or t['declaringTypeContract']['typeDefinitionIndex']!=native_types[0x020003C1]['typeDefinitionIndex'] or type_name(t['declaringTypeContract'])!=OWNER_NAMES[0]:
                raise ValueError('Native nested-owner type/index differs')
        elif t['declaringTypeContract'] is not None:raise ValueError('Unexpected native declaring owner')
        methods={m['originalToken']:m for m in old['methods']};fields={f['originalToken']:f for f in old['fields']}
        if len(methods)!=len(t['methods'])or len(fields)!=len(t['fields'])or len(methods)!=len(old['methods'])or len(fields)!=len(old['fields']):
            raise ValueError('Native member inventory differs')
        for m in t['methods']:
            if m['declaringType']!=t['typeDefinitionIndex']or m['parameterCount']!=len(m['parameters']):
                raise ValueError('Native method declaration owner/parameter count differs')
            token=f"0x{m['token']:08X}";before=methods.get(token)
            signature=type_name(m['returnTypeContract'])+' '+owner+'::'+m['name']+'('+','.join(type_name(p['typeContract'])for p in m['parameters'])+')'
            if not before or before['signature']!=signature or before['flags']!=m['flags']or before['implementationFlags']!=m['iflags']:
                raise ValueError('Native method token/signature/flags differ: '+str((token,signature,before)))
            if before['returnFlags']!=int(m['returnTypeContract']['attrs'],16):raise ValueError('Native return parameter flags differ')
            if len(before['parameters'])!=len(m['parameters']):raise ValueError('Native parameter count differs')
            for a,b in zip(before['parameters'],m['parameters']):
                if a['name']!=b['name']or a['type']!=type_name(b['typeContract'])or a['flags']!=int(b['typeContract']['attrs'],16):raise ValueError('Native parameter identity/type/flags differ')
                default=b.get('default')
                if bool(default)!=a['hasConstant']or(default and a['constant']!=default['value']):
                    raise ValueError('Native parameter default presence/value differs')
            generics=m.get('genericParameters',[])
            if len(generics)!=len(before['genericParameters']):raise ValueError('Native method generic parameter inventory differs')
            if m['genericContainerIndex']>=0:
                container=m.get('genericContainer',{})
                if container.get('ownerIndex')!=m['methodIndex']or container.get('is_method')!=1 or container.get('type_argc')!=len(generics):
                    raise ValueError('Native method generic container owner/kind/arity differs')
                for index,(a,b)in enumerate(zip(before['genericParameters'],generics)):
                    if b['num']!=index or b['genericParameterIndex']!=container['genericParameterStart']+index or b['ownerIndex']!=m['genericContainerIndex']:
                        raise ValueError('Native generic parameter owner/index/number differs')
                    if a['name']!=b['name']or a['flags']!=b['flags']or a['constraints']!=[type_name(c)for c in b['constraints']]:
                        raise ValueError('Native generic parameter name/flags/constraints differ')
                generic_by_index={g['genericParameterIndex']:g for g in generics}
                def check_method_variables(contract):
                    if contract['kind']=='MVAR':
                        parameter=generic_by_index.get(contract['genericParameterIndex'])
                        if not parameter or contract.get('name')!=parameter['name']or contract.get('genericParameterNumber')!=parameter['num']:
                            raise ValueError('Native method type-variable container backlink differs')
                    for key in ['element','definition','declaringType']:
                        if key in contract:check_method_variables(contract[key])
                    for argument in contract.get('arguments',[]):check_method_variables(argument)
                check_method_variables(m['returnTypeContract'])
                for parameter in m['parameters']:check_method_variables(parameter['typeContract'])
                generic_count+=1
            elif generics or before['genericParameters']:raise ValueError('Unexpected selected native generic method')
            abstract_count+=bool(m['flags']&0x400)
            bindings.append({'originalToken':token,'dummyToken':before['token'],'declaringType':owner,
                'typeDefinitionIndex':t['typeDefinitionIndex'],'methodIndex':m['methodIndex'],'signature':signature})
        for f in t['fields']:
            before=fields.get(f"0x{f['token']:08X}")
            if not before or before['name']!=f['name']or before['type']!=type_name(f['typeContract'])or before['flags']!=int(f['typeContract']['attrs'],16):raise ValueError('Native field token/type/flags differ')
            field_count+=1
        properties={p['originalToken']:p for p in old['properties']}
        if len(properties)!=len(old['properties'])or len(properties)!=len(t['properties']):raise ValueError('Native property inventory differs')
        for p in t['properties']:
            before=properties.get(f"0x{p['token']:08X}")
            if not before or before['name']!=p['name']or before['type']!=type_name(p['typeContract'])or before['flags']!=p['attrs']:raise ValueError('Native property token/name/type/flags differ')
            for native_key,cecil_key in [('getterToken','get'),('setterToken','set')]:
                expected=next((r['signature']for r in bindings if r['originalToken']==f"0x{p[native_key]:08X}"),None)if p[native_key]else None
                if before[cecil_key]!=expected:raise ValueError('Native property accessor token/signature differs')
        if 'events'not in t:raise ValueError('Native event declarations are absent')
        events={e['originalToken']:e for e in old['events']}
        if len(events)!=len(old['events'])or len(events)!=len(t['events'])or len(events)!=t['event_count']:
            raise ValueError('Native event inventory differs')
        for event in t['events']:
            before=events.get(f"0x{event['token']:08X}")
            if event.get('eventFlagsStoredInMetadata') is not False or 'attrs'in event:
                raise ValueError('Unexpected metadata107 event flags representation')
            if not before or before['name']!=event['name']or before['type']!=type_name(event['typeContract']):
                raise ValueError('Native event token/name/type differs')
            for native_key,cecil_key in [('adderToken','add'),('removerToken','remove'),('raiserToken','raise')]:
                expected=next((r['signature']for r in bindings if r['originalToken']==f"0x{event[native_key]:08X}"),None)if event[native_key]else None
                if before[cecil_key]!=expected:raise ValueError('Native event accessor token/signature differs')
    if len(bindings)!=39 or field_count!=8 or abstract_count!=0 or generic_count!=2:
        raise ValueError('Native method/field/abstract/generic inventory differs')
    return bindings


def alias_strings(value):
    if isinstance(value,str):
        if value in ALIASES:return ALIASES[value]
        # Full generated owner names can also occur inside logical signatures/types.
        # Identifier aliases apply only to the entire field-name value, never substrings.
        for before,after in ALIASES.items():
            if not before.startswith('RenderStackStructure.'):continue
            value=re.sub(r'(?<![\w.])'+re.escape(before)+r'(?![\w`])',lambda _:after,value)
        return value
    if isinstance(value,list):return [alias_strings(x)for x in value]
    if isinstance(value,dict):return {k:alias_strings(v)for k,v in value.items()}
    return value


def compare_contracts(original,recovered,native):
    original=copy.deepcopy(original);recovered=copy.deepcopy(recovered)
    bind_native(original,native)
    # Always check the untouched generated initializer before any alias/token normalization.
    roots=[t for t in recovered['types']if t['name']==OWNER_NAMES[0]]
    if len(roots)!=1:raise ValueError('Recovered RenderStack owner absent/ambiguous')
    root=roots[0]
    ctors=[m for m in root['methods']if m['signature']=='System.Void '+OWNER_NAMES[0]+'::.cctor()']
    if len(ctors)!=1:raise ValueError('Recovered implicit RenderStack cctor absent/ambiguous')
    ctor=ctors[0]
    expected=['ldstr "[rs] EarlyUpdate"','newobj System.Void Unity.Profiling.ProfilerMarker::.ctor(System.String)',
        'stsfld Unity.Profiling.ProfilerMarker RenderStackStructure.Core.RenderStack::EarlyUpdateMarker',
        'ldstr "[rs] LateUpdate"','newobj System.Void Unity.Profiling.ProfilerMarker::.ctor(System.String)',
        'stsfld Unity.Profiling.ProfilerMarker RenderStackStructure.Core.RenderStack::LateUpdateMarker','ret']
    operations=[re.sub(r'^IL_[0-9a-fA-F]+: ','',line)for line in ctor['body']]
    if ctor['originalToken'] is not None or operations!=expected:
        raise ValueError('Exact implicit RenderStack cctor IL differs')
    original_root=next(t for t in original['types']if t['originalToken']=='0x020003C1')
    if root['flags']!=original_root['flags']or not root['flags']&0x100000:
        raise ValueError('Original/recovered BeforeFieldInit differs')
    ctor['originalToken']='0x06001945'
    raw_types={t['originalToken']:t for t in recovered['types']}
    closure=raw_types.get('0x020003C2')
    legal_owner='RenderStackStructure.Core.RenderStack/_003C_003Ec__DisplayClass47_0'
    if not closure or closure['name']!=legal_owner:
        raise ValueError('Exact generated closure legal type alias differs')
    aliases=[m for m in closure['methods']if m['originalToken']=='0x06001947']
    legal_signature='System.Boolean '+legal_owner+'::_003CFindDefaultSettings_003Eb__0(RenderStackStructure.Data.CameraOutputSettingsPair)'
    original_signature='System.Boolean '+OWNER_NAMES[1]+'::<FindDefaultSettings>b__0(RenderStackStructure.Data.CameraOutputSettingsPair)'
    if len(aliases)!=1 or aliases[0]['signature']!=legal_signature:
        raise ValueError('Exact generated closure legal method alias differs')
    aliases[0]['signature']=original_signature
    event_fields=[f for f in root['fields']if f['originalToken']=='0x040018D0']
    if len(event_fields)!=1 or event_fields[0]['name']!='m_CamerasChanged':
        raise ValueError('Exact legal event backing-field alias differs')
    event_fields[0]['name']='CamerasChanged'
    recovered=alias_strings(recovered)
    # Rebind independently read recovered annotations after exact, token-bound aliases.
    bind_native(recovered,native)
    a={t['name']:t for t in original['types']};b={t['name']:t for t in recovered['types']}
    if len(a)!=len(original['types'])or len(b)!=len(recovered['types'])or set(a)!=set(OWNER_NAMES)or set(b)!=set(a):
        raise ValueError('Logical type inventory differs')
    method_count=0;field_count=0
    for name in sorted(a):
        old=a[name];new=b[name]
        for category,key in [('methods','signature'),('fields','name'),('properties','name'),('events','name')]:
            original_members={m['originalToken']:m[key]for m in old[category]}
            if len(original_members)!=len(old[category]):raise ValueError('Original member token association is ambiguous')
            if len(new[category])!=len(old[category]):raise ValueError('Recovered member inventory differs')
            if len({m['originalToken']for m in new[category]})!=len(new[category]):raise ValueError('Recovered member token association is ambiguous')
            if any(original_members.get(m['originalToken'])!=m[key]for m in new[category]):raise ValueError('Original member token/owner/signature association differs')
            for side in [old,new]:side[category].sort(key=lambda m:m[key])
        if shape(old)!=shape(new):
            path=ROOT/'out/renderstack-coordination/final/contract-difference.json'
            path.parent.mkdir(parents=True,exist_ok=True)
            path.write_text(json.dumps([old,new],indent=2)+'\n',encoding='utf-8',newline='\n')
            raise ValueError('Strict original/source contract differs: '+name)
        method_count+=len(old['methods']);field_count+=len(old['fields'])
    if method_count!=39 or field_count!=8:raise ValueError('Strict complete declaration inventory differs')
    return {'types':2,'methods':39,'fields':8,'implicitInitializerIL':ctor['body'],
        'aliases':ALIASES,'methodAliases':{'0x06001947':[legal_signature,original_signature]},
        'fieldAliases':{'0x040018D0':['m_CamerasChanged','CamerasChanged']},
        'normalization':'Only the exact original closure type, token-bound generated predicate name and token-bound event backing-field name use legal C# identifiers. Tokens remain associated per declaration. The single unannotated generated cctor receives token 0x06001945 only after exact ordered seven-instruction IL and original BeforeFieldInit comparison on fresh raw copies. Native metadata107 has no event flags; independent original/source Cecil flags remain unmasked. No default, signature or attribute masking.'}



def check_ranges(native):
    binary=Path(native['binary']['path']).read_bytes();metadata=Path(native['metadata']['path']).read_bytes();ranges=0
    for key,data in [('binary',binary),('metadata',metadata)]:
        if hashlib.sha256(data).hexdigest()!=native[key]['sha256']:raise ValueError('Original input identity differs')
    def check(row,data=binary,offset='fileOffset',raw='bytesHex',sha='sha256'):
        nonlocal ranges
        value=bytes.fromhex(row[raw]);position=row[offset]
        if data[position:position+len(value)]!=value or(sha in row and hashlib.sha256(value).hexdigest()!=row[sha]):raise ValueError('Retained original bytes/hash differ')
        ranges+=1
    retained={}
    for name in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']:
        row=native[name]
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Retained analysis hash differs')
        retained[name]=json.loads(Path(row['path']).read_text())
    bodies=retained['retainedNativeAnalysis'];support=retained['retainedSupportAnalysis']
    validate_fragments(bodies,{int(r['targetVA'],16)for r in native['externalTailTransfers']});validate_fragments(support)
    for row in bodies+support+retained['retainedExceptionAnalysis']+native['internalCallBindings']['nativeWrapperRegions']+[native['noNormalReturnHelper']]+native['internalCallBindings']['keys']+native['selectedDataConstants']:check(row)
    for row in retained['retainedCallBindings']['direct']+retained['retainedCallBindings']['generic']:
        if struct.unpack_from('<Q',binary,row['pointerFileOffset'])[0]!=int(row['va'],16):raise ValueError('Original called module/generic pointer differs')
        ranges+=1
        if 'methodSpecFileOffset'in row:
            check(row,offset='methodSpecFileOffset',raw='methodSpecBytesHex',sha='unused')
            check(row,offset='genericMappingFileOffset',raw='genericMappingBytesHex',sha='unused')
    for t in native['declarations']:
        for event in t['events']:check(event,metadata,'metadataFileOffset','rawBytes')
    for row in native['nativeContainers']:
        if 'unwindBytesHex'in row:check(row,offset='unwindFileOffset',raw='unwindBytesHex',sha='unused')
    for t in native['declarations']:
        row=t['fieldOffsetTableEvidence'];check(row);check(row,offset='registrationPointerFileOffset',raw='registrationPointerBytesHex',sha='unused')
    for row in [x for t in native['engineEnumLiterals']for x in t['values']]:check(row,metadata,'metadataFileOffset','rawBytes','unused')
    for body in bodies:
        for row in body['mappings']:
            if 'pointerFileOffset'in row and struct.unpack_from('<Q',binary,row['pointerFileOffset'])[0]!=int(row['nativeVA'],16):raise ValueError('Original registered method pointer differs')
            if 'methodSpecFileOffset'in row:
                check(row,offset='methodSpecFileOffset',raw='methodSpecBytesHex',sha='unused')
                check(row,offset='genericMappingFileOffset',raw='genericMappingBytesHex',sha='unused')
    for wrapper in native['internalCallBindings']['nativeWrapperRegions']:
        for m in wrapper['methods']:
            if struct.unpack_from('<Q',binary,m['pointerFileOffset'])[0]!=int(wrapper.get('ownerEntryVA',wrapper['va']),16):raise ValueError('Original engine wrapper pointer differs')
    for key in native['internalCallBindings']['keys']:
        api=key['canonicalOriginalApi']
        if struct.unpack_from('<Q',binary,api['pointerFileOffset'])[0]!=int(key['canonicalWrapperEntryVA'],16):raise ValueError('Canonical original ICALL API entry differs')

    if bind_icall_caches(bodies,native['internalCallBindings'])!=native['internalCallCacheBindings']:raise ValueError('Exact ICALL cache replay differs')
    for contract in native['exceptionContracts']:
        for row in contract['rawRegions']:check(row)
    if {r['entryVA']for r in native['exceptionContracts']}!={'0x184A7FD50', '0x184A80270', '0x184A80890', '0x184A7F2A0', '0x184A7E810', '0x184A805E0', '0x184A809A0', '0x184A7FFA0'}:raise ValueError('Selected coordination FH4 entry inventory differs')
    if any(r['handlerVA']!='0x18068CF78'for r in native['exceptionContracts']):raise ValueError('Original FH4 handler differs')
    if len(native['exceptionContracts'])!=8 or len(native['internalCallBindings']['keys'])!=3 or native['parameterDefaults']:raise ValueError('Native EH/ICALL/default inventory differs')
    return bodies,ranges


def permanent_inputs():
    project=ROOT/PROJECT;folder=project.parent
    inputs=[Path(__file__),project,ROOT/'Directory.Build.props',ROOT/'src/RenderStack/.type-reference-map.json',ROOT/'evidence/registration-feasibility.json']
    inputs += [(folder/item.attrib['Include']).resolve()for item in ET.parse(project).getroot().iter('Compile')]
    inputs += [p for p in folder.glob('*')if p.is_file()]
    # The fixture derivation templates and imported readers are permanent inputs too.
    inputs += [p for p in (ROOT/'tools/verify-renderstack-feature-context').glob('*.cs')]
    inputs += [ROOT/'tools'/name for name in ['inspect_renderstack_coordination.py','inspect_renderstack_coordination_eh.py','recover_renderstack_coordination.py','inspect_renderstack_camera_resources_recovery.py','inspect_renderstack_camera_resources_dependencies.py','inspect_renderstack_constant_buffer_dependencies.py','inspect_renderstack_leaf_accessors.py','inspect_renderstack_presenters.py','inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py','inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py','recover_renderstack_volumes.py','inspect_simple_methods.py','read_global_events_contracts.ps1','Prepare-AnimationReferences.ps1']]
    inputs += [GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll']
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    inputs += [header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h']
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    inputs += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    inputs += [Path(module.__file__)for module in list(sys.modules.values())if getattr(module,'__file__',None)and Path(module.__file__).suffix=='.py'and Path(module.__file__).resolve().is_relative_to(ROOT/'tools')]
    return list(dict.fromkeys(p.resolve()for p in inputs))


def validate_source(text,native):
    for rid,body in BODIES.items():
        if rid==0x1945:
            for name,label in [('EarlyUpdateMarker','EarlyUpdate'),('LateUpdateMarker','LateUpdate')]:
                if text.count('private static readonly ProfilerMarker '+name+' = new("[rs] '+label+'");')!=1:raise ValueError('Implicit marker initializer source differs')
            if re.search(r'\bstatic\s+RenderStack\s*\(',text):raise ValueError('Explicit cctor changes original BeforeFieldInit')
            continue
        _,start,end=member_body(text,0x06000000|rid);lines=text[start+1:end-1].strip().splitlines()
        if not re.fullmatch(r'// Reimplemented token=0x'+f'{0x06000000|rid:08X}'+r' nativeRVA=0x[0-9A-Fa-f]+\.',lines[0].strip())or lines[1].strip()!='// Evidence: '+PROOF+'.'or normalized('\n'.join(lines[2:]))!=normalized(body):raise ValueError('Reviewed coordination source body differs: '+hex(rid))
    for rid,body in OLD_LEAVES.items():
        _,start,end=member_body(text,0x06000000|rid);lines=text[start+1:end-1].strip().splitlines()
        if '// Evidence: evidence/renderstack-leaf-accessors-recovery.json.'not in '\n'.join(lines)or normalized('\n'.join(lines[2:]))!=normalized(body):raise ValueError('Prior reviewed leaf differs')
    if not re.search(r'public RenderStack\(Profile profile\)\s*: this\(profile, null\)',text):raise ValueError('Original delegating constructor initializer differs')
    if text.count('private readonly List<CameraRenderer> _renderers = new List<CameraRenderer>();')!=1:raise ValueError('Original renderer list initializer differs')
    actual=source_fields(re.sub(r'(?m)^[ \t]*//[^\n]*(?:\n|$)','',text));fields={f"0x{f['token']:08X}":f for t in native['declarations']for f in t['fields']}
    if set(actual)!=set(fields):raise ValueError('Source field token inventory differs')
    for token,f in fields.items():
        expected='m_CamerasChanged'if token=='0x040018D0'else f['name']
        if actual[token]!=expected:raise ValueError('Source field token/identifier differs')
        match=re.search(r'\[Token\(Token = "0x'+f"{f['token']:X}"+r'"\)\]([\s\S]*?)(?=\[Token|$)',text)
        offset=re.search(r'\[FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)\]',match[1])if match else None
        if not offset or int(offset[1],16)!=f['nativeOffset']:raise ValueError('Original field offset differs')
    if 'UNRECOVERED IL2CPP BODY'in text:raise ValueError('Selected coordination body remains unknown')


def guards(text,native,bodies,original,recovered):
    passed=[]
    def rejects(label,action):
        try:action()
        except (ValueError,KeyError,IndexError,TypeError):passed.append({'mutation':label,'status':'rejected'});return
        raise ValueError('Negative guard accepted mutation: '+label)
    mutations=[('registry publication','_renderers.Add(renderer);','_renderers.Clear();'),
        ('Unity-vs-reference camera comparison','ReferenceEquals(_renderers[i].Camera, camera)','_renderers[i].Camera == camera'),
        ('scope finally','using (EarlyUpdateMarker.Auto())','if (true)'),
        ('saved marker literal','[rs] EarlyUpdate','[rs] OtherUpdate'),
        ('delegating constructor',': this(profile, null)',': this(null, null)'),
        ('field initializer','_renderers = new List<CameraRenderer>();','_renderers = null;'),
        ('field token','Token = "0x40018D0"','Token = "0x40018CF"'),
        ('field offset','Offset = "0x30"','Offset = "0x38"')]
    for label,a,b in mutations:
        if a not in text:raise ValueError('Negative source witness absent')
        rejects(label,lambda a=a,b=b:validate_source(text.replace(a,b,1),native))
    changed=copy.deepcopy(bodies);next(b for b in changed if len(b['instructions'])>1)['instructions'].pop(0)
    rejects('selected CFG truncation',lambda:validate_fragments(changed,{int(r['targetVA'],16)for r in native['externalTailTransfers']}))
    changed=copy.deepcopy(native['internalCallBindings']);load=int(native['internalCallCacheBindings'][0]['registeredWrapperLookupSites'][0]['cacheLoadVA'],16)
    next(i for w in changed['nativeWrapperRegions']for i in w['instructions']if i['address']==load)['memoryAddress']=0
    rejects('canonical wrapper cache identity',lambda:bind_icall_caches(bodies,changed))
    changed=copy.deepcopy(native);changed['binary']['sha256']='0'*64
    rejects('original artifact identity',lambda:check_ranges(changed))
    changed=copy.deepcopy(native);row=next(t['fieldOffsetTableEvidence']for t in changed['declarations']if t['fields']);row['bytesHex']='ff'+row['bytesHex'][2:]
    rejects('native field offset table bytes',lambda:check_ranges(changed))
    changed=copy.deepcopy(native);row=next(e for t in changed['declarations']for e in t['events']);row['rawBytes']='ff'+row['rawBytes'][2:]
    rejects('native event metadata bytes',lambda:check_ranges(changed))
    return passed


def main():
    out=ROOT/'out/renderstack-coordination/final';out.mkdir(parents=True,exist_ok=True)
    before=[identity(p)for p in permanent_inputs()]
    native=collect();native_identity=identity(ROOT/NATIVE)
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]
    generated += [c['decoderHelper']for c in native['exceptionContracts']]+[native['internalCallBindings']['completeWrapperDecoder']]
    if native['summary']!={'types':2,'methods':39,'fields':8,'genericMappings':2,'nativeEntryBodies':39,'nativeFragmentRanges':61}:raise ValueError('Selected native inventory differs')
    bodies,range_count=check_ranges(native);text=(ROOT/'src/RenderStack'/SOURCE).read_text();validate_source(text,native)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',config],log)
        marker=re.search(r'^RENDERSTACK_COORDINATION_OK checks=(\d+)$',output,re.M)
        if not marker:raise ValueError('Actual-source coordination verifier marker absent')
        runs.append({'configuration':config,'status':'passed','checks':int(marker[1]),'log':identity(log)})
    original,recovered=read_contracts(out)
    assembly=ROOT/'out/managed/VerifyRenderStackCoordination/Release/net9.0/GameAssembly.RenderStackCoordination.Verification.dll'
    contract_inputs=[identity(out/'selected-contracts.json'),identity(out/'read-selected-contracts.ps1'),identity(assembly)]
    contract=compare_contracts(copy.deepcopy(original),copy.deepcopy(recovered),native)
    negative=guards(text,native,bodies,original,recovered)+contract_guards(original,recovered,native)
    bindings=bind_native(original,native);dummy_tokens={r['originalToken']:r['dummyToken']for r in bindings}
    records=[];reviewed=[]
    for t in native['declarations']:
        owner=owner_name(t)
        reviewed.append({'declaringType':owner,'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':SOURCE,'fieldCount':t['field_count'],'methodCount':t['method_count'],'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
        for m in t['methods']:
            rid=m['token']&0xffffff
            if rid not in BODIES:continue
            regions=[{k:b[k]for k in ['va','rva','fileOffset','endExclusive','sha256','ownerEntryVA']}for b in bodies if any(x['methodDefinitionIndex']==m['methodIndex']for x in b['mappings'])]
            if not regions:raise ValueError('Reviewed method lacks original registered native entry')
            token=f"0x{m['token']:08X}"
            records.append({'originalToken':token,'dummyToken':dummy_tokens[token],'methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex'],'declaringType':owner,'method':m['name'],'sourceFile':SOURCE,'nativeRvas':sorted({r['rva']for r in regions}),'nativeBodies':regions,'body':BODIES[rid],'sourceBodyNormalizedSha256':hashlib.sha256(normalized(BODIES[rid]).encode()).hexdigest(),'status':'managed-verified'})
    if len(records)!=37 or len(reviewed)!=2:raise ValueError('New body/complete type count differs')
    for row in before+generated+contract_inputs+[native_identity]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Input changed during verification: '+row['path'])
    check_ranges(native)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'37 new RenderStack coordination and explicit closure bodies, two complete concrete types and two retained prior leaves. Actual stack/profile/FeatureSet/camera renderer/context/effects/order/resource sources execute together with recording external engine/volume-system/nongeneric-host boundaries.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_identity,'proofTool':identity(Path(__file__)),'methods':records,'reviewedTypes':reviewed,
        'sourceFiles':[{'sourceFile':SOURCE,'sha256':identity(ROOT/'src/RenderStack'/SOURCE)['sha256']}],
        'contractComparison':{**contract,'status':'passed','retainedContracts':contract_inputs[0],'derivedReader':contract_inputs[1],'verifierAssembly':contract_inputs[2],'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),'nativeBindings':bindings},
        'mutationGuards':negative,'counts':{'newMethods':37,'completeClasses':2,'declarationTypes':2,'declarationMethods':39,'fields':8,'retainedReviewedLeaves':2,'abstractDeclarations':0,'nativeEntries':39,'nativeFragments':61,'opaqueIcallKeys':3,'exceptionContracts':8,'checkedRawRanges':range_count,'unknownSelectedBodies':0},
        'managedVerification':{'project':PROJECT,'runs':runs,'sourceInputs':before,'generatedInputs':generated,'fixtureBoundary':'Actual RenderStack, FeatureSet, rendering profiles, CameraRenderer, FeatureContext, ImageEffects, CameraScope, VolumeValue, render ordering/pool/resources and constant buffers compile together. Volume-system lifecycle and nongeneric host interface callbacks plus Unity camera/object/shader/profiling/graphics are explicit recording boundaries; no original native/client/engine/GPU execution.'},
        'verificationInputConsistency':'Permanent source/project/fixture templates/imported readers/original PE/metadata/header/registration/DummyDll inputs captured before collection and rehashed after all checks. All retained code/key/EH/unwind/enum/offset/event ranges and selected/called module/generic pointers/spec/mapping records rebound before and after verification.',
        'limitations':['No original native/client/Unity/GPU execution, full RenderStack build or ABI compatibility is claimed.','Volume system and nongeneric object-host callbacks are controlled boundaries here; their separately recovered algorithms are not promoted again.','Eight original FH4 language-handler/maps/cleanup contexts retain enumeration and ProfilerMarker.Auto cleanup; managed runtime thread-abort routing is not proven equivalent.','Registered external generic tail calls terminate at exact original entries. Complete engine containing-wrapper context can include other resolvers; only three selected canonical API/cache identities supply caller contracts.','C# uses exact legal aliases for the original closure/predicate/event backing field. The original one-argument constructor delegates with a null volume; marker field initializers preserve BeforeFieldInit and exact ordered IL. Native metadata107 stores no event flags, which remain unmasked in the independent original/source Cecil comparison.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'output':PROOF,'newMethods':37,'completeClasses':2,'checksPerConfiguration':runs[0]['checks'],'mutationGuards':len(negative),'status':'passed'}))



def contract_guards(original,recovered,native):
    def root(pair, side):
        return next(t for t in pair[side]['types'] if t['originalToken'] == '0x020003C1')

    def closure(pair, side):
        return next(t for t in pair[side]['types'] if t['originalToken'] == '0x020003C2')

    def nroot(n):
        return next(t for t in n['declarations'] if t['token'] == 0x020003C1)

    def swap(rows, key):
        rows[0][key], rows[1][key] = rows[1][key], rows[0][key]

    def implicit(pair):
        return next(m for m in root(pair, 1)['methods'] if '::.cctor()' in m['signature'])

    def generic(n):
        return next(m for m in nroot(n)['methods'] if m['genericContainerIndex'] >= 0)

    cases = [
        ('original method tokens', lambda p,n: swap(root(p,0)['methods'],'originalToken')),
        ('recovered method tokens', lambda p,n: swap(root(p,1)['methods'],'originalToken')),
        ('original field tokens', lambda p,n: swap(root(p,0)['fields'],'originalToken')),
        ('recovered field tokens', lambda p,n: swap(root(p,1)['fields'],'originalToken')),
        ('original property tokens', lambda p,n: swap(root(p,0)['properties'],'originalToken')),
        ('recovered property tokens', lambda p,n: swap(root(p,1)['properties'],'originalToken')),
        ('original event token', lambda p,n: root(p,0)['events'][0].update(originalToken='0x1400001F')),
        ('recovered event token', lambda p,n: root(p,1)['events'][0].update(originalToken='0x1400001F')),
        ('recovered type token', lambda p,n: root(p,1).update(originalToken='0x020003C3')),
        ('native return type', lambda p,n: nroot(n)['methods'][0]['returnTypeContract'].update(name='Object')),
        ('native method owner', lambda p,n: nroot(n)['methods'][0].update(declaringType=19977)),
        ('native parent type', lambda p,n: nroot(n)['parentTypeContract'].update(name='String')),
        ('native interfaces', lambda p,n: nroot(n)['interfaceTypeContracts'].reverse()),
        ('native event accessor', lambda p,n: nroot(n)['events'][0].update(adderToken=0x06001927)),
        ('native event type', lambda p,n: nroot(n)['events'][0]['typeContract'].update(name='Object')),
        ('native generic flags', lambda p,n: generic(n)['genericParameters'][0].update(flags=0)),
        ('native generic constraint', lambda p,n: generic(n)['genericParameters'][0]['constraints'][0].update(name='IImageEffect')),
        ('native generic owner', lambda p,n: generic(n)['genericContainer'].update(ownerIndex=124269)),
        ('implicit initializer ordered operations', lambda p,n: implicit(p)['body'].reverse()),
        ('implicit initializer extra operation', lambda p,n: implicit(p)['body'].insert(0,'IL_0000: nop')),
        ('implicit initializer synthetic token', lambda p,n: implicit(p).update(originalToken='0x06001945')),
        ('BeforeFieldInit', lambda p,n: root(p,1).update(flags=root(p,1)['flags']^0x100000)),
        ('closure alias type', lambda p,n: closure(p,1).update(name='RenderStackStructure.Core.RenderStack/_003C_003Ec__DisplayClass48_0')),
        ('closure alias method', lambda p,n: closure(p,1)['methods'][1].update(signature=closure(p,1)['methods'][1]['signature'].replace('FindDefaultSettings','FindSettings'))),
        ('backing field alias', lambda p,n: next(f for f in root(p,1)['fields']if f['originalToken']=='0x040018D0').update(name='other_CamerasChanged')),
        ('return attributes', lambda p,n: root(p,1)['methods'][0]['returnAttributes'].append('invented')),
        ('type packing', lambda p,n: root(p,1).update(packingSize=1)),
    ]
    passed=[]
    raw=[original,recovered]
    snapshot=json.dumps(raw,sort_keys=True)
    for name,mutate in cases:
        pair=copy.deepcopy(raw);n=copy.deepcopy(native);mutate(pair,n)
        try:compare_contracts(*pair,n)
        except ValueError:passed.append({'mutation':name,'status':'rejected'})
        else:raise ValueError('Declaration guard accepted mutation: '+name)
    compare_contracts(*raw,native)
    if json.dumps(raw,sort_keys=True)!=snapshot:raise ValueError('Declaration normalizer mutated raw original/recovered pair')
    return passed


if __name__=='__main__':main()
