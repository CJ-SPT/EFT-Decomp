// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Serializable]
[Token(Token = "0x2002D45")]
public sealed class BackendIdGenerator
{
    [Token(Token = "0x400F448")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<MongoID> _idCache;

    [Token(Token = "0x400F449")]
    [FieldOffset(Offset = "0x18")]
    private int _idIndex;

    [Token(Token = "0x400F44A")]
    [FieldOffset(Offset = "0x20")]
    private readonly Profile _profile;

    [Token(Token = "0x17002B04")]
    public MongoID NextId
    {
        [Token(Token = "0x601181C")]
        [Address(RVA = "0x105C970", Offset = "0x105B370", VA = "0x18105C970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601181C token=0x601181C RVA=0x105C970"); }
    }

    [Token(Token = "0x601181D")]
    [Address(RVA = "0x105CAA0", Offset = "0x105B4A0", VA = "0x18105CAA0")]
    public BackendIdGenerator(Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601181D token=0x601181D RVA=0x105CAA0");
    }

    [Token(Token = "0x601181E")]
    [Address(RVA = "0x105CBC0", Offset = "0x105B5C0", VA = "0x18105CBC0")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601181E token=0x601181E RVA=0x105CBC0");
    }
}
