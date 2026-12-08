// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A15")]
public sealed class LoadAmmoToUnderbarrelWeaponCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E852")]
    [FieldOffset(Offset = "0x10")]
    public MongoID AmmoToLoad;

    [Token(Token = "0x400E853")]
    [FieldOffset(Offset = "0x28")]
    public MongoID? ShellToUnload;

    [Token(Token = "0x170027D1")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601069D")]
        [Address(RVA = "0xF1AE60", Offset = "0xF19860", VA = "0x180F1AE60", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601069D token=0x601069D RVA=0xF1AE60"); }
    }

    [Token(Token = "0x601069E")]
    [Address(RVA = "0xF1AE70", Offset = "0xF19870", VA = "0x180F1AE70")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601069E token=0x601069E RVA=0xF1AE70");
    }

    [Token(Token = "0x601069F")]
    [Address(RVA = "0xF1AEB0", Offset = "0xF198B0", VA = "0x180F1AEB0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601069F token=0x601069F RVA=0xF1AEB0");
    }

    [Token(Token = "0x60106A0")]
    [Address(RVA = "0xF1B000", Offset = "0xF19A00", VA = "0x180F1B000", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106A0 token=0x60106A0 RVA=0xF1B000");
    }

    [Token(Token = "0x60106A1")]
    [Address(RVA = "0xF1B160", Offset = "0xF19B60", VA = "0x180F1B160", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106A1 token=0x60106A1 RVA=0xF1B160");
    }

    [Token(Token = "0x60106A2")]
    [Address(RVA = "0xF1B280", Offset = "0xF19C80", VA = "0x180F1B280", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106A2 token=0x60106A2 RVA=0xF1B280");
    }

    [Token(Token = "0x60106A3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LoadAmmoToUnderbarrelWeaponCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106A3 token=0x60106A3 RVA=0x6C2000");
    }
}
