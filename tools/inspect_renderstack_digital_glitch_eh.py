"""Original Digital Glitch Render FH4/finally closure; static bytes only."""
import hashlib
import struct
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_runtime_startup import decode
from inspect_renderstack_coordination_eh import collect_cleanup_dependencies


def read_fh4_tables(pe,entry):
    """Independently replay table addresses and semantics without decoding/writing."""
    regions=[]
    def retain(start,end,role):
        raw=pe.data[start:end];regions.append({'role':role,'fileOffset':start,'sizeBytes':end-start,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest()})
    def uint(cursor):
        first=pe.data[cursor];length=1 if first&1==0 else 2 if first&3==1 else 3 if first&7==3 else 4 if first&15==7 else 5
        raw=pe.data[cursor:cursor+length]
        if len(raw)!=length:raise ValueError('Truncated FH4 integer')
        return(int.from_bytes(raw,'little')>>length if length<5 else int.from_bytes(raw[1:],'little')),cursor+length
    function=pe.function(entry);u=pe.offset(function[2],4);vf,_,count,_=pe.data[u:u+4]
    if vf!=0x19:raise ValueError('Original Glitch unwind flags/version differ')
    pointer=u+4+((count+1)//2)*4;handler,info=struct.unpack_from('<II',pe.data,pointer);retain(u,pointer+8,'coordination unwind codes, handler and FH4 pointer')
    info=pe.offset(pe.base+info,13)
    if pe.data[info]!=0x38:raise ValueError('Unsupported original FH4 header')
    unwind_map,try_map,ip_map=struct.unpack_from('<iii',pe.data,info+1);retain(info,info+13,'coordination FH4 function info')
    cursor=pe.offset(pe.base+unwind_map);start=cursor;count,cursor=uint(cursor);unwind=[]
    for _ in range(count):
        value,cursor=uint(cursor);row={'nextOffset':value>>2,'kind':value&3}
        if value&3:action=struct.unpack_from('<i',pe.data,cursor)[0];cursor+=4;row['actionVA']=f'0x{pe.base+action:X}'
        if value&3 in(1,2):row['objectFrameOffset'],cursor=uint(cursor)
        unwind.append(row)
    retain(start,cursor,'coordination FH4 unwind actions')
    cursor=pe.offset(pe.base+try_map);start=cursor;count,cursor=uint(cursor);tries=[]
    for _ in range(count):
        low,cursor=uint(cursor);high,cursor=uint(cursor);catch_high,cursor=uint(cursor);handlers=struct.unpack_from('<i',pe.data,cursor)[0];cursor+=4;tries.append({'tryLow':low,'tryHigh':high,'catchHigh':catch_high,'handlersRVA':handlers})
    retain(start,cursor,'FH4 try blocks');catches=[]
    for tr in tries:
        cursor=pe.offset(pe.base+tr['handlersRVA']);start=cursor;count,cursor=uint(cursor)
        for _ in range(count):
            header=pe.data[cursor];cursor+=1;adjectives,cursor=uint(cursor);type_rva=struct.unpack_from('<i',pe.data,cursor)[0];cursor+=4;obj=None
            if header&4:obj,cursor=uint(cursor)
            target=struct.unpack_from('<i',pe.data,cursor)[0];cursor+=4;continuation,cursor=uint(cursor)
            offset=pe.offset(pe.base+type_rva,16);end=pe.data.index(0,offset+16,offset+128);name=pe.data[offset+16:end].decode('ascii');retain(offset,end+1,'coordination native catch RTTI '+name)
            catches.append({'header':header,'nativeType':name,'adjectives':adjectives,'catchObjectFrameOffset':obj,'funcletVA':f'0x{pe.base+target:X}','continuationVA':f'0x{entry+continuation:X}'})
        retain(start,cursor,'FH4 catch handler descriptors')
    cursor=pe.offset(pe.base+ip_map);start=cursor;count,cursor=uint(cursor);ip=entry;states=[]
    for _ in range(count):
        delta,cursor=uint(cursor);state,cursor=uint(cursor);ip+=delta;states.append({'va':f'0x{ip:X}','state':state-1})
    retain(start,cursor,'coordination FH4 instruction/state map')
    return{'entryVA':f'0x{entry:X}','handlerVA':f'0x{pe.base+handler:X}','tryBlocks':tries,'unwindEntries':unwind,'catchHandlers':catches,'instructionStates':states,'rawRegions':regions}


def collect_render_eh(pe,output,iced):
    output=Path(output);entry=0x184A27BF0
    bodies,contract=collect_cleanup_dependencies(pe,entry,output/'fh4',iced)
    for body in bodies:
        region=pe.function(int(body['va'],16));body['unwindVA']=f'0x{region[2]:X}'
        if region[2]:
            u=pe.offset(region[2],4);vf,_,codes,_=pe.data[u:u+4];size=4+((codes+1)//2)*4+(12 if vf>>3&4 else 8 if vf>>3&3 else 0)
            body.update(unwindFileOffset=u,unwindBytesHex=pe.data[u:u+size].hex())
    if contract['handlerVA']!='0x18068CF78' or [(r['tryLow'],r['tryHigh'],r['catchHigh'])for r in contract['tryBlocks']]!=[(1,1,2)]:raise ValueError('Digital Glitch original EH handler/try range differs')
    if contract['unwindEntries']!=[{'nextOffset':1,'kind':1,'actionVA':'0x180545E60','objectFrameOffset':120},{'nextOffset':6,'kind':0},{'nextOffset':7,'kind':0}]:raise ValueError('Digital Glitch original cleanup action/object slot differs')
    expected=[('0x184A27C60',-1),('0x184A281FD',1),('0x184A2853A',-1),('0x184A2858B',1),('0x184A285D2',-1)]
    if [(r['va'],r['state'])for r in contract['instructionStates']]!=expected or {r['continuationVA']for r in contract['catchHandlers']}!={'0x184A28546'}:raise ValueError('Digital Glitch original cleanup scope/continuation differs')
    helper=0x184A285E0;region=pe.function(helper)
    if region is None or region[:2]!=(helper,0x184A28837):raise ValueError('Digital Glitch original finally helper pdata extent differs')
    jobs,_,decoder=decode(pe,[region],output/'cleanup-helper',iced);begin,end,unwind=region;position=pe.offset(begin,end-begin);raw=pe.data[position:position+end-begin]
    cleanup={'va':f'0x{begin:X}','ownerEntryVA':f'0x{begin:X}','endExclusive':f'0x{end:X}','fileOffset':position,'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':jobs[0]['instructions'],'scope':'Original finally helper: Unity liveness then release first temporary, followed by second; no reset or inner catch, so first-release failure skips second.'}
    if unwind:
        u=pe.offset(unwind,4);vf,_,count,_=pe.data[u:u+4];size=4+((count+1)//2)*4+(12 if vf>>3&4 else 4 if vf>>3&3 else 0)
        cleanup.update(unwindVA=f'0x{unwind:X}',unwindFileOffset=u,unwindBytesHex=pe.data[u:u+size].hex())
    action=next(b for b in bodies if b['va']=='0x180545E60');main=next(b for b in bodies if b['va']==f'0x{entry:X}')
    if not any(i.get('nearTarget')==helper for i in action['instructions']) or not any(i['address']==0x184A2853F and i.get('nearTarget')==helper for i in main['instructions']):raise ValueError('Finally helper must be called both from normal continuation and original unwind action')
    contract.update(cleanupHelper=cleanup,decoderInputs=[contract['decoderHelper'],identity(decoder)],semanticScope='Original IL2CPP wrapper/abort catches implement a managed try/finally, not user catch clauses. Scope begins before conditional allocations and ends before normal cleanup. Allocation/filter/wrap/blit/composite failures enter the same first-then-second cleanup. Exceptions in first cleanup prevent second cleanup; handles remain retained. No original native execution.')
    return bodies,contract
