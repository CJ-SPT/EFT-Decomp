// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A0E")]
public sealed class DischargeAmmoFromUnderbarrelWeaponCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E833")]
    [FieldOffset(Offset = "0x10")]
    public MongoID AmmoTemplate;

    [Token(Token = "0x170027CA")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601066C")]
        [Address(RVA = "0xF193D0", Offset = "0xF17DD0", VA = "0x180F193D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601066C token=0x601066C RVA=0xF193D0"); }
    }

    [Token(Token = "0x601066D")]
    [Address(RVA = "0xF193E0", Offset = "0xF17DE0", VA = "0x180F193E0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601066D token=0x601066D RVA=0xF193E0");
    }

    [Token(Token = "0x601066E")]
    [Address(RVA = "0xF19420", Offset = "0xF17E20", VA = "0x180F19420", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601066E token=0x601066E RVA=0xF19420");
    }

    [Token(Token = "0x601066F")]
    [Address(RVA = "0xF19530", Offset = "0xF17F30", VA = "0x180F19530", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601066F token=0x601066F RVA=0xF19530");
    }

    [Token(Token = "0x6010670")]
    [Address(RVA = "0xF19600", Offset = "0xF18000", VA = "0x180F19600", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010670 token=0x6010670 RVA=0xF19600");
    }

    [Token(Token = "0x6010671")]
    [Address(RVA = "0xF196B0", Offset = "0xF180B0", VA = "0x180F196B0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010671 token=0x6010671 RVA=0xF196B0");
    }

    [Token(Token = "0x6010672")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DischargeAmmoFromUnderbarrelWeaponCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010672 token=0x6010672 RVA=0x6C2000");
    }
}
