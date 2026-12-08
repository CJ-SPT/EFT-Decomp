// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A20")]
public sealed class RestorePasswordScreen : EftScreen<RestorePasswordScreen.RestorePasswordScreenController, RestorePasswordScreen>
{
    [Token(Token = "0x2003A21")]
    public sealed class RestorePasswordScreenController
        : EftScreenManager.EftScreenController<RestorePasswordScreenController, RestorePasswordScreen>
    {
        [Token(Token = "0x4012C27")]
        [FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private Action<string> m_OnRestore;

        [Token(Token = "0x17003961")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x60163BD")]
            [Address(RVA = "0xDBA9E0", Offset = "0xDB93E0", VA = "0x180DBA9E0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163BD token=0x60163BD RVA=0xDBA9E0"); }
        }

        [Token(Token = "0x17003962")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x60163C0")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163C0 token=0x60163C0 RVA=0x90B070"); }
        }

        [Token(Token = "0x14000478")]
        public event Action<string> OnRestore
        {
            [Token(Token = "0x60163BE")]
            [Address(RVA = "0x160A7A0", Offset = "0x16091A0", VA = "0x18160A7A0")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163BE token=0x60163BE RVA=0x160A7A0"); }
            [Token(Token = "0x60163BF")]
            [Address(RVA = "0x160A8B0", Offset = "0x16092B0", VA = "0x18160A8B0")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163BF token=0x60163BF RVA=0x160A8B0"); }
        }

        [Token(Token = "0x60163C1")]
        [Address(RVA = "0x14E0880", Offset = "0x14DF280", VA = "0x1814E0880")]
        internal void RestorePassword(string login)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163C1 token=0x60163C1 RVA=0x14E0880");
        }

        [Token(Token = "0x60163C2")]
        [Address(RVA = "0x160A9C0", Offset = "0x16093C0", VA = "0x18160A9C0")]
        public RestorePasswordScreenController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163C2 token=0x60163C2 RVA=0x160A9C0");
        }
    }

    [Token(Token = "0x4012C24")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ValidationInputField _login;

    [Token(Token = "0x4012C25")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUIButton _acceptButton;

    [Token(Token = "0x4012C26")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x60163B5")]
    [Address(RVA = "0x160A410", Offset = "0x1608E10", VA = "0x18160A410")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163B5 token=0x60163B5 RVA=0x160A410");
    }

    [Token(Token = "0x60163B6")]
    [Address(RVA = "0xCEF960", Offset = "0xCEE360", VA = "0x180CEF960", Slot = "25")]
    public override void Show(RestorePasswordScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163B6 token=0x60163B6 RVA=0xCEF960");
    }

    [Token(Token = "0x60163B7")]
    [Address(RVA = "0xCEF960", Offset = "0xCEE360", VA = "0x180CEF960")]
    private void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163B7 token=0x60163B7 RVA=0xCEF960");
    }

    [Token(Token = "0x60163B8")]
    [Address(RVA = "0x160A520", Offset = "0x1608F20", VA = "0x18160A520", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163B8 token=0x60163B8 RVA=0x160A520");
    }

    [Token(Token = "0x60163B9")]
    [Address(RVA = "0x160A5A0", Offset = "0x1608FA0", VA = "0x18160A5A0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163B9 token=0x60163B9 RVA=0x160A5A0");
    }

    [Token(Token = "0x60163BA")]
    [Address(RVA = "0x160A6C0", Offset = "0x16090C0", VA = "0x18160A6C0")]
    public RestorePasswordScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163BA token=0x60163BA RVA=0x160A6C0");
    }

    [Token(Token = "0x60163BB")]
    [Address(RVA = "0x160A700", Offset = "0x1609100", VA = "0x18160A700")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__4_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163BB token=0x60163BB RVA=0x160A700");
    }

    [Token(Token = "0x60163BC")]
    [Address(RVA = "0x160A750", Offset = "0x1609150", VA = "0x18160A750")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__4_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060163BC token=0x60163BC RVA=0x160A750");
    }
}
