// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.SeasonalRewards;

[Token(Token = "0x2002811")]
public sealed class SeasonalRewardNotificationManager : IConditionalNotificationManager<SeasonalReward>
{
    [Token(Token = "0x400E02D")]
    private const string REWARD_RECEIVED_NOTIFICATION = "UI/Seasonal/RewardReceivedNotification{0}";

    [Token(Token = "0x400E02E")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly IImageLoader ImageLoader__BackingField;

    [Token(Token = "0x170024A1")]
    public IImageLoader ImageLoader
    {
        [Token(Token = "0x600FA4A")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FA4A nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ImageLoader__BackingField;
        }
    }

    [Token(Token = "0x600FA4B")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public SeasonalRewardNotificationManager(IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA4B token=0x600FA4B RVA=0x700780");
    }

    [Token(Token = "0x600FA4C")]
    [Address(RVA = "0xE79610", Offset = "0xE78010", VA = "0x180E79610", Slot = "5")]
    public void NotifyConditionalStatusChanged(SeasonalReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA4C token=0x600FA4C RVA=0xE79610");
    }

    [Token(Token = "0x600FA4D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void NotifyConditionChanged(SeasonalReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA4D token=0x600FA4D RVA=0x6C2000");
    }

    [Token(Token = "0x600FA4E")]
    [Address(RVA = "0xE797C0", Offset = "0xE781C0", VA = "0x180E797C0", Slot = "7")]
    public void NotifyReward(SeasonalReward reward, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA4E token=0x600FA4E RVA=0xE797C0");
    }
}
