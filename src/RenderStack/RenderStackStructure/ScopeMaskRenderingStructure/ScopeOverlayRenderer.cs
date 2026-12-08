// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ScopeMaskRenderingStructure;

[Token(Token = "0x200016C")]
public class ScopeOverlayRenderer : IFeatureRenderer
{
    [Token(Token = "0x4000B1D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _scopeMaskId;

    [Token(Token = "0x4000B1E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _noiseTexId;

    [Token(Token = "0x4000B1F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _markTexId;

    [Token(Token = "0x4000B20")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _fadeTexId;

    [Token(Token = "0x4000B21")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _noiseTexStId;

    [Token(Token = "0x4000B22")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _fadeTexStId;

    [Token(Token = "0x4000B23")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _markShiftId;

    [Token(Token = "0x4000B24")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _markScaleId;

    [Token(Token = "0x4000B25")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _hdrId;

    [Token(Token = "0x4000B26")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _colorId;

    [Token(Token = "0x4000B27")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _maskTexId;

    [Token(Token = "0x4000B28")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _maskTex2Id;

    [Token(Token = "0x4000B29")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _shiftDirectionId;

    [Token(Token = "0x4000B2A")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _shiftsId;

    [Token(Token = "0x4000B2B")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int _scalesId;

    [Token(Token = "0x4000B2C")]
    [FieldOffset(Offset = "0x3C")]
    private static readonly int _switchToSightId;

    [Token(Token = "0x4000B2D")]
    [FieldOffset(Offset = "0x40")]
    private static readonly int _lensProjectionId;

    [Token(Token = "0x4000B2E")]
    [FieldOffset(Offset = "0x44")]
    private static readonly int _lensCoverageId;

    [Token(Token = "0x4000B2F")]
    private const int OPTIC_LENS_MASK_PASS = 0;

    [Token(Token = "0x4000B30")]
    private const int COLLIMATOR_CROSSHAIR_MASK_PASS = 0;

    [Token(Token = "0x4000B31")]
    private const int COLLIMATOR_LENS_MASK_PASS = 1;

    [Token(Token = "0x4000B32")]
    private const int LENS_COVERAGE_PASS = 0;

    [Token(Token = "0x4000B33")]
    private const int LENS_CAMERA_PASS = 1;

    [Token(Token = "0x4000B34")]
    private const int LENS_WINDOW_PASS = 2;

    [Token(Token = "0x4000B35")]
    [FieldOffset(Offset = "0x10")]
    private readonly ScopeOverlay _feature;

    [Token(Token = "0x4000B36")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4000B37")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _commandBufferBeforeGBuffer;

    [Token(Token = "0x4000B38")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _lensCommandBuffer;

    [Token(Token = "0x4000B39")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _collimatorMaskMaterial;

    [Token(Token = "0x4000B3A")]
    [FieldOffset(Offset = "0x38")]
    private readonly Material _collimatorCrosshairMaterial;

    [Token(Token = "0x4000B3B")]
    [FieldOffset(Offset = "0x40")]
    private readonly Material _scopeMaskMaterial;

    [Token(Token = "0x4000B3C")]
    [FieldOffset(Offset = "0x48")]
    private readonly Material _lensMaterial;

    [Token(Token = "0x4000B3D")]
    [FieldOffset(Offset = "0x50")]
    private readonly Plane[] _frustumPlanes;

    [Token(Token = "0x4000B3E")]
    [FieldOffset(Offset = "0x58")]
    private readonly MaterialPropertyBlock _sourcePropertyBlock;

    [Token(Token = "0x4000B3F")]
    [FieldOffset(Offset = "0x60")]
    private readonly MaterialPropertyBlock _drawPropertyBlock;

    [Token(Token = "0x4000B40")]
    [FieldOffset(Offset = "0x68")]
    private readonly MaterialPropertyBlock _lensPropertyBlock;

    [Token(Token = "0x4000B41")]
    [FieldOffset(Offset = "0x70")]
    private RenderTexture _maskTexture;

    [Token(Token = "0x1700041D")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x60009DD")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009DD token=0x60009DD RVA=0xB5B000"); }
    }

    [Token(Token = "0x60009DE")]
    [Address(RVA = "0x4AF7170", Offset = "0x4AF5B70", VA = "0x184AF7170")]
    public ScopeOverlayRenderer(ScopeOverlay feature, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009DE token=0x60009DE RVA=0x4AF7170");
    }

    [Token(Token = "0x60009DF")]
    [Address(RVA = "0x4AF7940", Offset = "0x4AF6340", VA = "0x184AF7940", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009DF token=0x60009DF RVA=0x4AF7940");
    }

    [Token(Token = "0x60009E0")]
    [Address(RVA = "0x4AF7A50", Offset = "0x4AF6450", VA = "0x184AF7A50", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009E0 token=0x60009E0 RVA=0x4AF7A50");
    }

    [Token(Token = "0x60009E1")]
    [Address(RVA = "0x4AF7B60", Offset = "0x4AF6560", VA = "0x184AF7B60", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009E1 token=0x60009E1 RVA=0x4AF7B60");
    }

    [Token(Token = "0x60009E2")]
    [Address(RVA = "0x4AF7B70", Offset = "0x4AF6570", VA = "0x184AF7B70")]
    private void RecordScopeMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009E2 token=0x60009E2 RVA=0x4AF7B70");
    }

    [Token(Token = "0x60009E3")]
    [Address(RVA = "0x4AF7F90", Offset = "0x4AF6990", VA = "0x184AF7F90")]
    private void RecordLens()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009E3 token=0x60009E3 RVA=0x4AF7F90");
    }

    [Token(Token = "0x60009E4")]
    [Address(RVA = "0x4AF8850", Offset = "0x4AF7250", VA = "0x184AF8850")]
    private void DrawCollimatorMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009E4 token=0x60009E4 RVA=0x4AF8850");
    }

    [Token(Token = "0x60009E5")]
    [Address(RVA = "0x4AF8B60", Offset = "0x4AF7560", VA = "0x184AF8B60")]
    private void DrawCollimatorCrosshair()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009E5 token=0x60009E5 RVA=0x4AF8B60");
    }

    [Token(Token = "0x60009E6")]
    [Address(RVA = "0x4AF9080", Offset = "0x4AF7A80", VA = "0x184AF9080")]
    private void DrawScopeMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009E6 token=0x60009E6 RVA=0x4AF9080");
    }

    [Token(Token = "0x60009E7")]
    [Address(RVA = "0x4AF91C0", Offset = "0x4AF7BC0", VA = "0x184AF91C0")]
    private bool IsInFrustum(Renderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009E7 token=0x60009E7 RVA=0x4AF91C0");
    }

    [Token(Token = "0x60009E8")]
    [Address(RVA = "0x4AF93C0", Offset = "0x4AF7DC0", VA = "0x184AF93C0")]
    private void CreateMaskTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009E8 token=0x60009E8 RVA=0x4AF93C0");
    }

    [Token(Token = "0x60009E9")]
    [Address(RVA = "0x4AF9630", Offset = "0x4AF8030", VA = "0x184AF9630")]
    private void FillCollimatorPropertyBlock(Renderer renderer, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009E9 token=0x60009E9 RVA=0x4AF9630");
    }

    [Token(Token = "0x60009EA")]
    [Address(RVA = "0x4AF9BC0", Offset = "0x4AF85C0", VA = "0x184AF9BC0")]
    private void FillLensPropertyBlock(Renderer renderer, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009EA token=0x60009EA RVA=0x4AF9BC0");
    }

    [Token(Token = "0x60009EB")]
    [Address(RVA = "0x4AFA010", Offset = "0x4AF8A10", VA = "0x184AFA010")]
    private void SetTexture(MaterialPropertyBlock block, int id, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009EB token=0x60009EB RVA=0x4AFA010");
    }

    [Token(Token = "0x60009EC")]
    [Address(RVA = "0x4AFA1E0", Offset = "0x4AF8BE0", VA = "0x184AFA1E0")]
    private Texture GetTexture(int id, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009EC token=0x60009EC RVA=0x4AFA1E0");
    }

    [Token(Token = "0x60009ED")]
    [Address(RVA = "0x4AFA2C0", Offset = "0x4AF8CC0", VA = "0x184AFA2C0")]
    private float GetFloat(int id, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009ED token=0x60009ED RVA=0x4AFA2C0");
    }

    [Token(Token = "0x60009EE")]
    [Address(RVA = "0x4AFA3F0", Offset = "0x4AF8DF0", VA = "0x184AFA3F0")]
    private Vector4 GetVector(int id, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009EE token=0x60009EE RVA=0x4AFA3F0");
    }

    [Token(Token = "0x60009EF")]
    [Address(RVA = "0x4AFA590", Offset = "0x4AF8F90", VA = "0x184AFA590")]
    static ScopeOverlayRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009EF token=0x60009EF RVA=0x4AFA590");
    }
}
