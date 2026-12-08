"""Bind opaque ICALL keys to registered original Unity wrappers, offline only."""
import hashlib
import re
import struct
import subprocess
import shutil
import json
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import decode


def collect_icall_wrappers(pe,c,bodies,out,iced):
    keys={}
    for b in bodies:
        instructions=b['instructions']
        for index,i in enumerate(instructions):
            if not i['text'].startswith('lea rcx,') or 'memoryAddress' not in i:continue
            va=i['memoryAddress']
            if not any(n.get('nearTarget')==0x1805DD390 for n in instructions[index+1:index+3]):continue
            offset=pe.offset(va);end=pe.data.index(0,offset,offset+256);raw=pe.data[offset:end+1]
            name=raw[:-1].decode('ascii')
            if not re.fullmatch('[a-zA-Z0-9_:.()]+',name):raise ValueError('unexpected ICALL key encoding')
            keys[va]={'va':f'0x{va:X}','fileOffset':offset,'bytesHex':raw.hex(),
                'sha256':hashlib.sha256(raw).hexdigest(),'opaqueName':name,'sourceSites':[]}
    for b in bodies:
        for i in b['instructions']:
            if i.get('memoryAddress') in keys:
                keys[i['memoryAddress']]['sourceSites'].append(f"0x{i['address']:X}")
    image=next(x for x in c.meta['images'] if x['name']=='UnityEngine.CoreModule.dll')
    mod=c.modules[image['name']];pointer=pe.offset(int(mod['methodPointers'],16),mod['methodPointerCount']*8)
    registered={}
    for ti in range(image['typeStart'],image['typeStart']+image['typeCount']):
        t=c.tables['typeDefinitions'][ti]
        for mi in range(max(0,t['methodStart']),t['methodStart']+t['method_count']):
            m=c.tables['methods'][mi];slot=(m['token']&0xffffff)-1
            va=pe.q(pointer+slot*8)
            if not va:continue
            registered.setdefault(va,[]).append({'methodIndex':mi,'typeDefinitionIndex':ti,
                'declaringType':t['namespace']+'.'+t['name'],'method':m['name'],
                'originalToken':f"0x{m['token']:08X}",'pointerFileOffset':pointer+slot*8,
                'parameters':[{**p,'typeContract':c.describe_type(p['typeIndex'])}for p in method_parameters(c.tables['parameters'],m)]})
    matches={};ranges={}
    for section in pe.sections:
        if not section['flags']&0x20000000:continue
        start=section['rawOffset'];end=start+section['rawSize'];cursor=start
        while True:
            cursor=pe.data.find(b'\x48\x8d\x0d',cursor,end)
            if cursor<0:break
            va=pe.base+section['rva']+cursor-start
            target=va+7+struct.unpack_from('<i',pe.data,cursor+3)[0]
            cursor+=3
            if target not in keys:continue
            f=pe.function(va)
            if f and f[0] in registered:
                ranges[f[0]]=f;matches.setdefault(target,[]).append({'siteVA':f'0x{va:X}',
                    'registeredEntryVA':f'0x{f[0]:X}','methods':registered[f[0]]})
    if set(matches)!=set(keys):raise ValueError('Opaque ICALL key lacks an original registered Unity wrapper: '+str(set(keys)-set(matches)))
    decoded,_,helper=decode(pe,list(ranges.values()),out,iced)
    retained=[]
    for job,f in zip(decoded,ranges.values()):
        begin,end,_=f;offset=pe.offset(begin,end-begin);raw=pe.data[offset:offset+end-begin]
        retained.append({'va':f'0x{begin:X}','fileOffset':offset,'endExclusive':f'0x{end:X}',
            'bytesHex':raw.hex(),'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions'],
            'methods':registered[begin],
            'scope':'Original registered Unity wrapper initial pdata range, retained for opaque ICALL identity and validation/order evidence only; no external implementation recovery or execution.'})
    for va,key in keys.items():key['registeredWrapperMatches']=matches[va]
    return {'keys':list(keys.values()),'nativeWrapperRegions':retained,'decoder':identity(helper),
        'scope':'Every opaque key used by selected generic bodies is associated with exact original Unity module method slot(s) and decoded wrapper LEA/call instructions.'}


def sdk_hashset_path():
    dotnet=shutil.which('dotnet')
    if not dotnet:raise ValueError('dotnet CLI missing')
    result=subprocess.run([dotnet,'--list-runtimes'],capture_output=True,text=True,timeout=30)
    if result.returncode:raise ValueError('dotnet inventory failed')
    rows=[(tuple(map(int,v.split('.'))),Path(d)/v/'System.Private.CoreLib.dll')for v,d in
        re.findall(r'^Microsoft\.NETCore\.App (9\.\d+\.\d+) \[([^\]]+)\]',result.stdout,re.M)]
    if not rows:raise ValueError('No installed .NET9 runtime for bounded HashSet comparison')
    return max(rows)[1]


def inspect_sdk_hashset(output,cecil):
    assembly=sdk_hashset_path();output.mkdir(parents=True,exist_ok=True)
    script=output/'read-hashset.ps1'
    script.write_text(r'''param([string]$CecilPath,[string]$AssemblyPath,[string]$OutputPath)
$ErrorActionPreference='Stop'
Add-Type -LiteralPath $CecilPath
$assembly=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($AssemblyPath)
try {
    $type=$assembly.MainModule.GetType('System.Collections.Generic.HashSet`1')
    if(!$type -or $assembly.Name.Version.Major -ne 9) {throw 'Expected installed .NET9 HashSet definition absent'}
    $methods=@($type.Methods | Where-Object {($_.Name -eq 'Remove' -and $_.Parameters.Count -eq 1) -or ($_.Name -eq 'Clear' -and $_.Parameters.Count -eq 0)})
    if($methods.Count -ne 2) {throw 'HashSet Remove/Clear selection differs'}
    $record=[ordered]@{assemblyIdentity=$assembly.Name.FullName;methods=@($methods | ForEach-Object {
        $method=$_
        [ordered]@{signature=$method.FullName;instructions=@($method.Body.Instructions | ForEach-Object ToString);
            storesVersion=@($method.Body.Instructions | Where-Object {$_.OpCode.Name -eq 'stfld' -and $_.Operand.Name -eq '_version'}).Count -gt 0}
    });methodBodiesExecuted=$false}
    if(@($record.methods | Where-Object storesVersion).Count) {throw 'Observed SDK HashSet version behavior changed; reconsider declared limitation'}
    [IO.File]::WriteAllText($OutputPath,(ConvertTo-Json -InputObject $record -Depth 10)+"`n")
} finally {$assembly.Dispose()}
''',encoding='utf-8')
    path=output/'sdk-hashset-il.json'
    result=subprocess.run(['pwsh','-NoProfile','-File',str(script),'-CecilPath',str(cecil),
        '-AssemblyPath',str(assembly),'-OutputPath',str(path)],capture_output=True,text=True,timeout=45)
    if result.returncode:raise ValueError('SDK HashSet reader failed: '+result.stdout+result.stderr)
    return {'assembly':identity(assembly),'reader':identity(script),'cecil':identity(cecil),'retainedIL':identity(path),
        'inspection':json.loads(path.read_text(encoding='utf-8-sig')),
        'scope':'Installed .NET9 HashSet Remove/Clear do not store _version, unlike original Mono HashSet helpers. Boundary fixtures do not claim native BCL equivalence for external/concurrent mutation or hypothetical engine reentrancy.'}
