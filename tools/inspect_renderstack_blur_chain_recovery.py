"""Bind original blur-chain code/declarations to unchanged actual managed sources."""
import ast
import sys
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
from inspect_renderstack_blur_chain import collect,validate_fragments,bind_icall_caches,CANONICAL_ICALLS
from inspect_renderstack_blur_chain_contracts import read_contracts,compare_contracts,negative_guards as declaration_guards,SOURCE_BY_TOKEN,FIELD_ALIASES
from inspect_renderstack_blur_chain_apis import collect_required_apis,check_apis
from inspect_renderstack_registered_types import guard_registered_types
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_blur_chain import SOURCES,ENUMS,BODIES,INITIALIZERS,FIELD_INITIALIZERS,NATIVE,PROOF
from recover_renderstack_volumes import member_body,normalized

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
FOLDER=ROOT/'tools/verify-renderstack-blur-chain'
PROJECT=FOLDER/'VerifyRenderStackBlurChain.csproj'
ASSEMBLY=ROOT/'out/managed/VerifyRenderStackBlurChain/Release/net9.0/GameAssembly.RenderStackBlurChain.Verification.dll'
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
    if len(selected_leaves)!=31 or expected&set(selected_leaves)or expected|set(selected_leaves)!=set(methods):raise ValueError('Exact44new/31retained method inventory differs')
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
            pattern=r'\b(?:private|public) (?:float|int|Dimensions) '+re.escape(field)+r'\s*=\s*([^;]+);';matches=re.findall(pattern,text)
            if len(matches)!=1 or normalized(matches[0])!=normalized(expression):raise ValueError('Original instance field initializer differs')
    for source in sorted(set(SOURCE_BY_TOKEN.values())):
        expected={f"0x{f['token']:08X}":FIELD_ALIASES.get(f['token'],(f['name'],f['name']))[1]for t in native['declarations']if SOURCE_BY_TOKEN[t['token']]==source for f in t['fields']if f['name']!='value__'}
        text=re.sub(r'(?m)^\s*//[^\n]*(?:\n|$)','',texts[source])
        actual=source_fields(text)
        actual.update({f'0x{int(token,16):08X}':name for token,name in re.findall(r'\[Token\(Token = "(0x[0-9A-Fa-f]+)"\)\]\s*(\w+)\s*(?:=\s*-?(?:0x[0-9A-Fa-f]+|\d+)\s*)?,',text)})
        if actual!=expected:raise ValueError('Original field Token/source identifier association differs')
    for t in native['declarations']:
        text=texts[SOURCE_BY_TOKEN[t['token']]]
        for f in t['fields']:
            attrs=int(f['typeContract']['attrs'],16)
            if f['name']=='value__'or attrs&0x40:continue
            match=re.search(r'\[Token\(Token = "0x'+format(f['token'],'X')+r'"\)\]\s*\[FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)\]',text)
            adjustment=16 if t['name']=='MotionBlurSettings'and not attrs&0x10 else 0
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
    if native['inlineSwitchTables']:raise ValueError('Unexpected blur switch table inventory')
    if bind_icall_caches(bodies,icalls)!=native['internalCallCacheBindings']or len(icalls['keys'])!=10:raise ValueError('Original same-key/resolver/lazy-cache binding differs')
    for key in icalls['keys']:
        api=key['canonicalOriginalApi'];expected=CANONICAL_ICALLS[int(key['va'],16)]
        matches={(w['registeredEntryVA'],m['methodIndex'])for w in key['registeredWrapperMatches']for m in w['methods']if(m['declaringType'],m['method'])==expected}
        if(api['declaringType'],api['method'])!=expected or matches!={(key['canonicalWrapperEntryVA'],api['methodIndex'])}or pe.q(api['pointerFileOffset'])!=int(key['canonicalWrapperEntryVA'],16):raise ValueError('Original opaque key/exact registered wrapper API differs')
        count+=1
    enums={r['name']:{v['name']:v['value']for v in r['values']}for r in native['engineEnumLiterals']}
    for owner,field,value in [('UnityEngine.RenderTextureFormat','Default',7),('UnityEngine.FilterMode','Bilinear',1),('UnityEngine.HideFlags','HideAndDontSave',61),('UnityEngine.Rendering.RenderTextureSubElement','Default',3)]:
        if enums[owner][field]!=value:raise ValueError('Original engine enum constant differs')
    if native['summary']!={'types':12,'methods':75,'fields':71,'genericMappings':0,'nativeEntryBodies':68,'nativeFragmentRanges':72}or len(native['parameterDefaults'])!=1 or native['exceptionContracts']or retained['retainedExceptionAnalysis']or native['genericContexts']:raise ValueError('Original native/declaration/EH/default/RGCTX inventory differs')
    for row in native['selectedMetadataRecords']:check(row,metadata,offset='metadataFileOffset')
    for f in native['externalFieldContracts']:
        for key in ['fieldRecord','declaringTypeRecord']:check(f[key],metadata,offset='metadataFileOffset')
    default=native['parameterDefaults'][0]
    if (default['originalMethodToken'],default['parameter'],default['parameterIndex'],default['dataIndex'],default['typeIndex'],default['value'],default['rawBytes'],default['parameterType']['attrs'])!=('0x060002CE','time',97249,784247,66583,0.5,'0000003f','0x1010'):raise ValueError('Original explicit0.5 optional/default route differs')
    check(default,metadata,offset='metadataFileOffset',key='rawBytes',sha='unused')
    literal_bytes={'0x186A1F308':'0000803f','0x186A1F1C0':'1f856b3f','0x186A1F7E8':'00008040','0x186A1EED4':'0000003f','0x186A21BF0':'ffffff7fffffff7fffffff7fffffff7f'}
    if {r['va']:r['bytesHex']for r in native['selectedDataConstants']}!=literal_bytes:raise ValueError('Exact blur scalar1/MaxAmount/4/half/absolute sign mask inventory differs')
    if any(i['mnemonic'].startswith('Cvtt')for b in bodies for i in b['instructions']):raise ValueError('New float-to-int native conversion requires explicit NET9 sentinel handling')
    registered=guard_registered_types(native,pe=pe,metadata=metadata)
    count+=registered['checkedRawRanges']
    return bodies,count,{'status':'passed','originalFloatToIntConversions':0,'exactLiteralBytes':literal_bytes,'registeredTypes':registered,'scope':'Original ordered scalar clamps, absolute sign-bit clearing, int-to-float step, signed int division and five raw constants retained; no CVTT conversion in selected native bodies. Retained type descriptors match the fresh registered type trees and pointer/raw16-byte records. Unity Mathf/Time/curve/descriptor external behavior remains an explicit boundary.'}



def source_and_native_guards(native,texts,leaves,api_path):
    guards=[]
    def reject(label,work):
        try:work()
        except(ValueError,KeyError,IndexError,TypeError,StopIteration):guards.append({'name':label,'status':'passed'});return
        raise ValueError('Negative control accepted: '+label)
    for name,before,after in [('FastBlur','_timer += Time.deltaTime;','_timer = Time.deltaTime;'),('FastBlur','_power = power;','_power = 1f;'),('InventoryBlur','if (Mathf.Epsilon > _value)','if (Mathf.Epsilon > Mathf.Abs(_value))'),('KawaseBlur','if (initialIterations > 1)','if (_iterations > 1)'),('MotionBlur','_appliedEnabled = enabled;','_appliedEnabled = false;'),('MotionBlur','RenderStackUtils.ReleaseAndDestroyRt(ref _accumTexture);',''),('MotionBlurSettings','Amount.Equals(other.Amount)','Amount == other.Amount')]:
        changed=dict(texts);path=SOURCES[name]
        if before not in changed[path]:raise ValueError('Source negative fixture absent: '+before)
        changed[path]=changed[path].replace(before,after);reject('changed source '+before,lambda:validate_source(changed,native,leaves))
    for token,name in [(0x060002AA,'MotionBlur'),(0x060002BF,'KawaseBlur')]:
        changed=dict(texts);path=SOURCES[name];a,b,_=member_body(changed[path],token);part=re.sub(r'\bRVA = "0x[0-9A-Fa-f]+"','RVA = "0x0"',changed[path][a:b],count=1);changed[path]=changed[path][:a]+part+changed[path][b:];reject('source explicit RVA '+hex(token),lambda:validate_source(changed,native,leaves))
    for low,(name,_,_)in INITIALIZERS.items():
        changed=dict(texts);path=SOURCES[name];changed[path]=re.sub(r'(// Original initializer token=0x'+format(0x06000000|low,'08X')+r' nativeRVA=)0x[0-9A-Fa-f]+',r'\g<1>0x0',changed[path]);reject('source implicit RVA '+hex(low),lambda:validate_source(changed,native,leaves))
    for label,change in [('ICALL cache',lambda n:n['internalCallCacheBindings'][0].__setitem__('matchedCacheVA','0x0')),('ICALL API identity',lambda n:n['internalCallBindings']['keys'][0]['canonicalOriginalApi'].__setitem__('method','invented')),('metadata method raw',lambda n:n['externalApiContracts'][0]['metadataMethodRecord'].__setitem__('bytesHex','00'+n['externalApiContracts'][0]['metadataMethodRecord']['bytesHex'][2:])),('field offset',lambda n:n['declarations'][0]['fields'][0].__setitem__('nativeOffset',0x123)),('optional float default',lambda n:n['parameterDefaults'][0].__setitem__('value',1)),('scalar clamp maximum',lambda n:n['selectedDataConstants'][1].__setitem__('bytesHex','00000000'))]:
        changed=copy.deepcopy(native);change(changed);reject(label,lambda:check_native(changed))
    for key,value in [('index',0),('kind','I4'),('byref',True),('attrs','0xFFFF')]:
        changed=copy.deepcopy(native);descriptor=next(m for t in changed['declarations']for m in t['methods']if m['token']==0x060002A6)['returnTypeContract']
        if descriptor[key]==value:raise ValueError('Registered type negative fixture does not change '+key)
        descriptor[key]=value;reject('fresh registered type '+key,lambda:check_native(changed))
    required=consume(identity(api_path))
    for label,change in [('SDK signature',lambda r:r['apis'][0].__setitem__('originalSignature','invented')),('SDK caller owner',lambda r:r['apis'][0]['requiredSourceCalls'][0].__setitem__('callerOriginalToken','0x06000000')),('SDK Epsilon field',lambda r:r['fields'][0].__setitem__('flags',0))]:
        changed=copy.deepcopy(required);change(changed);path=ROOT/'out/renderstack-blur-chain'/('negative-'+label.replace(' ','-')+'.json');path.write_text(json.dumps(changed)+'\n',encoding='utf-8',newline='\n');reject(label,lambda:check_apis(native,path))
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
    files=sorted(readers)+[ROOT/'src/RenderStack/.type-reference-map.json',PROJECT,ROOT/'Directory.Build.props',ROOT/'tools/read_global_events_contracts.ps1',ROOT/'tools/inspect_renderstack_blur_chain_apis.ps1',ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'evidence/registration-feasibility.json',LEAF,GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',GAME/'IL2CPP Dump/DummyDll/mscorlib.dll',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll']
    files += [(FOLDER/r.attrib['Include']).resolve()for r in ET.parse(PROJECT).getroot().iter('Compile')]
    files += [ROOT/'tools/verify-renderstack-camera-resources'/name for name in ['Fixtures.cs','CameraFixtures.cs','RenderUtilsFixtures.cs']]
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp')
    files += [header/p for p in ['il2cpp-blob.h','il2cpp-class-internals.h','il2cpp-metadata.h','vm/GlobalMetadata.cpp','vm-utils/BlobReader.cpp','utils/MemoryRead.cpp']]
    for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']:
        files += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll'),ROOT/'out/animation-reference-inputs'/(name+'.dll')]
    files += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    return list(dict.fromkeys(p.resolve()for p in files))


def main():
    out=ROOT/'out/renderstack-blur-chain/final';out.mkdir(parents=True,exist_ok=True)
    before=[identity(p)for p in inputs()];frozen={r['path']:r for r in before};leaf_id=frozen[str(LEAF)];leaves=consume(leaf_id)
    source_files=[{'sourceFile':p,'sha256':frozen[str(ROOT/'src/RenderStack'/p)]['sha256']}for p in sorted(set(SOURCE_BY_TOKEN.values()))]
    proof_tool=frozen[str(Path(__file__))]
    native=collect();native_id=identity(ROOT/NATIVE)
    generated=native['readerInputs']+[native[k]for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings','retainedExceptionAnalysis']]+[native['internalCallBindings']['completeWrapperDecoder']]
    bodies,ranges,numeric=check_native(native)
    texts={path:(ROOT/'src/RenderStack'/path).read_text()for path in sorted(set(SOURCE_BY_TOKEN.values()))};selected_leaves=validate_source(texts,native,leaves)
    runs=[]
    for config in ['Release','Debug']:
        run(['dotnet','build',str(PROJECT),'-c',config,'--nologo','-v:q'],out/(config+'-build.log'))
        dll=ROOT/'out/managed/VerifyRenderStackBlurChain'/config/'net9.0/GameAssembly.RenderStackBlurChain.Verification.dll';generated.append(identity(dll))
        log=out/(config+'.log');output=run(['dotnet',str(dll)],log);match=re.search(r'^RENDERSTACK_BLUR_CHAIN_OK checks=(\d+)$',output,re.M)
        if not match or int(match[1])<886:raise ValueError('Focused behavior marker/count missing')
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
    if len(methods)!=44 or any(not m['nativeRvas']for m in methods):raise ValueError('New-only native-backed promotion inventory differs')
    reviewed=[{'declaringType':t['logicalTypeName'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",'sourceFile':SOURCE_BY_TOKEN[t['token']],'methodCount':len(t['methods']),'fieldCount':len(t['fields']),'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False}for t in native['declarations']]
    check_identities(before+generated+[native_id]+consumed+api_inputs)
    _,after_ranges,_=check_native(native);validate_source(texts,native,leaves);compare_contracts(original,recovered,native);check_apis(native,api_path)
    if ranges!=after_ranges:raise ValueError('Native raw inventory changed')
    check_identities(before+generated+[native_id]+consumed+api_inputs)
    captured={str(Path(r['path']).resolve())for r in before+generated+[native_id]+consumed+api_inputs}
    for module in list(sys.modules.values()):
        module_path=getattr(module,'__file__',None)
        if module_path and Path(module_path).resolve().parent==(ROOT/'tools').resolve() and str(Path(module_path).resolve())not in captured:raise ValueError('Loaded local reader lacks pre-use snapshot: '+module_path)
    check_identities(before+generated+[native_id]+consumed+api_inputs)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'44 new blur renderer/profile/settings bodies across12 complete logical types (75 total methods including31 unchanged prior reviewed leaves and71 fields).18 unchanged actual game-source files compile with explicit engine/math/context boundaries; no native/client/GPU execution.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_id,'proofTool':proof_tool,'methods':methods,'reviewedTypes':reviewed,'sourceFiles':source_files,
        'counts':{'newMethods':44,'retainedReviewedLeaves':31,'completeTypes':12,'declarationTypes':12,'declarationMethods':75,'fields':71,'properties':29,'actualSourceFiles':18,'nativeEntries':68,'nativeFragments':72,'checkedRawRanges':ranges},
        'contractComparison':{'status':'passed',**contract,'consumedInputs':consumed,'rawInputsUnchanged':True},'originalDependencyApis':apis,'numericBoundaries':numeric,
        'managedVerification':{'project':str(PROJECT.relative_to(ROOT)),'runs':runs},'mutationGuards':guards,'verificationInputs':before,'generatedInputsRechecked':generated,
        'inputConsistency':'Permanent PE/metadata/registration/runtime-header/BlobReader/readers/EH/ICALL/API/annotation/Prepare/DummyDLL/Cecil/Iced/project/fixtures/actual-sources snapshotted before recollection. Generated decoder/fixture bytes and consumed DLL/reader/JSON identities captured at use and rechecked after all managed comparisons, raw/API replay and negative controls.',
        'checkedBehavior':['Actual generic profiles, actual VolumeValue normalizer/cache/current/baseline/events and actual SafeDestroy/ReleaseAndDestroyRt behavior compile and execute with selected blur callers.', 'Fast/Inventory timers, zero/negative/NaN durations and values, callback rereads, retained death power, reset partial state, shared material lifetime, repeated two-pass blur graphs, skipped/failed target cleanup and live profile rereads are exercised.', 'Kawase clamping/descriptor resizing/step arithmetic/ping-pong/pass indices, cleanup snapshot versus mutable loop count, failures and NaN guards are exercised. Motion history creation/reuse/resize/enable changes, VolumeValue event failure publication, resource-name/allocation partial failures and disposal ordering are exercised.'],
        'limitations':['No original native, Unity/client or GPU code executes. Shader/pixel output, original native allocation/serialization/lifetime, platform floating-point modes and arbitrary external scheduling are unclaimed.', 'Engine/FeatureContext APIs record controlled calls. AnimationCurve evaluation is a controlled function; original engine interpolation, allocation and ABI layout are not reconstructed.18 original actual source files are compiled unchanged, while fixtures never replace selected game implementations.', 'Mathf.Epsilon uses fixture float.Epsilon for managed cases; the actual game source reads the original public static readonly SDK field. Original engine runtime denormal/flush-to-zero state and scalar helper implementation are outside the managed fixture equivalence claim. Signed integer division exceptions use the managed contract; native IDIV failure is retained and no original exception object equivalence is claimed.', 'Four implicit ID initializers preserve BeforeFieldInit and exact full ordered IL. Two enum value__ fields and four exact source identifier repairs are normalized without masking flags/defaults/attributes.31 prior leaves remain owned by their original proof; no promotion duplication.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'status':'passed','methods':44,'types':12,'fields':71,'checksPerConfiguration':runs[0]['checks'],'guards':len(guards['guards']),'rawRanges':ranges,'output':PROOF}))


if __name__=='__main__':main()
