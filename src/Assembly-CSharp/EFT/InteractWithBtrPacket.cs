// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x2001B28")]
public struct InteractWithBtrPacket
{
    [Token(Token = "0x4009E62")]
    [FieldOffset(Offset = "0x0")]
    public bool HasInteraction;

    [Token(Token = "0x4009E63")]
    [FieldOffset(Offset = "0x4")]
    public EInteractionType InteractionType;

    [Token(Token = "0x4009E64")]
    [FieldOffset(Offset = "0x8")]
    public byte SideId;

    [Token(Token = "0x4009E65")]
    [FieldOffset(Offset = "0x9")]
    public byte SlotId;

    [Token(Token = "0x4009E66")]
    [FieldOffset(Offset = "0xA")]
    public bool Fast;

    [Token(Token = "0x600B217")]
    [Address(RVA = "0x829E50", Offset = "0x828850", VA = "0x180829E50")]
    public bool Equals(InteractWithBtrPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B217 token=0x600B217 RVA=0x829E50");
    }

    [Token(Token = "0x600B218")]
    [Address(RVA = "0x829E80", Offset = "0x828880", VA = "0x180829E80", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B218 token=0x600B218 RVA=0x829E80");
    }

    [Token(Token = "0x600B219")]
    [Address(RVA = "0x829F30", Offset = "0x828930", VA = "0x180829F30", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B219 token=0x600B219 RVA=0x829F30");
    }

    [Token(Token = "0x600B21A")]
    [Address(RVA = "0x829FA0", Offset = "0x8289A0", VA = "0x180829FA0")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B21A token=0x600B21A RVA=0x829FA0");
    }

    [Token(Token = "0x600B21B")]
    [Address(RVA = "0x82A080", Offset = "0x828A80", VA = "0x18082A080")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B21B token=0x600B21B RVA=0x82A080");
    }

    [Token(Token = "0x600B21C")]
    [Address(RVA = "0x82A150", Offset = "0x828B50", VA = "0x18082A150")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B21C token=0x600B21C RVA=0x82A150");
    }
}
