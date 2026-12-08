// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003900")]
public class RepairWarningStatusPanel : UIElement
{
    [Token(Token = "0x401253B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private RepairWarningStatus _errorPanelTemplate;

    [Token(Token = "0x401253C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RepairWarningStatus _warningPanelTemplate;

    [Token(Token = "0x401253D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private RepairWarningStatus _infoPanelTemplate;

    [Token(Token = "0x401253E")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private RepairWarningStatus _commonBuffPanelTemplate;

    [Token(Token = "0x401253F")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private RepairWarningStatus _rareBuffPanelTemplate;

    [Token(Token = "0x4012540")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private RectTransform _warningsPlaceholder;

    [Token(Token = "0x4012541")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ConditionCharacteristicsSlider _characteristicsSlider;

    [Token(Token = "0x4012542")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CanvasGroup _repairerParametersPanel;

    [NonSerialized]
    [Token(Token = "0x4012543")]
    [FieldOffset(Offset = "0xB0")]
    public readonly BindableEvent<ERepairStatusWarning?> OnRepairStatusChanged;

    [Token(Token = "0x4012544")]
    [FieldOffset(Offset = "0xB8")]
    private readonly Dictionary<ERepairStatusWarning, RepairWarningStatus> _repairWarnings;

    [Token(Token = "0x4012545")]
    [FieldOffset(Offset = "0xC0")]
    private RepairWarningStatus _maximumDurabilityWarning;

    [Token(Token = "0x4012546")]
    [FieldOffset(Offset = "0xC8")]
    private RepairWarningStatus _buffPossibilityInfo;

    [Token(Token = "0x4012547")]
    [FieldOffset(Offset = "0xD0")]
    private RepairWarningStatus _commonBuff;

    [Token(Token = "0x4012548")]
    [FieldOffset(Offset = "0xD8")]
    private RepairWarningStatus _rareBuff;

    [Token(Token = "0x4012549")]
    [FieldOffset(Offset = "0xE0")]
    private Vector2 _range;

    [Token(Token = "0x17003894")]
    private RepairWarningStatus MaximumDurabilityWarning
    {
        [Token(Token = "0x6015CEE")]
        [Address(RVA = "0x155BF90", Offset = "0x155A990", VA = "0x18155BF90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CEE token=0x6015CEE RVA=0x155BF90"); }
    }

    [Token(Token = "0x17003895")]
    private RepairWarningStatus BuffPossibilityInfo
    {
        [Token(Token = "0x6015CEF")]
        [Address(RVA = "0x155C130", Offset = "0x155AB30", VA = "0x18155C130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CEF token=0x6015CEF RVA=0x155C130"); }
    }

    [Token(Token = "0x17003896")]
    private RepairWarningStatus CommonBuffInfo
    {
        [Token(Token = "0x6015CF0")]
        [Address(RVA = "0x155C2D0", Offset = "0x155ACD0", VA = "0x18155C2D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CF0 token=0x6015CF0 RVA=0x155C2D0"); }
    }

    [Token(Token = "0x17003897")]
    private RepairWarningStatus RareBuffInfo
    {
        [Token(Token = "0x6015CF1")]
        [Address(RVA = "0x155C470", Offset = "0x155AE70", VA = "0x18155C470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CF1 token=0x6015CF1 RVA=0x155C470"); }
    }

    [Token(Token = "0x6015CF2")]
    [Address(RVA = "0x155C610", Offset = "0x155B010", VA = "0x18155C610")]
    public void ShowDurabilityWarning(float percent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CF2 token=0x6015CF2 RVA=0x155C610");
    }

    [Token(Token = "0x6015CF3")]
    [Address(RVA = "0x155C7D0", Offset = "0x155B1D0", VA = "0x18155C7D0")]
    public void ShowBuffPossibilityInfo(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CF3 token=0x6015CF3 RVA=0x155C7D0");
    }

    [Token(Token = "0x6015CF4")]
    [Address(RVA = "0x155C900", Offset = "0x155B300", VA = "0x18155C900")]
    public void ShowCommonBuffInfo(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CF4 token=0x6015CF4 RVA=0x155C900");
    }

    [Token(Token = "0x6015CF5")]
    [Address(RVA = "0x155CA30", Offset = "0x155B430", VA = "0x18155CA30")]
    public void ShowRareBuffInfo(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CF5 token=0x6015CF5 RVA=0x155CA30");
    }

    [Token(Token = "0x6015CF6")]
    [Address(RVA = "0x155CB60", Offset = "0x155B560", VA = "0x18155CB60")]
    public void SetCriticalCondition(ERepairStatusWarning repairStatus, bool hasError, bool isWarningPanelVisible = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CF6 token=0x6015CF6 RVA=0x155CB60");
    }

    [Token(Token = "0x6015CF7")]
    [Address(RVA = "0x155D0F0", Offset = "0x155BAF0", VA = "0x18155D0F0")]
    private void SetCanvasGroupActive(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CF7 token=0x6015CF7 RVA=0x155D0F0");
    }

    [Token(Token = "0x6015CF8")]
    [Address(RVA = "0x155D150", Offset = "0x155BB50", VA = "0x18155D150")]
    public void UpdateDegradationPrediction(Vector2 range)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CF8 token=0x6015CF8 RVA=0x155D150");
    }

    [Token(Token = "0x6015CF9")]
    [Address(RVA = "0x155D160", Offset = "0x155BB60", VA = "0x18155D160")]
    public RepairWarningStatusPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015CF9 token=0x6015CF9 RVA=0x155D160");
    }
}
