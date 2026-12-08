// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029D4")]
public class HealthStatusCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E789")]
    [FieldOffset(Offset = "0x10")]
    public bool isAlive;

    [Token(Token = "0x400E78A")]
    [FieldOffset(Offset = "0x14")]
    public ETagStatus HealthStatus;

    [Token(Token = "0x1700278E")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60104E9")]
        [Address(RVA = "0xB5BA30", Offset = "0xB5A430", VA = "0x180B5BA30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104E9 token=0x60104E9 RVA=0xB5BA30"); }
    }

    [Token(Token = "0x60104E8")]
    [Address(RVA = "0xF0F820", Offset = "0xF0E220", VA = "0x180F0F820")]
    public static HealthStatusCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104E8 token=0x60104E8 RVA=0xF0F820");
    }

    [Token(Token = "0x60104EA")]
    [Address(RVA = "0xF0F860", Offset = "0xF0E260", VA = "0x180F0F860", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104EA token=0x60104EA RVA=0xF0F860");
    }

    [Token(Token = "0x60104EB")]
    [Address(RVA = "0xF0F940", Offset = "0xF0E340", VA = "0x180F0F940", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104EB token=0x60104EB RVA=0xF0F940");
    }

    [Token(Token = "0x60104EC")]
    [Address(RVA = "0xF0F9E0", Offset = "0xF0E3E0", VA = "0x180F0F9E0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104EC token=0x60104EC RVA=0xF0F9E0");
    }

    [Token(Token = "0x60104ED")]
    [Address(RVA = "0xF0FA40", Offset = "0xF0E440", VA = "0x180F0FA40", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104ED token=0x60104ED RVA=0xF0FA40");
    }

    [Token(Token = "0x60104EE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HealthStatusCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104EE token=0x60104EE RVA=0x6C2000");
    }
}
