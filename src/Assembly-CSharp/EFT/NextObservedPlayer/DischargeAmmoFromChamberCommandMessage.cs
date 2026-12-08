// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A0D")]
public sealed class DischargeAmmoFromChamberCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E830")]
    [FieldOffset(Offset = "0x10")]
    public MongoID AmmoTemplate;

    [Token(Token = "0x400E831")]
    [FieldOffset(Offset = "0x28")]
    public int ChamberIndex;

    [Token(Token = "0x400E832")]
    [FieldOffset(Offset = "0x2C")]
    public bool InMisfireMalfunction;

    [Token(Token = "0x170027C9")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010665")]
        [Address(RVA = "0xF18F80", Offset = "0xF17980", VA = "0x180F18F80", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010665 token=0x6010665 RVA=0xF18F80"); }
    }

    [Token(Token = "0x6010666")]
    [Address(RVA = "0xF18F90", Offset = "0xF17990", VA = "0x180F18F90")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010666 token=0x6010666 RVA=0xF18F90");
    }

    [Token(Token = "0x6010667")]
    [Address(RVA = "0xF18FD0", Offset = "0xF179D0", VA = "0x180F18FD0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010667 token=0x6010667 RVA=0xF18FD0");
    }

    [Token(Token = "0x6010668")]
    [Address(RVA = "0xF191A0", Offset = "0xF17BA0", VA = "0x180F191A0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010668 token=0x6010668 RVA=0xF191A0");
    }

    [Token(Token = "0x6010669")]
    [Address(RVA = "0xF192F0", Offset = "0xF17CF0", VA = "0x180F192F0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010669 token=0x6010669 RVA=0xF192F0");
    }

    [Token(Token = "0x601066A")]
    [Address(RVA = "0xF193B0", Offset = "0xF17DB0", VA = "0x180F193B0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601066A token=0x601066A RVA=0xF193B0");
    }

    [Token(Token = "0x601066B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DischargeAmmoFromChamberCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601066B token=0x601066B RVA=0x6C2000");
    }
}
