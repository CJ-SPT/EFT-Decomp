// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.SsrStructure;

[Token(Token = "0x2000160")]
public class ScreenSpaceReflectionsRenderer : IFeatureRenderer
{
    [Token(Token = "0x4000AC0")]
    private const int MaxLodCount = 12;

    [Token(Token = "0x4000AC1")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int NoiseId;

    [Token(Token = "0x4000AC2")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int TestId;

    [Token(Token = "0x4000AC3")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ResolveId;

    [Token(Token = "0x4000AC4")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int HistoryId;

    [Token(Token = "0x4000AC5")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int ViewMatrixId;

    [Token(Token = "0x4000AC6")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int InverseViewMatrixId;

    [Token(Token = "0x4000AC7")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int InverseProjectionMatrixId;

    [Token(Token = "0x4000AC8")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int ScreenSpaceProjectionMatrixId;

    [Token(Token = "0x4000AC9")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int Params2Id;

    [Token(Token = "0x4000ACA")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int AngleRejectionId;

    [Token(Token = "0x4000ACB")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int CutOffThresholdId;

    [Token(Token = "0x4000ACC")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int ParamsId;

    [Token(Token = "0x4000ACD")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int SourceId;

    [Token(Token = "0x4000ACE")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int ResultId;

    [Token(Token = "0x4000ACF")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int SizeId;

    [Token(Token = "0x4000AD0")]
    [FieldOffset(Offset = "0x10")]
    private readonly ScreenSpaceReflectionsProfile _profile;

    [Token(Token = "0x4000AD1")]
    [FieldOffset(Offset = "0x18")]
    private readonly ScreenSpaceReflections _feature;

    [Token(Token = "0x4000AD2")]
    [FieldOffset(Offset = "0x20")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4000AD3")]
    [FieldOffset(Offset = "0x28")]
    private readonly Material _material;

    [Token(Token = "0x4000AD4")]
    [FieldOffset(Offset = "0x30")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x4000AD5")]
    [FieldOffset(Offset = "0x38")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4000AD6")]
    [FieldOffset(Offset = "0x40")]
    private readonly int[] _mipIds;

    [Token(Token = "0x4000AD7")]
    [FieldOffset(Offset = "0x48")]
    private RenderTexture _resolveTex;

    [Token(Token = "0x4000AD8")]
    [FieldOffset(Offset = "0x50")]
    private RenderTexture _historyTex;

    [Token(Token = "0x4000AD9")]
    [FieldOffset(Offset = "0x58")]
    private RenderTexture _sourceCopy;

    [Token(Token = "0x4000ADA")]
    [FieldOffset(Offset = "0x60")]
    private RenderTexture _resolveTemp;

    [Token(Token = "0x4000ADB")]
    [FieldOffset(Offset = "0x68")]
    private int _size;

    [Token(Token = "0x4000ADC")]
    [FieldOffset(Offset = "0x6C")]
    private int _lodCount;

    [Token(Token = "0x4000ADD")]
    [FieldOffset(Offset = "0x70")]
    private Vector2Int _outputSize;

    [Token(Token = "0x4000ADE")]
    [FieldOffset(Offset = "0x78")]
    private Settings _settings;

    [Token(Token = "0x4000ADF")]
    [FieldOffset(Offset = "0x80")]
    private bool _resetHistory;

    [Token(Token = "0x170003FE")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6000985")]
        [Address(RVA = "0x4AF00B0", Offset = "0x4AEEAB0", VA = "0x184AF00B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000985 token=0x6000985 RVA=0x4AF00B0"); }
    }

    [Token(Token = "0x6000986")]
    [Address(RVA = "0x4AF00E0", Offset = "0x4AEEAE0", VA = "0x184AF00E0")]
    public ScreenSpaceReflectionsRenderer(ScreenSpaceReflections feature, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000986 token=0x6000986 RVA=0x4AF00E0");
    }

    [Token(Token = "0x6000987")]
    [Address(RVA = "0x4AF0980", Offset = "0x4AEF380", VA = "0x184AF0980", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000987 token=0x6000987 RVA=0x4AF0980");
    }

    [Token(Token = "0x6000988")]
    [Address(RVA = "0x4AF0CC0", Offset = "0x4AEF6C0", VA = "0x184AF0CC0")]
    private void OnEnabledChanged(bool isEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000988 token=0x6000988 RVA=0x4AF0CC0");
    }

    [Token(Token = "0x6000989")]
    [Address(RVA = "0x4AF0DA0", Offset = "0x4AEF7A0", VA = "0x184AF0DA0")]
    private void OnQualityChanged(Quality quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000989 token=0x6000989 RVA=0x4AF0DA0");
    }

    [Token(Token = "0x600098A")]
    [Address(RVA = "0x4AF0E70", Offset = "0x4AEF870", VA = "0x184AF0E70", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600098A token=0x600098A RVA=0x4AF0E70");
    }

    [Token(Token = "0x600098B")]
    [Address(RVA = "0x4AF0EA0", Offset = "0x4AEF8A0", VA = "0x184AF0EA0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600098B token=0x600098B RVA=0x4AF0EA0");
    }

    [Token(Token = "0x600098C")]
    [Address(RVA = "0x4AF1550", Offset = "0x4AEFF50", VA = "0x184AF1550")]
    private void PreparePropertyBlock()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600098C token=0x600098C RVA=0x4AF1550");
    }

    [Token(Token = "0x600098D")]
    [Address(RVA = "0x4AF1D40", Offset = "0x4AF0740", VA = "0x184AF1D40")]
    private void DrawGaussianMips()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600098D token=0x600098D RVA=0x4AF1D40");
    }

    [Token(Token = "0x600098E")]
    [Address(RVA = "0x4AF26B0", Offset = "0x4AF10B0", VA = "0x184AF26B0")]
    private void CreateTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600098E token=0x600098E RVA=0x4AF26B0");
    }

    [Token(Token = "0x600098F")]
    [Address(RVA = "0x4AF2CA0", Offset = "0x4AF16A0", VA = "0x184AF2CA0")]
    private void RecreateTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600098F token=0x600098F RVA=0x4AF2CA0");
    }

    [Token(Token = "0x6000990")]
    [Address(RVA = "0x4AF2D40", Offset = "0x4AF1740", VA = "0x184AF2D40")]
    private void ReleaseTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000990 token=0x6000990 RVA=0x4AF2D40");
    }

    [Token(Token = "0x6000991")]
    [Address(RVA = "0x4AF2DB0", Offset = "0x4AF17B0", VA = "0x184AF2DB0")]
    private void AddBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000991 token=0x6000991 RVA=0x4AF2DB0");
    }

    [Token(Token = "0x6000992")]
    [Address(RVA = "0x4AF2E20", Offset = "0x4AF1820", VA = "0x184AF2E20")]
    private void RemoveBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000992 token=0x6000992 RVA=0x4AF2E20");
    }

    [Token(Token = "0x6000993")]
    [Address(RVA = "0x4AF2E60", Offset = "0x4AF1860", VA = "0x184AF2E60")]
    private void CalculateSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000993 token=0x6000993 RVA=0x4AF2E60");
    }

    [Token(Token = "0x6000994")]
    [Address(RVA = "0x4AF2F50", Offset = "0x4AF1950", VA = "0x184AF2F50")]
    static ScreenSpaceReflectionsRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000994 token=0x6000994 RVA=0x4AF2F50");
    }
}
