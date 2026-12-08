// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Hideout;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C49")]
public sealed class AreaInfo
{
    [Token(Token = "0x400A546")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("active")]
    public bool Active;

    [Token(Token = "0x400A547")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("type")]
    public int Type;

    [Token(Token = "0x400A548")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("level")]
    public int Level;

    [Token(Token = "0x400A549")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("completeTime")]
    public int? CompleteTime;

    [Token(Token = "0x400A54A")]
    [FieldOffset(Offset = "0x24")]
    [JsonProperty("constructing")]
    public bool Constructing;

    [Token(Token = "0x400A54B")]
    [FieldOffset(Offset = "0x25")]
    [JsonProperty("passiveBonusesEnabled")]
    public bool PassiveBonusesEnabled;

    [Token(Token = "0x400A54C")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("lastRecipe")]
    public string LastRecipe;

    [Token(Token = "0x400A54D")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("slots")]
    public HideoutSlot[] Slots;

    [Token(Token = "0x17001C1A")]
    [JsonIgnore]
    public EAreaType AreaType
    {
        [Token(Token = "0x600BB61")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB61 token=0x600BB61 RVA=0x871A20"); }
    }

    [Token(Token = "0x600BB62")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AreaInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB62 token=0x600BB62 RVA=0x6C2000");
    }
}
