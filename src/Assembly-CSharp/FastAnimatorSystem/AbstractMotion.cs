// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013E5")]
public abstract class AbstractMotion
{
    [Token(Token = "0x4007925")]
    [FieldOffset(Offset = "0x10")]
    public readonly float Duration;

    [Token(Token = "0x4007926")]
    [FieldOffset(Offset = "0x18")]
    public readonly string Name;

    [Token(Token = "0x170012F3")]
    public abstract bool IsLooped
    {
        [Token(Token = "0x60080F8")]
        get;
    }

    [Token(Token = "0x60080F7")]
    [Address(RVA = "0xA66990", Offset = "0xA65390", VA = "0x180A66990")]
    protected AbstractMotion(float duration, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080F7 token=0x60080F7 RVA=0xA66990");
    }

    [Token(Token = "0x60080F9")]
    [Address(RVA = "0x2331390", Offset = "0x232FD90", VA = "0x182331390", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080F9 token=0x60080F9 RVA=0x2331390");
    }
}
