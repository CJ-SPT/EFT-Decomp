// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.SnowStructure;

[Token(Token = "0x2000165")]
public sealed class SnowRenderer : IFeatureRenderer
{
    [Token(Token = "0x4000AF4")]
    private const string PrepareBufferName = "Snow Prepare";

    [Token(Token = "0x4000AF5")]
    private const string GeometryEndBufferName = "Snow Geometry End";

    [Token(Token = "0x4000AF6")]
    private const string DrawBufferName = "Snow";

    [Token(Token = "0x4000AF7")]
    private const string ExclusionTextureName = "Snow Exclusion";

    [Token(Token = "0x4000AF8")]
    private const int CopySurfacePass = 0;

    [Token(Token = "0x4000AF9")]
    private const int CoveragePass = 1;

    [Token(Token = "0x4000AFA")]
    private const int SwampMaskSlot = 4;

    [Token(Token = "0x4000AFB")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int EncodedEmissionId;

    [Token(Token = "0x4000AFC")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int NormalCopyId;

    [Token(Token = "0x4000AFD")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int DisableMaskId;

    [Token(Token = "0x4000AFE")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int SwampMaskId;

    [Token(Token = "0x4000AFF")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int InverseViewProjectionId;

    [Token(Token = "0x4000B00")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int MapMinId;

    [Token(Token = "0x4000B01")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int MapMaxId;

    [Token(Token = "0x4000B02")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int TilingId;

    [Token(Token = "0x4000B03")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int NoiseTilingId;

    [Token(Token = "0x4000B04")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int MapDownscaleId;

    [Token(Token = "0x4000B05")]
    [FieldOffset(Offset = "0x10")]
    private readonly SnowProfile _profile;

    [Token(Token = "0x4000B06")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _context;

    [Token(Token = "0x4000B07")]
    [FieldOffset(Offset = "0x20")]
    private readonly Action<RenderStackStructure.Data.CameraType> _onDispose;

    [Token(Token = "0x4000B08")]
    [FieldOffset(Offset = "0x28")]
    private readonly Material _material;

    [Token(Token = "0x4000B09")]
    [FieldOffset(Offset = "0x30")]
    private readonly RenderTexture _mask;

    [Token(Token = "0x4000B0A")]
    [FieldOffset(Offset = "0x38")]
    private readonly CommandBuffer _prepare;

    [Token(Token = "0x4000B0B")]
    [FieldOffset(Offset = "0x40")]
    private readonly CommandBuffer _geometryEnd;

    [Token(Token = "0x4000B0C")]
    [FieldOffset(Offset = "0x48")]
    private readonly CommandBuffer _draw;

    [Token(Token = "0x4000B0D")]
    [FieldOffset(Offset = "0x50")]
    private readonly RenderTargetIdentifier[] _targets;

    [Token(Token = "0x1700040C")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x60009B1")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009B1 token=0x60009B1 RVA=0xB5B000"); }
    }

    [Token(Token = "0x1700040D")]
    public RenderTargetIdentifier ExclusionTarget
    {
        [Token(Token = "0x60009B2")]
        [Address(RVA = "0x4AF4440", Offset = "0x4AF2E40", VA = "0x184AF4440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009B2 token=0x60009B2 RVA=0x4AF4440"); }
    }

    [Token(Token = "0x60009B3")]
    [Address(RVA = "0x4AF44A0", Offset = "0x4AF2EA0", VA = "0x184AF44A0")]
    public SnowRenderer(SnowProfile profile, FeatureContext context, Action<RenderStackStructure.Data.CameraType> onDispose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009B3 token=0x60009B3 RVA=0x4AF44A0");
    }

    [Token(Token = "0x60009B4")]
    [Address(RVA = "0x4AF4CF0", Offset = "0x4AF36F0", VA = "0x184AF4CF0")]
    public void SetMap(SnowMapData map)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009B4 token=0x60009B4 RVA=0x4AF4CF0");
    }

    [Token(Token = "0x60009B5")]
    [Address(RVA = "0x4AF4E50", Offset = "0x4AF3850", VA = "0x184AF4E50", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009B5 token=0x60009B5 RVA=0x4AF4E50");
    }

    [Token(Token = "0x60009B6")]
    [Address(RVA = "0x4AF51F0", Offset = "0x4AF3BF0", VA = "0x184AF51F0", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009B6 token=0x60009B6 RVA=0x4AF51F0");
    }

    [Token(Token = "0x60009B7")]
    [Address(RVA = "0x4AF53C0", Offset = "0x4AF3DC0", VA = "0x184AF53C0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009B7 token=0x60009B7 RVA=0x4AF53C0");
    }

    [Token(Token = "0x60009B8")]
    [Address(RVA = "0x4AF55B0", Offset = "0x4AF3FB0", VA = "0x184AF55B0")]
    private void UpdateTargets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009B8 token=0x60009B8 RVA=0x4AF55B0");
    }

    [Token(Token = "0x60009B9")]
    [Address(RVA = "0x4AF6360", Offset = "0x4AF4D60", VA = "0x184AF6360")]
    private static RenderTexture CreateMask(Vector2Int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009B9 token=0x60009B9 RVA=0x4AF6360");
    }

    [Token(Token = "0x60009BA")]
    [Address(RVA = "0x4AF64E0", Offset = "0x4AF4EE0", VA = "0x184AF64E0")]
    static SnowRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009BA token=0x60009BA RVA=0x4AF64E0");
    }
}
