// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.FXAA;

[Token(Token = "0x2000397")]
public class FastApproximateAntialiasing : IAntialiasing
{
    [Token(Token = "0x4001855")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int DitheringTexId;

    [Token(Token = "0x4001856")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int DitheringCoordsId;

    [Token(Token = "0x4001857")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int LumaInAlphaId;

    [Token(Token = "0x4001858")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int RenderViewportScaleFactorId;

    [Token(Token = "0x4001859")]
    private const int ALPHA_LUMINANCE_PASS = 0;

    [Token(Token = "0x400185A")]
    private const int FXAA_PASS = 1;

    [Token(Token = "0x400185B")]
    private const string FXAA = "FXAA";

    [Token(Token = "0x400185C")]
    private const string FXAA_LOW = "FXAA_LOW";

    [Token(Token = "0x400185D")]
    private const string FXAA_KEEP_ALPHA = "FXAA_KEEP_ALPHA";

    [Token(Token = "0x400185E")]
    [FieldOffset(Offset = "0x10")]
    private readonly FastApproximateAntialiasingSettings _settings;

    [Token(Token = "0x400185F")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _context;

    [Token(Token = "0x4001860")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4001861")]
    [FieldOffset(Offset = "0x28")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x4001862")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _material;

    [Token(Token = "0x4001863")]
    [FieldOffset(Offset = "0x38")]
    private readonly System.Random _random;

    [Token(Token = "0x4001864")]
    [FieldOffset(Offset = "0x40")]
    private int _noiseTextureIndex;

    [Token(Token = "0x170008F2")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6001840")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001840 token=0x6001840 RVA=0xB5BC10"); }
    }

    [Token(Token = "0x6001841")]
    [Address(RVA = "0x4A74CA0", Offset = "0x4A736A0", VA = "0x184A74CA0")]
    public FastApproximateAntialiasing(FastApproximateAntialiasingSettings settings, FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001841 token=0x6001841 RVA=0x4A74CA0");
    }

    [Token(Token = "0x6001842")]
    [Address(RVA = "0x4A75060", Offset = "0x4A73A60", VA = "0x184A75060", Slot = "5")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001842 token=0x6001842 RVA=0x4A75060");
    }

    [Token(Token = "0x6001843")]
    [Address(RVA = "0x4A750F0", Offset = "0x4A73AF0", VA = "0x184A750F0", Slot = "6")]
    public void PrepareRender(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001843 token=0x6001843 RVA=0x4A750F0");
    }

    [Token(Token = "0x6001844")]
    [Address(RVA = "0x4A751C0", Offset = "0x4A73BC0", VA = "0x184A751C0", Slot = "7")]
    public void Render(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001844 token=0x6001844 RVA=0x4A751C0");
    }

    [Token(Token = "0x6001845")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001845 token=0x6001845 RVA=0x6C2000");
    }

    [Token(Token = "0x6001846")]
    [Address(RVA = "0x4A759B0", Offset = "0x4A743B0", VA = "0x184A759B0")]
    static FastApproximateAntialiasing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001846 token=0x6001846 RVA=0x4A759B0");
    }
}
