// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.CrosshairFeatureStructure;

[Token(Token = "0x200034C")]
public class CrosshairFeatureRenderer : IFeatureRenderer
{
    [Token(Token = "0x4001628")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _crosshairNonJitteredProjId;

    [Token(Token = "0x4001629")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _crosshairTextureId;

    [Token(Token = "0x400162A")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _scaleId;

    [Token(Token = "0x400162B")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _shrinkSizeId;

    [Token(Token = "0x400162C")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _minPixelCullSizeId;

    [Token(Token = "0x400162D")]
    [FieldOffset(Offset = "0x10")]
    private readonly CrosshairFeature _feature;

    [Token(Token = "0x400162E")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _context;

    [Token(Token = "0x400162F")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4001630")]
    [FieldOffset(Offset = "0x28")]
    private readonly Material _material;

    [Token(Token = "0x4001631")]
    [FieldOffset(Offset = "0x30")]
    private RenderTexture _crosshairTexture;

    [Token(Token = "0x17000833")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x600163C")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600163C token=0x600163C RVA=0x6C36F0"); }
    }

    [Token(Token = "0x600163D")]
    [Address(RVA = "0x4A4C010", Offset = "0x4A4AA10", VA = "0x184A4C010")]
    public CrosshairFeatureRenderer(CrosshairFeature feature, FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600163D token=0x600163D RVA=0x4A4C010");
    }

    [Token(Token = "0x600163E")]
    [Address(RVA = "0x4A4C2E0", Offset = "0x4A4ACE0", VA = "0x184A4C2E0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600163E token=0x600163E RVA=0x4A4C2E0");
    }

    [Token(Token = "0x600163F")]
    [Address(RVA = "0x4A4C380", Offset = "0x4A4AD80", VA = "0x184A4C380", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600163F token=0x600163F RVA=0x4A4C380");
    }

    [Token(Token = "0x6001640")]
    [Address(RVA = "0x4A4CCC0", Offset = "0x4A4B6C0", VA = "0x184A4CCC0", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001640 token=0x6001640 RVA=0x4A4CCC0");
    }

    [Token(Token = "0x6001641")]
    [Address(RVA = "0x4A4CCD0", Offset = "0x4A4B6D0", VA = "0x184A4CCD0")]
    private void CreateCrosshairTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001641 token=0x6001641 RVA=0x4A4CCD0");
    }

    [Token(Token = "0x6001642")]
    [Address(RVA = "0x4A4CF70", Offset = "0x4A4B970", VA = "0x184A4CF70")]
    static CrosshairFeatureRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001642 token=0x6001642 RVA=0x4A4CF70");
    }
}
