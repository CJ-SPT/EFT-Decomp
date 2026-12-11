"""Static recovery data and helpers for RenderStack presenters."""
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_leaf_accessors import source_fields
from inspect_renderstack_presenters import validate_fragments, bind_icall_caches
from recover_renderstack_presenters import BODIES, INITIALIZERS, NATIVE, PROOF
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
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
