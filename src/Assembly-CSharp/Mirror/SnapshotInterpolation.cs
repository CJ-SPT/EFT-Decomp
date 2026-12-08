// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Mirror;

[Token(Token = "0x20013B8")]
public static class SnapshotInterpolation
{
    [Token(Token = "0x6007FE1")]
    [Address(RVA = "0x2328B50", Offset = "0x2327550", VA = "0x182328B50")]
    public static double Timescale(
        double drift,
        double catchupSpeed,
        double slowdownSpeed,
        double catchupNegativeThreshold,
        double catchupPositiveThreshold
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FE1 token=0x6007FE1 RVA=0x2328B50");
    }

    [Token(Token = "0x6007FE2")]
    [Address(RVA = "0x2328B80", Offset = "0x2327580", VA = "0x182328B80")]
    public static double DynamicAdjustment(double sendInterval, double jitterStandardDeviation, double dynamicAdjustmentTolerance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FE2 token=0x6007FE2 RVA=0x2328B80");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007FE3")]
    public static bool InsertIfNotExists<T>(SortedList<double, T> buffer, T snapshot)
        where T : Snapshot
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FE3 token=0x6007FE3 RVA=unavailable");
    }

    [Token(Token = "0x6007FE4")]
    public static void InsertAndAdjust<T>(
        SortedList<double, T> buffer,
        T snapshot,
        ref double localTimeline,
        ref double localTimescale,
        float sendInterval,
        double bufferTime,
        double catchupSpeed,
        double slowdownSpeed,
        ref ExponentialMovingAverage driftEma,
        float catchupNegativeThreshold,
        float catchupPositiveThreshold,
        ref ExponentialMovingAverage deliveryTimeEma
    )
        where T : Snapshot
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FE4 token=0x6007FE4 RVA=unavailable");
    }

    [Token(Token = "0x6007FE5")]
    public static void Sample<T>(SortedList<double, T> buffer, double localTimeline, out int from, out int to, out double t)
        where T : Snapshot
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FE5 token=0x6007FE5 RVA=unavailable");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007FE6")]
    [Address(RVA = "0x2328BA0", Offset = "0x23275A0", VA = "0x182328BA0")]
    public static void StepTime(double deltaTime, ref double localTimeline, double localTimescale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FE6 token=0x6007FE6 RVA=0x2328BA0");
    }

    [Token(Token = "0x6007FE7")]
    public static void StepInterpolation<T>(
        SortedList<double, T> buffer,
        double localTimeline,
        out T fromSnapshot,
        out T toSnapshot,
        out double t
    )
        where T : Snapshot
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FE7 token=0x6007FE7 RVA=unavailable");
    }

    [Token(Token = "0x6007FE8")]
    public static void Step<T>(
        SortedList<double, T> buffer,
        double deltaTime,
        ref double localTimeline,
        double localTimescale,
        out T fromSnapshot,
        out T toSnapshot,
        out double t
    )
        where T : Snapshot
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FE8 token=0x6007FE8 RVA=unavailable");
    }
}
