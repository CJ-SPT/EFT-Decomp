// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C73")]
[GenerateBinarySerialization]
public class ProfileInfoDescriptor
{
    [Token(Token = "0x400A652")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Nickname")]
    public string Nickname;

    [Token(Token = "0x400A653")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("MainProfileNickname")]
    public string MainProfileNickname;

    [Token(Token = "0x400A654")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("Side")]
    public EPlayerSide Side;

    [Token(Token = "0x400A655")]
    [FieldOffset(Offset = "0x24")]
    [JsonProperty("SelectedPrestigeGameMode")]
    public EGameMode SelectedPrestigeGameMode;

    [Token(Token = "0x400A656")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("PrestigeLevels")]
    public Dictionary<EGameMode, int> PrestigeLevels;

    [Token(Token = "0x400A657")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("RegistrationDate")]
    public int RegistrationDate;

    [Token(Token = "0x400A658")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("SavageLockTime")]
    public double SavageLockTime;

    [Token(Token = "0x400A659")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("GroupId")]
    public string GroupId;

    [Token(Token = "0x400A65A")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("TeamId")]
    public string TeamId;

    [Token(Token = "0x400A65B")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("EntryPoint")]
    public string EntryPoint;

    [Token(Token = "0x400A65C")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("NicknameChangeDate")]
    public long NicknameChangeDate;

    [Token(Token = "0x400A65D")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty("GameVersion")]
    public string GameVersion;

    [Token(Token = "0x400A65E")]
    [FieldOffset(Offset = "0x68")]
    [JsonProperty("Type")]
    public EProfileType Type;

    [Token(Token = "0x400A65F")]
    [FieldOffset(Offset = "0x6C")]
    [JsonProperty("HasCoopExtension")]
    public bool HasCoopExtension;

    [Token(Token = "0x400A660")]
    [FieldOffset(Offset = "0x6D")]
    [JsonProperty("HasPveGame")]
    public bool HasPveGame;

    [Token(Token = "0x400A661")]
    [FieldOffset(Offset = "0x6E")]
    [JsonProperty("IsStreamerModeAvailable")]
    public bool IsStreamerModeAvailable;

    [Token(Token = "0x400A662")]
    [FieldOffset(Offset = "0x6F")]
    [JsonProperty("SquadInviteRestriction")]
    public bool GroupInviteRestriction;

    [Token(Token = "0x400A663")]
    [FieldOffset(Offset = "0x70")]
    [JsonProperty("Bans")]
    public List<ProfileBanDescriptor> Bans;

    [Token(Token = "0x400A664")]
    [FieldOffset(Offset = "0x78")]
    [JsonProperty("Settings")]
    public ProfileSettings Settings;

    [Token(Token = "0x400A665")]
    [FieldOffset(Offset = "0x80")]
    [JsonProperty("MemberCategory")]
    public EMemberCategory MemberCategory;

    [Token(Token = "0x400A666")]
    [FieldOffset(Offset = "0x84")]
    [JsonProperty("SelectedMemberCategory")]
    public EMemberCategory SelectedMemberCategory;

    [Token(Token = "0x400A667")]
    [FieldOffset(Offset = "0x88")]
    [JsonProperty("Experience")]
    public int Experience;

    [Token(Token = "0x400A668")]
    [FieldOffset(Offset = "0x8C")]
    [JsonProperty("Level")]
    public int Level;

    [Token(Token = "0x400A669")]
    [FieldOffset(Offset = "0x90")]
    [JsonProperty("lockedMoveCommands")]
    public bool LockedMoveCommands;

    [Token(Token = "0x400A66A")]
    [FieldOffset(Offset = "0x98")]
    [JsonIgnore]
    [IgnoreBinarySerialization]
    public string OperatorAccountId;

    [Token(Token = "0x400A66B")]
    [FieldOffset(Offset = "0xA0")]
    [JsonIgnore]
    [IgnoreBinarySerialization]
    public string[] CandidateAccountIds;

    [Token(Token = "0x600BC5F")]
    [Address(RVA = "0x8FAF20", Offset = "0x8F9920", VA = "0x1808FAF20")]
    public ProfileInfoDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC5F token=0x600BC5F RVA=0x8FAF20");
    }

    [Token(Token = "0x600BC60")]
    [Address(RVA = "0x8FB1A0", Offset = "0x8F9BA0", VA = "0x1808FB1A0")]
    public ProfileInfoDescriptor(ProfileInfo profileInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC60 token=0x600BC60 RVA=0x8FB1A0");
    }
}
