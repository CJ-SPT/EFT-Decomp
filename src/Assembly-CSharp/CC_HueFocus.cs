// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000085")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Hue Focus")]
public class CC_HueFocus : CC_Base
{
    [Token(Token = "0x400020F")]
    [FieldOffset(Offset = "0x38")]
    [Range(0f, 360f)]
    public float hue;

    [Token(Token = "0x4000210")]
    [FieldOffset(Offset = "0x3C")]
    [Range(1f, 180f)]
    public float range;

    [Token(Token = "0x4000211")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 1f)]
    public float boost;

    [Token(Token = "0x4000212")]
    [FieldOffset(Offset = "0x44")]
    [Range(0f, 1f)]
    public float amount;

    [Token(Token = "0x4000213")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _range;

    [Token(Token = "0x4000214")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _params;

    [Token(Token = "0x600035E")]
    [Address(RVA = "0x715AD0", Offset = "0x7144D0", VA = "0x180715AD0", Slot = "7")]
    [ImageEffectTransformsToLDR]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600035E token=0x600035E RVA=0x715AD0");
    }

    [Token(Token = "0x600035F")]
    [Address(RVA = "0x715E10", Offset = "0x714810", VA = "0x180715E10")]
    public CC_HueFocus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600035F token=0x600035F RVA=0x715E10");
    }

    [Token(Token = "0x6000360")]
    [Address(RVA = "0x715E70", Offset = "0x714870", VA = "0x180715E70")]
    static CC_HueFocus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000360 token=0x6000360 RVA=0x715E70");
    }
}
