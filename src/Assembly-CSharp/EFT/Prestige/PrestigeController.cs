// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Prestige;

[Token(Token = "0x2002814")]
public abstract class PrestigeController : ConditionalController<PrestigeLevel>
{
    [Token(Token = "0x170024A2")]
    public abstract bool CanUpgrade
    {
        [Token(Token = "0x600FA5C")]
        get;
    }

    [Token(Token = "0x170024A3")]
    public PrestigeLevel NextPrestigeLevel
    {
        [Token(Token = "0x600FA5D")]
        [Address(RVA = "0xE7A800", Offset = "0xE79200", VA = "0x180E7A800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA5D token=0x600FA5D RVA=0xE7A800"); }
    }

    [Token(Token = "0x170024A4")]
    private PrestigeTemplate NextLevelPrestigeTemplate
    {
        [Token(Token = "0x600FA5E")]
        [Address(RVA = "0xE7A9C0", Offset = "0xE793C0", VA = "0x180E7A9C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA5E token=0x600FA5E RVA=0xE7A9C0"); }
    }

    [Token(Token = "0x600FA5B")]
    [Address(RVA = "0xE7A7A0", Offset = "0xE791A0", VA = "0x180E7A7A0")]
    protected PrestigeController(Profile profile, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA5B token=0x600FA5B RVA=0xE7A7A0");
    }

    [Token(Token = "0x600FA5F")]
    [Address(RVA = "0xE7AB80", Offset = "0xE79580", VA = "0x180E7AB80", Slot = "30")]
    protected override void OnConditionValueChanged(PrestigeLevel prestige, EQuestStatus status, Condition condition, bool notify = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA5F token=0x600FA5F RVA=0xE7AB80");
    }

    [Token(Token = "0x600FA60")]
    [Address(RVA = "0xE7AD80", Offset = "0xE79780", VA = "0x180E7AD80", Slot = "25")]
    protected override ConditionalBook<PrestigeLevel> CreateConditionalList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA60 token=0x600FA60 RVA=0xE7AD80");
    }

    [Token(Token = "0x600FA61")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    protected override void TryNotifyConditionalStatusChanged(PrestigeLevel conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA61 token=0x600FA61 RVA=0x6C2000");
    }

    [Token(Token = "0x600FA62")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    protected override void TryNotifyConditionChanged(PrestigeLevel achievement)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA62 token=0x600FA62 RVA=0x6C2000");
    }

    [Token(Token = "0x600FA63")]
    [Address(RVA = "0xE7AE40", Offset = "0xE79840", VA = "0x180E7AE40", Slot = "23")]
    protected override Task TryToInstantComplete(PrestigeLevel conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA63 token=0x600FA63 RVA=0xE7AE40");
    }

    [Token(Token = "0x600FA64")]
    [Address(RVA = "0xE7AEE0", Offset = "0xE798E0", VA = "0x180E7AEE0", Slot = "26")]
    public override void SetConditionalStatus(PrestigeLevel conditional, EQuestStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA64 token=0x600FA64 RVA=0xE7AEE0");
    }

    [Token(Token = "0x600FA65")]
    [Address(RVA = "0xE7AFD0", Offset = "0xE799D0", VA = "0x180E7AFD0", Slot = "27")]
    public override OperationResult<ConditionalFinishResult<PrestigeLevel>> ApplyReward(
        PrestigeLevel conditional,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA65 token=0x600FA65 RVA=0xE7AFD0");
    }

    [Token(Token = "0x600FA66")]
    [Address(RVA = "0xE7B060", Offset = "0xE79A60", VA = "0x180E7B060")]
    private static bool IsCompleted(MongoID templateId, IEnumerable<PrestigeStatusData> completedPrestigeData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA66 token=0x600FA66 RVA=0xE7B060");
    }
}
