// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029EF")]
public class SpectatorFaceshieldCrackingCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7EC")]
    [FieldOffset(Offset = "0x10")]
    public byte HitSeed;

    [Token(Token = "0x400E7ED")]
    [FieldOffset(Offset = "0x11")]
    public byte Hits;

    [Token(Token = "0x400E7EE")]
    [FieldOffset(Offset = "0x14")]
    public float RepairableDurability;

    [Token(Token = "0x170027AC")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601059F")]
        [Address(RVA = "0xF159D0", Offset = "0xF143D0", VA = "0x180F159D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601059F token=0x601059F RVA=0xF159D0"); }
    }

    [Token(Token = "0x60105A0")]
    [Address(RVA = "0xF159E0", Offset = "0xF143E0", VA = "0x180F159E0")]
    public static SpectatorFaceshieldCrackingCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105A0 token=0x60105A0 RVA=0xF159E0");
    }

    [Token(Token = "0x60105A1")]
    [Address(RVA = "0xF15A20", Offset = "0xF14420", VA = "0x180F15A20", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105A1 token=0x60105A1 RVA=0xF15A20");
    }

    [Token(Token = "0x60105A2")]
    [Address(RVA = "0xF15A80", Offset = "0xF14480", VA = "0x180F15A80", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105A2 token=0x60105A2 RVA=0xF15A80");
    }

    [Token(Token = "0x60105A3")]
    [Address(RVA = "0xF15B30", Offset = "0xF14530", VA = "0x180F15B30", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105A3 token=0x60105A3 RVA=0xF15B30");
    }

    [Token(Token = "0x60105A4")]
    [Address(RVA = "0xF15C00", Offset = "0xF14600", VA = "0x180F15C00", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105A4 token=0x60105A4 RVA=0xF15C00");
    }

    [Token(Token = "0x60105A5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SpectatorFaceshieldCrackingCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105A5 token=0x60105A5 RVA=0x6C2000");
    }
}
