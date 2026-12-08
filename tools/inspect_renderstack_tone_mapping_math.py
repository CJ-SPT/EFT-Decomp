"""Retain original tone-mapping numeric boundaries; no native/runtime execution."""
import hashlib,json,re,struct
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import StartupPE,decode
from inspect_type_contracts import Contracts
from inspect_renderstack_camera_resources_dependencies import close_icall_wrapper_regions

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
SELECTED_HELPERS={0x1806A5DC0:'Original double log primitive used by System.Math.Log',0x1806B51F0:'Original float expf used with constant -2 by GetExposure',0x1806B4DF0:'Original double exp used by registered Mathf.Exp wrapper',0x180700480:'Original two-float log helper used before adaptive-count CVTTSS2SI',0x1806B5548:'Original float floor helper used before curve-index CVTTSS2SI',0x1806E3C60:'Original float-to-double floor/CVTTSD2SI helper used by registered Mathf.FloorToInt',0x1806B5498:'Original double floor primitive'}


def type_name(c):
    if c['kind']=='SZARRAY':return type_name(c['element'])+'[]'
    if c['kind']=='PTR':return type_name(c['element'])+'*'
    return(c.get('namespace','')+'.'if c.get('namespace')else '')+c['name']+('&'if c.get('byref')else '')


def metadata_record(contracts,table,index):
    section=contracts.meta['sections'][table];stride=section['size']//section['count'];position=section['offset']+index*stride;raw=contracts.metadata[position:position+stride]
    return{'table':table,'index':index,'metadataFileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest()}


def collect_math(pe,contracts,output,iced):
    """Return API declarations, exact initial wrapper/helper ranges and operands."""
    output=Path(output);apis=[]
    for ti,t in enumerate(contracts.tables['typeDefinitions']):
        owner=(t['namespace']+'.'if t['namespace']else '')+t['name']
        if owner not in{'UnityEngine.Mathf','System.Math'}:continue
        for mi in range(t['methodStart'],t['methodStart']+t['method_count']):
            m=contracts.tables['methods'][mi];parameters=method_parameters(contracts.tables['parameters'],m)
            if not(owner=='UnityEngine.Mathf'and(m['name'],len(parameters))in{('Exp',1),('Log',2),('FloorToInt',1)}or owner=='System.Math'and(m['name'],len(parameters))in{('Exp',1),('Log',1),('Log',2),('Floor',1)}):continue
            image=contracts.meta['images'][t['imageIndex']]['name'];module=contracts.modules[image]
            pointer=pe.offset(int(module['methodPointers'],16))+((m['token']&0xFFFFFF)-1)*8;entry=pe.q(pointer)
            apis.append({'image':image,'owner':owner,'methodIndex':mi,**m,'originalToken':f"0x{m['token']:08X}",'declaringTypeRecord':metadata_record(contracts,'typeDefinitions',ti),'metadataMethodRecord':metadata_record(contracts,'methods',mi),'returnTypeContract':contracts.describe_type(m['returnType']),'parameters':[{**p,'typeContract':contracts.describe_type(p['typeIndex'])}for p in parameters],'nativeVA':f'0x{entry:X}','pointerFileOffset':pointer,'pointerBytesHex':pe.data[pointer:pointer+8].hex()})
    if len(apis)!=7:raise ValueError('Exact original seven numeric API declarations differ')
    entries=sorted(set(SELECTED_HELPERS)|{int(a['nativeVA'],16)for a in apis});ranges=[]
    for entry in entries:
        region=pe.function(entry)
        if region and region[0]!=entry:raise ValueError('Original numeric boundary lacks exact pdata entry')
        if not region:
            position=pe.offset(entry,4096);size=pe.data[position:position+4096].find(b'\xcc\xcc')
            if size<0:raise ValueError('Original numeric wrapper lacks bounded leaf padding')
            region=(entry,entry+size,0)
        ranges.append(region)
    jobs,_,reader=decode(pe,ranges,output,iced);bodies=[];data_ranges=[];seen=set()
    for region,job in zip(ranges,jobs):
        begin,end,unwind=region;position=pe.offset(begin,end-begin);raw=pe.data[position:position+end-begin]
        body={'va':f'0x{begin:X}','endExclusive':f'0x{end:X}','fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions'],'boundary':'Exact initial pdata'if unwind else'Bounded leaf/thunk to first double INT3 padding','role':SELECTED_HELPERS.get(begin,'Original registered SDK/BCL API wrapper'),'scope':'External numeric boundary initial region only; no full CRT/FP-state/NaN payload implementation or CFG-closure claim.'}
        if unwind:
            u=pe.offset(unwind,4);vf,_,count,_=pe.data[u:u+4];size=4+((count+1)//2)*4+(12 if vf>>3&4 else 4 if vf>>3&3 else 0)
            body.update(unwindFileOffset=u,unwindBytesHex=pe.data[u:u+size].hex(),unwindVA=f'0x{unwind:X}')
        bodies.append(body)
        for instruction in job['instructions']:
            address=instruction.get('memoryAddress')
            if not address or address in seen:continue
            try:position=pe.offset(address,16)
            except ValueError:continue
            raw=pe.data[position:position+16];seen.add(address)
            data_ranges.append({'va':f'0x{address:X}','fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'ownerVA':f'0x{begin:X}','referenceVA':f"0x{instruction['address']:X}",'instruction':instruction['text'],'scope':'Sixteen-byte retained original RIP operand context. Numeric literal, lookup base, CPU flag and metadata/global roles remain explicit in the instruction.'})
    tables=[]
    for address,count,label in [(0x186A263A0,64,'exp table shared by original float and double helpers'),(0x186A265A0,64,'double exp correction table'),(0x186A267A0,64,'double exp correction table'),(0x185AC90B0,257,'double log table'),(0x185AC98C0,257,'double log correction table'),(0x185ACA0D0,257,'double log reciprocal table')]:
        position=pe.offset(address,count*8);raw=pe.data[position:position+count*8]
        tables.append({'va':f'0x{address:X}','fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'elementCount':count,'elementSize':8,'label':label})
    return{'status':'static-boundary-retained','originalApis':apis,'nativeBodies':bodies,'dataRanges':data_ranges,'lookupTables':tables,'decoderInputs':[identity(reader)],'observedHelperEntries':{f'0x{key:X}':value for key,value in SELECTED_HELPERS.items()},'scope':'Named original SDK/BCL declarations and exact original module slots are separate from compiler-inlined float helpers. Source uses original callable APIs with explicit numeric recording fixtures; entry identity and bitwise host/native CRT equivalence are deliberately not claimed.'}


def consume(record):
    raw=Path(record['path']).read_bytes()
    if hashlib.sha256(raw).hexdigest()!=record['sha256']:raise ValueError('Tone numeric consumed artifact changed')
    return json.loads(raw.decode('utf-8-sig'))


def check_math(native):
    """Independently replay current bytes, API slots, table bounds and caller routes."""
    boundary=native['mathBoundaries'];binary=Path(native['binary']['path']);metadata=Path(native['metadata']['path'])
    pe=StartupPE(binary);meta=metadata.read_bytes()
    if hashlib.sha256(pe.data).hexdigest()!=native['binary']['sha256']or hashlib.sha256(meta).hexdigest()!=native['metadata']['sha256']:raise ValueError('Original tone numeric input identity differs')
    registration=consume(native['registration'])
    if registration['binary']['sha256']!=native['binary']['sha256']or registration['metadata']['sha256']!=native['metadata']['sha256']:raise ValueError('Original numeric registration differs')
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h');kinds={int(v,16):n for n,v in re.findall(r'IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9A-Fa-f]+)',header.read_text())}
    contracts=Contracts(pe,meta,registration,kinds);checked=0
    def raw(row,data=pe.data,offset='fileOffset',key='bytesHex'):
        nonlocal checked
        expected=bytes.fromhex(row[key]);position=row[offset]
        if not isinstance(position,int)or position<0 or position+len(expected)>len(data)or data[position:position+len(expected)]!=expected:raise ValueError('Original tone numeric raw range differs')
        if key=='bytesHex'and'sha256'in row and hashlib.sha256(expected).hexdigest()!=row['sha256']:raise ValueError('Original tone numeric digest differs')
        if offset=='fileOffset'and expected and pe.offset(int(row['va'],16),len(expected))!=position:raise ValueError('Original tone numeric VA/file association differs')
        if key=='bytesHex'and'endExclusive'in row and int(row['endExclusive'],16)-int(row['va'],16)!=len(expected):raise ValueError('Original tone numeric extent differs')
        checked+=1
        return expected
    apis=boundary['originalApis']
    expected_api_names={('UnityEngine.Mathf','Exp',1),('UnityEngine.Mathf','Log',2),('UnityEngine.Mathf','FloorToInt',1),('System.Math','Exp',1),('System.Math','Log',1),('System.Math','Log',2),('System.Math','Floor',1)}
    if len(apis)!=7 or{(a['owner'],a['name'],len(a['parameters']))for a in apis}!=expected_api_names:raise ValueError('Original numeric API signature inventory differs')
    for api in apis:
        m=contracts.tables['methods'][api['methodIndex']];owner=contracts.tables['typeDefinitions'][m['declaringType']]
        if any(api[k]!=m[k]for k in m)or api['owner']!=owner['namespace']+'.'+owner['name']or api['originalToken']!=f"0x{m['token']:08X}"or api['returnTypeContract']!=contracts.describe_type(m['returnType']):raise ValueError('Original numeric API metadata declaration differs')
        parameters=[{**p,'typeContract':contracts.describe_type(p['typeIndex'])}for p in method_parameters(contracts.tables['parameters'],m)]
        if api['parameters']!=parameters:raise ValueError('Original numeric API parameter flags/types differ')
        for key,table,index in [('metadataMethodRecord','methods',api['methodIndex']),('declaringTypeRecord','typeDefinitions',m['declaringType'])]:
            if api[key]!=metadata_record(contracts,table,index):raise ValueError('Original numeric metadata row/index association differs')
            raw(api[key],meta,'metadataFileOffset')
        image=contracts.meta['images'][owner['imageIndex']]['name'];module=contracts.modules[image]
        position=pe.offset(int(module['methodPointers'],16))+((m['token']&0xFFFFFF)-1)*8
        if api['image']!=image or position!=api['pointerFileOffset']or pe.q(position)!=int(api['nativeVA'],16):raise ValueError('Original numeric module slot/token/entry differs')
        raw(api,offset='pointerFileOffset',key='pointerBytesHex')
    entries={int(b['va'],16):b for b in boundary['nativeBodies']}
    if len(entries)!=14 or set(entries)!=set(SELECTED_HELPERS)|{int(a['nativeVA'],16)for a in apis}or boundary['observedHelperEntries']!={f'0x{k:X}':v for k,v in SELECTED_HELPERS.items()}:raise ValueError('Exact original numeric helper/wrapper inventory differs')
    for body in boundary['nativeBodies']:
        raw(body)
        if'unwindBytesHex'in body:
            region=pe.function(int(body['va'],16))
            if not region or region[:2]!=(int(body['va'],16),int(body['endExclusive'],16))or pe.offset(region[2])!=body['unwindFileOffset']:raise ValueError('Original numeric pdata/unwind association differs')
            raw(body,offset='unwindFileOffset',key='unwindBytesHex')
    operands={int(r['va'],16):r for r in boundary['dataRanges']}
    for row in boundary['dataRanges']:
        raw(row);body=entries[int(row['ownerVA'],16)]
        match=[i for i in body['instructions']if i['address']==int(row['referenceVA'],16)and i.get('memoryAddress')==int(row['va'],16)and i['text']==row['instruction']]
        if len(match)!=1:raise ValueError('Numeric RIP operand/caller association differs')
    coefficients={0x186A239A0:'fe822b65471557400000000000000000',0x186A239B0:'ef39fafe422e863f0000000000000000',0x186A239C0:'555555555555c53f0000000000000000',0x186A239D0:'000000000000e03f0000000000000000'}
    if any(operands[address]['bytesHex']!=value for address,value in coefficients.items()):raise ValueError('Exact original expf range-reduction/polynomial coefficients differ')
    table_counts={0x186A263A0:64,0x186A265A0:64,0x186A267A0:64,0x185AC90B0:257,0x185AC98C0:257,0x185ACA0D0:257}
    if len(boundary['lookupTables'])!=6 or{int(t['va'],16):t['elementCount']for t in boundary['lookupTables']}!=table_counts:raise ValueError('Original numeric lookup table inventory differs')
    for table in boundary['lookupTables']:
        value=raw(table)
        if table['elementSize']!=8 or len(value)!=table['elementCount']*8:raise ValueError('Original numeric table bounds differ')
    exp=[i['text']for i in entries[0x1806B51F0]['instructions']]
    if exp.count('lea r10,[186A263A0h]')!=2 or exp.count('mov rax,3Fh')!=2 or exp.count('and eax,ecx')!=2 or not any('cvtsd2ss'in i for i in exp):raise ValueError('Original float-exp 64-entry index/float-return paths differ')
    log_mask=struct.unpack('<Q',bytes.fromhex(operands[0x185AC4910]['bytesHex'])[:8])[0];round_bit=struct.unpack('<Q',bytes.fromhex(operands[0x185AC4920]['bytesHex'])[:8])[0]
    if (log_mask,round_bit,((log_mask+(round_bit<<1))>>44))!=(0xFF00000000000,0x80000000000,256):raise ValueError('Original double-log rounded 257-entry index bound differs')
    sdk_exp=next(a for a in apis if a['owner']=='UnityEngine.Mathf'and a['name']=='Exp');sdk_exp_code=entries[int(sdk_exp['nativeVA'],16)]['instructions']
    if not any(i.get('nearTarget')==0x1806B4DF0 for i in sdk_exp_code)or not any(i['mnemonic']=='Cvtss2sd'for i in sdk_exp_code)or not any(i['mnemonic']=='Cvtsd2ss'for i in sdk_exp_code):raise ValueError('Original registered Exp widening route differs')
    caller_bodies=consume(native['retainedNativeAnalysis']);routes=[]
    for token,target,role in [(0x06000106,0x1806B51F0,'fixed-minus-two float exp'),(0x06000265,0x180700480,'adaptive-count two-float log'),(0x06000267,0x1806B5548,'curve-index float floor')]:
        method=next(m for t in native['declarations']for m in t['methods']if m['token']==token)
        code=sorted([i for b in caller_bodies if any(m['methodDefinitionIndex']==method['methodIndex']for m in b['mappings'])for i in b['instructions']],key=lambda i:i['address'])
        calls=[(index,i)for index,i in enumerate(code)if i.get('nearTarget')==target]
        if len(calls)!=1:raise ValueError('Original selected tone numeric call route differs')
        index,call=calls[0]
        if token==0x06000106:
            load=next(i for i in reversed(code[:index])if i.get('op0Register')=='XMM0');position=pe.offset(load['memoryAddress'],4)
            if load['mnemonic']!='Movss'or pe.data[position:position+4]!=struct.pack('<f',-2.0):raise ValueError('Original GetExposure expf input is not exact -2f')
        elif not any('cvttss2si'in i['text']for i in code[index+1:index+4]):raise ValueError('Original tone float-result truncation route differs')
        routes.append({'originalToken':f'0x{token:08X}','callSiteVA':f"0x{call['address']:X}",'helperEntryVA':f'0x{target:X}','role':role})
    return{'status':'passed','checkedRawRanges':checked,'originalApis':7,'originalWrapperHelperRanges':14,'dataOperandContexts':len(operands),'lookupTables':6,'lookupTableElements':sum(table_counts.values()),'callerRoutes':routes,'floatExpCoefficients':{f'0x{k:X}':v for k,v in coefficients.items()},'scope':'Current original API declarations/module slots, exact initial numeric wrappers/helpers/unwind regions, all retained operand bytes and bounded exp/log tables. Original float-exp/floor compiler helpers are explicitly distinct from widened registered SDK wrappers. No original code executes; no exact host/native CRT, FP mode, NaN payload, CPU-feature or entry-identity equivalence claim.'}


def collect_texture_bridge(pe,apis,output,iced):
    """Retain the public integer-mip constructor and original private allocation route."""
    selected=[a for a in apis if a['methodIndex']in{151288,151289}]
    if len(selected)!=2:raise ValueError('Original Texture2D int-mip/public allocation bridge declarations absent')
    bodies=[];readers=[];initial=[]
    for api in selected:
        entry=int(api['nativeVA'],16);begin,end,unwind=pe.function(entry)
        if begin!=entry:raise ValueError('Original texture bridge exact pdata entry differs')
        jobs,_,reader=decode(pe,[(begin,end,unwind)],Path(output)/f'{entry:X}',iced);readers.append(identity(reader))
        position=pe.offset(begin,end-begin);raw=pe.data[position:position+end-begin]
        row={'va':f'0x{begin:X}','ownerEntryVA':f'0x{begin:X}','endExclusive':f'0x{end:X}','fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':jobs[0]['instructions'],'methods':[],'originalMethodIndex':api['methodIndex']}
        u=pe.offset(unwind,4);vf,_,count,_=pe.data[u:u+4];size=4+((count+1)//2)*4+(12 if vf>>3&4 else 4 if vf>>3&3 else 0)
        row.update(unwindVA=f'0x{unwind:X}',unwindFileOffset=u,unwindBytesHex=pe.data[u:u+size].hex())
        initial.append(json.loads(json.dumps(row)))
        package={'nativeWrapperRegions':[row]};close_icall_wrapper_regions(pe,package,Path(output)/f'closed-{entry:X}',iced);bodies+=package['nativeWrapperRegions'];readers.append(package['completeWrapperDecoder'])
    return{'apis':selected,'initialRegions':initial,'nativeRegions':bodies,'decoderInputs':readers,'scope':'Exact public Texture2D(width,height,TextureFormat,int mipCount,bool linear) and underlying eight-parameter original allocation constructor with complete local branch closure. Engine creation remains an explicit fixture boundary and neither original wrapper executes.'}


def check_texture_bridge(native):
    bridge=native['textureConstructorBridge'];pe=StartupPE(Path(native['binary']['path']));checked=0
    if hashlib.sha256(pe.data).hexdigest()!=native['binary']['sha256']:raise ValueError('Original texture bridge PE differs')
    apis={a['methodIndex']:a for a in bridge['apis']}
    if set(apis)!={151288,151289}:raise ValueError('Original texture allocation bridge inventory differs')
    private,public=apis[151288],apis[151289]
    expected_public=['System.Int32','System.Int32','UnityEngine.TextureFormat','System.Int32','System.Boolean']
    expected_private=expected_public+['System.IntPtr','System.Boolean','UnityEngine.MipmapLimitDescriptor']
    for api,types,access in[(public,expected_public,6),(private,expected_private,3)]:
        if api['owner']!='UnityEngine.Texture2D'or api['name']!='.ctor'or api['flags']&7!=access or[type_name(p['typeContract'])for p in api['parameters']]!=types:raise ValueError('Original texture bridge signature/access differs')
        position=api['pointerFileOffset'];expected=bytes.fromhex(api['pointerBytesHex'])
        if pe.data[position:position+8]!=expected or pe.q(position)!=int(api['nativeVA'],16):raise ValueError('Original texture bridge module entry differs')
        checked+=1
    groups={}
    for row in bridge['initialRegions']+bridge['nativeRegions']:
        value=bytes.fromhex(row['bytesHex']);position=row['fileOffset']
        if pe.data[position:position+len(value)]!=value or hashlib.sha256(value).hexdigest()!=row['sha256']or pe.offset(int(row['va'],16),len(value))!=position or int(row['endExclusive'],16)-int(row['va'],16)!=len(value):raise ValueError('Original texture bridge code range differs')
        if'unwindBytesHex'in row:
            value=bytes.fromhex(row['unwindBytesHex']);position=row['unwindFileOffset']
            if pe.data[position:position+len(value)]!=value or pe.offset(pe.function(int(row.get('ownerEntryVA',row['va']),16))[2])!=position:raise ValueError('Original texture bridge unwind region differs')
            checked+=1
        checked+=1
    for row in bridge['nativeRegions']:groups.setdefault(row.get('ownerEntryVA',row['va']),[]).extend(row['instructions'])
    from inspect_renderstack_tone_mapping import validate_fragments
    validate_fragments(bridge['nativeRegions'])
    public_code=groups[public['nativeVA']]
    calls=[i for i in public_code if i.get('nearTarget')==int(private['nativeVA'],16)]
    if len(calls)!=1:raise ValueError('Original public int-mip constructor does not call exact private allocation entry')
    callers=consume(native['retainedNativeAnalysis']);method=next(m for t in native['declarations']for m in t['methods']if m['token']==0x06000268)
    code=[i for b in callers if any(m['methodDefinitionIndex']==method['methodIndex']for m in b['mappings'])for i in b['instructions']]
    selected_calls=[i for i in code if i.get('nearTarget')==int(private['nativeVA'],16)]
    if len(selected_calls)!=1:raise ValueError('Original CreateCurveTex private allocation route differs')
    return{'status':'passed','checkedRawRanges':checked,'originalPublicApiToken':public['originalToken'],'originalPrivateApiToken':private['originalToken'],'publicWrapperCallSiteVA':f"0x{calls[0]['address']:X}",'selectedNativeCallSiteVA':f"0x{selected_calls[0]['address']:X}",'scope':'Exact public integer-mip API/memberref to independently retained original private constructor bridge; no invented bool-mip overload, source rewriting, engine execution or engine allocation equivalence claim.'}


if __name__=='__main__':
    binary=GAME/'GameAssembly.dll';metadata=GAME/'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat';registration=ROOT/'evidence/registration-feasibility.json'
    reg=json.loads(registration.read_text());pe=StartupPE(binary)
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h');kinds={int(v,16):n for n,v in re.findall(r'IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9A-Fa-f]+)',header.read_text())}
    contracts=Contracts(pe,metadata.read_bytes(),reg,kinds);out=ROOT/'out/renderstack-tone-mapping/math-probe';out.mkdir(parents=True,exist_ok=True)
    result=collect_math(pe,contracts,out,GAME/'BepInEx/core/Iced.dll');(out/'math.json').write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8',newline='\n');print(json.dumps({'apis':len(result['originalApis']),'bodies':len(result['nativeBodies']),'dataRanges':len(result['dataRanges'])}))
