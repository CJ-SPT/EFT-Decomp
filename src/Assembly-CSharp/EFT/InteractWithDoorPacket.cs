// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B26")]
public struct InteractWithDoorPacket
{
    [Token(Token = "0x4009E5B")]
    [FieldOffset(Offset = "0x0")]
    public bool HasInteraction;

    [Token(Token = "0x4009E5C")]
    [FieldOffset(Offset = "0x4")]
    public EInteractionType EInteractionType;

    [Token(Token = "0x4009E5D")]
    [FieldOffset(Offset = "0x8")]
    public EInteractionStage Execute;

    [Token(Token = "0x4009E5E")]
    [FieldOffset(Offset = "0x10")]
    public string Id;

    [Token(Token = "0x4009E5F")]
    [FieldOffset(Offset = "0x18")]
    public string ItemId;

    [Token(Token = "0x600B20E")]
    [Address(RVA = "0x829880", Offset = "0x828280", VA = "0x180829880")]
    public bool Equals(InteractWithDoorPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B20E token=0x600B20E RVA=0x829880");
    }

    [Token(Token = "0x600B20F")]
    [Address(RVA = "0x829900", Offset = "0x828300", VA = "0x180829900", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B20F token=0x600B20F RVA=0x829900");
    }

    [Token(Token = "0x600B210")]
    [Address(RVA = "0x8299F0", Offset = "0x8283F0", VA = "0x1808299F0", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B210 token=0x600B210 RVA=0x8299F0");
    }

    [Token(Token = "0x600B211")]
    [Address(RVA = "0x829A40", Offset = "0x828440", VA = "0x180829A40")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B211 token=0x600B211 RVA=0x829A40");
    }

    [Token(Token = "0x600B212")]
    [Address(RVA = "0x829B50", Offset = "0x828550", VA = "0x180829B50")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B212 token=0x600B212 RVA=0x829B50");
    }
}
