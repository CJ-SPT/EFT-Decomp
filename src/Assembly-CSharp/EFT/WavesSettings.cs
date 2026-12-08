// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Bots;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x20018E7")]
public struct WavesSettings
{
    [Token(Token = "0x40093AF")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("botAmount")]
    public EBotAmount BotAmount;

    [Token(Token = "0x40093B0")]
    [FieldOffset(Offset = "0x4")]
    [JsonProperty("botDifficulty")]
    public EBotDifficulty BotDifficulty;

    [Token(Token = "0x40093B1")]
    [FieldOffset(Offset = "0x8")]
    [JsonProperty("isBosses")]
    public bool IsBosses;

    [Token(Token = "0x40093B2")]
    [FieldOffset(Offset = "0x9")]
    [JsonProperty("isTaggedAndCursed")]
    public bool IsTaggedAndCursed;

    [Token(Token = "0x6009E82")]
    [Address(RVA = "0x2591C60", Offset = "0x2590660", VA = "0x182591C60")]
    public WavesSettings(EBotAmount botAmount, EBotDifficulty botDifficulty, bool isBosses, bool isTaggedAndCursed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E82 token=0x6009E82 RVA=0x2591C60");
    }
}
