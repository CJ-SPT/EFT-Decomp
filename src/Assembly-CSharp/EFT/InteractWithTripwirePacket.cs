// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B27")]
public struct InteractWithTripwirePacket
{
    [Token(Token = "0x4009E60")]
    [FieldOffset(Offset = "0x0")]
    public bool HasInteraction;

    [Token(Token = "0x4009E61")]
    [FieldOffset(Offset = "0x4")]
    public int Id;

    [Token(Token = "0x600B213")]
    [Address(RVA = "0x829D10", Offset = "0x828710", VA = "0x180829D10")]
    public bool Equals(InteractWithTripwirePacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B213 token=0x600B213 RVA=0x829D10");
    }

    [Token(Token = "0x600B214")]
    [Address(RVA = "0x829D20", Offset = "0x828720", VA = "0x180829D20", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B214 token=0x600B214 RVA=0x829D20");
    }

    [Token(Token = "0x600B215")]
    [Address(RVA = "0x829D30", Offset = "0x828730", VA = "0x180829D30")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B215 token=0x600B215 RVA=0x829D30");
    }

    [Token(Token = "0x600B216")]
    [Address(RVA = "0x829DC0", Offset = "0x8287C0", VA = "0x180829DC0")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B216 token=0x600B216 RVA=0x829DC0");
    }
}
