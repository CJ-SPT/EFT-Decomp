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

[Token(Token = "0x20037B8")]
public abstract class SetNicknameScreen<TController, TScreenType>
    : BaseScreen<TController, SetNicknameScreen<TController, TScreenType>, TScreenType>
    where TController : ScreenManager<TScreenType>.ScreenController<TController, SetNicknameScreen<TController, TScreenType>>,
        ISetNicknameScreenController
    where TScreenType : struct, Enum
{
    [Token(Token = "0x20037B9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x4011ED8")]
        [FieldOffset(Offset = "0x0")]
        public TController controller;

        [Token(Token = "0x4011ED9")]
        [FieldOffset(Offset = "0x0")]
        public SetNicknameScreen<TController, TScreenType> _003C_003E4__this;

        [Token(Token = "0x60155FD")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155FD token=0x60155FD RVA=unavailable");
        }

        [Token(Token = "0x60155FE")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155FE token=0x60155FE RVA=unavailable");
        }
    }

    [Token(Token = "0x4011ED6")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected ValidationInputField _nicknameInput;

    [Token(Token = "0x4011ED7")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected DefaultUIButton _nextButton;

    [Token(Token = "0x60155F3")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155F3 token=0x60155F3 RVA=unavailable");
    }

    [Token(Token = "0x60155F4")]
    public override void Show(TController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155F4 token=0x60155F4 RVA=unavailable");
    }

    [Token(Token = "0x60155F5")]
    private void Accept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155F5 token=0x60155F5 RVA=unavailable");
    }

    [Token(Token = "0x60155F6")]
    private void ShowError(ENicknameError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155F6 token=0x60155F6 RVA=unavailable");
    }

    [Token(Token = "0x60155F7")]
    private void Show(string reservedNickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155F7 token=0x60155F7 RVA=unavailable");
    }

    [Token(Token = "0x60155F8")]
    protected void SetScreenAvailability(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155F8 token=0x60155F8 RVA=unavailable");
    }

    [Token(Token = "0x60155F9")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155F9 token=0x60155F9 RVA=unavailable");
    }

    [Token(Token = "0x60155FA")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155FA token=0x60155FA RVA=unavailable");
    }

    [Token(Token = "0x60155FB")]
    protected SetNicknameScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155FB token=0x60155FB RVA=unavailable");
    }

    [Token(Token = "0x60155FC")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__2_0(ENicknameError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155FC token=0x60155FC RVA=unavailable");
    }
}
