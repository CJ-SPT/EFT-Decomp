// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029D9")]
public class MedEffectResourceCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E794")]
    [FieldOffset(Offset = "0x10")]
    public string MedItemID;

    [Token(Token = "0x400E795")]
    [FieldOffset(Offset = "0x18")]
    public float Resource;

    [Token(Token = "0x17002795")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010510")]
        [Address(RVA = "0xB5BCB0", Offset = "0xB5A6B0", VA = "0x180B5BCB0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010510 token=0x6010510 RVA=0xB5BCB0"); }
    }

    [Token(Token = "0x601050F")]
    [Address(RVA = "0xF10330", Offset = "0xF0ED30", VA = "0x180F10330")]
    public static MedEffectResourceCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601050F token=0x601050F RVA=0xF10330");
    }

    [Token(Token = "0x6010511")]
    [Address(RVA = "0xF10370", Offset = "0xF0ED70", VA = "0x180F10370", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010511 token=0x6010511 RVA=0xF10370");
    }

    [Token(Token = "0x6010512")]
    [Address(RVA = "0xF10410", Offset = "0xF0EE10", VA = "0x180F10410", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010512 token=0x6010512 RVA=0xF10410");
    }

    [Token(Token = "0x6010513")]
    [Address(RVA = "0xF104C0", Offset = "0xF0EEC0", VA = "0x180F104C0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010513 token=0x6010513 RVA=0xF104C0");
    }

    [Token(Token = "0x6010514")]
    [Address(RVA = "0xF10570", Offset = "0xF0EF70", VA = "0x180F10570", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010514 token=0x6010514 RVA=0xF10570");
    }

    [Token(Token = "0x6010515")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MedEffectResourceCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010515 token=0x6010515 RVA=0x6C2000");
    }
}
