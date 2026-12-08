// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Quests;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x2001423")]
public sealed class SummonedProfile
{
    [Token(Token = "0x4007A8E")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("profile")]
    private ProfileDescriptor _profileDescriptor;

    [Token(Token = "0x4007A8F")]
    [FieldOffset(Offset = "0x18")]
    private Profile _profile;

    [Token(Token = "0x4007A90")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("profileToken")]
    public string ProfileToken;

    [Token(Token = "0x4007A91")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("group")]
    public string GroupId;

    [Token(Token = "0x4007A92")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("team")]
    public string TeamId;

    [Token(Token = "0x4007A93")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("entryPoint")]
    public string EntryPoint;

    [Token(Token = "0x4007A94")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("keyId")]
    public string KeyId;

    [Token(Token = "0x4007A95")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("repeatableQuests")]
    public QuestTemplate[] RepeatableQuests;

    [Token(Token = "0x4007A96")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("transitionType")]
    public ELocationTransition transitionType;

    [Token(Token = "0x4007A97")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("transitionRaidId")]
    public string transitionRaidId;

    [Token(Token = "0x4007A98")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty("transitionCount")]
    public int transitionCount;

    [Token(Token = "0x4007A99")]
    [FieldOffset(Offset = "0x68")]
    [JsonProperty("visitedLocations")]
    public string[] visitedLocations;

    [Token(Token = "0x4007A9A")]
    [FieldOffset(Offset = "0x70")]
    [JsonProperty("karmaValue")]
    public float KarmaValue;

    [Token(Token = "0x17001348")]
    [JsonIgnore]
    public Profile Profile
    {
        [Token(Token = "0x60082EB")]
        [Address(RVA = "0x2357BE0", Offset = "0x23565E0", VA = "0x182357BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082EB token=0x60082EB RVA=0x2357BE0"); }
    }

    [Token(Token = "0x60082EC")]
    [Address(RVA = "0x2357CA0", Offset = "0x23566A0", VA = "0x182357CA0")]
    public bool ShouldApplyTransit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082EC token=0x60082EC RVA=0x2357CA0");
    }

    [Token(Token = "0x60082ED")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SummonedProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082ED token=0x60082ED RVA=0x6C2000");
    }
}
