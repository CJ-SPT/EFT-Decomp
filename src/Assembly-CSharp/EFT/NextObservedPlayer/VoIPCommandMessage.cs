// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A02")]
public class VoIPCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E826")]
    [FieldOffset(Offset = "0x10")]
    public Player.EVoipState VoIPState;

    [Token(Token = "0x170027BE")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010619")]
        [Address(RVA = "0xC9E750", Offset = "0xC9D150", VA = "0x180C9E750", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010619 token=0x6010619 RVA=0xC9E750"); }
    }

    [Token(Token = "0x6010618")]
    [Address(RVA = "0xF18700", Offset = "0xF17100", VA = "0x180F18700")]
    public static VoIPCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010618 token=0x6010618 RVA=0xF18700");
    }

    [Token(Token = "0x601061A")]
    [Address(RVA = "0xF0F2E0", Offset = "0xF0DCE0", VA = "0x180F0F2E0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601061A token=0x601061A RVA=0xF0F2E0");
    }

    [Token(Token = "0x601061B")]
    [Address(RVA = "0xF0F310", Offset = "0xF0DD10", VA = "0x180F0F310", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601061B token=0x601061B RVA=0xF0F310");
    }

    [Token(Token = "0x601061C")]
    [Address(RVA = "0xF18740", Offset = "0xF17140", VA = "0x180F18740", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601061C token=0x601061C RVA=0xF18740");
    }

    [Token(Token = "0x601061D")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601061D token=0x601061D RVA=0xF0B7E0");
    }

    [Token(Token = "0x601061E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public VoIPCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601061E token=0x601061E RVA=0x6C2000");
    }
}
