// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x200099D")]
public abstract class AbstractMinMaxAverage<TValue> : AbstractAverage<TValue>
{
    [Token(Token = "0x400383E")]
    [FieldOffset(Offset = "0x0")]
    private int _maxId;

    [Token(Token = "0x400383F")]
    [FieldOffset(Offset = "0x0")]
    private int _minId;

    [Token(Token = "0x17000B00")]
    public TValue Min
    {
        [Token(Token = "0x6004532")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004532 token=0x6004532 RVA=unavailable"); }
    }

    [Token(Token = "0x17000B01")]
    public TValue Max
    {
        [Token(Token = "0x6004533")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004533 token=0x6004533 RVA=unavailable"); }
    }

    [Token(Token = "0x6004534")]
    protected AbstractMinMaxAverage(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004534 token=0x6004534 RVA=unavailable");
    }

    [Token(Token = "0x6004535")]
    public override void AddValue(TValue val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004535 token=0x6004535 RVA=unavailable");
    }

    [Token(Token = "0x6004536")]
    public abstract bool IsGreaterOrEqual(TValue rhs, TValue lhs);

    [Token(Token = "0x6004537")]
    public abstract bool IsLessOrEqual(TValue rhs, TValue lhs);
}
