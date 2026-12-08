// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20000FB")]
public sealed class ReleaseProfilerSpikeAnalyser : IDisposable
{
    [Token(Token = "0x20000FC")]
    public struct SpikeSample
    {
        [Token(Token = "0x4000654")]
        [FieldOffset(Offset = "0x0")]
        public double Time;

        [Token(Token = "0x4000655")]
        [FieldOffset(Offset = "0x8")]
        public List<SimpleProfiler.SampleReport> Samples;
    }

    [Token(Token = "0x4000650")]
    [FieldOffset(Offset = "0x10")]
    private readonly double _triggerValue;

    [Token(Token = "0x4000651")]
    [FieldOffset(Offset = "0x18")]
    private readonly int _maxRecords;

    [Token(Token = "0x4000652")]
    [FieldOffset(Offset = "0x20")]
    private readonly Stopwatch _stopwatch;

    [Token(Token = "0x4000653")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly List<SpikeSample> SpikeSamples__BackingField;

    [Token(Token = "0x170001DD")]
    public List<SpikeSample> SpikeSamples
    {
        [Token(Token = "0x6000660")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000660 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SpikeSamples__BackingField;
        }
    }

    [Token(Token = "0x6000661")]
    [Address(RVA = "0x1708BB0", Offset = "0x17075B0", VA = "0x181708BB0")]
    public ReleaseProfilerSpikeAnalyser(double triggerValue, int maxRecords = 2147483647)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000661 token=0x6000661 RVA=0x1708BB0");
    }

    [Token(Token = "0x6000662")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000662 token=0x6000662 RVA=0x6C2000");
    }
}
