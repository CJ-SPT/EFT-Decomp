// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace UnityDiagnostics;

[Token(Token = "0x2001411")]
public static class DiagnosticsManager
{
    [Token(Token = "0x2001412")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x4007A3C")]
        [FieldOffset(Offset = "0x10")]
        public string groupName;

        [Token(Token = "0x600827B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600827B token=0x600827B RVA=0x6C2000");
        }

        [Token(Token = "0x600827C")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CGetTimeMeasurer_003Eb__0(TimeMeasurer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600827C token=0x600827C RVA=0x966AF0");
        }
    }

    [Token(Token = "0x2001413")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass9_0
    {
        [Token(Token = "0x4007A3D")]
        [FieldOffset(Offset = "0x10")]
        public string groupName;

        [Token(Token = "0x600827D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass9_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600827D token=0x600827D RVA=0x6C2000");
        }

        [Token(Token = "0x600827E")]
        [Address(RVA = "0x966AF0", Offset = "0x9654F0", VA = "0x180966AF0")]
        internal bool _003CGetIncrementalMeasurer_003Eb__0(IncrementalMeasurer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600827E token=0x600827E RVA=0x966AF0");
        }
    }

    [Token(Token = "0x4007A37")]
    [FieldOffset(Offset = "0x0")]
    public static readonly List<TimeMeasurer> TIME_MEASURERS;

    [Token(Token = "0x4007A38")]
    [FieldOffset(Offset = "0x8")]
    public static readonly List<IncrementalMeasurer> COUNTERS;

    [Token(Token = "0x4007A39")]
    [FieldOffset(Offset = "0x10")]
    public static readonly List<ValueDiffStatisticsMeasurer> VALUE_CHANGES;

    [Token(Token = "0x4007A3A")]
    [FieldOffset(Offset = "0x18")]
    public static readonly List<AvgMeasurer> AVGS;

    [Token(Token = "0x4007A3B")]
    [FieldOffset(Offset = "0x20")]
    public static readonly List<MaxMeasurer> MAXS;

    [Token(Token = "0x6008273")]
    [Address(RVA = "0x2350740", Offset = "0x234F140", VA = "0x182350740")]
    public static TimeMeasurer CreateMeasureTimer(string groupName, int valuesForAverageCalculation = 60)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008273 token=0x6008273 RVA=0x2350740");
    }

    [Token(Token = "0x6008274")]
    [Address(RVA = "0x23509A0", Offset = "0x234F3A0", VA = "0x1823509A0")]
    public static ValueDiffStatisticsMeasurer CreateValueChangeMeasurer(string groupName, int valuesForAverageCalculation = 60)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008274 token=0x6008274 RVA=0x23509A0");
    }

    [Token(Token = "0x6008275")]
    [Address(RVA = "0x2350B80", Offset = "0x234F580", VA = "0x182350B80")]
    public static IncrementalMeasurer CreateDiagnosticsCounter(string groupName, int valuesForAverageCalculation = 60)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008275 token=0x6008275 RVA=0x2350B80");
    }

    [Token(Token = "0x6008276")]
    [Address(RVA = "0x2350D60", Offset = "0x234F760", VA = "0x182350D60")]
    public static TimeMeasurer GetTimeMeasurer(string groupName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008276 token=0x6008276 RVA=0x2350D60");
    }

    [Token(Token = "0x6008277")]
    [Address(RVA = "0x2350EC0", Offset = "0x234F8C0", VA = "0x182350EC0")]
    public static IncrementalMeasurer GetIncrementalMeasurer(string groupName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008277 token=0x6008277 RVA=0x2350EC0");
    }

    [Token(Token = "0x6008278")]
    [Address(RVA = "0x2351020", Offset = "0x234FA20", VA = "0x182351020")]
    public static AvgMeasurer CreateAvgMeasurer(string groupName, int valuesForAverageCalculation = 60)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008278 token=0x6008278 RVA=0x2351020");
    }

    [Token(Token = "0x6008279")]
    [Address(RVA = "0x2351200", Offset = "0x234FC00", VA = "0x182351200")]
    public static MaxMeasurer CreateMaxMeasurer(string groupName, int valuesForAverageCalculation = 60)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008279 token=0x6008279 RVA=0x2351200");
    }

    [Token(Token = "0x600827A")]
    [Address(RVA = "0x23513F0", Offset = "0x234FDF0", VA = "0x1823513F0")]
    static DiagnosticsManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600827A token=0x600827A RVA=0x23513F0");
    }
}
