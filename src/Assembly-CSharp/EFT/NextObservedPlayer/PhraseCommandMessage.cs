// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029DD")]
public class PhraseCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7A1")]
    [FieldOffset(Offset = "0x10")]
    public int PhraseId;

    [Token(Token = "0x400E7A2")]
    [FieldOffset(Offset = "0x14")]
    public EPhraseTrigger PhraseCommand;

    [Token(Token = "0x17002799")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601052C")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601052C token=0x601052C RVA=0xB5B000"); }
    }

    [Token(Token = "0x601052B")]
    [Address(RVA = "0xF11000", Offset = "0xF0FA00", VA = "0x180F11000")]
    public static PhraseCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601052B token=0x601052B RVA=0xF11000");
    }

    [Token(Token = "0x601052D")]
    [Address(RVA = "0xF11040", Offset = "0xF0FA40", VA = "0x180F11040", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601052D token=0x601052D RVA=0xF11040");
    }

    [Token(Token = "0x601052E")]
    [Address(RVA = "0xF110D0", Offset = "0xF0FAD0", VA = "0x180F110D0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601052E token=0x601052E RVA=0xF110D0");
    }

    [Token(Token = "0x601052F")]
    [Address(RVA = "0xF11160", Offset = "0xF0FB60", VA = "0x180F11160", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601052F token=0x601052F RVA=0xF11160");
    }

    [Token(Token = "0x6010530")]
    [Address(RVA = "0xF111C0", Offset = "0xF0FBC0", VA = "0x180F111C0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010530 token=0x6010530 RVA=0xF111C0");
    }

    [Token(Token = "0x6010531")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PhraseCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010531 token=0x6010531 RVA=0x6C2000");
    }
}
