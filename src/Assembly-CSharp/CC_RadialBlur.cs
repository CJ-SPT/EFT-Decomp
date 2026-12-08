// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000090")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Radial Blur")]
public class CC_RadialBlur : CC_Base
{
    [Token(Token = "0x4000273")]
    [FieldOffset(Offset = "0x38")]
    [Range(0f, 1f)]
    public float amount;

    [Token(Token = "0x4000274")]
    [FieldOffset(Offset = "0x3C")]
    [Range(2f, 24f)]
    public int samples;

    [Token(Token = "0x4000275")]
    [FieldOffset(Offset = "0x40")]
    public Vector2 center;

    [Token(Token = "0x4000276")]
    [FieldOffset(Offset = "0x48")]
    public int quality;

    [Token(Token = "0x4000277")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _amount;

    [Token(Token = "0x4000278")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _center;

    [Token(Token = "0x4000279")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _samples;

    [Token(Token = "0x600038A")]
    [Address(RVA = "0x718250", Offset = "0x716C50", VA = "0x180718250", Slot = "7")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038A token=0x600038A RVA=0x718250");
    }

    [Token(Token = "0x600038B")]
    [Address(RVA = "0x718650", Offset = "0x717050", VA = "0x180718650")]
    public CC_RadialBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038B token=0x600038B RVA=0x718650");
    }

    [Token(Token = "0x600038C")]
    [Address(RVA = "0x7186C0", Offset = "0x7170C0", VA = "0x1807186C0")]
    static CC_RadialBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600038C token=0x600038C RVA=0x7186C0");
    }
}
