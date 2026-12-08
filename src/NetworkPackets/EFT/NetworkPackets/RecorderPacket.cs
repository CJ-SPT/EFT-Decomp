// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NetworkPackets;

[Token(Token = "0x200001F")]
public struct RecorderPacket
{
    [Token(Token = "0x400009D")]
    [FieldOffset(Offset = "0x0")]
    public bool Use;

    [Token(Token = "0x400009E")]
    [FieldOffset(Offset = "0x1")]
    public bool InsertTape;

    [Token(Token = "0x400009F")]
    [FieldOffset(Offset = "0x2")]
    public bool EjectTape;

    [Token(Token = "0x6000027")]
    [Address(RVA = "0x486FF50", Offset = "0x486E950", VA = "0x18486FF50")]
    public RecorderPacket(bool insertTape, bool ejectTape)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=0x486FF50");
    }

    [Token(Token = "0x6000028")]
    [Address(RVA = "0x486FF60", Offset = "0x486E960", VA = "0x18486FF60", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x486FF60");
    }
}
