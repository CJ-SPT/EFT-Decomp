// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.SeasonalRewards;

[Token(Token = "0x200280F")]
public sealed class SeasonalRewardControllerClientBackend : SeasonalRewardControllerClient
{
    [Token(Token = "0x400E029")]
    [FieldOffset(Offset = "0x80")]
    private readonly QuestBook _questBook;

    [Token(Token = "0x400E02A")]
    [FieldOffset(Offset = "0x88")]
    private ConditionsConnectorsManagerClientBackend<SeasonalReward> _conditionsConnectorsManagerClientBackend;

    [Token(Token = "0x1700249E")]
    public ConditionsConnectorsManagerClientBackend<SeasonalReward> ConditionsConnectorsManagerClientBackend
    {
        [Token(Token = "0x600FA40")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x0600FA40 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._conditionsConnectorsManagerClientBackend;
        }
        [Token(Token = "0x600FA41")]
        [Address(RVA = "0xE78E90", Offset = "0xE77890", VA = "0x180E78E90")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA41 token=0x600FA41 RVA=0xE78E90"); }
    }

    [Token(Token = "0x600FA42")]
    [Address(RVA = "0xE78F80", Offset = "0xE77980", VA = "0x180E78F80")]
    public SeasonalRewardControllerClientBackend(
        Profile profile,
        InventoryController inventoryController,
        QuestBook questBook,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA42 token=0x600FA42 RVA=0xE78F80");
    }

    [Token(Token = "0x600FA43")]
    [Address(RVA = "0xE79030", Offset = "0xE77A30", VA = "0x180E79030", Slot = "20")]
    protected override void InitConditionsConnectorsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA43 token=0x600FA43 RVA=0xE79030");
    }

    [Token(Token = "0x600FA44")]
    [Address(RVA = "0xE791F0", Offset = "0xE77BF0", VA = "0x180E791F0", Slot = "24")]
    protected override void AddQuestNote(SeasonalReward conditional, Condition condition, QuestNoteTemplate noteTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA44 token=0x600FA44 RVA=0xE791F0");
    }
}
