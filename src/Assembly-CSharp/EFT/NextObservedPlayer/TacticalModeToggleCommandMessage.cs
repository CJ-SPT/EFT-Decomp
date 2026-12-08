// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029FA")]
public sealed class TacticalModeToggleCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E80C")]
    [FieldOffset(Offset = "0x10")]
    public string ID;

    [Token(Token = "0x400E80D")]
    [FieldOffset(Offset = "0x18")]
    public bool SetSilently;

    [Token(Token = "0x400E80E")]
    [FieldOffset(Offset = "0x19")]
    public bool State;

    [Token(Token = "0x400E80F")]
    [FieldOffset(Offset = "0x1C")]
    public int LightMode;

    [Token(Token = "0x170027B6")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60105E1")]
        [Address(RVA = "0xF16F30", Offset = "0xF15930", VA = "0x180F16F30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105E1 token=0x60105E1 RVA=0xF16F30"); }
    }

    [Token(Token = "0x60105E0")]
    [Address(RVA = "0xF16EF0", Offset = "0xF158F0", VA = "0x180F16EF0")]
    public static TacticalModeToggleCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105E0 token=0x60105E0 RVA=0xF16EF0");
    }

    [Token(Token = "0x60105E2")]
    [Address(RVA = "0xF16F40", Offset = "0xF15940", VA = "0x180F16F40", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105E2 token=0x60105E2 RVA=0xF16F40");
    }

    [Token(Token = "0x60105E3")]
    [Address(RVA = "0xF17090", Offset = "0xF15A90", VA = "0x180F17090", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105E3 token=0x60105E3 RVA=0xF17090");
    }

    [Token(Token = "0x60105E4")]
    [Address(RVA = "0xF171B0", Offset = "0xF15BB0", VA = "0x180F171B0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105E4 token=0x60105E4 RVA=0xF171B0");
    }

    [Token(Token = "0x60105E5")]
    [Address(RVA = "0xF17270", Offset = "0xF15C70", VA = "0x180F17270", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105E5 token=0x60105E5 RVA=0xF17270");
    }

    [Token(Token = "0x60105E6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TacticalModeToggleCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105E6 token=0x60105E6 RVA=0x6C2000");
    }
}
