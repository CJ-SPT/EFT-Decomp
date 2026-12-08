// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Token(Token = "0x200117C")]
public struct FilterBandRequest
{
    [Token(Token = "0x4006B42")]
    [FieldOffset(Offset = "0x0")]
    public ERequestBand bands;

    [Token(Token = "0x4006B43")]
    [FieldOffset(Offset = "0x4")]
    public float lowPassFreq;

    [Token(Token = "0x4006B44")]
    [FieldOffset(Offset = "0x8")]
    public float lowPassQ;

    [Token(Token = "0x4006B45")]
    [FieldOffset(Offset = "0xC")]
    public float highPassFreq;

    [Token(Token = "0x4006B46")]
    [FieldOffset(Offset = "0x10")]
    public float highPassQ;

    [Token(Token = "0x4006B47")]
    [FieldOffset(Offset = "0x14")]
    public ERequestSource source;
}
