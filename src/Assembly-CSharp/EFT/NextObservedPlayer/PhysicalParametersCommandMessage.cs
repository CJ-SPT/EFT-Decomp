// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029DE")]
public class PhysicalParametersCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7A3")]
    [FieldOffset(Offset = "0x10")]
    public float Overweight;

    [Token(Token = "0x400E7A4")]
    [FieldOffset(Offset = "0x14")]
    public float TransitionSpeed;

    [Token(Token = "0x400E7A5")]
    [FieldOffset(Offset = "0x18")]
    public bool IsHeavyBreathing;

    [Token(Token = "0x400E7A6")]
    [FieldOffset(Offset = "0x1C")]
    public float WalkOverweight;

    [Token(Token = "0x400E7A7")]
    [FieldOffset(Offset = "0x20")]
    public float SoundRadius;

    [Token(Token = "0x400E7A8")]
    [FieldOffset(Offset = "0x24")]
    public bool BreathIsAudible;

    [Token(Token = "0x400E7A9")]
    [FieldOffset(Offset = "0x28")]
    public float MinStepSound;

    [Token(Token = "0x1700279A")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010533")]
        [Address(RVA = "0xDBA9E0", Offset = "0xDB93E0", VA = "0x180DBA9E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010533 token=0x6010533 RVA=0xDBA9E0"); }
    }

    [Token(Token = "0x6010532")]
    [Address(RVA = "0xF111D0", Offset = "0xF0FBD0", VA = "0x180F111D0")]
    public static PhysicalParametersCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010532 token=0x6010532 RVA=0xF111D0");
    }

    [Token(Token = "0x6010534")]
    [Address(RVA = "0xF11210", Offset = "0xF0FC10", VA = "0x180F11210", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010534 token=0x6010534 RVA=0xF11210");
    }

    [Token(Token = "0x6010535")]
    [Address(RVA = "0xF114B0", Offset = "0xF0FEB0", VA = "0x180F114B0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010535 token=0x6010535 RVA=0xF114B0");
    }

    [Token(Token = "0x6010536")]
    [Address(RVA = "0xF11660", Offset = "0xF10060", VA = "0x180F11660", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010536 token=0x6010536 RVA=0xF11660");
    }

    [Token(Token = "0x6010537")]
    [Address(RVA = "0xF116E0", Offset = "0xF100E0", VA = "0x180F116E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010537 token=0x6010537 RVA=0xF116E0");
    }

    [Token(Token = "0x6010538")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PhysicalParametersCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010538 token=0x6010538 RVA=0x6C2000");
    }
}
