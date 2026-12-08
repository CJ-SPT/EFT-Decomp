// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A0F")]
public class ExamineWeaponCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E834")]
    [FieldOffset(Offset = "0x10")]
    public bool CheckAmmo;

    [Token(Token = "0x400E835")]
    [FieldOffset(Offset = "0x11")]
    public bool CheckChamber;

    [Token(Token = "0x400E836")]
    [FieldOffset(Offset = "0x12")]
    public bool Look;

    [Token(Token = "0x400E837")]
    [FieldOffset(Offset = "0x14")]
    public Weapon.EMalfunctionState MalfunctionState;

    [Token(Token = "0x400E838")]
    [FieldOffset(Offset = "0x18")]
    public bool CheckFireMode;

    [Token(Token = "0x400E839")]
    [FieldOffset(Offset = "0x19")]
    public bool InInventory;

    [Token(Token = "0x400E83A")]
    [FieldOffset(Offset = "0x1C")]
    public int AmmoInMag;

    [Token(Token = "0x170027CB")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010673")]
        [Address(RVA = "0xF196C0", Offset = "0xF180C0", VA = "0x180F196C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010673 token=0x6010673 RVA=0xF196C0"); }
    }

    [Token(Token = "0x6010674")]
    [Address(RVA = "0xF196D0", Offset = "0xF180D0", VA = "0x180F196D0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010674 token=0x6010674 RVA=0xF196D0");
    }

    [Token(Token = "0x6010675")]
    [Address(RVA = "0xF19710", Offset = "0xF18110", VA = "0x180F19710", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010675 token=0x6010675 RVA=0xF19710");
    }

    [Token(Token = "0x6010676")]
    [Address(RVA = "0xF19960", Offset = "0xF18360", VA = "0x180F19960", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010676 token=0x6010676 RVA=0xF19960");
    }

    [Token(Token = "0x6010677")]
    [Address(RVA = "0xF19B10", Offset = "0xF18510", VA = "0x180F19B10", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010677 token=0x6010677 RVA=0xF19B10");
    }

    [Token(Token = "0x6010678")]
    [Address(RVA = "0xF19BA0", Offset = "0xF185A0", VA = "0x180F19BA0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010678 token=0x6010678 RVA=0xF19BA0");
    }

    [Token(Token = "0x6010679")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ExamineWeaponCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010679 token=0x6010679 RVA=0x6C2000");
    }
}
