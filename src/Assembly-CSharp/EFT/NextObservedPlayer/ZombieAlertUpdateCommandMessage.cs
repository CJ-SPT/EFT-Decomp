// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A03")]
public sealed class ZombieAlertUpdateCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E827")]
    [FieldOffset(Offset = "0x10")]
    public float AlertFactor;

    [Token(Token = "0x170027BF")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601061F")]
        [Address(RVA = "0xF187A0", Offset = "0xF171A0", VA = "0x180F187A0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601061F token=0x601061F RVA=0xF187A0"); }
    }

    [Token(Token = "0x6010620")]
    [Address(RVA = "0xF187B0", Offset = "0xF171B0", VA = "0x180F187B0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010620 token=0x6010620 RVA=0xF187B0");
    }

    [Token(Token = "0x6010621")]
    [Address(RVA = "0xF17310", Offset = "0xF15D10", VA = "0x180F17310", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010621 token=0x6010621 RVA=0xF17310");
    }

    [Token(Token = "0x6010622")]
    [Address(RVA = "0xF17390", Offset = "0xF15D90", VA = "0x180F17390", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010622 token=0x6010622 RVA=0xF17390");
    }

    [Token(Token = "0x6010623")]
    [Address(RVA = "0xC89410", Offset = "0xC87E10", VA = "0x180C89410", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010623 token=0x6010623 RVA=0xC89410");
    }

    [Token(Token = "0x6010624")]
    [Address(RVA = "0xF187F0", Offset = "0xF171F0", VA = "0x180F187F0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010624 token=0x6010624 RVA=0xF187F0");
    }

    [Token(Token = "0x6010625")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ZombieAlertUpdateCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010625 token=0x6010625 RVA=0x6C2000");
    }
}
