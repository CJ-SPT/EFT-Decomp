// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Customization;

[Serializable]
[Token(Token = "0x2003476")]
public class CustomizationOffer
{
    [Token(Token = "0x4010C4A")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("_id")]
    public string Id;

    [Token(Token = "0x4010C4B")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("suiteId")]
    public string SuiteId;

    [Token(Token = "0x4010C4C")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("externalObtain")]
    public bool ExternalObtain;

    [Token(Token = "0x4010C4D")]
    [FieldOffset(Offset = "0x21")]
    [JsonProperty("internalObtain")]
    public bool InternalObtain;

    [Token(Token = "0x4010C4E")]
    [FieldOffset(Offset = "0x22")]
    [JsonProperty("isActive")]
    public bool IsActive;

    [Token(Token = "0x4010C4F")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("requirements")]
    public OfferRequirements Requirements;

    [Token(Token = "0x4010C50")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("relatedBattlePassSeason")]
    public int? RelatedBattlePassSeason;

    [Token(Token = "0x6013DEF")]
    [Address(RVA = "0xBE5BB0", Offset = "0xBE45B0", VA = "0x180BE5BB0")]
    public CustomizationOffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013DEF token=0x6013DEF RVA=0xBE5BB0");
    }
}
