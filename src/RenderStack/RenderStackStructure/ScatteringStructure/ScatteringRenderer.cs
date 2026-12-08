// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ScatteringStructure;

[Token(Token = "0x2000172")]
public class ScatteringRenderer : IFeatureRenderer
{
    [Token(Token = "0x4000B5C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int FrustumCornersWsId;

    [Token(Token = "0x4000B5D")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int DitheringTextureId;

    [Token(Token = "0x4000B5E")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int DensityId;

    [Token(Token = "0x4000B5F")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int SunriseGlowId;

    [Token(Token = "0x4000B60")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int ScatteringTexId;

    [Token(Token = "0x4000B61")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int MainTexId;

    [Token(Token = "0x4000B62")]
    [FieldOffset(Offset = "0x10")]
    private readonly Mesh _quad;

    [Token(Token = "0x4000B63")]
    [FieldOffset(Offset = "0x18")]
    private readonly ScatteringProfile _profile;

    [Token(Token = "0x4000B64")]
    [FieldOffset(Offset = "0x20")]
    private readonly Scattering _feature;

    [Token(Token = "0x4000B65")]
    [FieldOffset(Offset = "0x28")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4000B66")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _material;

    [Token(Token = "0x4000B67")]
    [FieldOffset(Offset = "0x38")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4000B68")]
    [FieldOffset(Offset = "0x40")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x4000B69")]
    [FieldOffset(Offset = "0x48")]
    private RenderTexture _screenTex;

    [Token(Token = "0x4000B6A")]
    [FieldOffset(Offset = "0x50")]
    private RenderTexture _scatteringTexture;

    [Token(Token = "0x1700042E")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6000A09")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A09 token=0x6000A09 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6000A0A")]
    [Address(RVA = "0x4AFB110", Offset = "0x4AF9B10", VA = "0x184AFB110")]
    public ScatteringRenderer(Scattering feature, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A0A token=0x6000A0A RVA=0x4AFB110");
    }

    [Token(Token = "0x6000A0B")]
    [Address(RVA = "0x4AFB550", Offset = "0x4AF9F50", VA = "0x184AFB550", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A0B token=0x6000A0B RVA=0x4AFB550");
    }

    [Token(Token = "0x6000A0C")]
    [Address(RVA = "0x4AFB600", Offset = "0x4AFA000", VA = "0x184AFB600", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A0C token=0x6000A0C RVA=0x4AFB600");
    }

    [Token(Token = "0x6000A0D")]
    [Address(RVA = "0x4AFB610", Offset = "0x4AFA010", VA = "0x184AFB610")]
    private void ResetTargets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A0D token=0x6000A0D RVA=0x4AFB610");
    }

    [Token(Token = "0x6000A0E")]
    [Address(RVA = "0x4AFBAB0", Offset = "0x4AFA4B0", VA = "0x184AFBAB0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A0E token=0x6000A0E RVA=0x4AFBAB0");
    }

    [Token(Token = "0x6000A0F")]
    [Address(RVA = "0x4AFC390", Offset = "0x4AFAD90", VA = "0x184AFC390")]
    private Matrix4x4 CalculateFrustumCorners()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A0F token=0x6000A0F RVA=0x4AFC390");
    }

    [Token(Token = "0x6000A10")]
    [Address(RVA = "0x4AFCCF0", Offset = "0x4AFB6F0", VA = "0x184AFCCF0")]
    private static Mesh CreateQuad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A10 token=0x6000A10 RVA=0x4AFCCF0");
    }

    [Token(Token = "0x6000A11")]
    [Address(RVA = "0x4AFCFA0", Offset = "0x4AFB9A0", VA = "0x184AFCFA0")]
    static ScatteringRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A11 token=0x6000A11 RVA=0x4AFCFA0");
    }
}
