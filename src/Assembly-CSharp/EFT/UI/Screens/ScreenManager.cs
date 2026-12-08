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

namespace EFT.UI.Screens;

[Token(Token = "0x2003DC1")]
public class ScreenManager<TScreenType> : IScreenManager
    where TScreenType : struct, Enum
{
    [Token(Token = "0x2003DC2")]
    public abstract class ScreenController<TController, TScreen> : IBaseScreenController<TScreenType>, IScreenController<TScreenType>
        where TController : ScreenController<TController, TScreen>
        where TScreen : BaseScreen<TController, TScreen, TScreenType>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003DC3")]
        [CompilerGenerated]
        private struct _003CPrepareShow_003Ed__64 : IAsyncStateMachine
        {
            [Token(Token = "0x4013F0C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013F0D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4013F0E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public ScreenController<TController, TScreen> _003C_003E4__this;

            [Token(Token = "0x4013F0F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public EScreenState screenState;

            [Token(Token = "0x4013F10")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public bool forced;

            [Token(Token = "0x4013F11")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x6017789")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017789 token=0x6017789 RVA=unavailable");
            }

            [Token(Token = "0x601778A")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601778A token=0x601778A RVA=unavailable");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003DC4")]
        [CompilerGenerated]
        private struct _003CShowScreenAsync_003Ed__48 : IAsyncStateMachine
        {
            [Token(Token = "0x4013F12")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013F13")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4013F14")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public ScreenController<TController, TScreen> _003C_003E4__this;

            [Token(Token = "0x4013F15")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public EScreenState screenState;

            [Token(Token = "0x4013F16")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public bool forced;

            [Token(Token = "0x4013F17")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x4013F18")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter _003C_003Eu__2;

            [Token(Token = "0x601778B")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601778B token=0x601778B RVA=unavailable");
            }

            [Token(Token = "0x601778C")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601778C token=0x601778C RVA=unavailable");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003DC5")]
        [CompilerGenerated]
        private struct _003CTryCloseScreen_003Ed__66 : IAsyncStateMachine
        {
            [Token(Token = "0x4013F19")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013F1A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

            [Token(Token = "0x4013F1B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public EScreenOrder order;

            [Token(Token = "0x4013F1C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public bool forced;

            [Token(Token = "0x4013F1D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public ScreenController<TController, TScreen> _003C_003E4__this;

            [Token(Token = "0x4013F1E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private bool _003CmoveForward_003E5__2;

            [Token(Token = "0x4013F1F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter<Task<bool>> _003C_003Eu__1;

            [Token(Token = "0x601778D")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601778D token=0x601778D RVA=unavailable");
            }

            [Token(Token = "0x601778E")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601778E token=0x601778E RVA=unavailable");
            }
        }

        [Token(Token = "0x4013F01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Action m_OnClose;

        [Token(Token = "0x4013F02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Action m_OnCloseAndRelease;

        [Token(Token = "0x4013F03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Action m_OnShow;

        [Token(Token = "0x4013F04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        protected TScreen Screen;

        [Token(Token = "0x4013F05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _closed;

        [Token(Token = "0x4013F06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private bool _disabled;

        [Token(Token = "0x4013F07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskCompletionSource<bool> _closeAwaiter;

        [Token(Token = "0x4013F08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskCompletionSource _screenShownAwaiter;

        [Token(Token = "0x4013F09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private bool Queued__BackingField;

        [Token(Token = "0x4013F0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private bool Root__BackingField;

        [Token(Token = "0x4013F0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private IBaseScreenController<TScreenType> PreviousScreen__BackingField;

        [Token(Token = "0x17003B58")]
        public Task ScreenShownTask
        {
            [Token(Token = "0x6017759")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017759 token=0x6017759 RVA=unavailable"); }
        }

        [Token(Token = "0x17003B59")]
        private IBaseScreenController<TScreenType> EFT_002EUI_002EScreens_002EIBaseScreenController_003CTScreenType_003E_002EPreviousScreen
        {
            [Token(Token = "0x601775A")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601775A token=0x601775A RVA=unavailable"); }
        }

        [Token(Token = "0x17003B5A")]
        private IBaseScreenController<TScreenType> EFT_002EUI_002EScreens_002EIBaseScreenController_003CTScreenType_003E_002ERootScreen
        {
            [Token(Token = "0x601775B")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601775B token=0x601775B RVA=unavailable"); }
        }

        [Token(Token = "0x17003B5B")]
        public virtual bool KeyScreen
        {
            [Token(Token = "0x601775C")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601775C token=0x601775C RVA=unavailable"); }
        }

        [Token(Token = "0x17003B5C")]
        public abstract TScreenType ScreenType
        {
            [Token(Token = "0x601775D")]
            get;
        }

        [Token(Token = "0x17003B5D")]
        public bool Queued
        {
            [Token(Token = "0x601775E")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601775E token=0x601775E RVA=unavailable"); }
            [Token(Token = "0x601775F")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601775F token=0x601775F RVA=unavailable");
            }
        }

        [Token(Token = "0x17003B5E")]
        public bool Root
        {
            [Token(Token = "0x6017760")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017760 token=0x6017760 RVA=unavailable"); }
            [Token(Token = "0x6017761")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017761 token=0x6017761 RVA=unavailable");
            }
        }

        [Token(Token = "0x17003B5F")]
        protected virtual bool QueuePreviousScreen
        {
            [Token(Token = "0x6017762")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017762 token=0x6017762 RVA=unavailable"); }
        }

        [Token(Token = "0x17003B60")]
        protected IBaseScreenController<TScreenType> CurrentGlobalScreenController
        {
            [Token(Token = "0x6017763")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017763 token=0x6017763 RVA=unavailable"); }
        }

        [Token(Token = "0x17003B61")]
        protected IBaseScreenController<TScreenType> PreviousScreen
        {
            [Token(Token = "0x6017764")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017764 token=0x6017764 RVA=unavailable"); }
            [Token(Token = "0x6017765")]
            [CompilerGenerated]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017765 token=0x6017765 RVA=unavailable");
            }
        }

        [Token(Token = "0x17003B62")]
        private bool EFT_002EUI_002EScreens_002EIBaseScreenController_003CTScreenType_003E_002EDisabled
        {
            [Token(Token = "0x6017766")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017766 token=0x6017766 RVA=unavailable"); }
        }

        [Token(Token = "0x17003B63")]
        public bool Closed
        {
            [Token(Token = "0x6017767")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017767 token=0x6017767 RVA=unavailable"); }
            [Token(Token = "0x6017768")]
            private set
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017768 token=0x6017768 RVA=unavailable");
            }
        }

        [Token(Token = "0x17003B64")]
        private bool Active
        {
            [Token(Token = "0x6017769")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017769 token=0x6017769 RVA=unavailable"); }
        }

        [Token(Token = "0x140004B3")]
        public event Action OnClose
        {
            [Token(Token = "0x6017753")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017753 token=0x6017753 RVA=unavailable"); }
            [Token(Token = "0x6017754")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017754 token=0x6017754 RVA=unavailable"); }
        }

        [Token(Token = "0x140004B4")]
        public event Action OnCloseAndRelease
        {
            [Token(Token = "0x6017755")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017755 token=0x6017755 RVA=unavailable"); }
            [Token(Token = "0x6017756")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017756 token=0x6017756 RVA=unavailable"); }
        }

        [Token(Token = "0x140004B5")]
        public event Action OnShow
        {
            [Token(Token = "0x6017757")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017757 token=0x6017757 RVA=unavailable"); }
            [Token(Token = "0x6017758")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017758 token=0x6017758 RVA=unavailable"); }
        }

        [Token(Token = "0x601776A")]
        public virtual void ShowScreen(EScreenState screenState)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601776A token=0x601776A RVA=unavailable");
        }

        [Token(Token = "0x601776B")]
        [AsyncStateMachine(typeof(ScreenController<,>._003CShowScreenAsync_003Ed__48))]
        public virtual Task<bool> ShowScreenAsync(EScreenState screenState, bool forced = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601776B token=0x601776B RVA=unavailable");
        }

        [Token(Token = "0x601776C")]
        protected virtual void PrepareEnvironment()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601776C token=0x601776C RVA=unavailable");
        }

        [Token(Token = "0x601776D")]
        public void CloseScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601776D token=0x601776D RVA=unavailable");
        }

        [Token(Token = "0x601776E")]
        public void CloseScreenForced()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601776E token=0x601776E RVA=unavailable");
        }

        [Token(Token = "0x601776F")]
        public Task<bool> TryCloseScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601776F token=0x601776F RVA=unavailable");
        }

        [Token(Token = "0x6017770")]
        public Task<bool> CloseSelf(bool forced)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017770 token=0x6017770 RVA=unavailable");
        }

        [Token(Token = "0x6017771")]
        public Task<bool> ShowPreviousKeyScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017771 token=0x6017771 RVA=unavailable");
        }

        [Token(Token = "0x6017772")]
        public Task<bool> ReturnToRootScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017772 token=0x6017772 RVA=unavailable");
        }

        [Token(Token = "0x6017773")]
        protected virtual void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017773 token=0x6017773 RVA=unavailable");
        }

        [Token(Token = "0x6017774")]
        protected virtual Task DisplayScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017774 token=0x6017774 RVA=unavailable");
        }

        [Token(Token = "0x6017775")]
        protected void RegisterInput()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017775 token=0x6017775 RVA=unavailable");
        }

        [Token(Token = "0x6017776")]
        protected virtual Task<bool> CloseScreenInterruption(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017776 token=0x6017776 RVA=unavailable");
        }

        [Token(Token = "0x6017777")]
        protected virtual bool ShowScreenAsPrevious()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017777 token=0x6017777 RVA=unavailable");
        }

        [Token(Token = "0x6017778")]
        protected void InitScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017778 token=0x6017778 RVA=unavailable");
        }

        [Token(Token = "0x6017779")]
        protected virtual void ShowAction(TScreen screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017779 token=0x6017779 RVA=unavailable");
        }

        [Token(Token = "0x601777A")]
        protected virtual Task<bool> CloseCurrentScreen(bool forced)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601777A token=0x601777A RVA=unavailable");
        }

        [Token(Token = "0x601777B")]
        [AsyncStateMachine(typeof(ScreenController<,>._003CPrepareShow_003Ed__64))]
        private Task<bool> PrepareShow(EScreenState screenState, bool forced)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601777B token=0x601777B RVA=unavailable");
        }

        [Token(Token = "0x601777C")]
        private void QueueScreen(EScreenState screenState, bool simulate)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601777C token=0x601777C RVA=unavailable");
        }

        [Token(Token = "0x601777D")]
        [AsyncStateMachine(typeof(ScreenController<,>._003CTryCloseScreen_003Ed__66))]
        private Task<bool> TryCloseScreen(bool forced, EScreenOrder order)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601777D token=0x601777D RVA=unavailable");
        }

        [Token(Token = "0x601777E")]
        private void InvokeCloseAndRelease()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601777E token=0x601777E RVA=unavailable");
        }

        [Token(Token = "0x601777F")]
        protected virtual void CloseAllWindows()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601777F token=0x601777F RVA=unavailable");
        }

        [Token(Token = "0x6017780")]
        private void ShowPreviousScreen(EScreenOrder order)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017780 token=0x6017780 RVA=unavailable");
        }

        [Token(Token = "0x6017781")]
        private IBaseScreenController<TScreenType> GetPreviousScreen(EScreenOrder order)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017781 token=0x6017781 RVA=unavailable");
        }

        [Token(Token = "0x6017782")]
        private void OnShowStart()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017782 token=0x6017782 RVA=unavailable");
        }

        [Token(Token = "0x6017783")]
        private void EFT_002EUI_002EScreens_002EIBaseScreenController_003CTScreenType_003E_002EQueueScreen(EScreenState screenState)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017783 token=0x6017783 RVA=unavailable");
        }

        [Token(Token = "0x6017784")]
        private void EFT_002EUI_002EScreens_002EIBaseScreenController_003CTScreenType_003E_002ERestoreScreen()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017784 token=0x6017784 RVA=unavailable");
        }

        [Token(Token = "0x6017785")]
        private void EFT_002EUI_002EScreens_002EIBaseScreenController_003CTScreenType_003E_002EShowScreenAsPrevious()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017785 token=0x6017785 RVA=unavailable");
        }

        [Token(Token = "0x6017786")]
        protected void Switch(EStateSwitcher switcher, Action<bool> action)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017786 token=0x6017786 RVA=unavailable");
        }

        [Token(Token = "0x6017787")]
        protected void SwitchTaskBarButtons(EStateSwitcher switcher, Action<bool, string> action, [Optional] string customTooltip)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017787 token=0x6017787 RVA=unavailable");
        }

        [Token(Token = "0x6017788")]
        protected ScreenController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017788 token=0x6017788 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003DC6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003DC7")]
        private struct _003C_003CToggleScreen_003Eg__TryToggleScreen_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x4013F23")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013F24")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4013F25")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public _003C_003Ec__DisplayClass30_0 _003C_003E4__this;

            [Token(Token = "0x4013F26")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x6017791")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017791 token=0x6017791 RVA=unavailable");
            }

            [Token(Token = "0x6017792")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017792 token=0x6017792 RVA=unavailable");
            }
        }

        [Token(Token = "0x4013F20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ScreenManager<TScreenType> _003C_003E4__this;

        [Token(Token = "0x4013F21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TScreenType screenType;

        [Token(Token = "0x4013F22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action showAction;

        [Token(Token = "0x601778F")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601778F token=0x601778F RVA=unavailable");
        }

        [Token(Token = "0x6017790")]
        [AsyncStateMachine(typeof(ScreenManager<>._003C_003Ec__DisplayClass30_0._003C_003CToggleScreen_003Eg__TryToggleScreen_007C0_003Ed))]
        internal Task _003CToggleScreen_003Eg__TryToggleScreen_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017790 token=0x6017790 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003DC8")]
    [CompilerGenerated]
    private struct _003CCloseAllScreens_003Ed__34 : IAsyncStateMachine
    {
        [Token(Token = "0x4013F27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013F28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4013F29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ScreenManager<TScreenType> _003C_003E4__this;

        [Token(Token = "0x4013F2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool forced;

        [Token(Token = "0x4013F2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6017793")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017793 token=0x6017793 RVA=unavailable");
        }

        [Token(Token = "0x6017794")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017794 token=0x6017794 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003DC9")]
    [CompilerGenerated]
    private struct _003CShowScreenSequence_003Ed__29 : IAsyncStateMachine
    {
        [Token(Token = "0x4013F2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013F2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4013F2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IBaseScreenController<TScreenType>[] controllers;

        [Token(Token = "0x4013F2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ScreenManager<TScreenType> _003C_003E4__this;

        [Token(Token = "0x4013F30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool rootFirstScreen;

        [Token(Token = "0x4013F31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool queueLastScreen;

        [Token(Token = "0x4013F32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private int _003ClastIndex_003E5__2;

        [Token(Token = "0x4013F33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6017795")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017795 token=0x6017795 RVA=unavailable");
        }

        [Token(Token = "0x6017796")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017796 token=0x6017796 RVA=unavailable");
        }
    }

    [Token(Token = "0x4013EFC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static ScreenManager<TScreenType> _privateInstance;

    [Token(Token = "0x4013EFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<TScreenType> m_OnScreenChanged;

    [Token(Token = "0x4013EFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Dictionary<TScreenType, UIScreen> _screens;

    [Token(Token = "0x4013EFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private InputNode _inputNode;

    [Token(Token = "0x4013F00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private IBaseScreenController<TScreenType> _currentScreenController;

    [Token(Token = "0x17003B54")]
    public IScreenController<TScreenType> CurrentScreenController
    {
        [Token(Token = "0x601773B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601773B token=0x601773B RVA=unavailable"); }
    }

    [Token(Token = "0x17003B55")]
    public TScreenType RootScreenType
    {
        [Token(Token = "0x601773C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601773C token=0x601773C RVA=unavailable"); }
    }

    [Token(Token = "0x17003B56")]
    protected virtual IBaseScreenController<TScreenType> CurrentBaseScreenController
    {
        [Token(Token = "0x601773D")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601773D token=0x601773D RVA=unavailable"); }
        [Token(Token = "0x601773E")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601773E token=0x601773E RVA=unavailable"); }
    }

    [Token(Token = "0x17003B57")]
    private Enum EFT_002EUI_002EScreens_002EIScreenManager_002ECurrentScreenType
    {
        [Token(Token = "0x601773F")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601773F token=0x601773F RVA=unavailable"); }
    }

    [Token(Token = "0x140004B2")]
    public event Action<TScreenType> OnScreenChanged
    {
        [Token(Token = "0x6017739")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017739 token=0x6017739 RVA=unavailable"); }
        [Token(Token = "0x601773A")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601773A token=0x601773A RVA=unavailable"); }
    }

    [Token(Token = "0x6017740")]
    protected ScreenManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017740 token=0x6017740 RVA=unavailable");
    }

    [Token(Token = "0x6017741")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017741 token=0x6017741 RVA=unavailable");
    }

    [Token(Token = "0x6017742")]
    private Task<bool> EFT_002EUI_002EScreens_002EIScreenManager_002ECloseAllScreens(bool forced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017742 token=0x6017742 RVA=unavailable");
    }

    [Token(Token = "0x6017743")]
    public void SetInputNode(InputNode inputNode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017743 token=0x6017743 RVA=unavailable");
    }

    [Token(Token = "0x6017744")]
    public void ReleaseScreen<TController, TScreen>(TScreenType screenType, BaseScreen<TController, TScreen, TScreenType> screen)
        where TController : ScreenController<TController, TScreen>
        where TScreen : BaseScreen<TController, TScreen, TScreenType>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017744 token=0x6017744 RVA=unavailable");
    }

    [Token(Token = "0x6017745")]
    public void RegisterScreen<TController, TScreen>(TScreenType screenType, BaseScreen<TController, TScreen, TScreenType> screen)
        where TController : ScreenController<TController, TScreen>
        where TScreen : BaseScreen<TController, TScreen, TScreenType>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017745 token=0x6017745 RVA=unavailable");
    }

    [Token(Token = "0x6017746")]
    private bool RegisterInput<TController, TScreen>(TScreen screen)
        where TController : ScreenController<TController, TScreen>
        where TScreen : BaseScreen<TController, TScreen, TScreenType>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017746 token=0x6017746 RVA=unavailable");
    }

    [Token(Token = "0x6017747")]
    private bool UnregisterInput<TController, TScreen>(TScreen screen)
        where TController : ScreenController<TController, TScreen>
        where TScreen : BaseScreen<TController, TScreen, TScreenType>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017747 token=0x6017747 RVA=unavailable");
    }

    [Token(Token = "0x6017748")]
    public Task<bool> TryCloseAllScreens()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017748 token=0x6017748 RVA=unavailable");
    }

    [Token(Token = "0x6017749")]
    public Task<bool> ForceCloseAllScreens()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017749 token=0x6017749 RVA=unavailable");
    }

    [Token(Token = "0x601774A")]
    public void CloseAllScreensForced()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601774A token=0x601774A RVA=unavailable");
    }

    [Token(Token = "0x601774B")]
    public void CloseCurrentScreenForced()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601774B token=0x601774B RVA=unavailable");
    }

    [Token(Token = "0x601774C")]
    [AsyncStateMachine(typeof(ScreenManager<>._003CShowScreenSequence_003Ed__29))]
    public Task<bool> ShowScreenSequence(
        bool rootFirstScreen,
        bool queueLastScreen,
        params IBaseScreenController<TScreenType>[] controllers
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601774C token=0x601774C RVA=unavailable");
    }

    [Token(Token = "0x601774D")]
    public void ToggleScreen(TScreenType screenType, [Optional] Action showAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601774D token=0x601774D RVA=unavailable");
    }

    [Token(Token = "0x601774E")]
    public bool CheckCurrentScreen(TScreenType screenType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601774E token=0x601774E RVA=unavailable");
    }

    [Token(Token = "0x601774F")]
    public Task<bool> TryReturnToKeyScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601774F token=0x601774F RVA=unavailable");
    }

    [Token(Token = "0x6017750")]
    public Task<bool> TryReturnToRootScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017750 token=0x6017750 RVA=unavailable");
    }

    [Token(Token = "0x6017751")]
    [AsyncStateMachine(typeof(ScreenManager<>._003CCloseAllScreens_003Ed__34))]
    private Task<bool> CloseAllScreens(bool forced)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017751 token=0x6017751 RVA=unavailable");
    }

    [Token(Token = "0x6017752")]
    private bool TryGetScreen(TScreenType screenType, out UIScreen screen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017752 token=0x6017752 RVA=unavailable");
    }
}
