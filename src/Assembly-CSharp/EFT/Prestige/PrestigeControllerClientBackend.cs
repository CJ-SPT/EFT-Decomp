// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Prestige;

[Token(Token = "0x2002825")]
public sealed class PrestigeControllerClientBackend : PrestigeControllerClient
{
    [Token(Token = "0x400E05F")]
    [FieldOffset(Offset = "0x68")]
    private readonly QuestBook _questBook;

    [Token(Token = "0x400E060")]
    [FieldOffset(Offset = "0x70")]
    private ConditionsConnectorsManagerPrestigeClientBackend _conditionsConnectorsManagerPrestigeClientBackend;

    [Token(Token = "0x170024B6")]
    public ConditionsConnectorsManagerPrestigeClientBackend ConditionsConnectorsManagerPrestigeClientBackend
    {
        [Token(Token = "0x600FA98")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x0600FA98 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._conditionsConnectorsManagerPrestigeClientBackend;
        }
        [Token(Token = "0x600FA99")]
        [Address(RVA = "0xE7DE50", Offset = "0xE7C850", VA = "0x180E7DE50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA99 token=0x600FA99 RVA=0xE7DE50"); }
    }

    [Token(Token = "0x170024B7")]
    public override bool CanUpgrade
    {
        [Token(Token = "0x600FA9A")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "38")]
        get
        {
            // Reimplemented token=0x0600FA9A nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x600FA9B")]
    [Address(RVA = "0xE7DF40", Offset = "0xE7C940", VA = "0x180E7DF40")]
    public PrestigeControllerClientBackend(
        Profile profile,
        InventoryController inventoryController,
        QuestBook questBook,
        IQuestSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA9B token=0x600FA9B RVA=0xE7DF40");
    }

    [Token(Token = "0x600FA9C")]
    [Address(RVA = "0xE7DFF0", Offset = "0xE7C9F0", VA = "0x180E7DFF0", Slot = "20")]
    protected override void InitConditionsConnectorsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA9C token=0x600FA9C RVA=0xE7DFF0");
    }

    [Token(Token = "0x600FA9D")]
    [Address(RVA = "0xE7E1A0", Offset = "0xE7CBA0", VA = "0x180E7E1A0", Slot = "24")]
    protected override void AddQuestNote(PrestigeLevel conditional, Condition condition, QuestNoteTemplate noteTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA9D token=0x600FA9D RVA=0xE7E1A0");
    }
}
