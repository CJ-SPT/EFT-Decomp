// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000082")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Gradient Ramp")]
public class CC_GradientRamp : CC_Base
{
    [Token(Token = "0x40001FF")]
    [FieldOffset(Offset = "0x38")]
    public Texture rampTexture;

    [Token(Token = "0x4000200")]
    [FieldOffset(Offset = "0x40")]
    [Range(0f, 1f)]
    public float amount;

    [Token(Token = "0x4000201")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _rampTex;

    [Token(Token = "0x4000202")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _amount;

    [Token(Token = "0x6000354")]
    [Address(RVA = "0x715290", Offset = "0x713C90", VA = "0x180715290", Slot = "7")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000354 token=0x6000354 RVA=0x715290");
    }

    [Token(Token = "0x6000355")]
    [Address(RVA = "0x711DD0", Offset = "0x7107D0", VA = "0x180711DD0")]
    public CC_GradientRamp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000355 token=0x6000355 RVA=0x711DD0");
    }

    [Token(Token = "0x6000356")]
    [Address(RVA = "0x715490", Offset = "0x713E90", VA = "0x180715490")]
    static CC_GradientRamp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000356 token=0x6000356 RVA=0x715490");
    }
}
