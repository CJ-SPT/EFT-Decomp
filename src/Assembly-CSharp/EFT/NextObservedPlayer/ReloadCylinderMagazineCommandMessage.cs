// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A1C")]
public sealed class ReloadCylinderMagazineCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E86D")]
    [FieldOffset(Offset = "0x10")]
    public MongoID AmmoForLoad;

    [Token(Token = "0x400E86E")]
    [FieldOffset(Offset = "0x28")]
    public bool ReloadFast;

    [Token(Token = "0x400E86F")]
    [FieldOffset(Offset = "0x2C")]
    public int CurrentCamoraIndex;

    [Token(Token = "0x400E870")]
    [FieldOffset(Offset = "0x30")]
    public int WeaponLevel;

    [Token(Token = "0x400E871")]
    [FieldOffset(Offset = "0x34")]
    public bool InInventory;

    [Token(Token = "0x400E872")]
    [FieldOffset(Offset = "0x38")]
    public int AmmoInMag;

    [Token(Token = "0x400E873")]
    [FieldOffset(Offset = "0x3C")]
    public int FreeCamorasCount;

    [Token(Token = "0x400E874")]
    [FieldOffset(Offset = "0x40")]
    public List<int> FreeCamoras;

    [Token(Token = "0x400E875")]
    [FieldOffset(Offset = "0x48")]
    public int ShellsCount;

    [Token(Token = "0x400E876")]
    [FieldOffset(Offset = "0x50")]
    public List<int> Shells;

    [Token(Token = "0x170027D8")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60106CE")]
        [Address(RVA = "0xF1C8F0", Offset = "0xF1B2F0", VA = "0x180F1C8F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106CE token=0x60106CE RVA=0xF1C8F0"); }
    }

    [Token(Token = "0x60106CF")]
    [Address(RVA = "0xF1C900", Offset = "0xF1B300", VA = "0x180F1C900")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106CF token=0x60106CF RVA=0xF1C900");
    }

    [Token(Token = "0x60106D0")]
    [Address(RVA = "0xF1C940", Offset = "0xF1B340", VA = "0x180F1C940", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106D0 token=0x60106D0 RVA=0xF1C940");
    }

    [Token(Token = "0x60106D1")]
    [Address(RVA = "0xF1D130", Offset = "0xF1BB30", VA = "0x180F1D130", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106D1 token=0x60106D1 RVA=0xF1D130");
    }

    [Token(Token = "0x60106D2")]
    [Address(RVA = "0xF1D610", Offset = "0xF1C010", VA = "0x180F1D610", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106D2 token=0x60106D2 RVA=0xF1D610");
    }

    [Token(Token = "0x60106D3")]
    [Address(RVA = "0xF1D7B0", Offset = "0xF1C1B0", VA = "0x180F1D7B0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106D3 token=0x60106D3 RVA=0xF1D7B0");
    }

    [Token(Token = "0x60106D4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ReloadCylinderMagazineCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106D4 token=0x60106D4 RVA=0x6C2000");
    }
}
