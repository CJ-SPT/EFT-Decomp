// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Mirror;

namespace EFT.Network;

[Token(Token = "0x2002D13")]
public static class SnapshotInterpolator
{
    [Token(Token = "0x2002D14")]
    public struct SnapshotInterpolatorOptions
    {
        [Token(Token = "0x400F382")]
        [FieldOffset(Offset = "0x0")]
        public float DynamicAdjustmentTolerance;

        [Token(Token = "0x400F383")]
        [FieldOffset(Offset = "0x4")]
        public int DeliveryTimeEmaDuration;

        [Token(Token = "0x400F384")]
        [FieldOffset(Offset = "0x8")]
        public float CatchupNegativeThreshold;

        [Token(Token = "0x400F385")]
        [FieldOffset(Offset = "0xC")]
        public float CatchupPositiveThreshold;

        [Token(Token = "0x400F386")]
        [FieldOffset(Offset = "0x10")]
        public double CatchupSpeed;

        [Token(Token = "0x400F387")]
        [FieldOffset(Offset = "0x18")]
        public double SlowdownSpeed;
    }

    [Token(Token = "0x400F380")]
    [FieldOffset(Offset = "0x0")]
    public static SnapshotInterpolatorOptions DefaultOptions;

    [Token(Token = "0x400F381")]
    [FieldOffset(Offset = "0x20")]
    public static readonly int DefaultRemoteFramerate;

    [Token(Token = "0x60116E5")]
    [Address(RVA = "0x1047310", Offset = "0x1045D10", VA = "0x181047310")]
    static SnapshotInterpolator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116E5 token=0x60116E5 RVA=0x1047310");
    }
}

[Token(Token = "0x2002D15")]
public class SnapshotInterpolator<T>
    where T : Snapshot
{
    [Token(Token = "0x400F388")]
    [FieldOffset(Offset = "0x0")]
    private SnapshotInterpolator.SnapshotInterpolatorOptions _options;

    [Token(Token = "0x400F389")]
    [FieldOffset(Offset = "0x0")]
    private int _remoteFramerate;

    [Token(Token = "0x400F38A")]
    [FieldOffset(Offset = "0x0")]
    private float _remoteDeltaTime;

    [Token(Token = "0x400F38B")]
    [FieldOffset(Offset = "0x0")]
    private readonly int _driftEmaDuration;

    [Token(Token = "0x400F38C")]
    [FieldOffset(Offset = "0x0")]
    private ExponentialMovingAverage _deliveryTimeEma;

    [Token(Token = "0x400F38D")]
    [FieldOffset(Offset = "0x0")]
    private ExponentialMovingAverage _driftEma;

    [Token(Token = "0x400F38E")]
    [FieldOffset(Offset = "0x0")]
    private double _localTimeline;

    [Token(Token = "0x400F38F")]
    [FieldOffset(Offset = "0x0")]
    private double _localTimescale;

    [Token(Token = "0x400F390")]
    [FieldOffset(Offset = "0x0")]
    private double _bufferTimeMultiplier;

    [Token(Token = "0x400F391")]
    [FieldOffset(Offset = "0x0")]
    public SortedList<double, T> snapshots;

    [Token(Token = "0x17002ADD")]
    public double BufferTime
    {
        [Token(Token = "0x60116E6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116E6 token=0x60116E6 RVA=unavailable"); }
    }

    [Token(Token = "0x17002ADE")]
    public double BufferMax
    {
        [Token(Token = "0x60116E7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116E7 token=0x60116E7 RVA=unavailable"); }
    }

    [Token(Token = "0x17002ADF")]
    public double BufferTimeMultiplier
    {
        [Token(Token = "0x60116E8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116E8 token=0x60116E8 RVA=unavailable"); }
    }

    [Token(Token = "0x17002AE0")]
    public double LocalTimeline
    {
        [Token(Token = "0x60116EB")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116EB token=0x60116EB RVA=unavailable"); }
    }

    [Token(Token = "0x60116E9")]
    public SnapshotInterpolator(int remoteFramerate, SnapshotInterpolator.SnapshotInterpolatorOptions options)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116E9 token=0x60116E9 RVA=unavailable");
    }

    [Token(Token = "0x60116EA")]
    public void SetRemoteFramerate(int framerate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116EA token=0x60116EA RVA=unavailable");
    }

    [Token(Token = "0x60116EC")]
    public void SetTimescale(double timescale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116EC token=0x60116EC RVA=unavailable");
    }

    [Token(Token = "0x60116ED")]
    public void SkipInitialBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116ED token=0x60116ED RVA=unavailable");
    }

    [Token(Token = "0x60116EE")]
    public void Add(T message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116EE token=0x60116EE RVA=unavailable");
    }

    [Token(Token = "0x60116EF")]
    public void AdvanceTime(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116EF token=0x60116EF RVA=unavailable");
    }

    [Token(Token = "0x60116F0")]
    public T Interpolate(float deltaTime, Func<T, T, float, T> interpolateFunc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116F0 token=0x60116F0 RVA=unavailable");
    }

    [Token(Token = "0x60116F1")]
    public bool TryInterpolate(float deltaTime, Func<T, T, float, T> interpolateFunc, out T snapshot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116F1 token=0x60116F1 RVA=unavailable");
    }

    [Token(Token = "0x60116F2")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116F2 token=0x60116F2 RVA=unavailable");
    }
}
