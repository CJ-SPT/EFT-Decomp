// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Interpolation;

[Token(Token = "0x200000B")]
public sealed class ImpulseInterpolationStrategy<TValue> : IInterpolationStrategy<TValue>
{
    [Token(Token = "0x400000A")]
    [FieldOffset(Offset = "0x0")]
    private readonly TValue _valueBetweenImpulses;

    [Token(Token = "0x17000004")]
    public TValue ValueBetweenImpulses
    {
        [Token(Token = "0x6000023")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=unavailable"); }
    }

    [Token(Token = "0x6000024")]
    public ImpulseInterpolationStrategy(TValue valueBetweenImpulses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=unavailable");
    }

    [Token(Token = "0x6000025")]
    public TValue Interpolate(
        in TimeBound startTimeInfo,
        in TimeBound endTimeInfo,
        in TValue startValue,
        in TValue endValue,
        float relativeTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=unavailable");
    }

    [Token(Token = "0x6000026")]
    private TValue Interpolation_002EIInterpolationStrategy_003CTValue_003E_002EInterpolate(
        in TimeBound startTimeInfo,
        in TimeBound endTimeInfo,
        in TValue startValue,
        in TValue endValue,
        float relativeTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=unavailable");
    }
}
