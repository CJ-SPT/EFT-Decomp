// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000B73")]
public class Val
{
    [Token(Token = "0x2000B74")]
    public enum Source
    {
        [Token(Token = "0x40044B6")]
        MouseXVel,

        [Token(Token = "0x40044B7")]
        MouseXAcc,

        [Token(Token = "0x40044B8")]
        MouseYVel,

        [Token(Token = "0x40044B9")]
        MouseYAcc,

        [Token(Token = "0x40044BA")]
        MoveXVel,

        [Token(Token = "0x40044BB")]
        MoveYVel,

        [Token(Token = "0x40044BC")]
        MoveZVel,

        [Token(Token = "0x40044BD")]
        MoveXAcc,

        [Token(Token = "0x40044BE")]
        MoveYAcc,

        [Token(Token = "0x40044BF")]
        MoveZAcc,
    }

    [Token(Token = "0x40044B1")]
    [FieldOffset(Offset = "0x10")]
    public Source From;

    [Token(Token = "0x40044B2")]
    [FieldOffset(Offset = "0x14")]
    public Target To;

    [Token(Token = "0x40044B3")]
    [FieldOffset(Offset = "0x18")]
    public ComponentType Component;

    [Token(Token = "0x40044B4")]
    [FieldOffset(Offset = "0x1C")]
    public float Intensity;

    [Token(Token = "0x6005149")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Val()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005149 token=0x6005149 RVA=0x6C2000");
    }
}
