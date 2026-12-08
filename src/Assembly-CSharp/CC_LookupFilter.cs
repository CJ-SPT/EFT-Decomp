// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200008A")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Lookup Filter (Color Grading)")]
public class CC_LookupFilter : CC_Base
{
    [Token(Token = "0x400025B")]
    [FieldOffset(Offset = "0x38")]
    public Texture lookupTexture;

    [Token(Token = "0x400025C")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 1f)]
    public float amount;

    [Token(Token = "0x400025D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _lookupTex;

    [Token(Token = "0x400025E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _amount;

    [Token(Token = "0x6000377")]
    [Address(RVA = "0x717330", Offset = "0x715D30", VA = "0x180717330", Slot = "7")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000377 token=0x6000377 RVA=0x717330");
    }

    [Token(Token = "0x6000378")]
    [Address(RVA = "0x711DD0", Offset = "0x7107D0", VA = "0x180711DD0")]
    public CC_LookupFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000378 token=0x6000378 RVA=0x711DD0");
    }

    [Token(Token = "0x6000379")]
    [Address(RVA = "0x717560", Offset = "0x715F60", VA = "0x180717560")]
    static CC_LookupFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000379 token=0x6000379 RVA=0x717560");
    }
}
