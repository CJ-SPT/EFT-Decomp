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

[Token(Token = "0x2003CAC")]
public abstract class ValidateDeviceIdScreen<TController, TScreenType>
    : BaseScreen<TController, ValidateDeviceIdScreen<TController, TScreenType>, TScreenType>
    where TController : ScreenManager<TScreenType>.ScreenController<TController, ValidateDeviceIdScreen<TController, TScreenType>>,
        IValidateDeviceIdScreenController
    where TScreenType : struct, Enum
{
    [Token(Token = "0x401394D")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private CustomTextMeshProInputField _deviceIdInputField;

    [Token(Token = "0x401394E")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private CustomTextMeshProUGUI _errorLabel;

    [Token(Token = "0x401394F")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private DefaultUIButton _nextButton;

    [Token(Token = "0x4013950")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private DefaultUIButton _cancelButton;

    [Token(Token = "0x60170FB")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170FB token=0x60170FB RVA=unavailable");
    }

    [Token(Token = "0x60170FC")]
    public override void Show(TController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170FC token=0x60170FC RVA=unavailable");
    }

    [Token(Token = "0x60170FD")]
    private void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170FD token=0x60170FD RVA=unavailable");
    }

    [Token(Token = "0x60170FE")]
    private void Proceed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170FE token=0x60170FE RVA=unavailable");
    }

    [Token(Token = "0x60170FF")]
    public void ErrorShow(string err)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170FF token=0x60170FF RVA=unavailable");
    }

    [Token(Token = "0x6017100")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017100 token=0x6017100 RVA=unavailable");
    }

    [Token(Token = "0x6017101")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017101 token=0x6017101 RVA=unavailable");
    }

    [Token(Token = "0x6017102")]
    protected ValidateDeviceIdScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017102 token=0x6017102 RVA=unavailable");
    }

    [Token(Token = "0x6017103")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__4_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017103 token=0x6017103 RVA=unavailable");
    }

    [Token(Token = "0x6017104")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__4_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017104 token=0x6017104 RVA=unavailable");
    }

    [Token(Token = "0x6017105")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__4_2(string arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017105 token=0x6017105 RVA=unavailable");
    }
}
