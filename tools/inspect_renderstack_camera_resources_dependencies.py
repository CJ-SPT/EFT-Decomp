"""Offline camera math/layout, enum and original wrapper evidence."""
import hashlib
import struct
from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import decode
from inspect_type_contracts import constant_value


def close_icall_wrapper_regions(pe,icalls,out,iced):
    """Retain reachable split pdata regions for each original registered wrapper."""
    original={int(b['va'],16):b for b in icalls['nativeWrapperRegions']}
    containers={va:pe.function(va)for va in original}
    for _ in range(32):
        jobs,_,helper=decode(pe,list(containers.values()),out,iced)
        instructions={i['address']:i for job in jobs for i in job['instructions']};missing=set();reachable={}
        for seed in original:
            pending=[seed];seen=set()
            while pending:
                address=pending.pop()
                if address in seen:continue
                instruction=instructions.get(address)
                if instruction is None:missing.add(address);continue
                seen.add(address);flow=instruction['flow']
                if flow in('ConditionalBranch','UnconditionalBranch'):pending.append(instruction['nearTarget'])
                if flow not in('Return','IndirectBranch','UnconditionalBranch','Interrupt','Exception')and not(flow=='Call'and instruction.get('nearTarget')==0x1805D3C70):pending.append(address+instruction['length'])
            reachable[seed]=seen
        if not missing:break
        changed=False
        for target in sorted(missing):
            function=pe.function(target)
            if not function:
                offset=pe.offset(target,1024);padding=pe.data[offset:offset+1024].find(b'\xcc\xcc')
                if padding<0:raise ValueError('External helper graph lacks bounded pdata/padding')
                function=(target,target+padding,0)
            if function[0]not in containers:containers[function[0]]=function;changed=True
        if not changed or len(containers)>512:raise ValueError('External wrapper fragment traversal failed to close')
    else:raise ValueError('External wrapper fragment traversal exceeded bound')
    bodies=[]
    for seed,seen in reachable.items():
        runs=[]
        for address in sorted(seen):
            if not runs or address!=runs[-1][-1]+instructions[runs[-1][-1]]['length']:runs.append([])
            runs[-1].append(address)
        for run in runs:
            begin=run[0];end=run[-1]+instructions[run[-1]]['length'];offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
            bodies.append({'va':f'0x{begin:X}','ownerEntryVA':f'0x{seed:X}','fileOffset':offset,'endExclusive':f'0x{end:X}',
                'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':[instructions[a]for a in run],
                'methods':original[seed]['methods'],'scope':'Reachable original registered Unity wrapper fragment; identity/cache association evidence only, not external implementation recovery.'})
    icalls['nativeWrapperRegions']=bodies;icalls['completeWrapperDecoder']=identity(helper)


def bind_icall_cache_sites(bodies,icalls):
    """Fail closed on the exact observed resolver, null branch and cache store."""
    keys={int(row['va'],16)for row in icalls['keys']};sites=[];groups={}
    for body in bodies:
        owner=body.get('ownerEntryVA',body.get('va',body.get('nativeVA')))
        group=groups.setdefault(owner,{})
        for i in body['instructions']:group[i['address']]=i
    for owner,group in groups.items():
        instructions=[group[k]for k in sorted(group)]
        for index,instruction in enumerate(instructions):
            key=instruction.get('memoryAddress')
            if key not in keys or not instruction['text'].startswith('lea rcx,'):continue
            if index+4>=len(instructions)or instructions[index+1].get('nearTarget')!=0x1805DD390:continue
            test,branch,store=instructions[index+2:index+5]
            if test['text']!='test rax,rax'or branch['mnemonic']!='Je'or store['mnemonic']!='Mov'or store.get('op1Register')!='RAX'or 'memoryAddress'not in store:
                raise ValueError('ICALL resolver/null/cache-store sequence differs')
            cache=store['memoryAddress'];load=None
            for prior in reversed(instructions[:index]):
                if prior['flow']in('Call','IndirectCall'):break
                if prior.get('op0Register')in {'RAX','EAX','AX','AL','AH'}and prior['mnemonic']not in {'Test','Cmp'}:
                    if prior['mnemonic']=='Mov'and prior.get('memoryAddress')==cache:load=prior
                    break
            if load is None:raise ValueError('ICALL cache load/store identity does not close')
            jump=instructions[index-1]
            if jump['mnemonic']!='Jne':raise ValueError('ICALL cached branch differs')
            target=jump['nearTarget'];call=None
            for following in instructions:
                if following['address']<target:continue
                if following['flow']in('IndirectCall','IndirectBranch')and following.get('op0Register')=='RAX':call=following;break
                if following['address']>target+96:break
            if call is None:raise ValueError(f'ICALL cached path does not reach RAX invocation: key={key:X} owner={owner} target={target:X}')
            sites.append({'ownerVA':owner,
                'keyVA':f'0x{key:X}','cacheSlotVA':f'0x{cache:X}','cacheLoadSiteVA':f"0x{load['address']:X}",
                'resolverSiteVA':f"0x{instructions[index+1]['address']:X}",'resolverVA':'0x1805DD390',
                'nullFailureTargetVA':f"0x{branch['nearTarget']:X}",'cacheStoreSiteVA':f"0x{store['address']:X}",
                'cachedBranchTargetVA':f'0x{target:X}','indirectInvocationSiteVA':f"0x{call['address']:X}"})
    if {int(site['keyVA'],16)for site in sites}!=keys:raise ValueError('ICALL cache/resolver association missing for selected key')
    expected={
        0x185C7F468:('UnityEngine.RenderTexture','Create_Injected'),0x185C7F498:('UnityEngine.RenderTexture','Release_Injected'),
        0x185C78640:('UnityEngine.Camera','get_nonJitteredProjectionMatrix_Injected'),0x185C78778:('UnityEngine.Camera','get_worldToCameraMatrix_Injected'),
        0x185C787E8:('UnityEngine.Camera','get_projectionMatrix_Injected'),0x185C7A2E8:('UnityEngine.GL','GetGPUProjectionMatrix_Injected'),
        0x185C83D10:('UnityEngine.Transform','get_position_Injected'),0x185C77988:('UnityEngine.Camera','get_fieldOfView_Injected'),
        0x185C77A48:('UnityEngine.Camera','get_nearClipPlane_Injected'),0x185C77AA8:('UnityEngine.Camera','get_farClipPlane_Injected'),
        0x185C77728:('UnityEngine.Camera','get_orthographic_Injected'),0x185C79F00:('UnityEngine.QualitySettings','get_lodBias'),
        0x185C837B0:('UnityEngine.Time','get_frameCount'),0x185C773F0:('UnityEngine.Application','get_isPlaying')}
    if keys!=set(expected):raise ValueError('Exact selected camera ICALL identity inventory differs')
    for row in icalls['keys']:
        va=int(row['va'],16);owner,method=expected[va]
        exact=[(match,m)for match in row['registeredWrapperMatches']for m in match['methods']if(m['declaringType'],m['method'])==(owner,method)]
        if not exact:raise ValueError('Selected ICALL lacks its exact original direct API identity')
        caches={s['cacheSlotVA']for s in sites if int(s['keyVA'],16)==va}
        if len(caches)!=1:raise ValueError('Selected caller/wrapper ICALL cache slots disagree')
        matching_sites=[s for s in sites if s['ownerVA']==exact[0][0]['registeredEntryVA']and int(s['keyVA'],16)==va]
        if not matching_sites:raise ValueError('Exact original direct API lacks a verified resolver/cache site')
        row['canonicalOriginalApi']=exact[0][1];row['canonicalWrapperEntryVA']=exact[0][0]['registeredEntryVA']
        row['verifiedCacheSlotVA']=next(iter(caches))
    return sites


def collect_dependencies(pe,c,out,iced):
    layout_names={'Vector2Int','Vector3','Vector4','Matrix4x4','Plane','Object'}
    layouts=[];apis=[];api_ranges=[]
    for ti,t in enumerate(c.tables['typeDefinitions']):
        if t['namespace']!='UnityEngine':continue
        if t['name']in layout_names:
            pointer=pe.q(c.reg_fields['fieldOffsets']['offset']+ti*8);fields=[]
            for local,fi in enumerate(range(t['fieldStart'],t['fieldStart']+t['field_count'])):
                f=c.tables['fields'][fi]
                fields.append({'fieldIndex':fi,**f,'typeContract':c.describe_type(f['typeIndex']),
                    'nativeOffset':struct.unpack_from('<i',pe.data,pe.offset(pointer)+local*4)[0]})
            sizes=pe.q(c.reg_fields['typeDefinitionsSizes']['offset']+ti*8);offset=pe.offset(sizes,16);raw=pe.data[offset:offset+16]
            layouts.append({'typeDefinitionIndex':ti,'name':t['namespace']+'.'+t['name'],'fields':fields,
                'sizeRecord':{'fileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest()},
                'instanceSize':struct.unpack_from('<I',raw)[0]})
        for mi in range(max(0,t['methodStart']),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            wanted=(t['name']=='Matrix4x4'and m['name']=='op_Multiply'and c.describe_type(m['returnType']).get('name')=='Matrix4x4')or\
                (t['name']=='Texture'and m['name']in {'get_width','set_width','get_height','set_height'})or\
                (t['name']=='Object'and m['name']=='op_Implicit')or\
                (t['name']=='Mathf'and m['name']in {'Tan','Max'}and m['parameterCount']in(1,2))
            if not wanted:continue
            im=c.meta['images'][t['imageIndex']];mod=c.modules[im['name']];slot=(m['token']&0xffffff)-1
            pointer=pe.offset(int(mod['methodPointers'],16),mod['methodPointerCount']*8)+slot*8;va=pe.q(pointer)
            function=pe.function(va)
            if not function or function[0]!=va:continue
            apis.append({'declaringType':t['namespace']+'.'+t['name'],'method':m['name'],'methodIndex':mi,
                'originalToken':f"0x{m['token']:08X}",'slot':m['slot'],'pointerFileOffset':pointer,'nativeVA':f'0x{va:X}',
                'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])}for p in method_parameters(c.tables['parameters'],m)]})
            api_ranges.append(function)
    jobs,_,helper=decode(pe,api_ranges,out/'registered-api-regions',iced)
    for row,job,function in zip(apis,jobs,api_ranges):
        begin,end,_=function;offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
        row.update({'fileOffset':offset,'endExclusive':f'0x{end:X}','bytesHex':raw.hex(),
            'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions'],
            'scope':'Original registered external API identity/initial pdata region; no external implementation recovery or execution.'})
    functions=[]
    for va,role in [(0x1806E32B0,'Unregistered 4x4 single-precision matrix product primitive; full arithmetic body retained.'),
        (0x1806BBB50,'Native byte-fill primitive used with zero value and original struct byte counts; complete containing region retained.'),
        (0x1806B9DF0,'Native single-precision tangent kernel and CPU-dispatch branches. Source MathF.Tan is an explicit host math boundary; exact CRT/FP equivalence is not claimed.')]:
        function=pe.function(va)
        if not function or function[0]!=va:raise ValueError('Camera arithmetic helper lacks exact pdata identity')
        functions.append((function,role))
    jobs,_,math_helper=decode(pe,[f for f,_ in functions],out/'native-arithmetic-regions',iced)
    arithmetic=[];data={};roles={}
    for (function,role),job in zip(functions,jobs):
        va,end,_=function;offset=pe.offset(va,end-va);raw=pe.data[offset:offset+end-va]
        arithmetic.append({'va':f'0x{va:X}','fileOffset':offset,'endExclusive':f'0x{end:X}','bytesHex':raw.hex(),
            'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions'],'scope':role,'methods':[]})
        roles[f'0x{va:X}']=role
    containing_regions=arithmetic
    closure={'nativeWrapperRegions':arithmetic}
    close_icall_wrapper_regions(pe,closure,out/'complete-native-arithmetic',iced)
    arithmetic=closure['nativeWrapperRegions']
    for row in arithmetic:
        row['scope']=roles[row['ownerEntryVA']]
    for row in containing_regions+arithmetic:
        for i in row['instructions']:
            address=i.get('memoryAddress')
            if address is None:continue
            try:offset_data=pe.offset(address,32)
            except ValueError:continue
            raw_data=pe.data[offset_data:offset_data+32]
            data[address]={'va':f'0x{address:X}','fileOffset':offset_data,'bytesHex':raw_data.hex(),
                'sha256':hashlib.sha256(raw_data).hexdigest(),
                'scope':'Exact referenced native arithmetic table/feature flag initial bytes; process-specific CPU/FP state and complete CRT implementation remain external.'}
    zeroing=next(row for row in containing_regions if row['va']=='0x1806BBB50')
    zeroing_text={i['text']for i in zeroing['instructions']};jump_tables=[]
    if 'lea r10,[180000000h]'not in zeroing_text:raise ValueError('Zero-fill relative jump-table base differs')
    for displacement,count,index_register in [(0x6A277A0,16,'r8'),(0x6A277E0,9,'r11'),(0x6A27804,9,'r11'),(0x6A27828,9,'r11')]:
        operand=f'mov {"r9d"if index_register=="r8"else "r11d"},[r10+{index_register}*4+{displacement:X}h]'
        if operand not in zeroing_text:raise ValueError('Zero-fill jump-table operand differs')
        va=pe.base+displacement;offset=pe.offset(va,count*4);raw=pe.data[offset:offset+count*4]
        targets=[pe.base+value for value in struct.unpack('<'+'I'*count,raw)]
        if any(not int(zeroing['va'],16)<=target<int(zeroing['endExclusive'],16)for target in targets):
            raise ValueError('Zero-fill selected local table target falls outside retained containing pdata')
        jump_tables.append({'va':f'0x{va:X}','fileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),
            'entryCount':count,'entryWidthBytes':4,'encoding':'Unsigned image-relative RVA added to original image base',
            'targets':[f'0x{target:X}'for target in targets],
            'sourceOperand':operand,'scope':'Original local byte-fill dispatch table bytes/targets are retained; complete indirect CRT control-flow semantics remain external.'})
    constants=[]
    for va,expected,role in [(0x186A1F308,1.0,'Reciprocal numerator'),(0x186A1E994,.0001,'Orthographic minimum'),
        (0x186A1EAB0,0.01745329238474369,'Degrees-to-radians multiplier'),(0x186A1EED4,.5,'Half-FOV/orthographic numerator')]:
        offset=pe.offset(va,4);raw=pe.data[offset:offset+4];value=struct.unpack('<f',raw)[0]
        if raw!=struct.pack('<f',expected):raise ValueError('Camera scalar operand differs')
        constants.append({'va':f'0x{va:X}','fileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),
            'value':value,'role':role})
    enum_wanted={('FilterMode','Point'):0,('RenderTextureFormat','ARGB32'):0,('RenderTextureFormat','ARGBHalf'):2,
        ('Target','Constant'):512,('UsageFlags','None'):0,('UsageFlags','LockBufferForWrite'):1}
    defaults={d['fieldIndex']:d for d in c.tables['fieldDefaultValues']};section=c.meta['sections']['fieldAndParameterDefaultValueData']
    pool=c.metadata[section['offset']:section['offset']+section['size']];enums=[]
    for ti,t in enumerate(c.tables['typeDefinitions']):
        if t['name']not in {k[0]for k in enum_wanted}:continue
        if t['namespace']!='UnityEngine':
            if t['declaringTypeIndex']<0:continue
            parent=c.describe_type(t['declaringTypeIndex'])
            if parent.get('namespace')!='UnityEngine'or parent.get('name')!='GraphicsBuffer':continue
        for fi in range(t['fieldStart'],t['fieldStart']+t['field_count']):
            field=c.tables['fields'][fi];key=(t['name'],field['name'])
            if key not in enum_wanted:continue
            row=defaults[fi];value,end=constant_value(pool,row['dataIndex'],c.types[row['typeIndex']]['kind'])
            if value!=enum_wanted[key]:raise ValueError('Runtime-used fixture enum differs from original metadata')
            enums.append({'typeDefinitionIndex':ti,'type':t['name'],'fieldIndex':fi,'field':field['name'],
                'fieldToken':f"0x{field['token']:08X}",'value':value,'metadataFileOffset':section['offset']+row['dataIndex'],
                'bytesHex':pool[row['dataIndex']:end].hex()})
    if len(enums)!=len(enum_wanted):raise ValueError('Original enum comparison is incomplete')
    return {'registeredApiRegions':apis,'referencedEngineLayouts':layouts,'arithmeticNativeBodies':arithmetic,
        'arithmeticContainingRegions':containing_regions,
        'arithmeticJumpTables':jump_tables,
        'arithmeticDataRanges':list(data.values()),'selectedScalarConstants':constants,'runtimeUsedFixtureEnums':enums,
        'decoderInputs':[identity(helper),identity(math_helper),closure['completeWrapperDecoder']],
        'limits':'External Matrix/GL/Geometry/math/GPU/object implementations remain explicit boundaries. Full initial arithmetic pdata regions and referenced table bytes are retained alongside closed direct-control fragments. Indirect byte-fill dispatch successors are not asserted closed; no complete CRT recovery is claimed. Original native tangent helper is retained and represented with host MathF.Tan without claiming bitwise CRT, FP-mode, NaN-payload or CPU-dispatch equivalence.'}
