"""Publish strict native/managed evidence for RenderStack objects and value observers."""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import sys
import xml.etree.ElementTree as ET
from inspect_buffers_recovery import identity
from inspect_renderstack_object_observer import collect,validate_fragments,bind_icall_caches
from inspect_renderstack_object_observer_source import BODIES,SOURCES,NATIVE,PROOF
from inspect_renderstack_camera_resources_recovery import run,shape
from inspect_renderstack_camera_renderer_recovery import type_name as inherited_type_name
from recover_renderstack_volumes import member_body,normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-object-observer/VerifyRenderStackObjectObserver.csproj'
ALIASES={'RenderStackStructure.Core.VolumeValueObserver`1/_003C_003Ec__DisplayClass11_0':'RenderStackStructure.Core.VolumeValueObserver`1/<>c__DisplayClass11_0',
    '_003C_003E4__this':'<>4__this','_003CRefresh_003Eb__0':'<Refresh>b__0','m_CurrentChanged':'CurrentChanged',
    **{name+'__BackingField':'<'+name+'>k__BackingField'for name in ['Width','Heights','Mode','RefreshRate']}}


def type_name(contract):
    primitives={'VOID':'Void','BOOLEAN':'Boolean','CHAR':'Char','I1':'SByte','U1':'Byte','I2':'Int16','U2':'UInt16',
        'I4':'Int32','U4':'UInt32','I8':'Int64','U8':'UInt64','R4':'Single','R8':'Double','STRING':'String','OBJECT':'Object','I':'IntPtr','U':'UIntPtr'}
    if contract['kind']in primitives and(contract.get('namespace'),contract.get('name'))!=('System',primitives[contract['kind']]):
        raise ValueError('Native primitive kind/name identity differs')
    for key in ['element','definition','declaringType']:
        if key in contract:type_name(contract[key])
    for argument in contract.get('arguments',[]):type_name(argument)
    return inherited_type_name(contract)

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
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @('RenderStackStructure.Core.RenderStackObject','RenderStackStructure.Core.RenderStackObject`2','RenderStackStructure.Core.IRenderStackObjectHost','RenderStackStructure.Core.IRenderStackObjectHost`1','RenderStackStructure.Core.ResolutionSettings','RenderStackStructure.Core.VolumeValueObserver`1','RenderStackStructure.Core.VolumeValueObserver`1/<>c__DisplayClass11_0','RenderStackStructure.Core.VolumeValueObserver`1/_003C_003Ec__DisplayClass11_0') } | ForEach-Object {"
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
    helper=out/'read-selected-contracts.ps1';helper.write_text(text,encoding='utf-8',newline='\n')
    path=out/'selected-contracts.json'
    assembly=ROOT/'out/managed/VerifyRenderStackObjectObserver/Release/net9.0/GameAssembly.RenderStackObjectObserver.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(path)],out/'contract-reader.log')
    return json.loads(path.read_text(encoding='utf-8-sig'))


def owner_name(t):
    if t['token']==0x020003D4:
        if t['name']!='<>c__DisplayClass11_0'or t['namespace']or t['declaringTypeIndex']<0:raise ValueError('Original observer closure owner differs')
        return 'RenderStackStructure.Core.VolumeValueObserver`1/<>c__DisplayClass11_0'
    return t['namespace']+'.'+t['name']


def aliases(value):
    if isinstance(value,str):
        if value in ALIASES:return ALIASES[value]
        for before,after in ALIASES.items():
            if before.startswith('RenderStackStructure.'):
                value=re.sub(r'(?<![\w.])'+re.escape(before)+r'(?![\w`])',lambda _:after,value)
        value=value.replace('::_003CRefresh_003Eb__0(', '::<Refresh>b__0(')
        return value
    if isinstance(value,list):return [aliases(x)for x in value]
    if isinstance(value,dict):return {k:aliases(v)for k,v in value.items()}
    return value


def bind_native(original,native):
    types={t['originalToken']:t for t in original['types']};bindings=[];fields=properties=events=abstracts=0
    if len(types)!=7 or len(original['types'])!=7:raise ValueError('Original selected type inventory differs')
    def generics(before,after):
        if len(before)!=len(after):raise ValueError('Original generic parameter inventory differs')
        for i,(a,b)in enumerate(zip(before,after)):
            if b['num']!=i or a['name']!=b['name']or a['flags']!=b['flags']or a['constraints']!=[type_name(c)for c in b['constraints']]:
                raise ValueError('Native/original generic parameter identity/flags/constraints differ')
    for t in native['declarations']:
        before=types.get(f"0x{t['token']:08X}");owner=owner_name(t)
        if not before or before['name']!=owner or before['flags']!=t['flags']:raise ValueError('Native/original type owner/token/flags differ')
        if before['parent']!=(type_name(t['parentContract'])if t['parentContract']else None)or before['interfaces']!=[type_name(c)for c in t['interfaceContracts']]:
            raise ValueError('Native/original parent/interface contract differs')
        generics(before['genericParameters'],t['genericParameters'])
        if t['genericContainerIndex']>=0:
            container=t['genericContainer'];params=t['genericParameters']
            if container['ownerIndex']!=t['typeDefinitionIndex']or container['is_method']or container['type_argc']!=len(params):
                raise ValueError('Native type generic container owner/kind/arity differs')
            for i,p in enumerate(params):
                if p['ownerIndex']!=t['genericContainerIndex']or p['genericParameterIndex']!=container['genericParameterStart']+i:
                    raise ValueError('Native type generic parameter container backlink differs')
        variables={p['genericParameterIndex']:p for p in t['genericParameters']}
        def check_variables(contract):
            if contract['kind']=='VAR':
                p=variables.get(contract['genericParameterIndex'])
                if not p or p['name']!=contract.get('name')or p['num']!=contract.get('genericParameterNumber'):
                    raise ValueError('Native type-variable owner/name/number differs')
            for key in ['element','definition','declaringType']:
                if key in contract:check_variables(contract[key])
            for arg in contract.get('arguments',[]):check_variables(arg)
        for contract in [f['typeContract']for f in t['fields']]+[p['typeContract']for p in t['properties']]+[e['typeContract']for e in t['events']]:
            check_variables(contract)
        method_map={m['originalToken']:m for m in before['methods']};field_map={m['originalToken']:m for m in before['fields']}
        signatures={}
        if len(method_map)!=len(t['methods'])or len(field_map)!=len(t['fields']):raise ValueError('Native/original member inventory differs')
        for m in t['methods']:
            check_variables(m['returnTypeContract'])
            for p in m['parameters']:check_variables(p['typeContract'])
            token=f"0x{m['token']:08X}";a=method_map.get(token)
            signature=type_name(m['returnTypeContract'])+' '+owner+'::'+m['name']+'('+','.join(type_name(p['typeContract'])for p in m['parameters'])+')'
            if not a or a['signature']!=signature or a['flags']!=m['flags']or a['implementationFlags']!=m['iflags']or a['returnFlags']!=int(m['returnTypeContract']['attrs'],16):
                raise ValueError('Native/original method owner/token/signature/flags differ: '+token)
            generics(a['genericParameters'],m['genericParameters'])
            for aa,bb in zip(a['parameters'],m['parameters']):
                if aa['name']!=bb['name']or aa['flags']!=int(bb['typeContract']['attrs'],16)or aa['hasConstant']:
                    raise ValueError('Native/original parameter name/flags/default differs')
            signatures[m['token']]=signature;abstracts+=bool(m['flags']&0x400)
            bindings.append({'originalToken':token,'dummyToken':a['token'],'declaringType':owner,'typeDefinitionIndex':t['typeDefinitionIndex'],
                'methodIndex':m['methodIndex'],'signature':signature})
        for f in t['fields']:
            a=field_map.get(f"0x{f['token']:08X}")
            if not a or a['name']!=f['name']or a['type']!=type_name(f['typeContract'])or a['flags']!=int(f['typeContract']['attrs'],16):raise ValueError('Native/original field owner/token/type/flags differ')
            fields+=1
        for p in t['properties']:
            a=next((a for a in before['properties']if a['originalToken']==f"0x{p['token']:08X}"),None)
            if not a or a['name']!=p['name']or a['type']!=type_name(p['typeContract'])or a['flags']!=p['attrs']or a['get']!=signatures.get(p['getterToken'])or a['set']!=signatures.get(p['setterToken']):
                raise ValueError('Native/original property owner/token/type/accessors differ')
            properties+=1
        for e in t['events']:
            a=next((a for a in before['events']if a['originalToken']==f"0x{e['token']:08X}"),None)
            if not a or a['name']!=e['name']or a['type']!=type_name(e['typeContract'])or a['add']!=signatures.get(e['addToken'])or a['remove']!=signatures.get(e['removeToken']):
                raise ValueError('Native/original event owner/token/type/accessors differ')
            events+=1
    if (len(bindings),fields,properties,events,abstracts)!=(29,11,7,1,6):raise ValueError('Complete original declaration totals differ')
    return bindings


def compare_contracts(original,recovered,native):
    original=copy.deepcopy(original);recovered=copy.deepcopy(recovered);bind_native(original,native)
    repairs=[];raw_recovered=copy.deepcopy(recovered)
    old_host=next(t for t in original['types']if t['originalToken']=='0x020003AD')
    new_host=next(t for t in recovered['types']if t['originalToken']=='0x020003AD')
    old=next(m for m in old_host['methods']if m['originalToken']=='0x060018B5');new=next(m for m in new_host['methods']if m['originalToken']=='0x060018B5')
    target='System.Void RenderStackStructure.Core.IRenderStackObjectHost::Collect()'
    witnesses=native['explicitDefaultCollectDispatch']
    if len(witnesses)!=8 or any(w['interfaceMethodToken']!='0x060018B0'or w['defaultMethodToken']!='0x060018B5'for w in witnesses):
        raise ValueError('Original explicit default Collect dispatch witness inventory differs')
    if old['overrides']!=[]or new['overrides']!=[target]or old['flags']!=225 or new['flags']!=225:
        raise ValueError('Exact original DummyDll missing MethodImpl/source syntax repair differs')
    old['overrides']=[target]
    repairs.append({'originalToken':'0x060018B5','originalDummyOverrides':[],'restoredOverride':target,'preservedFlags':225,
        'reason':'Original metadata method name/flags and eight concrete interface-offset/vtable dispatch rows bind the generic default to nongeneric Collect. DummyDll omits that MethodImpl row and generated C# uses an invalid private-virtual escaped name; explicit interface implementation restores only this known relationship.'})
    recovered=aliases(recovered);a={t['name']:t for t in original['types']};b={t['name']:t for t in recovered['types']}
    expected_field_aliases={0x04001909:'Width__BackingField',0x0400190A:'Heights__BackingField',0x0400190B:'Mode__BackingField',
        0x0400190C:'RefreshRate__BackingField',0x0400191B:'_003C_003E4__this',0x0400191A:'m_CurrentChanged'}
    actual_field_aliases={int(f['originalToken'],16):f['name']for t in raw_recovered['types']for f in t['fields']if int(f['originalToken'],16)in expected_field_aliases}
    if actual_field_aliases!=expected_field_aliases:raise ValueError('Exact legal field alias token/identifier mapping differs')
    closure=next(t for t in raw_recovered['types']if t['originalToken']=='0x020003D4')
    if closure['name']!='RenderStackStructure.Core.VolumeValueObserver`1/_003C_003Ec__DisplayClass11_0':raise ValueError('Exact legal closure type alias differs')
    if len(a)!=7 or len(b)!=7 or set(a)!=set(b):raise ValueError('Complete selected logical type set differs')
    for owner in sorted(a):
        old=a[owner];new=b[owner]
        for category,key in [('methods','signature'),('fields','name'),('properties','name'),('events','name')]:
            tokens={m['originalToken']:m[key]for m in old[category]}
            if len(tokens)!=len(old[category])or len(new[category])!=len(old[category])or len({m['originalToken']for m in new[category]})!=len(new[category]):
                raise ValueError('Original/source member token inventory differs')
            if any(tokens.get(m['originalToken'])!=m[key]for m in new[category]):raise ValueError('Original/source member token-owner-signature association differs')
            for record in [old,new]:record[category].sort(key=lambda m:m[key])
        if shape(old)!=shape(new):
            (ROOT/'out/renderstack-object-observer/final/contract-difference.json').write_text(json.dumps([old,new],indent=2)+'\n',encoding='utf-8',newline='\n')
            raise ValueError('Strict original/source declaration differs: '+owner)
    return {'types':7,'methods':29,'fields':11,'properties':7,'events':1,'preservedAbstracts':6,'exactAliases':ALIASES,'methodImplRepair':repairs}


def permanent_inputs():
    project=ROOT/PROJECT;folder=project.parent
    inputs=[Path(__file__),project,ROOT/'Directory.Build.props',ROOT/'evidence/registration-feasibility.json']
    inputs += [(folder/x.attrib['Include']).resolve()for x in ET.parse(project).getroot().iter('Compile')]
    inputs += [p for p in folder.iterdir()if p.is_file()]
    inputs += [ROOT/'tools'/name for name in ['inspect_renderstack_object_observer.py','inspect_renderstack_object_observer_source.py',
        'read_global_events_contracts.ps1','Prepare-AnimationReferences.ps1']]
    inputs += [Path(m.__file__)for m in list(sys.modules.values())if getattr(m,'__file__',None)and Path(m.__file__).suffix=='.py'and Path(m.__file__).resolve().is_relative_to(ROOT/'tools')]
    inputs += [GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll']
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    inputs += [header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h']
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    inputs += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    return list(dict.fromkeys(p.resolve()for p in inputs))


def check_ranges(native):
    binary=Path(native['binary']['path']).read_bytes();metadata=Path(native['metadata']['path']).read_bytes();count=0
    pe=__import__('inspect_runtime_startup').StartupPE(Path(native['binary']['path']))
    for key,data in [('binary',binary),('metadata',metadata)]:
        if hashlib.sha256(data).hexdigest()!=native[key]['sha256']:raise ValueError('Original identity differs')
    def check(row,data=binary,offset='fileOffset',raw='bytesHex',sha='sha256'):
        nonlocal count
        value=bytes.fromhex(row[raw]);position=row[offset]
        if data[position:position+len(value)]!=value or(sha in row and hashlib.sha256(value).hexdigest()!=row[sha]):raise ValueError('Retained original range/hash differs')
        count+=1
    retained={}
    for key in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']:
        record=native[key]
        if identity(Path(record['path']))['sha256']!=record['sha256']:raise ValueError('Retained analysis changed')
        retained[key]=json.loads(Path(record['path']).read_text())
    bodies=retained['retainedNativeAnalysis'];support=retained['retainedSupportAnalysis'];icalls=native['internalCallBindings']
    validate_fragments(bodies,{int(r['targetVA'],16)for r in native['externalTailTransfers']});validate_fragments(support)
    for row in bodies+support+retained['retainedExceptionAnalysis']+icalls['nativeWrapperRegions']+icalls['keys']+native['selectedDataConstants']+[native['noNormalReturnHelper'],native['classInitializationRuntimeBoundary']]:check(row)
    for row in native['nativeContainers']+[native['classInitializationRuntimeBoundary']]:
        if 'unwindBytesHex'in row:check(row,offset='unwindFileOffset',raw='unwindBytesHex',sha='unused')
    for t in native['declarations']:
        row=t['fieldOffsetTableEvidence'];check(row);check(row,offset='registrationPointerFileOffset',raw='registrationPointerBytesHex',sha='unused')
    for row in native['externalLayouts']:
        for key in ['sizeRecord','fieldOffsetTable','sizeRegistrationPointer','offsetRegistrationPointer']:check(row[key])
    for row in [v for enum in native['engineEnumLiterals']for v in enum['values']]:check(row,metadata,'metadataFileOffset','rawBytes','unused')
    for row in native['explicitDefaultCollectDispatch']:
        check(row,metadata,'metadataVtableFileOffset','vtableBytesHex','unused')
        check(row,metadata,'metadataInterfaceOffsetFileOffset','interfaceOffsetBytesHex','unused')
        check(row,offset='methodSpecFileOffset',raw='methodSpecBytesHex',sha='unused')
        mi,ci,mii=struct.unpack('<iii',bytes.fromhex(row['methodSpecBytesHex']))
        if (mi,ci,mii)!=(row['defaultMethodIndex'],row['classInstIndex'],row['methodInstIndex']):raise ValueError('Default-interface dispatch methodSpec differs')
    def pointer(row,key,value):
        nonlocal count
        if struct.unpack_from('<Q',binary,row[key])[0]!=int(row[value],16):raise ValueError('Original registered pointer differs')
        count+=1
    for body in bodies:
        for row in body['mappings']:
            pointer(row,'pointerFileOffset','nativeVA')
            if 'methodSpecFileOffset'in row:
                check(row,offset='methodSpecFileOffset',raw='methodSpecBytesHex',sha='unused')
                check(row,offset='genericMappingFileOffset',raw='genericMappingBytesHex',sha='unused')
                mi,ci,mii=struct.unpack('<iii',bytes.fromhex(row['methodSpecBytesHex']))
                spec,pi,_,_=struct.unpack('<iiii',bytes.fromhex(row['genericMappingBytesHex']))
                if (mi,ci,mii,spec,pi)!=(row['methodDefinitionIndex'],row['classInstIndex'],row['methodInstIndex'],row['methodSpecIndex'],row['genericMethodPointerIndex']):raise ValueError('Selected generic registration association differs')
    calls=retained['retainedCallBindings']
    for row in calls['direct']+calls['generic']:
        pointer(row,'pointerFileOffset','va')
        if 'methodSpecFileOffset'in row:
            check(row,offset='methodSpecFileOffset',raw='methodSpecBytesHex',sha='unused')
            check(row,offset='genericMappingFileOffset',raw='genericMappingBytesHex',sha='unused')
            mi,_,_=struct.unpack('<iii',bytes.fromhex(row['methodSpecBytesHex']));spec,pi,_,_=struct.unpack('<iiii',bytes.fromhex(row['genericMappingBytesHex']))
            if(mi,spec,pi)!=(row['methodIndex'],row['methodSpecIndex'],row['genericMethodPointerIndex']):raise ValueError('Called generic registration association differs')
    for row in native['genericContexts']:
        check(row,offset='rangeFileOffset',raw='rangeBytesHex',sha='unused')
        for entry in row['entries']:
            check(entry,offset='definitionFileOffset',raw='definitionBytesHex',sha='unused')
            check(entry,offset='indexFileOffset',raw='indexBytesHex',sha='unused')
    for row in native['metadataUsageSlots']:
        if struct.unpack_from('<Q',binary,pe.offset(int(row['va'],16)))[0]!=int(row['encoded'],16):raise ValueError('Original metadata usage differs')
        count+=1
    for key in icalls['keys']:
        api=key['canonicalOriginalApi'];pointer({'p':api['pointerFileOffset'],'v':key['canonicalWrapperEntryVA']},'p','v')
        if(api['declaringType'],api['method'])!=('UnityEngine.Behaviour','get_enabled_Injected'):raise ValueError('Canonical enabled API differs')
    if bind_icall_caches(bodies,icalls)!=native['internalCallCacheBindings']:raise ValueError('ICALL cache association replay differs')
    if native['exceptionContracts']or native['parameterDefaults']or len(icalls['keys'])!=1:raise ValueError('EH/default/ICALL selected inventory differs')
    verify_external_contracts(native)
    return bodies,count


def verify_external_contracts(native):
    layouts={r['name']:r for r in native['externalLayouts']}
    expected={'UnityEngine.RefreshRate':(24,[('numerator',16,'System.UInt32'),('denominator',20,'System.UInt32')]),
        'RenderStackStructure.Core.ResolutionSettings':(36,[('<Width>k__BackingField',16,'System.Int32'),('<Heights>k__BackingField',20,'System.Int32'),
            ('<Mode>k__BackingField',24,'UnityEngine.FullScreenMode'),('<RefreshRate>k__BackingField',28,'UnityEngine.RefreshRate')])}
    if set(layouts)!=set(expected):raise ValueError('Required layout type inventory differs')
    for owner,(size,fields)in expected.items():
        row=layouts[owner]
        if row['instanceSize']!=size or[(f['name'],f['nativeOffset'],type_name(f['typeContract']))for f in row['fields']]!=fields:raise ValueError('Original required value layout differs')
    enums=native['engineEnumLiterals']
    values={'ExclusiveFullScreen':0,'FullScreenWindow':1,'MaximizedWindow':2,'Windowed':3}
    if len(enums)!=1 or enums[0]['name']!='UnityEngine.FullScreenMode'or{v['name']:v['value']for v in enums[0]['values']}!=values:raise ValueError('Original FullScreenMode constants differ')
    fixture=(ROOT/'tools/verify-renderstack-object-observer/Fixtures.cs').read_text()
    for name,value in values.items():
        if len(re.findall(r'\b'+name+r'\s*=\s*'+str(value)+r'\b',fixture))!=1:raise ValueError('Explicit fixture enum constant differs from original metadata')
    find=native['findObjectsByTypeContract'];parameters=find['genericParameters']
    if find['methodIndex']!=152789 or find['name']!='FindObjectsByType'or find['declaringType']!='UnityEngine.Object'or find['parameters']or find['parameterCount']!=0 or type_name(find['returnTypeContract'])!='T[]':raise ValueError('Original zero-argument generic search API differs')
    if len(parameters)!=1 or parameters[0]['name']!='T'or parameters[0]['num']!=0 or[type_name(c)for c in parameters[0]['constraints']]!=['UnityEngine.Object']:raise ValueError('Original generic search API constraint differs')


def validate_source(texts,native):
    for low,(name,expected)in BODIES.items():
        text=texts[name];token=0x06000000|low;_,start,end=member_body(text,token)
        lines=text[start+1:end-1].strip().splitlines()
        if [x.strip()for x in lines[:2]]!=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.','// Evidence: '+PROOF+'.']:
            raise ValueError('Exact original method provenance differs')
        if normalized('\n'.join(lines[2:]))!=normalized(expected):raise ValueError('Reviewed source body differs')
    if any('UNRECOVERED IL2CPP BODY'in text for text in texts.values()):raise ValueError('Selected complete declaration has unknown body')
    offsets=[]
    for t in native['declarations']:
        name='VolumeValueObserver'if t['name']in ('VolumeValueObserver`1','<>c__DisplayClass11_0')else t['name'].split('`')[0]
        text=texts[name]
        for field in t['fields']:
            token=field['token'];match=re.search(r'\[Token\(Token = "0x0*'+f'{token:X}'+r'"\)\]',text,re.I)
            if not match:raise ValueError('Original field token absent')
            tail=text[match.end():];tail=tail[:tail.find('[Token(')]if '[Token('in tail else tail
            m=re.search(r'FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)',tail)
            expected=field['nativeOffset']-(16 if t['name']=='ResolutionSettings'else 0)
            if not m or int(m[1],16)!=expected:raise ValueError('Original/source field offset association differs')
            offsets.append({'originalToken':f'0x{token:08X}','declaringType':owner_name(t),'name':field['name'],'nativeRegisteredOffset':field['nativeOffset'],'sourceOffset':int(m[1],16),
                'interpretation':'value-type boxed header subtract16'if t['name']=='ResolutionSettings'else 'original open-generic zero-offset placeholder; no instantiated layout claim'})
    if len(offsets)!=11:raise ValueError('Field offset inventory differs')
    return offsets


def negative_guards(original,recovered,native,texts):
    checks=[]
    def reject(label,action):
        try:action()
        except(ValueError,KeyError,IndexError,TypeError):checks.append({'name':label,'status':'passed'});return
        raise ValueError('Negative guard accepted: '+label)
    def mutation(label,side,change):
        a,b,n=copy.deepcopy(original),copy.deepcopy(recovered),copy.deepcopy(native)
        change({'original':a,'source':b,'native':n}[side]);reject(label,lambda:compare_contracts(a,b,n))
    def typ(record,token):return next(t for t in record['types']if t['originalToken']==token)
    def method(record,token):return next(m for t in record['types']for m in t['methods']if m['originalToken']==token)
    compare_contracts(original,recovered,native)
    mutation('source type flags','source',lambda r:typ(r,'0x020003D3').__setitem__('flags',0))
    mutation('source method flags','source',lambda r:method(r,'0x060019DE').__setitem__('flags',0))
    mutation('source implementation flags','source',lambda r:method(r,'0x060019DE').__setitem__('implementationFlags',1))
    mutation('source return attributes','source',lambda r:method(r,'0x060019DE').__setitem__('returnAttributes',['invented']))
    mutation('source parameter default','source',lambda r:method(r,'0x060019DC')['parameters'][0].__setitem__('hasConstant',True))
    mutation('source generic constraints','source',lambda r:typ(r,'0x020003D3')['genericParameters'][0].__setitem__('constraints',[]))
    mutation('source generic variance','source',lambda r:typ(r,'0x020003D3')['genericParameters'][0].__setitem__('flags',0))
    mutation('source field alias token','source',lambda r:typ(r,'0x020003CF')['fields'][0].__setitem__('originalToken','0x0400190A'))
    mutation('source property accessor','source',lambda r:typ(r,'0x020003CF')['properties'][0].__setitem__('get','invented'))
    mutation('source event token','source',lambda r:typ(r,'0x020003D3')['events'][0].__setitem__('originalToken','0x14000001'))
    mutation('missing source explicit MethodImpl','source',lambda r:method(r,'0x060018B5').__setitem__('overrides',[]))
    mutation('wrong source explicit MethodImpl','source',lambda r:method(r,'0x060018B5').__setitem__('overrides',['System.Void RenderStackStructure.Core.IRenderStackObjectHost::Flush()']))
    mutation('original method token owner','original',lambda r:method(r,'0x060019DE').__setitem__('originalToken','0x060019DF'))
    mutation('original field token','original',lambda r:typ(r,'0x020003CF')['fields'][0].__setitem__('originalToken','0x0400190A'))
    mutation('original property token','original',lambda r:typ(r,'0x020003CF')['properties'][0].__setitem__('originalToken','0x1700094A'))
    mutation('original generic owner','native',lambda r:next(t for t in r['declarations']if t['token']==0x020003D3)['genericContainer'].__setitem__('ownerIndex',0))
    mutation('native generic backlink','native',lambda r:next(t for t in r['declarations']if t['token']==0x020003D3)['genericParameters'][0].__setitem__('ownerIndex',0))
    mutation('native method return','native',lambda r:next(m for t in r['declarations']for m in t['methods']if m['token']==0x060019DE)['returnTypeContract'].__setitem__('kind','I4'))
    mutation('native method flags','native',lambda r:next(m for t in r['declarations']for m in t['methods']if m['token']==0x060019DE).__setitem__('flags',0))
    mutation('native dispatch target','native',lambda r:r['explicitDefaultCollectDispatch'][0].__setitem__('defaultMethodToken','0x060018B4'))
    for label,before,after in [('CAS reference equality','ReferenceEquals(current, snapshot)','Equals(current, snapshot)'),('observer stale gate','ReferenceEquals(_value, value)','!ReferenceEquals(_value, value)'),('collector no filtering','Register(item);','if (item != null) Register(item);')]:
        mutant={k:v.replace(before,after)for k,v in texts.items()}
        if mutant==texts:raise ValueError('Negative source control did not mutate')
        reject(label,lambda:validate_source(mutant,native))
    bad=copy.deepcopy(native);bad['internalCallBindings']['keys'][0]['canonicalOriginalApi']['method']='get_isActiveAndEnabled_Injected';reject('exact enabled API',lambda:check_ranges(bad))
    bad=copy.deepcopy(native);bad['explicitDefaultCollectDispatch'][0]['vtableBytesHex']='00000000';reject('original dispatch raw bytes',lambda:check_ranges(bad))
    compare_contracts(original,recovered,native)
    return checks


def main():
    out=ROOT/'out/renderstack-object-observer/final';out.mkdir(parents=True,exist_ok=True)
    before=[identity(p)for p in permanent_inputs()]
    native=collect();native_identity=identity(ROOT/NATIVE)
    expected={'types':7,'methods':29,'fields':11,'genericMappings':42,'nativeEntryBodies':37,'nativeFragmentRanges':45}
    if native['summary']!=expected:raise ValueError('Native selected inventory differs')
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]
    generated += [native['internalCallBindings']['completeWrapperDecoder'],native['classInitializationRuntimeBoundary']['decoderHelper']]
    bodies,ranges=check_ranges(native);texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()};offsets=validate_source(texts,native)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',config,'--verbosity','quiet'],log)
        match=re.search(r'^RENDERSTACK_OBJECT_OBSERVER_OK checks=(\d+)$',output,re.M)
        if not match or int(match[1])!=117:raise ValueError('Actual-source verifier marker/count differs')
        runs.append({'configuration':config,'status':'passed','checks':117,'log':identity(log)})
    original,recovered=read_contracts(out);contract=compare_contracts(original,recovered,native);negative=negative_guards(original,recovered,native,texts)
    bindings=bind_native(original,native);methods=[];reviewed=[]
    for t in native['declarations']:
        owner=owner_name(t);source=SOURCES['VolumeValueObserver'if t['name']in ('VolumeValueObserver`1','<>c__DisplayClass11_0')else t['name'].split('`')[0]]
        if t['name']in ('RenderStackObject`2','ResolutionSettings','VolumeValueObserver`1','<>c__DisplayClass11_0'):
            reviewed.append({'declaringType':owner,'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':source,'fieldCount':len(t['fields']),'methodCount':len(t['methods']),'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
        for m in t['methods']:
            low=m['token']&0xffffff
            if low not in BODIES:continue
            binding=next(r for r in bindings if r['originalToken']==f"0x{m['token']:08X}")
            regions=[{k:b[k]for k in ['va','rva','ownerEntryVA','endExclusive','fileOffset','sha256']}for b in bodies if any(r['methodDefinitionIndex']==m['methodIndex']for r in b['mappings'])]
            if not regions:raise ValueError('Recovered original method lacks bound native entry')
            methods.append({**binding,'sourceFile':source,'method':m['name'],'nativeRvas':sorted({f"0x{int(b['ownerEntryVA'],16)-0x180000000:X}"for b in regions}),'nativeBodies':regions,'body':BODIES[low][1],
                'sourceBodyNormalizedSha256':hashlib.sha256(normalized(BODIES[low][1]).encode()).hexdigest(),'status':'managed-verified'})
    if len(methods)!=23 or len(reviewed)!=4:raise ValueError('Body/complete type inventory differs')
    generated += [identity(out/'read-selected-contracts.ps1'),identity(out/'selected-contracts.json'),identity(ROOT/'out/managed/VerifyRenderStackObjectObserver/Release/net9.0/GameAssembly.RenderStackObjectObserver.Verification.dll')]
    for row in before+generated+[native_identity]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Input changed during proof: '+row['path'])
    if check_ranges(native)[1]!=ranges:raise ValueError('Raw inventory changed')
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'23 new object/host/observer/resolution bodies, all29 original methods across7 logical types including6 unchanged abstract methods,4 complete types (3 concrete plus the abstract generic base whose5 methods all have recovered bodies). No native/client/Unity/GPU execution.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_identity,'proofTool':identity(Path(__file__)),'methods':methods,'reviewedTypes':reviewed,
        'sourceFiles':[{'sourceFile':path,'sha256':identity(ROOT/'src/RenderStack'/path)['sha256']}for path in SOURCES.values()],
        'counts':{'newMethods':23,'originalMethods':29,'types':7,'fields':11,'completeTypes':4,'preservedAbstracts':6},
        'contractComparison':{'status':'passed',**contract,'nativeOriginalMethodBindings':bindings,'sourceFieldOffsetBindings':offsets,'flagsAttributesDefaultsGenericConstraintsCompared':True,
            'tokenOwnerSignatureAssociationsCompared':True,'retainedContracts':identity(out/'selected-contracts.json'),'negativeGuardChecks':negative},
        'managedVerification':{'project':PROJECT,'runs':runs,'scope':'Actual four selected game sources plus actual VolumeValue and IFeature compile unchanged against controlled Instance/RenderStack and engine search/getter/layout boundaries.'},
        'verificationInputs':before,'generatedInputsRechecked':generated,'currentRawRangesChecked':ranges,
        'inputConsistency':'Permanent input closure is snapshotted before collection and rechecked after both configurations and independent contracts. Module/generic pointers/spec/mapping rows, RGCTX rows/index payloads, metadata usage slots, raw bodies/unwind/support/engine keys, field registration offsets, value layouts and original default-interface dispatch rows are checked against current original files.',
        'reviewDecisions':[
            'Enabled reads Behaviour.enabled then short-circuits GameObject.activeInHierarchy. IsSceneInstance returns true even for null. No extra Unity liveness gate is added.',
            'Generic Host resolves the current feature on every access. Lifecycle methods test host null before the self cast, preserving legal malformed CRTP subclass failure ordering.',
            'Default Collect finds the original zero-argument generic engine array once and registers every current array element in order, including nulls. Callback mutations of later elements and partial failures remain observable. The one missing original DummyDLL MethodImpl is restored from eight original interface-offset/vtable/spec witnesses while flags225 are unchanged.',
            'Resolution stores RefreshRate before Width/Heights/Mode, preserving unvalidated raw integer/enum/rational bits and the original typo Heights. Original boxed offsets subtract16; open-generic zero offsets remain navigation placeholders, not actual layout claims.',
            'Observer constructor rejects null getValue, commits initial Refresh before global subscription, and adds no cleanup on failure. Refresh resolves instance and getter before detaching old subscriptions. Stack and value are each published before their corresponding new event add; failures preserve that partial state and suppress same-reference retry.',
            'Captured stale values are ignored before reading the global instance. Current captured values from an old frame trigger Refresh; same-frame callbacks forward the actual refreadonly current value with ordinary multicast order. Event mutation uses reference-identity CAS loops.',
            'Dispose removes global, then old-camera, then value subscriptions, clearing each field only at its original publication point; no disposed guard or cleanup finally is invented. Generic value copies and nested notifications retain native source ordering.'
        ],
        'limitations':[
            'Engine enabled/gameObject/search APIs are controlled boundaries; engine scene enumeration order, liveness, reentrancy and native object construction are not executed or asserted.',
            'Focused Instance and RenderStack events are controlled raw dispatch boundaries. Real Instance catches/logs subscriber exceptions in its separate recovery; the maintained connected integration exercises the actual lifecycle without promoting methods again.',
            'Host BCL delegate/CAS and generic runtime behavior is tested on the managed host; bitwise IL2CPP runtime/GC/exception implementation equivalence and unsupported concurrent external field mutations are unclaimed.',
            'The original Object class-initialization runtime target retains its complete initial pdata and raw unwind context, but runtime EH/initialization internals are external and not CFG-closed or promoted. Other retained engine/runtime wrappers bind selected call/dispatch identity only.',
            'ResolutionSettings, VolumeValueObserver and its generated closure are complete concrete types. The abstract generic RenderStackObject<TSelf,THost> is complete because all5 declared methods have recovered concrete bodies. The nongeneric abstract base and both interfaces retain6 original abstract declarations and remain partial. No whole-assembly claim is made.'
        ]}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':'passed','methods':23,'completeTypes':4,'checksPerConfiguration':117,'rawRangesChecked':ranges,'negativeGuards':len(negative),'output':PROOF}))


if __name__=='__main__':main()
