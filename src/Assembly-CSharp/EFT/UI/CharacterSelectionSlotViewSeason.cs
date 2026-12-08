// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using EFT.SeasonalPerks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003722")]
public sealed class CharacterSelectionSlotViewSeason : CharacterSelectionSlotViewBase
{
    [Token(Token = "0x4011A8D")]
    private const string MODE_TYPE_SEASONAL_KEY = "CharacterSelection/ModeType/Seasonal";

    [Token(Token = "0x4011A8E")]
    [FieldOffset(Offset = "0x1A8")]
    [Header("Seasonal UI References")]
    [SerializeField]
    private DefaultUiButtonNewStyle _seasonInfoButton;

    [Token(Token = "0x4011A8F")]
    [FieldOffset(Offset = "0x1B0")]
    [SerializeField]
    private CharacterSelectionSeasonPanel _seasonPanel;

    [Token(Token = "0x4011A90")]
    [FieldOffset(Offset = "0x1B8")]
    [SerializeField]
    private SeasonRankView _seasonRankView;

    [Token(Token = "0x4011A91")]
    [FieldOffset(Offset = "0x1C0")]
    [SerializeField]
    private RectTransform _infoPanel;

    [Token(Token = "0x4011A92")]
    [FieldOffset(Offset = "0x1C8")]
    [Header("Seasonal Panel Animation")]
    [SerializeField]
    private float _infoPanelClosedY;

    [Token(Token = "0x4011A93")]
    [FieldOffset(Offset = "0x1CC")]
    [SerializeField]
    private float _infoPanelOpenedY;

    [Token(Token = "0x4011A94")]
    [FieldOffset(Offset = "0x1D0")]
    [Header("Seasonal Panel Animation Settings")]
    [SerializeField]
    private float _hoverAnimationDuration;

    [Token(Token = "0x4011A95")]
    [FieldOffset(Offset = "0x1D4")]
    [SerializeField]
    private Ease _hoverAnimationEase;

    [Token(Token = "0x4011A96")]
    [FieldOffset(Offset = "0x1D8")]
    private Tween _hoverTween;

    [Token(Token = "0x4011A97")]
    [FieldOffset(Offset = "0x1E0")]
    private bool _hasSeasonHover;

    [Token(Token = "0x4011A98")]
    [FieldOffset(Offset = "0x1E1")]
    private bool _infoButtonHovered;

    [Token(Token = "0x4011A99")]
    [FieldOffset(Offset = "0x1E8")]
    private SeasonalPerksData _seasonalPerks;

    [Token(Token = "0x4011A9A")]
    [FieldOffset(Offset = "0x1F0")]
    private string _modeTypeText;

    [Token(Token = "0x4011A9B")]
    [FieldOffset(Offset = "0x1F8")]
    private DateTime _seasonEndTimeUtc;

    [Token(Token = "0x4011A9C")]
    [FieldOffset(Offset = "0x200")]
    private DateTime _lastCountdownUpdateUtc;

    [Token(Token = "0x4011A9D")]
    [FieldOffset(Offset = "0x208")]
    private bool _countdownActive;

    [Token(Token = "0x4011A9E")]
    [FieldOffset(Offset = "0x210")]
    [CompilerGenerated]
    private Action m_SeasonInfoRequested;

    [Token(Token = "0x1400042C")]
    public event Action SeasonInfoRequested
    {
        [Token(Token = "0x6015209")]
        [Address(RVA = "0x1476930", Offset = "0x1475330", VA = "0x181476930")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015209 token=0x6015209 RVA=0x1476930"); }
        [Token(Token = "0x601520A")]
        [Address(RVA = "0x1476A30", Offset = "0x1475430", VA = "0x181476A30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601520A token=0x601520A RVA=0x1476A30"); }
    }

    [Token(Token = "0x601520B")]
    [Address(RVA = "0x809D70", Offset = "0x808770", VA = "0x180809D70")]
    public void SetSeasonalPerks(SeasonalPerksData seasonalPerks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601520B token=0x601520B RVA=0x809D70");
    }

    [Token(Token = "0x601520C")]
    [Address(RVA = "0x1476B30", Offset = "0x1475530", VA = "0x181476B30", Slot = "21")]
    protected override void RefreshModeSpecificState(EGameMode gameMode, CharacterSelectionProfileData profileData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601520C token=0x601520C RVA=0x1476B30");
    }

    [Token(Token = "0x601520D")]
    [Address(RVA = "0x1477210", Offset = "0x1475C10", VA = "0x181477210", Slot = "22")]
    protected override void ResetModeSpecificState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601520D token=0x601520D RVA=0x1477210");
    }

    [Token(Token = "0x601520E")]
    [Address(RVA = "0x14773B0", Offset = "0x1475DB0", VA = "0x1814773B0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601520E token=0x601520E RVA=0x14773B0");
    }

    [Token(Token = "0x601520F")]
    [Address(RVA = "0x1477590", Offset = "0x1475F90", VA = "0x181477590")]
    private void SetupSeasonCountdown(CharacterSelectionSeasonInfo seasonInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601520F token=0x601520F RVA=0x1477590");
    }

    [Token(Token = "0x6015210")]
    [Address(RVA = "0x1477750", Offset = "0x1476150", VA = "0x181477750")]
    private void UpdateSeasonCountdown(DateTime now)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015210 token=0x6015210 RVA=0x1477750");
    }

    [Token(Token = "0x6015211")]
    [Address(RVA = "0x14778D0", Offset = "0x14762D0", VA = "0x1814778D0")]
    private static bool TryResolveSeasonEnd(CharacterSelectionSeasonInfo seasonInfo, out DateTime endUtc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015211 token=0x6015211 RVA=0x14778D0");
    }

    [Token(Token = "0x6015212")]
    [Address(RVA = "0x1477B20", Offset = "0x1476520", VA = "0x181477B20", Slot = "23")]
    protected override void RefreshHoverState(bool hovered, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015212 token=0x6015212 RVA=0x1477B20");
    }

    [Token(Token = "0x6015213")]
    [Address(RVA = "0x1477DC0", Offset = "0x14767C0", VA = "0x181477DC0")]
    private void OnSeasonInfoButtonPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015213 token=0x6015213 RVA=0x1477DC0");
    }

    [Token(Token = "0x6015214")]
    [Address(RVA = "0x1477DF0", Offset = "0x14767F0", VA = "0x181477DF0")]
    private void OnSeasonInfoButtonPointerEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015214 token=0x6015214 RVA=0x1477DF0");
    }

    [Token(Token = "0x6015215")]
    [Address(RVA = "0x1477E10", Offset = "0x1476810", VA = "0x181477E10")]
    private void OnSeasonInfoButtonPointerExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015215 token=0x6015215 RVA=0x1477E10");
    }

    [Token(Token = "0x6015216")]
    [Address(RVA = "0x1477E40", Offset = "0x1476840", VA = "0x181477E40")]
    public CharacterSelectionSlotViewSeason()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015216 token=0x6015216 RVA=0x1477E40");
    }
}
