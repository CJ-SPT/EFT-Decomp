// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x20021B5")]
public sealed class ProfileRagfairInfo
{
    [Token(Token = "0x400C241")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("offers")]
    public Offer[] Offers;

    [Token(Token = "0x400C242")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("rating")]
    public float Rating;

    [Token(Token = "0x400C243")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("isRatingGrowing")]
    public bool IsRatingGrowing;

    [Token(Token = "0x600D9E4")]
    [Address(RVA = "0xBC6680", Offset = "0xBC5080", VA = "0x180BC6680")]
    public ProfileRagfairInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9E4 token=0x600D9E4 RVA=0xBC6680");
    }
}
