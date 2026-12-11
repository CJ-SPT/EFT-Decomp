"""Static recovery data and helpers for RenderStack feature set."""
import ast
import base64
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_feature_set import validate_fragments
from inspect_renderstack_leaf_accessors import source_fields
from recover_renderstack_feature_set import BODIES, NATIVE, PROOF
from recover_renderstack_volumes import member_body, normalized
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
ALIASES={
 '<CreateRenderers>d__12':'_003CCreateRenderers_003Ed__12',
 '<>1__state':'_003C_003E1__state','<>2__current':'_003C_003E2__current',
 '<>l__initialThreadId':'_003C_003El__initialThreadId','<>4__this':'_003C_003E4__this',
 '<>3__featureContext':'_003C_003E3__featureContext','<>7__wrap1':'_003C_003E7__wrap1',
 '<>m__Finally1':'_003C_003Em__Finally1',
}
ITERATOR='RenderStackStructure.Core.FeatureSet/<CreateRenderers>d__12'
DEPENDENCIES=['RenderStackStructure/Core/'+n+'.cs'for n in ['IFeatureSet','IFeatureRenderer','ICameraRegistry']]


def run(command,log):
    result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(result.stdout+result.stderr,encoding='utf-8',newline='\n')
    if result.returncode:raise ValueError('Verification failed: '+str(log)+'\n'+result.stdout+result.stderr)
    return result.stdout


def readers(paths):
    pending=list(paths);found=set()
    while pending:
        p=pending.pop().resolve()
        if p in found:continue
        found.add(p)
        for node in ast.walk(ast.parse(p.read_text(encoding='utf-8-sig'))):
            names=[node.module]if isinstance(node,ast.ImportFrom)else[n.name for n in node.names]if isinstance(node,ast.Import)else[]
            for name in names:
                candidate=ROOT/'tools'/((name or '').split('.')[0]+'.py')
                if candidate.is_file()and candidate.resolve()not in found:pending.append(candidate)
    return sorted(found)


def legal(value):
    for before,after in ALIASES.items():value=value.replace(before,after)
    return value


def shape(value):
    if isinstance(value,str):return legal(value)
    if isinstance(value,list):return [shape(v)for v in value]
    if isinstance(value,dict):return{k:shape(v)for k,v in value.items()if k not in {'token','body'}}
    return value


def type_name(contract):
    if contract['kind']=='GENERICINST':name=type_name(contract['definition'])+'<'+','.join(type_name(t)for t in contract['arguments'])+'>'
    elif contract['kind']=='SZARRAY':name=type_name(contract['element'])+'[]'
    elif 'declaringType'in contract:name=type_name(contract['declaringType'])+'/'+contract['name']
    elif 'name'in contract:name=(contract.get('namespace','')+'.'if contract.get('namespace')else '')+contract['name']
    else:raise ValueError('Unbound selected native type '+str(contract))
    return name+('&'if contract.get('byref')else '')


def normalize_iterator_attribute(record,original):
    constructor='System.Void System.Runtime.CompilerServices.IteratorStateMachineAttribute::.ctor(System.Type)'
    seen=0;representations=[]
    for t in record['types']:
        for m in t['methods']:
            for i,attribute in enumerate(m['attributes']):
                if not attribute.startswith(constructor+':'):continue
                if t['originalToken']!='0x020003A6'or m['originalToken']!='0x0600189D':raise ValueError('IteratorStateMachine attribute owner differs')
                raw=base64.b64decode(attribute[len(constructor)+1:],validate=True)
                expected=ITERATOR.replace('/','+')+', '+record['identity']if original else legal(ITERATOR).replace('/','+')
                encoded=expected.encode('utf-8')
                if len(encoded)<0x80:length=bytes([len(encoded)])
                elif len(encoded)<0x4000:length=bytes([(len(encoded)>>8)|0x80,len(encoded)&255])
                else:raise ValueError('Iterator attribute serialized name unexpectedly long')
                if raw!=b'\x01\x00'+length+encoded+b'\x00\x00':raise ValueError('Exact iterator attribute type/assembly/blob differs')
                m['attributes'][i]=constructor+':localOriginalTypeToken=0x020003A7;type='+legal(ITERATOR)
                representations.append({'side':'original'if original else'compiled source','originalMethodToken':m['originalToken'],
                    'attributeConstructor':constructor,'rawBlobBase64':attribute[len(constructor)+1:],'serializedType':expected,
                    'logicalIteratorToken':'0x020003A7','sourceRepresentation':'Exact original assembly-qualified illegal nested type and exact compiled local legal nested type represent the same independently token-bound iterator. Blob prolog, length and zero named-argument count remain exact.'})
                seen+=1
    if seen!=1:raise ValueError('Exact iterator attribute inventory differs')
    return representations


def compare_contracts(original,recovered,native):
    original=copy.deepcopy(original);recovered=copy.deepcopy(recovered)
    dispatch={r['originalMethodToken']:r for r in native['iteratorInterfaceDispatch']}
    native_types={f"0x{t['token']:08X}":t for t in native['declarations']}
    if original['identity']!='RenderStack, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'or native['assemblyIdentity']['name']!='RenderStack'or native['assemblyIdentity']['version']!='0.0.0.0':raise ValueError('Original assembly identity differs')
    for is_original,record in [(True,original),(False,recovered)]:
        if len(record['types'])!=4:raise ValueError('Selected type inventory differs')
        observed_types=set()
        for t in record['types']:
            token=t['originalToken']
            if token not in native_types or token in observed_types:raise ValueError('Original type token inventory differs')
            observed_types.add(token);owner=native_types[token]
            expected_name=owner['logicalTypeName']if is_original else legal(owner['logicalTypeName'])
            if t['name']!=expected_name or t['flags']!=owner['flags']:raise ValueError('Native type token/owner/flags differs')
            expected_methods={f"0x{m['token']:08X}":m for m in owner['methods']};observed=set()
            for m in t['methods']:
                token=m['originalToken']
                if token not in expected_methods or token in observed:raise ValueError('Original method token inventory differs')
                observed.add(token);row=expected_methods[token]
                method_name=row['name']
                signature=type_name(row['returnTypeContract'])+' '+owner['logicalTypeName']+'::'+method_name+'('+','.join(type_name(p['typeContract'])for p in row['parameters'])+')'
                if not is_original:
                    signature=legal(signature)
                    if token=='0x060018A0':signature=signature.replace('::MoveNext(', '::System.Collections.IEnumerator.MoveNext(')
                if m['signature']!=signature or m['flags']!=row['flags']or m['implementationFlags']!=row['iflags']:raise ValueError('Native method token/owner/signature/flags differs: '+token+' '+signature+' != '+m['signature'])
                if token in dispatch:
                    expected_override=[dispatch[token]['compiledOverrideSignature']]
                    if is_original:
                        if m['overrides']!=[]:raise ValueError('Expected exact missing DummyDll iterator MethodImpl differs')
                        m['overrides']=expected_override
                    elif m['overrides']!=expected_override:raise ValueError('Compiled iterator interface MethodImpl target differs')
                elif m['overrides']:raise ValueError('Unexpected selected method override representation')
                if len(m['genericParameters'])!=len(row['genericParameters']):raise ValueError('Native generic parameter count differs')
                for gp,ngp in zip(m['genericParameters'],row['genericParameters']):
                    if gp['name']!=ngp['name']or gp['flags']!=ngp['flags']or gp['constraints']!=[type_name(c)for c in ngp['constraints']]:raise ValueError('Native generic constraints/flags differ')
            if observed!=set(expected_methods):raise ValueError('Original method inventory incomplete')
            field_map={f"0x{f['token']:08X}":f for f in owner['fields']};observed=set()
            for f in t['fields']:
                token=f['originalToken']
                if token not in field_map or token in observed:raise ValueError('Original field token inventory differs')
                observed.add(token);row=field_map[token];name=row['name']if is_original else legal(row['name'])
                if f['name']!=name or f['type']!=type_name(row['typeContract'])or f['flags']!=int(row['typeContract']['attrs'],16):raise ValueError('Native field token/owner/name/type/flags differs')
            if observed!=set(field_map):raise ValueError('Original field inventory incomplete')
    representations=normalize_iterator_attribute(original,True)+normalize_iterator_attribute(recovered,False)
    for record in (original,recovered):
        record['types'].sort(key=lambda t:t['originalToken'])
        for t in record['types']:t['methods'].sort(key=lambda m:m['originalToken'])
    move=next(m for t in original['types']for m in t['methods']if m['originalToken']=='0x060018A0')
    move['signature']=move['signature'].replace('::MoveNext(', '::System.Collections.IEnumerator.MoveNext(')
    if shape(original['types'])!=shape(recovered['types']):raise ValueError('Strict original/source declaration comparison differs')
    counts={'types':len(original['types']),'methods':sum(len(t['methods'])for t in original['types']),'fields':sum(len(t['fields'])for t in original['types'])}
    if counts!={'types':4,'methods':27,'fields':11}:raise ValueError('Selected declaration counts differ')
    return representations,counts


def validate_source(native,texts):
    for rid,(name,expected)in BODIES.items():
        token=0x06000000|rid;text=texts[name];a,start,end=member_body(text,token);lines=text[start+1:end-1].strip().splitlines()
        method=next(m for t in native['declarations']for m in t['methods']if m['token']==token)
        rva=re.search(r'RVA = "(0x[0-9A-Fa-f]+)"',text[a:start])
        entries={int(b['ownerEntryVA'],16)-0x180000000 for b in native['nativeBodies']if method['methodIndex']in b['methodIndices']}
        if method['genericContainerIndex']<0:
            if not rva or int(rva[1],16)not in entries:raise ValueError('Original source Address RVA/native entry differs')
        elif rva:raise ValueError('Unregistered source generic Address annotation was invented')
        if [l.strip()for l in lines[:2]]!=[f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.',f'// Evidence: {PROOF}.']or normalized('\n'.join(lines[2:]))!=normalized(expected):raise ValueError('Reviewed source/provenance differs: '+hex(token))
    text=texts['FeatureProfileBase'];_,start,end=member_body(text,0x06001865);lines=text[start+1:end-1].strip().splitlines()
    if [l.strip()for l in lines[:2]]!=['// Reimplemented token=0x06001865 nativeRVA=0x765DD0.','// Evidence: evidence/renderstack-leaf-accessors-recovery.json.']or normalized('\n'.join(lines[2:]))!=normalized('return this._cameraPurpose;'):raise ValueError('Retained prior leaf changed')
    for name,text in texts.items():
        expected={f"0x{f['token']:08X}":legal(f['name'])for t in native['declarations']if (t['name']in ('FeatureSet','<CreateRenderers>d__12')and name=='FeatureSet')or t['name']==name for f in t['fields']}
        if source_fields(text)!=expected:raise ValueError('Source field token/identifier association differs')
        for declaration in native['declarations']:
            if declaration['name']not in (name,'<CreateRenderers>d__12')or(declaration['name']=='<CreateRenderers>d__12'and name!='FeatureSet'):continue
            for f in declaration['fields']:
                match=re.search(r'\[Token\(Token = "0x'+format(f['token'],'X')+r'"\)\]([\s\S]*?)(?=\[Token\(|$)',text)
                offset=re.search(r'FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)',match[1])if match else None
                if not offset or int(offset[1],16)!=f['nativeOffset']:raise ValueError('Source field-offset annotation differs from native registration')
        if 'UNRECOVERED IL2CPP BODY'in text:raise ValueError('Selected concrete body unresolved')


def range_guard(native):
    binary=Path(native['binary']['path']).read_bytes();metadata=Path(native['metadata']['path']).read_bytes()
    if hashlib.sha256(binary).hexdigest()!=native['binary']['sha256']or hashlib.sha256(metadata).hexdigest()!=native['metadata']['sha256']:raise ValueError('Original binary/metadata identity differs')
    for name in ['retainedNativeAnalysis','retainedSupportAnalysis','retainedCallBindings']:
        row=native[name]
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Retained native file identity differs')
    bodies=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text());support=json.loads(Path(native['retainedSupportAnalysis']['path']).read_text())
    validate_fragments(bodies,{int(r['targetVA'],16)for r in native['externalTailTransfers']});validate_fragments(support)
    raw_count=0
    for row in bodies+support+native['ehNativeBodies']+native['noNormalReturnHelpers']+native['internalCallBindings']['nativeWrapperRegions']:
        raw=bytes.fromhex(row['bytesHex']);offset=row['fileOffset']
        if len(raw)!=int(row['endExclusive'],16)-int(row['va'],16)or binary[offset:offset+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=row['sha256']:raise ValueError('Native body byte range/hash differs')
        raw_count+=1
    for mapping in native['genericRegistrations']:
        for offset_key,hex_key in [('genericMappingFileOffset','genericMappingBytesHex'),('methodSpecFileOffset','methodSpecBytesHex'),('genericPointerFileOffset','genericPointerBytesHex')]:
            raw=bytes.fromhex(mapping[hex_key]);offset=mapping[offset_key]
            if binary[offset:offset+len(raw)]!=raw:raise ValueError('Original generic registration/spec/pointer range differs')
            raw_count+=1
    for row in native['iteratorInterfaceDispatch']:
        for offset_key,hex_key in [('vtableMetadataFileOffset','vtableBytesHex'),('interfaceOffsetMetadataFileOffset','interfaceOffsetBytesHex')]:
            raw=bytes.fromhex(row[hex_key]);offset=row[offset_key]
            if metadata[offset:offset+len(raw)]!=raw:raise ValueError('Original iterator interface/vtable metadata range differs')
            raw_count+=1
    for eh in native['ehRecords']:
        for row in eh['rawRegions']:
            raw=bytes.fromhex(row['bytesHex']);offset=row['fileOffset']
            if binary[offset:offset+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=row['sha256']:raise ValueError('FH4 raw metadata range differs')
            raw_count+=1
    for declaration in native['declarations']:
        table=declaration['fieldOffsetTableEvidence'];raw=bytes.fromhex(table['registrationPointerBytesHex']);offset=table['registrationPointerFileOffset']
        if binary[offset:offset+8]!=raw:raise ValueError('Original field table registration differs')
        if'fileOffset'in table:
            raw=bytes.fromhex(table['bytesHex']);offset=table['fileOffset']
            if binary[offset:offset+len(raw)]!=raw or hashlib.sha256(raw).hexdigest()!=table['sha256']:raise ValueError('Original field-offset bytes differ')
        for fragment in bodies:
            for mapping in fragment['mappings']:
                if'pointerFileOffset'in mapping and struct.unpack_from('<Q',binary,mapping['pointerFileOffset'])[0]!=int(mapping['nativeVA'],16):raise ValueError('Original method module pointer differs')
    return bodies,support,raw_count


def negatives(original,recovered,native,texts,bodies):
    passed=[]
    def rejects(label,fn):
        try:fn()
        except (ValueError,KeyError,IndexError):passed.append(label);return
        raise ValueError('Negative guard accepted '+label)
    def member(record,token):return next(m for t in record['types']for m in t['methods']if m['originalToken']==token)
    for label,change in [
        ('private final virtual MoveNext flags',lambda r:member(r,'0x060018A0').__setitem__('flags',0x81)),
        ('MoveNext explicit-interface name',lambda r:member(r,'0x060018A0').__setitem__('signature',member(r,'0x060018A0')['signature'].replace('System.Collections.IEnumerator.MoveNext','MoveNext'))),
        ('generic reference constraint',lambda r:member(r,'0x06001897')['genericParameters'][0].__setitem__('flags',0)),
        ('method token association',lambda r:member(r,'0x06001897').__setitem__('originalToken','0x06001898')),
        ('type flags',lambda r:r['types'][0].__setitem__('flags',r['types'][0]['flags']^0x100000)),
        ('field token association',lambda r:next(t for t in r['types']if t['fields'])['fields'][0].__setitem__('originalToken','0x04001889')),
        ('iterator attribute blob',lambda r:member(r,'0x0600189D')['attributes'].__setitem__(0,member(r,'0x0600189D')['attributes'][0]+'AA')),
        ('iterator MethodImpl target',lambda r:member(r,'0x060018A0').__setitem__('overrides',[])),
        ('parameter name',lambda r:member(r,'0x06001896')['parameters'][0].__setitem__('name','changed')),
    ]:
        changed=copy.deepcopy(recovered);change(changed);rejects(label,lambda:compare_contracts(original,changed,native))
    changed=dict(texts);changed['FeatureSet']=changed['FeatureSet'].replace('RVA = "0x4A76A40"','RVA = "0x4A76A80"');rejects('source native Address RVA',lambda:validate_source(native,changed))
    changed=dict(texts);changed['FeatureSet']=changed['FeatureSet'].replace('Offset = "0x10"','Offset = "0x20"');rejects('source native field offset',lambda:validate_source(native,changed))
    changed=dict(texts);changed['FeatureSet']=changed['FeatureSet'].replace('_cache.Add(typeof(T), result);','_cache[typeof(T)] = result;');rejects('cache add overwrite edit',lambda:validate_source(native,changed))
    changed=dict(texts);changed['FeatureSet']=changed['FeatureSet'].replace('_003C_003E7__wrap1 = default;','');rejects('iterator exhaustion field-clear edit',lambda:validate_source(native,changed))
    changed=dict(texts);changed['FeatureSet']=changed['FeatureSet'].replace('0x4001885','FIELD_SWAP').replace('0x4001886','0x4001885').replace('FIELD_SWAP','0x4001886');rejects('source field token swap',lambda:validate_source(native,changed))
    truncated=copy.deepcopy(bodies);next(b for b in truncated if len(b['instructions'])>1)['instructions'].pop(0)
    rejects('missing CFG instruction',lambda:validate_fragments(truncated,{int(r['targetVA'],16)for r in native['externalTailTransfers']}))
    return {'status':'passed','guards':passed,'scope':'Read-only in-memory negative controls with independent fresh copies; no source or native bytes mutated.'}
