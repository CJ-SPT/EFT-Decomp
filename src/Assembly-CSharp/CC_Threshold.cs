// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000093")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Threshold")]
public class CC_Threshold : CC_Base
{
    [Token(Token = "0x400029C")]
    [FieldOffset(Offset = "0x38")]
    [Range(1f, 255f)]
    public float threshold;

    [Token(Token = "0x400029D")]
    [FieldOffset(Offset = "0x3C")]
    [Range(0f, 128f)]
    public float noiseRange;

    [Token(Token = "0x400029E")]
    [FieldOffset(Offset = "0x40")]
    public bool useNoise;

    [Token(Token = "0x400029F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _threshold;

    [Token(Token = "0x40002A0")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _range;

    [Token(Token = "0x6000397")]
    [Address(RVA = "0x719C50", Offset = "0x718650", VA = "0x180719C50", Slot = "7")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000397 token=0x6000397 RVA=0x719C50");
    }

    [Token(Token = "0x6000398")]
    [Address(RVA = "0x719D70", Offset = "0x718770", VA = "0x180719D70")]
    public CC_Threshold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000398 token=0x6000398 RVA=0x719D70");
    }

    [Token(Token = "0x6000399")]
    [Address(RVA = "0x719DD0", Offset = "0x7187D0", VA = "0x180719DD0")]
    static CC_Threshold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000399 token=0x6000399 RVA=0x719DD0");
    }
}
