"""Offline engine/default and exception-support identities for lifecycle recovery."""
import hashlib
import struct
from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import decode
from inspect_type_contracts import constant_value


def collect_dependencies(pe,c,out,iced):
    functions={};apis=[];enums=[]
    def region(entry):
        item=pe.function(entry)
        if not item or item[0]!=entry:
            offset=pe.offset(entry,4096);padding=pe.data[offset:offset+4096].find(b'\xcc\xcc')
            if padding<0:raise ValueError('Unbounded selected lifecycle dependency')
            item=(entry,entry+padding,0)
        functions[entry]=item
    selected={('UnityEngine.Object','FindObjectsByType',3),('UnityEngine.Object','op_Implicit',1),
        ('UnityEngine.Debug','LogException',1)}
    for ti,t in enumerate(c.tables['typeDefinitions']):
        owner=(t['namespace']+'.'if t['namespace']else '')+t['name']
        for mi in range(max(t['methodStart'],0),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi]
            if (owner,m['name'],m['parameterCount'])not in selected or m['genericContainerIndex']>=0:continue
            module=c.modules[c.meta['images'][t['imageIndex']]['name']]
            pointer=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)+((m['token']&0xffffff)-1)*8
            entry=pe.q(pointer);region(entry)
            apis.append({'declaringType':owner,'methodIndex':mi,'originalToken':f"0x{m['token']:08X}",
                'method':m['name'],'nativeVA':f'0x{entry:X}','pointerFileOffset':pointer,
                'returnTypeContract':c.describe_type(m['returnType']),
                'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])}for p in method_parameters(c.tables['parameters'],m)]})
    if len(apis)!=3:raise ValueError('Exact lifecycle original engine API inventory differs')
    # Original generic Object.FindObjectsByType<T>(inactive,sort) registered body,
    # plus EH holder/unwrap and object-null guard compiler primitives.
    for entry in [0x182C25650,0x180002890,0x1800048A0,0x1800048B0,0x18068D6A4,0x1805E0860]:region(entry)
    decoded,_,helper=decode(pe,list(functions.values()),out,iced)
    bodies=[]
    for job,(entry,end,_)in zip(decoded,functions.values()):
        offset=pe.offset(entry,end-entry);raw=pe.data[offset:offset+end-entry]
        bodies.append({'ownerEntryVA':f'0x{entry:X}','va':f'0x{entry:X}','endExclusive':f'0x{end:X}',
            'fileOffset':offset,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions'],
            'scope':'Original registered external engine wrapper or explicitly selected compiler EH holder primitive; retained for binding, not independently reimplemented.'})
    defaults={r['fieldIndex']:r for r in c.tables['fieldDefaultValues']};s=c.meta['sections']['fieldAndParameterDefaultValueData']
    pool=c.metadata[s['offset']:s['offset']+s['size']]
    for ti,t in enumerate(c.tables['typeDefinitions']):
        if(t['namespace'],t['name'])not in {('UnityEngine','FindObjectsInactive'),('UnityEngine','FindObjectsSortMode')}:continue
        wanted='Exclude'if t['name']=='FindObjectsInactive'else'InstanceID'
        for fi in range(t['fieldStart'],t['fieldStart']+t['field_count']):
            f=c.tables['fields'][fi]
            if f['name']!=wanted:continue
            r=defaults[fi];value,end=constant_value(pool,r['dataIndex'],c.types[r['typeIndex']]['kind'])
            expected=0 if wanted=='Exclude'else 1
            if value!=expected:raise ValueError('Observed FindObjectsByType enum operand differs')
            enums.append({'typeDefinitionIndex':ti,'declaringType':t['namespace']+'.'+t['name'],
                'fieldIndex':fi,'originalToken':f"0x{f['token']:08X}",'field':wanted,'value':value,
                'metadataFileOffset':s['offset']+r['dataIndex'],'bytesHex':pool[r['dataIndex']:end].hex()})
    if len(enums)!=2:raise ValueError('Exact scene enumeration operands lack original enum identities')
    find=next(a for a in apis if a['method']=='FindObjectsByType')
    if [p['name']for p in find['parameters']]!=['type','findObjectsInactive','sortMode']:
        raise ValueError('Original FindObjectsByType argument order differs')
    literals=[]
    for va,expected in [(0x1869BD730,'Object'),(0x1869BD720,'System')]:
        offset=pe.offset(va,len(expected)+1);raw=pe.data[offset:offset+len(expected)+1]
        if raw!=expected.encode()+b'\0':raise ValueError('Original runtime default class literal differs')
        literals.append({'va':f'0x{va:X}','fileOffset':offset,'bytesHex':raw.hex(),'value':expected})
    runtime=bodies[-1];instructions={i['address']:i for i in runtime['instructions']}
    for address,text in [(0x1805E153F,'lea r8,[1869BD730h]'),(0x1805E1546,'lea rdx,[1869BD720h]'),
        (0x1805E154D,'call 00000001806546C0h'),(0x1805E1552,'mov [1875E0230h],rax')]:
        if instructions[address]['text']!=text:raise ValueError('Runtime System.Object default initialization operand/order differs')
    default={'runtimeInitializeVA':'0x1805E0860','namespace':'System','name':'Object','defaultSlotVA':'0x1875E0230',
        'namespaceOperandVA':'0x1805E1546','nameOperandVA':'0x1805E153F','lookupCallVA':'0x1805E154D',
        'lookupTargetVA':'0x1806546C0','publicationVA':'0x1805E1552','literalRanges':literals,
        'scope':'Original initializer passes literal System/Object then publishes the returned class in slot0x1875E0230, matching installed Runtime.cpp DEFAULTS_INIT(object_class) and Il2CppDefaults member offset16. The external class lookup/runtime is not executed.'}
    return {'runtimeDefaultObject':default,'originalApis':apis,'engineEnumLiterals':enums,'nativeBodies':bodies,'decoder':identity(helper),
        'scope':'Original Object.FindObjectsByType(Type,inactive,sort), Object truth conversion, Debug.LogException and EH support regions bind explicit managed external boundaries. No engine or native runtime execution.'}
