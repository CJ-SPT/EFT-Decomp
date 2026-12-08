// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.NetworkPackets;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CAF")]
public struct ConditionalProgressData
{
    [NonSerialized]
    [Token(Token = "0x400A782")]
    [FieldOffset(Offset = "0x0")]
    public string RealConditionalId;

    [Token(Token = "0x400A783")]
    [FieldOffset(Offset = "0x8")]
    public int ConditionalIdHash;

    [Token(Token = "0x400A784")]
    [FieldOffset(Offset = "0x10")]
    public OneAndList<QuestCondition> Conditions;

    [Token(Token = "0x600BDA5")]
    [Address(RVA = "0x912710", Offset = "0x911110", VA = "0x180912710", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BDA5 token=0x600BDA5 RVA=0x912710");
    }
}
