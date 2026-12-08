// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001E96")]
public abstract class LoginShowOperation<TSession> : Operation
    where TSession : IClientSession
{
    [Token(Token = "0x2001E97")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x400B30E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public LoginShowOperation<TSession> _003C_003E4__this;

        [Token(Token = "0x400B30F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IValidateDeviceIdScreenController validateDeviceIdScreenController;

        [Token(Token = "0x400B310")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Callback _003C_003E9__1;

        [Token(Token = "0x600C5F6")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5F6 token=0x600C5F6 RVA=unavailable");
        }

        [Token(Token = "0x600C5F7")]
        internal void _003CValidateDevice_003Eb__0(string activateCode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5F7 token=0x600C5F7 RVA=unavailable");
        }

        [Token(Token = "0x600C5F8")]
        internal void _003CValidateDevice_003Eb__1(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5F8 token=0x600C5F8 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E98")]
    [CompilerGenerated]
    private struct _003CLogin_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x400B311")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B312")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B313")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public LoginShowOperation<TSession> _003C_003E4__this;

        [Token(Token = "0x400B314")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string login;

        [Token(Token = "0x400B315")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool saveToggle;

        [Token(Token = "0x400B316")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string password;

        [Token(Token = "0x400B317")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<string, double> setError;

        [Token(Token = "0x400B318")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<Result<ClientLoginResult>> _003C_003Eu__1;

        [Token(Token = "0x600C5F9")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5F9 token=0x600C5F9 RVA=unavailable");
        }

        [Token(Token = "0x600C5FA")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5FA token=0x600C5FA RVA=unavailable");
        }
    }

    [Token(Token = "0x400B30B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected IClientBackEnd<TSession> _backEnd;

    [Token(Token = "0x400B30C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected Login _login;

    [Token(Token = "0x400B30D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private ILoginScreenController _loginScreenController;

    [Token(Token = "0x600C5ED")]
    protected void ShowLoginScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5ED token=0x600C5ED RVA=unavailable");
    }

    [Token(Token = "0x600C5EE")]
    protected abstract ILoginScreenController GetLoginScreenController(string login, string password, bool savePassword);

    [Token(Token = "0x600C5EF")]
    private void OnLoginHandler(string login, string password, bool saveToggle, Action<string, double> setError)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5EF token=0x600C5EF RVA=unavailable");
    }

    [Token(Token = "0x600C5F0")]
    [AsyncStateMachine(typeof(LoginShowOperation<>._003CLogin_003Ed__6))]
    private Task Login(string login, string password, bool saveToggle, Action<string, double> setError)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5F0 token=0x600C5F0 RVA=unavailable");
    }

    [Token(Token = "0x600C5F1")]
    private void LoginResponse(Action<string, double> setError, Result<ClientLoginResult> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5F1 token=0x600C5F1 RVA=unavailable");
    }

    [Token(Token = "0x600C5F2")]
    private void ValidateDevice()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5F2 token=0x600C5F2 RVA=unavailable");
    }

    [Token(Token = "0x600C5F3")]
    protected abstract IValidateDeviceIdScreenController GetLoginScreenController();

    [Token(Token = "0x600C5F4")]
    private void ShowRestorePasswordScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5F4 token=0x600C5F4 RVA=unavailable");
    }

    [Token(Token = "0x600C5F5")]
    protected LoginShowOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5F5 token=0x600C5F5 RVA=unavailable");
    }
}
