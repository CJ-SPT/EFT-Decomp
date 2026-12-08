// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003A5")]
public class DynamicRenderTarget
{
    [Token(Token = "0x4001884")]
    [FieldOffset(Offset = "0x10")]
    private RenderTexture _renderTexture;

    [Token(Token = "0x17000913")]
    public RenderTextureDescriptor Descriptor
    {
        [Token(Token = "0x600188D")]
        [Address(RVA = "0x4A76500", Offset = "0x4A74F00", VA = "0x184A76500")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600188D token=0x600188D RVA=0x4A76500"); }
    }

    [Token(Token = "0x17000914")]
    public Vector2Int Size
    {
        [Token(Token = "0x600188E")]
        [Address(RVA = "0x4A76550", Offset = "0x4A74F50", VA = "0x184A76550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600188E token=0x600188E RVA=0x4A76550"); }
    }

    [Token(Token = "0x600188F")]
    [Address(RVA = "0x4A765B0", Offset = "0x4A74FB0", VA = "0x184A765B0")]
    public DynamicRenderTarget(string name, RenderTextureFormat format, Vector2Int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600188F token=0x600188F RVA=0x4A765B0");
    }

    [Token(Token = "0x6001890")]
    [Address(RVA = "0x4A76740", Offset = "0x4A75140", VA = "0x184A76740")]
    public void ReCreate(Vector2Int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001890 token=0x6001890 RVA=0x4A76740");
    }

    [Token(Token = "0x6001891")]
    [Address(RVA = "0xC02640", Offset = "0xC01040", VA = "0x180C02640")]
    public static implicit operator RenderTexture(DynamicRenderTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001891 token=0x6001891 RVA=0xC02640");
    }

    [Token(Token = "0x6001892")]
    [Address(RVA = "0x4A768D0", Offset = "0x4A752D0", VA = "0x184A768D0")]
    public static implicit operator RenderTargetIdentifier(DynamicRenderTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001892 token=0x6001892 RVA=0x4A768D0");
    }

    [Token(Token = "0x6001893")]
    [Address(RVA = "0x4A76910", Offset = "0x4A75310", VA = "0x184A76910")]
    public static implicit operator bool(DynamicRenderTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001893 token=0x6001893 RVA=0x4A76910");
    }

    [Token(Token = "0x6001894")]
    [Address(RVA = "0x4A769F0", Offset = "0x4A753F0", VA = "0x184A769F0")]
    public void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001894 token=0x6001894 RVA=0x4A769F0");
    }
}
