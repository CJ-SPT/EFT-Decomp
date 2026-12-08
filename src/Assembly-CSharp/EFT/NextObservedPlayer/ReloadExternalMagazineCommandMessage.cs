// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A1D")]
public sealed class ReloadExternalMagazineCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E877")]
    [FieldOffset(Offset = "0x10")]
    public int AmmoInChamberCurrent;

    [Token(Token = "0x400E878")]
    [FieldOffset(Offset = "0x14")]
    public int AmmoInChamberResult;

    [Token(Token = "0x400E879")]
    [FieldOffset(Offset = "0x18")]
    public bool NeedToAddAmmoInChamber;

    [Token(Token = "0x400E87A")]
    [FieldOffset(Offset = "0x1C")]
    public int ShellsInWeapon;

    [Token(Token = "0x400E87B")]
    [FieldOffset(Offset = "0x20")]
    public int WeaponLevel;

    [Token(Token = "0x400E87C")]
    [FieldOffset(Offset = "0x24")]
    public bool InInventory;

    [Token(Token = "0x400E87D")]
    [FieldOffset(Offset = "0x25")]
    public bool MagInWeapon;

    [Token(Token = "0x400E87E")]
    [FieldOffset(Offset = "0x28")]
    public int AmmoInMag;

    [Token(Token = "0x400E87F")]
    [FieldOffset(Offset = "0x2C")]
    public bool Malfunction;

    [Token(Token = "0x400E880")]
    [FieldOffset(Offset = "0x2D")]
    public bool MagOutFromInventory;

    [Token(Token = "0x400E881")]
    [FieldOffset(Offset = "0x30")]
    public string SlotModeID;

    [Token(Token = "0x400E882")]
    [FieldOffset(Offset = "0x38")]
    public ItemDescriptor NextMag;

    [Token(Token = "0x400E883")]
    [FieldOffset(Offset = "0x40")]
    public bool IsQuickReload;

    [Token(Token = "0x400E884")]
    [FieldOffset(Offset = "0x44")]
    public int OldMagAnimIndex;

    [Token(Token = "0x400E885")]
    [FieldOffset(Offset = "0x48")]
    public int NewMagAnimIndex;

    [Token(Token = "0x400E886")]
    [FieldOffset(Offset = "0x4C")]
    public bool InMisfireMalfunction;

    [Token(Token = "0x170027D9")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60106D5")]
        [Address(RVA = "0xF1D880", Offset = "0xF1C280", VA = "0x180F1D880", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106D5 token=0x60106D5 RVA=0xF1D880"); }
    }

    [Token(Token = "0x60106D6")]
    [Address(RVA = "0xF1D890", Offset = "0xF1C290", VA = "0x180F1D890")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106D6 token=0x60106D6 RVA=0xF1D890");
    }

    [Token(Token = "0x60106D7")]
    [Address(RVA = "0xF1D8D0", Offset = "0xF1C2D0", VA = "0x180F1D8D0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106D7 token=0x60106D7 RVA=0xF1D8D0");
    }

    [Token(Token = "0x60106D8")]
    [Address(RVA = "0xF1DE10", Offset = "0xF1C810", VA = "0x180F1DE10", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106D8 token=0x60106D8 RVA=0xF1DE10");
    }

    [Token(Token = "0x60106D9")]
    [Address(RVA = "0xF1E230", Offset = "0xF1CC30", VA = "0x180F1E230", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106D9 token=0x60106D9 RVA=0xF1E230");
    }

    [Token(Token = "0x60106DA")]
    [Address(RVA = "0xF1E3B0", Offset = "0xF1CDB0", VA = "0x180F1E3B0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106DA token=0x60106DA RVA=0xF1E3B0");
    }

    [Token(Token = "0x60106DB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ReloadExternalMagazineCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106DB token=0x60106DB RVA=0x6C2000");
    }
}
