// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.GameTriggers;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003586")]
public sealed class PlaceItemTrigger : TriggerWithId, ITriggerEntity
{
    [Token(Token = "0x2003587")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__13
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x401121C")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401121D")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x401121E")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x170035A1")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x601486D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601486D token=0x601486D RVA=0x765DD0"); }
        }

        [Token(Token = "0x170035A2")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x601486F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601486F token=0x601486F RVA=0x765DD0"); }
        }

        [Token(Token = "0x601486A")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__13(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601486A token=0x601486A RVA=0x76B320");
        }

        [Token(Token = "0x601486B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601486B token=0x601486B RVA=0x6C2000");
        }

        [Token(Token = "0x601486C")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601486C token=0x601486C RVA=0x117AC60");
        }

        [Token(Token = "0x601486E")]
        [Address(RVA = "0x1398AA0", Offset = "0x13974A0", VA = "0x181398AA0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601486E token=0x601486E RVA=0x1398AA0");
        }

        [Token(Token = "0x6014870")]
        [Address(RVA = "0x1398AE0", Offset = "0x13974E0", VA = "0x181398AE0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014870 token=0x6014870 RVA=0x1398AE0");
        }

        [Token(Token = "0x6014871")]
        [Address(RVA = "0x1398AE0", Offset = "0x13974E0", VA = "0x181398AE0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014871 token=0x6014871 RVA=0x1398AE0");
        }
    }

    [Token(Token = "0x2003588")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__15
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x401121F")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4011220")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x4011221")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4011222")]
        [FieldOffset(Offset = "0x28")]
        public PlaceItemTrigger _003C_003E4__this;

        [Token(Token = "0x170035A3")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x6014875")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014875 token=0x6014875 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170035A4")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6014877")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014877 token=0x6014877 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6014872")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014872 token=0x6014872 RVA=0x76B320");
        }

        [Token(Token = "0x6014873")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014873 token=0x6014873 RVA=0x6C2000");
        }

        [Token(Token = "0x6014874")]
        [Address(RVA = "0x1398B70", Offset = "0x1397570", VA = "0x181398B70", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014874 token=0x6014874 RVA=0x1398B70");
        }

        [Token(Token = "0x6014876")]
        [Address(RVA = "0x1398C10", Offset = "0x1397610", VA = "0x181398C10", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014876 token=0x6014876 RVA=0x1398C10");
        }

        [Token(Token = "0x6014878")]
        [Address(RVA = "0x1398C50", Offset = "0x1397650", VA = "0x181398C50", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014878 token=0x6014878 RVA=0x1398C50");
        }

        [Token(Token = "0x6014879")]
        [Address(RVA = "0x1398C50", Offset = "0x1397650", VA = "0x181398C50", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014879 token=0x6014879 RVA=0x1398C50");
        }
    }

    [Token(Token = "0x4011219")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private GameObject _beaconDummy;

    [Token(Token = "0x401121A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool _canSetInHandsForQuickUse;

    [Token(Token = "0x401121B")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private string _triggerId;

    [Token(Token = "0x1700359A")]
    public string TriggerId
    {
        [Token(Token = "0x601485E")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x0601485E nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._triggerId;
        }
    }

    [Token(Token = "0x1700359B")]
    public GameObject BeaconDummy
    {
        [Token(Token = "0x601485F")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0601485F nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._beaconDummy;
        }
    }

    [Token(Token = "0x1700359C")]
    public bool CanSetInHandsForQuickUse
    {
        [Token(Token = "0x6014860")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        get
        {
            // Reimplemented token=0x06014860 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._canSetInHandsForQuickUse;
        }
    }

    [Token(Token = "0x1700359D")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x6014864")]
        [Address(RVA = "0x1398900", Offset = "0x1397300", VA = "0x181398900", Slot = "12")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__13))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014864 token=0x6014864 RVA=0x1398900"); }
    }

    [Token(Token = "0x1700359E")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x6014865")]
        [Address(RVA = "0x1398950", Offset = "0x1397350", VA = "0x181398950", Slot = "13")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__15))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014865 token=0x6014865 RVA=0x1398950"); }
    }

    [Token(Token = "0x1700359F")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x6014867")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "15")]
        get
        {
            // Reimplemented token=0x06014867 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170035A0")]
    public GameObject GameObject
    {
        [Token(Token = "0x6014868")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014868 token=0x6014868 RVA=0x1229920"); }
    }

    [Token(Token = "0x6014861")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void SetBeaconDummy(GameObject dummy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014861 token=0x6014861 RVA=0x7D5EE0");
    }

    [Token(Token = "0x6014862")]
    [Address(RVA = "0x13988A0", Offset = "0x13972A0", VA = "0x1813988A0", Slot = "10")]
    protected override void TriggerEnter(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014862 token=0x6014862 RVA=0x13988A0");
    }

    [Token(Token = "0x6014863")]
    [Address(RVA = "0x13988D0", Offset = "0x13972D0", VA = "0x1813988D0", Slot = "11")]
    protected override void TriggerExit(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014863 token=0x6014863 RVA=0x13988D0");
    }

    [Token(Token = "0x6014866")]
    [Address(RVA = "0x1398A00", Offset = "0x1397400", VA = "0x181398A00", Slot = "14")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014866 token=0x6014866 RVA=0x1398A00");
    }

    [Token(Token = "0x6014869")]
    [Address(RVA = "0x1398A90", Offset = "0x1397490", VA = "0x181398A90")]
    public PlaceItemTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014869 token=0x6014869 RVA=0x1398A90");
    }
}
