"""Bind actual tone-mapping SDK/game member references to original Cecil/native declarations."""
import hashlib,json,subprocess
from pathlib import Path
from inspect_buffers_recovery import identity
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent

def api_type_name(contract,positional=False):
    kind=contract['kind']
    if kind in {'VAR','MVAR'}:name=('!!'if kind=='MVAR'else '!')+str(contract['genericParameterNumber'])if positional else contract['name']
    elif kind=='GENERICINST':name=api_type_name(contract['definition'],positional)+'<'+','.join(api_type_name(v,positional)for v in contract['arguments'])+'>'
    elif kind=='PTR':name=api_type_name(contract['element'],positional)+'*'
    elif kind=='SZARRAY':name=api_type_name(contract['element'],positional)+'[]'
    elif 'declaringType'in contract:name=api_type_name(contract['declaringType'],positional)+'/'+contract['name']
    elif 'name'in contract:name=(contract.get('namespace','')+'.'if contract.get('namespace')else '')+contract['name']
    else:raise ValueError('Unbound external API type contract')
    return name+('&'if contract.get('byref')else '')


def check_apis(native,path):
    """Bind every actual Color method-reference call to original SDK/game APIs."""
    path=Path(path);raw=path.read_bytes();input_id=identity(path)
    if hashlib.sha256(raw).hexdigest()!=input_id['sha256']:raise ValueError('Required API JSON changed during consumption')
    required=json.loads(raw.decode('utf-8-sig'))
    if required['status']!='passed'or required['requiredApisDerivedFromActualGameIL']is not True or required['actualSourceOwnerMethodCount']!=67 or required['actualSourceOwnerCount']!=10:
        raise ValueError('Actual-source required tone-mapping API inspection is incomplete')
    rows=required['apis'];bindings=[];seen=set();seen_calls=set();parameter_indices=set()
    callers={f"0x{m['token']:08X}":api_type_name(m['returnTypeContract'])+' '+t['logicalTypeName']+'::'+m['name']+'('+','.join(api_type_name(p['typeContract'])for p in m['parameters'])+')'for t in native['declarations']for m in t['methods']}
    if len(rows)!=62:raise ValueError('Exact62 tone-mapping required API inventory differs')
    if not rows:raise ValueError('Actual-source tone-mapping API inventory is empty')
    def generic_shape(g):return[{'name':p['name'],'flags':p['flags'],'constraints':[api_type_name(c)for c in p['constraints']]}for p in g]
    for row in rows:
        key=row['image'],int(row['originalToken'],16)
        if key in seen:raise ValueError('Duplicate independent original API token')
        seen.add(key)
        matches=[a for a in native['externalApiContracts']if(a['image'],a['token'])==key]
        if len(matches)!=1:raise ValueError('Independent SDK/game API original image/token binding absent or ambiguous')
        api=matches[0]
        if any(p['parameterIndex']!=api['parameterStart']+index for index,p in enumerate(api['parameters'])):raise ValueError('Original SDK/game parameter index is not bound to its method parameterStart')
        signature=api_type_name(api['returnTypeContract'])+' '+api['owner']+'::'+api['name']+'('+','.join(api_type_name(p['typeContract'])for p in api['parameters'])+')'
        reference_signature=api_type_name(api['returnTypeContract'],True)+' '+api['owner']+'::'+api['name']+'('+','.join(api_type_name(p['typeContract'],True)for p in api['parameters'])+')'
        parameter_indices.update(p['parameterIndex']for p in api['parameters'])
        parameters=[{'name':p['name'],'type':api_type_name(p['typeContract']),'flags':int(p['typeContract']['attrs'],16),'hasConstant':False,'constant':None}for p in api['parameters']]
        if row['owner']!=api['owner']or row['originalSignature']!=signature or row['requiredSignature']!=reference_signature or row['returnType']!=api_type_name(api['returnTypeContract'])or row['flags']!=api['flags']or row['implementationFlags']!=api['iflags']or row['hasThis']!=not_static(api['flags'])or row['parameters']!=parameters or row['genericParameters']!=generic_shape(api['genericParameters'])or row['declaringTypeGenericParameters']!=generic_shape(api['declaringTypeGenericParameters'])or row['declaringTypeFlags']!=api['declaringTypeFlags'] or not row['requiredSourceCalls']or (api['flags']&7!=6 and (api['image'],api['token'],api['flags']&7)not in{('RenderStack.dll',0x060019D3,3),('RenderStack.dll',0x0600186C,4),('RenderStack.dll',0x060012AC,3)}):
            raise ValueError('Original SDK/game API signature/owner/flags/constraints differs: '+row['originalSignature'])
        for call in row['requiredSourceCalls']:
            if call['callerOriginalToken']not in callers or call['callerSignature']!=callers[call['callerOriginalToken']]or not isinstance(call['ilOffset'],int)or call['ilOffset']<0 or not call['callSignature']:raise ValueError('Required API caller native token/owner/signature differs')
            site=(call['callerOriginalToken'],call['ilOffset'])
            if site in seen_calls:raise ValueError('Required API IL call site has multiple owners')
            seen_calls.add(site)
        bindings.append({'image':row['image'],'originalToken':row['originalToken'],'methodIndex':api['methodIndex'],'signature':signature,'sourceCalls':row['requiredSourceCalls'],'nativeEntry':{'va':api['nativeVA'],'pointerFileOffset':api['pointerFileOffset'],'pointerBytesHex':api['pointerBytesHex']}})
    default_rows=[row for row in native['externalApiParameterDefaultRows']if row['parameterIndex']in parameter_indices]
    if len(parameter_indices)!=95 or default_rows or any(p['flags']&0x1010 for row in rows for p in row['parameters']):raise ValueError('Exact95 required API parameters have unexpected original optional/default contract')
    if identity(path)['sha256']!=input_id['sha256']:raise ValueError('Required API JSON changed during guard')
    return {'status':'passed','requiredApiCount':len(rows),'requiredApiEvidence':input_id,'bindings':bindings,
        'originalParameterDefaults':{'parameterCount':95,'parameterIndices':sorted(parameter_indices),'cecilConstants':0,'metadataDefaultRows':default_rows},
        'scope':'Every method reference in actual tone-mapping IL resolves to an independently inspected original SDK/game API with exact token/image/owner/signature/instance shape/type and method generic constraints. All95 original parameters have no optional/default flags, Cecil constant or native default row. Engine/BCL/native implementations and fixture ABI/behavior equivalence are not claimed.'}


def not_static(flags):
    return not bool(flags&0x10)


def collect_required_apis(assembly_path,output_directory,native):
    assembly=Path(assembly_path).resolve();out=Path(output_directory).resolve();out.mkdir(parents=True,exist_ok=True)
    script=Path(__file__).with_suffix('.ps1');target=out/'required-apis.json';native_path=ROOT/'evidence/renderstack-tone-mapping-native.json'
    cecil=GAME/'SPT_Runtime/Mono.Cecil.dll';original=GAME/'IL2CPP Dump/DummyDll'
    native_identity=identity(native_path);native_bytes=native_path.read_bytes()
    if hashlib.sha256(native_bytes).hexdigest()!=native_identity['sha256']or json.loads(native_bytes.decode('utf-8-sig'))!=native:raise ValueError('Tone API native evidence changed before consumption')
    before=[identity(p)for p in [Path(__file__),script,assembly,cecil,native_path]+[original/name for name in ['RenderStack.dll','UnityEngine.CoreModule.dll','mscorlib.dll']]]
    result=subprocess.run(['pwsh','-NoProfile','-File',str(script),'-CecilPath',str(cecil),'-AssemblyPath',str(assembly),'-OriginalDirectory',str(original),'-OutputPath',str(target)],cwd=ROOT,capture_output=True,text=True,timeout=180)
    (out/'required-apis.log').write_text(result.stdout+result.stderr,encoding='utf-8',newline='\n')
    if result.returncode:raise ValueError('Independent tone-mapping required API read failed:\n'+result.stdout+result.stderr)
    evidence=check_apis(native,target)
    for row in before:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Tone-mapping API input changed during consumption: '+row['path'])
    return{**evidence,'reader':identity(script),'inputs':before}


def negative_controls(native,api_path,output_directory):
    """Fresh-copy API/math/texture rejection controls for the primary publisher."""
    import copy
    from inspect_renderstack_tone_mapping_math import check_math,check_texture_bridge,consume
    out=Path(output_directory);out.mkdir(parents=True,exist_ok=True);required=json.loads(Path(api_path).read_text(encoding='utf-8-sig'));passed=[]
    def rejects(label,action):
        try:action()
        except(ValueError,KeyError,IndexError,StopIteration,struct_error):passed.append(label);return
        raise ValueError('Tone API/math rejection control accepted '+label)
    from struct import error as struct_error
    for label,change in[
        ('invented tone SDK signature',lambda r:r['apis'][0].__setitem__('originalSignature','System.Void UnityEngine.Texture2D::InventedDispose()')),
        ('tone SDK visibility flags',lambda r:r['apis'][0].__setitem__('flags',0)),
        ('tone SDK caller token owner',lambda r:r['apis'][0]['requiredSourceCalls'][0].__setitem__('callerOriginalToken','0x06000000')),
        ('tone SDK parameter constant',lambda r:next(p for a in r['apis']for p in a['parameters']).__setitem__('hasConstant',True)),
    ]:
        mutated=copy.deepcopy(required);change(mutated);path=out/(label.replace(' ','-')+'.json');path.write_text(json.dumps(mutated)+'\n',encoding='utf-8',newline='\n');rejects(label,lambda:check_apis(native,path))
    for label,change,guard in[
        ('tone numeric lookup table bytes',lambda r:r['mathBoundaries']['lookupTables'][0].__setitem__('bytesHex','00'*512),check_math),
        ('tone numeric lookup table bound',lambda r:r['mathBoundaries']['lookupTables'][0].__setitem__('elementCount',65),check_math),
        ('tone float compiler-helper identity',lambda r:r['mathBoundaries']['observedHelperEntries'].__setitem__('0x1806B51F0','registered double Exp alias'),check_math),
        ('tone texture bool instead of int mip API',lambda r:next(a for a in r['textureConstructorBridge']['apis']if a['methodIndex']==151289)['parameters'][3]['typeContract'].__setitem__('name','Boolean'),check_texture_bridge),
    ]:
        mutated=copy.deepcopy(native);change(mutated);rejects(label,lambda:guard(mutated))
    mutated=copy.deepcopy(native['registration']);mutated['sha256']='0'*64;rejects('tone consumed artifact identity',lambda:consume(mutated))
    mutated=copy.deepcopy(native);api=next(a for a in mutated['externalApiContracts']if (a['image'],a['originalToken'])in {(a['image'],a['originalToken'])for a in required['apis']}and a['parameters']);mutated['externalApiParameterDefaultRows'].append({'parameterIndex':api['parameters'][0]['parameterIndex'],'dataIndex':-1,'typeIndex':api['parameters'][0]['typeIndex']});rejects('tone native SDK default row',lambda:check_apis(mutated,api_path))
    return{'status':'passed','guards':passed,'scope':'Independent fresh in-memory native/math/texture copies and separate temporary API JSON only. No original source, binary, metadata, consumed artifact or current proof is mutated.'}


if __name__=='__main__':
    import sys
    native=json.loads((ROOT/'evidence/renderstack-tone-mapping-native.json').read_text())
    assembly=ROOT/'out/managed/VerifyRenderStackToneMapping/Release/net9.0/GameAssembly.RenderStackToneMapping.Verification.dll'
    result=collect_required_apis(assembly,ROOT/'out/renderstack-tone-mapping/final',native)
    print(json.dumps({'status':result['status'],'requiredApiCount':result['requiredApiCount']}))
