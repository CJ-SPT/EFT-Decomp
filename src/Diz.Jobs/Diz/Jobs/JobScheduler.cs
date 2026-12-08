// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Diz.Jobs;

[Token(Token = "0x2000012")]
public class JobScheduler : MonoBehaviour
{
    [Token(Token = "0x2000013")]
    public class Stats
    {
        [Token(Token = "0x4000035")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public long WorkCpuLoad;

        [Token(Token = "0x4000036")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float WorkCpuLoadPercent;

        [Token(Token = "0x4000037")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SimpleAverage AvgWorkCpuLoad;

        [Token(Token = "0x4000038")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float MaxWorkCpuLoadPercent;

        [Token(Token = "0x600004F")]
        [Address(RVA = "0x28103B0", Offset = "0x280EDB0", VA = "0x1828103B0", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004F token=0x600004F RVA=0x28103B0");
        }

        [Token(Token = "0x6000050")]
        [Address(RVA = "0x2810680", Offset = "0x280F080", VA = "0x182810680")]
        public Stats()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000050 token=0x6000050 RVA=0x2810680");
        }
    }

    [Token(Token = "0x2000014")]
    [CompilerGenerated]
    private sealed class _003CStart_003Ed__56 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4000039")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400003A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400003B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public JobScheduler _003C_003E4__this;

        [Token(Token = "0x17000012")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6000054")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000054 token=0x6000054 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000013")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6000056")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000056 token=0x6000056 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6000051")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CStart_003Ed__56(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000051 token=0x6000051 RVA=0x6C2010");
        }

        [Token(Token = "0x6000052")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000052 token=0x6000052 RVA=0x6C2000");
        }

        [Token(Token = "0x6000053")]
        [Address(RVA = "0x2810710", Offset = "0x280F110", VA = "0x182810710", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000053 token=0x6000053 RVA=0x2810710");
        }

        [Token(Token = "0x6000055")]
        [Address(RVA = "0x2810880", Offset = "0x280F280", VA = "0x182810880", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000055 token=0x6000055 RVA=0x2810880");
        }
    }

    [Token(Token = "0x400001A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static int FreeTimeWindowFrame;

    [Token(Token = "0x400001B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    public static float MaxAvgFrameLoad;

    [Token(Token = "0x400001C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static MovingAverage _avgFrameTime;

    [Token(Token = "0x400001D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public static readonly Stats WorkingStats;

    [Token(Token = "0x400001E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private static bool _isManualUpdateInProgress;

    [Token(Token = "0x400001F")]
    private const int _predefinedBufferAllocation = 1024;

    [Token(Token = "0x4000020")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private static List<JobContinuation> _continuations;

    [Token(Token = "0x4000021")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private static List<JobContinuation> _continuationsDoubleBuffer;

    [Token(Token = "0x4000022")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private static List<JobContinuation> _delayedContinuations;

    [Token(Token = "0x4000023")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private static List<JobContinuation> _delayedContinuationsDoubleBuffer;

    [Token(Token = "0x4000024")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private static List<JobContinuation> _workingSet;

    [Token(Token = "0x4000025")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private ExecuteConditionGeneral _executeConditionGeneral;

    [Token(Token = "0x4000026")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private static ExecuteConditionJobFinish _executeConditionJobFinish;

    [Token(Token = "0x4000027")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    internal static readonly JobAwaiter JobAwaiter;

    [Token(Token = "0x4000028")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private static readonly JobAwaitable _jobAwaitable;

    [Token(Token = "0x4000029")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    internal static ContinuationProfiler ContinuationProfiler;

    [Token(Token = "0x400002A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private static readonly WaitForEndOfFrame _waitForEndOfFrame;

    [Token(Token = "0x400002B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Stopwatch _stopwatch;

    [Token(Token = "0x400002C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly Stopwatch _loop;

    [Token(Token = "0x400002D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private bool _forcedMode;

    [Token(Token = "0x400002E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    public float DefaultForceModeMultiplier;

    [Token(Token = "0x400002F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private float _forceModeMult;

    [Token(Token = "0x4000030")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private long FrameTicks__BackingField;

    [Token(Token = "0x4000031")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private long ForceModeMinLoopTicks__BackingField;

    [Token(Token = "0x4000032")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private byte SlowFrames__BackingField;

    [Token(Token = "0x4000033")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    private int _slowFrames;

    [Token(Token = "0x4000034")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private int _continuationsToExecuteCount;

    [Token(Token = "0x17000007")]
    public static int AvgTimeBufferSize
    {
        [Token(Token = "0x6000030")]
        [Address(RVA = "0x280D910", Offset = "0x280C310", VA = "0x18280D910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=0x280D910"); }
        [Token(Token = "0x6000031")]
        [Address(RVA = "0x280D980", Offset = "0x280C380", VA = "0x18280D980")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=0x280D980"); }
    }

    [Token(Token = "0x17000008")]
    public long FrameTicks
    {
        [Token(Token = "0x6000032")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=0x718780"); }
        [Token(Token = "0x6000033")]
        [Address(RVA = "0x73CBE0", Offset = "0x73B5E0", VA = "0x18073CBE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=0x73CBE0"); }
    }

    [Token(Token = "0x17000009")]
    public long LoopTicks
    {
        [Token(Token = "0x6000034")]
        [Address(RVA = "0x280DA70", Offset = "0x280C470", VA = "0x18280DA70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=0x280DA70"); }
    }

    [Token(Token = "0x1700000A")]
    public long ForceModeMinLoopTicks
    {
        [Token(Token = "0x6000035")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=0x7226E0"); }
        [Token(Token = "0x6000036")]
        [Address(RVA = "0xEE3FB0", Offset = "0xEE29B0", VA = "0x180EE3FB0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=0xEE3FB0"); }
    }

    [Token(Token = "0x1700000B")]
    public byte SlowFrames
    {
        [Token(Token = "0x6000037")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=0xC20910"); }
        [Token(Token = "0x6000038")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=0xC20920"); }
    }

    [Token(Token = "0x1700000C")]
    private bool HasFrameTime
    {
        [Token(Token = "0x6000039")]
        [Address(RVA = "0x280DA80", Offset = "0x280C480", VA = "0x18280DA80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=0x280DA80"); }
    }

    [Token(Token = "0x1700000D")]
    private static bool HasContinuations
    {
        [Token(Token = "0x600003A")]
        [Address(RVA = "0x280DAC0", Offset = "0x280C4C0", VA = "0x18280DAC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=0x280DAC0"); }
    }

    [Token(Token = "0x1700000E")]
    private float LoopTicksBudget
    {
        [Token(Token = "0x600003B")]
        [Address(RVA = "0x280DBA0", Offset = "0x280C5A0", VA = "0x18280DBA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=0x280DBA0"); }
    }

    [Token(Token = "0x1700000F")]
    private bool HasLoopTicks
    {
        [Token(Token = "0x600003C")]
        [Address(RVA = "0x280DC60", Offset = "0x280C660", VA = "0x18280DC60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=0x280DC60"); }
    }

    [Token(Token = "0x17000010")]
    public static int QueueLength
    {
        [Token(Token = "0x600003D")]
        [Address(RVA = "0x280DD50", Offset = "0x280C750", VA = "0x18280DD50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=0x280DD50"); }
    }

    [Token(Token = "0x17000011")]
    public bool IsForceModeEnabled
    {
        [Token(Token = "0x600003F")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003F token=0x600003F RVA=0x73CB70"); }
    }

    [Token(Token = "0x600003E")]
    [Address(RVA = "0x280DDD0", Offset = "0x280C7D0", VA = "0x18280DDD0")]
    public void Init(bool enableContinuationProfiler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=0x280DDD0");
    }

    [Token(Token = "0x6000040")]
    [Address(RVA = "0x280E010", Offset = "0x280CA10", VA = "0x18280E010")]
    public void SetForceMode(bool enable, float forceModeMultiplier = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000040 token=0x6000040 RVA=0x280E010");
    }

    [Token(Token = "0x6000041")]
    [Address(RVA = "0x280E2B0", Offset = "0x280CCB0", VA = "0x18280E2B0")]
    public void SetTargetFrameRate(int frameRate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000041 token=0x6000041 RVA=0x280E2B0");
    }

    [Token(Token = "0x6000042")]
    [Address(RVA = "0x280E480", Offset = "0x280CE80", VA = "0x18280E480")]
    [IteratorStateMachine(typeof(_003CStart_003Ed__56))]
    private IEnumerator Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000042 token=0x6000042 RVA=0x280E480");
    }

    [Token(Token = "0x6000043")]
    [Address(RVA = "0x280E520", Offset = "0x280CF20", VA = "0x18280E520")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000043 token=0x6000043 RVA=0x280E520");
    }

    [Token(Token = "0x6000044")]
    [Address(RVA = "0x280E620", Offset = "0x280D020", VA = "0x18280E620")]
    private void ExecuteContinuations()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000044 token=0x6000044 RVA=0x280E620");
    }

    [Token(Token = "0x6000045")]
    [Address(RVA = "0x280E920", Offset = "0x280D320", VA = "0x18280E920")]
    private void ManualUpdate(IConditionExecutor executeCondition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=0x280E920");
    }

    [Token(Token = "0x6000046")]
    [Address(RVA = "0x280EA70", Offset = "0x280D470", VA = "0x18280EA70")]
    private void ProcessContinuations(
        ref List<JobContinuation> continuations,
        ref List<JobContinuation> continuationsDoubleBuffer,
        List<JobContinuation> delayedContinuations,
        IConditionExecutor executeCondition
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000046 token=0x6000046 RVA=0x280EA70");
    }

    [Token(Token = "0x6000047")]
    [Address(RVA = "0x280EFA0", Offset = "0x280D9A0", VA = "0x18280EFA0")]
    public static bool ForceExecuteContinuations(JobYield jobYield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000047 token=0x6000047 RVA=0x280EFA0");
    }

    [Token(Token = "0x6000048")]
    [Address(RVA = "0x280F200", Offset = "0x280DC00", VA = "0x18280F200")]
    private static void ForceProcessContinuations(List<JobContinuation> continuations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000048 token=0x6000048 RVA=0x280F200");
    }

    [Token(Token = "0x6000049")]
    [Address(RVA = "0x280F400", Offset = "0x280DE00", VA = "0x18280F400")]
    internal static void AddContinuation(Action action, JobYield jobYield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000049 token=0x6000049 RVA=0x280F400");
    }

    [Token(Token = "0x600004A")]
    [Address(RVA = "0x280F4E0", Offset = "0x280DEE0", VA = "0x18280F4E0")]
    public static IJobAwaitable Yield([Optional] [DefaultParameterValue(1)] EJobPriority priority, [Optional] JobYield jobYield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004A token=0x600004A RVA=0x280F4E0");
    }

    [Token(Token = "0x600004B")]
    [Address(RVA = "0x280F6A0", Offset = "0x280E0A0", VA = "0x18280F6A0")]
    public static string GetPerformanceReport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004B token=0x600004B RVA=0x280F6A0");
    }

    [Token(Token = "0x600004C")]
    [Address(RVA = "0x280F7A0", Offset = "0x280E1A0", VA = "0x18280F7A0")]
    public JobScheduler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004C token=0x600004C RVA=0x280F7A0");
    }

    [Token(Token = "0x600004D")]
    [Address(RVA = "0x280F960", Offset = "0x280E360", VA = "0x18280F960")]
    static JobScheduler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004D token=0x600004D RVA=0x280F960");
    }

    [Token(Token = "0x600004E")]
    [Address(RVA = "0x2810350", Offset = "0x280ED50", VA = "0x182810350")]
    [CompilerGenerated]
    private bool _003CInit_003Eb__51_0(JobContinuation continuation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004E token=0x600004E RVA=0x2810350");
    }
}
