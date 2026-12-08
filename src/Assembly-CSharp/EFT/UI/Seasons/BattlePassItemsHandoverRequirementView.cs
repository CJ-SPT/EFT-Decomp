// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.SeasonBP;
using Il2CppDummyDll;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FC9")]
public sealed class BattlePassItemsHandoverRequirementView : BattlePassBaseRewardRequirementView
{
    [Token(Token = "0x4014B2B")]
    [FieldOffset(Offset = "0x90")]
    private int _maxCount;

    [Token(Token = "0x4014B2C")]
    [FieldOffset(Offset = "0x98")]
    private BattlePassReward _reward;

    [Token(Token = "0x17003CCB")]
    protected override string LocalizedText
    {
        [Token(Token = "0x6018548")]
        [Address(RVA = "0x18FCA30", Offset = "0x18FB430", VA = "0x1818FCA30", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018548 token=0x6018548 RVA=0x18FCA30"); }
    }

    [Token(Token = "0x17003CCC")]
    protected override int CurrentCount
    {
        [Token(Token = "0x6018549")]
        [Address(RVA = "0x18FCAD0", Offset = "0x18FB4D0", VA = "0x1818FCAD0", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018549 token=0x6018549 RVA=0x18FCAD0"); }
    }

    [Token(Token = "0x17003CCD")]
    protected override int MaxCount
    {
        [Token(Token = "0x601854A")]
        [Address(RVA = "0x85C030", Offset = "0x85AA30", VA = "0x18085C030", Slot = "21")]
        get
        {
            // Reimplemented token=0x0601854A nativeRVA=0x85C030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxCount;
        }
    }

    [Token(Token = "0x17003CCE")]
    protected override bool ShowCount
    {
        [Token(Token = "0x601854B")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "23")]
        get
        {
            // Reimplemented token=0x0601854B nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003CCF")]
    protected override ERequirementState CurrentState
    {
        [Token(Token = "0x601854C")]
        [Address(RVA = "0x18FCB00", Offset = "0x18FB500", VA = "0x1818FCB00", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601854C token=0x601854C RVA=0x18FCB00"); }
    }

    [Token(Token = "0x601854D")]
    [Address(RVA = "0x18FCB30", Offset = "0x18FB530", VA = "0x1818FCB30")]
    public void Show(BattlePassReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601854D token=0x601854D RVA=0x18FCB30");
    }

    [Token(Token = "0x601854E")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public BattlePassItemsHandoverRequirementView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601854E token=0x601854E RVA=0xBD6320");
    }
}
