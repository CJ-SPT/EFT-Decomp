// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000004")]
public static class UnityAsyncOperationsExtensions
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000005")]
    [CompilerGenerated]
    private struct _003CAwait_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x4000003")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000004")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000005")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AsyncOperation operation;

        [Token(Token = "0x4000006")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000006")]
        [Address(RVA = "0x5438100", Offset = "0x5436B00", VA = "0x185438100", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x5438100");
        }

        [Token(Token = "0x6000007")]
        [Address(RVA = "0x5438490", Offset = "0x5436E90", VA = "0x185438490", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x5438490");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000006")]
    [CompilerGenerated]
    private struct _003CAwait_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x4000007")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000008")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000009")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AsyncOperation operation;

        [Token(Token = "0x400000A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400000B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000008")]
        [Address(RVA = "0x54384F0", Offset = "0x5436EF0", VA = "0x1854384F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x54384F0");
        }

        [Token(Token = "0x6000009")]
        [Address(RVA = "0x54388C0", Offset = "0x54372C0", VA = "0x1854388C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x54388C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000007")]
    [CompilerGenerated]
    private struct _003CWaitForCompletion_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400000C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400000D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400000E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AsyncOperation operation;

        [Token(Token = "0x400000F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string context;

        [Token(Token = "0x4000010")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private float _003CstartTime_003E5__2;

        [Token(Token = "0x4000011")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private float _003CnextWarningTime_003E5__3;

        [Token(Token = "0x4000012")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600000A")]
        [Address(RVA = "0x5438920", Offset = "0x5437320", VA = "0x185438920", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x5438920");
        }

        [Token(Token = "0x600000B")]
        [Address(RVA = "0x5438EF0", Offset = "0x54378F0", VA = "0x185438EF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x5438EF0");
        }
    }

    [Token(Token = "0x4000002")]
    private const float StuckWarningIntervalSeconds = 30f;

    [Token(Token = "0x6000003")]
    [Address(RVA = "0x5437B40", Offset = "0x5436540", VA = "0x185437B40")]
    [AsyncStateMachine(typeof(_003CWaitForCompletion_003Ed__1))]
    public static Task WaitForCompletion(this AsyncOperation operation, [Optional] string context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=0x5437B40");
    }

    [Token(Token = "0x6000004")]
    [Address(RVA = "0x5437D50", Offset = "0x5436750", VA = "0x185437D50")]
    [AsyncStateMachine(typeof(_003CAwait_003Ed__2))]
    public static Task Await(this AsyncOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x5437D50");
    }

    [Token(Token = "0x6000005")]
    [Address(RVA = "0x5437F00", Offset = "0x5436900", VA = "0x185437F00")]
    [AsyncStateMachine(typeof(_003CAwait_003Ed__3))]
    public static Task Await(this AsyncOperation operation, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x5437F00");
    }
}
