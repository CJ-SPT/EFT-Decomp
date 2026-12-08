// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C6F")]
[GenerateBinarySerialization]
public sealed class ProfileStatsSeparatorDescriptor
{
    [Token(Token = "0x400A64C")]
    [FieldOffset(Offset = "0x10")]
    [Nullable]
    [JsonProperty("Eft", NullValueHandling = NullValueHandling.Ignore)]
    public ProfileStatsDescriptor Eft;

    [Token(Token = "0x400A64D")]
    [FieldOffset(Offset = "0x18")]
    [Nullable]
    [JsonProperty("Arena", NullValueHandling = NullValueHandling.Ignore)]
    public ProfileStatsDescriptor Arena;

    [Token(Token = "0x600BC59")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ProfileStatsSeparatorDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC59 token=0x600BC59 RVA=0x6C2000");
    }

    [Token(Token = "0x600BC5A")]
    [Address(RVA = "0x8FAC00", Offset = "0x8F9600", VA = "0x1808FAC00")]
    public ProfileStatsSeparatorDescriptor(ProfileStatsSeparator statsSeparator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC5A token=0x600BC5A RVA=0x8FAC00");
    }
}
