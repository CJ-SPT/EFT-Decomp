// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000074")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Brightness, Contrast, Gamma")]
public class CC_BrightnessContrastGamma : CC_Base
{
    [Token(Token = "0x400018F")]
    [FieldOffset(Offset = "0x38")]
    [Range(-100f, 100f)]
    public float brightness;

    [Token(Token = "0x4000190")]
    [FieldOffset(Offset = "0x3C")]
    [Range(-100f, 100f)]
    public float contrast;

    [Token(Token = "0x4000191")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 1f)]
    public float redCoeff;

    [Token(Token = "0x4000192")]
    [FieldOffset(Offset = "0x44")]
    [Range(0f, 1f)]
    public float greenCoeff;

    [Token(Token = "0x4000193")]
    [FieldOffset(Offset = "0x48")]
    [Range(0f, 1f)]
    public float blueCoeff;

    [Token(Token = "0x4000194")]
    [FieldOffset(Offset = "0x4C")]
    [Range(0.1f, 9.9f)]
    public float gamma;

    [Token(Token = "0x4000195")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _bcg;

    [Token(Token = "0x4000196")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _coeffs;

    [Token(Token = "0x6000329")]
    [Address(RVA = "0x711EB0", Offset = "0x7108B0", VA = "0x180711EB0", Slot = "7")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000329 token=0x6000329 RVA=0x711EB0");
    }

    [Token(Token = "0x600032A")]
    [Address(RVA = "0x712090", Offset = "0x710A90", VA = "0x180712090", Slot = "8")]
    protected virtual void OnRenderImageImpl(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032A token=0x600032A RVA=0x712090");
    }

    [Token(Token = "0x600032B")]
    [Address(RVA = "0x712290", Offset = "0x710C90", VA = "0x180712290")]
    public CC_BrightnessContrastGamma()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032B token=0x600032B RVA=0x712290");
    }

    [Token(Token = "0x600032C")]
    [Address(RVA = "0x7122F0", Offset = "0x710CF0", VA = "0x1807122F0")]
    static CC_BrightnessContrastGamma()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032C token=0x600032C RVA=0x7122F0");
    }
}
