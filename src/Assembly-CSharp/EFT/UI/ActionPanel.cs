// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200372B")]
public sealed class ActionPanel : UIInputNode
{
    [Token(Token = "0x200372C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x4011AE6")]
        [FieldOffset(Offset = "0x10")]
        public ActionPanel _003C_003E4__this;

        [Token(Token = "0x4011AE7")]
        [FieldOffset(Offset = "0x18")]
        public AvailableInteractionState interactionState;

        [Token(Token = "0x6015247")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015247 token=0x6015247 RVA=0x6C2000");
        }

        [Token(Token = "0x6015248")]
        [Address(RVA = "0x147CCF0", Offset = "0x147B6F0", VA = "0x18147CCF0")]
        internal InteractionButton _003CAvailableInteractionStateChangedHandler_003Eb__0(InteractionAction arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015248 token=0x6015248 RVA=0x147CCF0");
        }

        [Token(Token = "0x6015249")]
        [Address(RVA = "0xD423F0", Offset = "0xD40DF0", VA = "0x180D423F0")]
        internal Transform _003CAvailableInteractionStateChangedHandler_003Eb__1(InteractionAction arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015249 token=0x6015249 RVA=0xD423F0");
        }

        [Token(Token = "0x601524A")]
        [Address(RVA = "0x147CD10", Offset = "0x147B710", VA = "0x18147CD10")]
        internal void _003CAvailableInteractionStateChangedHandler_003Eb__2(InteractionAction model, InteractionButton view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601524A token=0x601524A RVA=0x147CD10");
        }
    }

    [Token(Token = "0x4011ACB")]
    private const float TRANSITION_SPEED = 5f;

    [Token(Token = "0x4011ACC")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private TextMeshProUGUI _itemName;

    [Token(Token = "0x4011ACD")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GameObject _itemPanel;

    [Token(Token = "0x4011ACE")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _errorPanel;

    [Token(Token = "0x4011ACF")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private TextMeshProUGUI _errorText;

    [Token(Token = "0x4011AD0")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Image _progressBar;

    [Token(Token = "0x4011AD1")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private UIPointer _pointer;

    [Token(Token = "0x4011AD2")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private InteractionButton _interactionButtonTemplate;

    [Token(Token = "0x4011AD3")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private RectTransform _interactionButtonsContainer;

    [Token(Token = "0x4011AD4")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Vector2 _aimingShift;

    [Token(Token = "0x4011AD5")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private QuestPointerCalculationModule _questPointerCalculationModule;

    [Token(Token = "0x4011AD6")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Image _upLeftQuestItemPointer;

    [Token(Token = "0x4011AD7")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Image _upRightQuestItemPointer;

    [Token(Token = "0x4011AD8")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Image _downLeftQuestItemPointer;

    [Token(Token = "0x4011AD9")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Image _downRightQuestItemPointer;

    [Token(Token = "0x4011ADA")]
    [FieldOffset(Offset = "0xF0")]
    private Vector2 _defaultInteractionPosition;

    [Token(Token = "0x4011ADB")]
    [FieldOffset(Offset = "0xF8")]
    private ViewList<InteractionAction, InteractionButton> _viewList;

    [Token(Token = "0x4011ADC")]
    [FieldOffset(Offset = "0x100")]
    private GamePlayerOwner _owner;

    [Token(Token = "0x4011ADD")]
    [FieldOffset(Offset = "0x108")]
    private bool _cursorIsOn;

    [Token(Token = "0x4011ADE")]
    [FieldOffset(Offset = "0x109")]
    private bool _senseIsOn;

    [Token(Token = "0x4011ADF")]
    [FieldOffset(Offset = "0x10C")]
    private float _pointerCurrentAlpha;

    [Token(Token = "0x4011AE0")]
    [FieldOffset(Offset = "0x110")]
    private float _pointerTargetAlpha;

    [Token(Token = "0x4011AE1")]
    [FieldOffset(Offset = "0x114")]
    private bool _showQuestPointer;

    [Token(Token = "0x4011AE2")]
    [FieldOffset(Offset = "0x115")]
    private bool _questPointerIsInvisible;

    [Token(Token = "0x4011AE3")]
    [FieldOffset(Offset = "0x116")]
    private bool _isInit;

    [Token(Token = "0x4011AE4")]
    [FieldOffset(Offset = "0x117")]
    private bool _isAiming;

    [Token(Token = "0x4011AE5")]
    [FieldOffset(Offset = "0x118")]
    private Vector2 _defaultPointerSize;

    [Token(Token = "0x6015230")]
    [Address(RVA = "0x147A880", Offset = "0x1479280", VA = "0x18147A880")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015230 token=0x6015230 RVA=0x147A880");
    }

    [Token(Token = "0x6015231")]
    [Address(RVA = "0x147A9E0", Offset = "0x14793E0", VA = "0x18147A9E0")]
    private void CalculateDefaultPointerImageSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015231 token=0x6015231 RVA=0x147A9E0");
    }

    [Token(Token = "0x6015232")]
    [Address(RVA = "0x147AC10", Offset = "0x1479610", VA = "0x18147AC10")]
    internal void Show(GamePlayerOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015232 token=0x6015232 RVA=0x147AC10");
    }

    [Token(Token = "0x6015233")]
    [Address(RVA = "0x147AFD0", Offset = "0x14799D0", VA = "0x18147AFD0")]
    private void AvailableInteractionStateChangedHandler([CanBeNull] AvailableInteractionState interactionState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015233 token=0x6015233 RVA=0x147AFD0");
    }

    [Token(Token = "0x6015234")]
    [Address(RVA = "0x147B810", Offset = "0x147A210", VA = "0x18147B810")]
    private void AimingChangedHandler(bool isAiming)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015234 token=0x6015234 RVA=0x147B810");
    }

    [Token(Token = "0x6015235")]
    [Address(RVA = "0x147B830", Offset = "0x147A230", VA = "0x18147B830")]
    private void SetInteractionButtonsPosition(bool isDefaultPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015235 token=0x6015235 RVA=0x147B830");
    }

    [Token(Token = "0x6015236")]
    [Address(RVA = "0x147B8B0", Offset = "0x147A2B0", VA = "0x18147B8B0")]
    private void ShowHandCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015236 token=0x6015236 RVA=0x147B8B0");
    }

    [Token(Token = "0x6015237")]
    [Address(RVA = "0x147B920", Offset = "0x147A320", VA = "0x18147B920")]
    private void ShowProhibitCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015237 token=0x6015237 RVA=0x147B920");
    }

    [Token(Token = "0x6015238")]
    [Address(RVA = "0x147B990", Offset = "0x147A390", VA = "0x18147B990")]
    private void HideCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015238 token=0x6015238 RVA=0x147B990");
    }

    [Token(Token = "0x6015239")]
    [Address(RVA = "0x147B9C0", Offset = "0x147A3C0", VA = "0x18147B9C0")]
    public void ShowPointer(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015239 token=0x6015239 RVA=0x147B9C0");
    }

    [Token(Token = "0x601523A")]
    [Address(RVA = "0x147BB20", Offset = "0x147A520", VA = "0x18147BB20")]
    public void UpdateClosestQuestItemPos(bool haveAnyQuestItem, Vector3 nearestQuestItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601523A token=0x601523A RVA=0x147BB20");
    }

    [Token(Token = "0x601523B")]
    [Address(RVA = "0x147BBA0", Offset = "0x147A5A0", VA = "0x18147BBA0")]
    private void ForceHideQuestPointer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601523B token=0x601523B RVA=0x147BBA0");
    }

    [Token(Token = "0x601523C")]
    [Address(RVA = "0x147BC20", Offset = "0x147A620", VA = "0x18147BC20")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601523C token=0x601523C RVA=0x147BC20");
    }

    [Token(Token = "0x601523D")]
    [Address(RVA = "0x147BE70", Offset = "0x147A870", VA = "0x18147BE70")]
    private void UpdatePointerAlpha()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601523D token=0x601523D RVA=0x147BE70");
    }

    [Token(Token = "0x601523E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601523E token=0x601523E RVA=0x6C2000");
    }

    [Token(Token = "0x601523F")]
    [Address(RVA = "0x147BFB0", Offset = "0x147A9B0", VA = "0x18147BFB0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601523F token=0x601523F RVA=0x147BFB0");
    }

    [Token(Token = "0x6015240")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015240 token=0x6015240 RVA=0x6C36F0");
    }

    [Token(Token = "0x6015241")]
    [Address(RVA = "0x147C290", Offset = "0x147AC90", VA = "0x18147C290")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015241 token=0x6015241 RVA=0x147C290");
    }

    [Token(Token = "0x6015242")]
    [Address(RVA = "0x147C6C0", Offset = "0x147B0C0", VA = "0x18147C6C0")]
    public void UpdateQuestItemPointer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015242 token=0x6015242 RVA=0x147C6C0");
    }

    [Token(Token = "0x6015243")]
    [Address(RVA = "0x147C7E0", Offset = "0x147B1E0", VA = "0x18147C7E0")]
    private void ApplyQuestCornerAlphas(float targetUl, float targetUr, float targetDl, float targetDr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015243 token=0x6015243 RVA=0x147C7E0");
    }

    [Token(Token = "0x6015244")]
    [Address(RVA = "0x147CA30", Offset = "0x147B430", VA = "0x18147CA30")]
    public ActionPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015244 token=0x6015244 RVA=0x147CA30");
    }

    [Token(Token = "0x6015245")]
    [Address(RVA = "0x147CA50", Offset = "0x147B450", VA = "0x18147CA50")]
    [CompilerGenerated]
    private void _003CShow_003Eg__OnHandsControllerChanged_007C29_0(
        Player.AbstractHandsController oldValue,
        Player.AbstractHandsController newValue
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015245 token=0x6015245 RVA=0x147CA50");
    }

    [Token(Token = "0x6015246")]
    [Address(RVA = "0x147CC40", Offset = "0x147B640", VA = "0x18147CC40")]
    [CompilerGenerated]
    private void _003CShow_003Eb__29_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015246 token=0x6015246 RVA=0x147CC40");
    }
}
