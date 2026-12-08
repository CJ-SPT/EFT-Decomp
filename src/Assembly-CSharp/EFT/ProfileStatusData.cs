// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C34")]
public sealed class ProfileStatusData
{
    [Token(Token = "0x400A4E3")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("maxPveCountExceeded")]
    public bool limitedServersAvailability;

    [Token(Token = "0x400A4E4")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("profiles")]
    public ProfileStatus[] profiles;

    [Token(Token = "0x400A4E5")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("estimate")]
    public int matchingEstimateTimeSeconds;

    [Token(Token = "0x600BB2C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ProfileStatusData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB2C token=0x600BB2C RVA=0x6C2000");
    }
}
