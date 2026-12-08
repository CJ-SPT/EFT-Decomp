// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Prestige;
using EFT.SeasonalRewards;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003A3F")]
public sealed class SeasonRankReward : ISeasonalReward
{
    [Token(Token = "0x4012CEF")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly MongoID Id__BackingField;

    [Token(Token = "0x4012CF0")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly bool Claimed__BackingField;

    [Token(Token = "0x4012CF1")]
    [FieldOffset(Offset = "0x29")]
    [CompilerGenerated]
    private readonly bool Locked__BackingField;

    [Token(Token = "0x4012CF2")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly ImageData Icon__BackingField;

    [Token(Token = "0x4012CF3")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly ImageData Image__BackingField;

    [Token(Token = "0x4012CF4")]
    [FieldOffset(Offset = "0x40")]
    private readonly SeasonRankRewardData _template;

    [Token(Token = "0x4012CF5")]
    [FieldOffset(Offset = "0x48")]
    private EPlayerSide? _sides;

    [Token(Token = "0x17003974")]
    public MongoID Id
    {
        [Token(Token = "0x601645E")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601645E token=0x601645E RVA=0x7FA000"); }
    }

    [Token(Token = "0x17003975")]
    public bool Claimed
    {
        [Token(Token = "0x601645F")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601645F nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Claimed__BackingField;
        }
    }

    [Token(Token = "0x17003976")]
    public bool Locked
    {
        [Token(Token = "0x6016460")]
        [Address(RVA = "0xD45950", Offset = "0xD44350", VA = "0x180D45950")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016460 nativeRVA=0xD45950.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Locked__BackingField;
        }
    }

    [Token(Token = "0x17003977")]
    public ImageData Icon
    {
        [Token(Token = "0x6016461")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016461 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Icon__BackingField;
        }
    }

    [Token(Token = "0x17003978")]
    public ImageData Image
    {
        [Token(Token = "0x6016462")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06016462 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Image__BackingField;
        }
    }

    [Token(Token = "0x17003979")]
    public string NameLocalizationKey
    {
        [Token(Token = "0x6016463")]
        [Address(RVA = "0x161A8B0", Offset = "0x16192B0", VA = "0x18161A8B0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016463 token=0x6016463 RVA=0x161A8B0"); }
    }

    [Token(Token = "0x1700397A")]
    public RewardLocation Location
    {
        [Token(Token = "0x6016464")]
        [Address(RVA = "0x161A970", Offset = "0x1619370", VA = "0x18161A970", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016464 token=0x6016464 RVA=0x161A970"); }
    }

    [Token(Token = "0x1700397B")]
    public PrestigeReward PrestigeReward
    {
        [Token(Token = "0x6016465")]
        [Address(RVA = "0x161A9A0", Offset = "0x16193A0", VA = "0x18161A9A0", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016465 token=0x6016465 RVA=0x161A9A0"); }
    }

    [Token(Token = "0x1700397C")]
    public EPlayerSide Sides
    {
        [Token(Token = "0x6016466")]
        [Address(RVA = "0x161A9C0", Offset = "0x16193C0", VA = "0x18161A9C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016466 token=0x6016466 RVA=0x161A9C0"); }
    }

    [Token(Token = "0x6016467")]
    [Address(RVA = "0x161AA80", Offset = "0x1619480", VA = "0x18161AA80")]
    public SeasonRankReward(SeasonRankRewardData template, bool claimed, bool locked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016467 token=0x6016467 RVA=0x161AA80");
    }

    [Token(Token = "0x6016468")]
    [Address(RVA = "0x161AD40", Offset = "0x1619740", VA = "0x18161AD40")]
    public SeasonRankReward Copy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016468 token=0x6016468 RVA=0x161AD40");
    }
}
