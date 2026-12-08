// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Serializable]
[Token(Token = "0x2001465")]
public class LocalSettings
{
    [Token(Token = "0x4007C49")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("serverId")]
    public string serverId;

    [Token(Token = "0x4007C4A")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("serverSettings")]
    public LocalServerSettings settings;

    [Token(Token = "0x4007C4B")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("profile")]
    public ProfileInsurance profileInsurance;

    [Token(Token = "0x4007C4C")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("locationLoot")]
    public LocationSettings.Location locationLoot;

    [Token(Token = "0x4007C4D")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("excludedBosses")]
    public string[] excludedBosses;

    [Token(Token = "0x4007C4E")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("transition")]
    public TransitSettings transitionSettings;

    [Token(Token = "0x600835F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LocalSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600835F token=0x600835F RVA=0x6C2000");
    }
}
