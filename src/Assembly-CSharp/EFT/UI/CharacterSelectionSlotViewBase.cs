// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200371D")]
public class CharacterSelectionSlotViewBase : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    [Token(Token = "0x200371E")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4011A6F")]
        [FieldOffset(Offset = "0x0")]
        public static UnityAction _003C0_003E__CloseTooltip;

        [Token(Token = "0x4011A70")]
        [FieldOffset(Offset = "0x8")]
        public static Action _003C1_003E__CloseTooltip;
    }

    [Serializable]
    [Token(Token = "0x200371F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011A71")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011A72")]
        [FieldOffset(Offset = "0x8")]
        public static UnityAction _003C_003E9__63_0;

        [Token(Token = "0x60151FC")]
        [Address(RVA = "0x1475BC0", Offset = "0x14745C0", VA = "0x181475BC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151FC token=0x60151FC RVA=0x1475BC0");
        }

        [Token(Token = "0x60151FD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151FD token=0x60151FD RVA=0x6C2000");
        }

        [Token(Token = "0x60151FE")]
        [Address(RVA = "0x1475C60", Offset = "0x1474660", VA = "0x181475C60")]
        internal void _003CSetupShopUnavailableTooltip_003Eb__63_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151FE token=0x60151FE RVA=0x1475C60");
        }
    }

    [Token(Token = "0x2003720")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0
    {
        [Token(Token = "0x4011A73")]
        [FieldOffset(Offset = "0x10")]
        public CharacterSelectionSlotViewBase _003C_003E4__this;

        [Token(Token = "0x4011A74")]
        [FieldOffset(Offset = "0x18")]
        public bool state;

        [Token(Token = "0x60151FF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151FF token=0x60151FF RVA=0x6C2000");
        }

        [Token(Token = "0x6015200")]
        [Address(RVA = "0x1475CD0", Offset = "0x14746D0", VA = "0x181475CD0")]
        internal void _003CCrossFadeGlow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015200 token=0x6015200 RVA=0x1475CD0");
        }
    }

    [Token(Token = "0x4011A4F")]
    [FieldOffset(Offset = "0x70")]
    [Header("Texts & Info")]
    [SerializeField]
    private TextMeshProUGUI _modeTitle;

    [Token(Token = "0x4011A50")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private TextMeshProUGUI _modeInfo;

    [Token(Token = "0x4011A51")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _modeDescription;

    [Token(Token = "0x4011A52")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private ChatSpecialIcon _profileInfo;

    [Token(Token = "0x4011A53")]
    [FieldOffset(Offset = "0x90")]
    [Header("Visuals & Animations")]
    [SerializeField]
    private Color _TextIdleColor;

    [Token(Token = "0x4011A54")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Color _TextHoverColor;

    [Token(Token = "0x4011A55")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CanvasGroup _glowIdle;

    [Token(Token = "0x4011A56")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CanvasGroup _glowHover;

    [Token(Token = "0x4011A57")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private FrameSequenceAnimator _glowIdleAnimator;

    [Token(Token = "0x4011A58")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private FrameSequenceAnimator _glowHoverAnimator;

    [Token(Token = "0x4011A59")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Image _sideImage;

    [Token(Token = "0x4011A5A")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Sprite _bearBg;

    [Token(Token = "0x4011A5B")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Sprite _usecBg;

    [Token(Token = "0x4011A5C")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private PlayerModelView _playerModelView;

    [Token(Token = "0x4011A5D")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private GameObject _playerPreviewRoot;

    [Token(Token = "0x4011A5E")]
    [FieldOffset(Offset = "0xF8")]
    [Header("Action & State")]
    [SerializeField]
    private DefaultUIButton _actionButton;

    [Token(Token = "0x4011A5F")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private DefaultUIButton _purchaseButton;

    [Token(Token = "0x4011A60")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private GameObject _emptyStateRoot;

    [Token(Token = "0x4011A61")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private CanvasGroup _emptyStateIdle;

    [Token(Token = "0x4011A62")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private CanvasGroup _emptyStateHover;

    [Token(Token = "0x4011A63")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private float _emptyStateCrossFadeDuration;

    [Token(Token = "0x4011A64")]
    [FieldOffset(Offset = "0x128")]
    [Header("Animation Layer")]
    [SerializeField]
    private string _animationLayerName;

    [Token(Token = "0x4011A65")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    private string _hoverAnimationCheckBoxName;

    [Token(Token = "0x4011A66")]
    [FieldOffset(Offset = "0x138")]
    private CharacterSelectionSlotViewModel _viewModel;

    [Token(Token = "0x4011A67")]
    [FieldOffset(Offset = "0x178")]
    private EGameMode _gameMode;

    [Token(Token = "0x4011A68")]
    [FieldOffset(Offset = "0x17C")]
    private bool _previewLoaded;

    [Token(Token = "0x4011A69")]
    [FieldOffset(Offset = "0x17D")]
    private bool _isHovered;

    [Token(Token = "0x4011A6A")]
    [FieldOffset(Offset = "0x180")]
    private Tween _glowCrossFadeTween;

    [Token(Token = "0x4011A6B")]
    [FieldOffset(Offset = "0x188")]
    private Tween _emptyStateCrossFadeTween;

    [Token(Token = "0x4011A6C")]
    [FieldOffset(Offset = "0x190")]
    private CharacterSelectionProfileData _profileData;

    [Token(Token = "0x4011A6D")]
    [FieldOffset(Offset = "0x198")]
    [CompilerGenerated]
    private Action<EGameMode, CharacterSelectionProfileData> m_Selected;

    [Token(Token = "0x4011A6E")]
    [FieldOffset(Offset = "0x1A0")]
    [CompilerGenerated]
    private Action<EGameMode> m_PurchaseRequested;

    [Token(Token = "0x17003754")]
    protected CharacterSelectionProfileData ProfileData
    {
        [Token(Token = "0x60151EF")]
        [Address(RVA = "0x809990", Offset = "0x808390", VA = "0x180809990")]
        get
        {
            // Reimplemented token=0x060151EF nativeRVA=0x809990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._profileData;
        }
    }

    [Token(Token = "0x17003755")]
    protected EGameMode GameMode
    {
        [Token(Token = "0x60151F0")]
        [Address(RVA = "0x10DD5D0", Offset = "0x10DBFD0", VA = "0x1810DD5D0")]
        get
        {
            // Reimplemented token=0x060151F0 nativeRVA=0x10DD5D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._gameMode;
        }
    }

    [Token(Token = "0x17003756")]
    protected bool IsHovered
    {
        [Token(Token = "0x60151F1")]
        [Address(RVA = "0x1475130", Offset = "0x1473B30", VA = "0x181475130")]
        get
        {
            // Reimplemented token=0x060151F1 nativeRVA=0x1475130.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isHovered;
        }
    }

    [Token(Token = "0x17003757")]
    protected TextMeshProUGUI ModeInfo
    {
        [Token(Token = "0x60151F2")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x060151F2 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._modeInfo;
        }
    }

    [Token(Token = "0x1400042A")]
    public event Action<EGameMode, CharacterSelectionProfileData> Selected
    {
        [Token(Token = "0x60151DB")]
        [Address(RVA = "0x14722A0", Offset = "0x1470CA0", VA = "0x1814722A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151DB token=0x60151DB RVA=0x14722A0"); }
        [Token(Token = "0x60151DC")]
        [Address(RVA = "0x14723C0", Offset = "0x1470DC0", VA = "0x1814723C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151DC token=0x60151DC RVA=0x14723C0"); }
    }

    [Token(Token = "0x1400042B")]
    public event Action<EGameMode> PurchaseRequested
    {
        [Token(Token = "0x60151DD")]
        [Address(RVA = "0x14724E0", Offset = "0x1470EE0", VA = "0x1814724E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151DD token=0x60151DD RVA=0x14724E0"); }
        [Token(Token = "0x60151DE")]
        [Address(RVA = "0x1472600", Offset = "0x1471000", VA = "0x181472600")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151DE token=0x60151DE RVA=0x1472600"); }
    }

    [Token(Token = "0x60151DF")]
    [Address(RVA = "0x1472720", Offset = "0x1471120", VA = "0x181472720")]
    public void Show(EGameMode gameMode, CharacterSelectionProfileData profileData, CharacterSelectionSlotViewModel viewModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151DF token=0x60151DF RVA=0x1472720");
    }

    [Token(Token = "0x60151E0")]
    [Address(RVA = "0x1473960", Offset = "0x1472360", VA = "0x181473960")]
    public void SetInteractable(bool interactable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151E0 token=0x60151E0 RVA=0x1473960");
    }

    [Token(Token = "0x60151E1")]
    [Address(RVA = "0x1473B40", Offset = "0x1472540", VA = "0x181473B40", Slot = "19")]
    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151E1 token=0x60151E1 RVA=0x1473B40");
    }

    [Token(Token = "0x60151E2")]
    [Address(RVA = "0x1473C10", Offset = "0x1472610", VA = "0x181473C10", Slot = "20")]
    public void OnPointerExit(PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151E2 token=0x60151E2 RVA=0x1473C10");
    }

    [Token(Token = "0x60151E3")]
    [Address(RVA = "0x1473CF0", Offset = "0x14726F0", VA = "0x181473CF0")]
    private void CrossFadeGlow(bool state, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151E3 token=0x60151E3 RVA=0x1473CF0");
    }

    [Token(Token = "0x60151E4")]
    [Address(RVA = "0x1474360", Offset = "0x1472D60", VA = "0x181474360")]
    private void ApplyGlowAlpha(float idleAlpha, float hoverAlpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151E4 token=0x60151E4 RVA=0x1474360");
    }

    [Token(Token = "0x60151E5")]
    [Address(RVA = "0x1474520", Offset = "0x1472F20", VA = "0x181474520")]
    private void PlayGlowAnimator(bool hover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151E5 token=0x60151E5 RVA=0x1474520");
    }

    [Token(Token = "0x60151E6")]
    [Address(RVA = "0x1474640", Offset = "0x1473040", VA = "0x181474640")]
    private void DescriptionTextColorChange(bool hover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151E6 token=0x60151E6 RVA=0x1474640");
    }

    [Token(Token = "0x60151E7")]
    [Address(RVA = "0x14746D0", Offset = "0x14730D0", VA = "0x1814746D0")]
    private void StopGlowAnimator(bool hover)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151E7 token=0x60151E7 RVA=0x14746D0");
    }

    [Token(Token = "0x60151E8")]
    [Address(RVA = "0x14747B0", Offset = "0x14731B0", VA = "0x1814747B0")]
    private void CrossFadeEmptyState(bool state, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151E8 token=0x60151E8 RVA=0x14747B0");
    }

    [Token(Token = "0x60151E9")]
    [Address(RVA = "0x1474D80", Offset = "0x1473780", VA = "0x181474D80")]
    private void ApplyEmptyStateAlpha(float idleAlpha, float hoverAlpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151E9 token=0x60151E9 RVA=0x1474D80");
    }

    [Token(Token = "0x60151EA")]
    [Address(RVA = "0x1474F40", Offset = "0x1473940", VA = "0x181474F40")]
    private void SetProfileInfoVisible(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151EA token=0x60151EA RVA=0x1474F40");
    }

    [Token(Token = "0x60151EB")]
    [Address(RVA = "0x1475110", Offset = "0x1473B10", VA = "0x181475110")]
    private Sprite GetSideSprite(EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151EB token=0x60151EB RVA=0x1475110");
    }

    [Token(Token = "0x60151EC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    protected virtual void RefreshModeSpecificState(EGameMode gameMode, CharacterSelectionProfileData profileData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151EC token=0x60151EC RVA=0x6C2000");
    }

    [Token(Token = "0x60151ED")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    protected virtual void ResetModeSpecificState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151ED token=0x60151ED RVA=0x6C2000");
    }

    [Token(Token = "0x60151EE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    protected virtual void RefreshHoverState(bool hovered, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151EE token=0x60151EE RVA=0x6C2000");
    }

    [Token(Token = "0x60151F3")]
    [Address(RVA = "0x1473C10", Offset = "0x1472610", VA = "0x181473C10")]
    private void ResetHoverState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151F3 token=0x60151F3 RVA=0x1473C10");
    }

    [Token(Token = "0x60151F4")]
    [Address(RVA = "0x1475140", Offset = "0x1473B40", VA = "0x181475140")]
    private void OnActionButtonPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151F4 token=0x60151F4 RVA=0x1475140");
    }

    [Token(Token = "0x60151F5")]
    [Address(RVA = "0x1475180", Offset = "0x1473B80", VA = "0x181475180")]
    private void OnPurchaseButtonPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151F5 token=0x60151F5 RVA=0x1475180");
    }

    [Token(Token = "0x60151F6")]
    [Address(RVA = "0x14751B0", Offset = "0x1473BB0", VA = "0x1814751B0")]
    private void SetupShopUnavailableTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151F6 token=0x60151F6 RVA=0x14751B0");
    }

    [Token(Token = "0x60151F7")]
    [Address(RVA = "0x1475530", Offset = "0x1473F30", VA = "0x181475530")]
    private void OnPreviewLoadingCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151F7 token=0x60151F7 RVA=0x1475530");
    }

    [Token(Token = "0x60151F8")]
    [Address(RVA = "0x14755D0", Offset = "0x1473FD0", VA = "0x1814755D0")]
    private void ApplyPreviewAnimationState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151F8 token=0x60151F8 RVA=0x14755D0");
    }

    [Token(Token = "0x60151F9")]
    [Address(RVA = "0x1475890", Offset = "0x1474290", VA = "0x181475890", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151F9 token=0x60151F9 RVA=0x1475890");
    }

    [Token(Token = "0x60151FA")]
    [Address(RVA = "0x1475AA0", Offset = "0x14744A0", VA = "0x181475AA0")]
    public CharacterSelectionSlotViewBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151FA token=0x60151FA RVA=0x1475AA0");
    }

    [Token(Token = "0x60151FB")]
    [Address(RVA = "0x1475B60", Offset = "0x1474560", VA = "0x181475B60")]
    [CompilerGenerated]
    private void _003CCrossFadeEmptyState_003Eb__45_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151FB token=0x60151FB RVA=0x1475B60");
    }
}
