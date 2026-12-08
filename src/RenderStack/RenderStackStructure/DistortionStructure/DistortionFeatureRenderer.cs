// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DistortionStructure;

[Token(Token = "0x20002A2")]
public class DistortionFeatureRenderer : IFeatureRenderer
{
    [Token(Token = "0x400119D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int DistortionId;

    [Token(Token = "0x400119E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int DistortValuesTexId;

    [Token(Token = "0x400119F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int BlurTextureId;

    [Token(Token = "0x40011A0")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int BlurOffsetsId;

    [Token(Token = "0x40011A1")]
    [FieldOffset(Offset = "0x10")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x40011A2")]
    [FieldOffset(Offset = "0x18")]
    private readonly Distortion _feature;

    [Token(Token = "0x40011A3")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _renderersBuffer;

    [Token(Token = "0x40011A4")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _distortionBuffer;

    [Token(Token = "0x40011A5")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _material;

    [Token(Token = "0x40011A6")]
    [FieldOffset(Offset = "0x38")]
    private RenderTexture _distortTexture;

    [Token(Token = "0x40011A7")]
    [FieldOffset(Offset = "0x40")]
    private RenderTexture _blurTexture;

    [Token(Token = "0x170006FF")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x60011B6")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B6 token=0x60011B6 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x60011B7")]
    [Address(RVA = "0x4B67B80", Offset = "0x4B66580", VA = "0x184B67B80")]
    public DistortionFeatureRenderer(FeatureContext featureContext, Distortion feature)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B7 token=0x60011B7 RVA=0x4B67B80");
    }

    [Token(Token = "0x60011B8")]
    [Address(RVA = "0x4B67F30", Offset = "0x4B66930", VA = "0x184B67F30", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B8 token=0x60011B8 RVA=0x4B67F30");
    }

    [Token(Token = "0x60011B9")]
    [Address(RVA = "0x4B68040", Offset = "0x4B66A40", VA = "0x184B68040", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011B9 token=0x60011B9 RVA=0x4B68040");
    }

    [Token(Token = "0x60011BA")]
    [Address(RVA = "0x4B68260", Offset = "0x4B66C60", VA = "0x184B68260", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011BA token=0x60011BA RVA=0x4B68260");
    }

    [Token(Token = "0x60011BB")]
    [Address(RVA = "0x4B68270", Offset = "0x4B66C70", VA = "0x184B68270")]
    private void CreateTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011BB token=0x60011BB RVA=0x4B68270");
    }

    [Token(Token = "0x60011BC")]
    [Address(RVA = "0x4B684A0", Offset = "0x4B66EA0", VA = "0x184B684A0")]
    private void DrawRenderers(out bool anyRenders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011BC token=0x60011BC RVA=0x4B684A0");
    }

    [Token(Token = "0x60011BD")]
    [Address(RVA = "0x4B689C0", Offset = "0x4B673C0", VA = "0x184B689C0")]
    private void DrawDistortion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011BD token=0x60011BD RVA=0x4B689C0");
    }

    [Token(Token = "0x60011BE")]
    [Address(RVA = "0x4B697A0", Offset = "0x4B681A0", VA = "0x184B697A0")]
    static DistortionFeatureRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011BE token=0x60011BE RVA=0x4B697A0");
    }
}
