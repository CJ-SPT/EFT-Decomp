// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D83")]
internal sealed class ConnectionRecovery : IDisposable
{
    [Token(Token = "0x2001D84")]
    public enum ERecoveryAction
    {
        [Token(Token = "0x400ACE8")]
        Dismiss,

        [Token(Token = "0x400ACE9")]
        StartReload,

        [Token(Token = "0x400ACEA")]
        WaitOffline,

        [Token(Token = "0x400ACEB")]
        WaitOnline,

        [Token(Token = "0x400ACEC")]
        WaitReload,
    }

    [Token(Token = "0x2001D85")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x400ACED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ConnectionRecovery _003C_003E4__this;

        [Token(Token = "0x400ACEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Func<CancellationToken, Task> handler;

        [Token(Token = "0x600C22A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C22A token=0x600C22A RVA=0x6C2000");
        }

        [Token(Token = "0x600C22B")]
        [Address(RVA = "0x982D80", Offset = "0x981780", VA = "0x180982D80")]
        internal void _003CRegisterProfileRecoveryHandler_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C22B token=0x600C22B RVA=0x982D80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D86")]
    [CompilerGenerated]
    private struct _003CAllowWindowAfterDelay_003Ed__34 : IAsyncStateMachine
    {
        [Token(Token = "0x400ACEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ACF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ACF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400ACF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ConnectionRecovery _003C_003E4__this;

        [Token(Token = "0x400ACF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x600C22C")]
        [Address(RVA = "0x982EA0", Offset = "0x9818A0", VA = "0x180982EA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C22C token=0x600C22C RVA=0x982EA0");
        }

        [Token(Token = "0x600C22D")]
        [Address(RVA = "0x983310", Offset = "0x981D10", VA = "0x180983310", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C22D token=0x600C22D RVA=0x983310");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D87")]
    [CompilerGenerated]
    private struct _003CAwaitAsync_003Ed__30 : IAsyncStateMachine
    {
        [Token(Token = "0x400ACF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ACF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ACF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Task task;

        [Token(Token = "0x400ACF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400ACF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400ACF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C22E")]
        [Address(RVA = "0x983370", Offset = "0x981D70", VA = "0x180983370", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C22E token=0x600C22E RVA=0x983370");
        }

        [Token(Token = "0x600C22F")]
        [Address(RVA = "0x983800", Offset = "0x982200", VA = "0x180983800", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C22F token=0x600C22F RVA=0x983800");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D88")]
    [CompilerGenerated]
    private struct _003CHoldRetryButton_003Ed__40 : IAsyncStateMachine
    {
        [Token(Token = "0x400ACFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ACFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ACFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DefaultUIButton button;

        [Token(Token = "0x400ACFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ConnectionRecovery _003C_003E4__this;

        [Token(Token = "0x400ACFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private DateTime _003Cstarted_003E5__2;

        [Token(Token = "0x400ACFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C230")]
        [Address(RVA = "0x983860", Offset = "0x982260", VA = "0x180983860", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C230 token=0x600C230 RVA=0x983860");
        }

        [Token(Token = "0x600C231")]
        [Address(RVA = "0x983FF0", Offset = "0x9829F0", VA = "0x180983FF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C231 token=0x600C231 RVA=0x983FF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D89")]
    [CompilerGenerated]
    private struct _003CReadAsync_003Ed__28 : IAsyncStateMachine
    {
        [Token(Token = "0x400AD00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AD01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AD02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400AD03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IEftSession session;

        [Token(Token = "0x400AD04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Func<Task> read;

        [Token(Token = "0x400AD05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TimeSpan _003CretryDelay_003E5__2;

        [Token(Token = "0x400AD06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C232")]
        [Address(RVA = "0x984050", Offset = "0x982A50", VA = "0x180984050", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C232 token=0x600C232 RVA=0x984050");
        }

        [Token(Token = "0x600C233")]
        [Address(RVA = "0x984780", Offset = "0x983180", VA = "0x180984780", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C233 token=0x600C233 RVA=0x984780");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D8A")]
    [CompilerGenerated]
    private struct _003CReloadProfile_003Ed__45 : IAsyncStateMachine
    {
        [Token(Token = "0x400AD07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AD08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AD09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConnectionRecovery _003C_003E4__this;

        [Token(Token = "0x400AD0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400AD0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Func<CancellationToken, Task> handler;

        [Token(Token = "0x400AD0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400AD0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private int _003Cgeneration_003E5__2;

        [Token(Token = "0x400AD0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C234")]
        [Address(RVA = "0x9847E0", Offset = "0x9831E0", VA = "0x1809847E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C234 token=0x600C234 RVA=0x9847E0");
        }

        [Token(Token = "0x600C235")]
        [Address(RVA = "0x984D70", Offset = "0x983770", VA = "0x180984D70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C235 token=0x600C235 RVA=0x984D70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D8B")]
    [CompilerGenerated]
    private struct _003CReloadRecoveringProfile_003Ed__32 : IAsyncStateMachine
    {
        [Token(Token = "0x400AD0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AD10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400AD11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400AD12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool flush;

        [Token(Token = "0x400AD13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IEftSession session;

        [Token(Token = "0x400AD14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Func<int, CancellationToken, Task> restore;

        [Token(Token = "0x400AD15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private int _003Cgeneration_003E5__2;

        [Token(Token = "0x400AD16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x400AD17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C236")]
        [Address(RVA = "0x984DD0", Offset = "0x9837D0", VA = "0x180984DD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C236 token=0x600C236 RVA=0x984DD0");
        }

        [Token(Token = "0x600C237")]
        [Address(RVA = "0x985480", Offset = "0x983E80", VA = "0x180985480", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C237 token=0x600C237 RVA=0x985480");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D8C")]
    [CompilerGenerated]
    private struct _003CRunLoop_003Ed__46 : IAsyncStateMachine
    {
        [Token(Token = "0x400AD18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AD19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AD1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConnectionRecovery _003C_003E4__this;

        [Token(Token = "0x400AD1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400AD1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TimeSpan _003CretryDelay_003E5__2;

        [Token(Token = "0x400AD1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private bool _003Creachable_003E5__3;

        [Token(Token = "0x400AD1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Task _003Creload_003E5__4;

        [Token(Token = "0x400AD1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400AD20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x600C238")]
        [Address(RVA = "0x9854F0", Offset = "0x983EF0", VA = "0x1809854F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C238 token=0x600C238 RVA=0x9854F0");
        }

        [Token(Token = "0x600C239")]
        [Address(RVA = "0x986570", Offset = "0x984F70", VA = "0x180986570", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C239 token=0x600C239 RVA=0x986570");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D8D")]
    [CompilerGenerated]
    private struct _003CWaitForReloadOrRetry_003Ed__47 : IAsyncStateMachine
    {
        [Token(Token = "0x400AD21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AD22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AD23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConnectionRecovery _003C_003E4__this;

        [Token(Token = "0x400AD24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Task reload;

        [Token(Token = "0x400AD25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400AD26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskCompletionSource _003Cretry_003E5__2;

        [Token(Token = "0x400AD27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x600C23A")]
        [Address(RVA = "0x9865D0", Offset = "0x984FD0", VA = "0x1809865D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C23A token=0x600C23A RVA=0x9865D0");
        }

        [Token(Token = "0x600C23B")]
        [Address(RVA = "0x986C10", Offset = "0x985610", VA = "0x180986C10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C23B token=0x600C23B RVA=0x986C10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D8E")]
    [CompilerGenerated]
    private struct _003CWaitForRetry_003Ed__48 : IAsyncStateMachine
    {
        [Token(Token = "0x400AD28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AD29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AD2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConnectionRecovery _003C_003E4__this;

        [Token(Token = "0x400AD2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TimeSpan delay;

        [Token(Token = "0x400AD2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400AD2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskCompletionSource _003Cretry_003E5__2;

        [Token(Token = "0x400AD2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x600C23C")]
        [Address(RVA = "0x986C70", Offset = "0x985670", VA = "0x180986C70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C23C token=0x600C23C RVA=0x986C70");
        }

        [Token(Token = "0x600C23D")]
        [Address(RVA = "0x987240", Offset = "0x985C40", VA = "0x180987240", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C23D token=0x600C23D RVA=0x987240");
        }
    }

    [Token(Token = "0x400ACD2")]
    private const string CONNECTION_LOST_HEADER_KEY = "NetworkError/ConnectionLostHeader";

    [Token(Token = "0x400ACD3")]
    private const string CONNECTION_LOST_MESSAGE_KEY = "NetworkError/ConnectionLostMessage";

    [Token(Token = "0x400ACD4")]
    private const string CONNECTION_LOST_RETRY_BUTTON_KEY = "NetworkError/ConnectionLostRetry";

    [Token(Token = "0x400ACD5")]
    private const string CONNECTION_LOST_EXIT_BUTTON_KEY = "NetworkError/ConnectionLostExit";

    [Token(Token = "0x400ACD6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly TimeSpan _retryInterval;

    [Token(Token = "0x400ACD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly TimeSpan _maximumRetryInterval;

    [Token(Token = "0x400ACD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly IEftSession _session;

    [Token(Token = "0x400ACD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static readonly TimeSpan _minimumRetryPress;

    [Token(Token = "0x400ACDA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private MessageWindowContext _window;

    [Token(Token = "0x400ACDB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private DefaultUIButton _retryButton;

    [Token(Token = "0x400ACDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private CancellationTokenSource _loopCancellation;

    [Token(Token = "0x400ACDD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private CancellationTokenSource _profileCancellation;

    [Token(Token = "0x400ACDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private Func<CancellationToken, Task> _reloadProfile;

    [Token(Token = "0x400ACDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Task _profileReload;

    [Token(Token = "0x400ACE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private TaskCompletionSource _retryNow;

    [Token(Token = "0x400ACE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private TaskCompletionSource _pressedRetry;

    [Token(Token = "0x400ACE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private int _attemptedRecoveryGeneration;

    [Token(Token = "0x400ACE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private bool _retryRecovery;

    [Token(Token = "0x400ACE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5D")]
    private bool _stopped;

    [Token(Token = "0x400ACE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5E")]
    private bool _windowRequested;

    [Token(Token = "0x400ACE6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5F")]
    private bool _windowDelayPassed;

    [Token(Token = "0x17001CE4")]
    public IEftSession Session
    {
        [Token(Token = "0x600C20C")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x0600C20C nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._session;
        }
    }

    [Token(Token = "0x600C20D")]
    [Address(RVA = "0x980060", Offset = "0x97EA60", VA = "0x180980060")]
    public ConnectionRecovery(IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C20D token=0x600C20D RVA=0x980060");
    }

    [Token(Token = "0x600C20E")]
    [Address(RVA = "0x980280", Offset = "0x97EC80", VA = "0x180980280")]
    public IDisposable RegisterProfileRecoveryHandler(Func<CancellationToken, Task> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C20E token=0x600C20E RVA=0x980280");
    }

    [Token(Token = "0x600C20F")]
    [Address(RVA = "0x9805A0", Offset = "0x97EFA0", VA = "0x1809805A0")]
    internal static bool IsConnectionFailure(Exception exception)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C20F token=0x600C20F RVA=0x9805A0");
    }

    [Token(Token = "0x600C210")]
    [Address(RVA = "0x9805F0", Offset = "0x97EFF0", VA = "0x1809805F0")]
    internal static bool DeferredAttemptNeedsRestart(Exception exception)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C210 token=0x600C210 RVA=0x9805F0");
    }

    [Token(Token = "0x600C211")]
    [Address(RVA = "0x980690", Offset = "0x97F090", VA = "0x180980690")]
    [AsyncStateMachine(typeof(_003CReadAsync_003Ed__28))]
    internal static Task ReadAsync(IEftSession session, Func<Task> read, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C211 token=0x600C211 RVA=0x980690");
    }

    [Token(Token = "0x600C212")]
    [Address(RVA = "0x980910", Offset = "0x97F310", VA = "0x180980910")]
    private static TimeSpan IncreaseRetryDelay(TimeSpan delay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C212 token=0x600C212 RVA=0x980910");
    }

    [Token(Token = "0x600C213")]
    [Address(RVA = "0x9809E0", Offset = "0x97F3E0", VA = "0x1809809E0")]
    [AsyncStateMachine(typeof(_003CAwaitAsync_003Ed__30))]
    internal static Task AwaitAsync(Task task, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C213 token=0x600C213 RVA=0x9809E0");
    }

    [Token(Token = "0x600C214")]
    [Address(RVA = "0x980BF0", Offset = "0x97F5F0", VA = "0x180980BF0")]
    internal static ERecoveryAction SelectRecoveryAction(
        bool sessionDestroyed,
        bool reachable,
        bool recovering,
        bool hasHandler,
        bool reloadRunning,
        bool attemptedThisGeneration,
        bool retryRequested
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C214 token=0x600C214 RVA=0x980BF0");
    }

    [Token(Token = "0x600C215")]
    [Address(RVA = "0x980C40", Offset = "0x97F640", VA = "0x180980C40")]
    [AsyncStateMachine(typeof(_003CReloadRecoveringProfile_003Ed__32))]
    internal static Task<bool> ReloadRecoveringProfile(
        IEftSession session,
        bool flush,
        Func<int, CancellationToken, Task> restore,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C215 token=0x600C215 RVA=0x980C40");
    }

    [Token(Token = "0x600C216")]
    [Address(RVA = "0x980EC0", Offset = "0x97F8C0", VA = "0x180980EC0")]
    private void OnTransportLost()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C216 token=0x600C216 RVA=0x980EC0");
    }

    [Token(Token = "0x600C217")]
    [Address(RVA = "0x981100", Offset = "0x97FB00", VA = "0x180981100")]
    [AsyncStateMachine(typeof(_003CAllowWindowAfterDelay_003Ed__34))]
    private Task AllowWindowAfterDelay(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C217 token=0x600C217 RVA=0x981100");
    }

    [Token(Token = "0x600C218")]
    [Address(RVA = "0x981300", Offset = "0x97FD00", VA = "0x180981300")]
    private void ShowWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C218 token=0x600C218 RVA=0x981300");
    }

    [Token(Token = "0x600C219")]
    [Address(RVA = "0x981680", Offset = "0x980080", VA = "0x180981680")]
    private void OnSessionError(EBackendErrorCode code, string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C219 token=0x600C219 RVA=0x981680");
    }

    [Token(Token = "0x600C21A")]
    [Address(RVA = "0x9816C0", Offset = "0x9800C0", VA = "0x1809816C0")]
    private void RequestRetry()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C21A token=0x600C21A RVA=0x9816C0");
    }

    [Token(Token = "0x600C21B")]
    [Address(RVA = "0x981720", Offset = "0x980120", VA = "0x180981720")]
    private void RequestProfileReload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C21B token=0x600C21B RVA=0x981720");
    }

    [Token(Token = "0x600C21C")]
    [Address(RVA = "0x981790", Offset = "0x980190", VA = "0x180981790")]
    private void PressRetry()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C21C token=0x600C21C RVA=0x981790");
    }

    [Token(Token = "0x600C21D")]
    [Address(RVA = "0x981920", Offset = "0x980320", VA = "0x180981920")]
    [AsyncStateMachine(typeof(_003CHoldRetryButton_003Ed__40))]
    private Task HoldRetryButton(DefaultUIButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C21D token=0x600C21D RVA=0x981920");
    }

    [Token(Token = "0x600C21E")]
    [Address(RVA = "0x981B30", Offset = "0x980530", VA = "0x180981B30")]
    private Task WaitForPressedRetry()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C21E token=0x600C21E RVA=0x981B30");
    }

    [Token(Token = "0x600C21F")]
    [Address(RVA = "0x981C70", Offset = "0x980670", VA = "0x180981C70")]
    private void FinishPressedRetry()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C21F token=0x600C21F RVA=0x981C70");
    }

    [Token(Token = "0x600C220")]
    [Address(RVA = "0x981D30", Offset = "0x980730", VA = "0x180981D30")]
    private void OnProfileRecoveryRequired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C220 token=0x600C220 RVA=0x981D30");
    }

    [Token(Token = "0x600C221")]
    [Address(RVA = "0x981D50", Offset = "0x980750", VA = "0x180981D50")]
    private void Exit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C221 token=0x600C221 RVA=0x981D50");
    }

    [Token(Token = "0x600C222")]
    [Address(RVA = "0x981DA0", Offset = "0x9807A0", VA = "0x180981DA0")]
    [AsyncStateMachine(typeof(_003CReloadProfile_003Ed__45))]
    private Task ReloadProfile(Func<CancellationToken, Task> handler, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C222 token=0x600C222 RVA=0x981DA0");
    }

    [Token(Token = "0x600C223")]
    [Address(RVA = "0x982020", Offset = "0x980A20", VA = "0x180982020")]
    [AsyncStateMachine(typeof(_003CRunLoop_003Ed__46))]
    private Task RunLoop(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C223 token=0x600C223 RVA=0x982020");
    }

    [Token(Token = "0x600C224")]
    [Address(RVA = "0x982240", Offset = "0x980C40", VA = "0x180982240")]
    [AsyncStateMachine(typeof(_003CWaitForReloadOrRetry_003Ed__47))]
    private Task WaitForReloadOrRetry(Task reload, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C224 token=0x600C224 RVA=0x982240");
    }

    [Token(Token = "0x600C225")]
    [Address(RVA = "0x9824C0", Offset = "0x980EC0", VA = "0x1809824C0")]
    [AsyncStateMachine(typeof(_003CWaitForRetry_003Ed__48))]
    private Task WaitForRetry(TimeSpan delay, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C225 token=0x600C225 RVA=0x9824C0");
    }

    [Token(Token = "0x600C226")]
    [Address(RVA = "0x982700", Offset = "0x981100", VA = "0x180982700", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C226 token=0x600C226 RVA=0x982700");
    }

    [Token(Token = "0x600C227")]
    [Address(RVA = "0x9828D0", Offset = "0x9812D0", VA = "0x1809828D0")]
    private void Dismiss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C227 token=0x600C227 RVA=0x9828D0");
    }

    [Token(Token = "0x600C228")]
    [Address(RVA = "0x982B90", Offset = "0x981590", VA = "0x180982B90")]
    private void CloseWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C228 token=0x600C228 RVA=0x982B90");
    }

    [Token(Token = "0x600C229")]
    [Address(RVA = "0x982C10", Offset = "0x981610", VA = "0x180982C10")]
    static ConnectionRecovery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C229 token=0x600C229 RVA=0x982C10");
    }
}
