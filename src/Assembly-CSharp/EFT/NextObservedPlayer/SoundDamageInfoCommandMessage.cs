// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029EA")]
public class SoundDamageInfoCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7DB")]
    [FieldOffset(Offset = "0x10")]
    public float Damage;

    [Token(Token = "0x400E7DC")]
    [FieldOffset(Offset = "0x14")]
    public EDamageType DamageType;

    [Token(Token = "0x170027A7")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601058A")]
        [Address(RVA = "0xD47590", Offset = "0xD45F90", VA = "0x180D47590", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601058A token=0x601058A RVA=0xD47590"); }
    }

    [Token(Token = "0x6010589")]
    [Address(RVA = "0xF14420", Offset = "0xF12E20", VA = "0x180F14420")]
    public static SoundDamageInfoCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010589 token=0x6010589 RVA=0xF14420");
    }

    [Token(Token = "0x601058B")]
    [Address(RVA = "0xF14460", Offset = "0xF12E60", VA = "0x180F14460", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601058B token=0x601058B RVA=0xF14460");
    }

    [Token(Token = "0x601058C")]
    [Address(RVA = "0xF14540", Offset = "0xF12F40", VA = "0x180F14540", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601058C token=0x601058C RVA=0xF14540");
    }

    [Token(Token = "0x601058D")]
    [Address(RVA = "0xF145D0", Offset = "0xF12FD0", VA = "0x180F145D0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601058D token=0x601058D RVA=0xF145D0");
    }

    [Token(Token = "0x601058E")]
    [Address(RVA = "0xF111C0", Offset = "0xF0FBC0", VA = "0x180F111C0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601058E token=0x601058E RVA=0xF111C0");
    }

    [Token(Token = "0x601058F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SoundDamageInfoCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601058F token=0x601058F RVA=0x6C2000");
    }
}
