// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001182")]
public static class FilterBandRequestExtensions
{
    [Token(Token = "0x60073B2")]
    [Address(RVA = "0x21FEA90", Offset = "0x21FD490", VA = "0x1821FEA90")]
    public static FilterBandRequest CreateLowPass(float freq, float q, ERequestSource source = ERequestSource.Occluder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073B2 token=0x60073B2 RVA=0x21FEA90");
    }

    [Token(Token = "0x60073B3")]
    [Address(RVA = "0x21FEAF0", Offset = "0x21FD4F0", VA = "0x1821FEAF0")]
    public static FilterBandRequest CreateHighPass(float freq, float q, ERequestSource source = ERequestSource.Occluder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073B3 token=0x60073B3 RVA=0x21FEAF0");
    }

    [Token(Token = "0x60073B4")]
    [Address(RVA = "0x21FEB50", Offset = "0x21FD550", VA = "0x1821FEB50")]
    public static FilterBandRequest CreateBoth(
        float lpFreq,
        float hpFreq,
        float lpQ,
        float hpQ,
        ERequestSource source = ERequestSource.Spatializer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073B4 token=0x60073B4 RVA=0x21FEB50");
    }
}
