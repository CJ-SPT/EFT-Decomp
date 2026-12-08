// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GameRandoms;

[Token(Token = "0x2003632")]
public class PrecalculatedRandom<T>
{
    [Token(Token = "0x4011557")]
    [FieldOffset(Offset = "0x0")]
    private int _nextValueId;

    [Token(Token = "0x4011558")]
    [FieldOffset(Offset = "0x0")]
    protected readonly int _valuesCount;

    [Token(Token = "0x4011559")]
    [FieldOffset(Offset = "0x0")]
    protected readonly T[] _randomValues;

    [Token(Token = "0x1700366E")]
    public int ValuesCount
    {
        [Token(Token = "0x6014C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C60 token=0x6014C60 RVA=unavailable"); }
    }

    [Token(Token = "0x1700366F")]
    public int NextValueId
    {
        [Token(Token = "0x6014C61")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C61 token=0x6014C61 RVA=unavailable"); }
    }

    [Token(Token = "0x6014C5F")]
    public PrecalculatedRandom(int randomsCount, int nextValueID = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C5F token=0x6014C5F RVA=unavailable");
    }

    [Token(Token = "0x6014C62")]
    public T GetRandom(int randomIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C62 token=0x6014C62 RVA=unavailable");
    }

    [Token(Token = "0x6014C63")]
    public T Next()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C63 token=0x6014C63 RVA=unavailable");
    }
}
