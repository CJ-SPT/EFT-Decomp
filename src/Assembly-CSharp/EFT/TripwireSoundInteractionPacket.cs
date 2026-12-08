// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B36")]
public struct TripwireSoundInteractionPacket
{
    [Token(Token = "0x4009E9D")]
    [FieldOffset(Offset = "0x0")]
    public bool hasCriticalData;

    [Token(Token = "0x4009E9E")]
    [FieldOffset(Offset = "0x4")]
    public EInteractionStatus interactionStatus;

    [Token(Token = "0x4009E9F")]
    [FieldOffset(Offset = "0x8")]
    public bool isSuccess;

    [Token(Token = "0x4009EA0")]
    [FieldOffset(Offset = "0x9")]
    public bool hasMultiTool;

    [Token(Token = "0x600B253")]
    [Address(RVA = "0x82CD70", Offset = "0x82B770", VA = "0x18082CD70")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B253 token=0x600B253 RVA=0x82CD70");
    }

    [Token(Token = "0x600B254")]
    [Address(RVA = "0x82CE20", Offset = "0x82B820", VA = "0x18082CE20")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B254 token=0x600B254 RVA=0x82CE20");
    }
}
