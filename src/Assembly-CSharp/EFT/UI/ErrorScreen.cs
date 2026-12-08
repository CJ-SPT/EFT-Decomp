// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003680")]
public sealed class ErrorScreen : Window<ErrorWindowContext>
{
    [Token(Token = "0x2003681")]
    public enum EButtonType
    {
        [Token(Token = "0x401172E")]
        OkButton,

        [Token(Token = "0x401172F")]
        CancelButton,

        [Token(Token = "0x4011730")]
        QuitButton,
    }

    [Token(Token = "0x2003682")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x4011731")]
        [FieldOffset(Offset = "0x10")]
        public ErrorWindowContext context;

        [Token(Token = "0x4011732")]
        [FieldOffset(Offset = "0x18")]
        public ErrorScreen _003C_003E4__this;

        [Token(Token = "0x6014E04")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E04 token=0x6014E04 RVA=0x6C2000");
        }

        [Token(Token = "0x6014E05")]
        [Address(RVA = "0x142B210", Offset = "0x1429C10", VA = "0x18142B210")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E05 token=0x6014E05 RVA=0x142B210");
        }
    }

    [Token(Token = "0x2003683")]
    [CompilerGenerated]
    private sealed class _003CCo_WaitForReaction_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4011733")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011734")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4011735")]
        [FieldOffset(Offset = "0x20")]
        public ErrorScreen _003C_003E4__this;

        [Token(Token = "0x4011736")]
        [FieldOffset(Offset = "0x28")]
        public DateTime endTime;

        [Token(Token = "0x170036CA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6014E09")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E09 token=0x6014E09 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170036CB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014E0B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E0B token=0x6014E0B RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014E06")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_WaitForReaction_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E06 token=0x6014E06 RVA=0x6C2010");
        }

        [Token(Token = "0x6014E07")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E07 token=0x6014E07 RVA=0x6C2000");
        }

        [Token(Token = "0x6014E08")]
        [Address(RVA = "0x142B380", Offset = "0x1429D80", VA = "0x18142B380", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E08 token=0x6014E08 RVA=0x142B380");
        }

        [Token(Token = "0x6014E0A")]
        [Address(RVA = "0x142B600", Offset = "0x142A000", VA = "0x18142B600", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E0A token=0x6014E0A RVA=0x142B600");
        }
    }

    [Token(Token = "0x4011728")]
    private const string DEFAULT_HEADER = "ERROR";

    [Token(Token = "0x4011729")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private TextMeshProUGUI _errorDescription;

    [Token(Token = "0x401172A")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private DefaultUIButton _exitButton;

    [Token(Token = "0x401172B")]
    [FieldOffset(Offset = "0xD0")]
    private Coroutine _waitForReactionCoroutine;

    [Token(Token = "0x401172C")]
    [FieldOffset(Offset = "0xD8")]
    private string _description;

    [Token(Token = "0x170036C7")]
    protected override bool DragEnabled
    {
        [Token(Token = "0x6014DF8")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "33")]
        get
        {
            // Reimplemented token=0x06014DF8 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170036C8")]
    protected override bool IsModal
    {
        [Token(Token = "0x6014DF9")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "28")]
        get
        {
            // Reimplemented token=0x06014DF9 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170036C9")]
    protected override UIEventSystem.EWindowPriority InputPriority
    {
        [Token(Token = "0x6014DFA")]
        [Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "29")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DFA token=0x6014DFA RVA=0xB5B940"); }
    }

    [Token(Token = "0x6014DFB")]
    [Address(RVA = "0x142A4E0", Offset = "0x1428EE0", VA = "0x18142A4E0", Slot = "36")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DFB token=0x6014DFB RVA=0x142A4E0");
    }

    [Token(Token = "0x6014DFC")]
    [Address(RVA = "0x142A5B0", Offset = "0x1428FB0", VA = "0x18142A5B0")]
    internal ErrorWindowContext Show(
        string title,
        string message,
        float waitingTime = 0f,
        EButtonType buttonType = EButtonType.OkButton,
        bool removeHtml = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DFC token=0x6014DFC RVA=0x142A5B0");
    }

    [Token(Token = "0x6014DFD")]
    [Address(RVA = "0x142AF10", Offset = "0x1429910", VA = "0x18142AF10")]
    [IteratorStateMachine(typeof(_003CCo_WaitForReaction_003Ed__14))]
    private IEnumerator Co_WaitForReaction(DateTime endTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DFD token=0x6014DFD RVA=0x142AF10");
    }

    [Token(Token = "0x6014DFE")]
    [Address(RVA = "0x142AFD0", Offset = "0x14299D0", VA = "0x18142AFD0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DFE token=0x6014DFE RVA=0x142AFD0");
    }

    [Token(Token = "0x6014DFF")]
    [Address(RVA = "0x142AFE0", Offset = "0x14299E0", VA = "0x18142AFE0")]
    private void TimeOut()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DFF token=0x6014DFF RVA=0x142AFE0");
    }

    [Token(Token = "0x6014E00")]
    [Address(RVA = "0x142AFF0", Offset = "0x14299F0", VA = "0x18142AFF0")]
    private void CloseSilent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E00 token=0x6014E00 RVA=0x142AFF0");
    }

    [Token(Token = "0x6014E01")]
    [Address(RVA = "0x142AFD0", Offset = "0x14299D0", VA = "0x18142AFD0")]
    private void Decline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E01 token=0x6014E01 RVA=0x142AFD0");
    }

    [Token(Token = "0x6014E02")]
    [Address(RVA = "0x142B090", Offset = "0x1429A90", VA = "0x18142B090")]
    private void CloseWindow(bool timeOut, bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E02 token=0x6014E02 RVA=0x142B090");
    }

    [Token(Token = "0x6014E03")]
    [Address(RVA = "0x142B170", Offset = "0x1429B70", VA = "0x18142B170")]
    public ErrorScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014E03 token=0x6014E03 RVA=0x142B170");
    }
}
