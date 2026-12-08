// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A25")]
public class SetExternalMagazineStateMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E8A4")]
    [FieldOffset(Offset = "0x10")]
    public bool CanReload;

    [Token(Token = "0x400E8A5")]
    [FieldOffset(Offset = "0x11")]
    public bool Active;

    [Token(Token = "0x400E8A6")]
    [FieldOffset(Offset = "0x12")]
    public bool ResetLeftHand;

    [Token(Token = "0x400E8A7")]
    [FieldOffset(Offset = "0x14")]
    public int ShellsInWeapon;

    [Token(Token = "0x400E8A8")]
    [FieldOffset(Offset = "0x18")]
    public bool InInventory;

    [Token(Token = "0x400E8A9")]
    [FieldOffset(Offset = "0x19")]
    public bool MagInWeapon;

    [Token(Token = "0x170027E1")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601070D")]
        [Address(RVA = "0xF38120", Offset = "0xF36B20", VA = "0x180F38120", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601070D token=0x601070D RVA=0xF38120"); }
    }

    [Token(Token = "0x601070E")]
    [Address(RVA = "0xF38130", Offset = "0xF36B30", VA = "0x180F38130")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601070E token=0x601070E RVA=0xF38130");
    }

    [Token(Token = "0x601070F")]
    [Address(RVA = "0xF38170", Offset = "0xF36B70", VA = "0x180F38170", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601070F token=0x601070F RVA=0xF38170");
    }

    [Token(Token = "0x6010710")]
    [Address(RVA = "0xF383B0", Offset = "0xF36DB0", VA = "0x180F383B0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010710 token=0x6010710 RVA=0xF383B0");
    }

    [Token(Token = "0x6010711")]
    [Address(RVA = "0xF38530", Offset = "0xF36F30", VA = "0x180F38530", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010711 token=0x6010711 RVA=0xF38530");
    }

    [Token(Token = "0x6010712")]
    [Address(RVA = "0xF385B0", Offset = "0xF36FB0", VA = "0x180F385B0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010712 token=0x6010712 RVA=0xF385B0");
    }

    [Token(Token = "0x6010713")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SetExternalMagazineStateMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010713 token=0x6010713 RVA=0x6C2000");
    }
}
