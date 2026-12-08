// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using EFT.InputSystem;
using EFT.Passcodes;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20039E8")]
public sealed class PasscodeInputPanel : UIScreen
{
    [Token(Token = "0x20039E9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass41_0
    {
        [Token(Token = "0x4012AD1")]
        [FieldOffset(Offset = "0x10")]
        public PasscodeInputPanel _003C_003E4__this;

        [Token(Token = "0x4012AD2")]
        [FieldOffset(Offset = "0x18")]
        public CanvasGroup pulseGroup;

        [Token(Token = "0x4012AD3")]
        [FieldOffset(Offset = "0x20")]
        public bool successful;

        [Token(Token = "0x6016280")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass41_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016280 token=0x6016280 RVA=0x6C2000");
        }

        [Token(Token = "0x6016281")]
        [Address(RVA = "0x15F2380", Offset = "0x15F0D80", VA = "0x1815F2380")]
        internal void _003CStartResultSequence_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016281 token=0x6016281 RVA=0x15F2380");
        }
    }

    [Token(Token = "0x4012AB7")]
    [FieldOffset(Offset = "0x0")]
    private static readonly char[] ERROR_WORD;

    [Token(Token = "0x4012AB8")]
    [FieldOffset(Offset = "0x8")]
    private static readonly char[] SUCCESS_WORD;

    [Token(Token = "0x4012AB9")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private PasscodeInputDigitView[] _digitViews;

    [Token(Token = "0x4012ABA")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private PasscodeKeyVisualView[] _digitKeyVisuals;

    [Token(Token = "0x4012ABB")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private PasscodeKeyVisualView _deleteKeyVisual;

    [Token(Token = "0x4012ABC")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private PasscodeKeyVisualView _submitKeyVisual;

    [Token(Token = "0x4012ABD")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CanvasGroup _errorMainGroup;

    [Token(Token = "0x4012ABE")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CanvasGroup _successMainGroup;

    [Token(Token = "0x4012ABF")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private CanvasGroup _errorPulseGroup;

    [Token(Token = "0x4012AC0")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CanvasGroup _successPulseGroup;

    [Token(Token = "0x4012AC1")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private AnimationCurve _errorPulseCurve;

    [Token(Token = "0x4012AC2")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private AnimationCurve _successPulseCurve;

    [Token(Token = "0x4012AC3")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TutorialHintData _hintData;

    [Token(Token = "0x4012AC4")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private float _dropScreenDistance;

    [Token(Token = "0x4012AC5")]
    [FieldOffset(Offset = "0xEC")]
    private bool _screenTutorialShown;

    [Token(Token = "0x4012AC6")]
    private const int MAX_INPUT_LENGTH = 7;

    [Token(Token = "0x4012AC7")]
    [FieldOffset(Offset = "0x10")]
    private static readonly HashSet<KeyCode> PASSCODE_PHYSICAL_KEYS;

    [Token(Token = "0x4012AC8")]
    [FieldOffset(Offset = "0xF0")]
    private Player _player;

    [Token(Token = "0x4012AC9")]
    [FieldOffset(Offset = "0xF8")]
    private PasscodeTerminal _terminal;

    [Token(Token = "0x4012ACA")]
    [FieldOffset(Offset = "0x100")]
    private ClientPasscodeController _controller;

    [Token(Token = "0x4012ACB")]
    [FieldOffset(Offset = "0x108")]
    private string _input;

    [Token(Token = "0x4012ACC")]
    [FieldOffset(Offset = "0x110")]
    private bool _shown;

    [Token(Token = "0x4012ACD")]
    [FieldOffset(Offset = "0x111")]
    private bool _awaitingResponse;

    [Token(Token = "0x4012ACE")]
    [FieldOffset(Offset = "0x112")]
    private bool _isResultAnimationPlaying;

    [Token(Token = "0x4012ACF")]
    [FieldOffset(Offset = "0x118")]
    private readonly HashSet<ECommand> _commandsBoundToPasscodeKeys;

    [Token(Token = "0x4012AD0")]
    [FieldOffset(Offset = "0x120")]
    private Sequence _resultSequence;

    [Token(Token = "0x1700393F")]
    public PasscodeTerminal Terminal
    {
        [Token(Token = "0x601625D")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        get
        {
            // Reimplemented token=0x0601625D nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._terminal;
        }
    }

    [Token(Token = "0x601625E")]
    [Address(RVA = "0x15EE210", Offset = "0x15ECC10", VA = "0x1815EE210")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601625E token=0x601625E RVA=0x15EE210");
    }

    [Token(Token = "0x601625F")]
    [Address(RVA = "0x15EE580", Offset = "0x15ECF80", VA = "0x1815EE580")]
    private void Display(Player player, PasscodeTerminal terminal, ClientPasscodeController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601625F token=0x601625F RVA=0x15EE580");
    }

    [Token(Token = "0x6016260")]
    [Address(RVA = "0x15EE960", Offset = "0x15ED360", VA = "0x1815EE960")]
    public void Show(Player player, PasscodeTerminal terminal, ClientPasscodeController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016260 token=0x6016260 RVA=0x15EE960");
    }

    [Token(Token = "0x6016261")]
    [Address(RVA = "0x15EE970", Offset = "0x15ED370", VA = "0x1815EE970", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016261 token=0x6016261 RVA=0x15EE970");
    }

    [Token(Token = "0x6016262")]
    [Address(RVA = "0x15EEBF0", Offset = "0x15ED5F0", VA = "0x1815EEBF0", Slot = "24")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016262 token=0x6016262 RVA=0x15EEBF0");
    }

    [Token(Token = "0x6016263")]
    [Address(RVA = "0x15EECC0", Offset = "0x15ED6C0", VA = "0x1815EECC0")]
    private void HandleKeyboardInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016263 token=0x6016263 RVA=0x15EECC0");
    }

    [Token(Token = "0x6016264")]
    [Address(RVA = "0x15EF010", Offset = "0x15EDA10", VA = "0x1815EF010")]
    private void HandleDigitPressed(int digit, bool withFeedback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016264 token=0x6016264 RVA=0x15EF010");
    }

    [Token(Token = "0x6016265")]
    [Address(RVA = "0x15EF300", Offset = "0x15EDD00", VA = "0x1815EF300")]
    private void DeleteLastDigit(bool withFeedback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016265 token=0x6016265 RVA=0x15EF300");
    }

    [Token(Token = "0x6016266")]
    [Address(RVA = "0x15EF490", Offset = "0x15EDE90", VA = "0x1815EF490")]
    private void SubmitCurrentInput(bool withFeedback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016266 token=0x6016266 RVA=0x15EF490");
    }

    [Token(Token = "0x6016267")]
    [Address(RVA = "0x15EF7E0", Offset = "0x15EE1E0", VA = "0x1815EF7E0")]
    private void OnPasscodeInteracted(string passcodeId, bool successful)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016267 token=0x6016267 RVA=0x15EF7E0");
    }

    [Token(Token = "0x6016268")]
    [Address(RVA = "0x15EF940", Offset = "0x15EE340", VA = "0x1815EF940")]
    private bool IsOutOfInteractionRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016268 token=0x6016268 RVA=0x15EF940");
    }

    [Token(Token = "0x6016269")]
    [Address(RVA = "0x15EFAB0", Offset = "0x15EE4B0", VA = "0x1815EFAB0")]
    private bool CanAcceptInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016269 token=0x6016269 RVA=0x15EFAB0");
    }

    [Token(Token = "0x601626A")]
    [Address(RVA = "0x15EFAD0", Offset = "0x15EE4D0", VA = "0x1815EFAD0")]
    private void StartDeleteAnimation(int deleteIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601626A token=0x601626A RVA=0x15EFAD0");
    }

    [Token(Token = "0x601626B")]
    [Address(RVA = "0x15EFCD0", Offset = "0x15EE6D0", VA = "0x1815EFCD0")]
    private void StartResultSequence(bool successful)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601626B token=0x601626B RVA=0x15EFCD0");
    }

    [Token(Token = "0x601626C")]
    [Address(RVA = "0x15F00D0", Offset = "0x15EEAD0", VA = "0x1815F00D0")]
    private Sequence BuildPulseSequence(CanvasGroup pulseGroup, AnimationCurve pulseCurve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601626C token=0x601626C RVA=0x15F00D0");
    }

    [Token(Token = "0x601626D")]
    [Address(RVA = "0x15F02C0", Offset = "0x15EECC0", VA = "0x1815F02C0")]
    private void ResetToIdleVisualState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601626D token=0x601626D RVA=0x15F02C0");
    }

    [Token(Token = "0x601626E")]
    [Address(RVA = "0x15F0330", Offset = "0x15EED30", VA = "0x1815F0330")]
    private void RefreshInputVisuals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601626E token=0x601626E RVA=0x15F0330");
    }

    [Token(Token = "0x601626F")]
    [Address(RVA = "0x15F0520", Offset = "0x15EEF20", VA = "0x1815F0520")]
    private void ApplyWordToSlots(char[] word, EPasscodeSymbolState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601626F token=0x601626F RVA=0x15F0520");
    }

    [Token(Token = "0x6016270")]
    [Address(RVA = "0x15F0770", Offset = "0x15EF170", VA = "0x1815F0770")]
    private void SetInteractionLocked(bool locked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016270 token=0x6016270 RVA=0x15F0770");
    }

    [Token(Token = "0x6016271")]
    [Address(RVA = "0x15F0780", Offset = "0x15EF180", VA = "0x1815F0780")]
    private void SetKeyVisualsDisabled(bool disabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016271 token=0x6016271 RVA=0x15F0780");
    }

    [Token(Token = "0x6016272")]
    [Address(RVA = "0x15F0A20", Offset = "0x15EF420", VA = "0x1815F0A20")]
    private void FlashDigitKey(int digit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016272 token=0x6016272 RVA=0x15F0A20");
    }

    [Token(Token = "0x6016273")]
    [Address(RVA = "0x15F0B30", Offset = "0x15EF530", VA = "0x1815F0B30")]
    private void FlashDeleteKey()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016273 token=0x6016273 RVA=0x15F0B30");
    }

    [Token(Token = "0x6016274")]
    [Address(RVA = "0x15F0C20", Offset = "0x15EF620", VA = "0x1815F0C20")]
    private void FlashSubmitKey()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016274 token=0x6016274 RVA=0x15F0C20");
    }

    [Token(Token = "0x6016275")]
    [Address(RVA = "0x15F0D10", Offset = "0x15EF710", VA = "0x1815F0D10")]
    private void SetAlpha(CanvasGroup group, float alpha)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016275 token=0x6016275 RVA=0x15F0D10");
    }

    [Token(Token = "0x6016276")]
    [Address(RVA = "0x15F0DF0", Offset = "0x15EF7F0", VA = "0x1815F0DF0")]
    private void StopVisualAnimations()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016276 token=0x6016276 RVA=0x15F0DF0");
    }

    [Token(Token = "0x6016277")]
    [Address(RVA = "0x15F0EA0", Offset = "0x15EF8A0", VA = "0x1815F0EA0")]
    private void PlayUISound(EUISoundType soundType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016277 token=0x6016277 RVA=0x15F0EA0");
    }

    [Token(Token = "0x6016278")]
    [Address(RVA = "0x15F0EF0", Offset = "0x15EF8F0", VA = "0x1815F0EF0")]
    private void RebuildBlockedCommandsFromBindings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016278 token=0x6016278 RVA=0x15F0EF0");
    }

    [Token(Token = "0x6016279")]
    [Address(RVA = "0x15F10D0", Offset = "0x15EFAD0", VA = "0x1815F10D0")]
    private bool HasPasscodePhysicalKey(KeyGroup keyGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016279 token=0x6016279 RVA=0x15F10D0");
    }

    [Token(Token = "0x601627A")]
    [Address(RVA = "0x15F13B0", Offset = "0x15EFDB0", VA = "0x1815F13B0")]
    private void AddMappedCommands(EGameKey gameKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601627A token=0x601627A RVA=0x15F13B0");
    }

    [Token(Token = "0x601627B")]
    [Address(RVA = "0x15F1A20", Offset = "0x15F0420", VA = "0x1815F1A20", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601627B token=0x601627B RVA=0x15F1A20");
    }

    [Token(Token = "0x601627C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601627C token=0x601627C RVA=0x6C2000");
    }

    [Token(Token = "0x601627D")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601627D token=0x601627D RVA=0x6C36F0");
    }

    [Token(Token = "0x601627E")]
    [Address(RVA = "0x15F1AE0", Offset = "0x15F04E0", VA = "0x1815F1AE0")]
    public PasscodeInputPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601627E token=0x601627E RVA=0x15F1AE0");
    }

    [Token(Token = "0x601627F")]
    [Address(RVA = "0x15F1D30", Offset = "0x15F0730", VA = "0x1815F1D30")]
    static PasscodeInputPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601627F token=0x601627F RVA=0x15F1D30");
    }
}
