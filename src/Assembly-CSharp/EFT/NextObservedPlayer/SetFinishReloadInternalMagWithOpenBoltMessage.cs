// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A26")]
public class SetFinishReloadInternalMagWithOpenBoltMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E8AA")]
    [FieldOffset(Offset = "0x10")]
    public int MagazineCount;

    [Token(Token = "0x400E8AB")]
    [FieldOffset(Offset = "0x14")]
    public int ChamberAmmoCount;

    [Token(Token = "0x400E8AC")]
    [FieldOffset(Offset = "0x18")]
    public bool InInventory;

    [Token(Token = "0x170027E2")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010714")]
        [Address(RVA = "0xF385D0", Offset = "0xF36FD0", VA = "0x180F385D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010714 token=0x6010714 RVA=0xF385D0"); }
    }

    [Token(Token = "0x6010715")]
    [Address(RVA = "0xF385E0", Offset = "0xF36FE0", VA = "0x180F385E0")]
    public static SetFinishReloadInternalMagWithOpenBoltMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010715 token=0x6010715 RVA=0xF385E0");
    }

    [Token(Token = "0x6010716")]
    [Address(RVA = "0xF38620", Offset = "0xF37020", VA = "0x180F38620", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010716 token=0x6010716 RVA=0xF38620");
    }

    [Token(Token = "0x6010717")]
    [Address(RVA = "0xF38750", Offset = "0xF37150", VA = "0x180F38750", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010717 token=0x6010717 RVA=0xF38750");
    }

    [Token(Token = "0x6010718")]
    [Address(RVA = "0xF38820", Offset = "0xF37220", VA = "0x180F38820", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010718 token=0x6010718 RVA=0xF38820");
    }

    [Token(Token = "0x6010719")]
    [Address(RVA = "0xF38880", Offset = "0xF37280", VA = "0x180F38880", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010719 token=0x6010719 RVA=0xF38880");
    }

    [Token(Token = "0x601071A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SetFinishReloadInternalMagWithOpenBoltMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601071A token=0x601071A RVA=0x6C2000");
    }
}
