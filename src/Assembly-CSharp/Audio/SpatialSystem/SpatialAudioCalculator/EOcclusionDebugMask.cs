// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011B9")]
[Flags]
public enum EOcclusionDebugMask
{
    [Token(Token = "0x4006C79")]
    None = 0,

    [Token(Token = "0x4006C7A")]
    Reflection = 2,

    [Token(Token = "0x4006C7B")]
    Diffraction = 4,

    [Token(Token = "0x4006C7C")]
    Transmission = 8,

    [Token(Token = "0x4006C7D")]
    Propagation = 0x10,

    [Token(Token = "0x4006C7E")]
    All = Reflection | Diffraction | Transmission | Propagation,
}
