// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Interpolation;

[Token(Token = "0x200000C")]
public sealed class LinearInterpolationStrategy<TValue> : IInterpolationStrategy<TValue>
{
    [Token(Token = "0x200000D")]
    public delegate TValue LinearInterpolationDelegate(in TValue startValue, in TValue endValue, float relativeTime);

    [Token(Token = "0x400000B")]
    [FieldOffset(Offset = "0x0")]
    private readonly LinearInterpolationDelegate _linearInterpolationFunction;

    [Token(Token = "0x6000027")]
    public LinearInterpolationStrategy(LinearInterpolationDelegate linearInterpolationFunction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=unavailable");
    }

    [Token(Token = "0x6000028")]
    public TValue Interpolate(
        in TimeBound startTimeInfo,
        in TimeBound endTimeInfo,
        in TValue startValue,
        in TValue endValue,
        float relativeTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=unavailable");
    }

    [Token(Token = "0x6000029")]
    private TValue Interpolation_002EIInterpolationStrategy_003CTValue_003E_002EInterpolate(
        in TimeBound startTimeInfo,
        in TimeBound endTimeInfo,
        in TValue startValue,
        in TValue endValue,
        float relativeTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=unavailable");
    }
}
