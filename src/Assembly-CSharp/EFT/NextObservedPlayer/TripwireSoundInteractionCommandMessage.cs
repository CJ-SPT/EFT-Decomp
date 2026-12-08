// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029FE")]
public class TripwireSoundInteractionCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E817")]
    [FieldOffset(Offset = "0x10")]
    public bool isSuccess;

    [Token(Token = "0x400E818")]
    [FieldOffset(Offset = "0x11")]
    public bool hasMultiTool;

    [Token(Token = "0x400E819")]
    [FieldOffset(Offset = "0x14")]
    public EInteractionStatus interactionStatus;

    [Token(Token = "0x170027BA")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60105FD")]
        [Address(RVA = "0xF17B00", Offset = "0xF16500", VA = "0x180F17B00", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105FD token=0x60105FD RVA=0xF17B00"); }
    }

    [Token(Token = "0x60105FC")]
    [Address(RVA = "0xF17AC0", Offset = "0xF164C0", VA = "0x180F17AC0")]
    public static TripwireSoundInteractionCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105FC token=0x60105FC RVA=0xF17AC0");
    }

    [Token(Token = "0x60105FE")]
    [Address(RVA = "0xF17B10", Offset = "0xF16510", VA = "0x180F17B10", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105FE token=0x60105FE RVA=0xF17B10");
    }

    [Token(Token = "0x60105FF")]
    [Address(RVA = "0xF17C00", Offset = "0xF16600", VA = "0x180F17C00", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105FF token=0x60105FF RVA=0xF17C00");
    }

    [Token(Token = "0x6010600")]
    [Address(RVA = "0xF17CD0", Offset = "0xF166D0", VA = "0x180F17CD0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010600 token=0x6010600 RVA=0xF17CD0");
    }

    [Token(Token = "0x6010601")]
    [Address(RVA = "0xF0FCF0", Offset = "0xF0E6F0", VA = "0x180F0FCF0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010601 token=0x6010601 RVA=0xF0FCF0");
    }

    [Token(Token = "0x6010602")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TripwireSoundInteractionCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010602 token=0x6010602 RVA=0x6C2000");
    }
}
