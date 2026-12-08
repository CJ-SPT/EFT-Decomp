// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.SeasonalRewards;

[Token(Token = "0x2002810")]
public sealed class SeasonalRewardControllerClientGame : SeasonalRewardControllerClient
{
    [Token(Token = "0x400E02B")]
    [FieldOffset(Offset = "0x80")]
    private readonly QuestBook _questBook;

    [Token(Token = "0x400E02C")]
    [FieldOffset(Offset = "0x88")]
    private ConditionsConnectorsManagerClientGame<SeasonalReward> _conditionsConnectorsManagerClientGame;

    [Token(Token = "0x1700249F")]
    public ConditionsConnectorsManagerClientGame<SeasonalReward> ConditionsConnectorsManagerClientGame
    {
        [Token(Token = "0x600FA45")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x0600FA45 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._conditionsConnectorsManagerClientGame;
        }
        [Token(Token = "0x600FA46")]
        [Address(RVA = "0xE79370", Offset = "0xE77D70", VA = "0x180E79370")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA46 token=0x600FA46 RVA=0xE79370"); }
    }

    [Token(Token = "0x170024A0")]
    public override bool FromServer
    {
        [Token(Token = "0x600FA47")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "13")]
        get
        {
            // Reimplemented token=0x0600FA47 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x600FA48")]
    [Address(RVA = "0xE78F80", Offset = "0xE77980", VA = "0x180E78F80")]
    public SeasonalRewardControllerClientGame(
        Profile profile,
        InventoryController inventoryController,
        QuestBook questBook,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA48 token=0x600FA48 RVA=0xE78F80");
    }

    [Token(Token = "0x600FA49")]
    [Address(RVA = "0xE79460", Offset = "0xE77E60", VA = "0x180E79460", Slot = "20")]
    protected override void InitConditionsConnectorsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA49 token=0x600FA49 RVA=0xE79460");
    }
}
