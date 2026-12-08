// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Rendering.Clouds;

[Token(Token = "0x2002256")]
public sealed class BuiltinSkyParameters
{
    [Token(Token = "0x400C5C4")]
    [FieldOffset(Offset = "0x10")]
    public float Time;

    [Token(Token = "0x400C5C5")]
    [FieldOffset(Offset = "0x14")]
    public bool IsAnimate;

    [Token(Token = "0x400C5C6")]
    [FieldOffset(Offset = "0x18")]
    public Matrix4x4 PixelCoordToViewDirMatrix;

    [Token(Token = "0x400C5C7")]
    [FieldOffset(Offset = "0x58")]
    public Vector3 WorldSpaceCameraPos;

    [Token(Token = "0x400C5C8")]
    [FieldOffset(Offset = "0x64")]
    public Matrix4x4 ViewMatrix;

    [Token(Token = "0x400C5C9")]
    [FieldOffset(Offset = "0xA4")]
    public Vector4 ScreenSize;

    [Token(Token = "0x400C5CA")]
    [FieldOffset(Offset = "0xB8")]
    public CommandBuffer CommandBuffer;

    [Token(Token = "0x400C5CB")]
    [FieldOffset(Offset = "0xC0")]
    public Light SunLight;

    [Token(Token = "0x400C5CC")]
    [FieldOffset(Offset = "0xC8")]
    public RenderTargetIdentifier ColorBuffer;

    [Token(Token = "0x400C5CD")]
    [FieldOffset(Offset = "0xF0")]
    public RenderTargetIdentifier DepthBuffer;

    [Token(Token = "0x400C5CE")]
    [FieldOffset(Offset = "0x118")]
    public RenderTargetIdentifier CloudOpacity;

    [Token(Token = "0x400C5CF")]
    [FieldOffset(Offset = "0x140")]
    public ComputeBuffer CloudAmbientProbe;

    [Token(Token = "0x400C5D0")]
    [FieldOffset(Offset = "0x148")]
    public int FrameIndex;

    [Token(Token = "0x400C5D1")]
    [FieldOffset(Offset = "0x150")]
    public CloudSettings CloudSettings;

    [Token(Token = "0x400C5D2")]
    [FieldOffset(Offset = "0x158")]
    public CubemapFace CubemapFace;

    [Token(Token = "0x400C5D3")]
    [FieldOffset(Offset = "0x15C")]
    public float ExposureMultiplier;

    [Token(Token = "0x600DCCB")]
    [Address(RVA = "0xC08EE0", Offset = "0xC078E0", VA = "0x180C08EE0")]
    public void CopyTo(BuiltinSkyParameters other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCCB token=0x600DCCB RVA=0xC08EE0");
    }

    [Token(Token = "0x600DCCC")]
    [Address(RVA = "0xC091C0", Offset = "0xC07BC0", VA = "0x180C091C0")]
    public BuiltinSkyParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DCCC token=0x600DCCC RVA=0xC091C0");
    }
}
