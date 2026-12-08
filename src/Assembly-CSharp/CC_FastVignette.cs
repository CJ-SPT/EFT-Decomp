// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200007C")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Fast Vignette")]
public class CC_FastVignette : CC_Base
{
    [Token(Token = "0x40001D9")]
    [FieldOffset(Offset = "0x38")]
    public Vector2 center;

    [Token(Token = "0x40001DA")]
    [FieldOffset(Offset = "0x40")]
    [Range(-100f, 100f)]
    public float sharpness;

    [Token(Token = "0x40001DB")]
    [FieldOffset(Offset = "0x44")]
    [Range(0f, 100f)]
    public float darkness;

    [Token(Token = "0x40001DC")]
    [FieldOffset(Offset = "0x48")]
    public bool desaturate;

    [Token(Token = "0x40001DD")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _data;

    [Token(Token = "0x6000343")]
    [Address(RVA = "0x714490", Offset = "0x712E90", VA = "0x180714490", Slot = "7")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000343 token=0x6000343 RVA=0x714490");
    }

    [Token(Token = "0x6000344")]
    [Address(RVA = "0x714720", Offset = "0x713120", VA = "0x180714720")]
    public CC_FastVignette()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000344 token=0x6000344 RVA=0x714720");
    }

    [Token(Token = "0x6000345")]
    [Address(RVA = "0x714780", Offset = "0x713180", VA = "0x180714780")]
    static CC_FastVignette()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000345 token=0x6000345 RVA=0x714780");
    }
}
