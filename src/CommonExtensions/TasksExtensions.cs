// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;

[Token(Token = "0x2000008")]
public static class TasksExtensions
{
    [Token(Token = "0x2000009")]
    public readonly struct OperationAwaiter : INotifyCompletion
    {
        [Token(Token = "0x200000A")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass2_0
        {
            [Token(Token = "0x400000B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public Action continuation;

            [Token(Token = "0x400000C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public IOperation operation;

            [Token(Token = "0x600002E")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass2_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=0x6C2000");
            }

            [Token(Token = "0x600002F")]
            [Address(RVA = "0x27B0690", Offset = "0x27AF090", VA = "0x1827B0690")]
            internal void _003COnCompleted_003Eg__OnOperationCompletedEvent_007C0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=0x27B0690");
            }
        }

        [Token(Token = "0x400000A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly IOperation _operation;

        [Token(Token = "0x17000002")]
        public bool IsCompleted
        {
            [Token(Token = "0x600002C")]
            [Address(RVA = "0x27B0640", Offset = "0x27AF040", VA = "0x1827B0640")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=0x27B0640"); }
        }

        [Token(Token = "0x600002A")]
        [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
        public OperationAwaiter(IOperation operation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0xAB4690");
        }

        [Token(Token = "0x600002B")]
        [Address(RVA = "0x27B0450", Offset = "0x27AEE50", VA = "0x1827B0450", Slot = "4")]
        public void OnCompleted(Action continuation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=0x27B0450");
        }

        [Token(Token = "0x600002D")]
        [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
        public IOperation GetResult()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=0x9B4CF0");
        }
    }

    [Token(Token = "0x200000B")]
    public readonly struct OperationAwaiter<T> : INotifyCompletion
    {
        [Token(Token = "0x200000C")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass2_0
        {
            [Token(Token = "0x400000E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public Action continuation;

            [Token(Token = "0x400000F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public IOperation<T> operation;

            [Token(Token = "0x6000034")]
            public _003C_003Ec__DisplayClass2_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=unavailable");
            }

            [Token(Token = "0x6000035")]
            internal void _003COnCompleted_003Eg__OnOperationCompletedEvent_007C0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=unavailable");
            }
        }

        [Token(Token = "0x400000D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly IOperation<T> _operation;

        [Token(Token = "0x17000003")]
        public bool IsCompleted
        {
            [Token(Token = "0x6000032")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=unavailable"); }
        }

        [Token(Token = "0x6000030")]
        public OperationAwaiter(IOperation<T> operation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=unavailable");
        }

        [Token(Token = "0x6000031")]
        public void OnCompleted(Action continuation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=unavailable");
        }

        [Token(Token = "0x6000033")]
        public IOperation<T> GetResult()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=unavailable");
        }
    }

    [Token(Token = "0x200000D")]
    public readonly struct OperationAwaiter<T0, T1> : INotifyCompletion
    {
        [Token(Token = "0x200000E")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass2_0
        {
            [Token(Token = "0x4000011")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public Action continuation;

            [Token(Token = "0x4000012")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public IOperation<T0, T1> operation;

            [Token(Token = "0x600003A")]
            public _003C_003Ec__DisplayClass2_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=unavailable");
            }

            [Token(Token = "0x600003B")]
            internal void _003COnCompleted_003Eg__OnOperationCompletedEvent_007C0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=unavailable");
            }
        }

        [Token(Token = "0x4000010")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly IOperation<T0, T1> _operation;

        [Token(Token = "0x17000004")]
        public bool IsCompleted
        {
            [Token(Token = "0x6000038")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=unavailable"); }
        }

        [Token(Token = "0x6000036")]
        public OperationAwaiter(IOperation<T0, T1> operation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=unavailable");
        }

        [Token(Token = "0x6000037")]
        public void OnCompleted(Action continuation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=unavailable");
        }

        [Token(Token = "0x6000039")]
        public IOperation<T0, T1> GetResult()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=unavailable");
        }
    }

    [Token(Token = "0x200000F")]
    public readonly struct OperationAwaiter<T0, T1, T2> : INotifyCompletion
    {
        [Token(Token = "0x2000010")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass2_0
        {
            [Token(Token = "0x4000014")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public Action continuation;

            [Token(Token = "0x4000015")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public IOperation<T0, T1, T2> operation;

            [Token(Token = "0x6000040")]
            public _003C_003Ec__DisplayClass2_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000040 token=0x6000040 RVA=unavailable");
            }

            [Token(Token = "0x6000041")]
            internal void _003COnCompleted_003Eg__OnOperationCompletedEvent_007C0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000041 token=0x6000041 RVA=unavailable");
            }
        }

        [Token(Token = "0x4000013")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private readonly IOperation<T0, T1, T2> _operation;

        [Token(Token = "0x17000005")]
        public bool IsCompleted
        {
            [Token(Token = "0x600003E")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=unavailable"); }
        }

        [Token(Token = "0x600003C")]
        public OperationAwaiter(IOperation<T0, T1, T2> operation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=unavailable");
        }

        [Token(Token = "0x600003D")]
        public void OnCompleted(Action continuation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=unavailable");
        }

        [Token(Token = "0x600003F")]
        public IOperation<T0, T1, T2> GetResult()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003F token=0x600003F RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000011")]
    [CompilerGenerated]
    private struct _003CAwait_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x4000016")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000017")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x4000018")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken token;

        [Token(Token = "0x4000019")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Task task;

        [Token(Token = "0x400001A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationTokenRegistration _003Csubscriber_003E5__2;

        [Token(Token = "0x400001B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x6000042")]
        [Address(RVA = "0x27B0760", Offset = "0x27AF160", VA = "0x1827B0760", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000042 token=0x6000042 RVA=0x27B0760");
        }

        [Token(Token = "0x6000043")]
        [Address(RVA = "0x27B0B70", Offset = "0x27AF570", VA = "0x1827B0B70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000043 token=0x6000043 RVA=0x27B0B70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000012")]
    [CompilerGenerated]
    private struct _003CDelay_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x400001C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400001D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400001E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float seconds;

        [Token(Token = "0x400001F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000044")]
        [Address(RVA = "0x27B0BE0", Offset = "0x27AF5E0", VA = "0x1827B0BE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000044 token=0x6000044 RVA=0x27B0BE0");
        }

        [Token(Token = "0x6000045")]
        [Address(RVA = "0x27B0F80", Offset = "0x27AF980", VA = "0x1827B0F80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=0x27B0F80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000013")]
    [CompilerGenerated]
    private struct _003CFailIfCancelled_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x4000020")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000021")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4000022")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken token;

        [Token(Token = "0x4000023")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Task<IResult> task;

        [Token(Token = "0x4000024")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationTokenRegistration _003Csubscriber_003E5__2;

        [Token(Token = "0x4000025")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x6000046")]
        [Address(RVA = "0x27B0FE0", Offset = "0x27AF9E0", VA = "0x1827B0FE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000046 token=0x6000046 RVA=0x27B0FE0");
        }

        [Token(Token = "0x6000047")]
        [Address(RVA = "0x27B14D0", Offset = "0x27AFED0", VA = "0x1827B14D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000047 token=0x6000047 RVA=0x27B14D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000014")]
    [CompilerGenerated]
    private struct _003CWaitUntil_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x4000026")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000027")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000028")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<bool> predicate;

        [Token(Token = "0x4000029")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400002A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000048")]
        [Address(RVA = "0x27B1540", Offset = "0x27AFF40", VA = "0x1827B1540", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000048 token=0x6000048 RVA=0x27B1540");
        }

        [Token(Token = "0x6000049")]
        [Address(RVA = "0x27B1730", Offset = "0x27B0130", VA = "0x1827B1730", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000049 token=0x6000049 RVA=0x27B1730");
        }
    }

    [Token(Token = "0x4000008")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Action<Task> _handleFinishedTask;

    [Token(Token = "0x4000009")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly Action<Task, object> _handleFinishedTaskWithErrorMessage;

    [Token(Token = "0x6000017")]
    [Address(RVA = "0x27AF620", Offset = "0x27AE020", VA = "0x1827AF620")]
    [AsyncStateMachine(typeof(_003CAwait_003Ed__0))]
    public static Task<bool> Await(this Task task, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x27AF620");
    }

    [Token(Token = "0x6000018")]
    [Address(RVA = "0x27AF820", Offset = "0x27AE220", VA = "0x1827AF820")]
    [AsyncStateMachine(typeof(_003CFailIfCancelled_003Ed__1))]
    public static Task<IResult> FailIfCancelled(this Task<IResult> task, CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x27AF820");
    }

    [Token(Token = "0x6000019")]
    [Address(RVA = "0x27AFA20", Offset = "0x27AE420", VA = "0x1827AFA20")]
    private static Task Await(this CancellationToken token, out CancellationTokenRegistration subscriber)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x27AFA20");
    }

    [Token(Token = "0x600001A")]
    private static void CompleteTaskSource<T>(this TaskCompletionSource<T> completionSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=unavailable");
    }

    [Token(Token = "0x600001B")]
    [Address(RVA = "0x27AFC60", Offset = "0x27AE660", VA = "0x1827AFC60")]
    [AsyncStateMachine(typeof(_003CWaitUntil_003Ed__4))]
    public static Task WaitUntil(Func<bool> predicate, [Optional] CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x27AFC60");
    }

    [Token(Token = "0x600001C")]
    public static void SetFromResult<T>(this TaskCompletionSource<T> completionSource, Result<T> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=unavailable");
    }

    [Token(Token = "0x600001D")]
    [Address(RVA = "0x27AFE60", Offset = "0x27AE860", VA = "0x1827AFE60")]
    public static OperationAwaiter GetAwaiter(this IOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x27AFE60");
    }

    [Token(Token = "0x600001E")]
    public static OperationAwaiter<T> GetAwaiter<T>(this IOperation<T> operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=unavailable");
    }

    [Token(Token = "0x600001F")]
    public static OperationAwaiter<T0, T1> GetAwaiter<T0, T1>(this IOperation<T0, T1> operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=unavailable");
    }

    [Token(Token = "0x6000020")]
    public static OperationAwaiter<T0, T1, T2> GetAwaiter<T0, T1, T2>(this IOperation<T0, T1, T2> operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=unavailable");
    }

    [Token(Token = "0x6000021")]
    [Address(RVA = "0x27AFEC0", Offset = "0x27AE8C0", VA = "0x1827AFEC0")]
    public static void HandleExceptions(this Task task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=0x27AFEC0");
    }

    [Token(Token = "0x6000022")]
    public static T ResultWithHandleExceptions<T>(this Task<T> task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=unavailable");
    }

    [Token(Token = "0x6000023")]
    [Address(RVA = "0x27AFF30", Offset = "0x27AE930", VA = "0x1827AFF30")]
    [AsyncStateMachine(typeof(_003CDelay_003Ed__16))]
    public static Task Delay(float seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=0x27AFF30");
    }

    [Token(Token = "0x6000024")]
    [Address(RVA = "0x27B0080", Offset = "0x27AEA80", VA = "0x1827B0080")]
    public static void HandleFinishedTask(Task task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=0x27B0080");
    }

    [Token(Token = "0x6000025")]
    private static void HandleFinishedTaskGeneric<T>(Task<T> task)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=unavailable");
    }

    [Token(Token = "0x6000026")]
    [Address(RVA = "0x27B0120", Offset = "0x27AEB20", VA = "0x1827B0120")]
    public static void HandleExceptions(this Task task, object errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=0x27B0120");
    }

    [Token(Token = "0x6000027")]
    public static T ResultWithHandleExceptions<T>(this Task<T> task, object errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=unavailable");
    }

    [Token(Token = "0x6000028")]
    [Address(RVA = "0x27B0200", Offset = "0x27AEC00", VA = "0x1827B0200")]
    private static void HandleFinishedTask(Task task, object errorMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x27B0200");
    }

    [Token(Token = "0x6000029")]
    [Address(RVA = "0x27B02B0", Offset = "0x27AECB0", VA = "0x1827B02B0")]
    static TasksExtensions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=0x27B02B0");
    }
}
