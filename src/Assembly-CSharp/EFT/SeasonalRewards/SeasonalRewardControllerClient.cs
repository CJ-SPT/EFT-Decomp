// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.SeasonalRewards;

[Token(Token = "0x200280E")]
public abstract class SeasonalRewardControllerClient : SeasonalRewardController
{
    [Token(Token = "0x400E027")]
    [FieldOffset(Offset = "0x70")]
    protected readonly IEftSession Session;

    [Token(Token = "0x400E028")]
    [FieldOffset(Offset = "0x78")]
    private readonly IConditionalNotificationManager<SeasonalReward> _notificationManager;

    [Token(Token = "0x600FA3A")]
    [Address(RVA = "0xE788D0", Offset = "0xE772D0", VA = "0x180E788D0")]
    protected SeasonalRewardControllerClient(Profile profile, InventoryController inventoryController, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA3A token=0x600FA3A RVA=0xE788D0");
    }

    [Token(Token = "0x600FA3B")]
    [Address(RVA = "0xE78AE0", Offset = "0xE774E0", VA = "0x180E78AE0", Slot = "21")]
    protected override void TryNotifyConditionalStatusChanged(SeasonalReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA3B token=0x600FA3B RVA=0xE78AE0");
    }

    [Token(Token = "0x600FA3C")]
    [Address(RVA = "0xE78B40", Offset = "0xE77540", VA = "0x180E78B40", Slot = "22")]
    protected override void TryNotifyConditionChanged(SeasonalReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA3C token=0x600FA3C RVA=0xE78B40");
    }

    [Token(Token = "0x600FA3D")]
    [Address(RVA = "0xE78BA0", Offset = "0xE775A0", VA = "0x180E78BA0", Slot = "23")]
    protected override Task TryToInstantComplete(SeasonalReward conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA3D token=0x600FA3D RVA=0xE78BA0");
    }

    [Token(Token = "0x600FA3E")]
    [Address(RVA = "0xE78C40", Offset = "0xE77640", VA = "0x180E78C40", Slot = "26")]
    public override void SetConditionalStatus(SeasonalReward conditional, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA3E token=0x600FA3E RVA=0xE78C40");
    }

    [Token(Token = "0x600FA3F")]
    [Address(RVA = "0xE78D30", Offset = "0xE77730", VA = "0x180E78D30", Slot = "31")]
    protected override void NotifyRewards(SeasonalReward reward, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA3F token=0x600FA3F RVA=0xE78D30");
    }
}
