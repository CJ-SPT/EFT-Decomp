"""Bounded original FH4 cleanup evidence for RenderStackRenderStack lifecycle."""
import hashlib
import struct
from inspect_buffers_recovery import identity
from inspect_runtime_startup import decode


def validate_fragments(bodies):
    """Reject missing conditional edges and fallthrough in each retained funclet."""
    groups = {}
    for body in bodies:
        instructions = groups.setdefault(body['ownerEntryVA'], {})
        for instruction in body['instructions']:
            address = instruction['address']
            if address in instructions:
                raise ValueError('overlapping native EH funclet instructions')
            instructions[address] = instruction
    for owner, instructions in groups.items():
        if int(owner, 16) not in instructions:
            raise ValueError('EH funclet original entry is absent')
        for instruction in instructions.values():
            flow = instruction['flow']
            if flow == 'ConditionalBranch' and instruction['nearTarget'] not in instructions:
                raise ValueError('EH funclet conditional branch leaves retained region')
            if flow in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch') and instruction['address'] + instruction['length'] not in instructions:
                raise ValueError('EH funclet fallthrough leaves retained region')

def collect_cleanup_dependencies(pe, entry, output, iced):
    """Retain RenderStack lifecycle's complete pdata body and its FH4 cleanup/catch funclets.

    FH4 layout: Microsoft ehdata4_export.h, also described at
    https://devblogs.microsoft.com/cppblog/making-cpp-exception-handling-smaller-x64/
    The bounded parser rejects layouts beyond the observed non-separated case.
    """
    function=pe.function(entry)
    if not function or function[0]!=entry:
        raise ValueError('original predicate RenderStack lifecycle lacks its exact unwind range')
    regions=[]
    def retain(offset,size,role):
        raw=pe.data[offset:offset+size]
        if len(raw)!=size:raise ValueError('truncated original RenderStack lifecycle EH metadata')
        regions.append({'role':role,'fileOffset':offset,'sizeBytes':size,
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest()})
    def uint(cursor):
        first=pe.data[cursor]
        length=1 if first&1==0 else 2 if first&3==1 else 3 if first&7==3 else 4 if first&15==7 else 5
        raw=pe.data[cursor:cursor+length]
        if len(raw)!=length:raise ValueError('truncated FH4 compressed integer')
        value=int.from_bytes(raw,'little')>>length if length<5 else int.from_bytes(raw[1:],'little')
        return value,cursor+length
    u=pe.offset(function[2],4)
    flags,_,codes,_=struct.unpack_from('<BBBB',pe.data,u)
    if flags!=0x19:raise ValueError('original RenderStack lifecycle unwind flags differ')
    pointer=u+4+((codes+1)//2)*4
    handler_rva,info_rva=struct.unpack_from('<II',pe.data,pointer)
    retain(u,pointer+8-u,'RenderStack lifecycle unwind codes, handler and FH4 pointer')
    info=pe.offset(pe.base+info_rva,13)
    if pe.data[info]!=0x38:raise ValueError('unsupported original RenderStack lifecycle FH4 header')
    unwind_map,try_map,ip_map=struct.unpack_from('<iii',pe.data,info+1)
    retain(info,13,'RenderStack lifecycle FH4 function info')
    cursor=pe.offset(pe.base+unwind_map);start=cursor
    count,cursor=uint(cursor)
    if not 1<=count<=8:raise ValueError('unexpected original RenderStack lifecycle unwind map size')
    unwind_entries=[];action_targets=set()
    for _ in range(count):
        value,cursor=uint(cursor);kind=value&3
        item={'nextOffset':value>>2,'kind':kind}
        if kind:
            action=struct.unpack_from('<i',pe.data,cursor)[0];cursor+=4
            item['actionVA']=f'0x{pe.base+action:X}';action_targets.add(pe.base+action)
        if kind in (1,2):item['objectFrameOffset'],cursor=uint(cursor)
        unwind_entries.append(item)
    retain(start,cursor-start,'RenderStack lifecycle FH4 unwind actions')
    cursor=pe.offset(pe.base+try_map);start=cursor
    count,cursor=uint(cursor)
    if not 1<=count<=16:raise ValueError('unsupported try count')
    tries=[]
    for _ in range(count):
        low,cursor=uint(cursor);high,cursor=uint(cursor);catch_high,cursor=uint(cursor)
        handlers=struct.unpack_from('<i',pe.data,cursor)[0];cursor+=4
        tries.append({'tryLow':low,'tryHigh':high,'catchHigh':catch_high,'handlersRVA':handlers})
    retain(start,cursor-start,'FH4 try blocks')
    catches=[];catch_targets=set()
    for tr in tries:
      cursor=pe.offset(pe.base+tr['handlersRVA']);start=cursor
      count,cursor=uint(cursor)
      if count not in (1,2):raise ValueError(f'unexpected cleanup catch count entry={entry:X} count={count}')
      for _ in range(count):
          header=pe.data[cursor];cursor+=1
          if header not in (0x13,0x17):raise ValueError('unsupported RenderStack lifecycle FH4 handler descriptor')
          adjectives,cursor=uint(cursor)
          type_rva=struct.unpack_from('<i',pe.data,cursor)[0];cursor+=4
          catch_object=None
          if header&4:catch_object,cursor=uint(cursor)
          target=struct.unpack_from('<i',pe.data,cursor)[0];cursor+=4
          continuation,cursor=uint(cursor)
          if adjectives!=8:raise ValueError('unsupported cleanup adjectives')
          offset=pe.offset(pe.base+type_rva,16)
          end=pe.data.index(0,offset+16,offset+128)
          name=pe.data[offset+16:end].decode('ascii')
          retain(offset,end+1-offset,'RenderStack lifecycle native catch RTTI '+name)
          catch_targets.add(pe.base+target)
          catches.append({'header':header,'nativeType':name,'adjectives':adjectives,
              'catchObjectFrameOffset':catch_object,'funcletVA':f'0x{pe.base+target:X}',
              'continuationVA':f'0x{entry+continuation:X}'})
      retain(start,cursor-start,'FH4 catch handler descriptors')
    if {row['nativeType'] for row in catches}not in ({'.?AUIl2CppExceptionWrapper@@'},{'.?AUIl2CppNativeThreadAbortException@@','.?AUIl2CppExceptionWrapper@@'}):
        raise ValueError('Original lifecycle catch RTTI inventory differs')
    cursor=pe.offset(pe.base+ip_map);start=cursor
    count,cursor=uint(cursor)
    if not 1<=count<=32:raise ValueError('original RenderStack lifecycle IP map size differs')
    ip=entry;states=[]
    for _ in range(count):
        delta,cursor=uint(cursor);value,cursor=uint(cursor);ip+=delta
        states.append({'va':f'0x{ip:X}','state':value-1})
    retain(start,cursor-start,'RenderStack lifecycle FH4 instruction/state map')
    targets={entry}|action_targets|catch_targets
    ranges=[]
    for va in sorted(targets):
        region=pe.function(va)
        if not region or region[0]!=va:raise ValueError('RenderStack lifecycle cleanup entry lacks exact pdata range')
        ranges.append(region)
    decoded,_,decoder_helper=decode(pe,ranges,output,iced)
    bodies=[]
    for job,region in zip(decoded,ranges):
        begin,end,_=region;offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
        role='original selected method main body' if begin==entry else 'original RenderStack lifecycle EH cleanup/catch funclet'
        bodies.append({'va':f'0x{begin:X}','fileOffset':offset,'endExclusive':f'0x{end:X}',
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),
            'instructions':job['instructions'],'scope':role})
    validate_fragments([{'ownerEntryVA':b['va'],**b} for b in bodies])
    return bodies,{'entryVA':f'0x{entry:X}','handlerVA':f'0x{pe.base+handler_rva:X}',
        'tryBlocks':tries,'unwindEntries':unwind_entries,'catchHandlers':catches,'instructionStates':states,'rawRegions':regions,
        'decoderHelper':identity(decoder_helper),
        'formatReference':'https://github.com/light-tech/MSCpp/blob/master/include/msvc/ehdata4_export.h',
        'scope':'Complete predicate RenderStack lifecycle pdata region, native catches, continuation and unwind cleanup actions; no original execution.'}
