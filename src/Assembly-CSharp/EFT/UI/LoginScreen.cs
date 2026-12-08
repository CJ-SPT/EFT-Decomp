// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003976")]
public abstract class LoginScreen<TController, TScreenType> : BaseScreen<TController, LoginScreen<TController, TScreenType>, TScreenType>
    where TController : ScreenManager<TScreenType>.ScreenController<TController, LoginScreen<TController, TScreenType>>,
        ILoginScreenController
    where TScreenType : struct, Enum
{
    [Serializable]
    [Token(Token = "0x2003977")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x401281E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x401281F")]
        [FieldOffset(Offset = "0x0")]
        public static UnityAction _003C_003E9__12_0;

        [Token(Token = "0x6015FA7")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FA7 token=0x6015FA7 RVA=unavailable");
        }

        [Token(Token = "0x6015FA8")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FA8 token=0x6015FA8 RVA=unavailable");
        }

        [Token(Token = "0x6015FA9")]
        internal void _003CAwake_003Eb__12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FA9 token=0x6015FA9 RVA=unavailable");
        }
    }

    [Token(Token = "0x4012814")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private QueueScreen _queuePanel;

    [Token(Token = "0x4012815")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private CustomTextMeshProInputField _loginInput;

    [Token(Token = "0x4012816")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private CustomTextMeshProInputField _passwordInput;

    [Token(Token = "0x4012817")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Toggle _passwordToggle;

    [Token(Token = "0x4012818")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private CustomTextMeshProUGUI _errorLabel;

    [Token(Token = "0x4012819")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private DefaultUIButton _nextButton;

    [Token(Token = "0x401281A")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private DefaultUIButton _exitButton;

    [Token(Token = "0x401281B")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private GameObject _blockPanel;

    [Token(Token = "0x401281C")]
    [FieldOffset(Offset = "0x0")]
    private string _password;

    [Token(Token = "0x401281D")]
    [FieldOffset(Offset = "0x0")]
    private bool _canProceed;

    [Token(Token = "0x17003900")]
    public QueueScreen QueueScreen
    {
        [Token(Token = "0x6015F9A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F9A token=0x6015F9A RVA=unavailable"); }
    }

    [Token(Token = "0x6015F9B")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F9B token=0x6015F9B RVA=unavailable");
    }

    [Token(Token = "0x6015F9C")]
    private void SetBlockStatus(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F9C token=0x6015F9C RVA=unavailable");
    }

    [Token(Token = "0x6015F9D")]
    public override void Show(TController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F9D token=0x6015F9D RVA=unavailable");
    }

    [Token(Token = "0x6015F9E")]
    private void Show(string login, string password, bool saveToggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F9E token=0x6015F9E RVA=unavailable");
    }

    [Token(Token = "0x6015F9F")]
    private void Next()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015F9F token=0x6015F9F RVA=unavailable");
    }

    [Token(Token = "0x6015FA0")]
    private void LoginWithParametersFromInspector(string login, string password)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FA0 token=0x6015FA0 RVA=unavailable");
    }

    [Token(Token = "0x6015FA1")]
    private void ShowError(string err, double banTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FA1 token=0x6015FA1 RVA=unavailable");
    }

    [Token(Token = "0x6015FA2")]
    private static string GetDateTimeFromUnixStamp(double unix)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FA2 token=0x6015FA2 RVA=unavailable");
    }

    [Token(Token = "0x6015FA3")]
    public void SetNextButtonStatus(bool status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FA3 token=0x6015FA3 RVA=unavailable");
    }

    [Token(Token = "0x6015FA4")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FA4 token=0x6015FA4 RVA=unavailable");
    }

    [Token(Token = "0x6015FA5")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FA5 token=0x6015FA5 RVA=unavailable");
    }

    [Token(Token = "0x6015FA6")]
    protected LoginScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015FA6 token=0x6015FA6 RVA=unavailable");
    }
}
