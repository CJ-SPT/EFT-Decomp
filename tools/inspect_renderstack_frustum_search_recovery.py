"""Static recovery data and helpers for RenderStack frustum search."""
import copy, hashlib, json, re, struct
from pathlib import Path
from inspect_renderstack_frustum_search_source import BODIES, UNKNOWN, SOURCE, NATIVE, PROOF
from inspect_renderstack_camera_resources_recovery import shape
from inspect_renderstack_camera_renderer_recovery import type_name as base_type_name
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PREFIX='RenderStackStructure.Core.Collections.FastFrustumSearch'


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
