// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.AmbientHighlightStructure;

[Token(Token = "0x2000376")]
public class AmbientHighlightRenderer : IFeatureRenderer
{
    [Token(Token = "0x4001721")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _srcBlendID;

    [Token(Token = "0x4001722")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _dstBlendID;

    [Token(Token = "0x4001723")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _stencilId;

    [Token(Token = "0x4001724")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _highlightMultiplier;

    [Token(Token = "0x4001725")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _ambientBlur;

    [Token(Token = "0x4001726")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int[] _idSha;

    [Token(Token = "0x4001727")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int[] _idShb;

    [Token(Token = "0x4001728")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _idShc;

    [Token(Token = "0x4001729")]
    [FieldOffset(Offset = "0x10")]
    private readonly AmbientHighlight _feature;

    [Token(Token = "0x400172A")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x400172B")]
    [FieldOffset(Offset = "0x20")]
    private readonly Mesh _quadMesh;

    [Token(Token = "0x400172C")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x400172D")]
    [FieldOffset(Offset = "0x30")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x1700088F")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6001757")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001757 token=0x6001757 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6001758")]
    [Address(RVA = "0x4A5DE10", Offset = "0x4A5C810", VA = "0x184A5DE10")]
    public AmbientHighlightRenderer(AmbientHighlight feature, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001758 token=0x6001758 RVA=0x4A5DE10");
    }

    [Token(Token = "0x6001759")]
    [Address(RVA = "0x4A5E180", Offset = "0x4A5CB80", VA = "0x184A5E180", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001759 token=0x6001759 RVA=0x4A5E180");
    }

    [Token(Token = "0x600175A")]
    [Address(RVA = "0x4A5E220", Offset = "0x4A5CC20", VA = "0x184A5E220", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600175A token=0x600175A RVA=0x4A5E220");
    }

    [Token(Token = "0x600175B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600175B token=0x600175B RVA=0x6C2000");
    }

    [Token(Token = "0x600175C")]
    [Address(RVA = "0x4A5EB30", Offset = "0x4A5D530", VA = "0x184A5EB30")]
    private void UpdateHarmonics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600175C token=0x600175C RVA=0x4A5EB30");
    }

    [Token(Token = "0x600175D")]
    [Address(RVA = "0x4A5F020", Offset = "0x4A5DA20", VA = "0x184A5F020")]
    static AmbientHighlightRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600175D token=0x600175D RVA=0x4A5F020");
    }
}
