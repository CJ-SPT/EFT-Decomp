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

[Token(Token = "0x2003348")]
public class HandlerOr : MonoBehaviour, ITriggerEntity
{
    [Token(Token = "0x2003349")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__7
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x401078D")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401078E")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x401078F")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010790")]
        [FieldOffset(Offset = "0x28")]
        public HandlerOr _003C_003E4__this;

        [Token(Token = "0x17003244")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x60136E6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136E6 token=0x60136E6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17003245")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60136E8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136E8 token=0x60136E8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60136E3")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136E3 token=0x60136E3 RVA=0x76B320");
        }

        [Token(Token = "0x60136E4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136E4 token=0x60136E4 RVA=0x6C2000");
        }

        [Token(Token = "0x60136E5")]
        [Address(RVA = "0x122D110", Offset = "0x122BB10", VA = "0x18122D110", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136E5 token=0x60136E5 RVA=0x122D110");
        }

        [Token(Token = "0x60136E7")]
        [Address(RVA = "0x12385A0", Offset = "0x1236FA0", VA = "0x1812385A0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136E7 token=0x60136E7 RVA=0x12385A0");
        }

        [Token(Token = "0x60136E9")]
        [Address(RVA = "0x12385E0", Offset = "0x1236FE0", VA = "0x1812385E0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136E9 token=0x60136E9 RVA=0x12385E0");
        }

        [Token(Token = "0x60136EA")]
        [Address(RVA = "0x12385E0", Offset = "0x1236FE0", VA = "0x1812385E0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136EA token=0x60136EA RVA=0x12385E0");
        }
    }

    [Token(Token = "0x401078B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string[] _inputTriggerIds;

    [Token(Token = "0x401078C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _outputTriggerId;

    [Token(Token = "0x17003240")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x60136DD")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136DD token=0x60136DD RVA=0x710A10"); }
    }

    [Token(Token = "0x17003241")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x60136DE")]
        [Address(RVA = "0x12384F0", Offset = "0x1236EF0", VA = "0x1812384F0", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__7))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136DE token=0x60136DE RVA=0x12384F0"); }
    }

    [Token(Token = "0x17003242")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x60136E0")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x060136E0 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003243")]
    public GameObject GameObject
    {
        [Token(Token = "0x60136E1")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136E1 token=0x60136E1 RVA=0x1229920"); }
    }

    [Token(Token = "0x60136DB")]
    [Address(RVA = "0x12383E0", Offset = "0x1236DE0", VA = "0x1812383E0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136DB token=0x60136DB RVA=0x12383E0");
    }

    [Token(Token = "0x60136DC")]
    [Address(RVA = "0x12384A0", Offset = "0x1236EA0", VA = "0x1812384A0")]
    private void OnInputTrigger(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136DC token=0x60136DC RVA=0x12384A0");
    }

    [Token(Token = "0x60136DF")]
    [Address(RVA = "0x122C9D0", Offset = "0x122B3D0", VA = "0x18122C9D0", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136DF token=0x60136DF RVA=0x122C9D0");
    }

    [Token(Token = "0x60136E2")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HandlerOr()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136E2 token=0x60136E2 RVA=0x6C3700");
    }
}
