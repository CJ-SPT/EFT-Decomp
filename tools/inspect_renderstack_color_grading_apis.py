"""Bind actual color-grading SDK/game member references to original Cecil/native declarations."""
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
    if required['status']!='passed'or required['requiredApisDerivedFromActualGameIL']is not True or required['actualSourceOwnerMethodCount']!=51 or required['actualSourceOwnerCount']!=8:
        raise ValueError('Actual-source required color-grading API inspection is incomplete')
    rows=required['apis'];bindings=[];seen=set();seen_calls=set();parameter_indices=set()
    callers={f"0x{m['token']:08X}":api_type_name(m['returnTypeContract'])+' '+t['logicalTypeName']+'::'+m['name']+'('+','.join(api_type_name(p['typeContract'])for p in m['parameters'])+')'for t in native['declarations']for m in t['methods']}
    if len(rows)!=70:raise ValueError('Exact70 color-grading required API inventory differs')
    if not rows:raise ValueError('Actual-source color-grading API inventory is empty')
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
        parameters=[]
        for p in api['parameters']:
            default=next((d for d in native['externalApiParameterDefaultRows']if d['parameterIndex']==p['parameterIndex']),None)
            has_constant=default is not None;value=default['value']if default else None
            if (api['image'],api['token'],p['name'])==('RenderStack.dll',0x0600129E,'prop'):
                if not default or default['dataIndex']!=-1 or value is not None:raise ValueError('Exact original known-null procedural property default differs')
                has_constant=False
            parameters.append({'name':p['name'],'type':api_type_name(p['typeContract']),'flags':int(p['typeContract']['attrs'],16),'hasConstant':has_constant,'constant':value})
        if row['owner']!=api['owner']or row['originalSignature']!=signature or row['requiredSignature']!=reference_signature or row['returnType']!=api_type_name(api['returnTypeContract'])or row['flags']!=api['flags']or row['implementationFlags']!=api['iflags']or row['hasThis']!=not_static(api['flags'])or row['parameters']!=parameters or row['genericParameters']!=generic_shape(api['genericParameters'])or row['declaringTypeGenericParameters']!=generic_shape(api['declaringTypeGenericParameters'])or row['declaringTypeFlags']!=api['declaringTypeFlags'] or not row['requiredSourceCalls']or (api['flags']&7!=6 and (api['image'],api['token'],api['flags']&7)not in{('RenderStack.dll',0x060019D3,3),('RenderStack.dll',0x0600186C,4),('UnityEngine.CoreModule.dll',0x06000D07,4)}):
            raise ValueError('Original SDK/game API signature/owner/flags/constraints differs: '+row['originalSignature'])
        for call in row['requiredSourceCalls']:
            if call['callerOriginalToken']not in callers or call['callerSignature']!=callers[call['callerOriginalToken']]or not isinstance(call['ilOffset'],int)or call['ilOffset']<0 or not call['callSignature']:raise ValueError('Required API caller native token/owner/signature differs')
            site=(call['callerOriginalToken'],call['ilOffset'])
            if site in seen_calls:raise ValueError('Required API IL call site has multiple owners')
            seen_calls.add(site)
        bindings.append({'image':row['image'],'originalToken':row['originalToken'],'methodIndex':api['methodIndex'],'signature':signature,'sourceCalls':row['requiredSourceCalls'],'nativeEntry':{'va':api['nativeVA'],'pointerFileOffset':api['pointerFileOffset'],'pointerBytesHex':api['pointerBytesHex']}})
    default_rows=[row for row in native['externalApiParameterDefaultRows']if row['parameterIndex']in parameter_indices]
    expected_defaults={('RenderStack.dll','0x0600129E','drawPass'):(True,0),('RenderStack.dll','0x0600129E','prop'):(False,None)}
    actual_defaults={(row['image'],row['originalToken'],p['name']):(p['hasConstant'],p['constant'])for row in rows for p in row['parameters']if p['flags']&0x1010}
    if actual_defaults!=expected_defaults or len(default_rows)!=2:raise ValueError('Exact original SDK/game optional/default inventory differs')
    field_bindings=check_fields(native,required,callers,seen_calls)
    if identity(path)['sha256']!=input_id['sha256']:raise ValueError('Required API JSON changed during guard')
    return {'status':'passed','requiredApiCount':len(rows),'requiredApiEvidence':input_id,'bindings':bindings,'fieldBindings':field_bindings,
        'originalParameterDefaults':{'parameterCount':len(parameter_indices),'parameterIndices':sorted(parameter_indices),'cecilConstants':1,'exactMissingNullConstantRepair':{'image':'RenderStack.dll','methodToken':'0x0600129E','parameter':'prop','flags':0x1010,'nativeDefault':None},'metadataDefaultRows':default_rows},
        'scope':'Every method reference in actual color-grading IL resolves to an independently inspected original SDK/game API with exact token/image/owner/signature/instance shape/type and method generic constraints. Two original procedural-Blit defaults retain exact flags, scalar zero and native known-null row; only the exact original DummyDLL missing null Constant is recorded as a representation exception. Ten actual SDK field references bind original field owner/name/type/flags/layout. Engine/BCL/native implementations and fixture ABI/behavior equivalence are not claimed.'}


def not_static(flags):
    return not bool(flags&0x10)


def check_fields(native,required,callers,seen_calls):
    rows=required['fields'];bindings=[]
    if len(rows)!=10:raise ValueError('Exact ten SDK public float field references differ')
    seen=set()
    for row in rows:
        key=(row['image'],row['originalToken'])
        if key in seen:raise ValueError('Duplicate original SDK field identity')
        seen.add(key)
        layout=next(t for t in native['externalLayouts']if t['name']==row['owner'])
        field=next(f for f in layout['fields']if f['token']==int(row['originalToken'],16))
        flags=int(field['typeContract']['attrs'],16);signature=api_type_name(field['typeContract'])+' '+layout['name']+'::'+field['name']
        if row['image']!=layout['image']or row['originalSignature']!=signature or row['flags']!=flags or row['type']!=api_type_name(field['typeContract'])or row['hasConstant']or row['constant']is not None or flags&7!=6 or not row['requiredSourceCalls']:raise ValueError('Original SDK public field declaration differs')
        for site in row['requiredSourceCalls']:
            if site['callerOriginalToken']not in callers or site['callerSignature']!=callers[site['callerOriginalToken']]or site['fieldSignature']!=signature or site['opcode']!='ldfld'or not isinstance(site['ilOffset'],int)or site['ilOffset']<0:raise ValueError('Original SDK field caller/opcode/signature differs')
            location=(site['callerOriginalToken'],site['ilOffset'])
            if location in seen_calls:raise ValueError('SDK member IL location has multiple owners')
            seen_calls.add(location)
        bindings.append({'image':row['image'],'originalToken':row['originalToken'],'owner':layout['name'],'fieldIndex':field['fieldIndex'],'signature':signature,'nativeBoxedOffset':field['nativeOffset'],'sourceCalls':row['requiredSourceCalls']})
    return bindings


def collect_required_apis(assembly_path,output_directory,native):
    assembly=Path(assembly_path).resolve();out=Path(output_directory).resolve();out.mkdir(parents=True,exist_ok=True)
    script=Path(__file__).with_suffix('.ps1');target=out/'required-apis.json';native_path=ROOT/'evidence/renderstack-color-grading-native.json'
    cecil=GAME/'SPT_Runtime/Mono.Cecil.dll';original=GAME/'IL2CPP Dump/DummyDll'
    native_identity=identity(native_path);native_bytes=native_path.read_bytes()
    if hashlib.sha256(native_bytes).hexdigest()!=native_identity['sha256']or json.loads(native_bytes.decode('utf-8-sig'))!=native:raise ValueError('Color-grading API native evidence changed before consumption')
    before=[identity(p)for p in [Path(__file__),script,assembly,cecil,native_path]+[original/name for name in ['RenderStack.dll','UnityEngine.CoreModule.dll','mscorlib.dll']]]
    result=subprocess.run(['pwsh','-NoProfile','-File',str(script),'-CecilPath',str(cecil),'-AssemblyPath',str(assembly),'-OriginalDirectory',str(original),'-OutputPath',str(target)],cwd=ROOT,capture_output=True,text=True,timeout=180)
    (out/'required-apis.log').write_text(result.stdout+result.stderr,encoding='utf-8',newline='\n')
    if result.returncode:raise ValueError('Independent color-grading required API read failed:\n'+result.stdout+result.stderr)
    evidence=check_apis(native,target)
    for row in before:
        if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Tone-mapping API input changed during consumption: '+row['path'])
    return{**evidence,'reader':identity(script),'inputs':before}
