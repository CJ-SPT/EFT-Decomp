// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A24")]
public class SetChamberStateCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E89E")]
    [FieldOffset(Offset = "0x10")]
    public bool CanReload;

    [Token(Token = "0x400E89F")]
    [FieldOffset(Offset = "0x11")]
    public bool Active;

    [Token(Token = "0x400E8A0")]
    [FieldOffset(Offset = "0x12")]
    public bool ResetLeftHand;

    [Token(Token = "0x400E8A1")]
    [FieldOffset(Offset = "0x14")]
    public int AmmoInChamber;

    [Token(Token = "0x400E8A2")]
    [FieldOffset(Offset = "0x18")]
    public int ShellsInWeapon;

    [Token(Token = "0x400E8A3")]
    [FieldOffset(Offset = "0x1C")]
    public bool InInventory;

    [Token(Token = "0x170027E0")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010706")]
        [Address(RVA = "0xF37C80", Offset = "0xF36680", VA = "0x180F37C80", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010706 token=0x6010706 RVA=0xF37C80"); }
    }

    [Token(Token = "0x6010707")]
    [Address(RVA = "0xF37C90", Offset = "0xF36690", VA = "0x180F37C90")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010707 token=0x6010707 RVA=0xF37C90");
    }

    [Token(Token = "0x6010708")]
    [Address(RVA = "0xF37CD0", Offset = "0xF366D0", VA = "0x180F37CD0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010708 token=0x6010708 RVA=0xF37CD0");
    }

    [Token(Token = "0x6010709")]
    [Address(RVA = "0xF37F10", Offset = "0xF36910", VA = "0x180F37F10", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010709 token=0x6010709 RVA=0xF37F10");
    }

    [Token(Token = "0x601070A")]
    [Address(RVA = "0xF38080", Offset = "0xF36A80", VA = "0x180F38080", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601070A token=0x601070A RVA=0xF38080");
    }

    [Token(Token = "0x601070B")]
    [Address(RVA = "0xF38100", Offset = "0xF36B00", VA = "0x180F38100", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601070B token=0x601070B RVA=0xF38100");
    }

    [Token(Token = "0x601070C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SetChamberStateCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601070C token=0x601070C RVA=0x6C2000");
    }
}
