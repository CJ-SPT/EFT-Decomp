// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029CE")]
public class FlareShotFirearmCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E77A")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 ShotPosition;

    [Token(Token = "0x400E77B")]
    [FieldOffset(Offset = "0x1C")]
    public Vector3 ShotDirection;

    [Token(Token = "0x400E77C")]
    [FieldOffset(Offset = "0x28")]
    public MongoID AmmoTemplate;

    [Token(Token = "0x17002789")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60104C5")]
        [Address(RVA = "0xF0E970", Offset = "0xF0D370", VA = "0x180F0E970", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104C5 token=0x60104C5 RVA=0xF0E970"); }
    }

    [Token(Token = "0x60104C6")]
    [Address(RVA = "0xF0E980", Offset = "0xF0D380", VA = "0x180F0E980")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104C6 token=0x60104C6 RVA=0xF0E980");
    }

    [Token(Token = "0x60104C7")]
    [Address(RVA = "0xF0E9C0", Offset = "0xF0D3C0", VA = "0x180F0E9C0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104C7 token=0x60104C7 RVA=0xF0E9C0");
    }

    [Token(Token = "0x60104C8")]
    [Address(RVA = "0xF0EBC0", Offset = "0xF0D5C0", VA = "0x180F0EBC0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104C8 token=0x60104C8 RVA=0xF0EBC0");
    }

    [Token(Token = "0x60104C9")]
    [Address(RVA = "0xF0ED30", Offset = "0xF0D730", VA = "0x180F0ED30", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104C9 token=0x60104C9 RVA=0xF0ED30");
    }

    [Token(Token = "0x60104CA")]
    [Address(RVA = "0xF0EE10", Offset = "0xF0D810", VA = "0x180F0EE10", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104CA token=0x60104CA RVA=0xF0EE10");
    }

    [Token(Token = "0x60104CB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FlareShotFirearmCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104CB token=0x60104CB RVA=0x6C2000");
    }
}
