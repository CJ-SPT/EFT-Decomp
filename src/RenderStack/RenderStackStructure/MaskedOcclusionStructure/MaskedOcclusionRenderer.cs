// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.MaskedOcclusionStructure;

[Token(Token = "0x20001BB")]
public class MaskedOcclusionRenderer : IFeatureRenderer
{
    [Token(Token = "0x4000D46")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int SourceTexId;

    [Token(Token = "0x4000D47")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int MaskTexId;

    [Token(Token = "0x4000D48")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int MaskTex2Id;

    [Token(Token = "0x4000D49")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int MaskTex3Id;

    [Token(Token = "0x4000D4A")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int BlurTexId;

    [Token(Token = "0x4000D4B")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int BlurTex2Id;

    [Token(Token = "0x4000D4C")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int MainTexTexelSizeId;

    [Token(Token = "0x4000D4D")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int BlurVectorId;

    [Token(Token = "0x4000D4E")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int OcclusionTextureId;

    [Token(Token = "0x4000D4F")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int IntensityId;

    [Token(Token = "0x4000D50")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int RadiusId;

    [Token(Token = "0x4000D51")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int CutOffDistanceId;

    [Token(Token = "0x4000D52")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int TargetScaleId;

    [Token(Token = "0x4000D53")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int SampleCountId;

    [Token(Token = "0x4000D54")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int SsaoMaskId;

    [Token(Token = "0x4000D55")]
    [FieldOffset(Offset = "0x10")]
    private readonly MaskedOcclusionProfile _profile;

    [Token(Token = "0x4000D56")]
    [FieldOffset(Offset = "0x18")]
    private readonly MaskedOcclusion _feature;

    [Token(Token = "0x4000D57")]
    [FieldOffset(Offset = "0x20")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4000D58")]
    [FieldOffset(Offset = "0x28")]
    private readonly Material _material;

    [Token(Token = "0x4000D59")]
    [FieldOffset(Offset = "0x30")]
    private readonly CommandBuffer _aoCommandBuffer;

    [Token(Token = "0x4000D5A")]
    [FieldOffset(Offset = "0x38")]
    private readonly CommandBuffer _maskCommandBuffer;

    [Token(Token = "0x4000D5B")]
    [FieldOffset(Offset = "0x40")]
    private readonly MaterialPropertyBlock[] _prop;

    [Token(Token = "0x4000D5C")]
    [FieldOffset(Offset = "0x48")]
    private readonly Mesh _quadMesh;

    [Token(Token = "0x4000D5D")]
    [FieldOffset(Offset = "0x50")]
    private readonly Material _maskMaterial;

    [Token(Token = "0x4000D5E")]
    [FieldOffset(Offset = "0x58")]
    private RenderTexture _maskTexture;

    [Token(Token = "0x4000D5F")]
    [FieldOffset(Offset = "0x60")]
    private bool _materialDirty;

    [Token(Token = "0x4000D60")]
    [FieldOffset(Offset = "0x61")]
    private bool _sizeDirty;

    [Token(Token = "0x4000D61")]
    [FieldOffset(Offset = "0x62")]
    private bool _wasEnabled;

    [Token(Token = "0x17000542")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6000C67")]
        [Address(RVA = "0x4B1CD30", Offset = "0x4B1B730", VA = "0x184B1CD30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C67 token=0x6000C67 RVA=0x4B1CD30"); }
    }

    [Token(Token = "0x6000C68")]
    [Address(RVA = "0x4B1CD90", Offset = "0x4B1B790", VA = "0x184B1CD90")]
    public MaskedOcclusionRenderer(MaskedOcclusion feature, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C68 token=0x6000C68 RVA=0x4B1CD90");
    }

    [Token(Token = "0x6000C69")]
    [Address(RVA = "0x4B1D730", Offset = "0x4B1C130", VA = "0x184B1D730", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C69 token=0x6000C69 RVA=0x4B1D730");
    }

    [Token(Token = "0x6000C6A")]
    [Address(RVA = "0x4B1D980", Offset = "0x4B1C380", VA = "0x184B1D980", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C6A token=0x6000C6A RVA=0x4B1D980");
    }

    [Token(Token = "0x6000C6B")]
    [Address(RVA = "0x4B1DAF0", Offset = "0x4B1C4F0", VA = "0x184B1DAF0", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C6B token=0x6000C6B RVA=0x4B1DAF0");
    }

    [Token(Token = "0x6000C6C")]
    [Address(RVA = "0x1826B90", Offset = "0x1825590", VA = "0x181826B90")]
    private void OnCurrentChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C6C token=0x6000C6C RVA=0x1826B90");
    }

    [Token(Token = "0x6000C6D")]
    [Address(RVA = "0x4B1DB10", Offset = "0x4B1C510", VA = "0x184B1DB10")]
    private void DrawMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C6D token=0x6000C6D RVA=0x4B1DB10");
    }

    [Token(Token = "0x6000C6E")]
    [Address(RVA = "0x4B1DE00", Offset = "0x4B1C800", VA = "0x184B1DE00")]
    private void SetMainTexTexelSize(MaterialPropertyBlock propertyBlock, int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C6E token=0x6000C6E RVA=0x4B1DE00");
    }

    [Token(Token = "0x6000C6F")]
    [Address(RVA = "0x4B1DF30", Offset = "0x4B1C930", VA = "0x184B1DF30")]
    private void DrawAoEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C6F token=0x6000C6F RVA=0x4B1DF30");
    }

    [Token(Token = "0x6000C70")]
    [Address(RVA = "0x4B1F4C0", Offset = "0x4B1DEC0", VA = "0x184B1F4C0")]
    private void InitializeMaterialProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C70 token=0x6000C70 RVA=0x4B1F4C0");
    }

    [Token(Token = "0x6000C71")]
    [Address(RVA = "0x4B1F630", Offset = "0x4B1E030", VA = "0x184B1F630")]
    private void UpdateMaterialProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C71 token=0x6000C71 RVA=0x4B1F630");
    }

    [Token(Token = "0x6000C72")]
    [Address(RVA = "0x4B1F740", Offset = "0x4B1E140", VA = "0x184B1F740")]
    private void CreateMaskTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C72 token=0x6000C72 RVA=0x4B1F740");
    }

    [Token(Token = "0x6000C73")]
    [Address(RVA = "0x4B1F8A0", Offset = "0x4B1E2A0", VA = "0x184B1F8A0")]
    static MaskedOcclusionRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C73 token=0x6000C73 RVA=0x4B1F8A0");
    }
}
