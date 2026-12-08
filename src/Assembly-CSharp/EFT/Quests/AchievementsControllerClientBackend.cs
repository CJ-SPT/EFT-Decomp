// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.Achievements;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x200427D")]
public sealed class AchievementsControllerClientBackend : AchievementsControllerClient
{
    [Token(Token = "0x40157B8")]
    [FieldOffset(Offset = "0x78")]
    private readonly QuestController _questController;

    [Token(Token = "0x40157B9")]
    [FieldOffset(Offset = "0x80")]
    private readonly QuestBook _questBook;

    [Token(Token = "0x40157BA")]
    [FieldOffset(Offset = "0x88")]
    private readonly IQuestSession _session;

    [Token(Token = "0x40157BB")]
    [FieldOffset(Offset = "0x90")]
    private ConditionsConnectorsManagerClientBackend<Achievement> _conditionsConnectorsManagerClientBackend;

    [Token(Token = "0x17003F1A")]
    public ConditionsConnectorsManagerClientBackend<Achievement> ConditionsConnectorsManagerClientBackend
    {
        [Token(Token = "0x6019401")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x06019401 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._conditionsConnectorsManagerClientBackend;
        }
        [Token(Token = "0x6019402")]
        [Address(RVA = "0x1A0A960", Offset = "0x1A09360", VA = "0x181A0A960")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019402 token=0x6019402 RVA=0x1A0A960"); }
    }

    [Token(Token = "0x6019403")]
    [Address(RVA = "0x1A0AA50", Offset = "0x1A09450", VA = "0x181A0AA50")]
    public AchievementsControllerClientBackend(
        Profile profile,
        InventoryController inventoryController,
        QuestController questController,
        IQuestSession session,
        bool updateAchievements = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019403 token=0x6019403 RVA=0x1A0AA50");
    }

    [Token(Token = "0x6019404")]
    [Address(RVA = "0x1A0ACB0", Offset = "0x1A096B0", VA = "0x181A0ACB0")]
    private void AchievementUnlockedHandler(string achievementId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019404 token=0x6019404 RVA=0x1A0ACB0");
    }

    [Token(Token = "0x6019405")]
    [Address(RVA = "0x1A0ACD0", Offset = "0x1A096D0", VA = "0x181A0ACD0", Slot = "20")]
    protected override void InitConditionsConnectorsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019405 token=0x6019405 RVA=0x1A0ACD0");
    }

    [Token(Token = "0x6019406")]
    [Address(RVA = "0x1A0AE90", Offset = "0x1A09890", VA = "0x181A0AE90", Slot = "27")]
    public override OperationResult<ConditionalFinishResult<Achievement>> ApplyReward(
        Achievement conditional,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019406 token=0x6019406 RVA=0x1A0AE90");
    }

    [Token(Token = "0x6019407")]
    [Address(RVA = "0x1A0B010", Offset = "0x1A09A10", VA = "0x181A0B010", Slot = "24")]
    protected override void AddQuestNote(Achievement conditional, Condition condition, QuestNoteTemplate noteTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019407 token=0x6019407 RVA=0x1A0B010");
    }

    [Token(Token = "0x6019408")]
    [Address(RVA = "0x1A0B190", Offset = "0x1A09B90", VA = "0x181A0B190", Slot = "37")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019408 token=0x6019408 RVA=0x1A0B190");
    }
}
