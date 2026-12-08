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
using EFT.UI.Matchmaker;
using EFT.Utilities;
using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x2001EBA")]
internal static class MatchingOperation
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EBB")]
    [CompilerGenerated]
    private struct _003CCancelMatching_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B3E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IClientSession session;

        [Token(Token = "0x400B3E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool isPet;

        [Token(Token = "0x400B3E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600C6BF")]
        [Address(RVA = "0xA3C7D0", Offset = "0xA3B1D0", VA = "0x180A3C7D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6BF token=0x600C6BF RVA=0xA3C7D0");
        }

        [Token(Token = "0x600C6C0")]
        [Address(RVA = "0xA3CB00", Offset = "0xA3B500", VA = "0x180A3CB00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6C0 token=0x600C6C0 RVA=0xA3CB00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EBC")]
    [CompilerGenerated]
    private struct _003CExecute_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<MatchingData> _003C_003Et__builder;

        [Token(Token = "0x400B3E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EMatchingType type;

        [Token(Token = "0x400B3EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B3EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public RaidSettings raidSettings;

        [Token(Token = "0x400B3EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public IClientSession session;

        [Token(Token = "0x400B3ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public MatchingProgress matchingProgress;

        [Token(Token = "0x400B3EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public string groupId;

        [Token(Token = "0x400B3EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public int timeoutMinutes;

        [Token(Token = "0x400B3F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public ClientMetricsEvents metricsEvents;

        [Token(Token = "0x400B3F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private bool _003CisPet_003E5__2;

        [Token(Token = "0x400B3F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private Task<MatchingData> _003CgameJob_003E5__3;

        [Token(Token = "0x400B3F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private Task<bool> _003CtimeoutJob_003E5__4;

        [Token(Token = "0x400B3F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B3F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private TaskAwaiter<Task> _003C_003Eu__2;

        [Token(Token = "0x400B3F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x600C6C1")]
        [Address(RVA = "0xA3CB60", Offset = "0xA3B560", VA = "0x180A3CB60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6C1 token=0x600C6C1 RVA=0xA3CB60");
        }

        [Token(Token = "0x600C6C2")]
        [Address(RVA = "0xA3DCD0", Offset = "0xA3C6D0", VA = "0x180A3DCD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6C2 token=0x600C6C2 RVA=0xA3DCD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001EBD")]
    [CompilerGenerated]
    private struct _003CStartSearchingTimeout_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x400B3F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B3F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400B3F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int timeoutMinutes;

        [Token(Token = "0x400B3FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Task gameJob;

        [Token(Token = "0x400B3FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Task> _003C_003Eu__1;

        [Token(Token = "0x600C6C3")]
        [Address(RVA = "0xA3DD40", Offset = "0xA3C740", VA = "0x180A3DD40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6C3 token=0x600C6C3 RVA=0xA3DD40");
        }

        [Token(Token = "0x600C6C4")]
        [Address(RVA = "0xA3E1B0", Offset = "0xA3CBB0", VA = "0x180A3E1B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6C4 token=0x600C6C4 RVA=0xA3E1B0");
        }
    }

    [Token(Token = "0x400B3DF")]
    public const string MATCHING_TIMEOUT_ERROR = "matching/timeout";

    [Token(Token = "0x400B3E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static bool ReadyToMatching__BackingField;

    [Token(Token = "0x400B3E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1")]
    [CompilerGenerated]
    private static bool MatchingCanceledByPlayer__BackingField;

    [Token(Token = "0x17001D0F")]
    public static bool ReadyToMatching
    {
        [Token(Token = "0x600C6B8")]
        [Address(RVA = "0xA3BFF0", Offset = "0xA3A9F0", VA = "0x180A3BFF0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6B8 token=0x600C6B8 RVA=0xA3BFF0"); }
        [Token(Token = "0x600C6B9")]
        [Address(RVA = "0xA3C030", Offset = "0xA3AA30", VA = "0x180A3C030")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6B9 token=0x600C6B9 RVA=0xA3C030"); }
    }

    [Token(Token = "0x17001D10")]
    public static bool MatchingCanceledByPlayer
    {
        [Token(Token = "0x600C6BA")]
        [Address(RVA = "0xA3C070", Offset = "0xA3AA70", VA = "0x180A3C070")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6BA token=0x600C6BA RVA=0xA3C070"); }
        [Token(Token = "0x600C6BB")]
        [Address(RVA = "0xA3C0B0", Offset = "0xA3AAB0", VA = "0x180A3C0B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6BB token=0x600C6BB RVA=0xA3C0B0"); }
    }

    [Token(Token = "0x600C6BC")]
    [Address(RVA = "0xA3C100", Offset = "0xA3AB00", VA = "0x180A3C100")]
    [AsyncStateMachine(typeof(_003CExecute_003Ed__9))]
    public static Task<MatchingData> Execute(
        IClientSession session,
        RaidSettings raidSettings,
        string groupId,
        EMatchingType type,
        CancellationToken cancellationToken,
        ClientMetricsEvents metricsEvents,
        int timeoutMinutes,
        MatchingProgress matchingProgress
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6BC token=0x600C6BC RVA=0xA3C100");
    }

    [Token(Token = "0x600C6BD")]
    [Address(RVA = "0xA3C480", Offset = "0xA3AE80", VA = "0x180A3C480")]
    [AsyncStateMachine(typeof(_003CStartSearchingTimeout_003Ed__10))]
    private static Task<bool> StartSearchingTimeout(int timeoutMinutes, Task gameJob)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6BD token=0x600C6BD RVA=0xA3C480");
    }

    [Token(Token = "0x600C6BE")]
    [Address(RVA = "0xA3C610", Offset = "0xA3B010", VA = "0x180A3C610")]
    [AsyncStateMachine(typeof(_003CCancelMatching_003Ed__11))]
    private static Task CancelMatching(IClientSession session, bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C6BE token=0x600C6BE RVA=0xA3C610");
    }
}
