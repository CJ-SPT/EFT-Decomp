// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Bots;

[Serializable]
[Token(Token = "0x20033C0")]
public struct BotControllerSettings
{
    [Token(Token = "0x4010998")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [JsonProperty("isScavWars")]
    public bool IsScavWars;

    [Token(Token = "0x4010999")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    [JsonProperty("botAmount")]
    public EBotAmount BotAmount;

    [Token(Token = "0x401099A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    [JsonIgnore]
    public EBossType BossType;

    [Token(Token = "0x401099B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [JsonIgnore]
    public string[] ExcludedBosses;

    [Token(Token = "0x1700330A")]
    [JsonIgnore]
    public bool IsEnabled
    {
        [Token(Token = "0x6013A28")]
        [Address(RVA = "0x127DC10", Offset = "0x127C610", VA = "0x18127DC10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A28 token=0x6013A28 RVA=0x127DC10"); }
    }

    [Token(Token = "0x6013A29")]
    [Address(RVA = "0x127DC20", Offset = "0x127C620", VA = "0x18127DC20")]
    public BotControllerSettings(
        bool isScavWars,
        [Optional] [MetadataOffset(Offset = "0x11006D")] EBotAmount botAmount,
        [Optional] [MetadataOffset(Offset = "0x11006E")] EBossType bossType,
        [Optional] string[] excludedBosses
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A29 token=0x6013A29 RVA=0x127DC20");
    }
}
