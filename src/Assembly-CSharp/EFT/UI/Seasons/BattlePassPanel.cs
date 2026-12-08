// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.SeasonBP;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FCC")]
public sealed class BattlePassPanel : UIInputNode
{
    [Token(Token = "0x2003FCD")]
    public sealed class BattlePassTabController : UIElementTabController<BattlePassPanel>
    {
        [Token(Token = "0x4014B48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly BattlePassController _controller;

        [Token(Token = "0x4014B49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly IImageLoader _imageLoader;

        [Token(Token = "0x601856A")]
        [Address(RVA = "0x18FFDD0", Offset = "0x18FE7D0", VA = "0x1818FFDD0")]
        public BattlePassTabController(BattlePassPanel content, BattlePassController controller, IImageLoader imageLoader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601856A token=0x601856A RVA=0x18FFDD0");
        }

        [Token(Token = "0x601856B")]
        [Address(RVA = "0x18FFF20", Offset = "0x18FE920", VA = "0x1818FFF20", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601856B token=0x601856B RVA=0x18FFF20");
        }
    }

    [Token(Token = "0x2003FCE")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4014B4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action _003C0_003E__OpenShop;
    }

    [Token(Token = "0x2003FCF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x4014B4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BattlePassPanel _003C_003E4__this;

        [Token(Token = "0x4014B4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BattlePassExchangeWindowContext context;

        [Token(Token = "0x601856C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601856C token=0x601856C RVA=0x6C2000");
        }

        [Token(Token = "0x601856D")]
        [Address(RVA = "0x1900000", Offset = "0x18FEA00", VA = "0x181900000")]
        internal Task _003CShowExchangeWindow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601856D token=0x601856D RVA=0x1900000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FD0")]
    [CompilerGenerated]
    private struct _003CExchangeDocumentsAsync_003Ed__31 : IAsyncStateMachine
    {
        [Token(Token = "0x4014B4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014B4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4014B4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassPanel _003C_003E4__this;

        [Token(Token = "0x4014B50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BattlePassDocumentExchangeSelection selection;

        [Token(Token = "0x4014B51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4014B52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x601856E")]
        [Address(RVA = "0x1900030", Offset = "0x18FEA30", VA = "0x181900030", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601856E token=0x601856E RVA=0x1900030");
        }

        [Token(Token = "0x601856F")]
        [Address(RVA = "0x1900870", Offset = "0x18FF270", VA = "0x181900870", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601856F token=0x601856F RVA=0x1900870");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FD1")]
    [CompilerGenerated]
    private struct _003CHandoverRewardAsync_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x4014B53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014B54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014B55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassPanel _003C_003E4__this;

        [Token(Token = "0x4014B56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private BattlePassReward _003Creward_003E5__2;

        [Token(Token = "0x4014B57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Rect _003CimageSize_003E5__3;

        [Token(Token = "0x4014B58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private BattlePassController.BattlePassRewardHandover _003Chandover_003E5__4;

        [Token(Token = "0x4014B59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private CancellationToken _003CcancellationToken_003E5__5;

        [Token(Token = "0x4014B5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter<EBattlePassUniversalDocumentsHandoverResult> _003C_003Eu__1;

        [Token(Token = "0x4014B5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6018570")]
        [Address(RVA = "0x19008E0", Offset = "0x18FF2E0", VA = "0x1819008E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018570 token=0x6018570 RVA=0x19008E0");
        }

        [Token(Token = "0x6018571")]
        [Address(RVA = "0x19014D0", Offset = "0x18FFED0", VA = "0x1819014D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018571 token=0x6018571 RVA=0x19014D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FD2")]
    [CompilerGenerated]
    private struct _003CTryExecute_003Ed__30 : IAsyncStateMachine
    {
        [Token(Token = "0x4014B5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014B5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014B5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassPanel _003C_003E4__this;

        [Token(Token = "0x4014B5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Func<Task> task;

        [Token(Token = "0x4014B60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4014B61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4014B62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x6018572")]
        [Address(RVA = "0x1901530", Offset = "0x18FFF30", VA = "0x181901530", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018572 token=0x6018572 RVA=0x1901530");
        }

        [Token(Token = "0x6018573")]
        [Address(RVA = "0x1901920", Offset = "0x1900320", VA = "0x181901920", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018573 token=0x6018573 RVA=0x1901920");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FD3")]
    [CompilerGenerated]
    private struct _003CWaitExchangeWindowResult_003Ed__29 : IAsyncStateMachine
    {
        [Token(Token = "0x4014B63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014B64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014B65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassExchangeWindowContext context;

        [Token(Token = "0x4014B66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BattlePassPanel _003C_003E4__this;

        [Token(Token = "0x4014B67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Task<BattlePassDocumentExchangeSelection> _003CacceptTask_003E5__2;

        [Token(Token = "0x4014B68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationToken _003CcancellationToken_003E5__3;

        [Token(Token = "0x4014B69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Task<BattlePassDocumentExchangeSelection>> _003C_003Eu__1;

        [Token(Token = "0x4014B6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x4014B6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<IResult> _003C_003Eu__3;

        [Token(Token = "0x6018574")]
        [Address(RVA = "0x1901980", Offset = "0x1900380", VA = "0x181901980", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018574 token=0x6018574 RVA=0x1901980");
        }

        [Token(Token = "0x6018575")]
        [Address(RVA = "0x1902880", Offset = "0x1901280", VA = "0x181902880", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018575 token=0x6018575 RVA=0x1902880");
        }
    }

    [Token(Token = "0x4014B34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private BattlePassRewardPageView _rewardPage;

    [Token(Token = "0x4014B35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [SerializeField]
    private BattlePassRewardPageControlsView _rewardPageControls;

    [Token(Token = "0x4014B36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private BattlePassRewardFullView _rewardView;

    [Token(Token = "0x4014B37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private BattlePassInventoryItemsView _inventoryItems;

    [Token(Token = "0x4014B38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private BattlePassRewardRequirementsView _requirements;

    [Token(Token = "0x4014B39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private DefaultUiButtonNewStyle _handOwerButton;

    [Token(Token = "0x4014B3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUiButtonNewStyle _buyButton;

    [Token(Token = "0x4014B3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUiButtonNewStyle _exchangeButton;

    [Token(Token = "0x4014B3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private MouseEventPropagator _scrollHandler;

    [Token(Token = "0x4014B3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private BattlePassUITutorial _tutorial;

    [Token(Token = "0x4014B3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _raycastBlocker;

    [Token(Token = "0x4014B3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Button _tutorialButton;

    [Token(Token = "0x4014B40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private BattlePassRewardReceivedPanel _rewardReceivedPanel;

    [Token(Token = "0x4014B41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private BattlePass _battlePass;

    [Token(Token = "0x4014B42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private BattlePassController _controller;

    [Token(Token = "0x4014B43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private IBattlePassPage _currentPage;

    [Token(Token = "0x4014B44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private BattlePassReward _currentReward;

    [Token(Token = "0x4014B45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private IImageLoader _imageLoader;

    [Token(Token = "0x4014B46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private bool _pageBlock;

    [Token(Token = "0x4014B47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private readonly List<BattlePassReward> _allRewards;

    [Token(Token = "0x6018553")]
    [Address(RVA = "0x18FD570", Offset = "0x18FBF70", VA = "0x1818FD570")]
    public void Show(BattlePass battlePass, BattlePassController controller, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018553 token=0x6018553 RVA=0x18FD570");
    }

    [Token(Token = "0x6018554")]
    [Address(RVA = "0x18FE7C0", Offset = "0x18FD1C0", VA = "0x1818FE7C0")]
    private void ScrollHandler(PointerEventData pointerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018554 token=0x6018554 RVA=0x18FE7C0");
    }

    [Token(Token = "0x6018555")]
    [Address(RVA = "0x18FE980", Offset = "0x18FD380", VA = "0x1818FE980")]
    private void SelectReward(BattlePassReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018555 token=0x6018555 RVA=0x18FE980");
    }

    [Token(Token = "0x6018556")]
    [Address(RVA = "0x18FEB40", Offset = "0x18FD540", VA = "0x1818FEB40")]
    private void RefreshCurrentReward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018556 token=0x6018556 RVA=0x18FEB40");
    }

    [Token(Token = "0x6018557")]
    [Address(RVA = "0x18FEC40", Offset = "0x18FD640", VA = "0x1818FEC40")]
    private void ShowExchangeWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018557 token=0x6018557 RVA=0x18FEC40");
    }

    [Token(Token = "0x6018558")]
    [Address(RVA = "0x18FEF10", Offset = "0x18FD910", VA = "0x1818FEF10")]
    private void HandoverRewardHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018558 token=0x6018558 RVA=0x18FEF10");
    }

    [Token(Token = "0x6018559")]
    [Address(RVA = "0x18FF020", Offset = "0x18FDA20", VA = "0x1818FF020")]
    [AsyncStateMachine(typeof(_003CHandoverRewardAsync_003Ed__27))]
    private Task HandoverRewardAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018559 token=0x6018559 RVA=0x18FF020");
    }

    [Token(Token = "0x601855A")]
    [Address(RVA = "0x18FF1F0", Offset = "0x18FDBF0", VA = "0x1818FF1F0")]
    private static void OpenShop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601855A token=0x601855A RVA=0x18FF1F0");
    }

    [Token(Token = "0x601855B")]
    [Address(RVA = "0x18FF300", Offset = "0x18FDD00", VA = "0x1818FF300")]
    [AsyncStateMachine(typeof(_003CWaitExchangeWindowResult_003Ed__29))]
    private Task WaitExchangeWindowResult(BattlePassExchangeWindowContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601855B token=0x601855B RVA=0x18FF300");
    }

    [Token(Token = "0x601855C")]
    [Address(RVA = "0x18FF520", Offset = "0x18FDF20", VA = "0x1818FF520")]
    [AsyncStateMachine(typeof(_003CTryExecute_003Ed__30))]
    private Task TryExecute(Func<Task> task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601855C token=0x601855C RVA=0x18FF520");
    }

    [Token(Token = "0x601855D")]
    [Address(RVA = "0x18FF730", Offset = "0x18FE130", VA = "0x1818FF730")]
    [AsyncStateMachine(typeof(_003CExchangeDocumentsAsync_003Ed__31))]
    private Task<IResult> ExchangeDocumentsAsync(BattlePassDocumentExchangeSelection selection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601855D token=0x601855D RVA=0x18FF730");
    }

    [Token(Token = "0x601855E")]
    [Address(RVA = "0x18FF930", Offset = "0x18FE330", VA = "0x1818FF930")]
    private void UpdateHandoverButton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601855E token=0x601855E RVA=0x18FF930");
    }

    [Token(Token = "0x601855F")]
    [Address(RVA = "0x18FF990", Offset = "0x18FE390", VA = "0x1818FF990")]
    private void SetHandoverButtonActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601855F token=0x601855F RVA=0x18FF990");
    }

    [Token(Token = "0x6018560")]
    [Address(RVA = "0x18FFA90", Offset = "0x18FE490", VA = "0x1818FFA90")]
    private bool CanHandoverRewardItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018560 token=0x6018560 RVA=0x18FFA90");
    }

    [Token(Token = "0x6018561")]
    [Address(RVA = "0x18FFAD0", Offset = "0x18FE4D0", VA = "0x1818FFAD0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018561 token=0x6018561 RVA=0x18FFAD0");
    }

    [Token(Token = "0x6018562")]
    [Address(RVA = "0x142C8A0", Offset = "0x142B2A0", VA = "0x18142C8A0", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018562 token=0x6018562 RVA=0x142C8A0");
    }

    [Token(Token = "0x6018563")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018563 token=0x6018563 RVA=0x90B070");
    }

    [Token(Token = "0x6018564")]
    [Address(RVA = "0x18FFB50", Offset = "0x18FE550", VA = "0x1818FFB50")]
    public BattlePassPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018564 token=0x6018564 RVA=0x18FFB50");
    }

    [Token(Token = "0x6018565")]
    [Address(RVA = "0x18FFC20", Offset = "0x18FE620", VA = "0x1818FFC20")]
    [CompilerGenerated]
    private void _003CShow_003Eb__21_0(IBattlePassPage page)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018565 token=0x6018565 RVA=0x18FFC20");
    }

    [Token(Token = "0x6018566")]
    [Address(RVA = "0x18FF930", Offset = "0x18FE330", VA = "0x1818FF930")]
    [CompilerGenerated]
    private void _003CShow_003Eb__21_1(BattlePassItem _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018566 token=0x6018566 RVA=0x18FF930");
    }

    [Token(Token = "0x6018567")]
    [Address(RVA = "0x18FFCB0", Offset = "0x18FE6B0", VA = "0x1818FFCB0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__21_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018567 token=0x6018567 RVA=0x18FFCB0");
    }

    [Token(Token = "0x6018568")]
    [Address(RVA = "0x18FFD80", Offset = "0x18FE780", VA = "0x1818FFD80")]
    [CompilerGenerated]
    private void _003CShow_003Eb__21_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018568 token=0x6018568 RVA=0x18FFD80");
    }

    [Token(Token = "0x6018569")]
    [Address(RVA = "0x18FFDB0", Offset = "0x18FE7B0", VA = "0x1818FFDB0")]
    [CompilerGenerated]
    private void _003CShow_003Eg__RewardClaimedHandler_007C21_4(BattlePassReward reward)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018569 token=0x6018569 RVA=0x18FFDB0");
    }
}
