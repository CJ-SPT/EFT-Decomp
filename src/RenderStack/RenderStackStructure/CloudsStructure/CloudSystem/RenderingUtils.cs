// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.CloudsStructure.CloudSystem;

[Token(Token = "0x2000360")]
public static class RenderingUtils
{
    [Token(Token = "0x4001692")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Vector3[] CubemapForward;

    [Token(Token = "0x4001693")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly Vector3[] CubemapUp;

    [Token(Token = "0x4001694")]
    private const float SLensAttenuation = 0.65f;

    [Token(Token = "0x17000870")]
    private static float LensImperfectionExposureScale
    {
        [Token(Token = "0x60016E2")]
        [Address(RVA = "0xC0A2F0", Offset = "0xC08CF0", VA = "0x180C0A2F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016E2 token=0x60016E2 RVA=0xC0A2F0"); }
    }

    [Token(Token = "0x60016D3")]
    [Address(RVA = "0xC09300", Offset = "0xC07D00", VA = "0x180C09300")]
    public static Color EvaluateLightColor(Light light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D3 token=0x60016D3 RVA=0xC09300");
    }

    [Token(Token = "0x60016D4")]
    [Address(RVA = "0x4A54BA0", Offset = "0x4A535A0", VA = "0x184A54BA0")]
    public static void SetRenderTarget(
        CommandBuffer cmd,
        RenderTargetIdentifier colorBuffer,
        RenderTargetIdentifier depthBuffer,
        [Optional] [DefaultParameterValue(0)] int mipLevel,
        [Optional] [MetadataOffset(Offset = "0x1C3696")] CubemapFace cubemapFace,
        int depthSlice = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D4 token=0x60016D4 RVA=0x4A54BA0");
    }

    [Token(Token = "0x60016D5")]
    [Address(RVA = "0x4A54CD0", Offset = "0x4A536D0", VA = "0x184A54CD0")]
    public static void SetRenderTarget(
        CommandBuffer cmd,
        RenderTargetIdentifier rtId,
        [Optional] [DefaultParameterValue(0)] int mipLevel,
        [Optional] [MetadataOffset(Offset = "0x1C3699")] CubemapFace cubemapFace,
        int depthSlice = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D5 token=0x60016D5 RVA=0x4A54CD0");
    }

    [Token(Token = "0x60016D6")]
    [Address(RVA = "0x4A54DD0", Offset = "0x4A537D0", VA = "0x184A54DD0")]
    public static void SetRenderTarget(
        CommandBuffer cmd,
        RenderTargetIdentifier[] rtColor,
        RenderTargetIdentifier rtDepth,
        [Optional] [DefaultParameterValue(0)] int mipLevel,
        [Optional] [MetadataOffset(Offset = "0x1C369C")] CubemapFace cubemapFace,
        int depthSlice = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D6 token=0x60016D6 RVA=0x4A54DD0");
    }

    [Token(Token = "0x60016D7")]
    [Address(RVA = "0x4A54EE0", Offset = "0x4A538E0", VA = "0x184A54EE0")]
    public static void SetRenderTarget(
        CommandBuffer cmd,
        RenderTargetIdentifier rtId,
        bool isClearDepth,
        bool isClearColor,
        Color clearColor,
        [Optional] [DefaultParameterValue(0)] int mipLevel,
        [Optional] [MetadataOffset(Offset = "0x1C369F")] CubemapFace cubemapFace,
        int depthSlice = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D7 token=0x60016D7 RVA=0x4A54EE0");
    }

    [Token(Token = "0x60016D8")]
    [Address(RVA = "0x4A55010", Offset = "0x4A53A10", VA = "0x184A55010")]
    public static void SetRenderTarget(
        CommandBuffer cmd,
        RenderTargetIdentifier colorBuffer,
        RenderTargetIdentifier depthBuffer,
        bool isClearDepth,
        bool isClearColor,
        Color clearColor,
        [Optional] [DefaultParameterValue(0)] int miplevel,
        [Optional] [MetadataOffset(Offset = "0x1C36A2")] CubemapFace cubemapFace,
        int depthSlice = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D8 token=0x60016D8 RVA=0x4A55010");
    }

    [Token(Token = "0x60016D9")]
    [Address(RVA = "0x4A55180", Offset = "0x4A53B80", VA = "0x184A55180")]
    public static void SetRenderTarget(
        CommandBuffer cmd,
        RenderTargetIdentifier[] rtColor,
        RenderTargetIdentifier rtDepth,
        bool isClearDepth,
        bool isClearColor,
        Color clearColor,
        [Optional] [DefaultParameterValue(0)] int mipLevel,
        [Optional] [MetadataOffset(Offset = "0x1C36A5")] CubemapFace cubemapFace,
        int depthSlice = -1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016D9 token=0x60016D9 RVA=0x4A55180");
    }

    [Token(Token = "0x60016DA")]
    [Address(RVA = "0xC09A90", Offset = "0xC08490", VA = "0x180C09A90")]
    public static void ClearRenderTarget(CommandBuffer cmd, bool isClearDepth, bool isClearColor, Color clearColor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016DA token=0x60016DA RVA=0xC09A90");
    }

    [Token(Token = "0x60016DB")]
    [Address(RVA = "0xC09AE0", Offset = "0xC084E0", VA = "0x180C09AE0")]
    private static int FixupDepthSlice(int depthSlice, CubemapFace cubemapFace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016DB token=0x60016DB RVA=0xC09AE0");
    }

    [Token(Token = "0x60016DC")]
    [Address(RVA = "0xC09AF0", Offset = "0xC084F0", VA = "0x180C09AF0")]
    public static void DrawFullScreen(CommandBuffer cmd, Material material, MaterialPropertyBlock block, int pass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016DC token=0x60016DC RVA=0xC09AF0");
    }

    [Token(Token = "0x60016DD")]
    [Address(RVA = "0x4A552C0", Offset = "0x4A53CC0", VA = "0x184A552C0")]
    public static Material CreateEngineMaterial(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016DD token=0x60016DD RVA=0x4A552C0");
    }

    [Token(Token = "0x60016DE")]
    [Address(RVA = "0xC09CA0", Offset = "0xC086A0", VA = "0x180C09CA0")]
    public static float ProjectionMatrixAspect(in Matrix4x4 matrix)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016DE token=0x60016DE RVA=0xC09CA0");
    }

    [Token(Token = "0x60016DF")]
    [Address(RVA = "0x4A55340", Offset = "0x4A53D40", VA = "0x184A55340")]
    public static Matrix4x4 ComputePixelCoordToWorldSpaceViewDirectionMatrix(
        Matrix4x4 proj,
        Matrix4x4 view,
        Camera camera,
        Vector4 resolution,
        float aspect = -1f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016DF token=0x60016DF RVA=0x4A55340");
    }

    [Token(Token = "0x60016E0")]
    [Address(RVA = "0xC09F80", Offset = "0xC08980", VA = "0x180C09F80")]
    public static Matrix4x4 ComputePixelCoordToWorldSpaceViewDirectionMatrix(
        float verticalFoV,
        Vector2 lensShift,
        Vector4 screenSize,
        Matrix4x4 worldToViewMatrix,
        bool renderToCubemap,
        float aspectRatio = -1f,
        bool isOrthographic = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016E0 token=0x60016E0 RVA=0xC09F80");
    }

    [Token(Token = "0x60016E1")]
    [Address(RVA = "0x4A55640", Offset = "0x4A54040", VA = "0x184A55640")]
    public static float ConvertEv100ToExposure(float ev100)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016E1 token=0x60016E1 RVA=0x4A55640");
    }

    [Token(Token = "0x60016E3")]
    [Address(RVA = "0x4A556C0", Offset = "0x4A540C0", VA = "0x184A556C0")]
    static RenderingUtils()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060016E3 token=0x60016E3 RVA=0x4A556C0");
    }
}
