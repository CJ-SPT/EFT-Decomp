// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Audio.Weapons;

[Token(Token = "0x20010E1")]
public abstract class BaseAudioScheduler : IAudioScheduleService
{
    [Token(Token = "0x20010E2")]
    public sealed class AudioScheduleOptions
    {
        [Token(Token = "0x40067D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public double baseMinOffsetSec;

        [Token(Token = "0x40067D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public double estimateWeight;

        [Token(Token = "0x40067D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public double nowWeight;

        [Token(Token = "0x6006F54")]
        [Address(RVA = "0x21B2F40", Offset = "0x21B1940", VA = "0x1821B2F40")]
        public AudioScheduleOptions()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F54 token=0x6006F54 RVA=0x21B2F40");
        }
    }

    [Token(Token = "0x20010E3")]
    protected sealed class SyncState
    {
        [Token(Token = "0x40067D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public double lastServerWorldTime;

        [Token(Token = "0x40067DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public double lastAlignedDsp;

        [Token(Token = "0x40067DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool hasValue;

        [Token(Token = "0x6006F55")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SyncState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F55 token=0x6006F55 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20010E4")]
    protected struct SchedulingContext
    {
        [Token(Token = "0x40067DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public double dspNow;

        [Token(Token = "0x40067DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public double alignedDspNow;

        [Token(Token = "0x40067DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public double alignmentOffsetDsp;

        [Token(Token = "0x40067DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public double adjustedAligned;

        [Token(Token = "0x40067E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public double minFutureAligned;

        [Token(Token = "0x40067E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public double minFutureDsp;

        [Token(Token = "0x40067E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public double previousIdeal;
    }

    [Token(Token = "0x40067CE")]
    protected const double MAX_VALID_TIME_DELTA = 10.0;

    [Token(Token = "0x40067CF")]
    protected const double MAX_VALID_SCHEDULED_DIFF = 60.0;

    [Token(Token = "0x40067D0")]
    protected const double MIN_VALID_BEAT_DURATION = 0.001;

    [Token(Token = "0x40067D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    protected readonly SyncState _sync;

    [Token(Token = "0x40067D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected readonly AudioScheduleOptions _options;

    [Token(Token = "0x40067D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    protected IServerTimeProvider _serverTimeProvider;

    [Token(Token = "0x40067D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly double BufferLatency__BackingField;

    [Token(Token = "0x40067D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly double DspBlockSec__BackingField;

    [Token(Token = "0x170010EE")]
    public double BufferLatency
    {
        [Token(Token = "0x6006F49")]
        [Address(RVA = "0x1064C60", Offset = "0x1063660", VA = "0x181064C60", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006F49 nativeRVA=0x1064C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BufferLatency__BackingField;
        }
    }

    [Token(Token = "0x170010EF")]
    public double DspBlockSec
    {
        [Token(Token = "0x6006F4A")]
        [Address(RVA = "0x829800", Offset = "0x828200", VA = "0x180829800")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006F4A nativeRVA=0x829800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DspBlockSec__BackingField;
        }
    }

    [Token(Token = "0x170010F0")]
    public double MinScheduleOffsetSec
    {
        [Token(Token = "0x6006F4B")]
        [Address(RVA = "0x21B2710", Offset = "0x21B1110", VA = "0x1821B2710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F4B token=0x6006F4B RVA=0x21B2710"); }
    }

    [Token(Token = "0x6006F45")]
    [Address(RVA = "0x21B2300", Offset = "0x21B0D00", VA = "0x1821B2300")]
    private static IServerTimeProvider CreateDefaultServerTimeProvider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F45 token=0x6006F45 RVA=0x21B2300");
    }

    [Token(Token = "0x6006F46")]
    [Address(RVA = "0x21B2340", Offset = "0x21B0D40", VA = "0x1821B2340")]
    protected static bool IsValidTime(double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F46 token=0x6006F46 RVA=0x21B2340");
    }

    [Token(Token = "0x6006F47")]
    [Address(RVA = "0x21B2380", Offset = "0x21B0D80", VA = "0x1821B2380")]
    protected static bool IsValidBeatDuration(double beatDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F47 token=0x6006F47 RVA=0x21B2380");
    }

    [Token(Token = "0x6006F48")]
    [Address(RVA = "0x21B23C0", Offset = "0x21B0DC0", VA = "0x1821B23C0")]
    protected BaseAudioScheduler([Optional] AudioScheduleOptions options)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F48 token=0x6006F48 RVA=0x21B23C0");
    }

    [Token(Token = "0x6006F4C")]
    [Address(RVA = "0x21B27B0", Offset = "0x21B11B0", VA = "0x1821B27B0", Slot = "7")]
    public void RegisterServerTimeProvider(IServerTimeProvider provider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F4C token=0x6006F4C RVA=0x21B27B0");
    }

    [Token(Token = "0x6006F4D")]
    [Address(RVA = "0x21B2860", Offset = "0x21B1260", VA = "0x1821B2860", Slot = "8")]
    public void UnregisterServerTimeProvider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F4D token=0x6006F4D RVA=0x21B2860");
    }

    [Token(Token = "0x6006F4E")]
    [Address(RVA = "0x21B2930", Offset = "0x21B1330", VA = "0x1821B2930", Slot = "9")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F4E token=0x6006F4E RVA=0x21B2930");
    }

    [Token(Token = "0x6006F4F")]
    [Address(RVA = "0x21B29B0", Offset = "0x21B13B0", VA = "0x1821B29B0", Slot = "6")]
    public bool TryGetAlignedDspNow(out double alignedDspNow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F4F token=0x6006F4F RVA=0x21B29B0");
    }

    [Token(Token = "0x6006F50")]
    [Address(RVA = "0x21B2B50", Offset = "0x21B1550", VA = "0x1821B2B50")]
    protected bool TryGetAlignedDspTime(out double alignedDspNow, out double alignmentOffsetDsp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F50 token=0x6006F50 RVA=0x21B2B50");
    }

    [Token(Token = "0x6006F51")]
    public abstract double GetScheduledTime(double timeToHear, double previousIdeal, double beatDuration);

    [Token(Token = "0x6006F52")]
    [Address(RVA = "0x21B2C50", Offset = "0x21B1650", VA = "0x1821B2C50")]
    protected SchedulingContext PrepareSchedulingContext(double timeToHear, double previousIdeal, double beatDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F52 token=0x6006F52 RVA=0x21B2C50");
    }

    [Token(Token = "0x6006F53")]
    [Address(RVA = "0x21B2E70", Offset = "0x21B1870", VA = "0x1821B2E70")]
    protected double SanitizeScheduledTime(double scheduledDsp, double dspNow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F53 token=0x6006F53 RVA=0x21B2E70");
    }
}
