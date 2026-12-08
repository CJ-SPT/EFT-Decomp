// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000005")]
public static class InGameMemoryManagement
{
    [Serializable]
    [Token(Token = "0x2000006")]
    public struct MemoryManagementSettings
    {
        [Token(Token = "0x400000B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly MemoryManagementSettings Default;

        [Token(Token = "0x400000C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool HeapPreAllocationEnabled;

        [Token(Token = "0x400000D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public int HeapPreAllocationMB;

        [Token(Token = "0x400000E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public bool OverrideRamCleanerSettings;

        [Token(Token = "0x400000F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x9")]
        public bool RamCleanerEnabled;

        [Token(Token = "0x4000010")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public int GigabytesRequiredToDisableGCDuringRaid;

        [Token(Token = "0x4000011")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool AggressiveGC;

        [Token(Token = "0x600002B")]
        [Address(RVA = "0x595D470", Offset = "0x595BE70", VA = "0x18595D470")]
        static MemoryManagementSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=0x595D470");
        }
    }

    [Serializable]
    [Token(Token = "0x2000007")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000012")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000013")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<bool> _003C_003E9__32_0;

        [Token(Token = "0x600002C")]
        [Address(RVA = "0x595D4E0", Offset = "0x595BEE0", VA = "0x18595D4E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002C token=0x600002C RVA=0x595D4E0");
        }

        [Token(Token = "0x600002D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=0x6C2000");
        }

        [Token(Token = "0x600002E")]
        [Address(RVA = "0x595D580", Offset = "0x595BF80", VA = "0x18595D580")]
        internal bool _003CEmptyWorkingSetAsync_003Eb__32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=0x595D580");
        }

        [Token(Token = "0x600002F")]
        [Address(RVA = "0x595D610", Offset = "0x595C010", VA = "0x18595D610")]
        internal void _003C_002Ecctor_003Eb__44_0(string s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=0x595D610");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000008")]
    [CompilerGenerated]
    private struct _003CCollectIncrementalSweepAsync_003Ed__35 : IAsyncStateMachine
    {
        [Token(Token = "0x4000014")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000015")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<float> _003C_003Et__builder;

        [Token(Token = "0x4000016")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ulong nanosecondsPerIteration;

        [Token(Token = "0x4000017")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float maxSecondsPerPass;

        [Token(Token = "0x4000018")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public int passes;

        [Token(Token = "0x4000019")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private float _003CtotalStart_003E5__2;

        [Token(Token = "0x400001A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private int _003Cpass_003E5__3;

        [Token(Token = "0x400001B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float _003CpassStart_003E5__4;

        [Token(Token = "0x400001C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        private bool _003CneedToClear_003E5__5;

        [Token(Token = "0x400001D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private int _003Citerations_003E5__6;

        [Token(Token = "0x400001E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000030")]
        [Address(RVA = "0x595D660", Offset = "0x595C060", VA = "0x18595D660", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=0x595D660");
        }

        [Token(Token = "0x6000031")]
        [Address(RVA = "0x595DDC0", Offset = "0x595C7C0", VA = "0x18595DDC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=0x595DDC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000009")]
    [CompilerGenerated]
    private struct _003CEmptyWorkingSetAsync_003Ed__32 : IAsyncStateMachine
    {
        [Token(Token = "0x400001F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000020")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000021")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x6000032")]
        [Address(RVA = "0x595DE30", Offset = "0x595C830", VA = "0x18595DE30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=0x595DE30");
        }

        [Token(Token = "0x6000033")]
        [Address(RVA = "0x595E2E0", Offset = "0x595CCE0", VA = "0x18595E2E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=0x595E2E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000A")]
    [CompilerGenerated]
    private struct _003CPurgeAfterRaidAsync_003Ed__39 : IAsyncStateMachine
    {
        [Token(Token = "0x4000022")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000023")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000024")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool emptyWorkingSet;

        [Token(Token = "0x4000025")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Func<AsyncOperation> unloadUnusedAssets;

        [Token(Token = "0x4000026")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000034")]
        [Address(RVA = "0x595E340", Offset = "0x595CD40", VA = "0x18595E340", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=0x595E340");
        }

        [Token(Token = "0x6000035")]
        [Address(RVA = "0x595EA20", Offset = "0x595D420", VA = "0x18595EA20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=0x595EA20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000B")]
    [CompilerGenerated]
    private struct _003CPurgeAfterRaidBodyAsync_003Ed__40 : IAsyncStateMachine
    {
        [Token(Token = "0x4000027")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000028")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000029")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<AsyncOperation> unloadUnusedAssets;

        [Token(Token = "0x400002A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool emptyWorkingSet;

        [Token(Token = "0x400002B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400002C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<float> _003C_003Eu__2;

        [Token(Token = "0x6000036")]
        [Address(RVA = "0x595EA80", Offset = "0x595D480", VA = "0x18595EA80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=0x595EA80");
        }

        [Token(Token = "0x6000037")]
        [Address(RVA = "0x595F2A0", Offset = "0x595DCA0", VA = "0x18595F2A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=0x595F2A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000C")]
    [CompilerGenerated]
    private struct _003CUnloadAssetsAfterRaidAsync_003Ed__37 : IAsyncStateMachine
    {
        [Token(Token = "0x400002D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400002E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400002F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<AsyncOperation> unloadUnusedAssets;

        [Token(Token = "0x4000030")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000038")]
        [Address(RVA = "0x595F300", Offset = "0x595DD00", VA = "0x18595F300", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=0x595F300");
        }

        [Token(Token = "0x6000039")]
        [Address(RVA = "0x595F9F0", Offset = "0x595E3F0", VA = "0x18595F9F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=0x595F9F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000D")]
    [CompilerGenerated]
    private struct _003CUnloadAssetsAfterRaidBodyAsync_003Ed__38 : IAsyncStateMachine
    {
        [Token(Token = "0x4000031")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000032")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000033")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<AsyncOperation> unloadUnusedAssets;

        [Token(Token = "0x4000034")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private AsyncOperation _003CunloadOperation_003E5__2;

        [Token(Token = "0x4000035")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600003A")]
        [Address(RVA = "0x595FA50", Offset = "0x595E450", VA = "0x18595FA50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=0x595FA50");
        }

        [Token(Token = "0x600003B")]
        [Address(RVA = "0x595FDB0", Offset = "0x595E7B0", VA = "0x18595FDB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=0x595FDB0");
        }
    }

    [Token(Token = "0x4000002")]
    private const float COLLECT_DELAY = 600f;

    [Token(Token = "0x4000003")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static float _lastCollectTime;

    [Token(Token = "0x4000004")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    [CompilerGenerated]
    private static MemoryManagementSettings Settings__BackingField;

    [Token(Token = "0x4000005")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public static Action<string> Logger;

    [Token(Token = "0x4000006")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private static bool PostRaidPurgeCompleted__BackingField;

    [Token(Token = "0x4000007")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x21")]
    [CompilerGenerated]
    private static bool PostRaidPurgePending__BackingField;

    [Token(Token = "0x4000008")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x22")]
    [CompilerGenerated]
    private static bool PostRaidAssetsUnloaded__BackingField;

    [Token(Token = "0x4000009")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private static Task _purgeInFlight;

    [Token(Token = "0x400000A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private static Task _assetsUnloadInFlight;

    [Token(Token = "0x17000001")]
    private static float CurrentMemorySize
    {
        [Token(Token = "0x600000E")]
        [Address(RVA = "0x595AF00", Offset = "0x5959900", VA = "0x18595AF00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x595AF00"); }
    }

    [Token(Token = "0x17000002")]
    public static MemoryManagementSettings Settings
    {
        [Token(Token = "0x600000F")]
        [Address(RVA = "0x595AF60", Offset = "0x5959960", VA = "0x18595AF60")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x595AF60"); }
        [Token(Token = "0x6000010")]
        [Address(RVA = "0x595AFD0", Offset = "0x59599D0", VA = "0x18595AFD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x595AFD0"); }
    }

    [Token(Token = "0x17000003")]
    public static bool PostRaidPurgeCompleted
    {
        [Token(Token = "0x6000011")]
        [Address(RVA = "0x595B030", Offset = "0x5959A30", VA = "0x18595B030")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x595B030"); }
        [Token(Token = "0x6000012")]
        [Address(RVA = "0x595B090", Offset = "0x5959A90", VA = "0x18595B090")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x595B090"); }
    }

    [Token(Token = "0x17000004")]
    public static bool PostRaidPurgePending
    {
        [Token(Token = "0x6000013")]
        [Address(RVA = "0x595B0F0", Offset = "0x5959AF0", VA = "0x18595B0F0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x595B0F0"); }
        [Token(Token = "0x6000014")]
        [Address(RVA = "0x595B150", Offset = "0x5959B50", VA = "0x18595B150")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x595B150"); }
    }

    [Token(Token = "0x17000005")]
    public static bool PostRaidAssetsUnloaded
    {
        [Token(Token = "0x6000015")]
        [Address(RVA = "0x595B1B0", Offset = "0x5959BB0", VA = "0x18595B1B0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x595B1B0"); }
        [Token(Token = "0x6000016")]
        [Address(RVA = "0x595B210", Offset = "0x5959C10", VA = "0x18595B210")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x595B210"); }
    }

    [Token(Token = "0x17000006")]
    public static bool GCEnabled
    {
        [Token(Token = "0x600001A")]
        [Address(RVA = "0x595B660", Offset = "0x595A060", VA = "0x18595B660")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x595B660"); }
        [Token(Token = "0x600001B")]
        [Address(RVA = "0x595B6B0", Offset = "0x595A0B0", VA = "0x18595B6B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x595B6B0"); }
    }

    [Token(Token = "0x6000017")]
    [Address(RVA = "0x595B270", Offset = "0x5959C70", VA = "0x18595B270")]
    private static void ResetPostRaidPurgeState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x595B270");
    }

    [Token(Token = "0x6000018")]
    [Address(RVA = "0x595B390", Offset = "0x5959D90", VA = "0x18595B390")]
    public static void LeaveRaidMemoryMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x595B390");
    }

    [Token(Token = "0x6000019")]
    [Address(RVA = "0x595B4F0", Offset = "0x5959EF0", VA = "0x18595B4F0")]
    public static void EnterRaidMemoryMode(bool emptyWorkingSet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x595B4F0");
    }

    [Token(Token = "0x600001C")]
    [Address(RVA = "0x595BAE0", Offset = "0x595A4E0", VA = "0x18595BAE0")]
    public static void Init(MemoryManagementSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=0x595BAE0");
    }

    [Token(Token = "0x600001D")]
    [Address(RVA = "0x595BB80", Offset = "0x595A580", VA = "0x18595BB80")]
    public static void EmptyWorkingSet()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x595BB80");
    }

    [Token(Token = "0x600001E")]
    [Address(RVA = "0x595BC50", Offset = "0x595A650", VA = "0x18595BC50")]
    [AsyncStateMachine(typeof(_003CEmptyWorkingSetAsync_003Ed__32))]
    private static Task EmptyWorkingSetAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=0x595BC50");
    }

    [Token(Token = "0x600001F")]
    [Address(RVA = "0x595BD90", Offset = "0x595A790", VA = "0x18595BD90")]
    public static float Collect(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x595BD90");
    }

    [Token(Token = "0x6000020")]
    [Address(RVA = "0x595BE00", Offset = "0x595A800", VA = "0x18595BE00")]
    public static float Collect(
        int generation,
        GCCollectionMode gcMode,
        bool isBlocking,
        bool compacting,
        bool force,
        bool aggressive = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=0x595BE00");
    }

    [Token(Token = "0x6000021")]
    [Address(RVA = "0x595C500", Offset = "0x595AF00", VA = "0x18595C500")]
    [AsyncStateMachine(typeof(_003CCollectIncrementalSweepAsync_003Ed__35))]
    private static Task<float> CollectIncrementalSweepAsync(float maxSecondsPerPass, ulong nanosecondsPerIteration, int passes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=0x595C500");
    }

    [Token(Token = "0x6000022")]
    [Address(RVA = "0x595C660", Offset = "0x595B060", VA = "0x18595C660")]
    public static float GetTotalAllocatedMemoryGB()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=0x595C660");
    }

    [Token(Token = "0x6000023")]
    [Address(RVA = "0x595C6D0", Offset = "0x595B0D0", VA = "0x18595C6D0")]
    [AsyncStateMachine(typeof(_003CUnloadAssetsAfterRaidAsync_003Ed__37))]
    public static Task UnloadAssetsAfterRaidAsync([Optional] Func<AsyncOperation> unloadUnusedAssets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=0x595C6D0");
    }

    [Token(Token = "0x6000024")]
    [Address(RVA = "0x595C880", Offset = "0x595B280", VA = "0x18595C880")]
    [AsyncStateMachine(typeof(_003CUnloadAssetsAfterRaidBodyAsync_003Ed__38))]
    private static Task UnloadAssetsAfterRaidBodyAsync(Func<AsyncOperation> unloadUnusedAssets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=0x595C880");
    }

    [Token(Token = "0x6000025")]
    [Address(RVA = "0x595CA30", Offset = "0x595B430", VA = "0x18595CA30")]
    [AsyncStateMachine(typeof(_003CPurgeAfterRaidAsync_003Ed__39))]
    public static Task PurgeAfterRaidAsync(bool emptyWorkingSet, [Optional] Func<AsyncOperation> unloadUnusedAssets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=0x595CA30");
    }

    [Token(Token = "0x6000026")]
    [Address(RVA = "0x595CBF0", Offset = "0x595B5F0", VA = "0x18595CBF0")]
    [AsyncStateMachine(typeof(_003CPurgeAfterRaidBodyAsync_003Ed__40))]
    private static Task PurgeAfterRaidBodyAsync(bool emptyWorkingSet, Func<AsyncOperation> unloadUnusedAssets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=0x595CBF0");
    }

    [Token(Token = "0x6000027")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private static void LogMemorySnapshot(string stage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=0x6C2000");
    }

    [Token(Token = "0x6000028")]
    [Address(RVA = "0x595CDC0", Offset = "0x595B7C0", VA = "0x18595CDC0")]
    public static void RunHeapPreAllocation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x595CDC0");
    }

    [PreserveSig]
    [Token(Token = "0x6000029")]
    [Address(RVA = "0x595D2D0", Offset = "0x595BCD0", VA = "0x18595D2D0")]
    private static extern bool EmptyWorkingSet(IntPtr hProcess);

    [Token(Token = "0x600002A")]
    [Address(RVA = "0x595D350", Offset = "0x595BD50", VA = "0x18595D350")]
    static InGameMemoryManagement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0x595D350");
    }
}
