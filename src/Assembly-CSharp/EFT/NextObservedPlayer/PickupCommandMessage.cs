// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029DF")]
public class PickupCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7AA")]
    [FieldOffset(Offset = "0x10")]
    public bool Pickup;

    [Token(Token = "0x1700279B")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010539")]
        [Address(RVA = "0xF11700", Offset = "0xF10100", VA = "0x180F11700", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010539 token=0x6010539 RVA=0xF11700"); }
    }

    [Token(Token = "0x601053A")]
    [Address(RVA = "0xF11710", Offset = "0xF10110", VA = "0x180F11710")]
    public static PickupCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601053A token=0x601053A RVA=0xF11710");
    }

    [Token(Token = "0x601053B")]
    [Address(RVA = "0xF11750", Offset = "0xF10150", VA = "0x180F11750", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601053B token=0x601053B RVA=0xF11750");
    }

    [Token(Token = "0x601053C")]
    [Address(RVA = "0xF0B720", Offset = "0xF0A120", VA = "0x180F0B720", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601053C token=0x601053C RVA=0xF0B720");
    }

    [Token(Token = "0x601053D")]
    [Address(RVA = "0xF0B6A0", Offset = "0xF0A0A0", VA = "0x180F0B6A0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601053D token=0x601053D RVA=0xF0B6A0");
    }

    [Token(Token = "0x601053E")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601053E token=0x601053E RVA=0xF0B7E0");
    }

    [Token(Token = "0x601053F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PickupCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601053F token=0x601053F RVA=0x6C2000");
    }
}
