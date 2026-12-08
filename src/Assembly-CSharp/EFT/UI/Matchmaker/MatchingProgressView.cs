// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E84")]
public class MatchingProgressView : UIElement
{
    [Token(Token = "0x401434C")]
    private const int SERVER_CHECK_SECONDS = 5;

    [Token(Token = "0x401434D")]
    private const float UPDATE_INTERVAL = 1f;

    [Token(Token = "0x401434E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _progressBar;

    [Token(Token = "0x401434F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private MatchingProgressBarSegmentView _segmentTemplate;

    [Token(Token = "0x4014350")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private CanvasGroup _segmentsRoot;

    [Token(Token = "0x4014351")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _progressBarPlaceHolder;

    [Token(Token = "0x4014352")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _estimateTimeSpinner;

    [Token(Token = "0x4014353")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _warning;

    [Token(Token = "0x4014354")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Sprite _warningSprite;

    [Token(Token = "0x4014355")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private HoverTrigger _warningHoverTrigger;

    [Token(Token = "0x4014356")]
    [FieldOffset(Offset = "0xB0")]
    [Space(10f)]
    [SerializeField]
    private TMP_Text _stageTitle;

    [Token(Token = "0x4014357")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TMP_Text _stageProgress;

    [Token(Token = "0x4014358")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TMP_Text _estimateTimeTitle;

    [Token(Token = "0x4014359")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TMP_Text _loadingOverallTimeTitle;

    [Token(Token = "0x401435A")]
    [FieldOffset(Offset = "0xD0")]
    [Space(10f)]
    [SerializeField]
    private Image _loadingTimeGlow;

    [Token(Token = "0x401435B")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Color _loadingTimeGlowColorDefault;

    [Token(Token = "0x401435C")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Color _loadingTimeGlowColorWarning;

    [Token(Token = "0x401435D")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Color _loadingTimeTextColorDefault;

    [Token(Token = "0x401435E")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private Color _loadingTimeTextColorWarning;

    [Token(Token = "0x401435F")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private Color _estimateTimeTextColorWarning;

    [Token(Token = "0x4014360")]
    [FieldOffset(Offset = "0x128")]
    private List<MatchingProgressBarSegmentView> _segments;

    [Token(Token = "0x4014361")]
    [FieldOffset(Offset = "0x130")]
    private MatchingProgress _matchingProgress;

    [Token(Token = "0x4014362")]
    [FieldOffset(Offset = "0x138")]
    private DateTime _lastUpdateTime;

    [Token(Token = "0x4014363")]
    [FieldOffset(Offset = "0x140")]
    private TimeSpan _lastServerCheck;

    [Token(Token = "0x4014364")]
    [FieldOffset(Offset = "0x148")]
    private EMatchingWarning? _matchingWarningType;

    [Token(Token = "0x4014365")]
    [FieldOffset(Offset = "0x150")]
    private CompoundTooltip _warningTooltip;

    [Token(Token = "0x4014366")]
    [FieldOffset(Offset = "0x158")]
    private List<CompoundTooltipTextBlockInfo> _warningTooltipTextData;

    [Token(Token = "0x4014367")]
    [FieldOffset(Offset = "0x160")]
    private bool _serversLimited;

    [Token(Token = "0x4014368")]
    [FieldOffset(Offset = "0x161")]
    private bool _canUpdateStatus;

    [Token(Token = "0x4014369")]
    [FieldOffset(Offset = "0x164")]
    private int _maxMatchingTimeInSeconds;

    [Token(Token = "0x6017CAD")]
    [Address(RVA = "0x181DB50", Offset = "0x181C550", VA = "0x18181DB50")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CAD token=0x6017CAD RVA=0x181DB50");
    }

    [Token(Token = "0x6017CAE")]
    [Address(RVA = "0x181DD80", Offset = "0x181C780", VA = "0x18181DD80")]
    public void Show(MatchingProgress matchingProgress, int maxMatchingTimeInSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CAE token=0x6017CAE RVA=0x181DD80");
    }

    [Token(Token = "0x6017CAF")]
    [Address(RVA = "0x181DEE0", Offset = "0x181C8E0", VA = "0x18181DEE0")]
    public void SetMatchingProgress(MatchingProgress matchingProgress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CAF token=0x6017CAF RVA=0x181DEE0");
    }

    [Token(Token = "0x6017CB0")]
    [Address(RVA = "0x181DF40", Offset = "0x181C940", VA = "0x18181DF40")]
    private void CreateSegments()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CB0 token=0x6017CB0 RVA=0x181DF40");
    }

    [Token(Token = "0x6017CB1")]
    [Address(RVA = "0x181E5A0", Offset = "0x181CFA0", VA = "0x18181E5A0")]
    public void UpdateTime(ERaidMode raidMode, bool isSearchingForGame, bool serversLimited)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CB1 token=0x6017CB1 RVA=0x181E5A0");
    }

    [Token(Token = "0x6017CB2")]
    [Address(RVA = "0x181E9D0", Offset = "0x181D3D0", VA = "0x18181E9D0")]
    private void UpdateWarningState(bool serversLimited, bool longTimeWaiting, bool delayed, bool isGameLeavingStage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CB2 token=0x6017CB2 RVA=0x181E9D0");
    }

    [Token(Token = "0x6017CB3")]
    [Address(RVA = "0x181EAF0", Offset = "0x181D4F0", VA = "0x18181EAF0")]
    private void UpdateWarningText(EMatchingWarning? matchingWarningType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CB3 token=0x6017CB3 RVA=0x181EAF0");
    }

    [Token(Token = "0x6017CB4")]
    [Address(RVA = "0x181EDF0", Offset = "0x181D7F0", VA = "0x18181EDF0")]
    private void UpdateLoadingTime(TimeSpan passedTime, bool delayed, bool isGameLeaving)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CB4 token=0x6017CB4 RVA=0x181EDF0");
    }

    [Token(Token = "0x6017CB5")]
    [Address(RVA = "0x181F050", Offset = "0x181DA50", VA = "0x18181F050")]
    public void UpdateStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CB5 token=0x6017CB5 RVA=0x181F050");
    }

    [Token(Token = "0x6017CB6")]
    [Address(RVA = "0x181F380", Offset = "0x181DD80", VA = "0x18181F380")]
    private static string GetProgressText(float? currentStageProgress, bool isGameLeavingStage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CB6 token=0x6017CB6 RVA=0x181F380");
    }

    [Token(Token = "0x6017CB7")]
    [Address(RVA = "0x181F4B0", Offset = "0x181DEB0", VA = "0x18181F4B0")]
    private void UpdateEstimateTime(int? estimateTime, bool longTimeWaiting, bool delayed, bool isGameLeaving)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CB7 token=0x6017CB7 RVA=0x181F4B0");
    }

    [Token(Token = "0x6017CB8")]
    [Address(RVA = "0x181F840", Offset = "0x181E240", VA = "0x18181F840")]
    private void SetActiveGroup(int groupIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CB8 token=0x6017CB8 RVA=0x181F840");
    }

    [Token(Token = "0x6017CB9")]
    [Address(RVA = "0x181F930", Offset = "0x181E330", VA = "0x18181F930")]
    public MatchingProgressView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CB9 token=0x6017CB9 RVA=0x181F930");
    }

    [Token(Token = "0x6017CBA")]
    [Address(RVA = "0x181FB10", Offset = "0x181E510", VA = "0x18181FB10")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__30_0(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CBA token=0x6017CBA RVA=0x181FB10");
    }

    [Token(Token = "0x6017CBB")]
    [Address(RVA = "0x181FC50", Offset = "0x181E650", VA = "0x18181FC50")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__30_1(PointerEventData arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CBB token=0x6017CBB RVA=0x181FC50");
    }
}
