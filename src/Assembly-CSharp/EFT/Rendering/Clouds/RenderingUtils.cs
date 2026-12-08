// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Rendering.Clouds;

[Token(Token = "0x200225B")]
public static class RenderingUtils
{
    [Token(Token = "0x200225C")]
    public class ObjectPool<T> : IDisposable
        where T : new()
    {
        [Token(Token = "0x400C5DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly Stack<T> _objects;

        [Token(Token = "0x400C5DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly Action<T> _onGet;

        [Token(Token = "0x400C5DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly Action<T> _onRelease;

        [Token(Token = "0x600DCEB")]
        public ObjectPool([Optional] Action<T> onGet, [Optional] Action<T> onRelease, int initialCapacity = 10)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCEB token=0x600DCEB RVA=unavailable");
        }

        [Token(Token = "0x600DCEC")]
        public T Get()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCEC token=0x600DCEC RVA=unavailable");
        }

        [Token(Token = "0x600DCED")]
        public void Release(T obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCED token=0x600DCED RVA=unavailable");
        }

        [Token(Token = "0x600DCEE")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCEE token=0x600DCEE RVA=unavailable");
        }
    }

    [Token(Token = "0x400C5DB")]
    private const float SLensAttenuation = 0.65f;

    [Token(Token = "0x17001FB0")]
    private static float LensImperfectionExposureScale
    {
        [Token(Token = "0x600DCEA")]
        [Address(RVA = "0xC0A2F0", Offset = "0xC08CF0", VA = "0x180C0A2F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCEA token=0x600DCEA RVA=0xC0A2F0"); }
    }

    [Token(Token = "0x600DCD7")]
    [Address(RVA = "0xC091E0", Offset = "0xC07BE0", VA = "0x180C091E0")]
    public static void SafeDestroy(UnityEngine.Object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCD7 token=0x600DCD7 RVA=0xC091E0");
    }

    [Token(Token = "0x600DCD8")]
    [Address(RVA = "0xC09300", Offset = "0xC07D00", VA = "0x180C09300")]
    public static Color EvaluateLightColor(Light light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCD8 token=0x600DCD8 RVA=0xC09300");
    }

    [Token(Token = "0x600DCD9")]
    [Address(RVA = "0xC01590", Offset = "0xBFFF90", VA = "0x180C01590")]
    public static void SetKeyword(CommandBuffer cmd, string keyword, bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCD9 token=0x600DCD9 RVA=0xC01590");
    }

    [Token(Token = "0x600DCDA")]
    [Address(RVA = "0xC09600", Offset = "0xC08000", VA = "0x180C09600")]
    public static void SetKeyword(Material material, string keyword, bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCDA token=0x600DCDA RVA=0xC09600");
    }

    [Token(Token = "0x600DCDB")]
    [Address(RVA = "0xC09630", Offset = "0xC08030", VA = "0x180C09630")]
    public static void SetRenderTarget(
        CommandBuffer cmd,
        RenderTargetIdentifier colorBuffer,
        RenderTargetIdentifier depthBuffer,
        [Optional] [DefaultParameterValue(0)] int mipLevel,
        [Optional] [MetadataOffset(Offset = "0x10DAE2")] CubemapFace cubemapFace,
        int depthSlice = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCDB token=0x600DCDB RVA=0xC09630");
    }

    [Token(Token = "0x600DCDC")]
    [Address(RVA = "0xC096D0", Offset = "0xC080D0", VA = "0x180C096D0")]
    public static void SetRenderTarget(
        CommandBuffer cmd,
        RenderTargetIdentifier rtId,
        [Optional] [DefaultParameterValue(0)] int mipLevel,
        [Optional] [MetadataOffset(Offset = "0x10DAE5")] CubemapFace cubemapFace,
        int depthSlice = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCDC token=0x600DCDC RVA=0xC096D0");
    }

    [Token(Token = "0x600DCDD")]
    [Address(RVA = "0xC09730", Offset = "0xC08130", VA = "0x180C09730")]
    public static void SetRenderTarget(
        CommandBuffer cmd,
        RenderTargetIdentifier[] rtColor,
        RenderTargetIdentifier rtDepth,
        [Optional] [DefaultParameterValue(0)] int mipLevel,
        [Optional] [MetadataOffset(Offset = "0x10DAE8")] CubemapFace cubemapFace,
        int depthSlice = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCDD token=0x600DCDD RVA=0xC09730");
    }

    [Token(Token = "0x600DCDE")]
    [Address(RVA = "0xC097A0", Offset = "0xC081A0", VA = "0x180C097A0")]
    public static void SetRenderTarget(
        CommandBuffer cmd,
        RenderTargetIdentifier rtId,
        bool isClearDepth,
        bool isClearColor,
        Color clearColor,
        [Optional] [DefaultParameterValue(0)] int mipLevel,
        [Optional] [MetadataOffset(Offset = "0x10DAEB")] CubemapFace cubemapFace,
        int depthSlice = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCDE token=0x600DCDE RVA=0xC097A0");
    }

    [Token(Token = "0x600DCDF")]
    [Address(RVA = "0xC09890", Offset = "0xC08290", VA = "0x180C09890")]
    public static void SetRenderTarget(
        CommandBuffer cmd,
        RenderTargetIdentifier colorBuffer,
        RenderTargetIdentifier depthBuffer,
        bool isClearDepth,
        bool isClearColor,
        Color clearColor,
        [Optional] [DefaultParameterValue(0)] int miplevel,
        [Optional] [MetadataOffset(Offset = "0x10DAEE")] CubemapFace cubemapFace,
        int depthSlice = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCDF token=0x600DCDF RVA=0xC09890");
    }

    [Token(Token = "0x600DCE0")]
    [Address(RVA = "0xC099A0", Offset = "0xC083A0", VA = "0x180C099A0")]
    public static void SetRenderTarget(
        CommandBuffer cmd,
        RenderTargetIdentifier[] rtColor,
        RenderTargetIdentifier rtDepth,
        bool isClearDepth,
        bool isClearColor,
        Color clearColor,
        [Optional] [DefaultParameterValue(0)] int mipLevel,
        [Optional] [MetadataOffset(Offset = "0x10DAF1")] CubemapFace cubemapFace,
        int depthSlice = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCE0 token=0x600DCE0 RVA=0xC099A0");
    }

    [Token(Token = "0x600DCE1")]
    [Address(RVA = "0xC09A90", Offset = "0xC08490", VA = "0x180C09A90")]
    public static void ClearRenderTarget(CommandBuffer cmd, bool isClearDepth, bool isClearColor, Color clearColor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCE1 token=0x600DCE1 RVA=0xC09A90");
    }

    [Token(Token = "0x600DCE2")]
    [Address(RVA = "0xC09AE0", Offset = "0xC084E0", VA = "0x180C09AE0")]
    private static int FixupDepthSlice(int depthSlice, CubemapFace cubemapFace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCE2 token=0x600DCE2 RVA=0xC09AE0");
    }

    [Token(Token = "0x600DCE3")]
    [Address(RVA = "0xC09AF0", Offset = "0xC084F0", VA = "0x180C09AF0")]
    public static void DrawFullScreen(CommandBuffer cmd, Material material, MaterialPropertyBlock block, int pass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCE3 token=0x600DCE3 RVA=0xC09AF0");
    }

    [Token(Token = "0x600DCE4")]
    [Address(RVA = "0xC09BD0", Offset = "0xC085D0", VA = "0x180C09BD0")]
    public static void SetKeyword(ComputeShader computeShader, string keyword, bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCE4 token=0x600DCE4 RVA=0xC09BD0");
    }

    [Token(Token = "0x600DCE5")]
    [Address(RVA = "0xC09C20", Offset = "0xC08620", VA = "0x180C09C20")]
    public static Material CreateEngineMaterial(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCE5 token=0x600DCE5 RVA=0xC09C20");
    }

    [Token(Token = "0x600DCE6")]
    [Address(RVA = "0xC09CA0", Offset = "0xC086A0", VA = "0x180C09CA0")]
    public static float ProjectionMatrixAspect(in Matrix4x4 matrix)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCE6 token=0x600DCE6 RVA=0xC09CA0");
    }

    [Token(Token = "0x600DCE7")]
    [Address(RVA = "0xC09CC0", Offset = "0xC086C0", VA = "0x180C09CC0")]
    public static Matrix4x4 ComputePixelCoordToWorldSpaceViewDirectionMatrix(
        Matrix4x4 proj,
        Matrix4x4 view,
        Camera camera,
        Vector4 resolution,
        float aspect = -1f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCE7 token=0x600DCE7 RVA=0xC09CC0");
    }

    [Token(Token = "0x600DCE8")]
    [Address(RVA = "0xC09F80", Offset = "0xC08980", VA = "0x180C09F80")]
    private static Matrix4x4 ComputePixelCoordToWorldSpaceViewDirectionMatrix(
        float verticalFoV,
        Vector2 lensShift,
        Vector4 screenSize,
        Matrix4x4 worldToViewMatrix,
        bool renderToCubemap,
        float aspectRatio = -1f,
        bool isOrthographic = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCE8 token=0x600DCE8 RVA=0xC09F80");
    }

    [Token(Token = "0x600DCE9")]
    [Address(RVA = "0xC0A2C0", Offset = "0xC08CC0", VA = "0x180C0A2C0")]
    public static float ConvertEv100ToExposure(float ev100)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCE9 token=0x600DCE9 RVA=0xC0A2C0");
    }
}
