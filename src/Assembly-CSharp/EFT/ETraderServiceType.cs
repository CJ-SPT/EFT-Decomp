// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C1E")]
[JsonConverter(typeof(EnumConverter<ETraderServiceType>))]
public enum ETraderServiceType
{
    [Token(Token = "0x400A43E")]
    [JsonProperty("None")]
    None = -1,

    [Token(Token = "0x400A43F")]
    [JsonProperty("ExUsecLoyalty")]
    ExUsecLoyalty,

    [Token(Token = "0x400A440")]
    [JsonProperty("ZryachiyAid")]
    ZryachiyAid,

    [Token(Token = "0x400A441")]
    [JsonProperty("CultistsAid")]
    CultistsAid,

    [Token(Token = "0x400A442")]
    [JsonProperty("BtrItemsDelivery")]
    BtrItemsDelivery,

    [Token(Token = "0x400A443")]
    [JsonProperty("PlayerTaxi")]
    PlayerTaxi,

    [Token(Token = "0x400A444")]
    [JsonProperty("BtrBotCover")]
    BtrBotCover,

    [Token(Token = "0x400A445")]
    [JsonProperty("TransitItemsDelivery")]
    TransitItemsDelivery,

    [Token(Token = "0x400A446")]
    [JsonProperty("StoryCardBarter")]
    StoryCardBarter,
}
