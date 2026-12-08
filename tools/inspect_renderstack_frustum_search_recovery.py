"""Strict native/source/managed proof for the retained frustum fallback closure."""
import copy,hashlib,json,re,struct,sys,xml.etree.ElementTree as ET
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_renderstack_frustum_search import collect,validate_fragments,bind_icall_caches
from inspect_renderstack_frustum_search_source import BODIES,UNKNOWN,SOURCE,NATIVE,PROOF
from inspect_renderstack_camera_resources_recovery import run,shape
from inspect_renderstack_camera_renderer_recovery import type_name as base_type_name
from recover_renderstack_volumes import member_body,normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-frustum-search/VerifyRenderStackFrustumSearch.csproj'
PREFIX='RenderStackStructure.Core.Collections.FastFrustumSearch'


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
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -eq 'RenderStackStructure.Core.Collections.FastFrustumSearch' -or $_.FullName.StartsWith('RenderStackStructure.Core.Collections.FastFrustumSearch/') } | ForEach-Object {"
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
    raw="        $_.Constructor.FullName + ':' + [Convert]::ToBase64String($_.GetBlob())"
    semantic="""        if ($_.AttributeType.FullName -in @('Unity.Burst.BurstCompileAttribute','AOT.MonoPInvokeCallbackAttribute')) {
            $_.Constructor.FullName + ':args=' + (@($_.ConstructorArguments | ForEach-Object { $_.Type.FullName + '=' + $_.Value }) -join ',') + ';properties=' + (@($_.Properties | ForEach-Object { $_.Name + ':' + $_.Argument.Type.FullName + '=' + $_.Argument.Value } | Sort-Object) -join ',') + ';fields=' + (@($_.Fields | ForEach-Object { $_.Name + ':' + $_.Argument.Type.FullName + '=' + $_.Argument.Value } | Sort-Object) -join ',')
        } else { $_.Constructor.FullName + ':' + [Convert]::ToBase64String($_.GetBlob()) }"""
    if text.count(raw)!=1:raise ValueError('Attribute template changed')
    text=text.replace(raw,semantic)
    text=text.replace('$records=foreach($path', '$resolver=[Mono.Cecil.DefaultAssemblyResolver]::new()\n$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($OriginalPath))\n$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($RecoveredPath))\n$readerParameters=[Mono.Cecil.ReaderParameters]::new()\n$readerParameters.AssemblyResolver=$resolver\n$records=foreach($path')
    text=text.replace('[Mono.Cecil.AssemblyDefinition]::ReadAssembly($path)', '[Mono.Cecil.AssemblyDefinition]::ReadAssembly($path,$readerParameters)')
    text=text.replace('body=@($_.Body.Instructions | ForEach-Object ToString)',"callSites=@($_.Body.Instructions | Where-Object { $_.OpCode.Name -eq 'calli' } | ForEach-Object { [ordered]@{ convention=[int]$_.Operand.CallingConvention;hasThis=$_.Operand.HasThis;result=$_.Operand.ReturnType.FullName;parameters=@($_.Operand.Parameters | ForEach-Object {$_.ParameterType.FullName})} });body=@($_.Body.Instructions | ForEach-Object ToString)")
    helper=out/'read-selected-contracts.ps1' ;helper.write_text(text,encoding='utf-8',newline='\n')
    path=out/'selected-contracts.json'
    assembly=ROOT/'out/managed/VerifyRenderStackFrustumSearch/Release/net9.0/GameAssembly.RenderStackFrustumSearch.Verification.dll'
    global CONTRACT_INPUTS
    CONTRACT_INPUTS=[identity(helper),identity(assembly)]
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(path)],out/'contract-reader.log')
    raw=path.read_bytes();record=identity(path)
    if hashlib.sha256(raw).hexdigest()!=record['sha256']:raise ValueError('Cecil output changed at consumption')
    CONTRACT_INPUTS.append(record)
    for row in CONTRACT_INPUTS:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Cecil input changed during consumption')
    return json.loads(raw.decode('utf-8-sig'))


def canonical(value):
    if isinstance(value,str):
        value=value.replace(PREFIX+'/RenderStackStructure.Core.Collections.Query_00001A2D$',PREFIX+'/Query_00001A2D$')
        return value.replace('Query_00001A2D_0024','Query_00001A2D$').replace('::Query_0024BurstManaged(', '::Query$BurstManaged(')
    if isinstance(value,list):return [canonical(v)for v in value]
    if isinstance(value,dict):return {k:canonical(v)for k,v in value.items()}
    return value


def type_name(c):
    if c['kind']=='PTR':return type_name(c['element'])+'*'+('&'if c.get('byref')else '')
    if c['kind']=='GENERICINST':return type_name(c['definition'])+'<'+','.join(type_name(t)for t in c['arguments'])+'>'+('&'if c.get('byref')else '')
    return base_type_name(c)


def owner_name(t):return PREFIX if t['token']==0x020003E2 else PREFIX+'/'+t['name']


def bind_native(original,native):
    types={t['originalToken']:t for t in canonical(original)['types']};raw_types={t['originalToken']:t for t in original['types']};bindings=[]
    mapping=json.loads((ROOT/'src/RenderStack/.type-reference-map.json').read_text());mapped={int(t['originalToken'],16):t for t in mapping['types']}
    for t in native['declarations']:
        before=types.get(f"0x{t['token']:08X}");owner=owner_name(t)
        raw=raw_types.get(f"0x{t['token']:08X}");reference=mapped.get(t['token'])
        if not raw or not reference or raw['name']!=reference['name']or reference['primarySourcePath']!=SOURCE:raise ValueError('Exact raw original Cecil/type-reference-map owner/source association differs')
        if not before or before['name']!=owner or before['flags']!=t['flags']:raise ValueError('Native/original type token/owner/flags differ')
        if before['parent']!=type_name(t['parentContract'])or before['interfaces']!=[type_name(c)for c in t['interfaceContracts']]:raise ValueError('Native/original type hierarchy differs')
        methods={m['originalToken']:m for m in before['methods']};fields={f['originalToken']:f for f in before['fields']};signatures={}
        for m in t['methods']:
            token=f"0x{m['token']:08X}";prior=methods.get(token);signature=type_name(m['returnTypeContract'])+' '+owner+'::'+m['name']+'('+','.join(type_name(p['typeContract'])for p in m['parameters'])+')'
            if not prior or prior['signature']!=signature or prior['flags']!=m['flags']or prior['implementationFlags']!=m['iflags']or prior['returnFlags']!=int(m['returnTypeContract']['attrs'],16):raise ValueError('Native/original method token/owner/signature/flags differ: '+token)
            if len(prior['parameters'])!=len(m['parameters']):raise ValueError('Parameter inventory differs')
            for p,q in zip(prior['parameters'],m['parameters']):
                if p['name']!=q['name']or p['flags']!=int(q['typeContract']['attrs'],16):raise ValueError('Native/original parameter identity/flags differ')
            original_method=next(x for x in raw['methods']if x['originalToken']==token)
            signatures[m['token']]=signature;bindings.append({'originalToken':token,'dummyToken':prior['token'],'methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex'],
                'declaringType':raw['name'],'nativeDeclaringType':owner,'signature':original_method['signature'],'canonicalNativeSignature':signature})
        for f in t['fields']:
            prior=fields.get(f"0x{f['token']:08X}")
            if not prior or(prior['name'],prior['type'],prior['flags'])!=(f['name'],type_name(f['typeContract']),int(f['typeContract']['attrs'],16)):raise ValueError('Native/original field token/owner/type/flags differ')
            if 'default'in f and(not prior['hasConstant']or struct.pack('<f',prior['constant'])!=struct.pack('<f',f['default']['value'])if f['typeContract']['kind']=='R4'else prior['constant']!=f['default']['value']):raise ValueError('Native/original field constant differs')
        for p in t['properties']:
            prior=next((a for a in before['properties']if a['originalToken']==f"0x{p['token']:08X}"),None)
            if not prior or(prior['name'],prior['type'],prior['flags'],prior['get'],prior['set'])!=(p['name'],type_name(p['typeContract']),p['attrs'],signatures.get(p['getterToken']),signatures.get(p['setterToken'])):raise ValueError('Native/original property token/type/accessor differs')
    if len(types)!=10 or len(bindings)!=44 or sum(len(t['fields'])for t in original['types'])!=55:raise ValueError('Original complete declaration inventory differs')
    return bindings


def compare_contracts(original,recovered,native):
    bindings=bind_native(original,native);a=canonical(copy.deepcopy(original));b=canonical(copy.deepcopy(recovered));repairs=[]
    old={t['originalToken']:t for t in a['types']};new={t['originalToken']:t for t in b['types']}
    if set(old)!=set(new):raise ValueError('Exact source type token inventory differs')
    # Runtime delegate members cannot receive declaration Token attributes in C#.
    # Bind exactly four compiler-owned methods by complete original signature.
    prior=old['0x020003EA'];current=new['0x020003EA'];runtime_representation=[]
    before_discard=next(m for m in old['0x020003EB']['methods']if m['originalToken']=='0x06001A5D')
    after_discard=next(m for m in new['0x020003EB']['methods']if m['originalToken']=='0x06001A5D')
    if before_discard['parameters'][0]['name']!=''or after_discard['parameters'][0]['name']!='P_0'or before_discard['parameters'][0]['type']!='System.IntPtr&':raise ValueError('Exact original unnamed ref-pointer source alias differs')
    after_discard['parameters'][0]['name']=''
    old_invoke=next(m for m in prior['methods']if '::Invoke('in m['signature'])
    new_invoke=next(m for m in current['methods']if '::Invoke('in m['signature'])
    original_readonly=copy.deepcopy(old_invoke['parameters'][:2]);compiler_readonly=copy.deepcopy(new_invoke['parameters'][:2])
    modifier=' modreq(System.Runtime.InteropServices.InAttribute)'
    for p,q in zip(original_readonly,compiler_readonly):
        if p['flags']!=1 or p['attributes']!=['System.Void System.Runtime.CompilerServices.IsReadOnlyAttribute::.ctor():AQAAAA==']or q['type']!=p['type']+modifier or{**q,'type':p['type']}!=p:raise ValueError('Exact original readonly input/modreq representation differs')
    for m in current['methods']:
        if any('::'+name+'('in m['signature']for name in ['Invoke','BeginInvoke','EndInvoke']):
            if m['parameters'][:2]!=compiler_readonly:raise ValueError('Exact compiler readonly delegate inputs differ')
            raw=copy.deepcopy(m)
            if '::EndInvoke('in m['signature']:
                p=next(x for x in prior['methods']if '::EndInvoke('in x['signature'])
                if len(p['parameters'])!=1 or p['parameters'][0]['type']!='System.IAsyncResult'or len(m['parameters'])!=3:raise ValueError('Original/native versus compiler-only APM inventory differs')
                m['parameters']=m['parameters'][2:];m['signature']=p['signature']
            else:
                for index,p in enumerate(original_readonly):m['parameters'][index]['type']=p['type']
                m['signature']=m['signature'].replace(modifier,'')
            raw_source=next(x for t in recovered['types']if t['originalToken']=='0x020003EA'for x in t['methods']if canonical(x['signature'])==raw['signature'])
            runtime_representation.append({'rawCompilerMethod':copy.deepcopy(raw_source),'canonicalCompilerMethod':raw,'logicalComparisonSignature':m['signature'],
                'scope':'Runtime declaration only, unpromoted: exactly2 original flags1/IsReadOnly inputs gain compiler modreq; current compiler repeats those2 inputs in EndInvoke, while original native/Cecil APM EndInvoke has only IAsyncResult. No APM behavior or exact APM source API equivalence is claimed.'})
    for m in current['methods']:
        p=next((x for x in prior['methods']if x['signature']==m['signature']),None)
        if not p or m['originalToken']is not None or m['implementationFlags']!=3 or p['implementationFlags']!=3:raise ValueError('Exact compiler-owned runtime delegate method binding differs')
        m['originalToken']=p['originalToken']
        for index,(x,y)in enumerate(zip(p['parameters'],m['parameters'])):
            if x['name']=='':
                if y['name']not in {'object','method','callback','result'}:raise ValueError('Exact compiler-owned empty parameter alias differs')
                repairs.append({'originalMethodToken':p['originalToken'],'parameterIndex':index,'originalName':'','compilerName':y['name']});y['name']=''
    defaults={(r['originalMethodToken'],r['parameter']):r for r in native['parameterDefaults']}
    missing={('0x06001A38','allocator'),('0x06001A42','dep'),('0x06001A43','dep')}
    if set(defaults)!=missing|{('0x06001A3B','maxDistance'),('0x06001A3C','maxDistance')}:raise ValueError('Original parameter default inventory differs')
    for t in a['types']:
        for m in t['methods']:
            for p in m['parameters']:
                key=m['originalToken'],p['name']
                if key not in defaults:continue
                row=defaults[key]
                if p['flags']!=0x1010:raise ValueError('Original default parameter flags changed')
                if key in missing:
                    if p['hasConstant']or(row['dataIndex']!=-1 if key[1]=='dep'else row['rawBytes']!='08' or row['value']!=4):raise ValueError('Exact missing DummyDLL Constant repair differs')
                    p['hasConstant']=True;p['constant']=row['value']
                elif not p['hasConstant']or struct.pack('<f',p['constant'])!=struct.pack('<f',row['value']):raise ValueError('Original float default differs')
    calli=[]
    for token,t in old.items():
        q=new[token]
        for category,key in [('methods','signature'),('fields','name'),('properties','name'),('events','name')]:
            x={v['originalToken']:v[key]for v in t[category]}
            if len(x)!=len(t[category])or len(q[category])!=len(t[category])or any(x.get(v['originalToken'])!=v[key]for v in q[category]):raise ValueError('Per-member source Token→owner/signature association differs')
            for r in [t,q]:r[category].sort(key=lambda v:v[key])
        for m in q['methods']:
            sites=m.pop('callSites');original_method=next(x for x in t['methods']if x['originalToken']==m['originalToken']);original_method.pop('callSites')
            if sites:
                expected_parameters=[PREFIX+'/Frustum&'+modifier,PREFIX+'/DistanceLimit&'+modifier,'System.Int32','System.Int32','System.UInt64*','System.Int32*']
                if m['originalToken']!='0x06001A5F'or len(sites)!=1 or sites[0]['convention']!=1 or sites[0]['hasThis']or sites[0]['result']!='System.Int32'or sites[0]['parameters']!=expected_parameters:raise ValueError('Exact unmanaged Cdecl callsite differs')
                calli+=sites
        if shape(t)!=shape(q):
            (ROOT/'out/renderstack-frustum-search/final/difference.json').write_text(json.dumps([t,q],indent=2)+'\n',encoding='utf-8',newline='\n')
            raise ValueError('Strict original/source complete declaration differs: '+t['name'])
    if len(calli)!=1 or len(repairs)!=5:raise ValueError('Compiler-owned parameter/Cdecl inventory differs')
    exact_aliases=[]
    for token,suffix in [('0x020003EA','PostfixBurstDelegate'),('0x020003EB','BurstDirectCall')]:
        raw_original=next(t for t in original['types']if t['originalToken']==token);raw_source=next(t for t in recovered['types']if t['originalToken']==token)
        expected_original=PREFIX+'/RenderStackStructure.Core.Collections.Query_00001A2D$'+suffix
        expected_source=PREFIX+'/Query_00001A2D_0024'+suffix
        if raw_original['name']!=expected_original or raw_source['name']!=expected_source:raise ValueError('Exact generated nested owner alias differs')
        exact_aliases.append({'originalTypeToken':token,'originalRawOwner':expected_original,'nativeCanonicalOwner':PREFIX+'/Query_00001A2D$'+suffix,'sourceOwner':expected_source})
    return {'types':10,'methods':44,'fields':55,'properties':5,'runtimeDelegateMethodsUnpromoted':4,'exactGeneratedOwnerAliases':exact_aliases,'runtimeParameterNameAliases':repairs,'unnamedRefParameterAlias':{'originalMethodToken':'0x06001A5D','parameterIndex':0,'originalName':'','sourceName':'P_0'},'runtimeDeclarationRepresentation':runtime_representation,'missingConstantRowsRepaired':[defaults[k]for k in sorted(missing)],'cdeclCallSites':calli,'bindings':bindings}


def source_guard(native,text):
    bodies=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text());records=[]
    for low,expected in BODIES.items():
        token=0x06000000|low;begin,start,end=member_body(text,token);lines=text[start+1:end-1].strip().splitlines()
        if [s.strip()for s in lines[:2]]!=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.','// Evidence: '+PROOF+'.']:raise ValueError('Exact original method proof marker differs')
        if normalized('\n'.join(lines[2:]))!=normalized(expected):raise ValueError('Reviewed frustum source body differs')
        m=next(m for t in native['declarations']for m in t['methods']if m['token']==token)
        entries={int(b['ownerEntryVA'],16)-0x180000000 for b in bodies if any(x['methodDefinitionIndex']==m['methodIndex']for x in b['mappings'])}
        rva=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[begin:start])
        if not rva or int(rva[1],16)not in entries:raise ValueError('Source Address RVA does not bind exact original registered method entry')
        records.append({'originalToken':f'0x{token:08X}','sourceAddressRva':rva[1],'registeredEntryRvas':[f'0x{v:X}'for v in sorted(entries)]})
    unknown={int(s,16)&0xffffff for s in re.findall(r'UNRECOVERED IL2CPP BODY dummyToken=(0x[0-9A-Fa-f]+)',text)}
    if unknown!=UNKNOWN:raise ValueError('Exact three erased unknown marker inventory differs')
    for name,token in [('FrustumPlane','0x20003E3'),('Frustum','0x20003E4'),('DistanceLimit','0x20003E5')]:
        if not re.search(r'\[Token\(Token = "'+token+r'"\)\][\s\S]*?internal struct '+name+r'\b',text):raise ValueError('Exact legal C# generated argument visibility representation differs')
    if 'new Query_00001A2D_0024PostfixBurstDelegate(Query)'not in text:raise ValueError('Fresh original compile delegate allocation disappeared')
    if len(records)!=35:raise ValueError('Promoted source body inventory differs')
    return records


def burst_generic_binding(native):
    """Bind the exact Query delegate MethodInfo and typed compiler MethodSpec."""
    from inspect_runtime_startup import StartupPE
    pe=StartupPE(Path(native['binary']['path']));registration=json.loads(Path(native['registration']['path']).read_text())
    fields=registration['metadataRegistrationCandidates'][0]['fields']
    query=next(m for t in native['declarations']for m in t['methods']if m['token']==0x06001A4D)
    delegate=next(t for t in native['declarations']if t['token']==0x020003EA)
    compiler=next(a for a in native['dependencies']['apis']if a['declaringTypeName']=='Unity.Burst.BurstCompiler'and a['name']=='CompileFunctionPointer')
    usages={u['va']:u for u in native['metadataUsageSlots']};target=usages['0x187323B68'];spec=usages['0x187323B70']
    if target['kind']!=3 or target['index']!=query['methodIndex']or target['method']['methodIndex']!=query['methodIndex']:raise ValueError('Original fresh delegate does not target exact Query MethodInfo')
    if spec['kind']!=6 or spec['method']['methodIndex']!=compiler['methodIndex']or len(spec['methodArguments'])!=1 or spec['methodArguments'][0].get('typeDefinitionIndex')!=delegate['typeDefinitionIndex']:raise ValueError('Original typed compiler MethodSpec does not bind exact selected delegate')
    records=[]
    def retain(position,size,role):
        raw=pe.data[position:position+size];records.append({'fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'role':role});return raw
    offset=fields['methodSpecs']['fileOffset']+spec['index']*12
    method,class_inst,method_inst=struct.unpack('<iii',retain(offset,12,'Original typed CompileFunctionPointer<QueryDelegate> MethodSpec'))
    if method!=compiler['methodIndex']or class_inst!=-1 or method_inst<0:raise ValueError('Original typed compiler spec row differs')
    pointer=struct.unpack('<Q',retain(fields['genericInsts']['fileOffset']+method_inst*8,8,'Original typed method-instantiation registration pointer'))[0]
    instance=retain(pe.offset(pointer,16),16,'Original Il2CppGenericInst count/pointer layout')
    count,argv=struct.unpack('<I4xQ',instance)
    if count!=1:raise ValueError('Original typed compiler generic argument arity differs')
    argument=struct.unpack('<Q',retain(pe.offset(argv,8),8,'Original typed generic argument pointer'))[0]
    expected=struct.unpack('<Q',retain(fields['types']['fileOffset']+spec['methodArguments'][0]['index']*8,8,'Original selected delegate Il2CppType registration pointer'))[0]
    if argument!=expected:raise ValueError('Original typed compiler generic delegate pointer differs')
    return {'queryOriginalToken':'0x06001A4D','compilerMethodIndex':compiler['methodIndex'],'delegateOriginalToken':'0x020003EA','typedMethodSpecIndex':spec['index'],'rawRangesChecked':5,'rawRanges':records,
        'scope':'Exact original metadata MethodInfo is Query, not Query$BurstManaged. Typed compiler MethodSpec/generic-instantiation points to the selected six-argument Cdecl delegate; shared registered code remains an external Burst compiler boundary.'}


def permanent_inputs():
    project=ROOT/PROJECT;folder=project.parent
    paths=[Path(__file__),project,ROOT/'Directory.Build.props',ROOT/'src/RenderStack/.type-reference-map.json',ROOT/'evidence/registration-feasibility.json',ROOT/'tools/read_global_events_contracts.ps1',
        ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'tools/inspect_renderstack_frustum_search.py',ROOT/'tools/inspect_renderstack_frustum_search_source.py',
        ROOT/'tools/inspect_renderstack_frustum_search_api.ps1',ROOT/'tools/inspect_renderstack_frustum_search_visibility.ps1',ROOT/'tools/inspect_renderstack_frustum_search_guards.py']
    paths += [(folder/c.attrib['Include']).resolve()for c in ET.parse(project).getroot().iter('Compile')]
    paths += [Path(m.__file__)for m in list(sys.modules.values())if getattr(m,'__file__',None)and Path(m.__file__).suffix=='.py'and Path(m.__file__).resolve().is_relative_to(ROOT/'tools')]
    paths += [GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll']
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        paths += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    paths += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll')for name in ['UnityEngine.MathematicsModule','Unity.Burst']]
    paths += [ROOT/'out/animation-reference-inputs/reference-provenance.json',ROOT/'evidence/renderstack-search-storage-recovery.json',ROOT/'evidence/renderstack-search-storage-native.json']
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    paths += [header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h',header.parent/'vm-utils/BlobReader.cpp',header.parent/'vm-utils/BlobReader.h',header.parent/'utils/MemoryRead.cpp',header.parent/'utils/MemoryRead.h']
    return list(dict.fromkeys(p.resolve()for p in paths))


def guards(original,recovered,native,text):
    checks=[];unchanged=json.dumps([original,recovered],sort_keys=True)
    def reject(label,work):
        try:work()
        except(ValueError,KeyError,IndexError,TypeError):checks.append({'name':label,'status':'passed'});return
        raise ValueError('Negative control accepted: '+label)
    def mutation(label,side,change):
        a,b,n=copy.deepcopy(original),copy.deepcopy(recovered),copy.deepcopy(native);change({'original':a,'source':b,'native':n}[side]);reject(label,lambda:compare_contracts(a,b,n))
    def typ(r,token):return next(t for t in r['types']if t['originalToken']==token)
    def method(r,token):return next(m for t in r['types']for m in t['methods']if m['originalToken']==token)
    compare_contracts(original,recovered,native)
    mutation('source type flags','source',lambda r:typ(r,'0x020003E3').__setitem__('flags',1048845))
    mutation('source field token swap','source',lambda r:typ(r,'0x020003E3')['fields'][0].__setitem__('originalToken','0x0400195A'))
    mutation('source property token swap','source',lambda r:typ(r,'0x020003E2')['properties'][0].__setitem__('originalToken','0x1700095B'))
    mutation('source method token swap','source',lambda r:method(r,'0x06001A4F').__setitem__('originalToken','0x06001A50'))
    mutation('source method flags','source',lambda r:method(r,'0x06001A4F').__setitem__('flags',0))
    mutation('source method implementation flags','source',lambda r:method(r,'0x06001A4F').__setitem__('implementationFlags',0))
    mutation('source method return attributes','source',lambda r:method(r,'0x06001A4F').__setitem__('returnAttributes',['invented']))
    mutation('source Burst attribute','source',lambda r:method(r,'0x06001A4D').__setitem__('attributes',[]))
    mutation('source default parameter flags','source',lambda r:method(r,'0x06001A38')['parameters'][1].__setitem__('flags',0x10))
    mutation('source default value','source',lambda r:method(r,'0x06001A38')['parameters'][1].__setitem__('constant',3))
    mutation('native method return name','native',lambda r:next(m for t in r['declarations']for m in t['methods']if m['token']==0x06001A4F)['returnTypeContract'].__setitem__('name','Single'))
    mutation('native original field offset owner token','native',lambda r:next(t for t in r['declarations']if t['name']=='FrustumPlane')['fields'][0].__setitem__('token',0x0400195A))
    mutation('original readonly attr required','original',lambda r:method(r,'0x06001A5A')['parameters'][0].__setitem__('attributes',[]))
    mutation('original empty default row','native',lambda r:next(p for p in r['parameterDefaults']if p['originalMethodToken']=='0x06001A42').__setitem__('dataIndex',0))
    mutation('source cdecl convention','source',lambda r:method(r,'0x06001A5F')['callSites'][0].__setitem__('convention',0))
    mutation('source cdecl argument type','source',lambda r:method(r,'0x06001A5F')['callSites'][0]['parameters'].__setitem__(4,'System.Int32*'))
    mutation('source cdecl argument order','source',lambda r:method(r,'0x06001A5F')['callSites'][0]['parameters'].__setitem__(0,PREFIX+'/DistanceLimit& modreq(System.Runtime.InteropServices.InAttribute)'))
    mutation('source cdecl arity','source',lambda r:method(r,'0x06001A5F')['callSites'][0]['parameters'].pop())
    mutation('source delegate required modifier','source',lambda r:next(m for t in r['types']if t['originalToken']=='0x020003EA'for m in t['methods']if '::Invoke('in m['signature'])['parameters'][0].__setitem__('type',PREFIX+'/Frustum&'))
    mutation('source APM extra parameter','source',lambda r:next(m for t in r['types']if t['originalToken']=='0x020003EA'for m in t['methods']if '::EndInvoke('in m['signature'])['parameters'].pop())
    for label,before,after in [('raw sign test','((int*)&left)[lane]','0'),('distance cap','square < float.MaxValue','square > float.MaxValue'),('fresh delegate','new Query_00001A2D_0024PostfixBurstDelegate(Query)','Query'),('group wrap','unchecked(_count + 7) >> 3','_count >> 3'),('registered source RVA','RVA = "0x4A8D840"','RVA = "0x4A8D841"')]:
        altered=text.replace(before,after)
        if altered==text:raise ValueError('Source negative did not mutate: '+label)
        reject(label,lambda:source_guard(native,altered))
    compare_contracts(original,recovered,native)
    if json.dumps([original,recovered],sort_keys=True)!=unchanged:raise ValueError('Contract comparisons mutated retained raw records')
    return checks


def main():
    from inspect_renderstack_frustum_search_guards import guard_raw_ranges,guard_apis,guard_source_offsets
    out=ROOT/'out/renderstack-frustum-search/final';out.mkdir(parents=True,exist_ok=True)
    before=[identity(p)for p in permanent_inputs()]
    native=collect();native_identity=identity(ROOT/NATIVE)
    if native['summary']!={'types':10,'methods':44,'fields':55,'genericMappings':0,'nativeEntryBodies':44,'nativeFragmentRanges':47}:raise ValueError('Native selected inventory differs')
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]
    generated += native['dependencies']['decoderInputs']+[native['internalCallBindings']['completeWrapperDecoder'],native['classInitializationRuntimeBoundary']['decoderHelper']]
    bodies,ranges,raw_evidence=guard_raw_ranges(native);generic_binding=burst_generic_binding(native)
    text=(ROOT/'src/RenderStack'/SOURCE).read_text();source_addresses=source_guard(native,text);offsets=guard_source_offsets(native,ROOT/'src/RenderStack'/SOURCE)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',config,'--verbosity','quiet'],log)
        match=re.search(r'^RENDERSTACK_FRUSTUM_SEARCH_OK checks=(\d+)$',output,re.M)
        if not match or int(match[1])!=59328:raise ValueError('Actual-source marker/count differs')
        runs.append({'configuration':config,'status':'passed','checks':59328,'log':identity(log)})
        visibility_path=ROOT/('out/renderstack-frustum-search/'+config+'-visibility.json')
        visibility_raw=visibility_path.read_bytes();visibility_identity=identity(visibility_path)
        if hashlib.sha256(visibility_raw).hexdigest()!=visibility_identity['sha256']:raise ValueError('Visibility report changed at consumption')
        visibility=json.loads(visibility_raw.decode('utf-8-sig'))
        generated += [visibility_identity,visibility['before'],visibility['after']]
    original,recovered=read_contracts(out);contract=compare_contracts(original,recovered,native);negative=guards(original,recovered,native,text)
    api_assembly=ROOT/'out/managed/VerifyRenderStackFrustumSearch/Release/net9.0/GameAssembly.RenderStackFrustumSearch.Verification.dll'
    api_inputs=[identity(ROOT/'tools/inspect_renderstack_frustum_search_api.ps1'),identity(api_assembly)]
    run(['pwsh','-NoProfile','-File',str(ROOT/'tools/inspect_renderstack_frustum_search_api.ps1'),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),'-AssemblyPath',str(api_assembly),'-OriginalDirectory',str(GAME/'IL2CPP Dump/DummyDll'),'-OutputPath',str(out/'required-apis.json')],out/'required-apis.log')
    api_inputs.append(identity(out/'required-apis.json'));apis=guard_apis(native,out/'required-apis.json');generated+=CONTRACT_INPUTS+api_inputs
    bindings={b['originalToken']:b for b in contract['bindings']};methods=[];reviewed=[]
    raw_owners={t['originalToken']:t['name']for t in original['types']}
    for t in native['declarations']:
        if t['name']in ('FrustumPlane','Frustum','DistanceLimit','QueryJob','ChunkJob','Query_00001A2D$BurstDirectCall'):
            reviewed.append({'declaringType':raw_owners[f"0x{t['token']:08X}"],'nativeDeclaringType':owner_name(t),'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':SOURCE,'fieldCount':len(t['fields']),'methodCount':len(t['methods']),'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
        for m in t['methods']:
            low=m['token']&0xffffff
            if low not in BODIES:continue
            regions=[{k:b[k]for k in ['va','ownerEntryVA','rva','fileOffset','endExclusive','sha256']}for b in bodies if any(r['methodDefinitionIndex']==m['methodIndex']for r in b['mappings'])]
            methods.append({**bindings[f"0x{m['token']:08X}"],'sourceFile':SOURCE,'method':m['name'],'nativeRvas':sorted({f"0x{int(b['ownerEntryVA'],16)-0x180000000:X}"for b in regions}),'nativeBodies':regions,
                'body':BODIES[low],'sourceBodyNormalizedSha256':hashlib.sha256(normalized(BODIES[low]).encode()).hexdigest(),'status':'managed-verified'})
    if len(methods)!=35 or len(reviewed)!=6:raise ValueError('Promoted/complete type inventory differs')
    for row in before+generated+[native_identity]:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Proof input changed after consumption: '+row['path'])
    if guard_raw_ranges(native)[1]!=ranges or burst_generic_binding(native)!=generic_binding:raise ValueError('Native range/typed generic binding inventory changed')
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_identity,'proofTool':identity(Path(__file__)),
        'scope':'35 newly recovered frustum/storage/job/direct-call bodies with actual AabbStreams and SearchHits. Two prior leaf getters retained without duplicate promotion. Three erased AVX/intrinsic bodies and four runtime delegate declarations remain unpromoted; six selected types complete. No native/client/Unity/Burst/GPU execution.',
        'methods':methods,'reviewedTypes':reviewed,'sourceFiles':[{'sourceFile':SOURCE,'sha256':identity(ROOT/'src/RenderStack'/SOURCE)['sha256']}],
        'counts':{'newMethods':35,'originalMethods':44,'types':10,'fields':55,'completeTypes':6,'priorLeaves':2,'unresolvedErasedBodies':3,'runtimeDelegateDeclarations':4},
        'contractComparison':{'status':'passed','scope':'Exact original native↔Cecil↔executed source declarations except the separately retained compiler-owned delegate readonly/APM representation; no blanket flag/attribute normalization.',**contract,
            'sourceAddressBindings':source_addresses,'sourceFieldOffsetBindings':offsets,'requiredExternalApis':apis,'negativeGuardChecks':negative,'retainedContracts':identity(out/'selected-contracts.json')},
        'managedVerification':{'project':PROJECT,'runs':runs,'scope':'Actual FastFrustumSearch, AabbStreams and SearchHits compile unchanged except documented three legal C# type visibility representations restored to exact original flags in verifier metadata. Explicit engine allocation/native-array/math/Burst-compiler/job fixtures; no original native or GPU execution.',
            'scopedWarningSuppressions':[{'code':'CS8981','reason':'Original Unity math fixture type name math is lowercase.'},{'code':'CS0169','reason':'Original private WidePlane/WideLimit fields whose erased intrinsic consumers remain unknown are preserved without invented uses.'}]},
        'verificationInputs':before,'generatedInputsRechecked':generated,'currentRawRangesChecked':ranges+5,'rawRangeEvidence':raw_evidence,'burstTypedGenericBinding':generic_binding,
        'visibilityRestoration':[json.loads((ROOT/('out/renderstack-frustum-search/'+c+'-visibility.json')).read_text())for c in ['Release','Debug']],
        'inputConsistency':'Permanent source/project/fixture/collector/readers/SDK/binary/metadata/registration/original DLLs/Cecil/Iced/Prepare/raw+derived annotation closure snapshotted before collection; generated readers, raw reports, contracts, required API report and verifier DLL snapshotted at consumption and all rechecked before publication.',
        'reviewDecisions':[
            'Logical capacity clamps64, allocated stride rounds16 with signed overflow, seventh stream stores saturated squared distance. Constructor allocates bounds then hit storage, pads all stride, finally commits count; failures add no cleanup.',
            'Add/Set write before count publication and retain cached hits. Remove moves all7 streams then pads; Clear retains cached hit count. Copy tests destination capacity against active source count, copies/pads, publishes count then clears destination hit count. Resize publishes null then replacement before copy and old disposal.',
            'Plane support chooses max for ordered >=0 (including -0) and min for negative or NaN. Four-wide distances evaluate ny*y+nx*x, then nz*z, then d; distance centers evaluate max+min times0.5 then subtract position, squared sum y*y+x*x then z*z with ordered maximum>=square.',
            'Fallback snapshots frustum/limit, checks distance mask before planes, evaluates Left/Right and sign-bit all-reject shortcut, then Bottom/Top/Near/Far. Raw sign-bit OR accepts positive NaNs and rejects negative NaNs/-0. Store4 retains speculative writes even final mask0. No extra logical-count tail mask is added to finite inverted padding.',
            'Find resets writer completion before plane validation; Schedule validates frustum before resetting writer. Empty calls clear hit count and skip planes. Jobs use threshold32768/chunk4096, group chunks512, batch1 and actual SearchHits ordered completion compaction.',
            'Burst cache compiles a fresh static Query delegate on every zero-pointer retry, publishes returned pointer after compiler call, rereads cache into ref result. Invoke uses original IsEnabled/nonzero-pointer gate and exact six-argument unmanaged Cdecl callsite, otherwise SSE fallback. Tests never execute a nonzero unmanaged pointer.',
            'Exactly three IL-generated argument structs require internal legal C# visibility. Independent Cecil token/RID binding plus CLI table parsing restores only their3 TypeDef.Flags words to original NestedPrivate, preserving every other byte and physical metadata token. Runtime delegate async signatures remain a separately documented current-compiler representation rather than a recovered APM API.',
            'Three erased methods QueryAvx2/WidePlane.Distance/WideLimit.Inside remain explicit unknowns despite shipped zero/zero-vector/255 stubs. Four runtime delegate methods are declarations, not game-body promotions; no outer/WidePlane/WideLimit/delegate whole-type claim.'
        ],
        'limitations':[
            'No compiled Burst backend or erased AVX algorithm is inferred from scalar/native stubs. The original preserved SSE fallback and supported constructors/control paths are the recovered scope.',
            'Native-array/unsafe allocator and job scheduling APIs are controlled host boundaries; valid allocated buffers are assumed for pointer kernels. Engine allocation acceptance, actual job safety/thread execution, driver/GPU/native/client effects and unsupported concurrent mutation are unclaimed.',
            'Float4/v256/Plane layout and every required new external call signature are independently bound to original metadata/DummyDLLs. Host floating-point/BCL behavior is tested, without claiming cross-runtime NaN payload, FP-control/denormal, future Burst-fast optimization or bitwise external math equivalence.',
            'Original runtime class-init and external CRT zero-fill initial pdata/unwind/dispatch tables are retained; complete indirect CRT CFG/runtime exception implementation is external. Registered CompileFunctionPointer/IsEnabled regions bind identity/control context only; original Burst implementation is not executed or reimplemented.',
            'Runtime delegate Invoke/BeginInvoke add exactly2 guarded compiler InAttribute modifiers; current compiler EndInvoke repeats those2 readonly inputs before IAsyncResult, unlike original native/Cecil EndInvoke. These raw signatures and original flags/readonly attributes are retained separately; the delegate type/APM API is not complete or promoted.'
        ]}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':'passed','methods':35,'completeTypes':6,'checksPerConfiguration':59328,'negativeGuards':len(negative),'rawRanges':ranges+5,'output':PROOF}))


if __name__=='__main__':main()
