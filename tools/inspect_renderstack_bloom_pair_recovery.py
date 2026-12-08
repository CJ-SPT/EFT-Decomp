"""Bind original bloom-pair code/declarations to unchanged actual managed sources."""
import ast
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
import xml.etree.ElementTree as ET
from inspect_buffers_recovery import identity
from inspect_runtime_startup import StartupPE
from inspect_renderstack_registered_types import guard_registered_types
from inspect_renderstack_bloom_pair import collect,validate_fragments,bind_icall_caches,CANONICAL_ICALLS
from inspect_renderstack_bloom_pair_contracts import read_contracts,compare_contracts,negative_guards as declaration_guards,SOURCE_BY_TOKEN,FIELD_ALIASES
from inspect_renderstack_bloom_pair_apis import collect_required_apis,check_apis
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_bloom_pair import SOURCES,ENUMS,BODIES,INITIALIZERS,FIELD_INITIALIZERS,NATIVE,PROOF
from recover_renderstack_volumes import member_body,normalized

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
FOLDER=ROOT/'tools/verify-renderstack-bloom-pair'
PROJECT=FOLDER/'VerifyRenderStackBloomPair.csproj'
ASSEMBLY=ROOT/'out/managed/VerifyRenderStackBloomPair/Release/net9.0/GameAssembly.RenderStackBloomPair.Verification.dll'
LEAF=ROOT/'evidence/renderstack-leaf-accessors-recovery.json'


def run(command,log):
    result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=240)
    log.write_text(result.stdout+result.stderr,encoding='utf-8',newline='\n')
    if result.returncode:raise ValueError('Managed verification failed: '+str(log)+'\n'+result.stdout+result.stderr)
    if re.search(r'\bwarning [A-Z]+\d+:',result.stdout+result.stderr):raise ValueError('Unexpected managed compilation warning')
    return result.stdout


def check_identities(rows):
    for row in rows:
        current=identity(Path(row['path']))
        if current['sha256']!=row['sha256']or current['bytes']!=row.get('bytes',current['bytes']):raise ValueError('Proof input changed: '+row['path'])


def consume(row):
    path=Path(row['path']);raw=path.read_bytes()
    if hashlib.sha256(raw).hexdigest()!=row['sha256']:raise ValueError('Retained report changed before consumption: '+str(path))
    return json.loads(raw.decode('utf-8-sig'))


def source_links(project=None):
    project=ET.parse(PROJECT).getroot()if project is None else project
    expected=set(SOURCES.values())|set(ENUMS)|{
        'RenderStackStructure/Core/ImageEffectContext.cs','RenderStackStructure/Core/VolumeValue.cs',
        'RenderStackStructure/Data/ImageEffectProfile.cs','RenderStackStructure/Data/ImageEffectProfileBase.cs',
        'RenderStackStructure/Core/RenderResult.cs','RenderStackStructure/Core/IImageEffect.cs',
        'RenderStackStructure/Utils/TargetPool.cs','RenderStackStructure/Utils/RenderStackUtils.cs',
    }
    records=[]
    for row in project.iter('Compile'):
        path=(FOLDER/row.attrib['Include']).resolve()
        try:relative=path.relative_to(ROOT/'src/RenderStack').as_posix()
        except ValueError:continue
        if row.attrib.get('Link')!='Recovered/'+relative:raise ValueError('Actual game source link identity differs')
        records.append(relative)
    if len(records)!=15 or len(set(records))!=15 or set(records)!=expected:raise ValueError('Exact15 unchanged actual game source links differ')
    return {'status':'passed','actualSourceFiles':sorted(records),'scope':'Exact original source paths link unchanged; only external engine/FeatureContext fixtures are compiled separately.'}


def validate_source(texts,native,leaves):
    methods={m['token']:m for t in native['declarations']for m in t['methods']}
    selected_leaves={int(m['originalToken'],16):m for m in leaves['methods']if int(m['originalToken'],16)in methods}
    expected={0x06000000|low for low in BODIES}|{0x06000000|low for low in INITIALIZERS}
    if len(selected_leaves)!=28 or expected&set(selected_leaves)or expected|set(selected_leaves)!=set(methods):raise ValueError('Exact17new/28retained method inventory differs')
    for t in native['declarations']:
        text=texts[SOURCE_BY_TOKEN[t['token']]]
        for m in t['methods']:
            token=m['token'];entries={int(b['ownerEntryVA'],16)-0x180000000 for b in native['nativeBodies']if m['methodIndex']in b['methodIndices']}
            low=token&0xFFFFFF
            if low in INITIALIZERS:
                markers=re.findall(r'// Original initializer token=0x'+format(token,'08X')+r' nativeRVA=(0x[0-9A-Fa-f]+); field initializers preserve BeforeFieldInit\.',text)
                if len(markers)!=1 or int(markers[0],16)not in entries:raise ValueError('Original implicit initializer token/RVA differs')
                _,values,_=INITIALIZERS[low]
                for field,expression in values.items():
                    if normalized('private static readonly int '+field+' = '+expression+';')not in normalized(text):raise ValueError('Original ID initializer expression differs')
                continue
            attribute,start,end=member_body(text,token);rvas=re.findall(r'\bRVA = "(0x[0-9A-Fa-f]+)"',text[attribute:start])
            if len(rvas)!=1 or int(rvas[0],16)not in entries:raise ValueError('Source Address RVA/native registration differs')
            lines=text[start+1:end-1].strip().splitlines()
            if low in BODIES:
                expected_comments=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.','// Evidence: '+PROOF+'.']
                if [line.strip()for line in lines[:2]]!=expected_comments or normalized('\n'.join(lines[2:]))!=normalized(BODIES[low][1]):raise ValueError('Native-backed body/provenance differs')
            else:
                row=selected_leaves[token]
                if '// Evidence: evidence/renderstack-leaf-accessors-recovery.json.'not in '\n'.join(lines[:2])or normalized('\n'.join(lines[2:]))!=normalized(row['statement']):raise ValueError('Retained prior leaf changed')
    for name,fields in FIELD_INITIALIZERS.items():
        text=texts[SOURCES[name]]
        for field,expression in fields.items():
            pattern=r'\b(?:private|public) (?:readonly )?(?:[\w<>\[\]]+) '+re.escape(field)+r'\s*=\s*([^;]+);';matches=re.findall(pattern,text)
            if len(matches)!=1 or normalized(matches[0])!=normalized(expression):raise ValueError('Original instance field initializer differs')
    for source in sorted(set(SOURCE_BY_TOKEN.values())):
        expected={f"0x{f['token']:08X}":FIELD_ALIASES.get(f['token'],(f['name'],f['name']))[1]for t in native['declarations']if SOURCE_BY_TOKEN[t['token']]==source for f in t['fields']if f['name']!='value__'}
        text=re.sub(r'(?m)^\s*//[^\n]*(?:\n|$)','',texts[source])
        actual=source_fields(text)
        enum_fields={f'0x{int(token,16):08X}':name for token,name in re.findall(r'\[Token\(Token = "(0x[0-9A-Fa-f]+)"\)\]\s*(\w+)\s*(?:=\s*-?(?:0x[0-9A-Fa-f]+|\d+)\s*)?,',text)}
        actual.update(enum_fields)
        if actual!=expected:raise ValueError('Original field Token/source identifier association differs')
    for t in native['declarations']:
        text=texts[SOURCE_BY_TOKEN[t['token']]]
        for f in t['fields']:
            attrs=int(f['typeContract']['attrs'],16)
            if f['name']=='value__'or attrs&0x40:continue
            match=re.search(r'\[Token\(Token = "0x'+format(f['token'],'X')+r'"\)\]\s*\[FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)\]',text)
            adjustment=16 if t['name']=='BloomSettings'and not attrs&0x10 else 0
            if not match or int(match[1],16)!=f['nativeOffset']-adjustment:raise ValueError('Native field offset/source declaration differs')
    if any('UNRECOVERED IL2CPP BODY'in text for text in texts.values()):raise ValueError('Selected concrete body remains unknown')
    return selected_leaves


def check_native(native):
    pe=StartupPE(Path(native['binary']['path']));binary=pe.data;metadata=Path(native['metadata']['path']).read_bytes();count=0
    if pe.base!=0x180000000:raise ValueError('Frozen PE base differs from retained source/native RVA convention')
    if hashlib.sha256(binary).hexdigest()!=native['binary']['sha256']or hashlib.sha256(metadata).hexdigest()!=native['metadata']['sha256']:raise ValueError('Original PE/metadata identity differs')
    def check(row,data=binary,offset='fileOffset',key='bytesHex',sha='sha256'):
        nonlocal count
        raw=bytes.fromhex(row[key]);position=row[offset]
        if data[position:position+len(raw)]!=raw or(sha in row and hashlib.sha256(raw).hexdigest()!=row[sha]):raise ValueError('Original retained raw bytes/hash differ')
        if offset=='fileOffset'and'va'in row and pe.offset(int(row['va'],16),len(raw))!=position:raise ValueError('Native VA/file mapping differs')
        if offset=='fileOffset'and'endExclusive'in row and int(row['endExclusive'],16)-int(row['va'],16)!=len(raw):raise ValueError('Native range extent differs')
        count+=1
    retained={k:consume(native[k])for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']}
    bodies=retained['retainedNativeAnalysis'];support=retained['retainedSupportAnalysis'];icalls=native['internalCallBindings']
    validate_fragments(bodies,{int(r['targetVA'],16)for r in native['externalTailTransfers']});validate_fragments(support)
    for row in bodies+support+[native['noNormalReturnHelper']]+icalls['nativeWrapperRegions']+icalls['keys']+native['selectedDataConstants']:check(row)
    for row in native['nativeContainers']:
        if'unwindBytesHex'in row:check(row,offset='unwindFileOffset',key='unwindBytesHex',sha='unused')
    for t in native['declarations']:
        row=t['fieldOffsetTableEvidence'];check(row);check(row,offset='registrationPointerFileOffset',key='registrationPointerBytesHex',sha='unused')
        if list(struct.unpack('<'+'i'*len(t['fields']),bytes.fromhex(row['bytesHex'])))!=[f['nativeOffset']for f in t['fields']]:raise ValueError('Original field offset table association differs')
        for f in t['fields']:
            if'default'in f:check(f['default'],metadata,offset='metadataFileOffset',key='rawBytes',sha='unused')
    for enum in native['engineEnumLiterals']:
        for value in enum['values']:check(value,metadata,offset='metadataFileOffset',key='rawBytes',sha='unused')
    for api in native['externalApiContracts']:
        for key in ['declaringTypeRecord','metadataMethodRecord']:check(api[key],metadata,offset='metadataFileOffset')
        check(api,offset='pointerFileOffset',key='pointerBytesHex',sha='unused')
        if pe.q(api['pointerFileOffset'])!=int(api['nativeVA'],16):raise ValueError('Original external API module pointer differs')
    for row in native['externalApiParameterDefaultRows']:
        check(row['metadataRow'],metadata,offset='metadataFileOffset')
        if struct.unpack('<iii',bytes.fromhex(row['metadataRow']['bytesHex']))!=(row['parameterIndex'],row['typeIndex'],row['dataIndex']):raise ValueError('Original parameter-default semantic row/raw binding differs')
    mappings=[m for b in bodies for m in b['mappings']]+retained['retainedCallBindings']['direct']+retained['retainedCallBindings']['generic']
    for row in mappings:
        if pe.q(row['pointerFileOffset'])!=int(row.get('nativeVA',row.get('va')),16):raise ValueError('Original selected/called module slot differs')
        count+=1
        for prefix in ['methodSpec','genericMapping']:
            if prefix+'BytesHex'in row:check(row,offset=prefix+'FileOffset',key=prefix+'BytesHex',sha='unused')
    for usage in native['metadataUsageSlots']:
        if pe.q(pe.offset(int(usage['va'],16),8))!=int(usage['encoded'],16):raise ValueError('Original encoded metadata usage slot differs')
        count+=1
        if'bytesHex'in usage:check(usage,metadata,offset='metadataFileOffset',sha='unused')
    if native['inlineSwitchTables']:raise ValueError('Unexpected unbound Bloom pair jump table')
    if bind_icall_caches(bodies,icalls)!=native['internalCallCacheBindings']or len(icalls['keys'])!=7:raise ValueError('Original same-key/resolver/lazy-cache binding differs')
    for key in icalls['keys']:
        api=key['canonicalOriginalApi'];expected=CANONICAL_ICALLS[int(key['va'],16)]
        matches={(w['registeredEntryVA'],m['methodIndex'])for w in key['registeredWrapperMatches']for m in w['methods']if(m['declaringType'],m['method'])==expected}
        if(api['declaringType'],api['method'])!=expected or matches!={(key['canonicalWrapperEntryVA'],api['methodIndex'])}or pe.q(api['pointerFileOffset'])!=int(key['canonicalWrapperEntryVA'],16):raise ValueError('Original opaque key/exact registered wrapper API differs')
        count+=1
    enums={r['name']:{v['name']:v['value']for v in r['values']}for r in native['engineEnumLiterals']}
    for owner,field,value in [('UnityEngine.FilterMode','Bilinear',1),('UnityEngine.FilterMode','Point',0),('UnityEngine.RenderTextureFormat','ARGB32',0),('UnityEngine.RenderTextureFormat','ARGBHalf',2),('UnityEngine.RenderTextureReadWrite','Default',0),('UnityEngine.Rendering.RenderTextureSubElement','Default',3)]:
        if enums[owner][field]!=value:raise ValueError('Original engine enum constant differs')
    if native['genericContexts']or native['summary']!={'types':10,'methods':45,'fields':54,'genericMappings':0,'nativeEntryBodies':41,'nativeFragmentRanges':43}or native['parameterDefaults']or native['exceptionContracts']or retained['retainedExceptionAnalysis']:raise ValueError('Original native/declaration/EH/default inventory differs')
    dependency={}
    registered=guard_registered_types(native,pe=pe,metadata=metadata);count+=registered['checkedRawRanges'];dependency['registeredTypeBindings']=registered
    return bodies,count,dependency




def source_and_native_guards(native,texts,leaves,api_path):
    guards=[]
    def reject(label,work):
        try:work()
        except(ValueError,KeyError,IndexError,TypeError,StopIteration):guards.append({'name':label,'status':'passed'});return
        raise ValueError('Bloom pair negative accepted: '+label)
    for name,before,after in [('FastBloom','return RenderResult.Skip;','return RenderResult.Execute;'),('FastBloom','context.CommandBuffer.ReleaseTemporaryRT(current);',''),('FastBloom','widthModifier * BlurSize + i','widthModifier * BlurSize'),('Bloom','Bloom HDR mode is invalid','Invalid HDR'),('Bloom','int source = i == 0 ? bright : quarter;','int source = quarter;'),('Bloom','CommandBuffer commandBuffer = context.CommandBuffer;','CommandBuffer commandBuffer = null;'),('BloomSettings','Mathf.Max(0f, value.Intensity)','Mathf.Max(value.Intensity, 0f)')]:
        changed=dict(texts);p=SOURCES[name]
        if before not in changed[p]:raise ValueError('Source mutation fixture absent '+before)
        changed[p]=changed[p].replace(before,after);reject('source '+before,lambda:validate_source(changed,native,leaves))
    for token in [0x060003D2,0x060003C6]:
        changed=dict(texts);p=SOURCES['FastBloom'];a,b,_=member_body(changed[p],token);part=re.sub(r'\bRVA = "0x[0-9A-Fa-f]+"','RVA = "0x0"',changed[p][a:b],count=1);changed[p]=changed[p][:a]+part+changed[p][b:];reject('explicit RVA '+hex(token),lambda:validate_source(changed,native,leaves))
    for name,rva in [('FastBloom','0x4A24600'),('Bloom','0x4AA9EE0')]:
        changed=dict(texts);p=SOURCES[name];changed[p]=changed[p].replace('nativeRVA='+rva,'nativeRVA=0x0');reject('initializer RVA '+name,lambda:validate_source(changed,native,leaves))
    changed=dict(texts);p=SOURCES['FastBloom'];changed[p]=changed[p].replace('[Token(Token = "0x4000459")]','[Token(Token = "0x400045A")]');reject('source field annotation',lambda:validate_source(changed,native,leaves))
    for label,edit in [('ICALL cache',lambda n:n['internalCallCacheBindings'][0].__setitem__('matchedCacheVA','0x0')),('canonical API',lambda n:n['internalCallBindings']['keys'][0]['canonicalOriginalApi'].__setitem__('method','invented')),('API metadata raw',lambda n:n['externalApiContracts'][0]['metadataMethodRecord'].__setitem__('bytesHex','00'+n['externalApiContracts'][0]['metadataMethodRecord']['bytesHex'][2:])),('field offset table binding',lambda n:n['declarations'][0]['fields'][0].__setitem__('nativeOffset',99)),('detached field descriptor',lambda n:n['declarations'][0]['fields'][0]['typeContract'].update(index=0,kind='I8')),('detached API descriptor',lambda n:n['externalApiContracts'][0]['returnTypeContract'].update(index=0,kind='I8'))]:
        changed=copy.deepcopy(native);edit(changed);reject(label,lambda:check_native(changed))
    required=consume(identity(api_path))
    for label,edit in [('API caller token',lambda r:r['apis'][0]['requiredSourceCalls'][0].__setitem__('callerOriginalToken','0x06000000')),('API caller signature',lambda r:r['apis'][0]['requiredSourceCalls'][0].__setitem__('callerSignature','invented')),('API caller offset',lambda r:r['apis'][0]['requiredSourceCalls'][0].__setitem__('ilOffset',-1)),('API declaration flags',lambda r:r['apis'][0].__setitem__('flags',0)),('API parameter default',lambda r:next(a for a in r['apis']if a['parameters'])['parameters'][0].__setitem__('hasConstant',True))]:
        changed=copy.deepcopy(required);edit(changed);path=api_path.parent/('negative-'+label.replace(' ','-')+'.json');path.write_text(json.dumps(changed,indent=2)+'\n',encoding='utf-8',newline='\n');reject(label,lambda:check_apis(native,path))
    changed=identity(ASSEMBLY);changed['sha256']='0'*64;reject('consumed assembly identity',lambda:check_identities([changed]))
    project=ET.parse(PROJECT).getroot();group=next(g for g in project.findall('ItemGroup')if any('src/RenderStack/'in r.attrib.get('Include','')for r in g.findall('Compile')))
    row=next(r for r in group.findall('Compile')if r.attrib['Include'].endswith('/Bloom.cs'));group.remove(row);reject('omitted actual game source',lambda:source_links(project))
    project=ET.parse(PROJECT).getroot();row=next(r for r in project.iter('Compile')if r.attrib['Include'].endswith('/Bloom.cs'));row.attrib['Include']='../../out/adapted/Bloom.cs';reject('adapted game source path',lambda:source_links(project))
    project=ET.parse(PROJECT).getroot();row=next(r for r in project.iter('Compile')if r.attrib['Include'].endswith('/Bloom.cs'));row.attrib['Link']='Fixture/Bloom.cs';reject('game source link alias',lambda:source_links(project))
    return guards


def inputs():
    pending=[Path(__file__),FOLDER/'Prepare.py',ROOT/'tools/verify-renderstack-ultimate-bloom/Prepare.py',ROOT/'tools/verify-renderstack-tone-mapping/Prepare.py',ROOT/'tools/verify-renderstack-antialiasing-integration/Prepare.py'];readers=set()
    while pending:
        path=pending.pop().resolve()
        if path in readers:continue
        readers.add(path)
        for node in ast.walk(ast.parse(path.read_text(encoding='utf-8-sig'))):
            names=[node.module]if isinstance(node,ast.ImportFrom)else[n.name for n in node.names]if isinstance(node,ast.Import)else[]
            for name in names:
                target=ROOT/'tools'/((name or'').split('.')[0]+'.py')
                if target.is_file()and target.resolve()not in readers:pending.append(target)
    files=sorted(readers)+[PROJECT,ROOT/'Directory.Build.props',ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/inspect_renderstack_bloom_pair_apis.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'evidence/registration-feasibility.json',LEAF,GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',GAME/'IL2CPP Dump/DummyDll/mscorlib.dll',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll']
    files += [(FOLDER/r.attrib['Include']).resolve()for r in ET.parse(PROJECT).getroot().iter('Compile')]
    files += [ROOT/'tools/verify-renderstack-camera-resources'/name for name in ['Fixtures.cs','CameraFixtures.cs','RenderUtilsFixtures.cs']]
    files += [ROOT/'tools/verify-renderstack-tone-mapping/Extensions.cs']
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp')
    files += [header/p for p in ['il2cpp-blob.h','il2cpp-class-internals.h','il2cpp-metadata.h','vm/GlobalMetadata.cpp','vm-utils/BlobReader.cpp','utils/MemoryRead.cpp']]
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        files += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    files += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    return list(dict.fromkeys(p.resolve()for p in files))


def main():
    out=ROOT/'out/renderstack-bloom-pair/final';out.mkdir(parents=True,exist_ok=True)
    before=[identity(p)for p in inputs()];frozen={r['path']:r for r in before};leaf_id=frozen[str(LEAF)];leaves=consume(leaf_id);links=source_links()
    source_files=[{'sourceFile':p,'sha256':frozen[str(ROOT/'src/RenderStack'/p)]['sha256']}for p in sorted(set(SOURCE_BY_TOKEN.values()))]
    proof_tool=frozen[str(Path(__file__))]
    native=collect();native_id=identity(ROOT/NATIVE)
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]+[native['internalCallBindings']['completeWrapperDecoder']]
    bodies,ranges,dependency=check_native(native)
    texts={path:(ROOT/'src/RenderStack'/path).read_text()for path in sorted(set(SOURCE_BY_TOKEN.values()))};selected_leaves=validate_source(texts,native,leaves)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',str(PROJECT),'-c',config],log);match=re.search(r'^RENDERSTACK_BLOOM_PAIR_OK checks=(\d+)$',output,re.M)
        if not match or int(match[1])<400:raise ValueError('Focused behavior marker/count missing')
        runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    if runs[0]['checks']!=runs[1]['checks']:raise ValueError('Configuration check totals differ')
    original,recovered,consumed=read_contracts(out,native,ASSEMBLY);contract=compare_contracts(original,recovered,native)
    apis=collect_required_apis(ASSEMBLY,out,native);api_path=Path(apis['requiredApiEvidence']['path']);api_inputs=apis['inputs']+[apis['requiredApiEvidence']]
    snapshot=copy.deepcopy([original,recovered]);guards=declaration_guards(original,recovered,native);guards['guards']+=source_and_native_guards(native,texts,leaves,api_path)
    if snapshot!=[original,recovered]:raise ValueError('Strict comparison mutated raw declaration inputs')
    methods=[]
    for token in sorted({0x06000000|low for low in BODIES}|{0x06000000|low for low in INITIALIZERS}):
        binding=next(r for r in contract['nativeOriginalMethodBindings']if r['originalToken']==f'0x{token:08X}');t=next(t for t in native['declarations']if any(m['token']==token for m in t['methods']));mi=next(m['methodIndex']for m in t['methods']if m['token']==token)
        rows=[b for b in bodies if any(r['methodDefinitionIndex']==mi for r in b['mappings'])]
        methods.append({**binding,'originalToken':f'0x{token:08X}','sourceFile':SOURCE_BY_TOKEN[t['token']],'declaringType':t['logicalTypeName'],'typeDefinitionIndex':t['typeDefinitionIndex'],'methodIndex':mi,'nativeRvas':sorted({f'0x{int(r["ownerEntryVA"],16)-0x180000000:X}'for r in rows}),'nativeBodies':[{**{k:b[k]for k in ['va','endExclusive','fileOffset','sha256','ownerEntryVA']},'rva':f'0x{int(b["ownerEntryVA"],16)-0x180000000:X}'}for b in rows],'status':'managed-verified'})
    if len(methods)!=17 or any(not m['nativeRvas']for m in methods):raise ValueError('New-only native-backed promotion inventory differs')
    reviewed=[{'declaringType':t['logicalTypeName'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':SOURCE_BY_TOKEN[t['token']],'methodCount':len(t['methods']),'fieldCount':len(t['fields']),'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False}for t in native['declarations']]
    check_identities(before+generated+[native_id]+consumed+api_inputs)
    _,after_ranges,_=check_native(native);validate_source(texts,native,leaves);compare_contracts(original,recovered,native);check_apis(native,api_path)
    if ranges!=after_ranges:raise ValueError('Native raw inventory changed')
    check_identities(before+generated+[native_id]+consumed+api_inputs)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'17 new classic/Fast Bloom renderer/profile/settings bodies across10 complete logical types including4 enum companions and Bloom delegate cache (45 methods including28 retained reviewed leaves;54 fields).15 unchanged actual game-source files compile together with explicit engine/FeatureContext/math boundaries; no native/client/GPU execution.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_id,'proofTool':proof_tool,'methods':methods,'reviewedTypes':reviewed,'sourceFiles':source_files,
        'counts':{'newMethods':17,'retainedReviewedLeaves':28,'completeTypes':10,'declarationTypes':10,'declarationMethods':45,'fields':54,'properties':24,'actualSourceFiles':15,'nativeEntries':41,'nativeFragments':43,'checkedRawRanges':ranges},
        'contractComparison':{'status':'passed',**contract,'consumedInputs':consumed,'rawInputsUnchanged':True},'originalDependencyApis':apis,'dependencyBoundaries':dependency,'actualSourceLinks':links,
        'managedVerification':{'project':str(PROJECT.relative_to(ROOT)),'runs':runs},'mutationGuards':guards,'verificationInputs':before,'generatedInputsRechecked':generated,
        'inputConsistency':'Permanent PE/metadata/registration/runtime headers/readers/EH/ICALL/API/annotation/Prepare/DummyDLL/Cecil/Iced/project/fixtures/actual sources snapshotted before collection; consumed DLL/reader/JSON and fixture bytes captured and rechecked after final native/source/API/contract replays and negative controls.',
        'checkedBehavior':['Actual generic profile bases, VolumeValue normalizer/current/baseline/event cleanup, ImageEffectContext, TargetPool and RenderStackUtils compile unchanged alongside both effects. Serialized defaults precede the external base constructor; exact implicit ID initializers preserve BeforeFieldInit.', 'Fast Bloom retains disabled-before-null skip, cached resolution/post-prefilter blur mode, live iteration/settings/command/pool reloads and allocation/blit/release pairs. Classic Bloom retains HDR validation, settings/command snapshots, five-target downsample/bright/separable/composite graph, live mask/iteration reloads, zero-iteration pre-bright source and forward release order.', 'Ordered material creation/disposal, callback reentry and command failures do not invent cleanup. Signed dimension truncation without clamping, arbitrary enums, NaN/infinity/signed-zero normalization and float.Equals are exercised.'],
        'limitations':['No original native, client, Unity or GPU code executes. Shader implementation/pixel output, serialization/lifetime and arbitrary concurrent mutation are unclaimed.', 'Fifteen actual source files compile unchanged; engine, FeatureContext and math are explicit controlled recording boundaries. Shared game dependencies retain their separate ownership and receive no duplicate promotions.', 'Complete selected native direct CFG and original ICALL wrappers/cache associations do not establish arbitrary runtime allocation/GC/delegate failure internals or SDK/BCL/CRT floating-point last-bit equivalence.', 'Four exact compiler-owned enum value__ fields, two exact full ordered ID initializers and token-bound legal cache/backing names are normalized without flag/default masking.28 prior leaves remain owned solely by the original leaf proof.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':'passed','methods':17,'types':10,'fields':54,'checksPerConfiguration':runs[0]['checks'],'guards':len(guards['guards']),'rawRanges':ranges,'output':PROOF}))


if __name__=='__main__':main()
