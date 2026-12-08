// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029C0")]
public class ArmorDurabilityChangedCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E729")]
    [FieldOffset(Offset = "0x10")]
    public MongoID ArmorItemID;

    [Token(Token = "0x400E72A")]
    [FieldOffset(Offset = "0x28")]
    public float Durability;

    [Token(Token = "0x400E72B")]
    [FieldOffset(Offset = "0x2C")]
    public EArmorPlateCollider ArmorPlateColliderMask;

    [Token(Token = "0x17002777")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601045F")]
        [Address(RVA = "0xF08D10", Offset = "0xF07710", VA = "0x180F08D10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601045F token=0x601045F RVA=0xF08D10"); }
    }

    [Token(Token = "0x601045E")]
    [Address(RVA = "0xF08CD0", Offset = "0xF076D0", VA = "0x180F08CD0")]
    public static ArmorDurabilityChangedCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601045E token=0x601045E RVA=0xF08CD0");
    }

    [Token(Token = "0x6010460")]
    [Address(RVA = "0xF08D20", Offset = "0xF07720", VA = "0x180F08D20", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010460 token=0x6010460 RVA=0xF08D20");
    }

    [Token(Token = "0x6010461")]
    [Address(RVA = "0xF08EE0", Offset = "0xF078E0", VA = "0x180F08EE0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010461 token=0x6010461 RVA=0xF08EE0");
    }

    [Token(Token = "0x6010462")]
    [Address(RVA = "0xF09030", Offset = "0xF07A30", VA = "0x180F09030", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010462 token=0x6010462 RVA=0xF09030");
    }

    [Token(Token = "0x6010463")]
    [Address(RVA = "0xF090F0", Offset = "0xF07AF0", VA = "0x180F090F0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010463 token=0x6010463 RVA=0xF090F0");
    }

    [Token(Token = "0x6010464")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ArmorDurabilityChangedCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010464 token=0x6010464 RVA=0x6C2000");
    }
}
