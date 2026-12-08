// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200009B")]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Lighten")]
[Obfuscation(Exclude = true)]
public class LightenEffect : ImageEffectBase
{
    [Token(Token = "0x40002EC")]
    [FieldOffset(Offset = "0x38")]
    public float desaturateAmount;

    [Token(Token = "0x40002ED")]
    [FieldOffset(Offset = "0x40")]
    public Texture textureRamp;

    [Token(Token = "0x40002EE")]
    [FieldOffset(Offset = "0x48")]
    public float rampOffsetR;

    [Token(Token = "0x40002EF")]
    [FieldOffset(Offset = "0x4C")]
    public float rampOffsetG;

    [Token(Token = "0x40002F0")]
    [FieldOffset(Offset = "0x50")]
    public float rampOffsetB;

    [Token(Token = "0x40002F1")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _rampTex;

    [Token(Token = "0x40002F2")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _desat;

    [Token(Token = "0x40002F3")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _rampOffset;

    [Token(Token = "0x60003AD")]
    [Address(RVA = "0x71B620", Offset = "0x71A020", VA = "0x18071B620")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003AD token=0x60003AD RVA=0x71B620");
    }

    [Token(Token = "0x60003AE")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public LightenEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003AE token=0x60003AE RVA=0x6C3700");
    }

    [Token(Token = "0x60003AF")]
    [Address(RVA = "0x71B7A0", Offset = "0x71A1A0", VA = "0x18071B7A0")]
    static LightenEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003AF token=0x60003AF RVA=0x71B7A0");
    }
}
