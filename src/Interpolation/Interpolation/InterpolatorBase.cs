// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Interpolation;

[Token(Token = "0x200000F")]
public abstract class InterpolatorBase<TValue, TValueShortData>
    : AbstractInterpolator<TValue, InterpolatorBase<TValue, TValueShortData>, TValueShortData>
{
    [Token(Token = "0x400000C")]
    [FieldOffset(Offset = "0x0")]
    private readonly IInterpolationStrategy<TValue> _interpolationStrategy;

    [Token(Token = "0x400000D")]
    [FieldOffset(Offset = "0x0")]
    private readonly LoopedQueue<TimeStampedValue<TValue>> _values;

    [Token(Token = "0x6000031")]
    protected InterpolatorBase(IInterpolationStrategy<TValue> interpolationStrategy, int queueSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=unavailable");
    }

    [Token(Token = "0x6000032")]
    public override int GetValuesCount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=unavailable");
    }

    [Token(Token = "0x6000033")]
    public int GetReservedSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=unavailable");
    }

    [Token(Token = "0x6000034")]
    public override float GetLeftTime(float currentTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=unavailable");
    }

    [Token(Token = "0x6000035")]
    public TimeStampedValue<TValue> PeekLastValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=unavailable");
    }

    [Token(Token = "0x6000036")]
    public void OverrideValue(int index, TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=unavailable");
    }

    [Token(Token = "0x6000037")]
    public override void RemoveValues(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=unavailable");
    }

    [Token(Token = "0x6000038")]
    public override int Interpolate(SpanBound start, SpanBound end, DynamicArray<InterpolateFrame<TValue>> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=unavailable");
    }

    [Token(Token = "0x6000039")]
    public override TValue InterpolateThroughRange(in SpanBound start, in SpanBound end)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=unavailable");
    }

    [Token(Token = "0x600003A")]
    protected override void InternalAdd(float time, in TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=unavailable");
    }

    [Token(Token = "0x600003B")]
    public override void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=unavailable");
    }

    [Token(Token = "0x600003C")]
    public override TimeStampedValue<TValue> GetTimeStampedValue(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=unavailable");
    }

    [Token(Token = "0x600003D")]
    public override float GetTimeStamp(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=unavailable");
    }

    [Token(Token = "0x600003E")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=unavailable");
    }
}
