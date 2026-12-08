// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200007D")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Frost")]
public class CC_Frost : CC_Base
{
    [Token(Token = "0x40001DE")]
    [FieldOffset(Offset = "0x38")]
    [Range(0f, 16f)]
    public float scale;

    [Token(Token = "0x40001DF")]
    [FieldOffset(Offset = "0x3C")]
    [Range(-100f, 100f)]
    public float sharpness;

    [Token(Token = "0x40001E0")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 100f)]
    public float darkness;

    [Token(Token = "0x40001E1")]
    [FieldOffset(Offset = "0x44")]
    public bool enableVignette;

    [Token(Token = "0x40001E2")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _scale;

    [Token(Token = "0x40001E3")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _sharpness;

    [Token(Token = "0x40001E4")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _darkness;

    [Token(Token = "0x6000346")]
    [Address(RVA = "0x7147E0", Offset = "0x7131E0", VA = "0x1807147E0", Slot = "7")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000346 token=0x6000346 RVA=0x7147E0");
    }

    [Token(Token = "0x6000347")]
    [Address(RVA = "0x714980", Offset = "0x713380", VA = "0x180714980")]
    public CC_Frost()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000347 token=0x6000347 RVA=0x714980");
    }

    [Token(Token = "0x6000348")]
    [Address(RVA = "0x7149E0", Offset = "0x7133E0", VA = "0x1807149E0")]
    static CC_Frost()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000348 token=0x6000348 RVA=0x7149E0");
    }
}
