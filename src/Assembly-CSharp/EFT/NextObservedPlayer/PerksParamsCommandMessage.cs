// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029DC")]
public sealed class PerksParamsCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E79E")]
    [FieldOffset(Offset = "0x10")]
    public float BushNoiseMultiplier;

    [Token(Token = "0x400E79F")]
    [FieldOffset(Offset = "0x14")]
    public float BushSlowdownMultiplier;

    [Token(Token = "0x400E7A0")]
    [FieldOffset(Offset = "0x18")]
    public float RunSpeedMultiplier;

    [Token(Token = "0x17002798")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010525")]
        [Address(RVA = "0xF10D60", Offset = "0xF0F760", VA = "0x180F10D60", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010525 token=0x6010525 RVA=0xF10D60"); }
    }

    [Token(Token = "0x6010524")]
    [Address(RVA = "0xF10D10", Offset = "0xF0F710", VA = "0x180F10D10")]
    public static PerksParamsCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010524 token=0x6010524 RVA=0xF10D10");
    }

    [Token(Token = "0x6010526")]
    [Address(RVA = "0xF10D70", Offset = "0xF0F770", VA = "0x180F10D70", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010526 token=0x6010526 RVA=0xF10D70");
    }

    [Token(Token = "0x6010527")]
    [Address(RVA = "0xF10EB0", Offset = "0xF0F8B0", VA = "0x180F10EB0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010527 token=0x6010527 RVA=0xF10EB0");
    }

    [Token(Token = "0x6010528")]
    [Address(RVA = "0xF10F80", Offset = "0xF0F980", VA = "0x180F10F80", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010528 token=0x6010528 RVA=0xF10F80");
    }

    [Token(Token = "0x6010529")]
    [Address(RVA = "0xF10FE0", Offset = "0xF0F9E0", VA = "0x180F10FE0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010529 token=0x6010529 RVA=0xF10FE0");
    }

    [Token(Token = "0x601052A")]
    [Address(RVA = "0xF10FE0", Offset = "0xF0F9E0", VA = "0x180F10FE0")]
    public PerksParamsCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601052A token=0x601052A RVA=0xF10FE0");
    }
}
