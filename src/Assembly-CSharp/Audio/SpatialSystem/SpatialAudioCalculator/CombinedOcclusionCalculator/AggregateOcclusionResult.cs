// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.SpatialSystem.SpatialAudioCalculator.CombinedOcclusionCalculator;

[Token(Token = "0x20011D9")]
public struct AggregateOcclusionResult
{
    [Token(Token = "0x4006DBF")]
    [FieldOffset(Offset = "0x0")]
    public float reflectionScore;

    [Token(Token = "0x4006DC0")]
    [FieldOffset(Offset = "0x4")]
    public float diffractionScore;

    [Token(Token = "0x4006DC1")]
    [FieldOffset(Offset = "0x8")]
    public float transmissionScore;

    [Token(Token = "0x170011F3")]
    public static AggregateOcclusionResult Obstructed
    {
        [Token(Token = "0x60075B9")]
        [Address(RVA = "0x2222E20", Offset = "0x2221820", VA = "0x182222E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075B9 token=0x60075B9 RVA=0x2222E20"); }
    }

    [Token(Token = "0x170011F4")]
    public static AggregateOcclusionResult Clear
    {
        [Token(Token = "0x60075BA")]
        [Address(RVA = "0xDC46B0", Offset = "0xDC30B0", VA = "0x180DC46B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075BA token=0x60075BA RVA=0xDC46B0"); }
    }
}
