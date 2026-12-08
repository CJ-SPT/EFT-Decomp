// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.GlobalEvents;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x200338D")]
public class TriggerFlareSuccess : MonoBehaviour, ITriggerEntity
{
    [Token(Token = "0x200338E")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__7 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
    {
        [Token(Token = "0x401089F")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40108A0")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40108A1")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x170032BD")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x60138BA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138BA token=0x60138BA RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032BE")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60138BC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138BC token=0x60138BC RVA=0x765DD0"); }
        }

        [Token(Token = "0x60138B7")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__7(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138B7 token=0x60138B7 RVA=0x76B320");
        }

        [Token(Token = "0x60138B8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138B8 token=0x60138B8 RVA=0x6C2000");
        }

        [Token(Token = "0x60138B9")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138B9 token=0x60138B9 RVA=0x117AC60");
        }

        [Token(Token = "0x60138BB")]
        [Address(RVA = "0x1266950", Offset = "0x1265350", VA = "0x181266950", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138BB token=0x60138BB RVA=0x1266950");
        }

        [Token(Token = "0x60138BD")]
        [Address(RVA = "0x1266990", Offset = "0x1265390", VA = "0x181266990", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138BD token=0x60138BD RVA=0x1266990");
        }

        [Token(Token = "0x60138BE")]
        [Address(RVA = "0x1266990", Offset = "0x1265390", VA = "0x181266990", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138BE token=0x60138BE RVA=0x1266990");
        }
    }

    [Token(Token = "0x200338F")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__9
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40108A2")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40108A3")]
        [FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x40108A4")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40108A5")]
        [FieldOffset(Offset = "0x28")]
        public TriggerFlareSuccess _003C_003E4__this;

        [Token(Token = "0x170032BF")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x60138C2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138C2 token=0x60138C2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170032C0")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60138C4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138C4 token=0x60138C4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60138BF")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138BF token=0x60138BF RVA=0x76B320");
        }

        [Token(Token = "0x60138C0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138C0 token=0x60138C0 RVA=0x6C2000");
        }

        [Token(Token = "0x60138C1")]
        [Address(RVA = "0x1229930", Offset = "0x1228330", VA = "0x181229930", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138C1 token=0x60138C1 RVA=0x1229930");
        }

        [Token(Token = "0x60138C3")]
        [Address(RVA = "0x1266A20", Offset = "0x1265420", VA = "0x181266A20", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138C3 token=0x60138C3 RVA=0x1266A20");
        }

        [Token(Token = "0x60138C5")]
        [Address(RVA = "0x1266A60", Offset = "0x1265460", VA = "0x181266A60", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138C5 token=0x60138C5 RVA=0x1266A60");
        }

        [Token(Token = "0x60138C6")]
        [Address(RVA = "0x1266A60", Offset = "0x1265460", VA = "0x181266A60", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138C6 token=0x60138C6 RVA=0x1266A60");
        }
    }

    [Token(Token = "0x401089C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _triggerId;

    [Token(Token = "0x401089D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private FlareEventType _flareEventType;

    [Token(Token = "0x401089E")]
    [FieldOffset(Offset = "0x30")]
    private Action _eventUnsubscribe;

    [Token(Token = "0x170032B9")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x60138B1")]
        [Address(RVA = "0x1266850", Offset = "0x1265250", VA = "0x181266850", Slot = "4")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__7))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138B1 token=0x60138B1 RVA=0x1266850"); }
    }

    [Token(Token = "0x170032BA")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x60138B2")]
        [Address(RVA = "0x12668A0", Offset = "0x12652A0", VA = "0x1812668A0", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__9))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138B2 token=0x60138B2 RVA=0x12668A0"); }
    }

    [Token(Token = "0x170032BB")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x60138B4")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x060138B4 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170032BC")]
    public GameObject GameObject
    {
        [Token(Token = "0x60138B5")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138B5 token=0x60138B5 RVA=0x1229920"); }
    }

    [Token(Token = "0x60138AE")]
    [Address(RVA = "0x1266650", Offset = "0x1265050", VA = "0x181266650")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138AE token=0x60138AE RVA=0x1266650");
    }

    [Token(Token = "0x60138AF")]
    [Address(RVA = "0xC7D870", Offset = "0xC7C270", VA = "0x180C7D870")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138AF token=0x60138AF RVA=0xC7D870");
    }

    [Token(Token = "0x60138B0")]
    [Address(RVA = "0x1266760", Offset = "0x1265160", VA = "0x181266760")]
    private void OnFlareSuccess(FlareSuccessEvent flareEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138B0 token=0x60138B0 RVA=0x1266760");
    }

    [Token(Token = "0x60138B3")]
    [Address(RVA = "0x1265CF0", Offset = "0x12646F0", VA = "0x181265CF0", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138B3 token=0x60138B3 RVA=0x1265CF0");
    }

    [Token(Token = "0x60138B6")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TriggerFlareSuccess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060138B6 token=0x60138B6 RVA=0x6C3700");
    }
}
