// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000094")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Vibrance")]
public class CC_Vibrance : CC_Base
{
    [Token(Token = "0x40002A1")]
    [FieldOffset(Offset = "0x38")]
    [Range(-100f, 100f)]
    public float amount;

    [Token(Token = "0x40002A2")]
    [FieldOffset(Offset = "0x3C")]
    [Range(-5f, 5f)]
    public float redChannel;

    [Token(Token = "0x40002A3")]
    [FieldOffset(Offset = "0x40")]
    [Range(-5f, 5f)]
    public float greenChannel;

    [Token(Token = "0x40002A4")]
    [FieldOffset(Offset = "0x44")]
    [Range(-5f, 5f)]
    public float blueChannel;

    [Token(Token = "0x40002A5")]
    [FieldOffset(Offset = "0x48")]
    public bool advanced;

    [Token(Token = "0x40002A6")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _amount;

    [Token(Token = "0x40002A7")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _channels;

    [Token(Token = "0x600039A")]
    [Address(RVA = "0x719E60", Offset = "0x718860", VA = "0x180719E60", Slot = "7")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600039A token=0x600039A RVA=0x719E60");
    }

    [Token(Token = "0x600039B")]
    [Address(RVA = "0x71A070", Offset = "0x718A70", VA = "0x18071A070")]
    public CC_Vibrance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600039B token=0x600039B RVA=0x71A070");
    }

    [Token(Token = "0x600039C")]
    [Address(RVA = "0x71A0D0", Offset = "0x718AD0", VA = "0x18071A0D0")]
    static CC_Vibrance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600039C token=0x600039C RVA=0x71A0D0");
    }
}
