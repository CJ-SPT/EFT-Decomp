// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.WettingStructure;

[Token(Token = "0x20000D9")]
public class WettingRenderer : IFeatureRenderer
{
    [Token(Token = "0x40006C9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int WetOffMask;

    [Token(Token = "0x40006CA")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int DiffuseColorId;

    [Token(Token = "0x40006CB")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int SpecColorId;

    [Token(Token = "0x40006CC")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int BiasId;

    [Token(Token = "0x40006CD")]
    [FieldOffset(Offset = "0x10")]
    public static readonly int IntensityId;

    [Token(Token = "0x40006CE")]
    [FieldOffset(Offset = "0x10")]
    private readonly Wetting _feature;

    [Token(Token = "0x40006CF")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _context;

    [Token(Token = "0x40006D0")]
    [FieldOffset(Offset = "0x20")]
    private readonly Material _material;

    [Token(Token = "0x40006D1")]
    [FieldOffset(Offset = "0x28")]
    private readonly Mesh _wetMesh;

    [Token(Token = "0x40006D2")]
    [FieldOffset(Offset = "0x30")]
    private readonly RenderTargetIdentifier[] _targets;

    [Token(Token = "0x40006D3")]
    [FieldOffset(Offset = "0x38")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x40006D4")]
    [FieldOffset(Offset = "0x40")]
    private bool _cacheValid;

    [Token(Token = "0x40006D5")]
    [FieldOffset(Offset = "0x41")]
    private bool _cachedEnabled;

    [Token(Token = "0x40006D6")]
    [FieldOffset(Offset = "0x42")]
    private bool _cachedWetOffMaskUsed;

    [Token(Token = "0x1700029D")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x60005EB")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005EB token=0x60005EB RVA=0x6C36F0"); }
    }

    [Token(Token = "0x60005EC")]
    [Address(RVA = "0x4AB16F0", Offset = "0x4AB00F0", VA = "0x184AB16F0")]
    public WettingRenderer(Wetting feature, FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005EC token=0x60005EC RVA=0x4AB16F0");
    }

    [Token(Token = "0x60005ED")]
    [Address(RVA = "0x4AB1B70", Offset = "0x4AB0570", VA = "0x184AB1B70", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005ED token=0x60005ED RVA=0x4AB1B70");
    }

    [Token(Token = "0x60005EE")]
    [Address(RVA = "0x4AB1C20", Offset = "0x4AB0620", VA = "0x184AB1C20", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005EE token=0x60005EE RVA=0x4AB1C20");
    }

    [Token(Token = "0x60005EF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005EF token=0x60005EF RVA=0x6C2000");
    }

    [Token(Token = "0x60005F0")]
    [Address(RVA = "0x4AB2020", Offset = "0x4AB0A20", VA = "0x184AB2020")]
    private void UpdateMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005F0 token=0x60005F0 RVA=0x4AB2020");
    }

    [Token(Token = "0x60005F1")]
    [Address(RVA = "0x4AB22C0", Offset = "0x4AB0CC0", VA = "0x184AB22C0")]
    private static Mesh CreateQuad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005F1 token=0x60005F1 RVA=0x4AB22C0");
    }

    [Token(Token = "0x60005F2")]
    [Address(RVA = "0x4AB26D0", Offset = "0x4AB10D0", VA = "0x184AB26D0")]
    static WettingRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005F2 token=0x60005F2 RVA=0x4AB26D0");
    }
}
