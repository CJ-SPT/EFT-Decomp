// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A2C")]
public sealed class UnderbarrelReloadCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E8BB")]
    [FieldOffset(Offset = "0x10")]
    public MongoID AmmoToLoad;

    [Token(Token = "0x400E8BC")]
    [FieldOffset(Offset = "0x28")]
    public MongoID? ShellToUnload;

    [Token(Token = "0x170027E8")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601073F")]
        [Address(RVA = "0xF3A050", Offset = "0xF38A50", VA = "0x180F3A050", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601073F token=0x601073F RVA=0xF3A050"); }
    }

    [Token(Token = "0x601073E")]
    [Address(RVA = "0xF3A010", Offset = "0xF38A10", VA = "0x180F3A010")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601073E token=0x601073E RVA=0xF3A010");
    }

    [Token(Token = "0x6010740")]
    [Address(RVA = "0xF1AEB0", Offset = "0xF198B0", VA = "0x180F1AEB0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010740 token=0x6010740 RVA=0xF1AEB0");
    }

    [Token(Token = "0x6010741")]
    [Address(RVA = "0xF1B000", Offset = "0xF19A00", VA = "0x180F1B000", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010741 token=0x6010741 RVA=0xF1B000");
    }

    [Token(Token = "0x6010742")]
    [Address(RVA = "0xF3A060", Offset = "0xF38A60", VA = "0x180F3A060", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010742 token=0x6010742 RVA=0xF3A060");
    }

    [Token(Token = "0x6010743")]
    [Address(RVA = "0xF1B280", Offset = "0xF19C80", VA = "0x180F1B280", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010743 token=0x6010743 RVA=0xF1B280");
    }

    [Token(Token = "0x6010744")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UnderbarrelReloadCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010744 token=0x6010744 RVA=0x6C2000");
    }
}
