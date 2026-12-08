// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Quests;

[Token(Token = "0x20042A0")]
public sealed class QuestControllerClientGame : QuestControllerClient
{
    [Token(Token = "0x4015821")]
    [FieldOffset(Offset = "0xC0")]
    private ConditionsConnectorsManagerQuestClientGame _conditionsConnectorsManagerQuestClientGame;

    [Token(Token = "0x17003F21")]
    public override bool FromServer
    {
        [Token(Token = "0x601948B")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "13")]
        get
        {
            // Reimplemented token=0x0601948B nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003F22")]
    public ConditionsConnectorsManagerQuestClientGame ConditionsConnectorsManagerClientGame
    {
        [Token(Token = "0x601948C")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        get
        {
            // Reimplemented token=0x0601948C nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._conditionsConnectorsManagerQuestClientGame;
        }
        [Token(Token = "0x601948D")]
        [Address(RVA = "0x1A10350", Offset = "0x1A0ED50", VA = "0x181A10350")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601948D token=0x601948D RVA=0x1A10350"); }
    }

    [Token(Token = "0x601948E")]
    [Address(RVA = "0x1A103B0", Offset = "0x1A0EDB0", VA = "0x181A103B0")]
    public QuestControllerClientGame(Profile profile, InventoryController inventoryController, IQuestSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601948E token=0x601948E RVA=0x1A103B0");
    }

    [Token(Token = "0x601948F")]
    [Address(RVA = "0x1A137B0", Offset = "0x1A121B0", VA = "0x181A137B0", Slot = "20")]
    protected override void InitConditionsConnectorsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601948F token=0x601948F RVA=0x1A137B0");
    }

    [Token(Token = "0x6019490")]
    [Address(RVA = "0x1A138D0", Offset = "0x1A122D0", VA = "0x181A138D0", Slot = "45")]
    protected override Task TryInstantFinishQuest(Quest conditional)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019490 token=0x6019490 RVA=0x1A138D0");
    }

    [Token(Token = "0x6019491")]
    [Address(RVA = "0x1A13970", Offset = "0x1A12370", VA = "0x181A13970", Slot = "27")]
    public override OperationResult<ConditionalFinishResult<Quest>> ApplyReward(
        Quest conditional,
        ItemController itemController,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019491 token=0x6019491 RVA=0x1A13970");
    }
}
