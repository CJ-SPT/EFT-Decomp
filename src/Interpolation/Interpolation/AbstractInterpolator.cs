// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Interpolation;

[Token(Token = "0x2000004")]
public abstract class AbstractInterpolator<TValue, TInterpolator, TValueShortData> : IDisposable
    where TInterpolator : AbstractInterpolator<TValue, TInterpolator, TValueShortData>
{
    [Token(Token = "0x17000001")]
    public bool IsEmpty
    {
        [Token(Token = "0x6000013")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=unavailable"); }
    }

    [Token(Token = "0x6000003")]
    public abstract void Clear();

    [Token(Token = "0x6000004")]
    public void Add(float time, TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=unavailable");
    }

    [Token(Token = "0x6000005")]
    protected abstract void InternalAdd(float time, in TValue value1);

    [Token(Token = "0x6000006")]
    public abstract TimeStampedValue<TValue> GetTimeStampedValue(int index);

    [Token(Token = "0x6000007")]
    public abstract float GetTimeStamp(int index);

    [Token(Token = "0x6000008")]
    public abstract int Interpolate(SpanBound start, SpanBound end, DynamicArray<InterpolateFrame<TValue>> result);

    [Token(Token = "0x6000009")]
    public abstract TValue InterpolateThroughRange(in SpanBound start, in SpanBound end);

    [Token(Token = "0x600000A")]
    public abstract int GetValuesCount();

    [Token(Token = "0x600000B")]
    public abstract float GetLeftTime(float currentTime);

    [Token(Token = "0x600000C")]
    public abstract TValueShortData GetValueShortData(int index);

    [Token(Token = "0x600000D")]
    public abstract void RemoveValues(int count);

    [Token(Token = "0x600000E")]
    public void RemoveDataUntil(in TimeBound startRangeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=unavailable");
    }

    [Token(Token = "0x600000F")]
    public bool GetInterpolatorSpan(
        in TimeBound start,
        in TimeBound end,
        out InterpolatorSpan<TValue, TInterpolator, TValueShortData> interpolatorSpan
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=unavailable");
    }

    [Token(Token = "0x6000010")]
    private bool TryFindContainingRange(in TimeBound start, in TimeBound end, out SpanBound resultStartBound, out SpanBound resultEndBound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=unavailable");
    }

    [Token(Token = "0x6000011")]
    private void FindContainingRange(
        int index,
        int increment,
        TimeBound rightSideValue,
        TimeBound leftSideValue,
        ref SpanBound resultStartIndex,
        ref SpanBound resultEndIndex,
        bool incrementIndexInCaseOfLess
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=unavailable");
    }

    [Token(Token = "0x6000012")]
    public abstract void Dispose();

    [Token(Token = "0x6000014")]
    protected AbstractInterpolator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=unavailable");
    }
}
