// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.OutlineStructure;

[Token(Token = "0x20001B1")]
public sealed class OutlineFeatureRenderer : IFeatureRenderer
{
    [Token(Token = "0x20001B2")]
    private enum Mask
    {
        [Token(Token = "0x4000D1D")]
        Alpha = 1,

        [Token(Token = "0x4000D1E")]
        Blue,

        [Token(Token = "0x4000D1F")]
        Green,

        [Token(Token = "0x4000D20")]
        Red,
    }

    [Token(Token = "0x20001B3")]
    private enum Pass
    {
        [Token(Token = "0x4000D22")]
        DrawRenderer,

        [Token(Token = "0x4000D23")]
        Subtract,

        [Token(Token = "0x4000D24")]
        Composite,
    }

    [Token(Token = "0x4000D0C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int OutlineRtId;

    [Token(Token = "0x4000D0D")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int OutlineCopyId;

    [Token(Token = "0x4000D0E")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int TempRtId;

    [Token(Token = "0x4000D0F")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int OutlineColorsId;

    [Token(Token = "0x4000D10")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int MaskId;

    [Token(Token = "0x4000D11")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int ColorMaskId;

    [Token(Token = "0x4000D12")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int OutlineFadeId;

    [Token(Token = "0x4000D13")]
    [FieldOffset(Offset = "0x10")]
    private readonly Vector4[] _colors;

    [Token(Token = "0x4000D14")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _context;

    [Token(Token = "0x4000D15")]
    [FieldOffset(Offset = "0x20")]
    private readonly Outline _feature;

    [Token(Token = "0x4000D16")]
    [FieldOffset(Offset = "0x28")]
    private readonly OutlineProfile _profile;

    [Token(Token = "0x4000D17")]
    [FieldOffset(Offset = "0x30")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4000D18")]
    [FieldOffset(Offset = "0x38")]
    private readonly Material _outlineMaterial;

    [Token(Token = "0x4000D19")]
    [FieldOffset(Offset = "0x40")]
    private readonly Material[] _maskMaterials;

    [Token(Token = "0x4000D1A")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<Material> _sharedMaterials;

    [Token(Token = "0x4000D1B")]
    [FieldOffset(Offset = "0x50")]
    private readonly OutlineBlur _blur;

    [Token(Token = "0x17000521")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6000C24")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C24 token=0x6000C24 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6000C25")]
    [Address(RVA = "0x4B19C50", Offset = "0x4B18650", VA = "0x184B19C50")]
    public OutlineFeatureRenderer(FeatureContext context, Outline feature)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C25 token=0x6000C25 RVA=0x4B19C50");
    }

    [Token(Token = "0x6000C26")]
    [Address(RVA = "0x4B1A3C0", Offset = "0x4B18DC0", VA = "0x184B1A3C0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C26 token=0x6000C26 RVA=0x4B1A3C0");
    }

    [Token(Token = "0x6000C27")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C27 token=0x6000C27 RVA=0x6C2000");
    }

    [Token(Token = "0x6000C28")]
    [Address(RVA = "0x4B1A7C0", Offset = "0x4B191C0", VA = "0x184B1A7C0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C28 token=0x6000C28 RVA=0x4B1A7C0");
    }

    [Token(Token = "0x6000C29")]
    [Address(RVA = "0x4B1A8F0", Offset = "0x4B192F0", VA = "0x184B1A8F0")]
    private void Render(
        OutlineRequest request,
        RenderTargetIdentifier destination,
        RenderTextureDescriptor descriptor,
        OutlineSettings settings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C29 token=0x6000C29 RVA=0x4B1A8F0");
    }

    [Token(Token = "0x6000C2A")]
    [Address(RVA = "0x4B1B6E0", Offset = "0x4B1A0E0", VA = "0x184B1B6E0")]
    private void Draw(OutlineRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C2A token=0x6000C2A RVA=0x4B1B6E0");
    }

    [Token(Token = "0x6000C2B")]
    [Address(RVA = "0x4B1B8C0", Offset = "0x4B1A2C0", VA = "0x184B1B8C0")]
    private void Draw(List<Renderer> renderers, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C2B token=0x6000C2B RVA=0x4B1B8C0");
    }

    [Token(Token = "0x6000C2C")]
    [Address(RVA = "0x4B1BAA0", Offset = "0x4B1A4A0", VA = "0x184B1BAA0")]
    private Material CreateMaskMaterial(Mask mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C2C token=0x6000C2C RVA=0x4B1BAA0");
    }

    [Token(Token = "0x6000C2D")]
    [Address(RVA = "0x4B1BB70", Offset = "0x4B1A570", VA = "0x184B1BB70")]
    private static int GetMaskValue(Mask mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C2D token=0x6000C2D RVA=0x4B1BB70");
    }

    [Token(Token = "0x6000C2E")]
    [Address(RVA = "0x4B1BB80", Offset = "0x4B1A580", VA = "0x184B1BB80")]
    static OutlineFeatureRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C2E token=0x6000C2E RVA=0x4B1BB80");
    }
}
