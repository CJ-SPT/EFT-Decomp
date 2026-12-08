// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x2001426")]
public class GameSettingsData
{
    [Token(Token = "0x4007AA7")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("gameDate")]
    public string Date;

    [Token(Token = "0x4007AA8")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("gameTime")]
    public string Time;

    [Token(Token = "0x4007AA9")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("gameTimeAcceleration")]
    public float Acceleration;

    [Token(Token = "0x60082F0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GameSettingsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082F0 token=0x60082F0 RVA=0x6C2000");
    }
}
