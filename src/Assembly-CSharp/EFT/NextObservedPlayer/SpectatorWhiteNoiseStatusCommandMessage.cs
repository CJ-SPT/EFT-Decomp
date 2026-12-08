// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029F4")]
public class SpectatorWhiteNoiseStatusCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7FD")]
    [FieldOffset(Offset = "0x10")]
    public bool Enabled;

    [Token(Token = "0x170027B0")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60105BB")]
        [Address(RVA = "0xF16640", Offset = "0xF15040", VA = "0x180F16640", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105BB token=0x60105BB RVA=0xF16640"); }
    }

    [Token(Token = "0x60105BC")]
    [Address(RVA = "0xF16650", Offset = "0xF15050", VA = "0x180F16650", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105BC token=0x60105BC RVA=0xF16650");
    }

    [Token(Token = "0x60105BD")]
    [Address(RVA = "0xF166B0", Offset = "0xF150B0", VA = "0x180F166B0")]
    public static SpectatorWhiteNoiseStatusCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105BD token=0x60105BD RVA=0xF166B0");
    }

    [Token(Token = "0x60105BE")]
    [Address(RVA = "0xF0B6A0", Offset = "0xF0A0A0", VA = "0x180F0B6A0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105BE token=0x60105BE RVA=0xF0B6A0");
    }

    [Token(Token = "0x60105BF")]
    [Address(RVA = "0xF0B720", Offset = "0xF0A120", VA = "0x180F0B720", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105BF token=0x60105BF RVA=0xF0B720");
    }

    [Token(Token = "0x60105C0")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105C0 token=0x60105C0 RVA=0xF0B7E0");
    }

    [Token(Token = "0x60105C1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SpectatorWhiteNoiseStatusCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105C1 token=0x60105C1 RVA=0x6C2000");
    }
}
