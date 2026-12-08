// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GameTriggers;

[Token(Token = "0x2003340")]
public class HandlerInitial : MonoBehaviour, ITriggerEntity
{
    [Token(Token = "0x2003341")]
    private enum EHandlerInitialType
    {
        [Token(Token = "0x401076F")]
        Instant,

        [Token(Token = "0x4010770")]
        RaidStart,
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003342")]
    [CompilerGenerated]
    private struct _003COnRaidStarted_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x4010771")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010772")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010773")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HandlerInitial _003C_003E4__this;

        [Token(Token = "0x4010774")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60136BD")]
        [Address(RVA = "0x1237350", Offset = "0x1235D50", VA = "0x181237350", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136BD token=0x60136BD RVA=0x1237350");
        }

        [Token(Token = "0x60136BE")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136BE token=0x60136BE RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003343")]
    [CompilerGenerated]
    private struct _003COnStart_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x4010775")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010776")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010777")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HandlerInitial _003C_003E4__this;

        [Token(Token = "0x4010778")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60136BF")]
        [Address(RVA = "0x12375E0", Offset = "0x1235FE0", VA = "0x1812375E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136BF token=0x60136BF RVA=0x12375E0");
        }

        [Token(Token = "0x60136C0")]
        [Address(RVA = "0x12378C0", Offset = "0x12362C0", VA = "0x1812378C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136C0 token=0x60136C0 RVA=0x12378C0");
        }
    }

    [Token(Token = "0x2003344")]
    [CompilerGenerated]
    private sealed class _003Cget_InputTriggerIds_003Ed__11
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010779")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401077A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x401077B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x1700323C")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x60136C4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136C4 token=0x60136C4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700323D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60136C6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136C6 token=0x60136C6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60136C1")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_InputTriggerIds_003Ed__11(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136C1 token=0x60136C1 RVA=0x76B320");
        }

        [Token(Token = "0x60136C2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136C2 token=0x60136C2 RVA=0x6C2000");
        }

        [Token(Token = "0x60136C3")]
        [Address(RVA = "0x117AC60", Offset = "0x1179660", VA = "0x18117AC60", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136C3 token=0x60136C3 RVA=0x117AC60");
        }

        [Token(Token = "0x60136C5")]
        [Address(RVA = "0x1237920", Offset = "0x1236320", VA = "0x181237920", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136C5 token=0x60136C5 RVA=0x1237920");
        }

        [Token(Token = "0x60136C7")]
        [Address(RVA = "0x1237960", Offset = "0x1236360", VA = "0x181237960", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136C7 token=0x60136C7 RVA=0x1237960");
        }

        [Token(Token = "0x60136C8")]
        [Address(RVA = "0x1237960", Offset = "0x1236360", VA = "0x181237960", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136C8 token=0x60136C8 RVA=0x1237960");
        }
    }

    [Token(Token = "0x2003345")]
    [CompilerGenerated]
    private sealed class _003Cget_OutputTriggerIds_003Ed__14
        : IEnumerable<string>,
            IEnumerable,
            IEnumerator<string>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x401077C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x401077D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private string _003C_003E2__current;

        [Token(Token = "0x401077E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x401077F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HandlerInitial _003C_003E4__this;

        [Token(Token = "0x1700323E")]
        private string System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EString_003E_002ECurrent
        {
            [Token(Token = "0x60136CC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136CC token=0x60136CC RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700323F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60136CE")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136CE token=0x60136CE RVA=0x765DD0"); }
        }

        [Token(Token = "0x60136C9")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003Cget_OutputTriggerIds_003Ed__14(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136C9 token=0x60136C9 RVA=0x76B320");
        }

        [Token(Token = "0x60136CA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136CA token=0x60136CA RVA=0x6C2000");
        }

        [Token(Token = "0x60136CB")]
        [Address(RVA = "0x1229930", Offset = "0x1228330", VA = "0x181229930", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136CB token=0x60136CB RVA=0x1229930");
        }

        [Token(Token = "0x60136CD")]
        [Address(RVA = "0x12379F0", Offset = "0x12363F0", VA = "0x1812379F0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136CD token=0x60136CD RVA=0x12379F0");
        }

        [Token(Token = "0x60136CF")]
        [Address(RVA = "0x1237A30", Offset = "0x1236430", VA = "0x181237A30", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<string> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EString_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136CF token=0x60136CF RVA=0x1237A30");
        }

        [Token(Token = "0x60136D0")]
        [Address(RVA = "0x1237A30", Offset = "0x1236430", VA = "0x181237A30", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136D0 token=0x60136D0 RVA=0x1237A30");
        }
    }

    [Token(Token = "0x401076A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _trigger;

    [Token(Token = "0x401076B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private int secondsDelay;

    [Token(Token = "0x401076C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private EHandlerInitialType _initialType;

    [Token(Token = "0x401076D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private bool _done;

    [Token(Token = "0x17003238")]
    public IEnumerable<string> InputTriggerIds
    {
        [Token(Token = "0x60136B7")]
        [Address(RVA = "0x12371C0", Offset = "0x1235BC0", VA = "0x1812371C0", Slot = "4")]
        [IteratorStateMachine(typeof(_003Cget_InputTriggerIds_003Ed__11))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136B7 token=0x60136B7 RVA=0x12371C0"); }
    }

    [Token(Token = "0x17003239")]
    public IEnumerable<string> OutputTriggerIds
    {
        [Token(Token = "0x60136B9")]
        [Address(RVA = "0x12372A0", Offset = "0x1235CA0", VA = "0x1812372A0", Slot = "5")]
        [IteratorStateMachine(typeof(_003Cget_OutputTriggerIds_003Ed__14))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136B9 token=0x60136B9 RVA=0x12372A0"); }
    }

    [Token(Token = "0x1700323A")]
    public GameObject GameObject
    {
        [Token(Token = "0x60136BA")]
        [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136BA token=0x60136BA RVA=0x1229920"); }
    }

    [Token(Token = "0x1700323B")]
    public bool IsClientAuthority
    {
        [Token(Token = "0x60136BB")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x060136BB nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60136B2")]
    [Address(RVA = "0x1236920", Offset = "0x1235320", VA = "0x181236920")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136B2 token=0x60136B2 RVA=0x1236920");
    }

    [Token(Token = "0x60136B3")]
    [Address(RVA = "0x1236C40", Offset = "0x1235640", VA = "0x181236C40")]
    [AsyncStateMachine(typeof(_003COnRaidStarted_003Ed__6))]
    private void OnRaidStarted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136B3 token=0x60136B3 RVA=0x1236C40");
    }

    [Token(Token = "0x60136B4")]
    [Address(RVA = "0x1236E00", Offset = "0x1235800", VA = "0x181236E00")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136B4 token=0x60136B4 RVA=0x1236E00");
    }

    [Token(Token = "0x60136B5")]
    [Address(RVA = "0x1236FB0", Offset = "0x12359B0", VA = "0x181236FB0")]
    private void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136B5 token=0x60136B5 RVA=0x1236FB0");
    }

    [Token(Token = "0x60136B6")]
    [Address(RVA = "0x1237010", Offset = "0x1235A10", VA = "0x181237010")]
    [AsyncStateMachine(typeof(_003COnStart_003Ed__9))]
    private Task OnStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136B6 token=0x60136B6 RVA=0x1237010");
    }

    [Token(Token = "0x60136B8")]
    [Address(RVA = "0x1237210", Offset = "0x1235C10", VA = "0x181237210", Slot = "6")]
    public bool TryRenameId(string oldId, string newId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136B8 token=0x60136B8 RVA=0x1237210");
    }

    [Token(Token = "0x60136BC")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public HandlerInitial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060136BC token=0x60136BC RVA=0x6C3700");
    }
}
