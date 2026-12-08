// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x2001425")]
public sealed class PlayersResponse
{
    [Token(Token = "0x4007A9E")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("summoned")]
    public SummonedProfile[] Summoned;

    [Token(Token = "0x4007A9F")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("leaved")]
    public string[] Leaved;

    [Token(Token = "0x4007AA0")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("gameDate")]
    public string Date;

    [Token(Token = "0x4007AA1")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("gameTime")]
    public string Time;

    [Token(Token = "0x4007AA2")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("gameTimeAcceleration")]
    public float Acceleration;

    [Token(Token = "0x4007AA3")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("halloweenEvent")]
    public HalloweenEventResponse HalloweenEvent;

    [Token(Token = "0x4007AA4")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("season")]
    public ESeason Season;

    [Token(Token = "0x4007AA5")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("event")]
    public AirdropEventResponse AirdropEvent;

    [Token(Token = "0x4007AA6")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("excludedBosses")]
    public string[] excludedBosses;

    [Token(Token = "0x60082EF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlayersResponse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082EF token=0x60082EF RVA=0x6C2000");
    }
}
