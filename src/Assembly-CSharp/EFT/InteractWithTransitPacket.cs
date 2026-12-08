// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x2001B29")]
public struct InteractWithTransitPacket
{
    [Token(Token = "0x4009E67")]
    [FieldOffset(Offset = "0x0")]
    public bool hasInteraction;

    [Token(Token = "0x4009E68")]
    [FieldOffset(Offset = "0x4")]
    public int pointId;

    [Token(Token = "0x4009E69")]
    [FieldOffset(Offset = "0x8")]
    public string keyId;

    [Token(Token = "0x4009E6A")]
    [FieldOffset(Offset = "0x10")]
    public EDateTime time;

    [Token(Token = "0x600B21D")]
    [Address(RVA = "0x82A290", Offset = "0x828C90", VA = "0x18082A290")]
    public bool Equals(InteractWithTransitPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B21D token=0x600B21D RVA=0x82A290");
    }

    [Token(Token = "0x600B21E")]
    [Address(RVA = "0x82A2A0", Offset = "0x828CA0", VA = "0x18082A2A0", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B21E token=0x600B21E RVA=0x82A2A0");
    }

    [Token(Token = "0x600B21F")]
    [Address(RVA = "0x829D20", Offset = "0x828720", VA = "0x180829D20", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B21F token=0x600B21F RVA=0x829D20");
    }

    [Token(Token = "0x600B220")]
    [Address(RVA = "0x82A330", Offset = "0x828D30", VA = "0x18082A330")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B220 token=0x600B220 RVA=0x82A330");
    }

    [Token(Token = "0x600B221")]
    [Address(RVA = "0x82A3F0", Offset = "0x828DF0", VA = "0x18082A3F0")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B221 token=0x600B221 RVA=0x82A3F0");
    }
}
