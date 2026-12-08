// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029DA")]
public class MedEffectStatusCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E796")]
    [FieldOffset(Offset = "0x10")]
    public bool EffectAdded;

    [Token(Token = "0x400E797")]
    [FieldOffset(Offset = "0x18")]
    public string EffectID;

    [Token(Token = "0x17002796")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010517")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010517 token=0x6010517 RVA=0xB5BC10"); }
    }

    [Token(Token = "0x6010516")]
    [Address(RVA = "0xF105D0", Offset = "0xF0EFD0", VA = "0x180F105D0")]
    public static MedEffectStatusCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010516 token=0x6010516 RVA=0xF105D0");
    }

    [Token(Token = "0x6010518")]
    [Address(RVA = "0xF10610", Offset = "0xF0F010", VA = "0x180F10610", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010518 token=0x6010518 RVA=0xF10610");
    }

    [Token(Token = "0x6010519")]
    [Address(RVA = "0xF106B0", Offset = "0xF0F0B0", VA = "0x180F106B0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010519 token=0x6010519 RVA=0xF106B0");
    }

    [Token(Token = "0x601051A")]
    [Address(RVA = "0xF10770", Offset = "0xF0F170", VA = "0x180F10770", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601051A token=0x601051A RVA=0xF10770");
    }

    [Token(Token = "0x601051B")]
    [Address(RVA = "0xF10820", Offset = "0xF0F220", VA = "0x180F10820", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601051B token=0x601051B RVA=0xF10820");
    }

    [Token(Token = "0x601051C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MedEffectStatusCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601051C token=0x601051C RVA=0x6C2000");
    }
}
