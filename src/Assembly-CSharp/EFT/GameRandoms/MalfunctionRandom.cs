// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Mirror;

namespace EFT.GameRandoms;

[Token(Token = "0x200362E")]
public class MalfunctionRandom
{
    [Token(Token = "0x401154C")]
    [FieldOffset(Offset = "0x10")]
    private int _seed;

    [Token(Token = "0x401154D")]
    [FieldOffset(Offset = "0x14")]
    private int _nextSeed;

    [Token(Token = "0x6014C50")]
    [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
    public MalfunctionRandom(int seed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C50 token=0x6014C50 RVA=0x6C2010");
    }

    [Token(Token = "0x6014C51")]
    [Address(RVA = "0x1402E50", Offset = "0x1401850", VA = "0x181402E50")]
    public float GetRandomFloat()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C51 token=0x6014C51 RVA=0x1402E50");
    }

    [Token(Token = "0x6014C52")]
    [Address(RVA = "0x1402EF0", Offset = "0x14018F0", VA = "0x181402EF0")]
    public float GetNextRandom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C52 token=0x6014C52 RVA=0x1402EF0");
    }

    [Token(Token = "0x6014C53")]
    [Address(RVA = "0xF39E40", Offset = "0xF38840", VA = "0x180F39E40")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C53 token=0x6014C53 RVA=0xF39E40");
    }

    [Token(Token = "0x6014C54")]
    [Address(RVA = "0xF39F20", Offset = "0xF38920", VA = "0x180F39F20")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C54 token=0x6014C54 RVA=0xF39F20");
    }
}
