// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200009C")]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Luminosity")]
public class LuminosityEffect : ImageEffectBase
{
    [Token(Token = "0x40002F4")]
    [FieldOffset(Offset = "0x38")]
    public float desaturateAmount;

    [Token(Token = "0x40002F5")]
    [FieldOffset(Offset = "0x40")]
    public Texture textureRamp;

    [Token(Token = "0x40002F6")]
    [FieldOffset(Offset = "0x48")]
    public float rampOffsetR;

    [Token(Token = "0x40002F7")]
    [FieldOffset(Offset = "0x4C")]
    public float rampOffsetG;

    [Token(Token = "0x40002F8")]
    [FieldOffset(Offset = "0x50")]
    public float rampOffsetB;

    [Token(Token = "0x40002F9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _rampTex;

    [Token(Token = "0x40002FA")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _desat;

    [Token(Token = "0x40002FB")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _rampOffset;

    [Token(Token = "0x60003B0")]
    [Address(RVA = "0x71B860", Offset = "0x71A260", VA = "0x18071B860")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B0 token=0x60003B0 RVA=0x71B860");
    }

    [Token(Token = "0x60003B1")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public LuminosityEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B1 token=0x60003B1 RVA=0x6C3700");
    }

    [Token(Token = "0x60003B2")]
    [Address(RVA = "0x71B9E0", Offset = "0x71A3E0", VA = "0x18071B9E0")]
    static LuminosityEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003B2 token=0x60003B2 RVA=0x71B9E0");
    }
}
