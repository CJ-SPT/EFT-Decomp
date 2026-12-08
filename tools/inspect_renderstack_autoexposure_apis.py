"""Bind actual autoexposure SDK/game member references to original Cecil/native declarations."""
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


def check_field_metadata(native,fields):
    from inspect_metadata107 import read_header,determine_widths,schemas,make_struct
    metadata=Path(native['metadata']['path']).read_bytes()
    if hashlib.sha256(metadata).hexdigest()!=native['metadata']['sha256']:raise ValueError('Original SDK field metadata changed')
    registration=json.loads(Path(native['registration']['path']).read_text(encoding='utf-8-sig'))
    sections=read_header(metadata);widths,_=determine_widths(sections,registration['metadataRegistrationCandidates'][0]['fields']['types']['count']);schema=schemas(widths)
    def row(table,index):
        decoder,names=make_struct(schema[table],widths);section=sections[table]
        if type(index)is not int or not 0<=index<section['count']or section['size']!=section['count']*decoder.size:raise ValueError('Original SDK field row index/stride differs')
        position=section['offset']+index*decoder.size;values=decoder.unpack_from(metadata,position)
        values={name:(-1 if kind.startswith('@')and value==(1<<(8*widths[kind[1:]]))-1 else value)for(name,kind),value in zip(names,values)}
        return values,position,metadata[position:position+decoder.size]
    def string(index):
        section=sections['strings'];start=section['offset']+index;end=metadata.find(b'\0',start,section['offset']+section['size'])
        if not 0<=index<section['size']or end<0:raise ValueError('Original SDK field name outside metadata')
        return metadata[start:end].decode('utf-8')
    bindings=[]
    for f in fields:
        current,position,raw=row('fields',f['fieldIndex']);record=f['fieldRecord']
        if any(f.get(k)!=v for k,v in current.items())or record['table']!='fields'or record['index']!=f['fieldIndex']or record['metadataFileOffset']!=position or record['bytesHex']!=raw.hex()or f['name']!=string(current['nameIndex'])or f['typeContract']['index']!=current['typeIndex']:raise ValueError('SDK field descriptor/token/name does not bind original field metadata row')
        record=f['declaringTypeRecord'];owner,position,raw=row('typeDefinitions',record['index'])
        if record['table']!='typeDefinitions'or record['metadataFileOffset']!=position or record['bytesHex']!=raw.hex()or not owner['fieldStart']<=f['fieldIndex']<owner['fieldStart']+owner['field_count']or f['owner']!=string(owner['namespaceIndex'])+'.'+string(owner['nameIndex']):raise ValueError('SDK field metadata row/declaring-type owner differs')
        bindings.append({'image':f['image'],'originalToken':f"0x{f['token']:08X}",'fieldIndex':f['fieldIndex'],'typeDefinitionIndex':record['index'],'typeIndex':current['typeIndex'],'owner':f['owner'],'name':f['name']})
    return bindings


def check_apis(native,path):
    """Bind every actual autoexposure method-reference call to original SDK/game APIs."""
    path=Path(path);raw=path.read_bytes();input_id=identity(path)
    if hashlib.sha256(raw).hexdigest()!=input_id['sha256']:raise ValueError('Required API JSON changed during consumption')
    required=json.loads(raw.decode('utf-8-sig'))
    if required['status']!='passed'or required['requiredApisDerivedFromActualGameIL']is not True or required['actualSourceOwnerMethodCount']!=20 or required['actualSourceOwnerCount']!=4:
        raise ValueError('Actual-source required autoexposure API inspection is incomplete')
    rows=required['apis'];bindings=[];seen=set();seen_calls=set();parameter_indices=set()
    callers={f"0x{m['token']:08X}":api_type_name(m['returnTypeContract'])+' '+t['logicalTypeName']+'::'+m['name']+'('+','.join(api_type_name(p['typeContract'])for p in m['parameters'])+')'for t in native['declarations']for m in t['methods']}
    if len(rows)!=45:raise ValueError('Exact45 actual-source autoexposure method APIs differ')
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
    if len(parameter_indices)!=58:raise ValueError('Exact58 original SDK/game parameters differ')
    default_rows=[row for row in native['externalApiParameterDefaultRows']if row['parameterIndex']in parameter_indices]
    if default_rows or any(p['flags']&0x1010 for row in rows for p in row['parameters']):raise ValueError('Required API parameters have unexpected original optional/default contract')
    if len(required['fields'])!=2 or len(native['externalFieldContracts'])!=2 or {f['name']for f in required['fields']}!={'x','y'} or {f['name']for f in native['externalFieldContracts']}!={'x','y'}:raise ValueError('Exact Vector2 x/y field inventory differs')
    metadata_fields=check_field_metadata(native,native['externalFieldContracts'])
    for field in required['fields']:
        f=next(f for f in native['externalFieldContracts']if f['name']==field['name'])
        if (f['owner'],f['name'],f['image'])!=('UnityEngine.Vector2',field['name'],'UnityEngine.CoreModule.dll')or f['name']not in{'x','y'}:raise ValueError('Canonical original Vector2 field owner/name differs')
        if (field['owner'],field['image'],field['originalToken'],field['type'],field['flags'],field['hasConstant'],field['constant'],field['signature'])!=(f['owner'],f['image'],f"0x{f['token']:08X}",api_type_name(f['typeContract']),int(f['typeContract']['attrs'],16),False,None,'System.Single UnityEngine.Vector2::'+f['name']) or not field['requiredSourceCalls']:raise ValueError('Exact independent original Vector2 field contract differs')
        for site in field['requiredSourceCalls']:
            if site['callerOriginalToken']not in callers or site['callerSignature']!=callers[site['callerOriginalToken']]or site['fieldSignature']!='System.Single UnityEngine.Vector2::'+f['name']or type(site['ilOffset'])is not int or site['ilOffset']<0:raise ValueError('Required Vector2 field caller binding differs')
    if identity(path)['sha256']!=input_id['sha256']:raise ValueError('Required API JSON changed during guard')
    return {'status':'passed','requiredApiCount':len(rows),'requiredApiEvidence':input_id,'bindings':bindings,'fieldBindings':required['fields'],'nativeFieldMetadataBindings':metadata_fields,
        'originalParameterDefaults':{'parameterCount':len(parameter_indices),'parameterIndices':sorted(parameter_indices),'cecilConstants':0,'metadataDefaultRows':default_rows},
        'scope':'Every method reference in actual autoexposure IL resolves to an independently inspected original SDK/game API with exact token/image/owner/signature/instance shape/type and method generic constraints. All selected original parameters have no optional/default flags, Cecil constant or native default row. Engine/BCL/native implementations and fixture ABI/behavior equivalence are not claimed.'}


def not_static(flags):
    return not bool(flags&0x10)


def collect_required_apis(assembly_path,output_directory,native):
    assembly=Path(assembly_path).resolve();out=Path(output_directory).resolve();out.mkdir(parents=True,exist_ok=True)
    script=Path(__file__).with_suffix('.ps1');target=out/'required-apis.json';native_path=ROOT/'evidence/renderstack-autoexposure-native.json'
    cecil=GAME/'SPT_Runtime/Mono.Cecil.dll';original=GAME/'IL2CPP Dump/DummyDll'
    native_identity=identity(native_path);native_bytes=native_path.read_bytes()
    if hashlib.sha256(native_bytes).hexdigest()!=native_identity['sha256']or json.dumps(json.loads(native_bytes.decode('utf-8-sig')),sort_keys=True)!=json.dumps(native,sort_keys=True):raise ValueError('Autoexposure API native evidence changed before consumption')
    before=[identity(p)for p in [Path(__file__),script,assembly,cecil,native_path]+[original/name for name in ['RenderStack.dll','UnityEngine.CoreModule.dll','mscorlib.dll']]]
    result=subprocess.run(['pwsh','-NoProfile','-File',str(script),'-CecilPath',str(cecil),'-AssemblyPath',str(assembly),'-OriginalDirectory',str(original),'-OutputPath',str(target)],cwd=ROOT,capture_output=True,text=True,timeout=180)
    (out/'required-apis.log').write_text(result.stdout+result.stderr,encoding='utf-8',newline='\n')
    if result.returncode:raise ValueError('Independent autoexposure required API read failed:\n'+result.stdout+result.stderr)
    evidence=check_apis(native,target)
    for row in before:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Autoexposure-mapping API input changed during consumption: '+row['path'])
    return{**evidence,'reader':identity(script),'inputs':before}
