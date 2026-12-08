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
using EFT.UI.Screens;
using Il2CppDummyDll;
using PlayerIcons;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200379B")]
public abstract class AccountSideSelectionScreen<TController, TScreenType>
    : BaseScreen<TController, AccountSideSelectionScreen<TController, TScreenType>, TScreenType>
    where TController : ScreenManager<TScreenType>.ScreenController<TController, AccountSideSelectionScreen<TController, TScreenType>>,
        ISideSelectionScreenController
    where TScreenType : struct, Enum
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200379C")]
    [CompilerGenerated]
    private struct _003CNextButtonPressedHandlerAsync_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x4011E26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011E27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011E28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AccountSideSelectionScreen<TController, TScreenType> _003C_003E4__this;

        [Token(Token = "0x4011E29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4011E2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x6015556")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015556 token=0x6015556 RVA=unavailable");
        }

        [Token(Token = "0x6015557")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015557 token=0x6015557 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200379D")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x4011E2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011E2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011E2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AccountSideSelectionScreen<TController, TScreenType> _003C_003E4__this;

        [Token(Token = "0x4011E2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool canCancel;

        [Token(Token = "0x4011E2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CreateProfileOperation.PreliminaryProfileData profileData;

        [Token(Token = "0x4011E30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IClientSession session;

        [Token(Token = "0x4011E31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Profile bearProfile;

        [Token(Token = "0x4011E32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Profile usecProfile;

        [Token(Token = "0x4011E33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string reservedNickname;

        [Token(Token = "0x4011E34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015558")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015558 token=0x6015558 RVA=unavailable");
        }

        [Token(Token = "0x6015559")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015559 token=0x6015559 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200379E")]
    [CompilerGenerated]
    private struct _003CShowAnotherState_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x4011E35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011E36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011E37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AccountSideSelectionScreen<TController, TScreenType> _003C_003E4__this;

        [Token(Token = "0x4011E38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int stateIndex;

        [Token(Token = "0x4011E39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private EftScreenState _003CnewState_003E5__2;

        [Token(Token = "0x4011E3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601555A")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601555A token=0x601555A RVA=unavailable");
        }

        [Token(Token = "0x601555B")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601555B token=0x601555B RVA=unavailable");
        }
    }

    [Token(Token = "0x4011E14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private SideSelectionState _sideSelectionState;

    [Token(Token = "0x4011E15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private HeadSelectionState _headSelectionState;

    [Token(Token = "0x4011E16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private SeasonalCommonPerksState _seasonalCommonPerksState;

    [Token(Token = "0x4011E17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private SeasonalPersonalPerksState _seasonalPersonalPerksState;

    [Token(Token = "0x4011E18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private DefaultUIButton _nextButton;

    [Token(Token = "0x4011E19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4011E1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x4011E1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [SerializeField]
    private PlayerIconCreatorSettings _materialSettings;

    [Token(Token = "0x4011E1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private List<EftScreenState> _registeredStates;

    [Token(Token = "0x4011E1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _currentSelectedStateIndex;

    [Token(Token = "0x4011E1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _interactive;

    [Token(Token = "0x4011E1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _canCancel;

    [Token(Token = "0x4011E20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private PlayerIconCreatorMaterialChanger _materialChanger;

    [Token(Token = "0x4011E21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _isNicknameValid;

    [Token(Token = "0x4011E22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _isNicknameCheckAwaiting;

    [Token(Token = "0x4011E23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _isNicknameForceSubmitted;

    [Token(Token = "0x4011E24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private CreateProfileOperation.PreliminaryProfileData _profileData;

    [Token(Token = "0x4011E25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _seasonalPerksEnabled;

    [Token(Token = "0x6015542")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015542 token=0x6015542 RVA=unavailable");
    }

    [Token(Token = "0x6015543")]
    public override void Show(TController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015543 token=0x6015543 RVA=unavailable");
    }

    [Token(Token = "0x6015544")]
    [AsyncStateMachine(typeof(AccountSideSelectionScreen<,>._003CShow_003Ed__20))]
    private Task Show(
        Profile bearProfile,
        Profile usecProfile,
        CreateProfileOperation.PreliminaryProfileData profileData,
        IClientSession session,
        bool canCancel,
        string reservedNickname
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015544 token=0x6015544 RVA=unavailable");
    }

    [Token(Token = "0x6015545")]
    [AsyncStateMachine(typeof(AccountSideSelectionScreen<,>._003CShowAnotherState_003Ed__21))]
    private Task ShowAnotherState(int stateIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015545 token=0x6015545 RVA=unavailable");
    }

    [Token(Token = "0x6015546")]
    private void StateReadyHandler(bool ready)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015546 token=0x6015546 RVA=unavailable");
    }

    [Token(Token = "0x6015547")]
    private void UpdateNextButtonState(EftScreenState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015547 token=0x6015547 RVA=unavailable");
    }

    [Token(Token = "0x6015548")]
    private void ShowNextScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015548 token=0x6015548 RVA=unavailable");
    }

    [Token(Token = "0x6015549")]
    private void ShowPreviousScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015549 token=0x6015549 RVA=unavailable");
    }

    [Token(Token = "0x601554A")]
    private void NextButtonPressedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601554A token=0x601554A RVA=unavailable");
    }

    [Token(Token = "0x601554B")]
    [AsyncStateMachine(typeof(AccountSideSelectionScreen<,>._003CNextButtonPressedHandlerAsync_003Ed__27))]
    private Task NextButtonPressedHandlerAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601554B token=0x601554B RVA=unavailable");
    }

    [Token(Token = "0x601554C")]
    private bool IsSeasonalPerksEnabled(IClientSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601554C token=0x601554C RVA=unavailable");
    }

    [Token(Token = "0x601554D")]
    private bool IsSeasonalPersonalState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601554D token=0x601554D RVA=unavailable");
    }

    [Token(Token = "0x601554E")]
    private void BackButtonPressedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601554E token=0x601554E RVA=unavailable");
    }

    [Token(Token = "0x601554F")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601554F token=0x601554F RVA=unavailable");
    }

    [Token(Token = "0x6015550")]
    private void SubmitNicknameHandler(string nickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015550 token=0x6015550 RVA=unavailable");
    }

    [Token(Token = "0x6015551")]
    public void NicknameError(ENicknameError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015551 token=0x6015551 RVA=unavailable");
    }

    [Token(Token = "0x6015552")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015552 token=0x6015552 RVA=unavailable");
    }

    [Token(Token = "0x6015553")]
    private void SetScreenInteractionLocked(bool locked)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015553 token=0x6015553 RVA=unavailable");
    }

    [Token(Token = "0x6015554")]
    protected AccountSideSelectionScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015554 token=0x6015554 RVA=unavailable");
    }

    [Token(Token = "0x6015555")]
    [CompilerGenerated]
    private void _003CShowPreviousScreen_003Eb__25_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015555 token=0x6015555 RVA=unavailable");
    }
}
