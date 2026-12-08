// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using EFT.InventoryLogic;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029E3")]
public sealed class SetHandsCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7B5")]
    [FieldOffset(Offset = "0x0")]
    public static SetHandsCommandMessage EmptyHandsCommand;

    [Token(Token = "0x400E7B6")]
    [FieldOffset(Offset = "0x10")]
    public EHandsControllerType HandControllerType;

    [Token(Token = "0x400E7B7")]
    [FieldOffset(Offset = "0x18")]
    [Nullable]
    public ItemDescriptor Item;

    [Token(Token = "0x400E7B8")]
    [FieldOffset(Offset = "0x20")]
    public bool FastHide;

    [Token(Token = "0x400E7B9")]
    [FieldOffset(Offset = "0x24")]
    public Weapon.EMalfunctionState MalfunctionState;

    [Token(Token = "0x400E7BA")]
    [FieldOffset(Offset = "0x28")]
    public string MalfunctionedAmmo;

    [Token(Token = "0x400E7BB")]
    [FieldOffset(Offset = "0x30")]
    public bool Armed;

    [Token(Token = "0x400E7BC")]
    [FieldOffset(Offset = "0x34")]
    public int AmmoInChamber;

    [Token(Token = "0x400E7BD")]
    [FieldOffset(Offset = "0x38")]
    public float DrawAnimationSpeedMultiplier;

    [Token(Token = "0x400E7BE")]
    [FieldOffset(Offset = "0x3C")]
    public float ReloadSpeed;

    [Token(Token = "0x400E7BF")]
    [FieldOffset(Offset = "0x40")]
    public bool BipodActive;

    [Token(Token = "0x400E7C0")]
    [FieldOffset(Offset = "0x41")]
    public bool InsertTape;

    [Token(Token = "0x400E7C1")]
    [FieldOffset(Offset = "0x42")]
    public bool EjectTape;

    [Token(Token = "0x400E7C2")]
    [FieldOffset(Offset = "0x44")]
    public float AnimatorSpeed;

    [Token(Token = "0x400E7C3")]
    [FieldOffset(Offset = "0x48")]
    public bool IsAiming;

    [Token(Token = "0x400E7C4")]
    [FieldOffset(Offset = "0x4C")]
    public int AimingIndex;

    [Token(Token = "0x1700279F")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010555")]
        [Address(RVA = "0xF11F40", Offset = "0xF10940", VA = "0x180F11F40", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010555 token=0x6010555 RVA=0xF11F40"); }
    }

    [Token(Token = "0x6010556")]
    [Address(RVA = "0xF11F50", Offset = "0xF10950", VA = "0x180F11F50")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010556 token=0x6010556 RVA=0xF11F50");
    }

    [Token(Token = "0x6010557")]
    [Address(RVA = "0xF11F90", Offset = "0xF10990", VA = "0x180F11F90", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010557 token=0x6010557 RVA=0xF11F90");
    }

    [Token(Token = "0x6010558")]
    [Address(RVA = "0xF12480", Offset = "0xF10E80", VA = "0x180F12480", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010558 token=0x6010558 RVA=0xF12480");
    }

    [Token(Token = "0x6010559")]
    [Address(RVA = "0xF128B0", Offset = "0xF112B0", VA = "0x180F128B0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010559 token=0x6010559 RVA=0xF128B0");
    }

    [Token(Token = "0x601055A")]
    [Address(RVA = "0xF12A20", Offset = "0xF11420", VA = "0x180F12A20", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601055A token=0x601055A RVA=0xF12A20");
    }

    [Token(Token = "0x601055B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SetHandsCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601055B token=0x601055B RVA=0x6C2000");
    }

    [Token(Token = "0x601055C")]
    [Address(RVA = "0xF12B10", Offset = "0xF11510", VA = "0x180F12B10")]
    static SetHandsCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601055C token=0x601055C RVA=0xF12B10");
    }
}
