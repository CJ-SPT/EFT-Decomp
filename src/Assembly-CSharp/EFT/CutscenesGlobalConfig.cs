// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using CommonAssets.Scripts.Cutscenes;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001763")]
public sealed class CutscenesGlobalConfig
{
    [Token(Token = "0x4008BE3")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("EvacuateTime")]
    public int EvacuateTime;

    [Token(Token = "0x4008BE4")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("WaitingRoomTime")]
    public int WaitingRoomTime;

    [Token(Token = "0x4008BE5")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("SeatsRandom")]
    public Vector2 SeatsRandom;

    [Token(Token = "0x4008BE6")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("MinPlayersToEvac")]
    public int MinPlayersToEvac;

    [Token(Token = "0x4008BE7")]
    [FieldOffset(Offset = "0x24")]
    [JsonProperty("TimeOutTimer")]
    public int TimeOutTimer;

    [Token(Token = "0x4008BE8")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("FinalCutscenesByQuest")]
    public CutsceneVariant[] FinalCutscenesByQuest;

    [Token(Token = "0x4008BE9")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("LagTimeCompensation")]
    public float LagTimeCompensation;

    [Token(Token = "0x4008BEA")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("WeatherConfig")]
    public WeatherFinalConfig WeatherConfig;

    [Token(Token = "0x6009839")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CutscenesGlobalConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009839 token=0x6009839 RVA=0x6C2000");
    }
}
