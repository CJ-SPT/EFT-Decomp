// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.WeaponDecalsStructure;

[Token(Token = "0x20000E2")]
internal sealed class WeaponDecalsRenderer : IFeatureRenderer
{
    [Token(Token = "0x40006EC")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int NormalsId;

    [Token(Token = "0x40006ED")]
    [FieldOffset(Offset = "0x10")]
    private readonly RenderTargetIdentifier[] _mrt;

    [Token(Token = "0x40006EE")]
    [FieldOffset(Offset = "0x18")]
    private readonly WeaponDecals _feature;

    [Token(Token = "0x40006EF")]
    [FieldOffset(Offset = "0x20")]
    private readonly FeatureContext _context;

    [Token(Token = "0x40006F0")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x40006F1")]
    [FieldOffset(Offset = "0x30")]
    private int _recordedVersion;

    [Token(Token = "0x170002A8")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6000623")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000623 token=0x6000623 RVA=0xB5B000"); }
    }

    [Token(Token = "0x6000624")]
    [Address(RVA = "0x4AB5020", Offset = "0x4AB3A20", VA = "0x184AB5020")]
    public WeaponDecalsRenderer(WeaponDecals feature, FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000624 token=0x6000624 RVA=0x4AB5020");
    }

    [Token(Token = "0x6000625")]
    [Address(RVA = "0x4AB53E0", Offset = "0x4AB3DE0", VA = "0x184AB53E0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000625 token=0x6000625 RVA=0x4AB53E0");
    }

    [Token(Token = "0x6000626")]
    [Address(RVA = "0x4AB5430", Offset = "0x4AB3E30", VA = "0x184AB5430", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000626 token=0x6000626 RVA=0x4AB5430");
    }

    [Token(Token = "0x6000627")]
    [Address(RVA = "0x4AB5B30", Offset = "0x4AB4530", VA = "0x184AB5B30", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000627 token=0x6000627 RVA=0x4AB5B30");
    }

    [Token(Token = "0x6000628")]
    [Address(RVA = "0x4A35340", Offset = "0x4A33D40", VA = "0x184A35340")]
    private static RenderTextureDescriptor CreateNormalsDescriptor(RenderTextureDescriptor source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000628 token=0x6000628 RVA=0x4A35340");
    }

    [Token(Token = "0x6000629")]
    [Address(RVA = "0x4AB5B40", Offset = "0x4AB4540", VA = "0x184AB5B40")]
    static WeaponDecalsRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000629 token=0x6000629 RVA=0x4AB5B40");
    }
}
