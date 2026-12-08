// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using ChatShared;
using EFT;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x2001446")]
[GenerateBinarySerialization]
public sealed class PlayerInfo
{
    [Token(Token = "0x4007B38")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Nickname")]
    public string Nickname;

    [Token(Token = "0x4007B39")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("Side")]
    public EPlayerSide Side;

    [Token(Token = "0x4007B3A")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("Level")]
    public int Level;

    [Token(Token = "0x4007B3B")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("PrestigeLevel")]
    public int PrestigeLevel;

    [Token(Token = "0x4007B3C")]
    [FieldOffset(Offset = "0x24")]
    [JsonProperty("PrestigeGameMode")]
    public EGameMode PrestigeGameMode;

    [Token(Token = "0x4007B3D")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("MemberCategory")]
    public EMemberCategory MemberCategory;

    [Token(Token = "0x4007B3E")]
    [FieldOffset(Offset = "0x2C")]
    [JsonProperty("SelectedMemberCategory")]
    public EMemberCategory SelectedMemberCategory;

    [Token(Token = "0x4007B3F")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("SavageLockTime")]
    public double SavageLockTime;

    [Token(Token = "0x4007B40")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("SavageNickname")]
    public string SavageNickname;

    [Token(Token = "0x4007B41")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("GameVersion")]
    public string GameVersion;

    [Token(Token = "0x4007B42")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("HasCoopExtension")]
    public bool HasCoopExtension;

    [Token(Token = "0x4007B43")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("Health")]
    public Profile.HealthInfo Health;

    [Token(Token = "0x4007B44")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("UnlockedLocations")]
    public HashSet<string> UnlockedLocations;

    [Token(Token = "0x4007B45")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty("TeamGameEditionExpBonus")]
    public float TeamGameEditionExpBonus;

    [Token(Token = "0x17001351")]
    public string CorrectedNickname
    {
        [Token(Token = "0x600832D")]
        [Address(RVA = "0x235CE90", Offset = "0x235B890", VA = "0x18235CE90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600832D token=0x600832D RVA=0x235CE90"); }
    }

    [Token(Token = "0x600832E")]
    [Address(RVA = "0x235CF00", Offset = "0x235B900", VA = "0x18235CF00")]
    public static PlayerInfo GetFromChatMemberInfo(UpdatableChatMember.UpdatableChatMemberInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600832E token=0x600832E RVA=0x235CF00");
    }

    [Token(Token = "0x600832F")]
    [Address(RVA = "0x235D080", Offset = "0x235BA80", VA = "0x18235D080")]
    public static PlayerInfo GetFromProfileDescriptor(ProfileDescriptor profileDescriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600832F token=0x600832F RVA=0x235D080");
    }

    [Token(Token = "0x6008330")]
    [Address(RVA = "0x235D2C0", Offset = "0x235BCC0", VA = "0x18235D2C0")]
    public PlayerInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008330 token=0x6008330 RVA=0x235D2C0");
    }
}
