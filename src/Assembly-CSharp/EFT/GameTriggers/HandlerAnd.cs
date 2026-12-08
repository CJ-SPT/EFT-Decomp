// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x20032FF")]
public class HandlerAnd : MonoBehaviour, ITriggerEntity
{
    [Token(Token = "0x2003300")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4010691")]
        [FieldOffset(Offset = "0x10")]
        public string triggerId;

        [Token(Token = "0x4010692")]
        [FieldOffset(Offset = "0x18")]
        public HandlerAnd _003C_003E4__this;

        [Token(Token = "0x6013587")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013587 token=0x6013587 RVA=0x6C2000");
        }

        [Token(Token = "0x6013588")]
        [Address(RVA = "0x122D0D0", Offset = "0x122BAD0", VA = "0x18122D0D0")]
        internal void _003CStart_003Eb__0(TriggerEvent triggerEvent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013588 token=0x6013588 RVA=0x122D0D0");
        }
    }

    [Token(Token = "0x2003301")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__8
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010693")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010694")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x4010695")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010696")]
        [FieldOffset(Offset = "0x28")]
        public HandlerAnd _003C_003E4__this;

        [Token(Token = "0x170031EA")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x601358C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601358C token=0x601358C RVA=0x765DD0"); }
        }

        [Token(Token = "0x170031EB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601358E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601358E token=0x601358E RVA=0x765DD0"); }
        }

        [Token(Token = "0x6013589")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__8(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013589 token=0x6013589 RVA=0x76B320");
        }

        [Token(Token = "0x601358A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601358A token=0x601358A RVA=0x6C2000");
        }

        [Token(Token = "0x601358B")]
        [Address(RVA = "0x122D110", Offset = "0x122BB10", VA = "0x18122D110", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601358B token=0x601358B RVA=0x122D110");
        }

        [Token(Token = "0x601358D")]
        [Address(RVA = "0x122D1B0", Offset = "0x122BBB0", VA = "0x18122D1B0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601358D token=0x601358D RVA=0x122D1B0");
        }

        [Token(Token = "0x601358F")]
        [Address(RVA = "0x122D1F0", Offset = "0x122BBF0", VA = "0x18122D1F0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601358F token=0x601358F RVA=0x122D1F0");
        }

        [Token(Token = "0x6013590")]
        [Address(RVA = "0x122D1F0", Offset = "0x122BBF0", VA = "0x18122D1F0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013590 token=0x6013590 RVA=0x122D1F0");
        }
    }

    [Token(Token = "0x401068E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string[] _inputTriggerIds;

    [Token(Token = "0x401068F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _outputTriggerId;

    [Token(Token = "0x4010690")]
    [FieldOffset(Offset = "0x30")]
    private HashSet<string> _completeIds;

    [Token(Token = "0x170031E6")]
    public GameObject GameObject
    {
        [Token(Token = "0x601357F")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601357F token=0x601357F RVA=0x1229920"); }
    }

    [Token(Token = "0x170031E7")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x6013580")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013580 token=0x6013580 RVA=0x710A10"); }
    }

    [Token(Token = "0x170031E8")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x6013581")]
        [Address(RVA = "0x122C920", Offset = "0x122B320", VA = "0x18122C920", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__8))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013581 token=0x6013581 RVA=0x122C920"); }
    }

    [Token(Token = "0x170031E9")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x6013585")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06013585 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6013582")]
    [Address(RVA = "0x122C9D0", Offset = "0x122B3D0", VA = "0x18122C9D0", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013582 token=0x6013582 RVA=0x122C9D0");
    }

    [Token(Token = "0x6013583")]
    [Address(RVA = "0x122CB50", Offset = "0x122B550", VA = "0x18122CB50")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013583 token=0x6013583 RVA=0x122CB50");
    }

    [Token(Token = "0x6013584")]
    [Address(RVA = "0x122CDB0", Offset = "0x122B7B0", VA = "0x18122CDB0")]
    private void OnTriggerEvent(string triggerId, int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013584 token=0x6013584 RVA=0x122CDB0");
    }

    [Token(Token = "0x6013586")]
    [Address(RVA = "0x122CFD0", Offset = "0x122B9D0", VA = "0x18122CFD0")]
    public HandlerAnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013586 token=0x6013586 RVA=0x122CFD0");
    }
}
