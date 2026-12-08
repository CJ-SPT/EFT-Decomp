// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x200099E")]
public abstract class AbstractAverage<TValue>
{
    [Token(Token = "0x4003840")]
    [FieldOffset(Offset = "0x0")]
    protected readonly TValue[] _values;

    [Token(Token = "0x4003841")]
    [FieldOffset(Offset = "0x0")]
    protected readonly int _valuesCount;

    [Token(Token = "0x4003842")]
    [FieldOffset(Offset = "0x0")]
    private TValue _sum;

    [Token(Token = "0x4003843")]
    [FieldOffset(Offset = "0x0")]
    private TValue _average;

    [Token(Token = "0x4003844")]
    [FieldOffset(Offset = "0x0")]
    protected int _head;

    [Token(Token = "0x4003845")]
    [FieldOffset(Offset = "0x0")]
    protected bool _wasOverflow;

    [Token(Token = "0x17000B02")]
    public TValue Average
    {
        [Token(Token = "0x6004539")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004539 token=0x6004539 RVA=unavailable"); }
    }

    [Token(Token = "0x6004538")]
    protected AbstractAverage(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004538 token=0x6004538 RVA=unavailable");
    }

    [Token(Token = "0x600453A")]
    public virtual void AddValue(TValue val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600453A token=0x600453A RVA=unavailable");
    }

    [Token(Token = "0x600453B")]
    protected abstract TValue Difference(TValue minuend, TValue subtrahend);

    [Token(Token = "0x600453C")]
    protected abstract TValue Summation(TValue summandL, TValue summandR);

    [Token(Token = "0x600453D")]
    protected abstract TValue Division(TValue dividend, int divisor);
}
