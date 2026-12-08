// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI;

[Token(Token = "0x2003C00")]
public sealed class TraderPanel : UIElement
{
    [Token(Token = "0x4013637")]
    private const double INTERVAL_SECONDS = 1.0;

    [Token(Token = "0x4013638")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CustomTextMeshProUGUI _nickName;

    [Token(Token = "0x4013639")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RankPanel _rankPanel;

    [Token(Token = "0x401363A")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _questionMark;

    [Token(Token = "0x401363B")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _newTraderLabel;

    [Token(Token = "0x401363C")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TraderAvatar _traderAvatar;

    [Token(Token = "0x401363D")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private CustomTextMeshProUGUI _standing;

    [Token(Token = "0x401363E")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CustomTextMeshProUGUI _timeLeft;

    [Token(Token = "0x401363F")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TraderHoverPanel _proceedPanel;

    [Token(Token = "0x4013640")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CanvasGroup _baseInfoGroup;

    [Token(Token = "0x4013641")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _detailsGroup;

    [Token(Token = "0x4013642")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private GameObject _hiddenGroup;

    [Token(Token = "0x4013643")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GameObject _timeGroup;

    [Token(Token = "0x4013644")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _restockedGroup;

    [Token(Token = "0x4013645")]
    [FieldOffset(Offset = "0xD8")]
    private TraderTooltip _tooltip;

    [Token(Token = "0x4013646")]
    [FieldOffset(Offset = "0xE0")]
    private DateTime _lastTimerUpdate;

    [Token(Token = "0x4013647")]
    [FieldOffset(Offset = "0xE8")]
    private Profile.TraderInfo _traderInfo;

    [Token(Token = "0x4013648")]
    [FieldOffset(Offset = "0xF0")]
    private Action _onBarterSelected;

    [Token(Token = "0x17003A16")]
    public string TraderId
    {
        [Token(Token = "0x6016D42")]
        [Address(RVA = "0x16E66F0", Offset = "0x16E50F0", VA = "0x1816E66F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D42 token=0x6016D42 RVA=0x16E66F0"); }
    }

    [Token(Token = "0x6016D43")]
    [Address(RVA = "0x16E6720", Offset = "0x16E5120", VA = "0x1816E6720")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D43 token=0x6016D43 RVA=0x16E6720");
    }

    [Token(Token = "0x6016D44")]
    [Address(RVA = "0x16E6830", Offset = "0x16E5230", VA = "0x1816E6830")]
    public void Show(
        Profile.TraderInfo trader,
        QuestController quests,
        TraderTooltip tooltip,
        bool traderHasDialogue,
        Action onBarterSelected
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D44 token=0x6016D44 RVA=0x16E6830");
    }

    [Token(Token = "0x6016D45")]
    [Address(RVA = "0x16E6C40", Offset = "0x16E5640", VA = "0x1816E6C40")]
    public void SelectBarter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D45 token=0x6016D45 RVA=0x16E6C40");
    }

    [Token(Token = "0x6016D46")]
    [Address(RVA = "0x16E6C70", Offset = "0x16E5670", VA = "0x1816E6C70")]
    private void UpdateTraderInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D46 token=0x6016D46 RVA=0x16E6C70");
    }

    [Token(Token = "0x6016D47")]
    [Address(RVA = "0x16E6FE0", Offset = "0x16E59E0", VA = "0x1816E6FE0")]
    private void UpdateStanding()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D47 token=0x6016D47 RVA=0x16E6FE0");
    }

    [Token(Token = "0x6016D48")]
    [Address(RVA = "0x16E7120", Offset = "0x16E5B20", VA = "0x1816E7120")]
    private void UpdateLoyalty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D48 token=0x6016D48 RVA=0x16E7120");
    }

    [Token(Token = "0x6016D49")]
    [Address(RVA = "0x16E7260", Offset = "0x16E5C60", VA = "0x1816E7260")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D49 token=0x6016D49 RVA=0x16E7260");
    }

    [Token(Token = "0x6016D4A")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public TraderPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D4A token=0x6016D4A RVA=0xBD6320");
    }

    [Token(Token = "0x6016D4B")]
    [Address(RVA = "0x16E7540", Offset = "0x16E5F40", VA = "0x1816E7540")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__20_0(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D4B token=0x6016D4B RVA=0x16E7540");
    }

    [Token(Token = "0x6016D4C")]
    [Address(RVA = "0x16E7570", Offset = "0x16E5F70", VA = "0x1816E7570")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__20_1(PointerEventData _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D4C token=0x6016D4C RVA=0x16E7570");
    }

    [Token(Token = "0x6016D4D")]
    [Address(RVA = "0x16E6C40", Offset = "0x16E5640", VA = "0x1816E6C40")]
    [CompilerGenerated]
    private void _003CShow_003Eb__21_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D4D token=0x6016D4D RVA=0x16E6C40");
    }

    [Token(Token = "0x6016D4E")]
    [Address(RVA = "0x16E75B0", Offset = "0x16E5FB0", VA = "0x1816E75B0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__21_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D4E token=0x6016D4E RVA=0x16E75B0");
    }

    [Token(Token = "0x6016D4F")]
    [Address(RVA = "0x16E7650", Offset = "0x16E6050", VA = "0x1816E7650")]
    [CompilerGenerated]
    private void _003CShow_003Eb__21_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016D4F token=0x6016D4F RVA=0x16E7650");
    }
}
