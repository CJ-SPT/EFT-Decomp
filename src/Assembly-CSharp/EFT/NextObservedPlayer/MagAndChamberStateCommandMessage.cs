// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A16")]
public class MagAndChamberStateCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E854")]
    [FieldOffset(Offset = "0x10")]
    public int AmmoInMag;

    [Token(Token = "0x400E855")]
    [FieldOffset(Offset = "0x14")]
    public int AmmoInChamber;

    [Token(Token = "0x400E856")]
    [FieldOffset(Offset = "0x18")]
    public bool MagInWeapon;

    [Token(Token = "0x400E857")]
    [FieldOffset(Offset = "0x19")]
    public bool Armed;

    [Token(Token = "0x170027D2")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60106A4")]
        [Address(RVA = "0xF1B2A0", Offset = "0xF19CA0", VA = "0x180F1B2A0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106A4 token=0x60106A4 RVA=0xF1B2A0"); }
    }

    [Token(Token = "0x60106A5")]
    [Address(RVA = "0xF1B2B0", Offset = "0xF19CB0", VA = "0x180F1B2B0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106A5 token=0x60106A5 RVA=0xF1B2B0");
    }

    [Token(Token = "0x60106A6")]
    [Address(RVA = "0xF1B2F0", Offset = "0xF19CF0", VA = "0x180F1B2F0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106A6 token=0x60106A6 RVA=0xF1B2F0");
    }

    [Token(Token = "0x60106A7")]
    [Address(RVA = "0xF1B480", Offset = "0xF19E80", VA = "0x180F1B480", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106A7 token=0x60106A7 RVA=0xF1B480");
    }

    [Token(Token = "0x60106A8")]
    [Address(RVA = "0xF1B580", Offset = "0xF19F80", VA = "0x180F1B580", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106A8 token=0x60106A8 RVA=0xF1B580");
    }

    [Token(Token = "0x60106A9")]
    [Address(RVA = "0xF1B5F0", Offset = "0xF19FF0", VA = "0x180F1B5F0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106A9 token=0x60106A9 RVA=0xF1B5F0");
    }

    [Token(Token = "0x60106AA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MagAndChamberStateCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106AA token=0x60106AA RVA=0x6C2000");
    }
}
