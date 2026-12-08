"""Strict four-body bounding Burst cache recovery proof."""
"""Strict native/source/managed proof for the retained frustum fallback closure."""
import copy,hashlib,json,re,struct,sys,xml.etree.ElementTree as ET
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_renderstack_bounding_burst import collect,validate_fragments,bind_icall_caches
from recover_renderstack_bounding_burst import BODIES,SOURCE,NATIVE,PROOF
UNKNOWN={0x1A1E,0x1A23}
from inspect_renderstack_camera_resources_recovery import run,shape
from inspect_renderstack_camera_renderer_recovery import type_name as base_type_name
from recover_renderstack_volumes import member_body,normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-bounding-search/VerifyRenderStackBoundingSearch.csproj'
PREFIX='RenderStackStructure.Core.Collections.FastBoundingSearch'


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
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -eq 'RenderStackStructure.Core.Collections.FastBoundingSearch' -or $_.FullName.StartsWith('RenderStackStructure.Core.Collections.FastBoundingSearch/') } | ForEach-Object {"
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
    assembly=ROOT/'out/managed/VerifyRenderStackBoundingSearch/Release/net9.0/GameAssembly.RenderStackBoundingSearch.Verification.dll'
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
        for name in ['WriteAll_00001A0C','Query_00001A0D']:
            for suffix in ['PostfixBurstDelegate','BurstDirectCall']:
                value=value.replace(PREFIX+'/RenderStackStructure.Core.Collections.'+name+'$'+suffix,PREFIX+'/'+name+'$'+suffix)
                value=value.replace(name+'_0024'+suffix,name+'$'+suffix)
        return value.replace('::WriteAll_0024BurstManaged(', '::WriteAll$BurstManaged(').replace('::Query_0024BurstManaged(', '::Query$BurstManaged(')
    if isinstance(value,list):return [canonical(v)for v in value]
    if isinstance(value,dict):return {k:canonical(v)for k,v in value.items()}
    return value


def type_name(c):
    if c['kind']=='PTR':return type_name(c['element'])+'*'+('&'if c.get('byref')else '')
    if c['kind']=='GENERICINST':return type_name(c['definition'])+'<'+','.join(type_name(t)for t in c['arguments'])+'>'+('&'if c.get('byref')else '')
    return base_type_name(c)


def owner_name(t):return PREFIX if t['token']==0x020003D9 else PREFIX+'/'+t['name']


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
    if len(types)!=9 or len(bindings)!=42 or sum(len(t['fields'])for t in original['types'])!=29:raise ValueError('Original complete declaration inventory differs')
    return bindings



def compare_contracts(original,recovered,native):
    bindings=bind_native(original,native);a=canonical(copy.deepcopy(original));b=canonical(copy.deepcopy(recovered));repairs=[];runtime=[]
    old={t['originalToken']:t for t in a['types']};new={t['originalToken']:t for t in b['types']}
    if set(old)!=set(new):raise ValueError('Source type token inventory differs')
    modifier=' modreq(System.Runtime.InteropServices.InAttribute)'
    for owner,dispatcher,readonly in [('0x020003DE','0x020003DF',1),('0x020003E0','0x020003E1',2)]:
        prior,current=old[owner],new[owner]
        p=next(m for m in old[dispatcher]['methods']if '::GetFunctionPointerDiscard('in m['signature'])
        q=next(m for m in new[dispatcher]['methods']if '::GetFunctionPointerDiscard('in m['signature'])
        if p['parameters'][0]['name']!=''or q['parameters'][0]['name']!='P_0'or p['parameters'][0]['type']!='System.IntPtr&':raise ValueError('Exact unnamed ref-pointer parameter alias differs')
        q['parameters'][0]['name']='';repairs.append({'methodToken':p['originalToken'],'originalName':'','sourceName':'P_0'})
        invoke=next(m for m in prior['methods']if '::Invoke('in m['signature']);source=next(m for m in current['methods']if '::Invoke('in m['signature'])
        original_readonly=copy.deepcopy(invoke['parameters'][:readonly]);compiler_readonly=copy.deepcopy(source['parameters'][:readonly])
        for p,q in zip(original_readonly,compiler_readonly):
            if p['flags']!=1 or p['attributes']!=['System.Void System.Runtime.CompilerServices.IsReadOnlyAttribute::.ctor():AQAAAA==']or q['type']!=p['type']+modifier or {**q,'type':p['type']}!=p:raise ValueError('Exact runtime readonly parameter representation differs')
        for m in current['methods']:
            if any('::'+name+'('in m['signature']for name in ['Invoke','BeginInvoke','EndInvoke']):
                if m['parameters'][:readonly]!=compiler_readonly:raise ValueError('Compiler runtime readonly inputs differ')
                raw=copy.deepcopy(m)
                if '::EndInvoke('in m['signature']:
                    p=next(x for x in prior['methods']if '::EndInvoke('in x['signature'])
                    if len(p['parameters'])!=1 or p['parameters'][0]['type']!='System.IAsyncResult'or len(m['parameters'])!=readonly+1:raise ValueError('Exact original/compiler-only APM EndInvoke inventory differs')
                    m['parameters']=m['parameters'][readonly:];m['signature']=p['signature']
                else:
                    for i,p in enumerate(original_readonly):m['parameters'][i]['type']=p['type']
                    m['signature']=m['signature'].replace(modifier,'')
                runtime.append({'originalTypeToken':owner,'rawCompilerMethod':raw,'logicalSignature':m['signature'],'scope':'Runtime declaration unpromoted; original readonly flags/attributes required. Compiler adds exactly listed input modreqs and repeats readonly inputs in APM EndInvoke; no APM API/behavior recovery claim.'})
            p=next((x for x in prior['methods']if x['signature']==m['signature']),None)
            if not p or m['originalToken']is not None or m['implementationFlags']!=3 or p['implementationFlags']!=3:raise ValueError('Exact compiler-owned runtime method association differs')
            m['originalToken']=p['originalToken']
            for i,(x,y)in enumerate(zip(p['parameters'],m['parameters'])):
                if x['name']=='':
                    if y['name']not in {'object','method','callback','result'}:raise ValueError('Exact runtime compiler empty parameter name differs')
                    repairs.append({'methodToken':p['originalToken'],'parameterIndex':i,'originalName':'','sourceName':y['name']});y['name']=''
    defaults={(r['originalMethodToken'],r['parameter']):r for r in native['parameterDefaults']}
    if {key:r['value']for key,r in defaults.items()}!={('0x06001A0E','inverseLogic'):0,('0x06001A0E','allocator'):4,('0x06001A18','dep'):None}:raise ValueError('Exact native default inventory differs')
    missing={('0x06001A0E','allocator'),('0x06001A18','dep')}
    for t in a['types']:
        for m in t['methods']:
            for p in m['parameters']:
                key=m['originalToken'],p['name']
                if key not in defaults:continue
                row=defaults[key]
                if p['flags']!=0x1010:raise ValueError('Original default flags differ')
                if key in missing:
                    if p['hasConstant']or(row['dataIndex']!=-1 if key[1]=='dep'else row['rawBytes']!='08' or row['value']!=4):raise ValueError('Exact missing DummyDLL Constant repair differs')
                    p['hasConstant']=True;p['constant']=row['value']
                elif not p['hasConstant']or p['constant']!=row['value']:raise ValueError('Existing original Constant differs')
    calli=[]
    for token,p in old.items():
        q=new[token]
        for category,key in [('methods','signature'),('fields','name'),('properties','name'),('events','name')]:
            x={v['originalToken']:v[key]for v in p[category]}
            if len(x)!=len(p[category])or len(q[category])!=len(p[category])or any(x.get(v['originalToken'])!=v[key]for v in q[category]):raise ValueError('Per-declaration Token owner/signature association differs')
            for r in [p,q]:r[category].sort(key=lambda v:v[key])
        for m in q['methods']:
            sites=m.pop('callSites');prior=next(x for x in p['methods']if x['originalToken']==m['originalToken']);prior.pop('callSites')
            if sites:
                target={'0x06001A2C':'0x020003DE','0x06001A33':'0x020003E0'}.get(m['originalToken'])
                if not target:raise ValueError('Unexpected unmanaged callsite owner')
                invoke=next(x for x in old[target]['methods']if '::Invoke('in x['signature'])
                expected=[x['type']+(modifier if i<(1 if target=='0x020003DE'else 2)else '')for i,x in enumerate(invoke['parameters'])]
                if len(sites)!=1 or sites[0]['convention']!=1 or sites[0]['hasThis']or sites[0]['parameters']!=expected or sites[0]['result']!=('System.Void'if target=='0x020003DE'else 'System.Int32'):raise ValueError('Exact original-delegate-derived Cdecl ABI differs')
                calli.append({'originalMethodToken':m['originalToken'],**sites[0]})
        if shape(p)!=shape(q):
            out=ROOT/'out/renderstack-bounding-burst/final';out.mkdir(parents=True,exist_ok=True)
            (out/'difference.json').write_text(json.dumps([p,q],indent=2)+'\n',encoding='utf-8',newline='\n')
            raise ValueError('Strict original/source declaration differs: '+p['name'])
    if len(calli)!=2 or len(repairs)!=12:raise ValueError('Exact runtime/compiler-name/Cdecl inventory differs')
    return {'types':9,'methods':42,'fields':29,'runtimeDeclarationsUnpromoted':8,'compilerOwnedRuntimeRepresentations':runtime,'exactUnnamedParameterAliases':repairs,'missingConstantRowsRepaired':[defaults[k]for k in sorted(missing)],'cdeclCallSites':calli,'bindings':bindings}


def source_guard(native,text):
    bodies=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text());records=[]
    for low,expected in BODIES.items():
        token=0x06000000|low;begin,start,end=member_body(text,token);lines=text[start+1:end-1].strip().splitlines()
        if [s.strip()for s in lines[:2]]!=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.','// Evidence: '+PROOF+'.']or normalized('\n'.join(lines[2:]))!=normalized(expected):raise ValueError('Exact reviewed cache body/provenance differs')
        m=next(m for t in native['declarations']for m in t['methods']if m['token']==token)
        entries={int(b['ownerEntryVA'],16)-0x180000000 for b in bodies if any(x['methodDefinitionIndex']==m['methodIndex']for x in b['mappings'])}
        rva=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[begin:start])
        if not rva or int(rva[1],16)not in entries:raise ValueError('Source Address does not bind exact original module entry')
        records.append({'originalToken':f'0x{token:08X}','sourceAddressRva':rva[1],'registeredEntryRvas':[f'0x{v:X}'for v in sorted(entries)]})
    if {int(s,16)&0xffffff for s in re.findall(r'UNRECOVERED IL2CPP BODY dummyToken=(0x[0-9a-fA-F]+)',text)}!=UNKNOWN:raise ValueError('Exact two erased-body markers differ')
    for name in ['WriteAll_00001A0C','Query_00001A0D']:
        if 'typeof('+name+'_0024PostfixBurstDelegate)'not in text or 'typeof(RenderStackStructure_002ECore_002ECollections_002E'+name in text:raise ValueError('Exact original nested MonoPInvokeCallback target repair differs')
    return records


def guard_apis(native,path):
    raw=Path(path).read_bytes();record=identity(Path(path))
    if hashlib.sha256(raw).hexdigest()!=record['sha256']:raise ValueError('API output changed at consumption')
    report=json.loads(raw.decode('utf-8-sig'));rows=report['apis'];bindings=[]
    if report['status']!='passed'or report['requiredApisDerivedFromActualGameIL']is not True or len(rows)!=2:raise ValueError('New actual SDK API inventory differs')
    expected={('Unity.Burst.dll',0x06000024),('Unity.Burst.dll',0x060000DC)}
    if {(r['image'],int(r['originalToken'],16))for r in rows}!=expected:raise ValueError('Exact original SDK method identity differs')
    for r in rows:
        api=next(a for a in native['dependencies']['apis']if(a['image'],a['token'])==(r['image'],int(r['originalToken'],16)))
        params=[{'name':p['name'],'type':type_name(p['typeContract']),'flags':int(p['typeContract']['attrs'],16)}for p in api['parameters']]
        shape_gp=lambda gs:[{'name':g['name'],'flags':g['flags'],'constraints':[type_name(c)for c in g['constraints']]}for g in gs]
        signature=type_name(api['returnTypeContract'])+' '+api['declaringTypeName']+'::'+api['name']+'('+','.join(p['type']for p in params)+')'
        if r['originalSignature']!=signature or r['parameters']!=params or r['owner']!=api['declaringTypeName']or r['flags']!=api['flags']or r['implementationFlags']!=api['iflags']or r['hasThis']!=(not bool(api['flags']&0x10))or r['returnType']!=type_name(api['returnTypeContract'])or r['genericParameters']!=shape_gp(api['genericParameters'])or r['declaringTypeFlags']!=api['declaringTypeFlags']or r['declaringTypeGenericParameters']!=shape_gp(api['declaringTypeGenericParameters']):raise ValueError('Independent original SDK/native API declaration differs')
        if r['fixtureGenericParameters']!=r['genericParameters']or r['fixtureDeclaringTypeGenericParameters']!=r['declaringTypeGenericParameters']:raise ValueError('Compiled external fixture generic constraint shape differs')
        if {s['originalSourceMethodToken']for s in r['sourceCalls']}!={'0x06001A2A','0x06001A31'}or len(r['sourceCalls'])!=2 or any('::GetFunctionPointerDiscard('not in s['sourceMethod']or api['name']not in s['call']for s in r['sourceCalls']):raise ValueError('Actual selected SDK caller association differs')
        bindings.append({'originalToken':r['originalToken'],'image':r['image'],'methodIndex':api['methodIndex'],'signature':signature,'sourceCalls':r['sourceCalls'],'genericParameters':r['genericParameters'],'declaringTypeGenericParameters':r['declaringTypeGenericParameters']})
    return {'status':'passed','requiredApis':2,'bindings':bindings,'requiredApiEvidence':record,'scope':'Every newly required Burst compiler/value reference in the four actual resolver bodies binds original SDK and native signatures/flags/constraints; compiled boundary generic constraints are exact. External compiler execution/implementation equivalence unclaimed.'}


def guard_typed(native):
    from inspect_renderstack_bounding_burst import typed_burst_bindings
    current=typed_burst_bindings(native)
    if current!=native['typedBurstBindings']:raise ValueError('Typed Burst metadata/registration identities differ')
    layout=next(l for l in native['dependencies']['layouts']if l['name']=='Unity.Burst.FunctionPointer`1')
    if layout['instanceSize']!=0 or len(layout['fields'])!=1 or layout['fields'][0]['name']!='_ptr'or type_name(layout['fields'][0]['typeContract'])!='System.IntPtr':raise ValueError('Original unconcretized FunctionPointer definition differs')
    return current


def fixture_constraint_guard(native):
    value=next(a for a in native['dependencies']['apis']if a['declaringTypeName']=='Unity.Burst.FunctionPointer`1'and a['name']=='get_Value')
    compiler=next(a for a in native['dependencies']['apis']if a['declaringTypeName']=='Unity.Burst.BurstCompiler'and a['name']=='CompileFunctionPointer')
    if value['declaringTypeGenericParameters'][0]['flags']!=0 or compiler['genericParameters'][0]['flags']!=4:raise ValueError('Original independent SDK generic constraint distinction differs')
    result=[]
    for name in ['tools/verify-renderstack-bounding-search/Fixtures.cs','tools/verify-renderstack-search-storage/SearchBoundaryFixtures.cs','tools/verify-renderstack-frustum-search/SearchBoundaryFixtures.cs','tools/verify-renderstack-spatial-data-integration/Prepare.py']:
        path=ROOT/name;text=path.read_text()
        if not re.search(r'public readonly struct FunctionPointer<T>\s*\{',text)or not re.search(r'CompileFunctionPointer<T>\([^)]*\)\s*where T\s*:\s*class',text):raise ValueError('Exact shared external fixture type/method constraint repair differs')
        result.append({'source':identity(path),'originalFunctionPointerTypeParameterFlags':0,'compiledCompilerMethodParameterFlags':4,'scope':'Fixture-only repair: remove extra type constraint, retain original compiler method class constraint. Original SDK/native/Cecil API gate independently establishes the distinction.'})
    return result


def permanent_inputs():
    project=ROOT/PROJECT;folder=project.parent
    paths=[Path(__file__),project,ROOT/'Directory.Build.props',ROOT/'src/RenderStack/.type-reference-map.json',ROOT/'evidence/registration-feasibility.json',ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',
        ROOT/'tools/inspect_renderstack_bounding_burst.py',ROOT/'tools/inspect_renderstack_bounding_burst_guards.py',ROOT/'tools/inspect_renderstack_bounding_burst_api.ps1',ROOT/'tools/recover_renderstack_bounding_burst.py']
    paths += [(folder/c.attrib['Include']).resolve()for c in ET.parse(project).getroot().iter('Compile')]
    paths += [Path(m.__file__)for m in list(sys.modules.values())if getattr(m,'__file__',None)and Path(m.__file__).suffix=='.py'and Path(m.__file__).resolve().is_relative_to(ROOT/'tools')]
    paths += [GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll']
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        paths += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    paths += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll')for name in ['UnityEngine.MathematicsModule','Unity.Burst']]
    paths += [ROOT/'out/animation-reference-inputs/reference-provenance.json',ROOT/'tools/verify-renderstack-search-storage/SearchBoundaryFixtures.cs',ROOT/'tools/verify-renderstack-frustum-search/SearchBoundaryFixtures.cs',ROOT/'tools/verify-renderstack-spatial-data-integration/Prepare.py']
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    paths += [header,header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h',header.parent/'vm-utils/BlobReader.cpp',header.parent/'vm-utils/BlobReader.h',header.parent/'utils/MemoryRead.cpp',header.parent/'utils/MemoryRead.h']
    return list(dict.fromkeys(p.resolve()for p in paths))


def guards(original,recovered,native,text,api_path):
    from inspect_renderstack_bounding_burst_guards import guard_raw_ranges,guard_source_offsets
    checks=[];unchanged=json.dumps([original,recovered],sort_keys=True)
    def reject(label,work):
        try:work()
        except(ValueError,KeyError,IndexError,TypeError):checks.append({'name':label,'status':'passed'});return
        raise ValueError('Negative control accepted: '+label)
    def typ(r,token):return next(t for t in r['types']if t['originalToken']==token)
    def method(r,token):return next(m for t in r['types']for m in t['methods']if m['originalToken']==token)
    def mutation(label,side,change):
        a,b,n=copy.deepcopy(original),copy.deepcopy(recovered),copy.deepcopy(native);change({'original':a,'source':b,'native':n}[side]);reject(label,lambda:compare_contracts(a,b,n))
    compare_contracts(original,recovered,native)
    mutation('source dispatcher BeforeFieldInit flag','source',lambda r:typ(r,'0x020003DF').__setitem__('flags',typ(r,'0x020003DF')['flags']&~0x100000))
    mutation('source field token association','source',lambda r:typ(r,'0x020003DF')['fields'][0].__setitem__('originalToken','0x0400194F'))
    mutation('source method token association','source',lambda r:method(r,'0x06001A2A').__setitem__('originalToken','0x06001A2B'))
    mutation('source property token association','source',lambda r:typ(r,'0x020003D9')['properties'][0].__setitem__('originalToken','0x17000955'))
    mutation('source method flags','source',lambda r:method(r,'0x06001A2A').__setitem__('flags',0))
    mutation('source method iflags','source',lambda r:method(r,'0x06001A2A').__setitem__('implementationFlags',1))
    mutation('source return attributes','source',lambda r:method(r,'0x06001A2A').__setitem__('returnAttributes',['invented']))
    mutation('source BurstDiscard attribute','source',lambda r:method(r,'0x06001A2A').__setitem__('attributes',[]))
    mutation('source original callback target','source',lambda r:method(r,'0x06001A1C')['attributes'].__setitem__(0,'invented'))
    mutation('original readonly contract','original',lambda r:method(r,'0x06001A27')['parameters'][0].__setitem__('attributes',[]))
    mutation('source readonly modreq','source',lambda r:next(m for m in typ(r,'0x020003DE')['methods']if '::Invoke('in m['signature'])['parameters'][0].__setitem__('type','System.IntPtr'))
    mutation('original method annotation swap','original',lambda r:method(r,'0x06001A2A').__setitem__('originalToken','0x06001A2B'))
    mutation('original source optional flags','source',lambda r:method(r,'0x06001A0E')['parameters'][2].__setitem__('flags',0x10))
    for token in ['0x06001A2C','0x06001A33']:
        mutation('Cdecl argument type '+token,'source',lambda r,t=token:method(r,t)['callSites'][0]['parameters'].__setitem__(0,'System.IntPtr'))
        mutation('Cdecl argument arity '+token,'source',lambda r,t=token:method(r,t)['callSites'][0]['parameters'].pop())
        mutation('Cdecl convention '+token,'source',lambda r,t=token:method(r,t)['callSites'][0].__setitem__('convention',0))
    for label,old,new in [('fresh typed delegate','new WriteAll_00001A0C_0024PostfixBurstDelegate(WriteAll)','(WriteAll_00001A0C_0024PostfixBurstDelegate)WriteAll'),('local initial zero','IntPtr pointer = IntPtr.Zero;','IntPtr pointer = new IntPtr(1);'),('ref cache reread','P_0 = Pointer;','P_0 = IntPtr.Zero;'),('source native RVA','RVA = "0x4A8B220"','RVA = "0x1"'),('erased marker','dummyToken=0x06001A1E','dummyToken=0x06000000')]:
        changed=text.replace(old,new,1)
        if changed==text:raise ValueError('Negative source mutation missed '+label)
        reject(label,lambda:source_guard(native,changed))
    n=copy.deepcopy(native);next(u for u in n['metadataUsageSlots']if u['va']=='0x187323B20')['index']+=1;reject('typed original target changed',lambda:guard_typed(n))
    n=copy.deepcopy(native);next(u for u in n['metadataUsageSlots']if u['va']=='0x187323B30')['methodArguments'][0]['typeDefinitionIndex']+=1;reject('typed compiler delegate changed',lambda:guard_typed(n))
    n=copy.deepcopy(native);n['nativeContainers'][0]['unwindBytesHex']='00';reject('raw original unwind changed',lambda:guard_raw_ranges(n))
    n=copy.deepcopy(native);n['internalCallBindings']['keys'][0]['canonicalOriginalApi']['method']='invented';reject('native scheduling API identity changed',lambda:guard_raw_ranges(n))
    api=json.loads(api_path.read_text());out=api_path.parent/'negative-api.json'
    for label,change in [('API flags',lambda r:r['apis'][0].__setitem__('flags',0)),('API fixture generic constraints',lambda r:r['apis'][0].__setitem__('fixtureGenericParameters',[])),('API fixture type constraint',lambda r:next(a for a in r['apis']if a['owner']=='Unity.Burst.FunctionPointer`1')['fixtureDeclaringTypeGenericParameters'][0].__setitem__('flags',4)),('API caller association',lambda r:r['apis'][0]['sourceCalls'][0].__setitem__('originalSourceMethodToken','0x06000000'))]:
        r=copy.deepcopy(api);change(r);out.write_text(json.dumps(r),encoding='utf-8',newline='\n');reject(label,lambda:guard_apis(native,out))
    compare_contracts(original,recovered,native)
    if json.dumps([original,recovered],sort_keys=True)!=unchanged:raise ValueError('Raw contracts mutated by comparison')
    return checks


def recheck(records):
    for row in records:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Consumed proof input changed: '+row['path'])


def main():
    from inspect_renderstack_bounding_burst_guards import guard_raw_ranges,guard_source_offsets
    out=ROOT/'out/renderstack-bounding-burst/final';out.mkdir(parents=True,exist_ok=True)
    before=[identity(p)for p in permanent_inputs()]
    native=collect();native_id=identity(ROOT/NATIVE)
    if native['summary']!={'types':9,'methods':42,'fields':29,'genericMappings':0,'nativeEntryBodies':42,'nativeFragmentRanges':44}:raise ValueError('Complete original/native context inventory differs')
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]+native['dependencies']['decoderInputs']+[native['internalCallBindings']['completeWrapperDecoder'],native['classInitializationRuntimeBoundary']['decoderHelper']]
    recheck(before+generated+[native_id]);bodies,ranges,raw_evidence=guard_raw_ranges(native);typed=guard_typed(native)
    text=(ROOT/'src/RenderStack'/SOURCE).read_text();source_addresses=source_guard(native,text);offsets=guard_source_offsets(native,ROOT/'src/RenderStack'/SOURCE);fixture_repairs=fixture_constraint_guard(native)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',config,'--verbosity','quiet'],log)
        match=re.search(r'^RENDERSTACK_BOUNDING_SEARCH_MANAGED_OK checks=(\d+)$',output,re.M)
        if not match or int(match[1])!=7013:raise ValueError('Maintained actual-source marker/count differs')
        dll=ROOT/('out/managed/VerifyRenderStackBoundingSearch/'+config+'/net9.0/GameAssembly.RenderStackBoundingSearch.Verification.dll');record=identity(dll);generated.append(record)
        runs.append({'configuration':config,'status':'passed','checks':7013,'newCacheAssertions':60,'log':identity(log),'verifierAssembly':record})
    original,recovered=read_contracts(out);contract=compare_contracts(original,recovered,native)
    api_script=ROOT/'tools/inspect_renderstack_bounding_burst_api.ps1';assembly=ROOT/'out/managed/VerifyRenderStackBoundingSearch/Release/net9.0/GameAssembly.RenderStackBoundingSearch.Verification.dll'
    api_inputs=[identity(api_script),identity(assembly)]
    api_path=out/'required-apis.json'
    run(['pwsh','-NoProfile','-File',str(api_script),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),'-AssemblyPath',str(assembly),'-OriginalDirectory',str(GAME/'IL2CPP Dump/DummyDll'),'-OutputPath',str(api_path)],out/'api-reader.log')
    api_inputs.append(identity(api_path));apis=guard_apis(native,api_path);generated+=CONTRACT_INPUTS+api_inputs
    negative=guards(original,recovered,native,text,api_path)
    bindings={b['originalToken']:b for b in contract['bindings']};methods=[]
    for t in native['declarations']:
        for m in t['methods']:
            low=m['token']&0xffffff
            if low not in BODIES:continue
            regions=[{k:b[k]for k in ['va','ownerEntryVA','rva','fileOffset','endExclusive','sha256']}for b in bodies if any(x['methodDefinitionIndex']==m['methodIndex']for x in b['mappings'])]
            methods.append({**bindings[f"0x{m['token']:08X}"],'sourceFile':SOURCE,'method':m['name'],'nativeRvas':sorted({f"0x{int(b['ownerEntryVA'],16)-0x180000000:X}"for b in regions}),'nativeBodies':regions,'body':BODIES[low],'sourceBodyNormalizedSha256':hashlib.sha256(normalized(BODIES[low]).encode()).hexdigest(),'status':'managed-verified'})
    if len(methods)!=4:raise ValueError('Exact four new promotion inventory differs')
    recheck(before+generated+[native_id])
    if guard_raw_ranges(native)[1]!=ranges or guard_typed(native)!=typed or guard_apis(native,api_path)!=apis:raise ValueError('Final raw/typed/API replay differs')
    loaded=[Path(m.__file__).resolve()for m in list(sys.modules.values())if getattr(m,'__file__',None)and Path(m.__file__).suffix=='.py'and Path(m.__file__).resolve().is_relative_to(ROOT/'tools')]
    if set(loaded)-{Path(r['path']).resolve()for r in before}:raise ValueError('Unsnapshotted imported proof dependency')
    recheck(before+generated+[native_id])
    source_input=next(r for r in before if Path(r['path']).resolve()==(ROOT/'src/RenderStack'/SOURCE).resolve())
    tool_input=next(r for r in before if Path(r['path']).resolve()==Path(__file__).resolve())
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_id,'proofTool':tool_input,
        'scope':'Four new bounding-search Burst pointer-cache resolvers. All prior body ownership retained, two erased intrinsics and eight runtime delegate declarations unpromoted; no whole-type or whole-assembly completion claim.',
        'methods':methods,'reviewedTypes':[],'sourceFiles':[{'sourceFile':SOURCE,'sha256':source_input['sha256']}],
        'counts':{'newMethods':4,'originalDeclarationTypes':9,'originalDeclarationMethods':42,'originalFields':29,'remainingUnknownBodies':2,'runtimeDelegateDeclarationsUnpromoted':8,'completeTypes':0},
        'contractComparison':{'status':'passed',**contract,'sourceAddressBindings':source_addresses,'sourceFieldOffsetBindings':offsets,'requiredNewBurstApis':apis,'negativeGuardChecks':negative,'retainedContracts':identity(out/'selected-contracts.json'),
            'sharedFixtureConstraintRepairs':fixture_repairs,'exactSourceRepairs':['Two cache helper unsafe modifiers supply legal C# context for delegates with pointer arguments; CLI signatures/flags unchanged.','Two preexisting escaped external MonoPInvokeCallback typeof aliases are repaired to the independently original-bound actual nested delegates; all callback attribute semantics then compare exactly.']},
        'managedVerification':{'project':PROJECT,'runs':runs,'scope':'Unchanged actual FastBoundingSearch source, maintained explicit storage/math/jobs/Burst compiler boundaries; sixty new cache/order/failure/reentrancy assertions within the existing verifier. Zero pointer invokes actual fallback; nonzero cache values tested only by getters, never executed.'},
        'verificationInputs':before,'generatedInputsRechecked':generated,'currentRawRangesChecked':ranges+typed['rawRangesChecked'],'rawRangeEvidence':raw_evidence,'typedBurstBindings':typed,
        'inputConsistency':'Permanent source/project/fixtures/new check file/writer/collector/import closure/SDK/PE/metadata/registration/original DLLs/Cecil/Iced/template/Prepare/raw and derived annotations captured before collection; generated readers/reports/DLL/contracts/API JSON captured at consumption. Rechecked after all final replay/import checks immediately before report construction.',
        'reviewDecisions':['Zero cache creates a fresh typed static delegate targeting original WriteAll/Query entry, not the managed fallback. CompileFunctionPointer return overwrites cache after compiler callback, and cache is reread into ref result. A zero return retries next time; nonzero cache skips compilation.','Compiler exceptions occur before helper ref-result writes and cache assignment; reentrant compiler mutations already made remain visible. Outer successful publication replaces inner reentrant cache publication. No locking is invented.','GetFunctionPointer initializes an IntPtr local to zero, passes its address through the discard helper, then returns that local. Existing Invoke methods retain enabled-and-nonzero Cdecl dispatch gates and actual managed fallback.','Exactly typed MethodSpecs/MethodInfo and instantiation pointers are bound separately from the registered fully shared compiler implementation. No nonexistent per-delegate code registration is inferred.','Two delegate Invoke/BeginInvoke readonly modifiers and compiler EndInvoke readonly-input repetition are precise documented runtime-only representations; all original flags/readonly attributes remain required. No APM behavior is claimed.'],
        'limitations':['Original client/native/Unity/Burst/GPU code is never loaded or executed. Host callbacks model external compiler return/failure/reentrant side effects, not its implementation.','Nonzero pointers are never invoked; external compiler initialization/optimization, native AOT/Burst execution, invalid-pointer behavior and unsupported concurrent mutation remain unclaimed.','QueryAvx2 and WideAxis.Inside are erased/intrinsic stubs and remain explicitly unknown. Eight runtime delegate declarations are unpromoted; no complete enclosing type claim.','FunctionPointer<T> unbound generic definition has original size record zero; retained field/type bytes are not treated as a concrete boxed layout. Observed caller returns/publishes one pointer word; no fabricated runtime generic layout claim.','Strict selected declarations retain raw original/native/source signatures and exact aliases. Compiler runtime delegate APM representation is documented separately rather than normalized into a claimed equivalent API.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':'passed','methods':4,'completeTypes':0,'checksPerConfiguration':7013,'newCacheAssertions':60,'negativeGuards':len(negative),'rawRanges':ranges+typed['rawRangesChecked'],'output':PROOF}))


if __name__=='__main__':main()
