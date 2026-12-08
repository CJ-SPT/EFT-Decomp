// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Interpolation;

[Token(Token = "0x2000011")]
public static class InterpolatorConstants
{
    [Token(Token = "0x400000E")]
    public const int NOT_VALID_INT = -2147483648;

    [Token(Token = "0x400000F")]
    public const float NOT_VALID_FLOAT = 0f / 0f;

    [Token(Token = "0x4000010")]
    [FieldOffset(Offset = "0x0")]
    public static readonly TimeBound NOT_VALID_TIME_BOUND;

    [Token(Token = "0x4000011")]
    [FieldOffset(Offset = "0x8")]
    public static readonly SpanBound NOT_VALID_BOUND;

    [Token(Token = "0x6000041")]
    [Address(RVA = "0x4428860", Offset = "0x4427260", VA = "0x184428860")]
    public static bool IsValid(this TimeBound timeBound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000041 token=0x6000041 RVA=0x4428860");
    }

    [Token(Token = "0x6000042")]
    [Address(RVA = "0x4428900", Offset = "0x4427300", VA = "0x184428900")]
    public static bool IsValid(this SpanBound spanBound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000042 token=0x6000042 RVA=0x4428900");
    }

    [Token(Token = "0x6000043")]
    public static bool IsValid<TValue, TInterpolator, TValueShortData>(
        this InterpolatorSpan<TValue, TInterpolator, TValueShortData> interpolatorSpan
    )
        where TInterpolator : AbstractInterpolator<TValue, TInterpolator, TValueShortData>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000043 token=0x6000043 RVA=unavailable");
    }

    [Token(Token = "0x6000044")]
    [Address(RVA = "0x44289D0", Offset = "0x44273D0", VA = "0x1844289D0")]
    static InterpolatorConstants()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000044 token=0x6000044 RVA=0x44289D0");
    }
}
