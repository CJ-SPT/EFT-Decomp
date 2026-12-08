// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000078")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Contrast Vignette")]
public class CC_ContrastVignette : CC_Base
{
    [Token(Token = "0x40001B5")]
    [FieldOffset(Offset = "0x38")]
    public Vector2 center;

    [Token(Token = "0x40001B6")]
    [FieldOffset(Offset = "0x40")]
    [Range(-100f, 100f)]
    public float sharpness;

    [Token(Token = "0x40001B7")]
    [FieldOffset(Offset = "0x44")]
    [Range(0f, 100f)]
    public float darkness;

    [Token(Token = "0x40001B8")]
    [FieldOffset(Offset = "0x48")]
    [Range(0f, 200f)]
    public float contrast;

    [Token(Token = "0x40001B9")]
    [FieldOffset(Offset = "0x4C")]
    [Range(0f, 1f)]
    public float redCoeff;

    [Token(Token = "0x40001BA")]
    [FieldOffset(Offset = "0x50")]
    [Range(0f, 1f)]
    public float greenCoeff;

    [Token(Token = "0x40001BB")]
    [FieldOffset(Offset = "0x54")]
    [Range(0f, 1f)]
    public float blueCoeff;

    [Token(Token = "0x40001BC")]
    [FieldOffset(Offset = "0x58")]
    [Range(0f, 200f)]
    public float edge;

    [Token(Token = "0x40001BD")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _data;

    [Token(Token = "0x40001BE")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _coeffs;

    [Token(Token = "0x40001BF")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _center;

    [Token(Token = "0x6000336")]
    [Address(RVA = "0x712E10", Offset = "0x711810", VA = "0x180712E10", Slot = "7")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000336 token=0x6000336 RVA=0x712E10");
    }

    [Token(Token = "0x6000337")]
    [Address(RVA = "0x713180", Offset = "0x711B80", VA = "0x180713180")]
    public CC_ContrastVignette()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000337 token=0x6000337 RVA=0x713180");
    }

    [Token(Token = "0x6000338")]
    [Address(RVA = "0x713200", Offset = "0x711C00", VA = "0x180713200")]
    static CC_ContrastVignette()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000338 token=0x6000338 RVA=0x713200");
    }
}
