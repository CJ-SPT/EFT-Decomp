// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace ImageEffects.ColorCorrectionLutStructure;

[Token(Token = "0x2000008")]
public struct ColorCorrectionLutSettings : IEquatable<ColorCorrectionLutSettings>
{
    [Token(Token = "0x400000F")]
    public const float GammaExponentMin = 0f;

    [Token(Token = "0x4000010")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x4000011")]
    [FieldOffset(Offset = "0x4")]
    public float GammaExponent;

    [Token(Token = "0x4000012")]
    [FieldOffset(Offset = "0x8")]
    public float LutAmount;

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x49EE5B0", Offset = "0x49ECFB0", VA = "0x1849EE5B0", Slot = "4")]
    public bool Equals(ColorCorrectionLutSettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x49EE5B0");
    }

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x49EE620", Offset = "0x49ED020", VA = "0x1849EE620")]
    public static void Normalize(ref ColorCorrectionLutSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x49EE620");
    }
}
