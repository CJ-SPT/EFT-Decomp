// MIXED GAME SOURCE. Reviewed camera-resource lifetime helpers; other members remain unresolved.
// Evidence: evidence/renderstack-camera-resources-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001294 token=0x6001294 RVA=0x1211E50"); }
    }

    [Token(Token = "0x17000744")]
    public static Mesh fullscreenTriangle
    {
        [Token(Token = "0x6001295")]
        [Address(RVA = "0x4B76990", Offset = "0x4B75390", VA = "0x184B76990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001295 token=0x6001295 RVA=0x4B76990"); }
    }

    [Token(Token = "0x6001296")]
    [Address(RVA = "0x4B76F60", Offset = "0x4B75960", VA = "0x184B76F60")]
    public static Mesh CreateQuad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001296 token=0x6001296 RVA=0x4B76F60");
    }

    [Token(Token = "0x6001297")]
    [Address(RVA = "0x4B77200", Offset = "0x4B75C00", VA = "0x184B77200")]
    public static void ToggleKeyword(this Material material, bool value, string keyword)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001297 token=0x6001297 RVA=0x4B77200");
    }

    [Token(Token = "0x6001298")]
    [Address(RVA = "0x4B77230", Offset = "0x4B75C30", VA = "0x184B77230")]
    public static void ToggleKeyword(this CommandBuffer material, bool value, string keyword)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001298 token=0x6001298 RVA=0x4B77230");
    }

    [Token(Token = "0x6001299")]
    [Address(RVA = "0x4B77260", Offset = "0x4B75C60", VA = "0x184B77260")]
    public static Matrix4x4 GetJitteredOrthographicProjectionMatrix(Camera camera, Vector2 offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001299 token=0x6001299 RVA=0x4B77260");
    }

    [Token(Token = "0x600129A")]
    [Address(RVA = "0x4B776E0", Offset = "0x4B760E0", VA = "0x184B776E0")]
    public static Matrix4x4 GetJitteredPerspectiveProjectionMatrix(Camera camera, Vector2 offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600129A token=0x600129A RVA=0x4B776E0");
    }

    [Token(Token = "0x600129B")]
    [Address(RVA = "0x4B77CC0", Offset = "0x4B766C0", VA = "0x184B77CC0")]
    public static Vector2 GetJitterPerspectiveOffsetsUV(Camera camera, Vector2 offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600129B token=0x600129B RVA=0x4B77CC0");
    }

    [Token(Token = "0x600129C")]
    [Address(RVA = "0x4B77E20", Offset = "0x4B76820", VA = "0x184B77E20")]
    public static Mesh GetQuadMesh(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600129C token=0x600129C RVA=0x4B77E20");
    }

    [Token(Token = "0x600129D")]
    [Address(RVA = "0x4B780B0", Offset = "0x4B76AB0", VA = "0x184B780B0")]
    public static Mesh CreateCube(string name, float extent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600129D token=0x600129D RVA=0x4B780B0");
    }

    [Token(Token = "0x600129E")]
    [Address(RVA = "0x4B78360", Offset = "0x4B76D60", VA = "0x184B78360")]
    public static void BlitProceduralTriangle(
        this CommandBuffer cmd,
        RenderTargetIdentifier source,
        RenderTargetIdentifier destination,
        Material material,
        [Optional] [DefaultParameterValue(0)] int drawPass,
        [Optional] MaterialPropertyBlock prop
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600129E token=0x600129E RVA=0x4B78360");
    }

    [Token(Token = "0x600129F")]
    [Address(RVA = "0x4B785D0", Offset = "0x4B76FD0", VA = "0x184B785D0")]
    public static void BlitFullscreenTriangle(
        this CommandBuffer cmd,
        Texture source,
        RenderTargetIdentifier destination,
        Material mat,
        [Optional] [DefaultParameterValue(0)] int drawPass,
        [Optional] MaterialPropertyBlock prop,
        [Optional] [DefaultParameterValue(false)] bool clear,
        [Optional] Rect? viewport
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600129F token=0x600129F RVA=0x4B785D0");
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
        [Optional] Rect? viewport
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A0 token=0x60012A0 RVA=0x4B78B90");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A1 token=0x60012A1 RVA=0x4B78F30");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A2 token=0x60012A2 RVA=0x4B79210");
    }

    [Token(Token = "0x60012A3")]
    [Address(RVA = "0x4B79510", Offset = "0x4B77F10", VA = "0x184B79510")]
    public static void BlitFullscreenTriangle(
        this CommandBuffer cmd,
        RenderTargetIdentifier source,
        RenderTargetIdentifier destination,
        Material material,
        [Optional] [DefaultParameterValue(0)] int pass,
        [Optional] MaterialPropertyBlock properties
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A3 token=0x60012A3 RVA=0x4B79510");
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A6 token=0x60012A6 RVA=unavailable");
    }

    [Token(Token = "0x60012A7")]
    public static void DisposeIfCreated<T>(ref NativeList<T> array)
        where T : struct
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A7 token=0x60012A7 RVA=unavailable");
    }

    [Token(Token = "0x60012A8")]
    [Address(RVA = "0xFE1490", Offset = "0xFDFE90", VA = "0x180FE1490")]
    public static void DisposeIfCreated(ref TransformAccessArray array)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A8 token=0x60012A8 RVA=0xFE1490");
    }

    // Original generated static initializer: token=0x060012A9, nativeRVA=0x4B79AD0.
    // Field initializers preserve its two assignments and original BeforeFieldInit declaration.
    // Evidence: evidence/renderstack-camera-resources-recovery.json.
}
