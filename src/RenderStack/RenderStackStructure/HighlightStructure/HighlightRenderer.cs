// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.HighlightStructure;

[Token(Token = "0x20001DB")]
public sealed class HighlightRenderer : IFeatureRenderer
{
    [Token(Token = "0x4000E2C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ColorId;

    [Token(Token = "0x4000E2D")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int OffsetId;

    [Token(Token = "0x4000E2E")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int CompositeTextureId;

    [Token(Token = "0x4000E2F")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int MaskTextureId;

    [Token(Token = "0x4000E30")]
    private const int MASK_VISIBLE_PASS = 0;

    [Token(Token = "0x4000E31")]
    private const int MASK_OVERLAY_PASS = 1;

    [Token(Token = "0x4000E32")]
    private const int COMPOSITE_PASS = 2;

    [Token(Token = "0x4000E33")]
    [FieldOffset(Offset = "0x10")]
    private readonly FeatureContext _context;

    [Token(Token = "0x4000E34")]
    [FieldOffset(Offset = "0x18")]
    private readonly Highlight _feature;

    [Token(Token = "0x4000E35")]
    [FieldOffset(Offset = "0x20")]
    private readonly HighlightProfile _profile;

    [Token(Token = "0x4000E36")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4000E37")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _material;

    [Token(Token = "0x170005A0")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6000D5D")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D5D token=0x6000D5D RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6000D5E")]
    [Address(RVA = "0x4B2D1A0", Offset = "0x4B2BBA0", VA = "0x184B2D1A0")]
    public HighlightRenderer(Highlight feature, FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D5E token=0x6000D5E RVA=0x4B2D1A0");
    }

    [Token(Token = "0x6000D5F")]
    [Address(RVA = "0x4B2D490", Offset = "0x4B2BE90", VA = "0x184B2D490", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D5F token=0x6000D5F RVA=0x4B2D490");
    }

    [Token(Token = "0x6000D60")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D60 token=0x6000D60 RVA=0x6C2000");
    }

    [Token(Token = "0x6000D61")]
    [Address(RVA = "0x4B2E040", Offset = "0x4B2CA40", VA = "0x184B2E040", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D61 token=0x6000D61 RVA=0x4B2E040");
    }

    [Token(Token = "0x6000D62")]
    [Address(RVA = "0x4B2E0D0", Offset = "0x4B2CAD0", VA = "0x184B2E0D0")]
    private void DrawMeshes(int pass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D62 token=0x6000D62 RVA=0x4B2E0D0");
    }

    [Token(Token = "0x6000D63")]
    [Address(RVA = "0x4B2E2E0", Offset = "0x4B2CCE0", VA = "0x184B2E2E0")]
    static HighlightRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D63 token=0x6000D63 RVA=0x4B2E2E0");
    }
}
