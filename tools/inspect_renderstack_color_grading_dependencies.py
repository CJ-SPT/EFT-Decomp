"""Original color-grading SDK/game declarations, layouts and numeric boundaries."""
import hashlib,json,struct
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import decode
from inspect_type_contracts import constant_value,compressed_int
from inspect_renderstack_camera_resources_dependencies import close_icall_wrapper_regions
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
EXTERNAL_API_OWNERS={'RenderStackStructure.Core.VolumeValue`1/Normalizer', 'UnityEngine.Material', 'UnityEngine.AnimationCurve', 'RenderStackStructure.ImageEffects.ColorCorrectionStructure.RgbCurves', 'UnityEngine.Shader', 'RenderStackStructure.Utils.RenderStackUtils', 'RenderStackStructure.Core.ImageEffectContext', 'UnityEngine.MaterialPropertyBlock', 'UnityEngine.Rendering.RenderTargetIdentifier', 'System.ArgumentOutOfRangeException', 'UnityEngine.Object', 'RenderStackStructure.Data.ImageEffectProfileBase', 'RenderStackStructure.Core.VolumeValue`1', 'UnityEngine.Texture2D', 'System.Action', 'UnityEngine.Vector3', 'UnityEngine.PropertyAttribute', 'UnityEngine.Texture', 'UnityEngine.Mathf', 'RenderStackStructure.Data.ImageEffectProfile`1', 'System.InvalidOperationException', 'System.Object', 'UnityEngine.Keyframe', 'System.Single', 'UnityEngine.Vector4', 'UnityEngine.Color'}

def metadata_record(contracts,table,index):
    section=contracts.meta['sections'][table];size=section['size']//section['count'];offset=section['offset']+index*size;raw=contracts.metadata[offset:offset+size]
    return {'table':table,'index':index,'metadataFileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest()}

def collect_external_apis(pe,contracts,enrich,generics):
    rows=[]
    for ti,owner in enumerate(contracts.tables['typeDefinitions']):
        name=api_type_name(enrich(contracts.describe_type(owner['byvalTypeIndex'])))
        if name not in EXTERNAL_API_OWNERS:continue
        image=contracts.meta['images'][owner['imageIndex']]['name'];module=contracts.modules.get(image)
        for mi in range(max(0,owner['methodStart']),owner['methodStart']+owner['method_count']):
            method=contracts.tables['methods'][mi]
            row={'methodIndex':mi,**method,'originalToken':f"0x{method['token']:08X}",'image':image,'owner':name,
                'declaringTypeFlags':owner['flags'],'declaringTypeGenericParameters':generics(owner['genericContainerIndex']),
                'declaringTypeRecord':metadata_record(contracts,'typeDefinitions',ti),'metadataMethodRecord':metadata_record(contracts,'methods',mi),
                'returnTypeContract':enrich(contracts.describe_type(method['returnType'])),
                'parameters':[{'parameterIndex':method['parameterStart']+index,**p,'typeContract':enrich(contracts.describe_type(p['typeIndex']))}for index,p in enumerate(method_parameters(contracts.tables['parameters'],method))],
                'genericParameters':generics(method['genericContainerIndex'])}
            slot=(method['token']&0xFFFFFF)-1
            if module and 0<=slot<module['methodPointerCount']:
                position=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)+slot*8
                row['nativeEntry']={'va':f'0x{pe.q(position):X}','pointerFileOffset':position,'pointerBytesHex':pe.data[position:position+8].hex()}
                row.update(nativeVA=f'0x{pe.q(position):X}',pointerFileOffset=position,pointerBytesHex=pe.data[position:position+8].hex())
            rows.append(row)
    if {row['owner']for row in rows}!=EXTERNAL_API_OWNERS:raise ValueError('Original external utility API owner inventory differs')
    return rows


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


def collect_api_defaults(contracts,apis):
    indices={p['parameterIndex']for api in apis for p in api['parameters']};section=contracts.meta['sections']['fieldAndParameterDefaultValueData'];data=contracts.metadata[section['offset']:section['offset']+section['size']];rows=[]
    for index,row in enumerate(contracts.tables['parameterDefaultValues']):
        if row['parameterIndex']not in indices:continue
        result={**row,'metadataRow':metadata_record(contracts,'parameterDefaultValues',index)}
        if row['dataIndex']==-1:result.update(value=None,rawBytes='',metadataFileOffset=None)
        else:
            kind=contracts.types[row['typeIndex']]['kind']
            if kind==0xE:
                length,start=compressed_int(data,row['dataIndex']);end=start+max(0,length);value=None if length<0 else data[start:end].decode('utf-8')
            else:value,end=constant_value(data,row['dataIndex'],kind)
            result.update(value=value,rawBytes=data[row['dataIndex']:end].hex(),metadataFileOffset=section['offset']+row['dataIndex'])
        rows.append(result)
    return rows


def collect_layouts(pe,contracts):
    names={'UnityEngine.Vector3','UnityEngine.Vector4','UnityEngine.Color','UnityEngine.Keyframe','UnityEngine.PropertyAttribute','UnityEngine.Mathf'};rows=[]
    for ti,t in enumerate(contracts.tables['typeDefinitions']):
        name=(t['namespace']+'.'if t['namespace']else'')+t['name']
        if name not in names:continue
        pointer_position=contracts.reg_fields['fieldOffsets']['offset']+ti*8;pointer=pe.q(pointer_position);position=pe.offset(pointer,t['field_count']*4)
        raw=pe.data[position:position+t['field_count']*4];fields=[]
        for local,fi in enumerate(range(t['fieldStart'],t['fieldStart']+t['field_count'])):
            field=contracts.tables['fields'][fi]
            fields.append({'fieldIndex':fi,**field,'typeContract':contracts.describe_type(field['typeIndex']),'nativeOffset':struct.unpack_from('<i',raw,local*4)[0],'metadataRecord':metadata_record(contracts,'fields',fi)})
        size_pointer_position=contracts.reg_fields['typeDefinitionsSizes']['offset']+ti*8;size_position=pe.offset(pe.q(size_pointer_position),16);size=pe.data[size_position:size_position+16]
        rows.append({'typeDefinitionIndex':ti,'name':name,'originalToken':f"0x{t['token']:08X}",'flags':t['flags'],'image':contracts.meta['images'][t['imageIndex']]['name'],'fields':fields,'typeRecord':metadata_record(contracts,'typeDefinitions',ti),
            'fieldOffsetTable':{'va':f'0x{pointer:X}','fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'registrationPointerFileOffset':pointer_position,'registrationPointerBytesHex':pe.data[pointer_position:pointer_position+8].hex()},
            'sizeRecord':{'fileOffset':size_position,'bytesHex':size.hex(),'sha256':hashlib.sha256(size).hexdigest(),'registrationPointerFileOffset':size_pointer_position,'registrationPointerBytesHex':pe.data[size_pointer_position:size_pointer_position+8].hex()}})
    if{row['name']for row in rows}!=names:raise ValueError('Exact original color-grading SDK layout inventory differs')
    return rows


def collect_numeric(pe,apis,output,iced):
    selected=[]
    for api in apis:
        owner,name=api['owner'],api['name'];parameters=[api_type_name(p['typeContract'])for p in api['parameters']]
        wanted=(owner=='UnityEngine.Mathf'and(name=='.cctor'or name=='Approximately'or name=='Max'and parameters==['System.Single','System.Single']or name=='Clamp'and parameters==['System.Single']*3))or(owner=='System.Single'and(name=='GetHashCode'or name=='Equals'and parameters==['System.Single']))or(owner=='UnityEngine.Vector4'and(name in{'.cctor','get_zero','op_Equality'}or name=='Equals'and parameters==['UnityEngine.Vector4']))or(owner=='UnityEngine.Color'and(name=='get_white'or name=='Equals'and parameters==['UnityEngine.Color']))or(owner=='UnityEngine.PropertyAttribute'and name=='.ctor'and not parameters)
        if wanted:selected.append(api)
    entries=sorted({0x180898720,0x1826C7EC0}|{int(api['nativeVA'],16)for api in selected});initial=[];closed=[];readers=[];constants=[];seen=set()
    for entry in entries:
        region=pe.function(entry)
        if region and region[0]!=entry:raise ValueError('Original numeric dependency is not an exact pdata entry')
        if not region:
            position=pe.offset(entry,4096);size=pe.data[position:position+4096].find(b'\xcc\xcc')
            if size<0:raise ValueError('Original numeric leaf lacks bounded padding')
            region=(entry,entry+size,0)
        begin,end,unwind=region;position=pe.offset(begin,end-begin);raw=pe.data[position:position+end-begin]
        jobs,_,reader=decode(pe,[region],Path(output)/f'{entry:X}',iced);readers.append(identity(reader))
        row={'va':f'0x{begin:X}','ownerEntryVA':f'0x{entry:X}','endExclusive':f'0x{end:X}','fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':jobs[0]['instructions'],'methods':[]}
        if unwind:
            u=pe.offset(unwind,4);vf,_,count,_=pe.data[u:u+4];length=4+((count+1)//2)*4+(12 if vf>>3&4 else 4 if vf>>3&3 else 0)
            row.update(unwindFileOffset=u,unwindBytesHex=pe.data[u:u+length].hex(),unwindVA=f'0x{unwind:X}')
        initial.append(row);regions,decoder=close_numeric_regions(pe,region,Path(output)/f'closed-{entry:X}',iced);readers.append(decoder);closed+=regions
        for body in regions:
            for instruction in body['instructions']:
                address=instruction.get('memoryAddress')
                if not address or address in seen:continue
                try:position=pe.offset(address,16)
                except ValueError:continue
                value=pe.data[position:position+16];seen.add(address)
                constants.append({'va':f'0x{address:X}','fileOffset':position,'bytesHex':value.hex(),'sha256':hashlib.sha256(value).hexdigest(),'ownerEntryVA':f'0x{entry:X}','referenceVA':f"0x{instruction['address']:X}",'instruction':instruction['text'],'scope':'Original sixteen-byte RIP operand context; literal/static-field/class-init/global roles remain explicit in the instruction.'})
    return{'apis':selected,'initialRegions':initial,'nativeRegions':closed,'dataConstants':constants,'decoderInputs':readers,'scope':'Exact original public numeric/BCL equality/hash/zero/white and attribute-base declarations, registered module entries and unregistered Approximately primitive, with complete local branch closure and retained class-init/RIP context. Original engine runtime, FP environment and CLR internals remain external; none executes.'}


def close_numeric_regions(pe,initial,output,iced):
    owner=initial[0];containers={owner:initial}
    for _ in range(32):
        jobs,_,reader=decode(pe,list(containers.values()),output,iced);code={i['address']:i for j in jobs for i in j['instructions']};seen=set();pending=[owner];missing=set()
        while pending:
            address=pending.pop()
            if address in seen:continue
            if address not in code:missing.add(address);continue
            seen.add(address);i=code[address];flow=i['flow']
            if flow in{'ConditionalBranch','UnconditionalBranch'}:pending.append(i['nearTarget'])
            if flow not in{'Return','IndirectBranch','UnconditionalBranch','Interrupt','Exception'}and not(flow=='Call'and i.get('nearTarget')==0x1805D3C70):pending.append(address+i['length'])
        if not missing:break
        added=False
        for address in sorted(missing):
            region=pe.function(address)
            if region is None:
                position=pe.offset(address,4096);size=pe.data[position:position+4096].find(b'\xcc\xcc')
                if size<0:raise ValueError('Original numeric target has no pdata or bounded leaf extent')
                region=(address,address+size,0)
            if region[0]not in containers:containers[region[0]]=region;added=True
        if not added:raise ValueError('Original numeric CFG target is not instruction aligned')
    else:raise ValueError('Original numeric CFG did not close')
    runs=[]
    for address in sorted(seen):
        if not runs or address!=runs[-1][-1]+code[runs[-1][-1]]['length']:runs.append([])
        runs[-1].append(address)
    rows=[]
    for run in runs:
        begin=run[0];end=run[-1]+code[run[-1]]['length'];position=pe.offset(begin,end-begin);raw=pe.data[position:position+end-begin]
        rows.append({'va':f'0x{begin:X}','ownerEntryVA':f'0x{owner:X}','endExclusive':f'0x{end:X}','fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':[code[a]for a in run],'methods':[]})
    return rows,identity(reader)
