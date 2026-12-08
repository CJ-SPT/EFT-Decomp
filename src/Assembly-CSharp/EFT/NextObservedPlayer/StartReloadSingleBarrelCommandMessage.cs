// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A27")]
public sealed class StartReloadSingleBarrelCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E8AD")]
    [FieldOffset(Offset = "0x10")]
    public MongoID AmmoToLoad;

    [Token(Token = "0x400E8AE")]
    [FieldOffset(Offset = "0x28")]
    public MongoID? ShellToUnload;

    [Token(Token = "0x400E8AF")]
    [FieldOffset(Offset = "0x48")]
    public MongoID? AmmoToUnload;

    [Token(Token = "0x400E8B0")]
    [FieldOffset(Offset = "0x68")]
    public int WeaponLevel;

    [Token(Token = "0x400E8B1")]
    [FieldOffset(Offset = "0x6C")]
    public bool InInventory;

    [Token(Token = "0x170027E3")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601071B")]
        [Address(RVA = "0xF38890", Offset = "0xF37290", VA = "0x180F38890", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601071B token=0x601071B RVA=0xF38890"); }
    }

    [Token(Token = "0x601071C")]
    [Address(RVA = "0xF388A0", Offset = "0xF372A0", VA = "0x180F388A0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601071C token=0x601071C RVA=0xF388A0");
    }

    [Token(Token = "0x601071D")]
    [Address(RVA = "0xF388E0", Offset = "0xF372E0", VA = "0x180F388E0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601071D token=0x601071D RVA=0xF388E0");
    }

    [Token(Token = "0x601071E")]
    [Address(RVA = "0xF38B00", Offset = "0xF37500", VA = "0x180F38B00", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601071E token=0x601071E RVA=0xF38B00");
    }

    [Token(Token = "0x601071F")]
    [Address(RVA = "0xF38D40", Offset = "0xF37740", VA = "0x180F38D40", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601071F token=0x601071F RVA=0xF38D40");
    }

    [Token(Token = "0x6010720")]
    [Address(RVA = "0xF38ED0", Offset = "0xF378D0", VA = "0x180F38ED0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010720 token=0x6010720 RVA=0xF38ED0");
    }

    [Token(Token = "0x6010721")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public StartReloadSingleBarrelCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010721 token=0x6010721 RVA=0x6C2000");
    }
}
