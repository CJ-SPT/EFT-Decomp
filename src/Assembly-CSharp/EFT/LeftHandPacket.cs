// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B31")]
public struct LeftHandPacket
{
    [Token(Token = "0x4009E8E")]
    [FieldOffset(Offset = "0x0")]
    public bool HasCriticalData;

    [Token(Token = "0x4009E8F")]
    [FieldOffset(Offset = "0x8")]
    public string ItemId;

    [Token(Token = "0x4009E90")]
    [FieldOffset(Offset = "0x10")]
    public bool Remove;

    [Token(Token = "0x4009E91")]
    [FieldOffset(Offset = "0x14")]
    public float RemoveSpeed;

    [Token(Token = "0x600B23D")]
    [Address(RVA = "0x82BF10", Offset = "0x82A910", VA = "0x18082BF10")]
    public bool Equals(LeftHandPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B23D token=0x600B23D RVA=0x82BF10");
    }

    [Token(Token = "0x600B23E")]
    [Address(RVA = "0x82C070", Offset = "0x82AA70", VA = "0x18082C070", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B23E token=0x600B23E RVA=0x82C070");
    }

    [Token(Token = "0x600B23F")]
    [Address(RVA = "0x82C0F0", Offset = "0x82AAF0", VA = "0x18082C0F0")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B23F token=0x600B23F RVA=0x82C0F0");
    }

    [Token(Token = "0x600B240")]
    [Address(RVA = "0x82C180", Offset = "0x82AB80", VA = "0x18082C180")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B240 token=0x600B240 RVA=0x82C180");
    }
}
