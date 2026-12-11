"""Static recovery data and helpers for RenderStack bounding burst."""
"""Strict native/source/managed proof for the retained frustum fallback closure."""
import copy, hashlib, json, re, struct
from pathlib import Path
from inspect_buffers_recovery import identity
from recover_renderstack_bounding_burst import BODIES, SOURCE, NATIVE, PROOF
UNKNOWN={0x1A1E,0x1A23}
from inspect_renderstack_camera_resources_recovery import shape
from inspect_renderstack_camera_renderer_recovery import type_name as base_type_name
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PREFIX='RenderStackStructure.Core.Collections.FastBoundingSearch'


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


def recheck(records):
    for row in records:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Consumed proof input changed: '+row['path'])
