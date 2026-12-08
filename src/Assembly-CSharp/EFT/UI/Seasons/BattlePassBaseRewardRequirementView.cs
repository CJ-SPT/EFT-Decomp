// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.SeasonBP;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FE3")]
public abstract class BattlePassBaseRewardRequirementView : UIElement
{
    [Token(Token = "0x2003FE4")]
    protected enum ERequirementState
    {
        [Token(Token = "0x4014BBD")]
        Disabled,

        [Token(Token = "0x4014BBE")]
        Active,

        [Token(Token = "0x4014BBF")]
        Complete,
    }

    [Token(Token = "0x4014BB8")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _checkbox;

    [Token(Token = "0x4014BB9")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TMP_Text _descriptionField;

    [Token(Token = "0x4014BBA")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TMP_Text _countField;

    [Token(Token = "0x4014BBB")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x17003CD4")]
    protected abstract string LocalizedText
    {
        [Token(Token = "0x60185AE")]
        get;
    }

    [Token(Token = "0x17003CD5")]
    protected abstract int CurrentCount
    {
        [Token(Token = "0x60185AF")]
        get;
    }

    [Token(Token = "0x17003CD6")]
    protected abstract int MaxCount
    {
        [Token(Token = "0x60185B0")]
        get;
    }

    [Token(Token = "0x17003CD7")]
    protected abstract ERequirementState CurrentState
    {
        [Token(Token = "0x60185B1")]
        get;
    }

    [Token(Token = "0x17003CD8")]
    protected virtual bool ShowCount
    {
        [Token(Token = "0x60185B2")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "23")]
        get
        {
            // Reimplemented token=0x060185B2 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x60185B3")]
    [Address(RVA = "0x1909330", Offset = "0x1907D30", VA = "0x181909330")]
    protected void Show(BattlePass battlePass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185B3 token=0x60185B3 RVA=0x1909330");
    }

    [Token(Token = "0x60185B4")]
    [Address(RVA = "0x19094C0", Offset = "0x1907EC0", VA = "0x1819094C0", Slot = "24")]
    protected virtual void RewardClaimedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185B4 token=0x60185B4 RVA=0x19094C0");
    }

    [Token(Token = "0x60185B5")]
    [Address(RVA = "0x19094D0", Offset = "0x1907ED0", VA = "0x1819094D0")]
    protected void UpdateState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185B5 token=0x60185B5 RVA=0x19094D0");
    }

    [Token(Token = "0x60185B6")]
    [Address(RVA = "0x1909550", Offset = "0x1907F50", VA = "0x181909550")]
    protected void UpdateCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185B6 token=0x60185B6 RVA=0x1909550");
    }

    [Token(Token = "0x60185B7")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    protected BattlePassBaseRewardRequirementView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185B7 token=0x60185B7 RVA=0xBD6320");
    }

    [Token(Token = "0x60185B8")]
    [Address(RVA = "0x19097F0", Offset = "0x19081F0", VA = "0x1819097F0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__15_0(BattlePassReward _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060185B8 token=0x60185B8 RVA=0x19097F0");
    }
}
