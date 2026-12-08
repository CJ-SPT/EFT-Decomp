// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029CA")]
public class DoorUnlockInteractionMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E74A")]
    [FieldOffset(Offset = "0x10")]
    public string InteractionDoor;

    [Token(Token = "0x400E74B")]
    [FieldOffset(Offset = "0x18")]
    public string InteractionDoorKey;

    [Token(Token = "0x400E74C")]
    [FieldOffset(Offset = "0x20")]
    public bool InteractionDoorResult;

    [Token(Token = "0x17002786")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60104AE")]
        [Address(RVA = "0xF0C880", Offset = "0xF0B280", VA = "0x180F0C880", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104AE token=0x60104AE RVA=0xF0C880"); }
    }

    [Token(Token = "0x60104AF")]
    [Address(RVA = "0xF0C890", Offset = "0xF0B290", VA = "0x180F0C890")]
    public static DoorUnlockInteractionMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104AF token=0x60104AF RVA=0xF0C890");
    }

    [Token(Token = "0x60104B0")]
    [Address(RVA = "0xF0C8D0", Offset = "0xF0B2D0", VA = "0x180F0C8D0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104B0 token=0x60104B0 RVA=0xF0C8D0");
    }

    [Token(Token = "0x60104B1")]
    [Address(RVA = "0xF0C970", Offset = "0xF0B370", VA = "0x180F0C970", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104B1 token=0x60104B1 RVA=0xF0C970");
    }

    [Token(Token = "0x60104B2")]
    [Address(RVA = "0xF0CAA0", Offset = "0xF0B4A0", VA = "0x180F0CAA0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104B2 token=0x60104B2 RVA=0xF0CAA0");
    }

    [Token(Token = "0x60104B3")]
    [Address(RVA = "0x8655E0", Offset = "0x863FE0", VA = "0x1808655E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104B3 token=0x60104B3 RVA=0x8655E0");
    }

    [Token(Token = "0x60104B4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DoorUnlockInteractionMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104B4 token=0x60104B4 RVA=0x6C2000");
    }
}
