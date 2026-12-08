// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Screens;

[Token(Token = "0x2003DB3")]
public abstract class StatedEftScreen<TController, TScreen> : EftScreen<TController, TScreen>
    where TController : EftSequenceScreenController<TController, TScreen>
    where TScreen : EftScreen<TController, TScreen>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003DB4")]
    [CompilerGenerated]
    private struct _003CNextButtonPressedHandlerAsync_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x4013ED8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013ED9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013EDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public StatedEftScreen<TController, TScreen> _003C_003E4__this;

        [Token(Token = "0x4013EDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017707")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017707 token=0x6017707 RVA=unavailable");
        }

        [Token(Token = "0x6017708")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017708 token=0x6017708 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003DB5")]
    [CompilerGenerated]
    private struct _003CShowAnotherState_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4013EDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013EDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013EDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public StatedEftScreen<TController, TScreen> _003C_003E4__this;

        [Token(Token = "0x4013EDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int stateIndex;

        [Token(Token = "0x4013EE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017709")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017709 token=0x6017709 RVA=unavailable");
        }

        [Token(Token = "0x601770A")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601770A token=0x601770A RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003DB6")]
    [CompilerGenerated]
    private struct _003CShowFirstState_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x4013EE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013EE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013EE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public StatedEftScreen<TController, TScreen> _003C_003E4__this;

        [Token(Token = "0x4013EE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601770B")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601770B token=0x601770B RVA=unavailable");
        }

        [Token(Token = "0x601770C")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601770C token=0x601770C RVA=unavailable");
        }
    }

    [Token(Token = "0x4013ED1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected DefaultUIButton _nextButton;

    [Token(Token = "0x4013ED2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected DefaultUIButton _backButton;

    [Token(Token = "0x4013ED3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected CanvasGroup _canvasGroup;

    [Token(Token = "0x4013ED4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected List<EftScreenState> _registeredStates;

    [Token(Token = "0x4013ED5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected int _currentSelectedStateIndex;

    [Token(Token = "0x4013ED6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _interactive;

    [Token(Token = "0x4013ED7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _canGoBack;

    [Token(Token = "0x17003B3D")]
    protected virtual bool CanGoBack
    {
        [Token(Token = "0x60176F6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176F6 token=0x60176F6 RVA=unavailable"); }
    }

    [Token(Token = "0x60176F7")]
    protected virtual bool CanGoBackOnState(int stateIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176F7 token=0x60176F7 RVA=unavailable");
    }

    [Token(Token = "0x60176F8")]
    [AsyncStateMachine(typeof(StatedEftScreen<,>._003CShowFirstState_003Ed__10))]
    protected virtual Task ShowFirstState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176F8 token=0x60176F8 RVA=unavailable");
    }

    [Token(Token = "0x60176F9")]
    protected virtual Task PrepareRegisteredStatesAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176F9 token=0x60176F9 RVA=unavailable");
    }

    [Token(Token = "0x60176FA")]
    [AsyncStateMachine(typeof(StatedEftScreen<,>._003CShowAnotherState_003Ed__12))]
    protected virtual Task ShowAnotherState(int stateIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176FA token=0x60176FA RVA=unavailable");
    }

    [Token(Token = "0x60176FB")]
    private void StateReadyHandler(bool ready)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176FB token=0x60176FB RVA=unavailable");
    }

    [Token(Token = "0x60176FC")]
    protected virtual void ShowNextScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176FC token=0x60176FC RVA=unavailable");
    }

    [Token(Token = "0x60176FD")]
    protected virtual bool ForceDisablePreviousButton(int stateIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176FD token=0x60176FD RVA=unavailable");
    }

    [Token(Token = "0x60176FE")]
    protected void SetInteractable(bool interactable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176FE token=0x60176FE RVA=unavailable");
    }

    [Token(Token = "0x60176FF")]
    private void ShowPreviousScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060176FF token=0x60176FF RVA=unavailable");
    }

    [Token(Token = "0x6017700")]
    private void NextButtonPressedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017700 token=0x6017700 RVA=unavailable");
    }

    [Token(Token = "0x6017701")]
    [AsyncStateMachine(typeof(StatedEftScreen<,>._003CNextButtonPressedHandlerAsync_003Ed__19))]
    protected virtual Task NextButtonPressedHandlerAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017701 token=0x6017701 RVA=unavailable");
    }

    [Token(Token = "0x6017702")]
    private void BackButtonPressedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017702 token=0x6017702 RVA=unavailable");
    }

    [Token(Token = "0x6017703")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017703 token=0x6017703 RVA=unavailable");
    }

    [Token(Token = "0x6017704")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017704 token=0x6017704 RVA=unavailable");
    }

    [Token(Token = "0x6017705")]
    protected StatedEftScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017705 token=0x6017705 RVA=unavailable");
    }

    [Token(Token = "0x6017706")]
    [CompilerGenerated]
    private void _003CShowPreviousScreen_003Eb__17_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017706 token=0x6017706 RVA=unavailable");
    }
}
