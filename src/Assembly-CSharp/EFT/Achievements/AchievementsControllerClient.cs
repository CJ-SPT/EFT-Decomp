// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Achievements;

[Token(Token = "0x20042C2")]
public abstract class AchievementsControllerClient : AchievementsController
{
    [Token(Token = "0x40158A7")]
    [FieldOffset(Offset = "0x68")]
    protected readonly IQuestSession Session;

    [Token(Token = "0x40158A8")]
    [FieldOffset(Offset = "0x70")]
    private readonly IConditionalNotificationManager<Achievement> _notificationManager;

    [Token(Token = "0x601953D")]
    [Address(RVA = "0x1A3FFA0", Offset = "0x1A3E9A0", VA = "0x181A3FFA0")]
    protected AchievementsControllerClient(
        Profile profile,
        InventoryController inventoryController,
        IQuestSession session,
        bool updateAchievements
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601953D token=0x601953D RVA=0x1A3FFA0");
    }

    [Token(Token = "0x601953E")]
    [Address(RVA = "0x1A40140", Offset = "0x1A3EB40", VA = "0x181A40140", Slot = "21")]
    protected override void TryNotifyConditionalStatusChanged(Achievement achievement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601953E token=0x601953E RVA=0x1A40140");
    }

    [Token(Token = "0x601953F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    protected override void TryNotifyConditionChanged(Achievement achievement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601953F token=0x601953F RVA=0x6C2000");
    }

    [Token(Token = "0x6019540")]
    [Address(RVA = "0x1A40210", Offset = "0x1A3EC10", VA = "0x181A40210", Slot = "23")]
    protected override Task TryToInstantComplete(Achievement conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019540 token=0x6019540 RVA=0x1A40210");
    }

    [Token(Token = "0x6019541")]
    [Address(RVA = "0x1A402B0", Offset = "0x1A3ECB0", VA = "0x181A402B0", Slot = "26")]
    public override void SetConditionalStatus(Achievement conditional, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019541 token=0x6019541 RVA=0x1A402B0");
    }
}
