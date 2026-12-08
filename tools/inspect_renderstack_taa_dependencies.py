"""Original engine math declarations and exact bounded rounding helper evidence."""
import hashlib
import struct
from inspect_buffers_recovery import identity
from inspect_runtime_startup import decode
from inspect_pool_tools_behavior import method_parameters


def collect_dependencies(pe,c,out,iced):
    wanted={('UnityEngine.Mathf','RoundToInt',1),('System.Math','Round',1),('UnityEngine.Vector3','get_magnitude',0)}
    apis=[];functions={}
    for ti,t in enumerate(c.tables['typeDefinitions']):
        owner=(t['namespace']+'.'if t['namespace']else '')+t['name']
        if owner not in {o for o,_,_ in wanted}:continue
        for mi in range(max(0,t['methodStart']),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            if(owner,m['name'],m['parameterCount'])not in wanted:continue
            parameters=method_parameters(c.tables['parameters'],m)
            if owner=='System.Math'and c.types[parameters[0]['typeIndex']]['kind']!=0xD:continue
            module=c.modules[c.meta['images'][t['imageIndex']]['name']]
            offset=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)+((m['token']&0xffffff)-1)*8
            va=pe.q(offset)
            apis.append({'declaringType':owner,'method':m['name'],'methodIndex':mi,'originalToken':f"0x{m['token']:08X}",
                'pointerFileOffset':offset,'pointerBytesHex':pe.data[offset:offset+8].hex(),'nativeVA':f'0x{va:X}',
                'returnTypeContract':c.describe_type(m['returnType']),
                'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])}for p in method_parameters(c.tables['parameters'],m)]})
            if va:
                function=pe.function(va)
                if function:functions[function[0]]=function
    for va in [0x180879010,0x180018410]:
        function=pe.function(va)
        if not function:
            offset=pe.offset(va,1024);end=pe.data[offset:offset+1024].find(b'\xcc\xcc')
            if end<0:raise ValueError('Unbounded original round helper')
            function=(va,va+end,0)
        functions[function[0]]=function
    jobs,_,helper=decode(pe,list(functions.values()),out,iced);bodies=[]
    for job,(va,end,_)in zip(jobs,functions.values()):
        offset=pe.offset(va,end-va);raw=pe.data[offset:offset+end-va]
        bodies.append({'va':f'0x{va:X}','ownerEntryVA':f'0x{va:X}','endExclusive':f'0x{end:X}','fileOffset':offset,
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions']})
    code={i['address']:i for b in bodies for i in b['instructions']}
    for address,text in [(0x180879044,'cvtss2sd xmm6,xmm6'),(0x180879059,'call 0000000180018410h'),(0x180879063,'cvttsd2si eax,xmm0')]:
        if code[address]['text']!=text:raise ValueError('Round-to-int widen/round/native invalid conversion changed')
    constants=[]
    for va,value in [(0x186A1F4D8,0.5),(0x186A1F540,1.0),(0x186A1FF78,-0.5)]:
        offset=pe.offset(va,8);raw=pe.data[offset:offset+8]
        if struct.unpack('<d',raw)[0]!=value:raise ValueError('Round-even original double literal differs')
        constants.append({'va':f'0x{va:X}','fileOffset':offset,'bytesHex':raw.hex(),'value':value})
    return {'originalApis':apis,'nativeBodies':bodies,'roundingConstants':constants,'decoder':identity(helper),
        'scope':'Selected original external math declarations/registered bodies and compiler round wrapper. Float widens to double, midpoint-even rounding uses retained fractional/odd-integer branches, then CVTTSD2SI produces int-minimum for invalid conversion. CRT modf/floor/ceil and full floating-point environment remain external boundaries; no original execution.'}
