// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x2004264")]
[BinaryReaderCompatible("ReadQuestStatusData", "WriteQuestStatusData")]
public sealed class QuestStatusData
{
    [Token(Token = "0x401572D")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("qid")]
    public string Id;

    [Token(Token = "0x401572E")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("startTime")]
    public int StartTime;

    [Token(Token = "0x401572F")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("status")]
    public EQuestStatus Status;

    [Token(Token = "0x4015730")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("statusTimers")]
    public Dictionary<EQuestStatus, double> StatusStartTimestamps;

    [Token(Token = "0x4015731")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("completedConditions")]
    public HashSet<MongoID> CompletedConditions;

    [Token(Token = "0x4015732")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("availableAfter")]
    public int AvailableAfter;

    [Token(Token = "0x4015733")]
    [FieldOffset(Offset = "0x38")]
    [JsonIgnore]
    [CanBeNull]
    [IgnoreBinarySerialization]
    public QuestTemplate Template;

    [Token(Token = "0x4015734")]
    [FieldOffset(Offset = "0x40")]
    [JsonIgnore]
    [CanBeNull]
    [IgnoreBinarySerialization]
    public Quest Quest;

    [Token(Token = "0x601938F")]
    [Address(RVA = "0x1A088A0", Offset = "0x1A072A0", VA = "0x181A088A0")]
    public void Update(QuestStatusData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601938F token=0x601938F RVA=0x1A088A0");
    }

    [Token(Token = "0x6019390")]
    [Address(RVA = "0x1A08930", Offset = "0x1A07330", VA = "0x181A08930")]
    public QuestStatusData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019390 token=0x6019390 RVA=0x1A08930");
    }
}
