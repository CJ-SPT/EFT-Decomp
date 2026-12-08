// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using EFT.SeasonBP;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031BA")]
public sealed class BattlePassClaimRewardOperationResult : BattlePassOperationResult
{
    [Token(Token = "0x40101CF")]
    [FieldOffset(Offset = "0x30")]
    public readonly BattlePassReward Reward;

    [Token(Token = "0x40101D0")]
    [FieldOffset(Offset = "0x38")]
    public readonly int UniversalDocuments;

    [Token(Token = "0x6012DE7")]
    [Address(RVA = "0x11B0420", Offset = "0x11AEE20", VA = "0x1811B0420")]
    public BattlePassClaimRewardOperationResult(
        BattlePassController controller,
        BattlePassReward reward,
        int universalDocuments,
        IEnumerable<IRemoveToNowhereResult> removeResults
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DE7 token=0x6012DE7 RVA=0x11B0420");
    }

    [Token(Token = "0x6012DE8")]
    [Address(RVA = "0x11B04D0", Offset = "0x11AEED0", VA = "0x1811B04D0", Slot = "9")]
    protected override OperationResult ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DE8 token=0x6012DE8 RVA=0x11B04D0");
    }

    [Token(Token = "0x6012DE9")]
    [Address(RVA = "0x11B0600", Offset = "0x11AF000", VA = "0x1811B0600", Slot = "11")]
    public override void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DE9 token=0x6012DE9 RVA=0x11B0600");
    }
}
