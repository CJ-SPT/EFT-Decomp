// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029E4")]
public class SetLeftStanceCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7C5")]
    [FieldOffset(Offset = "0x10")]
    public bool SetLeftStance;

    [Token(Token = "0x170027A0")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601055D")]
        [Address(RVA = "0xF12BC0", Offset = "0xF115C0", VA = "0x180F12BC0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601055D token=0x601055D RVA=0xF12BC0"); }
    }

    [Token(Token = "0x601055E")]
    [Address(RVA = "0xF12BD0", Offset = "0xF115D0", VA = "0x180F12BD0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601055E token=0x601055E RVA=0xF12BD0");
    }

    [Token(Token = "0x601055F")]
    [Address(RVA = "0xF0B6A0", Offset = "0xF0A0A0", VA = "0x180F0B6A0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601055F token=0x601055F RVA=0xF0B6A0");
    }

    [Token(Token = "0x6010560")]
    [Address(RVA = "0xF0B720", Offset = "0xF0A120", VA = "0x180F0B720", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010560 token=0x6010560 RVA=0xF0B720");
    }

    [Token(Token = "0x6010561")]
    [Address(RVA = "0xF12C10", Offset = "0xF11610", VA = "0x180F12C10", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010561 token=0x6010561 RVA=0xF12C10");
    }

    [Token(Token = "0x6010562")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010562 token=0x6010562 RVA=0xF0B7E0");
    }

    [Token(Token = "0x6010563")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SetLeftStanceCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010563 token=0x6010563 RVA=0x6C2000");
    }
}
