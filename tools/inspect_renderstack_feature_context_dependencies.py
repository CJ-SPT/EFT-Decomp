"""Offline native API, dispatcher, descriptor, literal/default and unwind contracts."""
import hashlib
import struct
from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import decode
from inspect_type_contracts import constant_value, compressed_int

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
    expected={0x185C862D0:('UnityEngine.Rendering.CommandBuffer','InitBuffer'),
        0x185C87108:('UnityEngine.Rendering.CommandBuffer','Clear_Injected'),
        0x185C778F8:('UnityEngine.Camera','get_allowHDR_Injected')}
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


def collect_dependencies(pe,c,bodies,declarations,out,iced):
    apis=[];functions=[];layouts=[];enums=[];interfaces=[]
    defaults={d['fieldIndex']:d for d in c.tables['fieldDefaultValues']}
    section=c.meta['sections']['fieldAndParameterDefaultValueData'];pool=c.metadata[section['offset']:section['offset']+section['size']]
    wanted_enums={('ShadowSamplingMode','None'):2,('TextureDimension','Tex2D'):2,('VRTextureUsage','None'):0,
        ('RenderTextureMemoryless','None'):0,('BuiltinRenderTextureType','CurrentActive'):1,('BuiltinRenderTextureType','CameraTarget'):2,
        ('CameraEvent','BeforeGBuffer'):4,('CameraEvent','BeforeForwardOpaque'):10,
        ('RenderTextureFormat','ARGB32'):0,('RenderTextureFormat','ARGBHalf'):2,('CameraClearFlags','Depth'):3,
        ('RenderTextureCreationFlags','MipMap'):1,('RenderTextureCreationFlags','AutoGenerateMips'):2,('RenderTextureCreationFlags','EnableRandomWrite'):16}
    descriptor_setters={'set_dimension','set_volumeDepth','set_shadowSamplingMode','set_vrUsage','set_msaaSamples','set_memoryless',
        'set_useMipMap','set_autoGenerateMips','set_enableRandomWrite','set_graphicsFormat'}
    for ti,t in enumerate(c.tables['typeDefinitions']):
        namespace=t['namespace'];name=t['name'];owner=(namespace+'.'if namespace else '')+name
        if owner in {'RenderStackStructure.Core.IPresenter','RenderStackStructure.IUpscaler'}:
            methods=[]
            for slot,mi in enumerate(range(t['methodStart'],t['methodStart']+t['method_count'])):
                m=c.tables['methods'][mi]
                methods.append({'interfaceOffset':slot,'methodIndex':mi,**m,'returnTypeContract':c.describe_type(m['returnType']),
                    'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])}for p in method_parameters(c.tables['parameters'],m)]})
            interfaces.append({'typeDefinitionIndex':ti,'originalTypeToken':f"0x{t['token']:08X}",'declaringType':owner,'methods':methods})
        if owner in {'UnityEngine.RenderTextureDescriptor','UnityEngine.Rendering.RenderTargetIdentifier'}:
            pointer=pe.q(c.reg_fields['fieldOffsets']['offset']+ti*8);fields=[]
            for local,fi in enumerate(range(t['fieldStart'],t['fieldStart']+t['field_count'])):
                f=c.tables['fields'][fi]
                fields.append({'fieldIndex':fi,**f,'typeContract':c.describe_type(f['typeIndex']),
                    'nativeOffset':struct.unpack_from('<i',pe.data,pe.offset(pointer)+local*4)[0]})
            sizes=pe.q(c.reg_fields['typeDefinitionsSizes']['offset']+ti*8);offset=pe.offset(sizes,16);raw=pe.data[offset:offset+16]
            offset_table=pe.offset(pointer,len(fields)*4);raw_offsets=pe.data[offset_table:offset_table+len(fields)*4]
            layouts.append({'typeDefinitionIndex':ti,'name':owner,'fields':fields,'instanceSize':struct.unpack_from('<I',raw)[0],
                'sizeRecord':{'fileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest()},
                'fieldOffsetTable':{'fileOffset':offset_table,'bytesHex':raw_offsets.hex(),'sha256':hashlib.sha256(raw_offsets).hexdigest()}})
        if namespace.startswith('UnityEngine'):
            for fi in range(max(0,t['fieldStart']),t['fieldStart']+t['field_count']):
                f=c.tables['fields'][fi];key=(name,f['name'])
                if key not in wanted_enums:continue
                row=defaults[fi];value,end=constant_value(pool,row['dataIndex'],c.types[row['typeIndex']]['kind'])
                if value!=wanted_enums[key]:raise ValueError('Required original enum constant differs: '+str(key))
                enums.append({'typeDefinitionIndex':ti,'declaringType':owner,'fieldIndex':fi,'field':f['name'],
                    'originalToken':f"0x{f['token']:08X}",'value':value,'metadataFileOffset':section['offset']+row['dataIndex'],'bytesHex':pool[row['dataIndex']:end].hex()})
        if owner not in {'UnityEngine.RenderTextureDescriptor','UnityEngine.Rendering.RenderTargetIdentifier','UnityEngine.Texture','UnityEngine.Object'}:continue
        for mi in range(max(0,t['methodStart']),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            wanted=(name=='RenderTextureDescriptor'and(m['name']in descriptor_setters or(m['name']=='.ctor'and m['parameterCount']==4)))or\
                (name=='RenderTargetIdentifier'and(m['name']=='.ctor'and m['parameterCount']==1))or\
                (name=='Texture'and m['name']in {'get_width','get_height'})or(name=='Object'and m['name']in {'get_name','GetName','op_Implicit'})
            if not wanted:continue
            module=c.modules[c.meta['images'][t['imageIndex']]['name']];slot=(m['token']&0xffffff)-1
            pointer=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)+slot*8;va=pe.q(pointer)
            function=pe.function(va)
            if not function or function[0]!=va:
                offset=pe.offset(va,512);padding=pe.data[offset:offset+512].find(b'\xcc\xcc')
                if padding<0:raise ValueError('Required original external API lacks bounded native range')
                function=(va,va+padding,0)
            apis.append({'declaringType':owner,'method':m['name'],'methodIndex':mi,'originalToken':f"0x{m['token']:08X}",
                'slot':m['slot'],'nativeVA':f'0x{va:X}','pointerFileOffset':pointer,
                'returnTypeContract':c.describe_type(m['returnType']),
                'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])}for p in method_parameters(c.tables['parameters'],m)]})
            functions.append(function)
    if len(enums)!=len(wanted_enums):raise ValueError('Selected original enum inventory differs')
    if len(interfaces)!=2:raise ValueError('Selected original interface inventory differs')
    up=next(i for i in interfaces if i['declaringType']=='RenderStackStructure.IUpscaler')
    if [up['methods'][i]['name']for i in [0,1,3,4]]!=['get_HighResTarget','get_LowResTarget','get_InjectionPoint','IsEmpty']:
        raise ValueError('Original upscaler method slot meanings differ')
    presenter=next(i for i in interfaces if i['declaringType']=='RenderStackStructure.Core.IPresenter')
    if presenter['methods'][0]['name']!='get_ScreenSize':raise ValueError('Original presenter interface slot0 differs')
    jobs,_,helper=decode(pe,functions,out/'api-regions',iced)
    for row,job,function in zip(apis,jobs,functions):
        begin,end,_=function;offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
        row.update({'fileOffset':offset,'endExclusive':f'0x{end:X}','bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),
            'instructions':job['instructions'],'scope':'Original external API identity and initial complete pdata/leaf bytes. Engine behavior remains an explicit verification boundary.'})
    dispatcher_functions=[]
    for va in [0x1800046B0,0x180548900,0x1805F1AD0]:
        function=pe.function(va)
        if not function or function[0]!=va:raise ValueError('Original interface dispatcher exact pdata entry differs')
        dispatcher_functions.append(function)
    jobs,_,dispatcher_helper=decode(pe,dispatcher_functions,out/'interface-dispatchers',iced);dispatchers=[]
    for function,job in zip(dispatcher_functions,jobs):
        begin,end,_=function;offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
        dispatchers.append({'va':f'0x{begin:X}','fileOffset':offset,'endExclusive':f'0x{end:X}','bytesHex':raw.hex(),
            'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions'],
            'scope':'Original IL2CPP interface dispatch ABI helper; runtime interface fallback remains external, no independent game method promotion.'})
    special=next(d for d in dispatchers if d['va']=='0x180548900')
    if not any(i.get('memoryAddress')==0x187323E50 for i in special['instructions']):raise ValueError('Specialized dispatcher original IUpscaler metadata slot differs')
    encoded=pe.q(pe.offset(0x187323E50));index=(encoded&0x1fffffff)>>1
    if c.describe_type(index).get('typeDefinitionIndex')!=up['typeDefinitionIndex']:raise ValueError('Specialized dispatcher metadata slot does not resolve to original IUpscaler')
    literals=[]
    for declaration in declarations:
        for field in declaration['fields']:
            if field['fieldIndex']not in defaults:continue
            row=defaults[field['fieldIndex']]
            if c.types[row['typeIndex']]['kind']!=0x0e:raise ValueError('Unexpected selected game field default kind')
            length,start=compressed_int(pool,row['dataIndex'])
            if not 0<=length<=128 or start+length>len(pool):raise ValueError('Selected original string default is invalid')
            value=pool[start:start+length].decode('utf-8');end=start+length
            expected={'TaaKeyword':'TAA','DlssKeyword':'DLSS'}
            if expected.get(field['name'])!=value:raise ValueError('Original camera scope literal differs')
            literals.append({'originalToken':f"0x{field['token']:08X}",'fieldIndex':field['fieldIndex'],'field':field['name'],'value':value,
                'metadataFileOffset':section['offset']+row['dataIndex'],'bytesHex':pool[row['dataIndex']:end].hex()})
    if len(literals)!=2:raise ValueError('Original keyword field default inventory differs')
    unwind=[]
    owners=sorted({int(b['ownerEntryVA'],16)for b in bodies})
    for va in owners:
        function=pe.function(va)
        if not function:
            instructions=[i for b in bodies if int(b['ownerEntryVA'],16)==va for i in b['instructions']]
            if not instructions or any(i['flow']in {'Call','IndirectCall'}or 'rsp'in i['text']for i in instructions):
                raise ValueError('Selected unregistered unwind leaf has a call or stack dependency')
            unwind.append({'ownerEntryVA':f'0x{va:X}','noRuntimeFunction':True,'leafHasCalls':False,'leafUsesStackPointer':False,
                'scope':'No original RUNTIME_FUNCTION covers this call-free stack-free leaf; its complete reachable native bytes remain retained with the selected method.'})
            continue
        if function[0]!=va:raise ValueError('Selected original method unwind entry is not exact')
        offset=pe.offset(function[2],4);version_flags,_,count,_=struct.unpack_from('<BBBB',pe.data,offset)
        if version_flags&7!=1 or version_flags>>3:raise ValueError('Selected native method has an unsupported EH/chained unwind path')
        size=4+((count+1)//2)*4;raw=pe.data[offset:offset+size]
        unwind.append({'ownerEntryVA':f'0x{va:X}','unwindVA':f'0x{function[2]:X}','version':1,'flags':0,
            'fileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),
            'scope':'Original selected method unwind has no EH/UHandler/chained flags; no extra game-level exception cleanup is introduced.'})
    return {'registeredApiRegions':apis,'layouts':layouts,'runtimeUsedEnums':enums,'interfaceContracts':interfaces,
        'interfaceDispatchers':dispatchers,'keywordLiterals':literals,'selectedUnwindRecords':unwind,
        'decoderInputs':[identity(helper),identity(dispatcher_helper)],
        'limits':'Engine descriptor construction/conversion and command-buffer/GPU behavior are explicit managed recording boundaries. Interface helper bytes and slot identity are retained; host runtime dispatch implementation equivalence is not claimed.'}
