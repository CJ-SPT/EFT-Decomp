// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x2001464")]
public class GlobalConfigurationResponse
{
    [Token(Token = "0x4007C44")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("config")]
    public GlobalConfiguration Config;

    [Token(Token = "0x4007C45")]
    [FieldOffset(Offset = "0x18")]
    public Dictionary<string, ItemPreset> ItemPresets;

    [Token(Token = "0x4007C46")]
    [FieldOffset(Offset = "0x20")]
    public Dictionary<string, int> LocationInfection;

    [Token(Token = "0x4007C47")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("bot_presets")]
    public BotPreset[] BotPresets;

    [Token(Token = "0x4007C48")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("BotWeaponScatterings")]
    public BotWeaponScattering[] BotWeaponScatterings;

    [Token(Token = "0x600835E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GlobalConfigurationResponse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600835E token=0x600835E RVA=0x6C2000");
    }
}
