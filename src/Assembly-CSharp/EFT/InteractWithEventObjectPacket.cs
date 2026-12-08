// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B2A")]
public struct InteractWithEventObjectPacket
{
    [Token(Token = "0x4009E6B")]
    [FieldOffset(Offset = "0x0")]
    public bool hasInteraction;

    [Token(Token = "0x4009E6C")]
    [FieldOffset(Offset = "0x4")]
    public int objectId;

    [Token(Token = "0x4009E6D")]
    [FieldOffset(Offset = "0x8")]
    public EventObject.EInteraction interaction;

    [Token(Token = "0x600B222")]
    [Address(RVA = "0x82A520", Offset = "0x828F20", VA = "0x18082A520")]
    public bool Equals(InteractWithEventObjectPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B222 token=0x600B222 RVA=0x82A520");
    }

    [Token(Token = "0x600B223")]
    [Address(RVA = "0x82A540", Offset = "0x828F40", VA = "0x18082A540", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B223 token=0x600B223 RVA=0x82A540");
    }

    [Token(Token = "0x600B224")]
    [Address(RVA = "0x82A5E0", Offset = "0x828FE0", VA = "0x18082A5E0", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B224 token=0x600B224 RVA=0x82A5E0");
    }

    [Token(Token = "0x600B225")]
    [Address(RVA = "0x82A5F0", Offset = "0x828FF0", VA = "0x18082A5F0")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B225 token=0x600B225 RVA=0x82A5F0");
    }

    [Token(Token = "0x600B226")]
    [Address(RVA = "0x82A690", Offset = "0x829090", VA = "0x18082A690")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B226 token=0x600B226 RVA=0x82A690");
    }
}
