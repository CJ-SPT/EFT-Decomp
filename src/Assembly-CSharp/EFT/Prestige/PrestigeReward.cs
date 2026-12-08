// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT.Prestige;

[Token(Token = "0x2002817")]
public sealed class PrestigeReward : QuestReward
{
    [Token(Token = "0x2002818")]
    public readonly struct PrestigeRewardExtraData
    {
        [Token(Token = "0x400E042")]
        [FieldOffset(Offset = "0x0")]
        [JsonProperty("image")]
        public readonly string IconUrl;

        [Token(Token = "0x400E043")]
        [FieldOffset(Offset = "0x8")]
        [JsonProperty("bigImage")]
        public readonly string ImageUrl;

        [Token(Token = "0x400E044")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("isBigImage")]
        public readonly bool IsBigImage;

        [Token(Token = "0x600FA83")]
        [Address(RVA = "0xE7CA40", Offset = "0xE7B440", VA = "0x180E7CA40")]
        [JsonConstructor]
        public PrestigeRewardExtraData(
            [JsonProperty("image")] string iconUrl,
            [JsonProperty("bigImage")] string imageUrl,
            [JsonProperty("isBigImage")] bool isBigImage
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA83 token=0x600FA83 RVA=0xE7CA40");
        }
    }

    [Token(Token = "0x2002819")]
    [Flags]
    public enum ERewardGameMode
    {
        [Token(Token = "0x400E046")]
        [JsonEnumName("regular")]
        EFT_PvP = 1,

        [Token(Token = "0x400E047")]
        [JsonEnumName("pve")]
        EFT_PvE = 2,

        [Token(Token = "0x400E048")]
        [JsonEnumName("arena")]
        Arena = 4,

        [Token(Token = "0x400E049")]
        [JsonEnumName("pvp-season")]
        Season = 8,
    }

    [Token(Token = "0x400E03C")]
    [FieldOffset(Offset = "0x60")]
    [JsonIgnore]
    public readonly ERewardGameMode GameMode;

    [Token(Token = "0x400E03D")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private ImageData Icon__BackingField;

    [Token(Token = "0x400E03E")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private ImageData Image__BackingField;

    [Token(Token = "0x400E03F")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private bool IsBigImage__BackingField;

    [Token(Token = "0x400E040")]
    [FieldOffset(Offset = "0x80")]
    private PrestigeRewardExtraData _extraDataValue;

    [Token(Token = "0x400E041")]
    [FieldOffset(Offset = "0x98")]
    [JsonProperty("gameMode")]
    private readonly ERewardGameMode[] _gameModes;

    [Token(Token = "0x170024AF")]
    [JsonIgnore]
    public ImageData Icon
    {
        [Token(Token = "0x600FA79")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FA79 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Icon__BackingField;
        }
        [Token(Token = "0x600FA7A")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA7A token=0x600FA7A RVA=0x722840"); }
    }

    [Token(Token = "0x170024B0")]
    [JsonIgnore]
    public ImageData Image
    {
        [Token(Token = "0x600FA7B")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FA7B nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Image__BackingField;
        }
        [Token(Token = "0x600FA7C")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA7C token=0x600FA7C RVA=0x7228A0"); }
    }

    [Token(Token = "0x170024B1")]
    [JsonIgnore]
    public bool IsBigImage
    {
        [Token(Token = "0x600FA7D")]
        [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FA7D nativeRVA=0xA8CCC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBigImage__BackingField;
        }
        [Token(Token = "0x600FA7E")]
        [Address(RVA = "0xA8CCD0", Offset = "0xA8B6D0", VA = "0x180A8CCD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600FA7E nativeRVA=0xA8CCD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsBigImage__BackingField = value;
        }
    }

    [Token(Token = "0x170024B2")]
    [JsonProperty("illustrationConfig")]
    private PrestigeRewardExtraData ExtraData
    {
        [Token(Token = "0x600FA7F")]
        [Address(RVA = "0xE7C1A0", Offset = "0xE7ABA0", VA = "0x180E7C1A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA7F token=0x600FA7F RVA=0xE7C1A0"); }
        [Token(Token = "0x600FA80")]
        [Address(RVA = "0xE7C1C0", Offset = "0xE7ABC0", VA = "0x180E7C1C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA80 token=0x600FA80 RVA=0xE7C1C0"); }
    }

    [Token(Token = "0x600FA81")]
    [Address(RVA = "0xE7C3F0", Offset = "0xE7ADF0", VA = "0x180E7C3F0")]
    [JsonConstructor]
    public PrestigeReward(
        [JsonProperty("type")] ERewardType type,
        [JsonProperty("gameMode")] ERewardGameMode[] gameModes,
        [JsonProperty("illustrationConfig")] PrestigeRewardExtraData extraData,
        [JsonProperty("target")] string target,
        [JsonProperty("traderId")] string traderId,
        [JsonProperty("loyaltyLevel")] int loyaltyLevel,
        [JsonProperty("value")] float value,
        [JsonProperty("findInRaid")] bool findInRaid,
        [JsonProperty("items")] FlatItem[] items,
        [JsonProperty("unknown")] bool unknown
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA81 token=0x600FA81 RVA=0xE7C3F0");
    }

    [Token(Token = "0x600FA82")]
    [Address(RVA = "0xE7C6F0", Offset = "0xE7B0F0", VA = "0x180E7C6F0")]
    public EPlayerSide GetRewardSide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA82 token=0x600FA82 RVA=0xE7C6F0");
    }
}
