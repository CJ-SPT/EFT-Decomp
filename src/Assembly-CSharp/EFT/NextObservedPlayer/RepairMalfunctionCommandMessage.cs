// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A21")]
public sealed class RepairMalfunctionCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E899")]
    [FieldOffset(Offset = "0x10")]
    public Weapon.EMalfunctionState MalfunctionState;

    [Token(Token = "0x400E89A")]
    [FieldOffset(Offset = "0x18")]
    public MongoID? AmmoToFire;

    [Token(Token = "0x400E89B")]
    [FieldOffset(Offset = "0x38")]
    public MongoID? MalfunctionedAmmo;

    [Token(Token = "0x400E89C")]
    [FieldOffset(Offset = "0x58")]
    public MongoID? AmmoToLoadAfterRepair;

    [Token(Token = "0x400E89D")]
    [FieldOffset(Offset = "0x78")]
    public int AmmoInMag;

    [Token(Token = "0x170027DD")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60106F1")]
        [Address(RVA = "0xF37650", Offset = "0xF36050", VA = "0x180F37650", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106F1 token=0x60106F1 RVA=0xF37650"); }
    }

    [Token(Token = "0x60106F2")]
    [Address(RVA = "0xF37660", Offset = "0xF36060", VA = "0x180F37660")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106F2 token=0x60106F2 RVA=0xF37660");
    }

    [Token(Token = "0x60106F3")]
    [Address(RVA = "0xF376A0", Offset = "0xF360A0", VA = "0x180F376A0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106F3 token=0x60106F3 RVA=0xF376A0");
    }

    [Token(Token = "0x60106F4")]
    [Address(RVA = "0xF377A0", Offset = "0xF361A0", VA = "0x180F377A0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106F4 token=0x60106F4 RVA=0xF377A0");
    }

    [Token(Token = "0x60106F5")]
    [Address(RVA = "0xF379A0", Offset = "0xF363A0", VA = "0x180F379A0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106F5 token=0x60106F5 RVA=0xF379A0");
    }

    [Token(Token = "0x60106F6")]
    [Address(RVA = "0xF37B30", Offset = "0xF36530", VA = "0x180F37B30", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106F6 token=0x60106F6 RVA=0xF37B30");
    }

    [Token(Token = "0x60106F7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RepairMalfunctionCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106F7 token=0x60106F7 RVA=0x6C2000");
    }
}
