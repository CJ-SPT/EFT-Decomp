// REIMPLEMENTED GAME SOURCE. Native-backed render utilities with retained reviewed lifetime helpers.
// Evidence: evidence/renderstack-render_utils-recovery.json; evidence/renderstack-camera-resources-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.Rendering;

namespace RenderStackStructure.Utils;

[Token(Token = "0x20002C2")]
public static class RenderStackUtils
{
    [Token(Token = "0x20002C3")]
    public enum USE_PROJ
    {
        [Token(Token = "0x400126C")]
        OFFSETED,

        [Token(Token = "0x400126D")]
        TR_1,

        [Token(Token = "0x400126E")]
        TR_2,
    }

    [Token(Token = "0x4001268")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");

    [Token(Token = "0x4001269")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static Mesh s_FullscreenTriangle;

    [Token(Token = "0x400126A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public static USE_PROJ UseProj = USE_PROJ.OFFSETED;

    [Token(Token = "0x17000743")]
    public static float CurrentTime
    {
        [Token(Token = "0x6001294")]
        [Address(RVA = "0x1211E50", Offset = "0x1210850", VA = "0x181211E50")]
        get
        {
            // Reimplemented token=0x06001294; native variants in evidence/renderstack-render_utils-native.json.
            // Evidence: evidence/renderstack-render_utils-recovery.json.
            return Time.time;
        }
    }

    [Token(Token = "0x17000744")]
    public static Mesh fullscreenTriangle
    {
        [Token(Token = "0x6001295")]
        [Address(RVA = "0x4B76990", Offset = "0x4B75390", VA = "0x184B76990")]
        get
        {
            // Reimplemented token=0x06001295; native variants in evidence/renderstack-render_utils-native.json.
            // Evidence: evidence/renderstack-render_utils-recovery.json.
            if (!s_FullscreenTriangle)
            {
                s_FullscreenTriangle = new Mesh { name = "Fullscreen Triangle" };
                s_FullscreenTriangle.SetVertices(
                    new List<Vector3> { new Vector3(-1f, -1f, 0f), new Vector3(-1f, 3f, 0f), new Vector3(3f, -1f, 0f) }
                );
                s_FullscreenTriangle.SetUVs(0, new List<Vector2> { new Vector2(0f, 0f), new Vector2(0f, 2f), new Vector2(2f, 0f) });
                s_FullscreenTriangle.SetIndices(new[] { 0, 1, 2 }, MeshTopology.Triangles, 0, false, 0);
                s_FullscreenTriangle.UploadMeshData(false);
            }
            return s_FullscreenTriangle;
        }
    }

    [Token(Token = "0x6001296")]
    [Address(RVA = "0x4B76F60", Offset = "0x4B75960", VA = "0x184B76F60")]
    public static Mesh CreateQuad()
    {
        // Reimplemented token=0x06001296; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        Vector3[] vertices = new Vector3[4];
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
        return new Mesh
        {
            vertices = vertices,
            uv = uv,
            triangles = triangles,
        };
    }

    [Token(Token = "0x6001297")]
    [Address(RVA = "0x4B77200", Offset = "0x4B75C00", VA = "0x184B77200")]
    public static void ToggleKeyword(this Material material, bool value, string keyword)
    {
        // Reimplemented token=0x06001297; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        if (value)
        {
            material.EnableKeyword(keyword);
        }
        else
        {
            material.DisableKeyword(keyword);
        }
    }

    [Token(Token = "0x6001298")]
    [Address(RVA = "0x4B77230", Offset = "0x4B75C30", VA = "0x184B77230")]
    public static void ToggleKeyword(this CommandBuffer material, bool value, string keyword)
    {
        // Reimplemented token=0x06001298; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        if (value)
        {
            material.EnableShaderKeyword(keyword);
        }
        else
        {
            material.DisableShaderKeyword(keyword);
        }
    }

    [Token(Token = "0x6001299")]
    [Address(RVA = "0x4B77260", Offset = "0x4B75C60", VA = "0x184B77260")]
    public static Matrix4x4 GetJitteredOrthographicProjectionMatrix(Camera camera, Vector2 offset)
    {
        // Reimplemented token=0x06001299; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        float vertical = camera.orthographicSize;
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
        return Matrix4x4.Ortho(left, right, bottom, top, near, far);
    }

    [Token(Token = "0x600129A")]
    [Address(RVA = "0x4B776E0", Offset = "0x4B760E0", VA = "0x184B776E0")]
    public static Matrix4x4 GetJitteredPerspectiveProjectionMatrix(Camera camera, Vector2 offset)
    {
        // Reimplemented token=0x0600129A; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        float offsetX = offset.x / (camera.pixelWidth * 0.5f);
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
        }
    }

    [Token(Token = "0x600129B")]
    [Address(RVA = "0x4B77CC0", Offset = "0x4B766C0", VA = "0x184B77CC0")]
    public static Vector2 GetJitterPerspectiveOffsetsUV(Camera camera, Vector2 offset)
    {
        // Reimplemented token=0x0600129B; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        offset.x /= camera.pixelWidth * 0.5f;
        offset.y /= camera.pixelHeight * 0.5f;
        return offset;
    }

    [Token(Token = "0x600129C")]
    [Address(RVA = "0x4B77E20", Offset = "0x4B76820", VA = "0x184B77E20")]
    public static Mesh GetQuadMesh(string name)
    {
        // Reimplemented token=0x0600129C; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        Vector3[] vertices = new Vector3[4];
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
        Mesh mesh = new Mesh
        {
            vertices = vertices,
            uv = uv,
            triangles = triangles,
            name = name,
        };
        mesh.RecalculateBounds(MeshUpdateFlags.Default);
        return mesh;
    }

    [Token(Token = "0x600129D")]
    [Address(RVA = "0x4B780B0", Offset = "0x4B76AB0", VA = "0x184B780B0")]
    public static Mesh CreateCube(string name, float extent)
    {
        // Reimplemented token=0x0600129D; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        Vector3[] vertices = new Vector3[8];
        vertices[0] = new Vector3(-extent, -extent, -extent);
        vertices[1] = new Vector3(extent, -extent, -extent);
        vertices[2] = new Vector3(extent, -extent, extent);
        vertices[3] = new Vector3(-extent, -extent, extent);
        vertices[4] = new Vector3(-extent, extent, -extent);
        vertices[5] = new Vector3(extent, extent, -extent);
        vertices[6] = new Vector3(extent, extent, extent);
        vertices[7] = new Vector3(-extent, extent, extent);
        int[] triangles = { 0, 2, 3, 0, 1, 2, 0, 7, 4, 0, 3, 7, 3, 6, 7, 3, 2, 6, 1, 4, 5, 1, 0, 4, 2, 5, 6, 2, 1, 5, 7, 5, 4, 7, 6, 5 };
        Mesh mesh = new Mesh
        {
            vertices = vertices,
            triangles = triangles,
            name = name,
        };
        mesh.RecalculateBounds(MeshUpdateFlags.Default);
        return mesh;
    }

    [Token(Token = "0x600129E")]
    [Address(RVA = "0x4B78360", Offset = "0x4B76D60", VA = "0x184B78360")]
    public static void BlitProceduralTriangle(
        this CommandBuffer cmd,
        RenderTargetIdentifier source,
        RenderTargetIdentifier destination,
        Material material,
        [Optional] [DefaultParameterValue(0)] int drawPass,
        [Optional] [DefaultParameterValue(null)] MaterialPropertyBlock prop
    )
    {
        // Reimplemented token=0x0600129E; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        cmd.SetRenderTarget(destination);
        cmd.SetGlobalTexture(MainTexId, source, RenderTextureSubElement.Default);
        cmd.DrawProcedural(Matrix4x4.identity, material, drawPass, MeshTopology.Triangles, 3, 1, prop);
    }

    [Token(Token = "0x600129F")]
    [Address(RVA = "0x4B785D0", Offset = "0x4B76FD0", VA = "0x184B785D0")]
    public static void BlitFullscreenTriangle(
        this CommandBuffer cmd,
        Texture source,
        RenderTargetIdentifier destination,
        Material mat,
        [Optional] [DefaultParameterValue(0)] int drawPass,
        [Optional] [DefaultParameterValue(null)] MaterialPropertyBlock prop,
        [Optional] [DefaultParameterValue(false)] bool clear,
        Rect? viewport = null
    )
    {
        // Reimplemented token=0x0600129F; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        int mainTexId = MainTexId;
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
        cmd.DrawMesh(fullscreenTriangle, Matrix4x4.identity, mat, 0, drawPass, prop);
    }

    [Token(Token = "0x60012A0")]
    [Address(RVA = "0x4B78B90", Offset = "0x4B77590", VA = "0x184B78B90")]
    public static void BlitFullscreenTriangle(
        this CommandBuffer cmd,
        RenderTargetIdentifier source,
        RenderTargetIdentifier[] destinations,
        RenderTargetIdentifier depth,
        Material material,
        MaterialPropertyBlock properties,
        int pass,
        [Optional] [DefaultParameterValue(false)] bool clear,
        Rect? viewport = null
    )
    {
        // Reimplemented token=0x060012A0; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        cmd.SetGlobalTexture(MainTexId, source, RenderTextureSubElement.Default);
        cmd.SetRenderTarget(destinations, depth);
        if (viewport.HasValue)
        {
            cmd.SetViewport(viewport.Value);
        }
        if (clear)
        {
            cmd.ClearRenderTarget(true, true, Color.clear, 1f, 0u);
        }
        cmd.DrawMesh(fullscreenTriangle, Matrix4x4.identity, material, 0, pass, properties);
    }

    [Token(Token = "0x60012A1")]
    [Address(RVA = "0x4B78F30", Offset = "0x4B77930", VA = "0x184B78F30")]
    public static void BlitFullscreenTriangle(
        this CommandBuffer cmd,
        RenderTexture source,
        RenderTargetIdentifier destination,
        Material material,
        MaterialPropertyBlock properties,
        int pass
    )
    {
        // Reimplemented token=0x060012A1; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        properties.SetTexture(MainTexId, source);
        cmd.SetRenderTarget(destination);
        cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
        cmd.DrawMesh(fullscreenTriangle, Matrix4x4.identity, material, 0, pass, properties);
    }

    [Token(Token = "0x60012A2")]
    [Address(RVA = "0x4B79210", Offset = "0x4B77C10", VA = "0x184B79210")]
    public static void BlitFullscreenTriangle(
        this CommandBuffer cmd,
        RenderTexture source,
        RenderTargetIdentifier destination,
        Material material,
        MaterialPropertyBlock properties,
        int pass,
        RenderBufferLoadAction load,
        RenderBufferStoreAction store
    )
    {
        // Reimplemented token=0x060012A2; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        properties.SetTexture(MainTexId, source);
        cmd.SetRenderTarget(destination, load, store);
        cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
        cmd.DrawMesh(fullscreenTriangle, Matrix4x4.identity, material, 0, pass, properties);
    }

    [Token(Token = "0x60012A3")]
    [Address(RVA = "0x4B79510", Offset = "0x4B77F10", VA = "0x184B79510")]
    public static void BlitFullscreenTriangle(
        this CommandBuffer cmd,
        RenderTargetIdentifier source,
        RenderTargetIdentifier destination,
        Material material,
        [Optional] [DefaultParameterValue(0)] int pass,
        [Optional] [DefaultParameterValue(null)] MaterialPropertyBlock properties
    )
    {
        // Reimplemented token=0x060012A3; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        cmd.SetGlobalTexture(MainTexId, source, RenderTextureSubElement.Default);
        cmd.SetRenderTarget(destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
        cmd.DrawMesh(fullscreenTriangle, Matrix4x4.identity, material, 0, pass, properties);
    }

    [Token(Token = "0x60012A4")]
    [Address(RVA = "0x4B79770", Offset = "0x4B78170", VA = "0x184B79770")]
    public static void ReleaseAndDestroyRt(ref RenderTexture texture)
    {
        // Reimplemented token=0x060012A4 nativeRVA=0x4B79770.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        if (texture)
        {
            texture.Release();
            SafeDestroy(texture);
            texture = null;
        }
    }

    [Token(Token = "0x60012A5")]
    [Address(RVA = "0x4B798E0", Offset = "0x4B782E0", VA = "0x184B798E0")]
    public static void SafeDestroy(UnityEngine.Object obj)
    {
        // Reimplemented token=0x060012A5 nativeRVA=0x4B798E0.
        // Evidence: evidence/renderstack-camera-resources-recovery.json.
        if (obj)
        {
            if (Application.isPlaying)
            {
                UnityEngine.Object.Destroy(obj);
            }
            else
            {
                UnityEngine.Object.DestroyImmediate(obj);
            }
        }
    }

    [Token(Token = "0x60012A6")]
    public static void DisposeIfCreated<T>(ref NativeArray<T> array)
        where T : struct
    {
        // Reimplemented token=0x060012A6; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        if (array.IsCreated)
        {
            array.Dispose();
        }
    }

    [Token(Token = "0x60012A7")]
    public static void DisposeIfCreated<T>(ref NativeList<T> array)
        where T : struct
    {
        // Reimplemented token=0x060012A7; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        if (array.IsCreated)
        {
            array.Dispose();
        }
    }

    [Token(Token = "0x60012A8")]
    [Address(RVA = "0xFE1490", Offset = "0xFDFE90", VA = "0x180FE1490")]
    public static void DisposeIfCreated(ref TransformAccessArray array)
    {
        // Reimplemented token=0x060012A8; native variants in evidence/renderstack-render_utils-native.json.
        // Evidence: evidence/renderstack-render_utils-recovery.json.
        if (array.isCreated)
        {
            array.Dispose();
        }
    }

    // Original generated static initializer: token=0x060012A9, nativeRVA=0x4B79AD0.
    // Field initializers preserve its two assignments and original BeforeFieldInit declaration.
    // Evidence: evidence/renderstack-camera-resources-recovery.json.
}
