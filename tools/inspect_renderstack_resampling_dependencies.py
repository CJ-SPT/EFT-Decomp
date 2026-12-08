"""Bind the original numeric wrapper/shared conversion boundary without executing it."""
import hashlib
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import decode
from inspect_buffers_recovery import identity


def collect_numeric(pe, contracts, output, iced):
    wanted={('UnityEngine','Mathf','FloorToInt',152017),('UnityEngine','Mathf','Sqrt',151997),('System','Math','Floor',106300)}
    apis=[]
    for namespace,owner,name,index in sorted(wanted):
        method=contracts.tables['methods'][index];typ=contracts.tables['typeDefinitions'][method['declaringType']]
        if(typ['namespace'],typ['name'],method['name'])!=(namespace,owner,name):raise ValueError('Original numeric boundary declaration differs')
        image=next(im for im in contracts.meta['images']if im['typeStart']<=method['declaringType']<im['typeStart']+im['typeCount'])
        module=contracts.modules[image['name']]
        offset=pe.offset(int(module['methodPointers'],16))+((method['token']&0xffffff)-1)*8
        entry=pe.q(offset)
        apis.append({'declaringType':namespace+'.'+owner,'method':name,'methodIndex':index,'originalToken':f"0x{method['token']:08X}",
            'nativeVA':f'0x{entry:X}','pointerFileOffset':offset,'pointerBytesHex':pe.data[offset:offset+8].hex(),
            'returnTypeContract':contracts.describe_type(method['returnType']),
            'parameters':[{**p,'typeContract':contracts.describe_type(p['typeIndex'])}for p in method_parameters(contracts.tables['parameters'],method)]})
    entries=sorted({int(a['nativeVA'],16)for a in apis}|{0x1806E3C60,0x1806B5498})
    ranges=[]
    for entry in entries:
        region=pe.function(entry)
        if region and region[0]!=entry:raise ValueError('Original numeric boundary entry is not its pdata start')
        if not region:
            offset=pe.offset(entry,4096);length=pe.data[offset:offset+4096].find(b'\xcc\xcc')
            if length<0:raise ValueError('Original numeric leaf/thunk lacks bounded padding')
            region=(entry,entry+length,0)
        ranges.append(region)
    jobs,_,helper=decode(pe,ranges,output,iced)
    bodies=[]
    for region,job in zip(ranges,jobs):
        begin,end,unwind=region;offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
        body={'va':f'0x{begin:X}','endExclusive':f'0x{end:X}','fileOffset':offset,'bytesHex':raw.hex(),
            'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions'],
            'boundary':'exact pdata'if unwind else 'bounded leaf/thunk through first double-INT3 padding',
            'scope':'Original selected external numeric wrapper/shared helper initial region, retained for API/float-width/floor/conversion identity. External CLR/CRT/class-init internals are not CFG-closed or promoted.'}
        if unwind:
            u=pe.offset(unwind,4);flags,_,count,_=pe.data[u:u+4];length=4+((count+1)&~1)*2
            length+=12 if flags>>3&4 else 4 if flags>>3&3 else 0
            body.update(unwindFileOffset=u,unwindBytesHex=pe.data[u:u+length].hex())
        bodies.append(body)
    return {'originalApis':apis,'nativeBodies':bodies,'decoder':identity(helper),
        'scope':'Matching original Mathf.FloorToInt/Sqrt and System.Math.Floor declarations/module slots plus shared1806E3C60 and floor1806B5498 retain caller float32â†’float64â†’Roundâ†’CVTTSD2SI evidence. No original numeric/runtime code executes; host fixture conversion tests have explicit finite/NaN/range scope.'}
