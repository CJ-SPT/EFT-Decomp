// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A1F")]
public class ReloadInternalMagazineCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E88F")]
    [FieldOffset(Offset = "0x10")]
    public int AmmoInChamber;

    [Token(Token = "0x400E890")]
    [FieldOffset(Offset = "0x14")]
    public int ShellsInWeapon;

    [Token(Token = "0x400E891")]
    [FieldOffset(Offset = "0x18")]
    public int WeaponLevel;

    [Token(Token = "0x400E892")]
    [FieldOffset(Offset = "0x1C")]
    public bool InInventory;

    [Token(Token = "0x400E893")]
    [FieldOffset(Offset = "0x20")]
    public Weapon.EMalfunctionState MalfunctionState;

    [Token(Token = "0x400E894")]
    [FieldOffset(Offset = "0x24")]
    public int AmmoInStack;

    [Token(Token = "0x170027DB")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60106E3")]
        [Address(RVA = "0xF366E0", Offset = "0xF350E0", VA = "0x180F366E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106E3 token=0x60106E3 RVA=0xF366E0"); }
    }

    [Token(Token = "0x60106E4")]
    [Address(RVA = "0xF366F0", Offset = "0xF350F0", VA = "0x180F366F0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106E4 token=0x60106E4 RVA=0xF366F0");
    }

    [Token(Token = "0x60106E5")]
    [Address(RVA = "0xF36730", Offset = "0xF35130", VA = "0x180F36730", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106E5 token=0x60106E5 RVA=0xF36730");
    }

    [Token(Token = "0x60106E6")]
    [Address(RVA = "0xF36920", Offset = "0xF35320", VA = "0x180F36920", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106E6 token=0x60106E6 RVA=0xF36920");
    }

    [Token(Token = "0x60106E7")]
    [Address(RVA = "0xF36A90", Offset = "0xF35490", VA = "0x180F36A90", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106E7 token=0x60106E7 RVA=0xF36A90");
    }

    [Token(Token = "0x60106E8")]
    [Address(RVA = "0xF36B10", Offset = "0xF35510", VA = "0x180F36B10", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106E8 token=0x60106E8 RVA=0xF36B10");
    }

    [Token(Token = "0x60106E9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ReloadInternalMagazineCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106E9 token=0x60106E9 RVA=0x6C2000");
    }
}
