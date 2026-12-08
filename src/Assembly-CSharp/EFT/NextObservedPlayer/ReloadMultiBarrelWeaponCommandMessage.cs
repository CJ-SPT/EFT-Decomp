// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A20")]
public sealed class ReloadMultiBarrelWeaponCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E895")]
    [FieldOffset(Offset = "0x10")]
    public MongoID?[] AmmoToLoad;

    [Token(Token = "0x400E896")]
    [FieldOffset(Offset = "0x18")]
    public MongoID?[] ShellToUnload;

    [Token(Token = "0x400E897")]
    [FieldOffset(Offset = "0x20")]
    public int AmmoInChambers;

    [Token(Token = "0x400E898")]
    [FieldOffset(Offset = "0x24")]
    public bool InInventory;

    [Token(Token = "0x170027DC")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60106EA")]
        [Address(RVA = "0xF36B30", Offset = "0xF35530", VA = "0x180F36B30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106EA token=0x60106EA RVA=0xF36B30"); }
    }

    [Token(Token = "0x60106EB")]
    [Address(RVA = "0xF36B40", Offset = "0xF35540", VA = "0x180F36B40")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106EB token=0x60106EB RVA=0xF36B40");
    }

    [Token(Token = "0x60106EC")]
    [Address(RVA = "0xF36B80", Offset = "0xF35580", VA = "0x180F36B80", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106EC token=0x60106EC RVA=0xF36B80");
    }

    [Token(Token = "0x60106ED")]
    [Address(RVA = "0xF36FA0", Offset = "0xF359A0", VA = "0x180F36FA0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106ED token=0x60106ED RVA=0xF36FA0");
    }

    [Token(Token = "0x60106EE")]
    [Address(RVA = "0xF37350", Offset = "0xF35D50", VA = "0x180F37350", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106EE token=0x60106EE RVA=0xF37350");
    }

    [Token(Token = "0x60106EF")]
    [Address(RVA = "0xF37590", Offset = "0xF35F90", VA = "0x180F37590", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106EF token=0x60106EF RVA=0xF37590");
    }

    [Token(Token = "0x60106F0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ReloadMultiBarrelWeaponCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106F0 token=0x60106F0 RVA=0x6C2000");
    }
}
