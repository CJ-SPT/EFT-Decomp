// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000079")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Convolution Matrix 3x3")]
public class CC_Convolution3x3 : CC_Base
{
    [Token(Token = "0x40001C0")]
    [FieldOffset(Offset = "0x38")]
    public Vector3 kernelTop;

    [Token(Token = "0x40001C1")]
    [FieldOffset(Offset = "0x44")]
    public Vector3 kernelMiddle;

    [Token(Token = "0x40001C2")]
    [FieldOffset(Offset = "0x50")]
    public Vector3 kernelBottom;

    [Token(Token = "0x40001C3")]
    [FieldOffset(Offset = "0x5C")]
    public float divisor;

    [Token(Token = "0x40001C4")]
    [FieldOffset(Offset = "0x60")]
    [Range(0f, 1f)]
    public float amount;

    [Token(Token = "0x40001C5")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _px;

    [Token(Token = "0x40001C6")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _py;

    [Token(Token = "0x40001C7")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _amount;

    [Token(Token = "0x40001C8")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _kernelT;

    [Token(Token = "0x40001C9")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _kernelM;

    [Token(Token = "0x40001CA")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _kernelB;

    [Token(Token = "0x6000339")]
    [Address(RVA = "0x7132C0", Offset = "0x711CC0", VA = "0x1807132C0", Slot = "7")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000339 token=0x6000339 RVA=0x7132C0");
    }

    [Token(Token = "0x600033A")]
    [Address(RVA = "0x713630", Offset = "0x712030", VA = "0x180713630")]
    public CC_Convolution3x3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033A token=0x600033A RVA=0x713630");
    }

    [Token(Token = "0x600033B")]
    [Address(RVA = "0x713750", Offset = "0x712150", VA = "0x180713750")]
    static CC_Convolution3x3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033B token=0x600033B RVA=0x713750");
    }
}
