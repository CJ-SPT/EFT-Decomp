// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029D8")]
public class LeftHandCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E791")]
    [FieldOffset(Offset = "0x10")]
    [Nullable]
    public ItemDescriptor Item;

    [Token(Token = "0x400E792")]
    [FieldOffset(Offset = "0x18")]
    public bool Remove;

    [Token(Token = "0x400E793")]
    [FieldOffset(Offset = "0x1C")]
    public float RemoveSpeed;

    [Token(Token = "0x17002794")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010508")]
        [Address(RVA = "0xF0FF30", Offset = "0xF0E930", VA = "0x180F0FF30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010508 token=0x6010508 RVA=0xF0FF30"); }
    }

    [Token(Token = "0x6010509")]
    [Address(RVA = "0xF0FF40", Offset = "0xF0E940", VA = "0x180F0FF40")]
    public static LeftHandCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010509 token=0x6010509 RVA=0xF0FF40");
    }

    [Token(Token = "0x601050A")]
    [Address(RVA = "0xF0FF80", Offset = "0xF0E980", VA = "0x180F0FF80", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601050A token=0x601050A RVA=0xF0FF80");
    }

    [Token(Token = "0x601050B")]
    [Address(RVA = "0xF10050", Offset = "0xF0EA50", VA = "0x180F10050", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601050B token=0x601050B RVA=0xF10050");
    }

    [Token(Token = "0x601050C")]
    [Address(RVA = "0xF10180", Offset = "0xF0EB80", VA = "0x180F10180", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601050C token=0x601050C RVA=0xF10180");
    }

    [Token(Token = "0x601050D")]
    [Address(RVA = "0xF101F0", Offset = "0xF0EBF0", VA = "0x180F101F0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601050D token=0x601050D RVA=0xF101F0");
    }

    [Token(Token = "0x601050E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LeftHandCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601050E token=0x601050E RVA=0x6C2000");
    }
}
