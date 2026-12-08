// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.WaterStructure;

[Token(Token = "0x2000112")]
public class WaterSurface
{
    [Token(Token = "0x40008A3")]
    private const string SnowMaskKeyword = "SNOW_MASK";

    [Token(Token = "0x40008A4")]
    [FieldOffset(Offset = "0x10")]
    private readonly Water _feature;

    [Token(Token = "0x40008A5")]
    [FieldOffset(Offset = "0x18")]
    private readonly WaterSettings _settings;

    [Token(Token = "0x40008A6")]
    [FieldOffset(Offset = "0x20")]
    private readonly Material _material;

    [Token(Token = "0x40008A7")]
    [FieldOffset(Offset = "0x28")]
    private readonly RenderTargetIdentifier[] _mrt;

    [Token(Token = "0x40008A8")]
    [FieldOffset(Offset = "0x30")]
    private readonly RenderTargetIdentifier[] _snowMrt;

    [Token(Token = "0x1700033E")]
    private bool IsValid
    {
        [Token(Token = "0x600077F")]
        [Address(RVA = "0x4ACBAF0", Offset = "0x4ACA4F0", VA = "0x184ACBAF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600077F token=0x600077F RVA=0x4ACBAF0"); }
    }

    [Token(Token = "0x6000780")]
    [Address(RVA = "0x4ACBB40", Offset = "0x4ACA540", VA = "0x184ACBB40")]
    public WaterSurface(Water feature)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000780 token=0x6000780 RVA=0x4ACBB40");
    }

    [Token(Token = "0x6000781")]
    [Address(RVA = "0x4ACC070", Offset = "0x4ACAA70", VA = "0x184ACC070")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000781 token=0x6000781 RVA=0x4ACC070");
    }

    [Token(Token = "0x6000782")]
    [Address(RVA = "0x4ACC0D0", Offset = "0x4ACAAD0", VA = "0x184ACC0D0")]
    public void Render(Camera camera, CommandBuffer cmd, RenderTargetIdentifier exclusionTarget, RenderTargetIdentifier target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000782 token=0x6000782 RVA=0x4ACC0D0");
    }

    [Token(Token = "0x6000783")]
    [Address(RVA = "0x4ACC3B0", Offset = "0x4ACADB0", VA = "0x184ACC3B0")]
    private void Prepare(CommandBuffer cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000783 token=0x6000783 RVA=0x4ACC3B0");
    }

    [Token(Token = "0x6000784")]
    [Address(RVA = "0x4ACC730", Offset = "0x4ACB130", VA = "0x184ACC730")]
    private void RenderSurface(CommandBuffer cmd, RenderTargetIdentifier[] targets, RenderTargetIdentifier target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000784 token=0x6000784 RVA=0x4ACC730");
    }

    [Token(Token = "0x6000785")]
    [Address(RVA = "0x4ACCA40", Offset = "0x4ACB440", VA = "0x184ACCA40")]
    private void RestoreSurface(CommandBuffer cmd, RenderTargetIdentifier target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000785 token=0x6000785 RVA=0x4ACCA40");
    }

    [Token(Token = "0x6000786")]
    [Address(RVA = "0x4ACCD60", Offset = "0x4ACB760", VA = "0x184ACCD60")]
    private void SetProperties(MaterialPropertyBlock block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000786 token=0x6000786 RVA=0x4ACCD60");
    }
}
