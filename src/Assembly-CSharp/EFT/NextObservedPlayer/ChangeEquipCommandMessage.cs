// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Network;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029C4")]
public sealed class ChangeEquipCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E736")]
    [FieldOffset(Offset = "0x10")]
    public EquipmentSlot SlotType;

    [Token(Token = "0x400E737")]
    [FieldOffset(Offset = "0x18")]
    public MongoID ItemId;

    [Token(Token = "0x400E738")]
    [FieldOffset(Offset = "0x30")]
    [CanBeNull]
    public ItemDescriptor Item;

    [Token(Token = "0x17002781")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010487")]
        [Address(RVA = "0xF0A9D0", Offset = "0xF093D0", VA = "0x180F0A9D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010487 token=0x6010487 RVA=0xF0A9D0"); }
    }

    [Token(Token = "0x6010486")]
    [Address(RVA = "0xF0A990", Offset = "0xF09390", VA = "0x180F0A990")]
    public static ChangeEquipCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010486 token=0x6010486 RVA=0xF0A990");
    }

    [Token(Token = "0x6010488")]
    [Address(RVA = "0xF0A9E0", Offset = "0xF093E0", VA = "0x180F0A9E0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010488 token=0x6010488 RVA=0xF0A9E0");
    }

    [Token(Token = "0x6010489")]
    [Address(RVA = "0xF0AB70", Offset = "0xF09570", VA = "0x180F0AB70", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010489 token=0x6010489 RVA=0xF0AB70");
    }

    [Token(Token = "0x601048A")]
    [Address(RVA = "0xF0AD40", Offset = "0xF09740", VA = "0x180F0AD40", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601048A token=0x601048A RVA=0xF0AD40");
    }

    [Token(Token = "0x601048B")]
    [Address(RVA = "0xF0AE80", Offset = "0xF09880", VA = "0x180F0AE80", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601048B token=0x601048B RVA=0xF0AE80");
    }

    [Token(Token = "0x601048C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ChangeEquipCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601048C token=0x601048C RVA=0x6C2000");
    }
}
