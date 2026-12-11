"""Static recovery data and helpers for RenderStack zone geometry."""
from pathlib import Path
import subprocess
ROOT=Path(__file__).resolve().parents[1]
GAME=ROOT.parent.parent
SOURCE='RenderStackStructure/Volumes/VolumeZoneGeometry.cs'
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
