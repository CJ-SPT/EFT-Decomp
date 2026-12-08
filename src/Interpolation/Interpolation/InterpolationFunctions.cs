// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Interpolation;

[Token(Token = "0x2000008")]
public static class InterpolationFunctions
{
    [Token(Token = "0x2000009")]
    public enum ERangeType
    {
        [Token(Token = "0x4000007")]
        Start,

        [Token(Token = "0x4000008")]
        End,

        [Token(Token = "0x4000009")]
        Between,
    }

    [Token(Token = "0x600001C")]
    public static TValue DiscreteInterpolationFunction<TValue>(
        in TimeBound startTimeInfo,
        in TimeBound endTimeInfo,
        in TValue startValue,
        in TValue endValue,
        float relativeTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=unavailable");
    }

    [Token(Token = "0x600001D")]
    [Address(RVA = "0x44286D0", Offset = "0x44270D0", VA = "0x1844286D0")]
    public static ERangeType GetDiscreteBounds(in TimeBound startTimeInfo, in TimeBound endTimeInfo, float relativeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x44286D0");
    }

    [Token(Token = "0x600001E")]
    public static TValue ImpulseInterpolationFunction<TValue>(
        in TimeBound startTimeInfo,
        in TimeBound endTimeInfo,
        in TValue startValue,
        in TValue endValue,
        float relativeTime,
        TValue valueBetweenIndexes
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=unavailable");
    }

    [Token(Token = "0x600001F")]
    [Address(RVA = "0x4428750", Offset = "0x4427150", VA = "0x184428750")]
    public static ERangeType GetImpulseBounds(in TimeBound startTimeInfo, in TimeBound endTimeInfo, float relativeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x4428750");
    }
}
