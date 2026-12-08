// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029C9")]
public class DoorBreachInteractionMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E748")]
    [FieldOffset(Offset = "0x10")]
    public string InteractionDoor;

    [Token(Token = "0x400E749")]
    [FieldOffset(Offset = "0x18")]
    public bool InteractionDoorResult;

    [Token(Token = "0x17002785")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60104A7")]
        [Address(RVA = "0xF0C5E0", Offset = "0xF0AFE0", VA = "0x180F0C5E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104A7 token=0x60104A7 RVA=0xF0C5E0"); }
    }

    [Token(Token = "0x60104A8")]
    [Address(RVA = "0xF0C5F0", Offset = "0xF0AFF0", VA = "0x180F0C5F0")]
    public static DoorBreachInteractionMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104A8 token=0x60104A8 RVA=0xF0C5F0");
    }

    [Token(Token = "0x60104A9")]
    [Address(RVA = "0xF0C630", Offset = "0xF0B030", VA = "0x180F0C630", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104A9 token=0x60104A9 RVA=0xF0C630");
    }

    [Token(Token = "0x60104AA")]
    [Address(RVA = "0xF0C6C0", Offset = "0xF0B0C0", VA = "0x180F0C6C0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104AA token=0x60104AA RVA=0xF0C6C0");
    }

    [Token(Token = "0x60104AB")]
    [Address(RVA = "0xF0C770", Offset = "0xF0B170", VA = "0x180F0C770", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104AB token=0x60104AB RVA=0xF0C770");
    }

    [Token(Token = "0x60104AC")]
    [Address(RVA = "0xF0C820", Offset = "0xF0B220", VA = "0x180F0C820", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104AC token=0x60104AC RVA=0xF0C820");
    }

    [Token(Token = "0x60104AD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DoorBreachInteractionMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104AD token=0x60104AD RVA=0x6C2000");
    }
}
