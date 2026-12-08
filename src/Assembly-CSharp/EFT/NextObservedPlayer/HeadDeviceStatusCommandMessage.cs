// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029D1")]
public sealed class HeadDeviceStatusCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x20029D2")]
    public enum EHeadDeviceType
    {
        [Token(Token = "0x400E784")]
        FaceShield,

        [Token(Token = "0x400E785")]
        NightVision,

        [Token(Token = "0x400E786")]
        ThermalVision,
    }

    [Token(Token = "0x400E781")]
    [FieldOffset(Offset = "0x10")]
    public EHeadDeviceType DeviceType;

    [Token(Token = "0x400E782")]
    [FieldOffset(Offset = "0x14")]
    public bool IsActive;

    [Token(Token = "0x1700278C")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60104DB")]
        [Address(RVA = "0xDBF4E0", Offset = "0xDBDEE0", VA = "0x180DBF4E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104DB token=0x60104DB RVA=0xDBF4E0"); }
    }

    [Token(Token = "0x60104DA")]
    [Address(RVA = "0xF0F3D0", Offset = "0xF0DDD0", VA = "0x180F0F3D0")]
    public static HeadDeviceStatusCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104DA token=0x60104DA RVA=0xF0F3D0");
    }

    [Token(Token = "0x60104DC")]
    [Address(RVA = "0xF0CC80", Offset = "0xF0B680", VA = "0x180F0CC80", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104DC token=0x60104DC RVA=0xF0CC80");
    }

    [Token(Token = "0x60104DD")]
    [Address(RVA = "0xF0CD10", Offset = "0xF0B710", VA = "0x180F0CD10", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104DD token=0x60104DD RVA=0xF0CD10");
    }

    [Token(Token = "0x60104DE")]
    [Address(RVA = "0xF0F410", Offset = "0xF0DE10", VA = "0x180F0F410", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104DE token=0x60104DE RVA=0xF0F410");
    }

    [Token(Token = "0x60104DF")]
    [Address(RVA = "0xF0E960", Offset = "0xF0D360", VA = "0x180F0E960", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104DF token=0x60104DF RVA=0xF0E960");
    }

    [Token(Token = "0x60104E0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HeadDeviceStatusCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104E0 token=0x60104E0 RVA=0x6C2000");
    }
}
