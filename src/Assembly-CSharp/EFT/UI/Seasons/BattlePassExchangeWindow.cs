// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using Diz.Binding;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.SeasonBP;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Seasons;

[Token(Token = "0x2003FB8")]
public sealed class BattlePassExchangeWindow : Window<BattlePassExchangeWindowContext>
{
    [Token(Token = "0x2003FB9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass55_0
    {
        [Token(Token = "0x4014AE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BattlePassExchangeWindow _003C_003E4__this;

        [Token(Token = "0x4014AEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x601851C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass55_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601851C token=0x601851C RVA=0x6C2000");
        }

        [Token(Token = "0x601851D")]
        [Address(RVA = "0x18F74D0", Offset = "0x18F5ED0", VA = "0x1818F74D0")]
        internal void _003CResetAfterExchange_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601851D token=0x601851D RVA=0x18F74D0");
        }
    }

    [Token(Token = "0x2003FBA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass56_0
    {
        [Token(Token = "0x4014AEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CanvasGroup state;

        [Token(Token = "0x601851E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass56_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601851E token=0x601851E RVA=0x6C2000");
        }

        [Token(Token = "0x601851F")]
        [Address(RVA = "0x14E6180", Offset = "0x14E4B80", VA = "0x1814E6180")]
        internal void _003CSetAcceptState_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601851F token=0x601851F RVA=0x14E6180");
        }
    }

    [Token(Token = "0x2003FBB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass76_0
    {
        [Token(Token = "0x4014AEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BattlePassDocumentScheme scheme;

        [Token(Token = "0x6018520")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass76_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018520 token=0x6018520 RVA=0x6C2000");
        }

        [Token(Token = "0x6018521")]
        [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860")]
        internal bool _003CGetSourceItemState_003Eb__0(BattlePassDocumentScheme selected)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018521 token=0x6018521 RVA=0xB01860");
        }
    }

    [Token(Token = "0x2003FBC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass77_0
    {
        [Token(Token = "0x4014AED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BattlePassDocumentScheme document;

        [Token(Token = "0x6018522")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass77_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018522 token=0x6018522 RVA=0x6C2000");
        }

        [Token(Token = "0x6018523")]
        [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860")]
        internal bool _003CUpdateTargetItemsState_003Eb__0(BattlePassDocumentScheme selected)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018523 token=0x6018523 RVA=0xB01860");
        }
    }

    [Token(Token = "0x2003FBD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass85_0
    {
        [Token(Token = "0x4014AEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BattlePassDocumentScheme document;

        [Token(Token = "0x6018524")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass85_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018524 token=0x6018524 RVA=0x6C2000");
        }

        [Token(Token = "0x6018525")]
        [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860")]
        internal bool _003CCanSelectMoreDocuments_003Eb__0(BattlePassDocumentScheme selected)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018525 token=0x6018525 RVA=0xB01860");
        }
    }

    [Token(Token = "0x2003FBE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass89_0
    {
        [Token(Token = "0x4014AEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BattlePassDocumentScheme document;

        [Token(Token = "0x6018526")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass89_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018526 token=0x6018526 RVA=0x6C2000");
        }

        [Token(Token = "0x6018527")]
        [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860")]
        internal bool _003CSelectTarget_003Eb__0(BattlePassDocumentScheme selected)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018527 token=0x6018527 RVA=0xB01860");
        }

        [Token(Token = "0x6018528")]
        [Address(RVA = "0xB01860", Offset = "0xB00260", VA = "0x180B01860")]
        internal bool _003CSelectTarget_003Eb__1(BattlePassDocumentScheme selected)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018528 token=0x6018528 RVA=0xB01860");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FBF")]
    [CompilerGenerated]
    private struct _003CPushAnimationFromSelected_003Ed__88 : IAsyncStateMachine
    {
        [Token(Token = "0x4014AF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014AF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014AF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassExchangeDocumentView selected;

        [Token(Token = "0x4014AF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BattlePassExchangeDocumentView target;

        [Token(Token = "0x4014AF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private BattlePassExchangeDocumentView _003Cclone_003E5__2;

        [Token(Token = "0x4014AF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Tween> _003C_003Eu__1;

        [Token(Token = "0x6018529")]
        [Address(RVA = "0x18F7620", Offset = "0x18F6020", VA = "0x1818F7620", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018529 token=0x6018529 RVA=0x18F7620");
        }

        [Token(Token = "0x601852A")]
        [Address(RVA = "0x18F8090", Offset = "0x18F6A90", VA = "0x1818F8090", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601852A token=0x601852A RVA=0x18F8090");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FC0")]
    [CompilerGenerated]
    private struct _003CPushAnimationToSelected_003Ed__86 : IAsyncStateMachine
    {
        [Token(Token = "0x4014AF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014AF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014AF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassExchangeWindow _003C_003E4__this;

        [Token(Token = "0x4014AF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BattlePassExchangeDocumentView source;

        [Token(Token = "0x4014AFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private BattlePassExchangeDocumentView _003Cclone_003E5__2;

        [Token(Token = "0x4014AFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Tween> _003C_003Eu__1;

        [Token(Token = "0x601852B")]
        [Address(RVA = "0x18F80F0", Offset = "0x18F6AF0", VA = "0x1818F80F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601852B token=0x601852B RVA=0x18F80F0");
        }

        [Token(Token = "0x601852C")]
        [Address(RVA = "0x18F88E0", Offset = "0x18F72E0", VA = "0x1818F88E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601852C token=0x601852C RVA=0x18F88E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FC1")]
    [CompilerGenerated]
    private struct _003CRemoveSelectedDocumentAsync_003Ed__82 : IAsyncStateMachine
    {
        [Token(Token = "0x4014AFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014AFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014AFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassExchangeWindow _003C_003E4__this;

        [Token(Token = "0x4014AFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public (Item item, BattlePassExchangeDocumentView view) pair;

        [Token(Token = "0x4014B00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601852D")]
        [Address(RVA = "0x18F8940", Offset = "0x18F7340", VA = "0x1818F8940", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601852D token=0x601852D RVA=0x18F8940");
        }

        [Token(Token = "0x601852E")]
        [Address(RVA = "0x18F8F90", Offset = "0x18F7990", VA = "0x1818F8F90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601852E token=0x601852E RVA=0x18F8F90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FC2")]
    [CompilerGenerated]
    private struct _003CSetSelectedDocument_003Ed__90 : IAsyncStateMachine
    {
        [Token(Token = "0x4014B01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014B02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014B03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassExchangeWindow _003C_003E4__this;

        [Token(Token = "0x4014B04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BattlePassDocumentScheme document;

        [Token(Token = "0x4014B05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4014B06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601852F")]
        [Address(RVA = "0x18F8FF0", Offset = "0x18F79F0", VA = "0x1818F8FF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601852F token=0x601852F RVA=0x18F8FF0");
        }

        [Token(Token = "0x6018530")]
        [Address(RVA = "0x18F9550", Offset = "0x18F7F50", VA = "0x1818F9550", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018530 token=0x6018530 RVA=0x18F9550");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FC3")]
    [CompilerGenerated]
    private struct _003CSetSelectedItem_003Ed__91 : IAsyncStateMachine
    {
        [Token(Token = "0x4014B07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014B08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014B09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassExchangeWindow _003C_003E4__this;

        [Token(Token = "0x4014B0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4014B0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018531")]
        [Address(RVA = "0x18F95B0", Offset = "0x18F7FB0", VA = "0x1818F95B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018531 token=0x6018531 RVA=0x18F95B0");
        }

        [Token(Token = "0x6018532")]
        [Address(RVA = "0x18F9B20", Offset = "0x18F8520", VA = "0x1818F9B20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018532 token=0x6018532 RVA=0x18F9B20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FC4")]
    [CompilerGenerated]
    private struct _003CShowSelectedDocumentAfterAnimation_003Ed__87 : IAsyncStateMachine
    {
        [Token(Token = "0x4014B0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014B0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014B0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassExchangeDocumentView source;

        [Token(Token = "0x4014B0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BattlePassExchangeWindow _003C_003E4__this;

        [Token(Token = "0x4014B10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public BattlePassExchangeDocumentView target;

        [Token(Token = "0x4014B11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public CanvasGroup canvasGroup;

        [Token(Token = "0x4014B12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private CancellationToken _003CcancellationToken_003E5__2;

        [Token(Token = "0x4014B13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018533")]
        [Address(RVA = "0x18F9B80", Offset = "0x18F8580", VA = "0x1818F9B80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018533 token=0x6018533 RVA=0x18F9B80");
        }

        [Token(Token = "0x6018534")]
        [Address(RVA = "0x18FA040", Offset = "0x18F8A40", VA = "0x1818FA040", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018534 token=0x6018534 RVA=0x18FA040");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FC5")]
    [CompilerGenerated]
    private struct _003CSmoothBiasSelected_003Ed__83 : IAsyncStateMachine
    {
        [Token(Token = "0x4014B14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014B15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014B16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassExchangeDocumentView view;

        [Token(Token = "0x4014B17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private List<BattlePassExchangeDocumentView> _003Cbuffer_003E5__2;

        [Token(Token = "0x4014B18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x4014B19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Tween> _003C_003Eu__1;

        [Token(Token = "0x6018535")]
        [Address(RVA = "0x18FA0A0", Offset = "0x18F8AA0", VA = "0x1818FA0A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018535 token=0x6018535 RVA=0x18FA0A0");
        }

        [Token(Token = "0x6018536")]
        [Address(RVA = "0x18FAD70", Offset = "0x18F9770", VA = "0x1818FAD70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018536 token=0x6018536 RVA=0x18FAD70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003FC6")]
    [CompilerGenerated]
    private struct _003CUpdateCanAcceptTask_003Ed__71 : IAsyncStateMachine
    {
        [Token(Token = "0x4014B1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4014B1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4014B1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BattlePassExchangeWindow _003C_003E4__this;

        [Token(Token = "0x4014B1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6018537")]
        [Address(RVA = "0x18FADD0", Offset = "0x18F97D0", VA = "0x1818FADD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018537 token=0x6018537 RVA=0x18FADD0");
        }

        [Token(Token = "0x6018538")]
        [Address(RVA = "0x18FB030", Offset = "0x18F9A30", VA = "0x1818FB030", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018538 token=0x6018538 RVA=0x18FB030");
        }
    }

    [Token(Token = "0x4014AB9")]
    private const string TITLE = "UI/BattlePass/ExchangeDocuments";

    [Token(Token = "0x4014ABA")]
    private const string TOOLTIP_EXCHANGE_DESCRIPTION = "UI/BattlePass/ExchangeDocuments/Tooltip/ExchangeDescription";

    [Token(Token = "0x4014ABB")]
    private const string TOOLTIP_TARGET_DESCRIPTION = "UI/BattlePass/ExchangeDocuments/Tooltip/TargetDescription";

    [Token(Token = "0x4014ABC")]
    private const string TOOLTIP_MULTIPLE_DOCUMENTS = "UI/BattlePass/ExchangeDocuments/Tooltip/MultipleDocuments";

    [Token(Token = "0x4014ABD")]
    private const string TOOLTIP_REMOVE_DOCUMENT = "UI/BattlePass/ExchangeDocuments/Tooltip/RemoveDocument";

    [Token(Token = "0x4014ABE")]
    private const string TOOLTIP_SECRET_DOCUMENTS = "UI/BattlePass/ExchangeDocuments/Tooltip/SecretDocuments";

    [Token(Token = "0x4014ABF")]
    private const string TOOLTIP_EXCHANGE_CONDITIONS = "UI/BattlePass/ExchangeDocuments/Tooltip/CompleteExchangeConditions";

    [Token(Token = "0x4014AC0")]
    private const float ANIMATION_DURATION = 0.2f;

    [Token(Token = "0x4014AC1")]
    private const float ANIMATION_DURATION_FAST = 0.1f;

    [Token(Token = "0x4014AC2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private BattlePassExchangeDocumentView _sourceItemTemplate;

    [Token(Token = "0x4014AC3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private BattlePassExchangeDocumentView _targetItemTemplate;

    [Token(Token = "0x4014AC4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private BattlePassExchangeDocumentView _slotTemplate;

    [Token(Token = "0x4014AC5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private GameObject _slotsPlaceHoldersContainer;

    [Token(Token = "0x4014AC6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private GameObject _slotPlaceHolders;

    [Token(Token = "0x4014AC7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private RectTransform _sourceItemsContainer;

    [Token(Token = "0x4014AC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private RectTransform _targetItemsContainer;

    [Token(Token = "0x4014AC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private RectTransform _slotsContainer;

    [Token(Token = "0x4014ACA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TMP_Text _exchangeRateField;

    [Token(Token = "0x4014ACB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private DefaultUIButton _acceptButton;

    [Token(Token = "0x4014ACC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private GameObject[] _exchangeDisabledElements;

    [Token(Token = "0x4014ACD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private GameObject[] _exchangeEnabledElements;

    [Token(Token = "0x4014ACE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private Image _arrowToTheRight;

    [Token(Token = "0x4014ACF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private Image _arrowToTheLeft;

    [Token(Token = "0x4014AD0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private GameObject _rightSelectModePanel;

    [Token(Token = "0x4014AD1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private GameObject _exchangeDocumentsTarget;

    [Token(Token = "0x4014AD2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private GameObject _exchangeBoxesTarget;

    [Token(Token = "0x4014AD3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [SerializeField]
    private GameObject _slotsGroup;

    [Token(Token = "0x4014AD4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [SerializeField]
    private DefaultUiButtonNewStyle _setExchangeToDocuments;

    [Token(Token = "0x4014AD5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [SerializeField]
    private DefaultUiButtonNewStyle _setExchangeToBoxes;

    [Token(Token = "0x4014AD6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [SerializeField]
    private DefaultUiButtonNewStyle[] _backButtons;

    [Token(Token = "0x4014AD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [SerializeField]
    private PointerEventsProxy _infoButton;

    [Token(Token = "0x4014AD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [SerializeField]
    private Image _selectedItemImage;

    [Token(Token = "0x4014AD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [SerializeField]
    private GameObject _selectedItemImageLoader;

    [Token(Token = "0x4014ADA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [SerializeField]
    private CanvasGroup _acceptReadyState;

    [Token(Token = "0x4014ADB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [SerializeField]
    private CanvasGroup _acceptPendingState;

    [Token(Token = "0x4014ADC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    [SerializeField]
    private CanvasGroup _acceptSuccessState;

    [Token(Token = "0x4014ADD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private BattlePassController _controller;

    [Token(Token = "0x4014ADE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private IImageLoader _imageLoader;

    [Token(Token = "0x4014ADF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private readonly Dictionary<Item, BattlePassDocumentScheme> _documents;

    [Token(Token = "0x4014AE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private BattlePassDocumentScheme _targetDocument;

    [Token(Token = "0x4014AE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    private BattlePass _battlePass;

    [Token(Token = "0x4014AE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private readonly Dictionary<BattlePassExchangeDocumentView, BattlePassDocumentScheme> _selectedViews;

    [Token(Token = "0x4014AE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private readonly Dictionary<BattlePassDocumentScheme, BattlePassExchangeDocumentView> _targetItems;

    [Token(Token = "0x4014AE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private readonly Dictionary<BattlePassDocumentScheme, BattlePassExchangeDocumentView> _sourceItems;

    [Token(Token = "0x4014AE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private readonly BindableList<BattlePassDocumentScheme> _selectedDocuments;

    [Token(Token = "0x4014AE6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private EBattlePassExchangeMode _exchangeMode;

    [Token(Token = "0x4014AE7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E4")]
    private bool _exchangeOperationInProgress;

    [Token(Token = "0x4014AE8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E5")]
    private bool _inSuccessState;

    [Token(Token = "0x17003CC9")]
    protected override bool ShowOnTop
    {
        [Token(Token = "0x60184EA")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "35")]
        get
        {
            // Reimplemented token=0x060184EA nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x60184EB")]
    [Address(RVA = "0x18F05A0", Offset = "0x18EEFA0", VA = "0x1818F05A0")]
    private void ShowTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184EB token=0x60184EB RVA=0x18F05A0");
    }

    [Token(Token = "0x60184EC")]
    [Address(RVA = "0x18F0A30", Offset = "0x18EF430", VA = "0x1818F0A30")]
    private void HideTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184EC token=0x60184EC RVA=0x18F0A30");
    }

    [Token(Token = "0x60184ED")]
    [Address(RVA = "0x18F0AF0", Offset = "0x18EF4F0", VA = "0x1818F0AF0")]
    public BattlePassExchangeWindowContext Show(BattlePass battlePass, BattlePassController controller, IImageLoader imageLoader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184ED token=0x60184ED RVA=0x18F0AF0");
    }

    [Token(Token = "0x60184EE")]
    [Address(RVA = "0x18F16B0", Offset = "0x18F00B0", VA = "0x1818F16B0")]
    private void OnBackButtonClicked()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184EE token=0x60184EE RVA=0x18F16B0");
    }

    [Token(Token = "0x60184EF")]
    [Address(RVA = "0x18F16D0", Offset = "0x18F00D0", VA = "0x1818F16D0")]
    public void SetOperationInProgress(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184EF token=0x60184EF RVA=0x18F16D0");
    }

    [Token(Token = "0x60184F0")]
    [Address(RVA = "0x18F1710", Offset = "0x18F0110", VA = "0x1818F1710")]
    public void ResetAfterExchange(bool showState = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184F0 token=0x60184F0 RVA=0x18F1710");
    }

    [Token(Token = "0x60184F1")]
    [Address(RVA = "0x18F1FB0", Offset = "0x18F09B0", VA = "0x1818F1FB0")]
    private void SetAcceptState(CanvasGroup targetState, bool instant = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184F1 token=0x60184F1 RVA=0x18F1FB0");
    }

    [Token(Token = "0x60184F2")]
    [Address(RVA = "0x18F2430", Offset = "0x18F0E30", VA = "0x1818F2430")]
    private void UpdateExchangeEnabled(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184F2 token=0x60184F2 RVA=0x18F2430");
    }

    [Token(Token = "0x60184F3")]
    [Address(RVA = "0x18F25A0", Offset = "0x18F0FA0", VA = "0x1818F25A0")]
    private void SetLeftArrowState(bool state, bool instant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184F3 token=0x60184F3 RVA=0x18F25A0");
    }

    [Token(Token = "0x60184F4")]
    [Address(RVA = "0x18F2690", Offset = "0x18F1090", VA = "0x1818F2690")]
    private void UpdateRightArrowState(bool instant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184F4 token=0x60184F4 RVA=0x18F2690");
    }

    [Token(Token = "0x60184F5")]
    [Address(RVA = "0x18F2740", Offset = "0x18F1140", VA = "0x1818F2740")]
    private static float AnimationDuration(bool instant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184F5 token=0x60184F5 RVA=0x18F2740");
    }

    [Token(Token = "0x60184F6")]
    [Address(RVA = "0x18F2760", Offset = "0x18F1160", VA = "0x1818F2760")]
    private int ExchangeRate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184F6 token=0x60184F6 RVA=0x18F2760");
    }

    [Token(Token = "0x60184F7")]
    [Address(RVA = "0x18F27A0", Offset = "0x18F11A0", VA = "0x1818F27A0")]
    private void SetupSlotsCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184F7 token=0x60184F7 RVA=0x18F27A0");
    }

    [Token(Token = "0x60184F8")]
    [Address(RVA = "0x18F2EA0", Offset = "0x18F18A0", VA = "0x1818F2EA0")]
    private void UpdateTargets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184F8 token=0x60184F8 RVA=0x18F2EA0");
    }

    [Token(Token = "0x60184F9")]
    [Address(RVA = "0x18F2EF0", Offset = "0x18F18F0", VA = "0x1818F2EF0")]
    private void SetExchangeDocuments()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184F9 token=0x60184F9 RVA=0x18F2EF0");
    }

    [Token(Token = "0x60184FA")]
    [Address(RVA = "0x18F30A0", Offset = "0x18F1AA0", VA = "0x1818F30A0")]
    private void SetExchangeBoxes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184FA token=0x60184FA RVA=0x18F30A0");
    }

    [Token(Token = "0x60184FB")]
    [Address(RVA = "0x18F3380", Offset = "0x18F1D80", VA = "0x1818F3380")]
    private void Accept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184FB token=0x60184FB RVA=0x18F3380");
    }

    [Token(Token = "0x60184FC")]
    [Address(RVA = "0x18F3530", Offset = "0x18F1F30", VA = "0x1818F3530")]
    private void Rebuild()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184FC token=0x60184FC RVA=0x18F3530");
    }

    [Token(Token = "0x60184FD")]
    [Address(RVA = "0x18F38A0", Offset = "0x18F22A0", VA = "0x1818F38A0")]
    private void ResetSelectedImage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184FD token=0x60184FD RVA=0x18F38A0");
    }

    [Token(Token = "0x60184FE")]
    [Address(RVA = "0x18F38F0", Offset = "0x18F22F0", VA = "0x1818F38F0")]
    private bool HasDocuments()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184FE token=0x60184FE RVA=0x18F38F0");
    }

    [Token(Token = "0x60184FF")]
    [Address(RVA = "0x18F39C0", Offset = "0x18F23C0", VA = "0x1818F39C0")]
    private void UpdateCanAccept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060184FF token=0x60184FF RVA=0x18F39C0");
    }

    [Token(Token = "0x6018500")]
    [Address(RVA = "0x18F3C00", Offset = "0x18F2600", VA = "0x1818F3C00")]
    [AsyncStateMachine(typeof(_003CUpdateCanAcceptTask_003Ed__71))]
    private Task UpdateCanAcceptTask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018500 token=0x6018500 RVA=0x18F3C00");
    }

    [Token(Token = "0x6018501")]
    [Address(RVA = "0x18F3DB0", Offset = "0x18F27B0", VA = "0x1818F3DB0")]
    private bool CanAcceptExchange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018501 token=0x6018501 RVA=0x18F3DB0");
    }

    [Token(Token = "0x6018502")]
    [Address(RVA = "0x18F3E60", Offset = "0x18F2860", VA = "0x1818F3E60")]
    private void RebuildTargets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018502 token=0x6018502 RVA=0x18F3E60");
    }

    [Token(Token = "0x6018503")]
    [Address(RVA = "0x18F4310", Offset = "0x18F2D10", VA = "0x1818F4310")]
    private void RebuildSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018503 token=0x6018503 RVA=0x18F4310");
    }

    [Token(Token = "0x6018504")]
    [Address(RVA = "0x18F46C0", Offset = "0x18F30C0", VA = "0x1818F46C0")]
    private void UpdateSourceItemsState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018504 token=0x6018504 RVA=0x18F46C0");
    }

    [Token(Token = "0x6018505")]
    [Address(RVA = "0x18F49E0", Offset = "0x18F33E0", VA = "0x1818F49E0")]
    private BattlePassExchangeDocumentView.EDocumentPresentSubState GetSourceItemState(BattlePassDocumentScheme scheme)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018505 token=0x6018505 RVA=0x18F49E0");
    }

    [Token(Token = "0x6018506")]
    [Address(RVA = "0x18F4B40", Offset = "0x18F3540", VA = "0x1818F4B40")]
    private void UpdateTargetItemsState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018506 token=0x6018506 RVA=0x18F4B40");
    }

    [Token(Token = "0x6018507")]
    [Address(RVA = "0x18F4F30", Offset = "0x18F3930", VA = "0x1818F4F30")]
    private void ShowSourceItem(BattlePassDocumentScheme document)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018507 token=0x6018507 RVA=0x18F4F30");
    }

    [Token(Token = "0x6018508")]
    [Address(RVA = "0x18F50D0", Offset = "0x18F3AD0", VA = "0x1818F50D0")]
    private void ShowTargetItem(BattlePassDocumentScheme document)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018508 token=0x6018508 RVA=0x18F50D0");
    }

    [Token(Token = "0x6018509")]
    [Address(RVA = "0x18F5250", Offset = "0x18F3C50", VA = "0x1818F5250")]
    private void ShowItemExchangeTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018509 token=0x6018509 RVA=0x18F5250");
    }

    [Token(Token = "0x601850A")]
    [Address(RVA = "0x18F5380", Offset = "0x18F3D80", VA = "0x1818F5380")]
    private void RemoveSelectedDocument((Item item, BattlePassExchangeDocumentView view) pair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601850A token=0x601850A RVA=0x18F5380");
    }

    [Token(Token = "0x601850B")]
    [Address(RVA = "0x18F5450", Offset = "0x18F3E50", VA = "0x1818F5450")]
    [AsyncStateMachine(typeof(_003CRemoveSelectedDocumentAsync_003Ed__82))]
    private Task RemoveSelectedDocumentAsync((Item item, BattlePassExchangeDocumentView view) pair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601850B token=0x601850B RVA=0x18F5450");
    }

    [Token(Token = "0x601850C")]
    [Address(RVA = "0x18F5670", Offset = "0x18F4070", VA = "0x1818F5670")]
    [AsyncStateMachine(typeof(_003CSmoothBiasSelected_003Ed__83))]
    private Task SmoothBiasSelected(BattlePassExchangeDocumentView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601850C token=0x601850C RVA=0x18F5670");
    }

    [Token(Token = "0x601850D")]
    [Address(RVA = "0x18F5820", Offset = "0x18F4220", VA = "0x1818F5820")]
    private void SelectSource((Item item, BattlePassExchangeDocumentView view) pair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601850D token=0x601850D RVA=0x18F5820");
    }

    [Token(Token = "0x601850E")]
    [Address(RVA = "0x18F5C10", Offset = "0x18F4610", VA = "0x1818F5C10")]
    private bool CanSelectMoreDocuments(BattlePassDocumentScheme document)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601850E token=0x601850E RVA=0x18F5C10");
    }

    [Token(Token = "0x601850F")]
    [Address(RVA = "0x18F5D70", Offset = "0x18F4770", VA = "0x1818F5D70")]
    [AsyncStateMachine(typeof(_003CPushAnimationToSelected_003Ed__86))]
    private Task PushAnimationToSelected(BattlePassExchangeDocumentView source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601850F token=0x601850F RVA=0x18F5D70");
    }

    [Token(Token = "0x6018510")]
    [Address(RVA = "0x18F5F80", Offset = "0x18F4980", VA = "0x1818F5F80")]
    [AsyncStateMachine(typeof(_003CShowSelectedDocumentAfterAnimation_003Ed__87))]
    private Task ShowSelectedDocumentAfterAnimation(
        BattlePassExchangeDocumentView source,
        BattlePassExchangeDocumentView target,
        CanvasGroup canvasGroup
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018510 token=0x6018510 RVA=0x18F5F80");
    }

    [Token(Token = "0x6018511")]
    [Address(RVA = "0x18F6250", Offset = "0x18F4C50", VA = "0x1818F6250")]
    [AsyncStateMachine(typeof(_003CPushAnimationFromSelected_003Ed__88))]
    private Task PushAnimationFromSelected(BattlePassExchangeDocumentView selected, BattlePassExchangeDocumentView target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018511 token=0x6018511 RVA=0x18F6250");
    }

    [Token(Token = "0x6018512")]
    [Address(RVA = "0x18F6460", Offset = "0x18F4E60", VA = "0x1818F6460")]
    private void SelectTarget((Item item, BattlePassExchangeDocumentView view) pair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018512 token=0x6018512 RVA=0x18F6460");
    }

    [Token(Token = "0x6018513")]
    [Address(RVA = "0x18F6710", Offset = "0x18F5110", VA = "0x1818F6710")]
    [AsyncStateMachine(typeof(_003CSetSelectedDocument_003Ed__90))]
    private Task SetSelectedDocument(BattlePassDocumentScheme document)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018513 token=0x6018513 RVA=0x18F6710");
    }

    [Token(Token = "0x6018514")]
    [Address(RVA = "0x18F6920", Offset = "0x18F5320", VA = "0x1818F6920")]
    [AsyncStateMachine(typeof(_003CSetSelectedItem_003Ed__91))]
    private Task SetSelectedItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018514 token=0x6018514 RVA=0x18F6920");
    }

    [Token(Token = "0x6018515")]
    [Address(RVA = "0x18F6AD0", Offset = "0x18F54D0", VA = "0x1818F6AD0")]
    private int GetCount(BattlePassDocumentScheme document)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018515 token=0x6018515 RVA=0x18F6AD0");
    }

    [Token(Token = "0x6018516")]
    [Address(RVA = "0x18F6B10", Offset = "0x18F5510", VA = "0x1818F6B10")]
    private void ClearViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018516 token=0x6018516 RVA=0x18F6B10");
    }

    [Token(Token = "0x6018517")]
    [Address(RVA = "0x18F6BF0", Offset = "0x18F55F0", VA = "0x1818F6BF0")]
    private static void ClearContainer(RectTransform container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018517 token=0x6018517 RVA=0x18F6BF0");
    }

    [Token(Token = "0x6018518")]
    [Address(RVA = "0x18F6E30", Offset = "0x18F5830", VA = "0x1818F6E30", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018518 token=0x6018518 RVA=0x18F6E30");
    }

    [Token(Token = "0x6018519")]
    [Address(RVA = "0x18F7150", Offset = "0x18F5B50", VA = "0x1818F7150")]
    public BattlePassExchangeWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018519 token=0x6018519 RVA=0x18F7150");
    }

    [Token(Token = "0x601851A")]
    [Address(RVA = "0x18F7470", Offset = "0x18F5E70", VA = "0x1818F7470")]
    [CompilerGenerated]
    private void _003CShow_003Eb__52_0(BattlePassItem _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601851A token=0x601851A RVA=0x18F7470");
    }

    [Token(Token = "0x601851B")]
    [Address(RVA = "0x18F7480", Offset = "0x18F5E80", VA = "0x1818F7480")]
    [CompilerGenerated]
    private bool _003CHasDocuments_003Eb__69_0(BattlePassDocumentScheme document)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601851B token=0x601851B RVA=0x18F7480");
    }
}
