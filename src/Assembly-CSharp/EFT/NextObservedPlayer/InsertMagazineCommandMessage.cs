// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A11")]
public sealed class InsertMagazineCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E83D")]
    [FieldOffset(Offset = "0x10")]
    public bool InMisfireMalfunction;

    [Token(Token = "0x400E83E")]
    [FieldOffset(Offset = "0x14")]
    public int MagTypeCurrent;

    [Token(Token = "0x400E83F")]
    [FieldOffset(Offset = "0x18")]
    public int MagTypeNew;

    [Token(Token = "0x400E840")]
    [FieldOffset(Offset = "0x1C")]
    public int AmmoInChamberCurrent;

    [Token(Token = "0x400E841")]
    [FieldOffset(Offset = "0x20")]
    public int AmmoInChamberResult;

    [Token(Token = "0x400E842")]
    [FieldOffset(Offset = "0x24")]
    public int AmmoInMag;

    [Token(Token = "0x400E843")]
    [FieldOffset(Offset = "0x28")]
    public bool NeedToAddAmmoInChamber;

    [Token(Token = "0x400E844")]
    [FieldOffset(Offset = "0x2C")]
    public int ShellsInWeapon;

    [Token(Token = "0x400E845")]
    [FieldOffset(Offset = "0x30")]
    public int WeaponLevel;

    [Token(Token = "0x400E846")]
    [FieldOffset(Offset = "0x34")]
    public bool Boltcatch;

    [Token(Token = "0x400E847")]
    [FieldOffset(Offset = "0x35")]
    public bool ForceEmptyChamber;

    [Token(Token = "0x400E848")]
    [FieldOffset(Offset = "0x38")]
    public string WeaponItemID;

    [Token(Token = "0x400E849")]
    [FieldOffset(Offset = "0x40")]
    public string SlotModeID;

    [Token(Token = "0x400E84A")]
    [FieldOffset(Offset = "0x48")]
    public ItemDescriptor Items;

    [Token(Token = "0x170027CD")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010681")]
        [Address(RVA = "0xF19C60", Offset = "0xF18660", VA = "0x180F19C60", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010681 token=0x6010681 RVA=0xF19C60"); }
    }

    [Token(Token = "0x6010682")]
    [Address(RVA = "0xF19C70", Offset = "0xF18670", VA = "0x180F19C70")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010682 token=0x6010682 RVA=0xF19C70");
    }

    [Token(Token = "0x6010683")]
    [Address(RVA = "0xF19CB0", Offset = "0xF186B0", VA = "0x180F19CB0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010683 token=0x6010683 RVA=0xF19CB0");
    }

    [Token(Token = "0x6010684")]
    [Address(RVA = "0xF1A100", Offset = "0xF18B00", VA = "0x180F1A100", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010684 token=0x6010684 RVA=0xF1A100");
    }

    [Token(Token = "0x6010685")]
    [Address(RVA = "0xF1A4D0", Offset = "0xF18ED0", VA = "0x180F1A4D0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010685 token=0x6010685 RVA=0xF1A4D0");
    }

    [Token(Token = "0x6010686")]
    [Address(RVA = "0xF1A6A0", Offset = "0xF190A0", VA = "0x180F1A6A0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010686 token=0x6010686 RVA=0xF1A6A0");
    }

    [Token(Token = "0x6010687")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InsertMagazineCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010687 token=0x6010687 RVA=0x6C2000");
    }
}
