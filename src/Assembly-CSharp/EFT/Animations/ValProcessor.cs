// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Animations;

[Token(Token = "0x20029A4")]
public sealed class ValProcessor
{
    [Token(Token = "0x400E64C")]
    [FieldOffset(Offset = "0x10")]
    private readonly Val _val;

    [Token(Token = "0x400E64D")]
    [FieldOffset(Offset = "0x18")]
    public float Intensity;

    [Token(Token = "0x400E64E")]
    [FieldOffset(Offset = "0x20")]
    private Spring _target;

    [Token(Token = "0x400E64F")]
    [FieldOffset(Offset = "0x28")]
    private int _component;

    [Token(Token = "0x400E650")]
    [FieldOffset(Offset = "0x2C")]
    private bool _isHeadBobbing;

    [Token(Token = "0x17002755")]
    private float HeadBobbing
    {
        [Token(Token = "0x6010381")]
        [Address(RVA = "0xF02310", Offset = "0xF00D10", VA = "0x180F02310")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010381 token=0x6010381 RVA=0xF02310"); }
    }

    [Token(Token = "0x6010382")]
    [Address(RVA = "0xF023D0", Offset = "0xF00DD0", VA = "0x180F023D0")]
    public ValProcessor(Val val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010382 token=0x6010382 RVA=0xF023D0");
    }

    [Token(Token = "0x6010383")]
    [Address(RVA = "0xF02430", Offset = "0xF00E30", VA = "0x180F02430")]
    public void Initialize(Spring rootRotation, Spring handsPosition, Spring handsRotation, bool isHeadBobbing = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010383 token=0x6010383 RVA=0xF02430");
    }

    [Token(Token = "0x6010384")]
    [Address(RVA = "0xF025A0", Offset = "0xF00FA0", VA = "0x180F025A0")]
    public void ProcessZero()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010384 token=0x6010384 RVA=0xF025A0");
    }

    [Token(Token = "0x6010385")]
    [Address(RVA = "0xF025C0", Offset = "0xF00FC0", VA = "0x180F025C0")]
    public void Process(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010385 token=0x6010385 RVA=0xF025C0");
    }

    [Token(Token = "0x6010386")]
    [Address(RVA = "0xF02680", Offset = "0xF01080", VA = "0x180F02680")]
    public void ProcessRaw(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010386 token=0x6010386 RVA=0xF02680");
    }
}
