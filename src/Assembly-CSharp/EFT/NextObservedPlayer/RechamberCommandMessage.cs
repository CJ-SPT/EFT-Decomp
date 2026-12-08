// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A1B")]
public sealed class RechamberCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E868")]
    [FieldOffset(Offset = "0x10")]
    public MongoID? AmmoToLoad;

    [Token(Token = "0x400E869")]
    [FieldOffset(Offset = "0x30")]
    public MongoID? ShellToUnload;

    [Token(Token = "0x400E86A")]
    [FieldOffset(Offset = "0x50")]
    public MongoID? AmmoToUnload;

    [Token(Token = "0x400E86B")]
    [FieldOffset(Offset = "0x70")]
    public bool InInventory;

    [Token(Token = "0x400E86C")]
    [FieldOffset(Offset = "0x71")]
    public bool InMisfireMalfunction;

    [Token(Token = "0x170027D7")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60106C7")]
        [Address(RVA = "0xF1C390", Offset = "0xF1AD90", VA = "0x180F1C390", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106C7 token=0x60106C7 RVA=0xF1C390"); }
    }

    [Token(Token = "0x60106C8")]
    [Address(RVA = "0xF1C3A0", Offset = "0xF1ADA0", VA = "0x180F1C3A0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106C8 token=0x60106C8 RVA=0xF1C3A0");
    }

    [Token(Token = "0x60106C9")]
    [Address(RVA = "0xF1C3E0", Offset = "0xF1ADE0", VA = "0x180F1C3E0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106C9 token=0x60106C9 RVA=0xF1C3E0");
    }

    [Token(Token = "0x60106CA")]
    [Address(RVA = "0xF1C530", Offset = "0xF1AF30", VA = "0x180F1C530", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106CA token=0x60106CA RVA=0xF1C530");
    }

    [Token(Token = "0x60106CB")]
    [Address(RVA = "0xF1C730", Offset = "0xF1B130", VA = "0x180F1C730", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106CB token=0x60106CB RVA=0xF1C730");
    }

    [Token(Token = "0x60106CC")]
    [Address(RVA = "0xF1C8C0", Offset = "0xF1B2C0", VA = "0x180F1C8C0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106CC token=0x60106CC RVA=0xF1C8C0");
    }

    [Token(Token = "0x60106CD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RechamberCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106CD token=0x60106CD RVA=0x6C2000");
    }
}
