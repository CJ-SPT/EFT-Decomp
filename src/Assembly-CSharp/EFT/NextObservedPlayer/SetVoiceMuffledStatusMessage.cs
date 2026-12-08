// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029E7")]
public class SetVoiceMuffledStatusMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7CE")]
    [FieldOffset(Offset = "0x10")]
    public bool? IsVoiceMuffled;

    [Token(Token = "0x170027A4")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010574")]
        [Address(RVA = "0xF13670", Offset = "0xF12070", VA = "0x180F13670", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010574 token=0x6010574 RVA=0xF13670"); }
    }

    [Token(Token = "0x6010575")]
    [Address(RVA = "0xF13680", Offset = "0xF12080", VA = "0x180F13680")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010575 token=0x6010575 RVA=0xF13680");
    }

    [Token(Token = "0x6010576")]
    [Address(RVA = "0xF136C0", Offset = "0xF120C0", VA = "0x180F136C0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010576 token=0x6010576 RVA=0xF136C0");
    }

    [Token(Token = "0x6010577")]
    [Address(RVA = "0xF137E0", Offset = "0xF121E0", VA = "0x180F137E0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010577 token=0x6010577 RVA=0xF137E0");
    }

    [Token(Token = "0x6010578")]
    [Address(RVA = "0xF138A0", Offset = "0xF122A0", VA = "0x180F138A0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010578 token=0x6010578 RVA=0xF138A0");
    }

    [Token(Token = "0x6010579")]
    [Address(RVA = "0xF13660", Offset = "0xF12060", VA = "0x180F13660", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010579 token=0x6010579 RVA=0xF13660");
    }

    [Token(Token = "0x601057A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SetVoiceMuffledStatusMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601057A token=0x601057A RVA=0x6C2000");
    }
}
