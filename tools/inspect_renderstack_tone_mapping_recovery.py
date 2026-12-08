"""Bind original tone-mapping code/declarations to unchanged actual managed sources."""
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
from inspect_renderstack_tone_mapping import collect,validate_fragments,bind_icall_caches,CANONICAL_ICALLS
from inspect_renderstack_tone_mapping_contracts import read_contracts,compare_contracts,negative_guards as declaration_guards,SOURCE_BY_TOKEN,FIELD_ALIASES
from inspect_renderstack_tone_mapping_apis import collect_required_apis,check_apis,negative_controls as dependency_guards
from inspect_renderstack_tone_mapping_math import check_math,check_texture_bridge
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_tone_mapping import SOURCES,ENUMS,BODIES,INITIALIZERS,FIELD_INITIALIZERS,NATIVE,PROOF
from recover_renderstack_volumes import member_body,normalized

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
FOLDER=ROOT/'tools/verify-renderstack-tone-mapping'
PROJECT=FOLDER/'VerifyRenderStackToneMapping.csproj'
ASSEMBLY=ROOT/'out/managed/VerifyRenderStackToneMapping/Release/net9.0/GameAssembly.RenderStackToneMapping.Verification.dll'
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


def validate_source(texts,native,leaves):
    methods={m['token']:m for t in native['declarations']for m in t['methods']}
    selected_leaves={int(m['originalToken'],16):m for m in leaves['methods']if int(m['originalToken'],16)in methods}
    expected={0x06000000|low for low in BODIES}|{0x06000000|low for low in INITIALIZERS}
    if len(selected_leaves)!=25 or expected&set(selected_leaves)or expected|set(selected_leaves)!=set(methods):raise ValueError('Exact42new/25retained method inventory differs')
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
            pattern=r'\b(?:private|public) (?:float|Vector3|Vector4|int\[\]) '+re.escape(field)+r'\s*=\s*([^;]+);';matches=re.findall(pattern,text)
            if len(matches)!=1 or normalized(matches[0])!=normalized(expression):raise ValueError('Original instance field initializer differs')
    for source in sorted(set(SOURCE_BY_TOKEN.values())):
        expected={f"0x{f['token']:08X}":FIELD_ALIASES.get(f['token'],(f['name'],f['name']))[1]for t in native['declarations']if SOURCE_BY_TOKEN[t['token']]==source for f in t['fields']if f['name']!='value__'}
        text=re.sub(r'(?m)^\s*//[^\n]*(?:\n|$)','',texts[source])
        actual=source_fields(text)
        if source in ENUMS:
            actual={f'0x{int(token,16):08X}':name for token,name in re.findall(r'\[Token\(Token = "(0x[0-9A-Fa-f]+)"\)\]\s*(\w+)\s*(?:=\s*-?(?:0x[0-9A-Fa-f]+|\d+)\s*)?,',text)}
        if actual!=expected:raise ValueError('Original field Token/source identifier association differs')
    for t in native['declarations']:
        text=texts[SOURCE_BY_TOKEN[t['token']]]
        for f in t['fields']:
            attrs=int(f['typeContract']['attrs'],16)
            if f['name']=='value__'or attrs&0x40:continue
            match=re.search(r'\[Token\(Token = "0x'+format(f['token'],'X')+r'"\)\]\s*\[FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)\]',text)
            adjustment=16 if t['name']=='TonemappingSettings'and not attrs&0x10 else 0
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
    if len(native['inlineSwitchTables'])!=1:raise ValueError('Original guarded switch inventory differs')
    table=native['inlineSwitchTables'][0];check(table)
    expected_targets=[f'0x{pe.base+v:X}'for v in struct.unpack('<7I',bytes.fromhex(table['bytesHex']))]
    code={i['address']:i for b in bodies if b['ownerEntryVA']=='0x184A12050'for i in b['instructions']}
    expected_dispatch={0x184A1207D:'cmp eax,6',0x184A12080:'ja near ptr 0000000184A1250Fh',0x184A12086:'lea rcx,[180000000h]',0x184A1208D:'mov r8d,[rcx+rax*4+4A125F0h]',0x184A12095:'add r8,rcx',0x184A12098:'jmp r8'}
    if table['targets']!=expected_targets or table['indexBound']!=6 or table['defaultTargetVA']!='0x184A1250F'or table['codeEndExclusive']!='0x184A125F0'or table['originalContainerEndExclusive']!='0x184A1260C'or any(code[a]['text']!=text for a,text in expected_dispatch.items())or code[0x184A12098].get('switchTargets')!=[int(v,16)for v in expected_targets]or any(int(v,16)not in code for v in expected_targets):raise ValueError('Original unsigned guarded switch/targets differ')
    defaults=[i for a,i in code.items()if 0x184A1250F<=a<0x184A12550]
    if not any(i.get('nearTarget')==0x1846E29C0 for i in defaults)or not any(i.get('nearTarget')==0x1805D3C70 for i in defaults):raise ValueError('Original default exception/no-return path differs')
    if bind_icall_caches(bodies,icalls)!=native['internalCallCacheBindings']or len(icalls['keys'])!=10:raise ValueError('Original same-key/resolver/lazy-cache binding differs')
    for key in icalls['keys']:
        api=key['canonicalOriginalApi'];expected=CANONICAL_ICALLS[int(key['va'],16)]
        matches={(w['registeredEntryVA'],m['methodIndex'])for w in key['registeredWrapperMatches']for m in w['methods']if(m['declaringType'],m['method'])==expected}
        if(api['declaringType'],api['method'])!=expected or matches!={(key['canonicalWrapperEntryVA'],api['methodIndex'])}or pe.q(api['pointerFileOffset'])!=int(key['canonicalWrapperEntryVA'],16):raise ValueError('Original opaque key/exact registered wrapper API differs')
        count+=1
    enums={r['name']:{v['name']:v['value']for v in r['values']}for r in native['engineEnumLiterals']}
    for owner,field,value in [('UnityEngine.RenderTextureFormat','RGHalf',13),('UnityEngine.RenderTextureFormat','DefaultHDR',9),('UnityEngine.FilterMode','Bilinear',1),('UnityEngine.TextureWrapMode','Clamp',1),('UnityEngine.TextureFormat','ARGB32',5),('UnityEngine.HideFlags','DontSave',52),('UnityEngine.Rendering.RenderTextureSubElement','Default',3)]:
        if enums[owner][field]!=value:raise ValueError('Original engine enum constant differs')
    if native['summary']!={'types':10,'methods':67,'fields':74,'genericMappings':0,'nativeEntryBodies':62,'nativeFragmentRanges':66}or native['parameterDefaults']or native['exceptionContracts']or retained['retainedExceptionAnalysis']or native['genericContexts']:raise ValueError('Original native/declaration/EH/default/RGCTX inventory differs')
    math=check_math(native);texture=check_texture_bridge(native);count+=math['checkedRawRanges']+texture['checkedRawRanges']
    return bodies,count,math,texture


def source_and_native_guards(native,texts,leaves,api_path):
    guards=[]
    def reject(label,work):
        try:work()
        except(ValueError,KeyError,IndexError,TypeError,StopIteration):guards.append({'name':label,'status':'passed'});return
        raise ValueError('Negative control accepted: '+label)
    for name,before,after in [('PhotographicTonemapper','throw new ArgumentOutOfRangeException();','break;'),('PhotographicTonemapper','int.MinValue','0'),('PhotographicTonemapper','created ? 3 : 2','created ? 2 : 3'),('PhotographicTonemapper','command.ReleaseTemporaryRT(fullTarget);',''),('DeluxeFilmicCurve','Mathf.Exp(-2f)','Mathf.Exp(2f)'),('Tonemapping','ApplyMode();','')]:
        changed=dict(texts);path=SOURCES[name]
        if before not in changed[path]:raise ValueError('Source negative fixture absent: '+before)
        changed[path]=changed[path].replace(before,after);reject('changed source '+before,lambda:validate_source(changed,native,leaves))
    for token in [0x0600025D,0x0600024D]:
        changed=dict(texts);path=SOURCES['PhotographicTonemapper'];a,b,_=member_body(changed[path],token);part=re.sub(r'\bRVA = "0x[0-9A-Fa-f]+"','RVA = "0x0"',changed[path][a:b],count=1);changed[path]=changed[path][:a]+part+changed[path][b:];reject('source explicit RVA '+hex(token),lambda:validate_source(changed,native,leaves))
    for low,(name,_,_)in INITIALIZERS.items():
        changed=dict(texts);path=SOURCES[name];changed[path]=re.sub(r'(// Original initializer token=0x'+format(0x06000000|low,'08X')+r' nativeRVA=)0x[0-9A-Fa-f]+',r'\g<1>0x0',changed[path]);reject('source implicit RVA '+hex(low),lambda:validate_source(changed,native,leaves))
    changed=dict(texts);path=SOURCES['Tonemapping'];changed[path]=changed[path].replace('[Token(Token = "0x40001FC")]','[Token(Token = "0x40001FD")]');reject('source field token alias',lambda:validate_source(changed,native,leaves))
    for label,change in [('switch target',lambda n:n['inlineSwitchTables'][0]['targets'].__setitem__(0,'0x0')),('switch unsigned bound',lambda n:n['inlineSwitchTables'][0].__setitem__('indexBound',7)),('switch raw bytes',lambda n:n['inlineSwitchTables'][0].__setitem__('bytesHex','00'+n['inlineSwitchTables'][0]['bytesHex'][2:])),('ICALL cache',lambda n:n['internalCallCacheBindings'][0].__setitem__('matchedCacheVA','0x0')),('ICALL API identity',lambda n:n['internalCallBindings']['keys'][0]['canonicalOriginalApi'].__setitem__('method','invented')),('metadata method raw',lambda n:n['externalApiContracts'][0]['metadataMethodRecord'].__setitem__('bytesHex','00'+n['externalApiContracts'][0]['metadataMethodRecord']['bytesHex'][2:])),('field offset',lambda n:n['declarations'][0]['fields'][0].__setitem__('nativeOffset',0))]:
        changed=copy.deepcopy(native);change(changed);reject(label,lambda:check_native(changed))
    changed=copy.deepcopy(native);changed['externalApiContracts'][0]['flags']^=1
    required=consume(identity(api_path));api=next(a for a in changed['externalApiContracts']if a['originalToken']==required['apis'][0]['originalToken']and a['image']==required['apis'][0]['image']);api['name']='invented';reject('invented actual dependency API',lambda:check_apis(changed,api_path))
    changed=identity(ASSEMBLY);changed['sha256']='0'*64;reject('consumed compiled assembly drift',lambda:check_identities([changed]))
    return guards


def inputs():
    pending=[Path(__file__),FOLDER/'Prepare.py',ROOT/'tools/verify-renderstack-antialiasing-integration/Prepare.py'];readers=set()
    while pending:
        path=pending.pop().resolve()
        if path in readers:continue
        readers.add(path)
        for node in ast.walk(ast.parse(path.read_text(encoding='utf-8-sig'))):
            names=[node.module]if isinstance(node,ast.ImportFrom)else[n.name for n in node.names]if isinstance(node,ast.Import)else[]
            for name in names:
                target=ROOT/'tools'/((name or'').split('.')[0]+'.py')
                if target.is_file()and target.resolve()not in readers:pending.append(target)
    files=sorted(readers)+[PROJECT,ROOT/'Directory.Build.props',ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/inspect_renderstack_tone_mapping_apis.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'evidence/registration-feasibility.json',LEAF,GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',GAME/'IL2CPP Dump/DummyDll/mscorlib.dll',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll']
    files += [(FOLDER/r.attrib['Include']).resolve()for r in ET.parse(PROJECT).getroot().iter('Compile')]
    files += [ROOT/'tools/verify-renderstack-camera-resources'/name for name in ['Fixtures.cs','CameraFixtures.cs','RenderUtilsFixtures.cs']]
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp')
    files += [header/p for p in ['il2cpp-blob.h','il2cpp-class-internals.h','il2cpp-metadata.h','vm/GlobalMetadata.cpp','vm-utils/BlobReader.cpp','utils/MemoryRead.cpp']]
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        files += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    files += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    return list(dict.fromkeys(p.resolve()for p in files))


def main():
    out=ROOT/'out/renderstack-tone-mapping/final';out.mkdir(parents=True,exist_ok=True)
    before=[identity(p)for p in inputs()];frozen={r['path']:r for r in before};leaf_id=frozen[str(LEAF)];leaves=consume(leaf_id)
    source_files=[{'sourceFile':p,'sha256':frozen[str(ROOT/'src/RenderStack'/p)]['sha256']}for p in sorted(set(SOURCE_BY_TOKEN.values()))]
    proof_tool=frozen[str(Path(__file__))]
    native=collect();native_id=identity(ROOT/NATIVE)
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]+[native['internalCallBindings']['completeWrapperDecoder']]+native['mathBoundaries']['decoderInputs']+native['textureConstructorBridge']['decoderInputs']
    bodies,ranges,math,texture=check_native(native)
    texts={path:(ROOT/'src/RenderStack'/path).read_text()for path in sorted(set(SOURCE_BY_TOKEN.values()))};selected_leaves=validate_source(texts,native,leaves)
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',str(PROJECT),'-c',config],log);match=re.search(r'^RENDERSTACK_TONE_MAPPING_OK checks=(\d+)$',output,re.M)
        if not match or int(match[1])<1000:raise ValueError('Focused behavior marker/count missing')
        runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    if runs[0]['checks']!=runs[1]['checks']:raise ValueError('Configuration check totals differ')
    original,recovered,consumed=read_contracts(out,native,ASSEMBLY);contract=compare_contracts(original,recovered,native)
    apis=collect_required_apis(ASSEMBLY,out,native);api_path=Path(apis['requiredApiEvidence']['path']);api_inputs=apis['inputs']+[apis['requiredApiEvidence']]
    snapshot=copy.deepcopy([original,recovered]);guards=declaration_guards(original,recovered,native);guards['guards']+=source_and_native_guards(native,texts,leaves,api_path)
    dependency_negatives=dependency_guards(native,api_path,out/'negative-dependencies')
    guards['guards'] += [{'name':label,'status':'passed'}for label in dependency_negatives['guards']]
    if snapshot!=[original,recovered]:raise ValueError('Strict comparison mutated raw declaration inputs')
    methods=[]
    for token in sorted({0x06000000|low for low in BODIES}|{0x06000000|low for low in INITIALIZERS}):
        binding=next(r for r in contract['nativeOriginalMethodBindings']if r['originalToken']==f'0x{token:08X}');t=next(t for t in native['declarations']if any(m['token']==token for m in t['methods']));mi=next(m['methodIndex']for m in t['methods']if m['token']==token)
        rows=[b for b in bodies if any(r['methodDefinitionIndex']==mi for r in b['mappings'])]
        methods.append({**binding,'originalToken':f'0x{token:08X}','sourceFile':SOURCE_BY_TOKEN[t['token']],'declaringType':t['logicalTypeName'],'typeDefinitionIndex':t['typeDefinitionIndex'],'methodIndex':mi,'nativeRvas':sorted({f'0x{int(r["ownerEntryVA"],16)-0x180000000:X}'for r in rows}),'nativeBodies':[{**{k:b[k]for k in ['va','endExclusive','fileOffset','sha256','ownerEntryVA']},'rva':f'0x{int(b["ownerEntryVA"],16)-0x180000000:X}'}for b in rows],'status':'managed-verified'})
    if len(methods)!=42 or any(not m['nativeRvas']for m in methods):raise ValueError('New-only native-backed promotion inventory differs')
    reviewed=[{'declaringType':t['logicalTypeName'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':SOURCE_BY_TOKEN[t['token']],'methodCount':len(t['methods']),'fieldCount':len(t['fields']),'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False}for t in native['declarations']]
    check_identities(before+generated+[native_id]+consumed+api_inputs)
    _,after_ranges,_,_=check_native(native);validate_source(texts,native,leaves);compare_contracts(original,recovered,native);check_apis(native,api_path)
    if ranges!=after_ranges:raise ValueError('Native raw inventory changed')
    check_identities(before+generated+[native_id]+consumed+api_inputs)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'42 new tone-mapping/profile/settings/curve bodies across10 complete logical types (67 total methods including25 unchanged prior reviewed leaves and74 fields).17 unchanged actual game-source files compile together with explicit engine/math/context boundaries; no native/client/GPU execution.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_id,'proofTool':proof_tool,'methods':methods,'reviewedTypes':reviewed,'sourceFiles':source_files,
        'counts':{'newMethods':42,'retainedReviewedLeaves':25,'completeTypes':10,'declarationTypes':10,'declarationMethods':67,'fields':74,'properties':23,'actualSourceFiles':17,'nativeEntries':62,'nativeFragments':66,'checkedRawRanges':ranges},
        'contractComparison':{'status':'passed',**contract,'consumedInputs':consumed,'rawInputsUnchanged':True},'originalDependencyApis':apis,'numericBoundaries':math,'textureConstructorBridge':texture,
        'managedVerification':{'project':str(PROJECT.relative_to(ROOT)),'runs':runs},'mutationGuards':guards,'verificationInputs':before,'generatedInputsRechecked':generated,
        'inputConsistency':'Permanent PE/metadata/registration/runtime-header/BlobReader/readers/EH/ICALL/math/API/annotation/Prepare/DummyDLL/Cecil/Iced/project/fixtures/actual-sources snapshotted before recollection. Derived fixture bytes and all consumed DLL/reader/JSON identities captured at use and rechecked after managed comparisons and negative controls. All retained raw code, unwind, tables, constants, module slots and API metadata ranges replayed before/after.',
        'checkedBehavior':['Actual generic profiles, actual VolumeValue normalizer/cache/current/baseline/events and actual SafeDestroy behavior are exercised with selected Tone/Photo callers.', 'All tone keywords/parameter vectors and photographic seven-mode graph/pass/global/temporary-target sequences, fresh/history/resize/failure/publication paths, initial-only curve texture creation and incremental curve upload are exercised. Invalid Mode retains parameterless ArgumentOutOfRangeException and invalid adaptive logarithm conversion retains CVTT INT_MIN failure before target-array replacement.', 'Filmic coefficient branches/algebra/defaults/unused formal parameters, explicit Update order, NaN/infinity/signed-zero and fixed exposure tolerance are checked independently.'],
        'limitations':['No original native, Unity/client or GPU code executes. Shader/pixel output, original native allocation, Unity serialization/lifetime and arbitrary external scheduling are unclaimed.', 'Engine/FeatureContext APIs record controlled calls. AnimationCurve evaluation is a controlled function; original engine interpolation and ABI layout are not reconstructed.17 original actual source files are compiled unchanged, while fixtures never replace selected game implementations.', 'GetExposure represents original scalar expf(-2f) intent with registered original Mathf.Exp API. The original public wrapper widens to double; retained helper/table/constant evidence distinguishes them. Fixed-input tolerance does not claim exact entry identity, last-bit CRT/SSE/MXCSR/CPU-feature or general math equivalence.', 'Original two-float log and float-floor/CVTT helper routes, registered SDK wrappers and bounded lookup tables are retained; external numeric/helper CFG beyond the documented initial regions remains an explicit boundary.', 'Two implicit ID initializers preserve BeforeFieldInit and exact ordered full IL. Three enum compiler value__ fields and exact listed legal identifiers are normalized without masking flags/defaults/attributes.25 prior leaves remain owned by their original proof; no promotion duplication.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':'passed','methods':42,'types':10,'fields':74,'checksPerConfiguration':runs[0]['checks'],'guards':len(guards['guards']),'rawRanges':ranges,'output':PROOF}))


if __name__=='__main__':main()
