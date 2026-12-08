// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.InputSystem;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003687")]
public sealed class MessageScreen : Window<MessageWindowContext>
{
    [Token(Token = "0x2003688")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4011744")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MessageScreen _003C_003E4__this;

        [Token(Token = "0x4011745")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public MessageWindowContext context;

        [Token(Token = "0x6014E16")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E16 token=0x6014E16 RVA=0x6C2000");
        }

        [Token(Token = "0x6014E17")]
        [Address(RVA = "0x142BE40", Offset = "0x142A840", VA = "0x18142BE40")]
        internal void _003CShow_003Eg__BindButton_007C0(DefaultUIButton button, MessageButton action)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E17 token=0x6014E17 RVA=0x142BE40");
        }
    }

    [Token(Token = "0x2003689")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_1
    {
        [Token(Token = "0x4011746")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MessageButton action;

        [Token(Token = "0x4011747")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public DefaultUIButton button;

        [Token(Token = "0x4011748")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public _003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6014E18")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E18 token=0x6014E18 RVA=0x6C2000");
        }

        [Token(Token = "0x6014E19")]
        [Address(RVA = "0x142C0E0", Offset = "0x142AAE0", VA = "0x18142C0E0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E19 token=0x6014E19 RVA=0x142C0E0");
        }

        [Token(Token = "0x6014E1A")]
        [Address(RVA = "0x142C170", Offset = "0x142AB70", VA = "0x18142C170")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E1A token=0x6014E1A RVA=0x142C170");
        }
    }

    [Token(Token = "0x401173E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TextMeshProUGUI _messageText;

    [Token(Token = "0x401173F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private DefaultUIButton _primaryButton;

    [Token(Token = "0x4011740")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private DefaultUIButton _secondaryButton;

    [Token(Token = "0x4011741")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _loaderContainer;

    [Token(Token = "0x4011742")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private bool _allowDismiss;

    [Token(Token = "0x4011743")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    private UIEventSystem.EWindowPriority _inputPriority;

    [Token(Token = "0x170036CD")]
    protected override bool IsModal
    {
        [Token(Token = "0x6014E11")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "28")]
        get
        {
            // Reimplemented token=0x06014E11 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170036CE")]
    protected override UIEventSystem.EWindowPriority InputPriority
    {
        [Token(Token = "0x6014E12")]
        [Address(RVA = "0x729AD0", Offset = "0x7284D0", VA = "0x180729AD0", Slot = "29")]
        get
        {
            // Reimplemented token=0x06014E12 nativeRVA=0x729AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._inputPriority;
        }
    }

    [Token(Token = "0x6014E13")]
    [Address(RVA = "0x142B810", Offset = "0x142A210", VA = "0x18142B810")]
    public MessageWindowContext Show(
        string title,
        string message,
        MessageButton primaryButton,
        [Optional] MessageButton? secondaryButton,
        [Optional] [DefaultParameterValue(true)] bool allowDismiss,
        [Optional] [MetadataOffset(Offset = "0x110459")] UIEventSystem.EWindowPriority priority
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E13 token=0x6014E13 RVA=0x142B810");
    }

    [Token(Token = "0x6014E14")]
    [Address(RVA = "0x142BD90", Offset = "0x142A790", VA = "0x18142BD90", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E14 token=0x6014E14 RVA=0x142BD90");
    }

    [Token(Token = "0x6014E15")]
    [Address(RVA = "0x142BE00", Offset = "0x142A800", VA = "0x18142BE00")]
    public MessageScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E15 token=0x6014E15 RVA=0x142BE00");
    }
}
