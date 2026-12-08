"""Rebind the original presenter graph and execute the recovered C# closure.

Every permanent reader/source/artifact/reference input is captured before native
collection and rehashed after the managed and independent declaration checks.
"""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_leaf_accessors import source_fields
from inspect_renderstack_presenters import collect, validate_fragments, bind_icall_caches
from recover_renderstack_presenters import BODIES, INITIALIZERS, SOURCES, NATIVE, PROOF
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
PROJECT='tools/verify-renderstack-presenters/VerifyRenderStackPresenters.csproj'
DEPENDENCY='RenderStackStructure/Core/CameraTarget.cs'
OLD_LEAVES={0x7C:'return null;',0x7D:'return null;',0x7F:'return null;',0x80:'return true;',0x8D:'return false;'}


def run(command,log):
    process=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(process.stdout+process.stderr,encoding='utf-8',newline='\n')
    if process.returncode:raise ValueError('verification command failed: '+str(log))
    return process.stdout


def shape(value):
    if isinstance(value,list):return [shape(x)for x in value]
    if isinstance(value,dict):return {k:(f'0x{int(v,16):08X}'if k=='annotationToken'else shape(v))for k,v in value.items()if k not in {'token','body'}}
    return value


def bind_annotations(record,native,allow_implicit):
    declarations={t['token']:t for t in native['declarations']};seen_types=set()
    for t in record['types']:
        if not t.get('annotationToken'):raise ValueError('original type TokenAttribute missing')
        token=int(t['annotationToken'],16)
        if token not in declarations or token in seen_types:raise ValueError('type token inventory differs')
        owner=declarations[token];seen_types.add(token)
        if t['name']!=owner['namespace']+'.'+owner['name']:raise ValueError('native type token/owner differs')
        methods={m['token']:m for m in owner['methods']};seen=set()
        for m in t['methods']:
            logical=m.get('annotationToken')
            if not logical:
                expected={'RenderStackStructure.Core.DisplayPresenter':0x060018F9,'RenderStackStructure.Core.ViewportPresenter':0x06001920}
                if not allow_implicit or t['name']not in expected or m['signature']!='System.Void '+t['name']+'::.cctor()':
                    raise ValueError('original method TokenAttribute missing')
                if owner['flags']&0x100000==0 or t['flags']&0x100000==0:raise ValueError('implicit cctor requires original BeforeFieldInit')
                expected_il=['newobj System.Void RenderStackStructure.EmptyUpscaler::.ctor()',
                    'stsfld RenderStackStructure.IUpscaler RenderStackStructure.Core.DisplayPresenter::NoUpscaler','ret']if owner['name']=='DisplayPresenter'else[
                    'ldc.r4 0','ldc.r4 0','ldc.r4 1','ldc.r4 1','newobj System.Void UnityEngine.Rect::.ctor(System.Single,System.Single,System.Single,System.Single)',
                    'stsfld UnityEngine.Rect RenderStackStructure.Core.ViewportPresenter::FullViewport','ret']
                if len(m['body'])!=len(expected_il)or any(not line.endswith(want)for line,want in zip(m['body'],expected_il)):
                    raise ValueError('unannotated implicit cctor IL differs')
                logical=f"0x{expected[t['name']]:08X}"
            token=int(logical,16)
            if token not in methods or token in seen:raise ValueError('method token inventory differs')
            row=methods[token]
            if '::'+row['name']+'('not in m['signature']or len(m['parameters'])!=row['parameterCount']:
                raise ValueError('native method token/owner/name/parameter identity differs')
            seen.add(token);m['annotationToken']=f'0x{token:08X}'
        if seen!=set(methods):raise ValueError('method token inventory incomplete')
    if seen_types!=set(declarations):raise ValueError('type token inventory incomplete')


def compare_contracts(original,recovered,native):
    bind_annotations(original,native,False);bind_annotations(recovered,native,True)
    for side in (original,recovered):
        side['types'].sort(key=lambda t:t['name'])
        for t in side['types']:t['methods'].sort(key=lambda m:m['signature'])
    if len(original['types'])!=9 or len(recovered['types'])!=9:raise ValueError('selected logical type inventory changed')
    t=next(t for t in native['declarations']if t['name']=='ViewportPresenter')
    field=next(f for f in t['fields']if f['name']=='PresentEvent')
    row=field['default']
    if field['token']!=0x040018C2 or row['value']!=19 or row['rawBytes']!='26' or row['metadataFileOffset']!=0x1C3745:
        raise ValueError('original metadata PresentEvent default row changed')
    a=next(t for t in original['types']if t['name']=='RenderStackStructure.Core.ViewportPresenter')
    b=next(t for t in recovered['types']if t['name']==a['name'])
    af=next(f for f in a['fields']if f['name']=='PresentEvent');bf=next(f for f in b['fields']if f['name']=='PresentEvent')
    if af['hasConstant'] or af['constant'] is not None or af['flags']!=0x8051 or bf['flags']!=0x8051 or not bf['hasConstant'] or bf['constant']!=19:
        raise ValueError('exact missing DummyDll field Constant representation differs')
    af.update(hasConstant=True,constant=row['value'])
    if shape(original['types'])!=shape(recovered['types']):raise ValueError('strict original/source logical declaration contracts differ')
    return {'originalFieldToken':'0x040018C2','field':'RenderStackStructure.Core.ViewportPresenter::PresentEvent',
        'originalMetadataDefault':row,'dummyConstantPresent':False,'sourceConstant':19,
        'scope':'Only the exact missing DummyDll field Constant is supplied from its original metadata fieldDefaultValues row; HasDefault/Literal/static/access flags remain unchanged.'}


def contracts(out,native):
    template=ROOT/'tools/read_global_events_contracts.ps1';script=template.read_text(encoding='utf-8-sig')
    types=[t['namespace']+'.'+t['name']for t in native['declarations']]
    old='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    new="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @("+','.join("'"+t+"'"for t in types)+") } | ForEach-Object {"
    if script.count(old)!=1:raise ValueError('contract reader selection template changed')
    script=script.replace(old,new)
    annotation="($_.CustomAttributes | Where-Object { $_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute' } | ForEach-Object { $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object { $_.Argument.Value } })"
    old="signature=$_.FullName;token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    if script.count(old)!=1:raise ValueError('method token contract reader template changed')
    script=script.replace(old,'signature=$_.FullName;annotationToken='+annotation+";token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());")
    old="name=$t.FullName;token=('0x{0:X8}' -f $t.MetadataToken.ToUInt32());"
    if script.count(old)!=1:raise ValueError('type token contract reader template changed')
    script=script.replace(old,'name=$t.FullName;annotationToken='+annotation.replace('$_.CustomAttributes','$t.CustomAttributes')+";token=('0x{0:X8}' -f $t.MetadataToken.ToUInt32());")
    helper=out/'read-selected-contracts.ps1';helper.write_text(script,encoding='utf-8',newline='\n')
    target=out/'selected-contracts.json'
    assembly=ROOT/'out/managed/VerifyRenderStackPresenters/Release/net9.0/GameAssembly.RenderStackPresenters.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(target)],out/'contract-reader.log')
    original,recovered=json.loads(target.read_text(encoding='utf-8-sig'));untouched=copy.deepcopy(original)
    repair=compare_contracts(original,recovered,native)
    cctors={t['name']:next(m for m in t['methods']if '::.cctor()'in m['signature'])for t in recovered['types']if t['name'].split('.')[-1]in ['DisplayPresenter','ViewportPresenter']}
    display=cctors['RenderStackStructure.Core.DisplayPresenter']['body'];viewport=cctors['RenderStackStructure.Core.ViewportPresenter']['body']
    if len(display)!=3 or not display[0].endswith('newobj System.Void RenderStackStructure.EmptyUpscaler::.ctor()') or not display[1].endswith('stsfld RenderStackStructure.IUpscaler RenderStackStructure.Core.DisplayPresenter::NoUpscaler')or not display[2].endswith('ret'):
        raise ValueError('implicit DisplayPresenter cctor IL differs')
    expected=['ldc.r4 0','ldc.r4 0','ldc.r4 1','ldc.r4 1','newobj System.Void UnityEngine.Rect::.ctor(System.Single,System.Single,System.Single,System.Single)',
        'stsfld UnityEngine.Rect RenderStackStructure.Core.ViewportPresenter::FullViewport','ret']
    if len(viewport)!=7 or any(not line.endswith(want)for line,want in zip(viewport,expected)):
        raise ValueError('implicit ViewportPresenter cctor IL differs')
    if sum(len(t['methods'])for t in original['types'])!=72 or sum(len(t['fields'])for t in original['types'])!=27:
        raise ValueError('independent declaration counts differ')
    return untouched,recovered,{'status':'passed','types':9,'methods':72,'fields':27,'retainedContracts':identity(target),
        'readerTemplate':identity(template),'derivedReader':identity(helper),'originalAssembly':identity(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),
        'verifierAssembly':identity(assembly),'cecil':identity(GAME/'SPT_Runtime/Mono.Cecil.dll'),'dummyMissingFieldConstants':[repair],
        'scope':'Exact logical type flags/base/interfaces, fields/properties/events/constants/attributes, method signatures/flags/implementation flags, generic parameters/constraints and parameter names/types/flags/defaults/attributes. Physical compiler tokens, method body IL and declaration order excluded from general comparison.',
        'normalization':'Only the single listed missing DummyDll field Constant is reconstructed from metadata. Original method/type TokenAttributes are compared and bound to native metadata owners/names. The two implicit compiled cctors alone lack original method attributes: DisplayPresenter0x060018F9 and ViewportPresenter0x06001920 receive their logical token only after exact owner/signature/BeforeFieldInit/IL checks. No other token omission or type/field/method/parameter flag, signature, attribute or optional-default masking.',
        'staticInitialization':{'DisplayPresenter':display,'ViewportPresenter':viewport,'scope':'Original BeforeFieldInit type flags are independently identical. Original attributed cctors are represented by field initializers and their exact generated IL is checked.'}}


def validate_source(texts,native):
    for rid,(name,body)in BODIES.items():
        token=0x06000000|rid;text=texts[name];_,start,end=member_body(text,token)
        lines=text[start+1:end-1].strip().splitlines()
        comments=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.',f'// Evidence: {PROOF}.']
        if [line.strip()for line in lines[:2]]!=comments or normalized('\n'.join(lines[2:]))!=normalized(body):
            raise ValueError('reviewed actual method body differs: '+hex(token))
    for rid,(name,old,initial,body)in INITIALIZERS.items():
        if texts[name].count(initial)!=1 or re.search(r'\bstatic\s+'+name+r'\s*\(',texts[name]):raise ValueError('implicit static field initializer differs')
    for rid,expected in OLD_LEAVES.items():
        name='IUpscaler'if rid==0x8D else'EmptyUpscaler';text=texts[name];_,start,end=member_body(text,0x06000000|rid)
        lines=text[start+1:end-1].strip().splitlines()
        if '// Evidence: evidence/renderstack-leaf-accessors-recovery.json.' not in '\n'.join(lines)or normalized('\n'.join(lines[2:]))!=normalized(expected):
            raise ValueError('prior reviewed leaf changed')
    for t in native['declarations']:
        text=texts[t['name']]
        expected_fields={f"0x{f['token']:08X}":f['name']for f in t['fields']}
        if source_fields(re.sub(r'(?m)^[ \t]*//[^\n]*(?:\n|$)','',text))!=expected_fields:raise ValueError('original source field TokenAttribute/identifier association differs')
        for f in t['fields']:
            match=re.search(r'\[Token\(Token = "0x'+format(f['token'],'X')+r'"\)\]([\s\S]*?)\b'+re.escape(f['name'])+r'\b',text)
            if not match:raise ValueError('original field navigation token absent')
            if f['name']=='PresentEvent':
                if '[MetadataOffset(Offset = "0x1C3745")]'not in match[1]or 'private const CameraEvent PresentEvent = CameraEvent.AfterImageEffects;'not in text:
                    raise ValueError('original default field identity differs')
            else:
                offset=re.search(r'\[FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)\]',match[1])
                if not offset or int(offset[1],16)!=f['nativeOffset']:raise ValueError('native field offset annotation differs')
    if any('UNRECOVERED IL2CPP BODY'in text for text in texts.values()):raise ValueError('selected source body remains unknown')


def raw_range(pe,record,end=True):
    raw=bytes.fromhex(record['bytesHex']);offset=record['fileOffset']
    if end and int(record['endExclusive'],16)-int(record['va'],16)!=len(raw):raise ValueError('native range size differs')
    if pe[offset:offset+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=record['sha256']:raise ValueError('native raw body range/hash differs')


def check_ranges(native):
    pe=Path(native['binary']['path']).read_bytes();metadata=Path(native['metadata']['path']).read_bytes()
    if hashlib.sha256(pe).hexdigest()!=native['binary']['sha256']or hashlib.sha256(metadata).hexdigest()!=native['metadata']['sha256']:
        raise ValueError('original binary/metadata identity differs')
    for name in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings']:
        row=native[name]
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('retained native analysis identity differs')
    bodies=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text());support=json.loads(Path(native['retainedSupportAnalysis']['path']).read_text())
    boundaries={int(row['targetVA'],16)for row in native['externalTailTransfers']}
    validate_fragments(bodies,boundaries);validate_fragments(support)
    for b in bodies+support+native['internalCallBindings']['nativeWrapperRegions']+[native['noNormalReturnHelper']]:raw_range(pe,b)
    for b in native['internalCallBindings']['keys']+native['selectedDataConstants']:raw_range(pe,b,False)
    for b in bodies:
        for mapping in b['mappings']:
            if 'pointerFileOffset'in mapping and struct.unpack_from('<Q',pe,mapping['pointerFileOffset'])[0]!=int(mapping['nativeVA'],16):raise ValueError('original module entry pointer changed')
    if bind_icall_caches(bodies,native['internalCallBindings'])!=native['internalCallCacheBindings']:raise ValueError('ICALL cache binding replay differs')
    for wrapper in native['internalCallBindings']['nativeWrapperRegions']:
        for method in wrapper['methods']:
            if struct.unpack_from('<Q',pe,method['pointerFileOffset'])[0]!=int(wrapper['va'],16):raise ValueError('original registered wrapper entry pointer differs')
    for row in native['nativeContainers']:
        if row.get('unwindFlags',0)&3:raise ValueError('unhandled selected native EH handler')
        if 'unwindBytesHex'in row:
            raw=bytes.fromhex(row['unwindBytesHex']);offset=row['unwindFileOffset']
            if pe[offset:offset+len(raw)]!=raw:raise ValueError('native unwind bytes changed')
    defaults=[f['default']for t in native['declarations']for f in t['fields']if'default'in f]
    defaults += [row for t in native['engineEnumLiterals']for row in t['values']]
    for row in defaults:
        raw=bytes.fromhex(row.get('rawBytes',''));offset=row['metadataFileOffset']
        if metadata[offset:offset+len(raw)]!=raw:raise ValueError('metadata literal bytes changed')
    if native['parameterDefaults']:raise ValueError('selected original parameter default inventory differs')
    if {r['literal']for r in native['metadataUsageSlots']if'literal'in r}!={'Presenter','Presenter Copy Output','[rs] Present','Grab Upscaler Result'}:
        raise ValueError('original metadata string literals differ')
    if len(native['internalCallBindings']['keys'])!=14 or any(not k['registeredWrapperMatches']for k in native['internalCallBindings']['keys']):
        raise ValueError('opaque ICALL key lacks original registered wrapper binding')
    return pe,bodies,support


def guards(texts,native,pe,bodies,original,recovered):
    passed=[]
    def rejects(label,action):
        try:action()
        except (ValueError,KeyError,IndexError):passed.append(label);return
        raise ValueError('mutation guard accepted: '+label)
    altered=dict(texts);altered['ViewportPresenter']=altered['ViewportPresenter'].replace('_isPresenting = _camera.targetTexture == null;', '_isPresenting = true;')
    rejects('source behavior edit',lambda:validate_source(altered,native))
    altered=dict(texts);altered['DisplayPresenter']=altered['DisplayPresenter'].replace('NoUpscaler = new EmptyUpscaler();','NoUpscaler = null;')
    rejects('implicit static initializer edit',lambda:validate_source(altered,native))
    altered=dict(texts);altered['ViewportPresenter']=altered['ViewportPresenter'].replace('PresentEvent = CameraEvent.AfterImageEffects;', 'PresentEvent = CameraEvent.BeforeImageEffects;')
    rejects('metadata-backed event default edit',lambda:validate_source(altered,native))
    altered=dict(texts);altered['EmptyPresenter']=altered['EmptyPresenter'].replace('Offset = "0x10"','Offset = "0x18"')
    rejects('native field offset edit',lambda:validate_source(altered,native))
    truncated=copy.deepcopy(bodies);next(b for b in truncated if len(b['instructions'])>1)['instructions'].pop(0)
    boundaries={int(row['targetVA'],16)for row in native['externalTailTransfers']}
    rejects('missing native CFG instruction',lambda:validate_fragments(truncated,boundaries))
    damaged=copy.deepcopy(bodies[0]);damaged['bytesHex']='00'+damaged['bytesHex'][2:]
    rejects('native retained byte corruption',lambda:raw_range(pe,damaged))
    changed=copy.deepcopy(recovered);changed['types'][0]['flags']^=0x100000
    rejects('BeforeFieldInit contract change',lambda:compare_contracts(copy.deepcopy(original),changed,native))
    changed=copy.deepcopy(recovered);next(t for t in changed['types']if t['methods'])['methods'][0]['flags']^=0x20
    rejects('method declaration flag change',lambda:compare_contracts(copy.deepcopy(original),changed,native))
    changed=copy.deepcopy(native);next(f for t in changed['declarations']for f in t['fields']if f['name']=='PresentEvent')['default']['value']=18
    rejects('native metadata default report tamper',lambda:compare_contracts(copy.deepcopy(original),copy.deepcopy(recovered),changed))
    changed=copy.deepcopy(recovered);methods=changed['types'][0]['methods'];methods[0]['annotationToken'],methods[1]['annotationToken']=methods[1]['annotationToken'],methods[0]['annotationToken']
    rejects('swapped original method annotations',lambda:compare_contracts(copy.deepcopy(original),changed,native))
    changed=copy.deepcopy(recovered);changed['types'][0]['annotationToken'],changed['types'][1]['annotationToken']=changed['types'][1]['annotationToken'],changed['types'][0]['annotationToken']
    rejects('swapped original type annotations',lambda:compare_contracts(copy.deepcopy(original),changed,native))
    altered=dict(texts);altered['DisplayPresenter']=altered['DisplayPresenter'].replace('0x40018B2','SWAP_TOKEN').replace('0x40018B3','0x40018B2').replace('SWAP_TOKEN','0x40018B3')
    rejects('swapped original field annotations',lambda:validate_source(altered,native))
    changed=copy.deepcopy(native['internalCallBindings']);changed['nativeWrapperRegions'][0]['instructions'][1]['memoryAddress']=0
    rejects('ICALL wrapper lazy cache identity change',lambda:bind_icall_caches(bodies,changed))
    return {'status':'passed','guards':passed,'scope':'Read-only in-memory negative controls; source behavior/implicit cctor/default/offset and native graph/range and independent logical contract checks must reject each mutation. No source or original native input is modified.'}


def main():
    out=ROOT/'out/renderstack-presenters/final';out.mkdir(parents=True,exist_ok=True)
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    tools=['inspect_renderstack_presenters.py','recover_renderstack_presenters.py','inspect_renderstack_constant_buffer_dependencies.py',
        'inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py','inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py',
        'recover_renderstack_volumes.py','inspect_renderstack_leaf_accessors.py','inspect_simple_methods.py','read_global_events_contracts.ps1','Prepare-AnimationReferences.ps1']
    inputs=[Path(__file__),ROOT/PROJECT,ROOT/'Directory.Build.props',ROOT/'src/RenderStack/.type-reference-map.json',
        ROOT/'evidence/registration-feasibility.json',GAME/'GameAssembly.dll',GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',GAME/'SPT_Runtime/Mono.Cecil.dll',GAME/'BepInEx/core/Iced.dll',header,
        header.parent/'vm/GlobalMetadata.cpp',header.parent/'il2cpp-class-internals.h',header.parent/'il2cpp-metadata.h']
    inputs += [ROOT/'tools'/name for name in tools]
    inputs += [ROOT/'src/RenderStack'/name for name in list(SOURCES.values())+[DEPENDENCY]]
    inputs += [p for p in (ROOT/'tools/verify-renderstack-presenters').glob('*')if p.is_file()]
    inputs += [GAME/'IL2CPP Dump/DummyDll'/(name+'.dll')for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']]
    inputs += [ROOT/'out/animation-reference-inputs'/(name+'.dll')for name in ['Il2CppDummyDll','UnityEngine.CoreModule','UnityEngine.AnimationModule']]
    inputs += [ROOT/'out/animation-reference-inputs/reference-provenance.json']
    inputs=list(dict.fromkeys(p.resolve()for p in inputs));before=[identity(p)for p in inputs]
    native=collect();native_identity=identity(ROOT/NATIVE)
    generated=[identity(Path(native[k]['path']))for k in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings']]+native['readerInputs']
    pe,bodies,support=check_ranges(native)
    if native['summary']!={'types':9,'methods':72,'fields':27,'genericMappings':0,'nativeEntryBodies':45,'nativeFragmentRanges':54}:
        raise ValueError('native selected declaration/entry inventory differs')
    texts={name:(ROOT/'src/RenderStack'/path).read_text()for name,path in SOURCES.items()};validate_source(texts,native)
    records=[]
    for t in native['declarations']:
        for m in t['methods']:
            rid=m['token']&0xffffff
            if rid not in BODIES and rid not in INITIALIZERS:continue
            if rid in INITIALIZERS:body=INITIALIZERS[rid][3];representation='Implicit static field initializer; original BeforeFieldInit and exact generated cctor IL independently checked.'
            else:body=BODIES[rid][1];representation='Original attributed managed method body.'
            ranges=[{k:b[k]for k in ['va','rva','fileOffset','endExclusive','sha256','ownerEntryVA']}for b in bodies if any(mapping['methodDefinitionIndex']==m['methodIndex']for mapping in b['mappings'])]
            if not ranges:raise ValueError('original registered native entry absent')
            token=f"0x{m['token']:08X}"
            records.append({'originalToken':token,'dummyToken':token,'methodIndex':m['methodIndex'],'typeDefinitionIndex':t['typeDefinitionIndex'],
                'declaringType':t['namespace']+'.'+t['name'],'method':m['name'],'sourceFile':SOURCES[t['name']],
                'nativeRvas':sorted({r['rva']for r in ranges}),'nativeBodies':ranges,'body':body,
                'sourceBodyNormalizedSha256':hashlib.sha256(normalized(body).encode()).hexdigest(),'sourceRepresentation':representation,'status':'managed-verified'})
    if len(records)!=54:raise ValueError('selected new concrete recovery count differs')
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');output=run(['dotnet','run','--project',PROJECT,'--configuration',config],log)
        marker=re.search(r'^RENDERSTACK_PRESENTERS_OK checks=(\d+)$',output,re.M)
        if not marker:raise ValueError('actual source behavioral marker absent')
        runs.append({'configuration':config,'status':'passed','checks':int(marker[1]),'log':identity(log)})
    depth_method=next(m for t in native['declarations']for m in t['methods']if m['token']==0x06001911)
    depth_code=[i for b in bodies if any(m['methodDefinitionIndex']==depth_method['methodIndex'] for m in b['mappings']) for i in b['instructions']]
    conversions=[i for i in depth_code if i['mnemonic']=='Cvttss2si']
    if len(conversions)!=1:raise ValueError('Original single truncating depth conversion differs')
    original,recovered,contract=contracts(out,native)
    negative=guards(texts,native,pe,bodies,original,recovered)
    reviewed=[]
    for t in native['declarations']:
        if t['name']in ('IPresenter','IUpscaler'):continue
        reviewed.append({'declaringType':t['namespace']+'.'+t['name'],'typeDefinitionIndex':t['typeDefinitionIndex'],'originalTypeToken':f"0x{t['token']:08X}",
            'sourceFile':SOURCES[t['name']],'fieldCount':t['field_count'],'methodCount':t['method_count'],'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False})
    for item in before+generated+[native_identity,contract['retainedContracts'],contract['derivedReader'],contract['verifierAssembly']]:
        if identity(Path(item['path']))['sha256']!=item['sha256']:raise ValueError('verification input changed during checks: '+item['path'])
    check_ranges(native)
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified',
        'scope':'54 new supported presenter/helper bodies; seven complete classes, unchanged IPresenter/IUpscaler contracts and five retained reviewed leaves. Actual presenter and CameraTarget sources execute together; engine/GPU dependencies remain explicit fixtures.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':native_identity,'proofTool':identity(Path(__file__)),
        'methods':records,'sourceFiles':[{'sourceFile':path,'sha256':identity(ROOT/'src/RenderStack'/path)['sha256']}for path in SOURCES.values()],
        'reviewedTypes':reviewed,'contractComparison':contract,'mutationGuards':negative,
        'counts':{'newMethods':54,'completeClasses':7,'declarationTypes':9,'declarationMethods':72,'abstractInterfaceMethods':13,'retainedReviewedLeaves':5,'fields':27,'nativeEntries':45,'nativeFragments':54,'opaqueIcallKeys':14,'unknownSelectedBodies':0},
        'managedVerification':{'project':PROJECT,'runs':runs,'sourceInputs':before,
            'actualSourceDependency':{'sourceFile':DEPENDENCY,'sha256':identity(ROOT/'src/RenderStack'/DEPENDENCY)['sha256'],'scope':'Actual sibling CameraTarget implementation compiled and executed, no duplicate method coverage promotion.'},
            'fixtureBoundary':'Actual Display/Empty/RenderToTexture/Viewport/Supersampling presenters, PresenterCamera, EmptyUpscaler, IPresenter/IUpscaler and CameraTarget execute together. Unity camera/object/screen/GameObject/CommandBuffer APIs record exact arguments/order and injectable failures. DynamicRenderTarget records only its target field and size forwarding boundary; FeatureContext/InjectionPoint are type-only. SafeDestroy is an explicitly recorded utility boundary. No original client/native/engine/GPU code executes.'},
        'verificationInputConsistency':'All permanent tool/source/project/props/contract/original PE/metadata/registration/header/DummyDll/Cecil/Iced/annotation inputs are captured before native collection and rehashed after all managed, contract and negative controls. Generated decoder/retained report identities are separately checked. Original entry pointers, every retained body/helper/wrapper/key/static literal range, unwind bytes and metadata enum/default bytes are rebound before and after checks.',
        'limitations':['No original client/native/GPU/Unity execution or complete renderer/runtime/ABI compatibility is claimed.',
            'External recording fixtures establish caller-visible camera/viewport/buffer/lifetime and failure order only; GPU execution, engine validation and object destruction cascades remain dependencies.',
            'DynamicRenderTarget allocation/resizing/lifetime and RenderStackUtils.SafeDestroy implementation are separate recovery slices. This verifier only exercises their explicit presenter-facing field/size or recording boundary. CameraTarget is actual source.',
            'FeatureContext and InjectionPoint appear only in no-op signatures here; broader render-order/callback/shader/effects behavior is outside this proof.',
            'Original CVTTSS2SI depth conversion uses Int32.MinValue for NaN/out-of-range before unchecked increment. Explicit source bounds preserve that instruction behavior on the current managed runtime, whose ordinary casts saturate differently. Managed edge checks cover both NaN signs/payloads, infinities, range boundaries and fractional values; the original native code is not executed.',
            'Registered external unconditional transfers end at exact original module API entries. Their dependencies are not silently promoted. Selected presenter native graphs have no language-specific EH handler; chained unwind data and all selected regions are retained.']}
    (ROOT/PROOF).write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8',newline='\n')
    print(json.dumps({'output':PROOF,'newMethods':54,'completeClasses':7,'checksPerConfiguration':runs[0]['checks'],'mutationGuards':len(negative['guards']),'status':'passed'}))


if __name__=='__main__':main()
