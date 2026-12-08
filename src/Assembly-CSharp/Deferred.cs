// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x20009DA")]
public class Deferred<T> : Compute<T>
{
    [Token(Token = "0x40038F8")]
    [FieldOffset(Offset = "0x0")]
    private bool _isDirty;

    [Token(Token = "0x40038F9")]
    [FieldOffset(Offset = "0x0")]
    private T _value;

    [Token(Token = "0x17000B1D")]
    public override T Value
    {
        [Token(Token = "0x6004698")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004698 token=0x6004698 RVA=unavailable"); }
    }

    [Token(Token = "0x17000B1E")]
    public bool IsDirty
    {
        [Token(Token = "0x6004699")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004699 token=0x6004699 RVA=unavailable"); }
    }

    [Token(Token = "0x6004697")]
    public Deferred(Func<T> updateFunc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004697 token=0x6004697 RVA=unavailable");
    }

    [Token(Token = "0x600469A")]
    public override void SetDirty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600469A token=0x600469A RVA=unavailable");
    }

    [Token(Token = "0x600469B")]
    public static implicit operator T(Deferred<T> deferred)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600469B token=0x600469B RVA=unavailable");
    }
}
