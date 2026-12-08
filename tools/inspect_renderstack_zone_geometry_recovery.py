"""Rebind and verify the original RenderStack zone geometry source and contracts.

Native inspection is repeated from original metadata/module registration. Managed
checks execute actual recovered source with existing editor Unity math DLLs.
"""
import hashlib
import json
from pathlib import Path
import re
import subprocess

from inspect_buffers_recovery import identity
from inspect_renderstack_zone_geometry import collect
from recover_renderstack_volumes import member_body, normalized

ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
SOURCE='RenderStackStructure/Volumes/VolumeZoneGeometry.cs'
PROJECT='tools/verify-renderstack-zone-geometry/VerifyRenderStackZoneGeometry.csproj'
NATIVE='evidence/renderstack-zone-geometry-native.json'
PROOF='evidence/renderstack-zone-geometry-recovery.json'
UNITY=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\Managed\UnityEngine')

EXPECTED_BODIES={'0x06001075': 'WorldToLocal = worldToLocal;\nMin = min;\nMax = max;\nScale = scale;\nWorldVolume = worldVolume;\nInvBlendDistanceSq = invBlendDistanceSq;\nBottomOpacity = bottomOpacity;\nTopOpacity = topOpacity;\nAllOpaque = math.all(bottomOpacity == 1f) && math.all(topOpacity == 1f) ? (byte)1 : (byte)0;', '0x0600106F': 'float4x4 matrix = localToWorld;\nfloat determinant = math.determinant(matrix);\nfloat3 scale = GetScale(matrix);\nreturn GetError(matrix, blendDistance, determinant, scale);', '0x06001070': 'data = default;\nfloat determinant = math.determinant(localToWorld);\nfloat3 scale = GetScale(localToWorld);\nError validation = GetError(localToWorld, blendDistance, determinant, scale);\nif (validation != Error.None)\n{\n    error = validation;\n    return false;\n}\nfloat3 extents = (math.abs(localToWorld.c0.xyz) + math.abs(localToWorld.c1.xyz) + math.abs(localToWorld.c2.xyz)) * 0.5f;\nfloat3 min = localToWorld.c3.xyz - extents - blendDistance;\nfloat3 max = localToWorld.c3.xyz + extents + blendDistance;\nfloat invBlendDistanceSq = blendDistance > 0f ? 1f / (blendDistance * blendDistance) : 0f;\ndata = new Data(worldToLocal, min, max, scale, math.abs(determinant), invBlendDistanceSq, bottomOpacity, topOpacity);\nerror = Error.None;\nreturn true;', '0x06001071': 'return error switch\n{\n    Error.DegenerateTransform => "a degenerate transform",\n    Error.ShearedTransform => "a sheared transform",\n    _ => "invalid data",\n};', '0x06001072': 'if (determinant == 0f)\n{\n    return Error.DegenerateTransform;\n}\nif (blendDistance > 0f && !IsOrthogonal(localToWorld, scale))\n{\n    return Error.ShearedTransform;\n}\nreturn Error.None;', '0x06001073': 'float3 x = matrix.c0.xyz / scale.x;\nfloat3 y = matrix.c1.xyz / scale.y;\nfloat3 z = matrix.c2.xyz / scale.z;\nreturn math.abs(math.dot(x, y)) <= 0.001f\n    && math.abs(math.dot(x, z)) <= 0.001f\n    && math.abs(math.dot(y, z)) <= 0.001f;', '0x06001074': 'return new float3(math.length(matrix.c0.xyz), math.length(matrix.c1.xyz), math.length(matrix.c2.xyz));'}

BEHAVIOR={
    0x106F:'Convert Matrix4x4 columns to float4x4, compute full determinant and XYZ column lengths, then apply determinant-zero and conditional shear rules.',
    0x1070:'Clear out Data first. Return false with degeneracy or positive-blend shear error; otherwise preserve caller inverse, compute world AABB from absolute basis sums and raw blend distance, preserve positive scale lengths, absolute full4x4 determinant and positive-only inverse blend square.',
    0x1071:'Return metadata-bound degenerate/sheared messages for exact error bytes1/2 and invalid data for every other byte.',
    0x1072:'Only determinant equal to signed zero is degenerate. Only strictly positive blend distance tests orthogonality. Nonfinite values retain ordered comparison semantics.',
    0x1073:'Divide each XYZ basis column by its supplied scale. Require each absolute normalized pair dot product to be ordered <=0.001f, short-circuiting in XY/XZ/YZ order.',
    0x1074:'Return lengths of first three column XYZ values; ignore translation and fourth components.',
    0x1075:'Copy all constructor arguments without normalization. AllOpaque is byte1 exactly when all eight bottom/top components compare equal to1f, otherwise byte0.'}


def shape(value):
    if isinstance(value,list):return [shape(x) for x in value]
    if isinstance(value,dict):return {k:shape(v) for k,v in value.items() if k not in {'token','body'}}
    return value


def run(command,log):
    p=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,timeout=180)
    log.write_text(p.stdout+p.stderr,encoding='utf-8')
    if p.returncode:raise ValueError('verification command failed: '+str(log))
    return p.stdout


def main():
    out=ROOT/'out/renderstack-zone-geometry/final';out.mkdir(exist_ok=True,parents=True)
    inputs=[ROOT/'tools/inspect_renderstack_zone_geometry_recovery.py',ROOT/'tools/inspect_renderstack_zone_geometry.py',ROOT/'tools/recover_renderstack_volumes.py',
        ROOT/PROJECT,ROOT/'tools/verify-renderstack-zone-geometry/Program.cs',ROOT/'Directory.Build.props',
        UNITY/'UnityEngine.CoreModule.dll',UNITY/'UnityEngine.MathematicsModule.dll',GAME/'IL2CPP Dump/DummyDll/RenderStack.dll',
        ROOT/'tools/read_global_events_contracts.ps1',ROOT/'out/animation-reference-inputs/Il2CppDummyDll.dll',
        ROOT/'tools/Prepare-AnimationReferences.ps1',ROOT/'out/animation-reference-inputs/reference-provenance.json',GAME/'SPT_Runtime/Mono.Cecil.dll',ROOT/'src/RenderStack'/SOURCE]
    snapshots=[identity(p) for p in inputs]
    native=collect()
    if len(native['methods'])!=7 or len(native['declarations'])!=3:raise ValueError('native closure count differs')
    # Bind helper tables as well as code ranges to the current original artifacts.
    binary=Path(native['binary']['path']).read_bytes()
    for b in native['nativeBodies']+native['dependencyNativeBodies']:
        raw=bytes.fromhex(b['bytesHex']);current=binary[b['fileOffset']:b['fileOffset']+len(raw)]
        if current!=raw or hashlib.sha256(current).hexdigest()!=b['sha256']:raise ValueError('native range changed')
    literals={r['va']:r['literal'] for r in native['metadataUsageSlots']}
    if literals!={'0x1872C2E48':'a degenerate transform','0x187293900':'invalid data','0x1872C2E58':'a sheared transform'}:raise ValueError('original error literal bindings differ')
    constants={r['va']:r['bytesHex'][:8] for r in native['referencedData']}
    if any(constants[a]!=v for a,v in {'0x186A1E9D4':'6f12833a','0x186A1F308':'0000803f','0x186A1EED4':'0000003f'}.items()):raise ValueError('native numeric constants differ')
    runs=[]
    for config in ['Release','Debug']:
        log=out/(config+'.log');text=run(['dotnet','run','--project',PROJECT,'--configuration',config],log)
        match=re.search(r'RENDERSTACK_ZONE_GEOMETRY_OK checks=(\d+)',text)
        if not match:raise ValueError('actual-source verifier marker absent')
        runs.append({'configuration':config,'status':'passed','checks':int(match[1]),'log':identity(log)})
    template=ROOT/'tools/read_global_events_contracts.ps1';helper=out/'read-selected-contracts.ps1'
    reader=template.read_text(encoding='utf-8-sig')
    before='types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after="types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @('RenderStackStructure.Volumes.VolumeZoneGeometry','RenderStackStructure.Volumes.VolumeZoneGeometry/Error','RenderStackStructure.Volumes.VolumeZoneGeometry/Data') } | ForEach-Object {"
    if reader.count(before)!=1:raise ValueError('contract template changed')
    helper.write_text(reader.replace(before,after),encoding='utf-8')
    contracts=out/'selected-contracts.json'
    assembly=ROOT/'out/managed/VerifyRenderStackZoneGeometry/Release/net9.0/GameAssembly.RenderStackZoneGeometry.Verification.dll'
    run(['pwsh','-NoProfile','-File',str(helper),'-CecilPath',str(GAME/'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath',str(GAME/'IL2CPP Dump/DummyDll/RenderStack.dll'),'-RecoveredPath',str(assembly),'-OutputPath',str(contracts)],out/'contract-reader.log')
    original,recovered=json.loads(contracts.read_text(encoding='utf-8-sig'))
    for r in [original,recovered]:r['types'].sort(key=lambda t:t['name'])
    if shape(original['types'])!=shape(recovered['types']):raise ValueError('logical declarations differ: '+str(contracts))
    if len(original['types'])!=3 or sum(len(t['methods']) for t in original['types'])!=7 or sum(len(t['fields']) for t in original['types'])!=13:raise ValueError('logical declaration counts differ')
    methods=[];text=(ROOT/'src/RenderStack'/SOURCE).read_text()
    for m in native['methods']:
        token=m['originalToken'];a,start,end=member_body(text,m['token']);header=text[a:start]
        if not re.search(r'RVA\s*=\s*"'+re.escape(m['nativeRva'])+'"',header):raise ValueError('source address association differs')
        lines=text[start+1:end-1].strip().splitlines()
        expected=['// Reimplemented token='+token+' nativeRVA='+m['nativeRva']+'.','// Evidence: '+NATIVE+'.']
        if [line.strip() for line in lines[:2]]!=expected:raise ValueError('source provenance differs')
        body='\n'.join(lines[2:]).strip()
        if normalized(body)!=normalized(EXPECTED_BODIES[token]):raise ValueError('reviewed body differs: '+token)
        ranges=[{k:b[k] for k in ['va','rva','fileOffset','endExclusive','sha256']} for b in native['nativeBodies'] if token in b['originalTokens']]
        if not ranges:raise ValueError('native body missing')
        methods.append({'originalToken':token,'dummyToken':token,'methodIndex':m['methodIndex'],'typeDefinitionIndex':m['typeDefinitionIndex'],
            'declaringType':m['declaringType'],'sourceFile':SOURCE,'method':m['name'],'signature':header.strip(),'nativeRva':m['nativeRva'],
            'nativeBodies':ranges,'body':body,'behavior':BEHAVIOR[int(token,16)&0xffffff],'status':'managed-verified',
            'sourceBodyNormalizedSha256':hashlib.sha256(normalized(body).encode()).hexdigest()})
    if 'UNRECOVERED IL2CPP BODY' in text:raise ValueError('unknown body remains in selected closure')
    data=next(t for t in native['declarations'] if t['name']=='Data')
    for f in data['fields']:
        match=re.search(r'\[Token\(Token\s*=\s*"0x0?'+f"{f['token']:X}"+r'"\)\]\s*\[FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]',text)
        if not match or int(match[1],16)!=f['nativeOffset']-16:raise ValueError('original value-type offset differs from source annotation')
    by_token={int(t['token'],16):t for t in original['types']}
    reviewed_types=[{'declaringType':by_token[t['token']]['name'],'typeDefinitionIndex':t['typeDefinitionIndex'],
        'originalTypeToken':f"0x{t['token']:08X}",'fieldCount':t['field_count'],'methodCount':t['method_count'],
        'sourceFile':SOURCE,'wholeTypeReimplemented':True,'wholeAssemblyReimplemented':False} for t in native['declarations']]
    for r in snapshots+native['readerInputs']+[native['binary'],native['metadata'],native['registration']]:
        if identity(Path(r['path']))['sha256']!=r['sha256']:raise ValueError('input changed during verification: '+r['path'])
    report={'schemaVersion':1,'assembly':'RenderStack','status':'managed-verified','scope':'Seven native-backed zone geometry bodies and three independently compared logical type declarations, including the nested byte enum and readonly data struct.',
        'binary':native['binary'],'metadata':native['metadata'],'nativeEvidence':identity(ROOT/NATIVE),'proofTool':identity(Path(__file__)),
        'methods':methods,'sourceFiles':[{'sourceFile':SOURCE,'sha256':identity(ROOT/'src/RenderStack'/SOURCE)['sha256']}],
        'reviewedTypes':reviewed_types,'counts':{'types':3,'fields':13,'methods':7,'unknownBodiesInSelectedTypes':0},
        'managedVerification':{'project':PROJECT,'runs':runs,'dependencies':[identity(UNITY/name) for name in ['UnityEngine.CoreModule.dll','UnityEngine.MathematicsModule.dll']],
            'dependencyExecution':'Existing Unity6000.5.7f1 editor DLLs supply real managed float vectors/matrices and pure math. No fixture types are substituted; no engine or original client process is launched.'},
        'contractComparison':{'status':'passed','types':3,'methods':7,'fields':13,'nativeFieldOffsetsChecked':9,'retainedContracts':identity(contracts),'readerTemplate':identity(template),'derivedReader':identity(helper)},
        'verificationInputs':snapshots,
        'limitations':['Original game/native code is read as bytes and not loaded or executed. Full RenderStack compilation or rendering is not established.',
            'Managed checks use existing editor Unity math/CoreModule artifacts, recorded by hashes. Their full binary equivalence to game dependencies is not established; selected arithmetic and dependency call identities are corroborated by retained original native bodies.',
            'Managed JIT floating-point environment, NaN payload selection during arithmetic and exact original native code generation are not established. Constructor copy bit patterns and field layout are tested separately.',
            'The native square-root helper normal path is retained; its negative-input runtime helper and class initialization are external. Geometry squares nonnegative finite components before square root; nonfinite arithmetic follows managed dependency behavior.']}
    target=ROOT/PROOF;target.write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'output':str(target),'methods':7,'types':3,'fields':13,'checksPerConfiguration':runs[0]['checks'],'status':'passed'}))


if __name__=='__main__':main()
