// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029FD")]
public class ToggleBipodCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E816")]
    [FieldOffset(Offset = "0x10")]
    public bool BipodState;

    [Token(Token = "0x170027B9")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60105F5")]
        [Address(RVA = "0xF17A10", Offset = "0xF16410", VA = "0x180F17A10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105F5 token=0x60105F5 RVA=0xF17A10"); }
    }

    [Token(Token = "0x60105F6")]
    [Address(RVA = "0xF17A20", Offset = "0xF16420", VA = "0x180F17A20")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105F6 token=0x60105F6 RVA=0xF17A20");
    }

    [Token(Token = "0x60105F7")]
    [Address(RVA = "0xF0B6A0", Offset = "0xF0A0A0", VA = "0x180F0B6A0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105F7 token=0x60105F7 RVA=0xF0B6A0");
    }

    [Token(Token = "0x60105F8")]
    [Address(RVA = "0xF0B720", Offset = "0xF0A120", VA = "0x180F0B720", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105F8 token=0x60105F8 RVA=0xF0B720");
    }

    [Token(Token = "0x60105F9")]
    [Address(RVA = "0xF17A60", Offset = "0xF16460", VA = "0x180F17A60", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105F9 token=0x60105F9 RVA=0xF17A60");
    }

    [Token(Token = "0x60105FA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105FA token=0x60105FA RVA=0x6C2000");
    }

    [Token(Token = "0x60105FB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ToggleBipodCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105FB token=0x60105FB RVA=0x6C2000");
    }
}
