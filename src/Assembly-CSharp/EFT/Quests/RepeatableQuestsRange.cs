// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x2004279")]
public sealed class RepeatableQuestsRange
{
    [Token(Token = "0x40157AC")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public readonly string Id;

    [Token(Token = "0x40157AD")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("name")]
    public readonly string Name;

    [Token(Token = "0x40157AE")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("unavailableTime", DefaultValueHandling = DefaultValueHandling.Ignore)]
    public readonly int UnavailableTime;

    [Token(Token = "0x40157AF")]
    [FieldOffset(Offset = "0x24")]
    [JsonProperty("endTime")]
    public readonly int ExpirationTime;

    [Token(Token = "0x40157B0")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("activeQuests")]
    public RepeatableQuestTemplate[] Quests;

    [Token(Token = "0x40157B1")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("changeRequirement")]
    public Dictionary<string, QuestChangeRequirement> QuestChangeRequirement;

    [Token(Token = "0x40157B2")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("inactiveQuests", DefaultValueHandling = DefaultValueHandling.Ignore)]
    public RepeatableQuestTemplate[] InactiveQuests;

    [Token(Token = "0x40157B3")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("freeChanges")]
    public int MaxFreeChanges;

    [Token(Token = "0x40157B4")]
    [FieldOffset(Offset = "0x44")]
    [JsonProperty("freeChangesAvailable")]
    public int CurrentFreeChanges;

    [Token(Token = "0x17003F17")]
    public int UpdateTime
    {
        [Token(Token = "0x60193F4")]
        [Address(RVA = "0xD48770", Offset = "0xD47170", VA = "0x180D48770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193F4 token=0x60193F4 RVA=0xD48770"); }
    }

    [Token(Token = "0x60193F5")]
    [Address(RVA = "0x1A0A610", Offset = "0x1A09010", VA = "0x181A0A610")]
    [OnDeserialized]
    internal void OnDeserializedMethod(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193F5 token=0x60193F5 RVA=0x1A0A610");
    }

    [Token(Token = "0x60193F6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RepeatableQuestsRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060193F6 token=0x60193F6 RVA=0x6C2000");
    }
}
