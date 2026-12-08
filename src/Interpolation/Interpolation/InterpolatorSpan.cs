// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Interpolation;

[Token(Token = "0x2000012")]
public readonly struct InterpolatorSpan<TValue, TInterpolator, TValueShortData>
    where TInterpolator : AbstractInterpolator<TValue, TInterpolator, TValueShortData>
{
    [Token(Token = "0x4000012")]
    [FieldOffset(Offset = "0x0")]
    public static readonly InterpolatorSpan<TValue, TInterpolator, TValueShortData> NOT_INITIALIZED_SPAN;

    [Token(Token = "0x4000013")]
    [FieldOffset(Offset = "0x0")]
    public readonly SpanBound Start;

    [Token(Token = "0x4000014")]
    [FieldOffset(Offset = "0x0")]
    public readonly SpanBound End;

    [Token(Token = "0x4000015")]
    [FieldOffset(Offset = "0x0")]
    private readonly AbstractInterpolator<TValue, TInterpolator, TValueShortData> _interpolator;

    [Token(Token = "0x6000045")]
    public InterpolatorSpan(SpanBound start, SpanBound end, AbstractInterpolator<TValue, TInterpolator, TValueShortData> interpolator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=unavailable");
    }

    [Token(Token = "0x6000046")]
    public int GetValuesCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000046 token=0x6000046 RVA=unavailable");
    }

    [Token(Token = "0x6000047")]
    public float GetDeltaTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000047 token=0x6000047 RVA=unavailable");
    }

    [Token(Token = "0x6000048")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000048 token=0x6000048 RVA=unavailable");
    }

    [Token(Token = "0x6000049")]
    public bool Equals(InterpolatorSpan<TValue, TInterpolator, TValueShortData> other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000049 token=0x6000049 RVA=unavailable");
    }

    [Token(Token = "0x600004A")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004A token=0x600004A RVA=unavailable");
    }

    [Token(Token = "0x600004B")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004B token=0x600004B RVA=unavailable");
    }

    [Token(Token = "0x600004C")]
    public float GetTimeStamp(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004C token=0x600004C RVA=unavailable");
    }

    [Token(Token = "0x600004D")]
    public TValueShortData GetValuesShortData(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004D token=0x600004D RVA=unavailable");
    }

    [Token(Token = "0x600004E")]
    public InterpolatorSpan<TValue, TInterpolator, TValueShortData> GetSubSpan(in SpanBound start, in SpanBound end)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004E token=0x600004E RVA=unavailable");
    }

    [Token(Token = "0x600004F")]
    public int Interpolate(DynamicArray<InterpolateFrame<TValue>> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004F token=0x600004F RVA=unavailable");
    }

    [Token(Token = "0x6000050")]
    public TValue InterpolateThroughRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000050 token=0x6000050 RVA=unavailable");
    }

    [Token(Token = "0x6000051")]
    public InterpolatorSpan<TValue, TInterpolator, TValueShortData> GetSubSpanFromHeadUntil(in SpanBound headBound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000051 token=0x6000051 RVA=unavailable");
    }

    [Token(Token = "0x6000052")]
    static InterpolatorSpan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000052 token=0x6000052 RVA=unavailable");
    }
}
