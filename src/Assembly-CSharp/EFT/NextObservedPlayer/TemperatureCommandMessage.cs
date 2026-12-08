// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029FB")]
public class TemperatureCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E810")]
    [FieldOffset(Offset = "0x10")]
    public float Temperature;

    [Token(Token = "0x170027B7")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60105E8")]
        [Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105E8 token=0x60105E8 RVA=0xB5B940"); }
    }

    [Token(Token = "0x60105E7")]
    [Address(RVA = "0xF172D0", Offset = "0xF15CD0", VA = "0x180F172D0")]
    public static TemperatureCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105E7 token=0x60105E7 RVA=0xF172D0");
    }

    [Token(Token = "0x60105E9")]
    [Address(RVA = "0xF17310", Offset = "0xF15D10", VA = "0x180F17310", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105E9 token=0x60105E9 RVA=0xF17310");
    }

    [Token(Token = "0x60105EA")]
    [Address(RVA = "0xF17390", Offset = "0xF15D90", VA = "0x180F17390", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105EA token=0x60105EA RVA=0xF17390");
    }

    [Token(Token = "0x60105EB")]
    [Address(RVA = "0xF173F0", Offset = "0xF15DF0", VA = "0x180F173F0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105EB token=0x60105EB RVA=0xF173F0");
    }

    [Token(Token = "0x60105EC")]
    [Address(RVA = "0xC89410", Offset = "0xC87E10", VA = "0x180C89410", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105EC token=0x60105EC RVA=0xC89410");
    }

    [Token(Token = "0x60105ED")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TemperatureCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105ED token=0x60105ED RVA=0x6C2000");
    }
}
