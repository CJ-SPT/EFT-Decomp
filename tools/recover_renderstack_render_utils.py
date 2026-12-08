"""Install reviewed RenderStack utility bodies, preserving prior lifetime helpers."""
import argparse
from pathlib import Path
import re
from recover_renderstack_volumes import member_body

ROOT = Path(__file__).resolve().parents[1]
SOURCE = 'RenderStackStructure/Utils/RenderStackUtils.cs'
NATIVE = 'evidence/renderstack-render_utils-native.json'
PROOF = 'evidence/renderstack-render_utils-recovery.json'
BODIES = {
    0x1294: 'return Time.time;',
    0x1295: '''if (!s_FullscreenTriangle)
{
    s_FullscreenTriangle = new Mesh { name = "Fullscreen Triangle" };
    s_FullscreenTriangle.SetVertices(new List<Vector3>
    {
        new Vector3(-1f, -1f, 0f),
        new Vector3(-1f, 3f, 0f),
        new Vector3(3f, -1f, 0f),
    });
    s_FullscreenTriangle.SetUVs(0, new List<Vector2>
    {
        new Vector2(0f, 0f),
        new Vector2(0f, 2f),
        new Vector2(2f, 0f),
    });
    s_FullscreenTriangle.SetIndices(new[] { 0, 1, 2 }, MeshTopology.Triangles, 0, false, 0);
    s_FullscreenTriangle.UploadMeshData(false);
}
return s_FullscreenTriangle;''',
    0x1296: '''Vector3[] vertices = new Vector3[4];
Vector2[] uv = new Vector2[4];
int[] triangles = new int[6];
vertices[0] = new Vector3(-1f, -1f, 0f);
vertices[1] = new Vector3(1f, -1f, 0f);
vertices[2] = new Vector3(1f, 1f, 0f);
vertices[3] = new Vector3(-1f, 1f, 0f);
uv[0] = new Vector2(0f, 0f);
uv[1] = new Vector2(1f, 0f);
uv[2] = new Vector2(1f, 1f);
uv[3] = new Vector2(0f, 1f);
triangles[0] = 0;
triangles[1] = 1;
triangles[2] = 2;
triangles[3] = 2;
triangles[4] = 3;
triangles[5] = 0;
return new Mesh { vertices = vertices, uv = uv, triangles = triangles };''',
    0x1297: '''if (value)
{
    material.EnableKeyword(keyword);
}
else
{
    material.DisableKeyword(keyword);
}''',
    0x1298: '''if (value)
{
    material.EnableShaderKeyword(keyword);
}
else
{
    material.DisableShaderKeyword(keyword);
}''',
    0x1299: '''float vertical = camera.orthographicSize;
float horizontal = camera.aspect * vertical;
float offsetX = (horizontal / (camera.pixelWidth * 0.5f)) * offset.x;
int height = camera.pixelHeight;
float right = offsetX + horizontal;
float offsetY = (vertical / (height * 0.5f)) * offset.y;
float top = offsetY + vertical;
float bottom = offsetY - vertical;
float near = camera.nearClipPlane;
float left = offsetX - horizontal;
float far = camera.farClipPlane;
return Matrix4x4.Ortho(left, right, bottom, top, near, far);''',
    0x129A: '''float offsetX = offset.x / (camera.pixelWidth * 0.5f);
float offsetY = offset.y / (camera.pixelHeight * 0.5f);
Matrix4x4 projection = camera.nonJitteredProjectionMatrix;
projection.m02 += offsetX;
projection.m12 += offsetY;
switch (UseProj)
{
    case USE_PROJ.TR_1:
    {
        Matrix4x4 cameraProjection = camera.projectionMatrix;
        Matrix4x4 translation = Matrix4x4.identity;
        translation.m03 = offsetX;
        translation.m13 = offsetY;
        return cameraProjection * translation;
    }
    case USE_PROJ.TR_2:
    {
        Matrix4x4 translation = Matrix4x4.identity;
        translation.m03 = offsetX;
        translation.m13 = offsetY;
        Matrix4x4 cameraProjection = camera.projectionMatrix;
        return translation * cameraProjection;
    }
    default:
        return projection;
}''',
    0x129B: '''offset.x /= camera.pixelWidth * 0.5f;
offset.y /= camera.pixelHeight * 0.5f;
return offset;''',
    0x129C: '''Vector3[] vertices = new Vector3[4];
vertices[0] = new Vector3(-1f, -1f, 0.1f);
vertices[1] = new Vector3(1f, -1f, 0.1f);
vertices[2] = new Vector3(-1f, 1f, 0.1f);
vertices[3] = new Vector3(1f, 1f, 0.1f);
Vector2[] uv = new Vector2[4];
uv[0] = new Vector2(0f, 0f);
uv[1] = new Vector2(1f, 0f);
uv[2] = new Vector2(0f, 1f);
uv[3] = new Vector2(1f, 1f);
int[] triangles = { 0, 1, 3, 3, 2, 0 };
Mesh mesh = new Mesh { vertices = vertices, uv = uv, triangles = triangles, name = name };
mesh.RecalculateBounds(MeshUpdateFlags.Default);
return mesh;''',
    0x129D: '''Vector3[] vertices = new Vector3[8];
vertices[0] = new Vector3(-extent, -extent, -extent);
vertices[1] = new Vector3(extent, -extent, -extent);
vertices[2] = new Vector3(extent, -extent, extent);
vertices[3] = new Vector3(-extent, -extent, extent);
vertices[4] = new Vector3(-extent, extent, -extent);
vertices[5] = new Vector3(extent, extent, -extent);
vertices[6] = new Vector3(extent, extent, extent);
vertices[7] = new Vector3(-extent, extent, extent);
int[] triangles =
{
    0, 2, 3, 0, 1, 2,
    0, 7, 4, 0, 3, 7,
    3, 6, 7, 3, 2, 6,
    1, 4, 5, 1, 0, 4,
    2, 5, 6, 2, 1, 5,
    7, 5, 4, 7, 6, 5,
};
Mesh mesh = new Mesh { vertices = vertices, triangles = triangles, name = name };
mesh.RecalculateBounds(MeshUpdateFlags.Default);
return mesh;''',
    0x129E: '''cmd.SetRenderTarget(destination);
cmd.SetGlobalTexture(MainTexId, source, RenderTextureSubElement.Default);
cmd.DrawProcedural(Matrix4x4.identity, material, drawPass, MeshTopology.Triangles, 3, 1, prop);''',
    0x129F: '''int mainTexId = MainTexId;
RenderTargetIdentifier sourceTarget = new RenderTargetIdentifier(source);
cmd.SetGlobalTexture(mainTexId, sourceTarget, RenderTextureSubElement.Default);
cmd.SetRenderTarget(destination);
if (viewport.HasValue)
{
    cmd.SetViewport(viewport.Value);
}
if (clear)
{
    cmd.ClearRenderTarget(true, true, Color.clear, 1f, 0u);
}
cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
if (prop != null)
{
    prop.SetTexture(MainTexId, source);
}
cmd.DrawMesh(fullscreenTriangle, Matrix4x4.identity, mat, 0, drawPass, prop);''',
    0x12A0: '''cmd.SetGlobalTexture(MainTexId, source, RenderTextureSubElement.Default);
cmd.SetRenderTarget(destinations, depth);
if (viewport.HasValue)
{
    cmd.SetViewport(viewport.Value);
}
if (clear)
{
    cmd.ClearRenderTarget(true, true, Color.clear, 1f, 0u);
}
cmd.DrawMesh(fullscreenTriangle, Matrix4x4.identity, material, 0, pass, properties);''',
    0x12A1: '''properties.SetTexture(MainTexId, source);
cmd.SetRenderTarget(destination);
cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
cmd.DrawMesh(fullscreenTriangle, Matrix4x4.identity, material, 0, pass, properties);''',
    0x12A2: '''properties.SetTexture(MainTexId, source);
cmd.SetRenderTarget(destination, load, store);
cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
cmd.DrawMesh(fullscreenTriangle, Matrix4x4.identity, material, 0, pass, properties);''',
    0x12A3: '''cmd.SetGlobalTexture(MainTexId, source, RenderTextureSubElement.Default);
cmd.SetRenderTarget(destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
cmd.DrawMesh(fullscreenTriangle, Matrix4x4.identity, material, 0, pass, properties);''',
    0x12A6: '''if (array.IsCreated)
{
    array.Dispose();
}''',
    0x12A7: '''if (array.IsCreated)
{
    array.Dispose();
}''',
    0x12A8: '''if (array.isCreated)
{
    array.Dispose();
}''',
}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--apply', action='store_true')
    args = parser.parse_args()
    path = ROOT / 'src/RenderStack' / SOURCE
    text = path.read_text(encoding='utf-8-sig')
    for rid, body in BODIES.items():
        token = 0x06000000 | rid
        _, start, end = member_body(text, token)
        indent = '            ' if text[:start].rstrip().endswith('get') else '        '
        content = f'// Reimplemented token=0x{token:08X}; native variants in {NATIVE}.\n// Evidence: {PROOF}.\n' + body
        text = text[:start] + '{\n' + '\n'.join(indent + line for line in content.splitlines()) + '\n' + indent[:-4] + '}' + text[end:]
    if 'using System.Collections.Generic;' not in text:
        text = text.replace('using System;', 'using System;\nusing System.Collections.Generic;', 1)
    for field in ['prop', 'properties']:
        text = text.replace(f'[Optional] MaterialPropertyBlock {field}', f'[Optional] [DefaultParameterValue(null)] MaterialPropertyBlock {field}')
    for old_viewport in ['[Optional] [DefaultParameterValue(null)] Rect? viewport', '[Optional] Rect? viewport']:
        text = text.replace(old_viewport, 'Rect? viewport = null')
    old = '// MIXED GAME SOURCE. Reviewed camera-resource lifetime helpers; other members remain unresolved.\n// Evidence: evidence/renderstack-camera-resources-recovery.json.'
    new = f'// REIMPLEMENTED GAME SOURCE. Native-backed render utilities with retained reviewed lifetime helpers.\n// Evidence: {PROOF}; evidence/renderstack-camera-resources-recovery.json.'
    text = text.replace(old, new, 1)
    if args.apply:
        path.write_text(text.rstrip() + '\n', encoding='utf-8', newline='\n')
    print(f'{len(BODIES)} new supported utility bodies; apply={args.apply}')


if __name__ == '__main__':
    main()
