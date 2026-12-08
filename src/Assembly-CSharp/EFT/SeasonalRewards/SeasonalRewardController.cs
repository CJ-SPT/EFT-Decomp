// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.SeasonalRewards;

[Token(Token = "0x2002809")]
public abstract class SeasonalRewardController : ConditionalController<SeasonalReward>
{
    [Token(Token = "0x400E020")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private SeasonalRewardBook SeasonalRewards__BackingField;

    [Token(Token = "0x400E021")]
    [FieldOffset(Offset = "0x68")]
    public readonly IBindableEvent<MongoID> OnRewardClaimed;

    [Token(Token = "0x1700249C")]
    public SeasonalRewardBook SeasonalRewards
    {
        [Token(Token = "0x600FA2A")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FA2A nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SeasonalRewards__BackingField;
        }
        [Token(Token = "0x600FA2B")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA2B token=0x600FA2B RVA=0x7227D0"); }
    }

    [Token(Token = "0x600FA29")]
    [Address(RVA = "0xE77640", Offset = "0xE76040", VA = "0x180E77640")]
    protected SeasonalRewardController(Profile profile, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA29 token=0x600FA29 RVA=0xE77640");
    }

    [Token(Token = "0x600FA2C")]
    [Address(RVA = "0xE77710", Offset = "0xE76110", VA = "0x180E77710", Slot = "25")]
    protected override ConditionalBook<SeasonalReward> CreateConditionalList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA2C token=0x600FA2C RVA=0xE77710");
    }

    [Token(Token = "0x600FA2D")]
    [Address(RVA = "0xE77830", Offset = "0xE76230", VA = "0x180E77830", Slot = "27")]
    public override OperationResult<ConditionalFinishResult<SeasonalReward>> ApplyReward(
        SeasonalReward conditional,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA2D token=0x600FA2D RVA=0xE77830");
    }

    [Token(Token = "0x600FA2E")]
    [Address(RVA = "0xE779B0", Offset = "0xE763B0", VA = "0x180E779B0")]
    public bool IsClaimed(SeasonalReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA2E token=0x600FA2E RVA=0xE779B0");
    }
}
