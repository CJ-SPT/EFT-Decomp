// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChatShared;
using EFT.Hideout;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F30")]
public sealed class DialogueInviteMessageView : UIElement
{
    [Serializable]
    [Token(Token = "0x2003F31")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401476F")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4014770")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AreaData, bool> _003C_003E9__13_0;

        [Token(Token = "0x60181C7")]
        [Address(RVA = "0x18B00C0", Offset = "0x18AEAC0", VA = "0x1818B00C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181C7 token=0x60181C7 RVA=0x18B00C0");
        }

        [Token(Token = "0x60181C8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181C8 token=0x60181C8 RVA=0x6C2000");
        }

        [Token(Token = "0x60181C9")]
        [Address(RVA = "0x12B4A60", Offset = "0x12B3460", VA = "0x1812B4A60")]
        internal bool _003CShow_003Eb__13_0(AreaData area)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181C9 token=0x60181C9 RVA=0x12B4A60");
        }
    }

    [Token(Token = "0x4014763")]
    public const int MRKERMAN_REQUIRED_HIDEOUT_AREA_LEVEL = 1;

    [Token(Token = "0x4014764")]
    public const int VOIVODE_REQUIRED_HIDEOUT_AREA_LEVEL = 3;

    [Token(Token = "0x4014765")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private DefaultUIButton _startDialogueButton;

    [Token(Token = "0x4014766")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private DefaultUIButton _dialogueInRaidButton;

    [Token(Token = "0x4014767")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private DefaultUIButton _dialogueByRadioButton;

    [Token(Token = "0x4014768")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TextMeshProUGUI _messageLabel;

    [Token(Token = "0x4014769")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private GameObject _messageObject;

    [Token(Token = "0x401476A")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private GameObject _buttonObject;

    [Token(Token = "0x401476B")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private GameObject _background;

    [Token(Token = "0x401476C")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private HoverTooltipArea _dialogByRadioTooltip;

    [Token(Token = "0x401476D")]
    [FieldOffset(Offset = "0xB0")]
    private Action<DialogInvitationMessageData> _startDialogueButtonClickAction;

    [Token(Token = "0x401476E")]
    [FieldOffset(Offset = "0xB8")]
    private DialogInvitationMessageData? _dialogueInvitationMessageData;

    [Token(Token = "0x60181BE")]
    [Address(RVA = "0x18AF3C0", Offset = "0x18ADDC0", VA = "0x1818AF3C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181BE token=0x60181BE RVA=0x18AF3C0");
    }

    [Token(Token = "0x60181BF")]
    [Address(RVA = "0x18AF4C0", Offset = "0x18ADEC0", VA = "0x1818AF4C0")]
    public void Show(
        [CanBeNull] DialogInvitationMessageData? dialogueInvitationMessageData,
        Action<DialogInvitationMessageData> startDialogueButtonClickedAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181BF token=0x60181BF RVA=0x18AF4C0");
    }

    [Token(Token = "0x60181C0")]
    [Address(RVA = "0x18AFDA0", Offset = "0x18AE7A0", VA = "0x1818AFDA0")]
    private void DisableRadioButton(string msg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181C0 token=0x60181C0 RVA=0x18AFDA0");
    }

    [Token(Token = "0x60181C1")]
    [Address(RVA = "0x18AFE30", Offset = "0x18AE830", VA = "0x1818AFE30")]
    private void OnCultureUpdatedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181C1 token=0x60181C1 RVA=0x18AFE30");
    }

    [Token(Token = "0x60181C2")]
    [Address(RVA = "0x18AFE40", Offset = "0x18AE840", VA = "0x1818AFE40")]
    private void SetMessageText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181C2 token=0x60181C2 RVA=0x18AFE40");
    }

    [Token(Token = "0x60181C3")]
    [Address(RVA = "0x18AFF40", Offset = "0x18AE940", VA = "0x1818AFF40")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181C3 token=0x60181C3 RVA=0x18AFF40");
    }

    [Token(Token = "0x60181C4")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public DialogueInviteMessageView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181C4 token=0x60181C4 RVA=0xBD6320");
    }

    [Token(Token = "0x60181C5")]
    [Address(RVA = "0x18AFFA0", Offset = "0x18AE9A0", VA = "0x1818AFFA0")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__12_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181C5 token=0x60181C5 RVA=0x18AFFA0");
    }

    [Token(Token = "0x60181C6")]
    [Address(RVA = "0x18B0030", Offset = "0x18AEA30", VA = "0x1818B0030")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__12_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060181C6 token=0x60181C6 RVA=0x18B0030");
    }
}
