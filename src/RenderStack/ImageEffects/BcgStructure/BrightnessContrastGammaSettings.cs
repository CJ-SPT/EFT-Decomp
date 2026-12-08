// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace ImageEffects.BcgStructure;

[Token(Token = "0x2000010")]
public struct BrightnessContrastGammaSettings : IEquatable<BrightnessContrastGammaSettings>
{
    [Token(Token = "0x4000033")]
    public const float MinBrightness = -100f;

    [Token(Token = "0x4000034")]
    public const float MaxBrightness = 100f;

    [Token(Token = "0x4000035")]
    public const float MinContrast = -100f;

    [Token(Token = "0x4000036")]
    public const float MaxContrast = 100f;

    [Token(Token = "0x4000037")]
    public const float MinGamma = 0.1f;

    [Token(Token = "0x4000038")]
    public const float MaxGamma = 9.9f;

    [Token(Token = "0x4000039")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x400003A")]
    [FieldOffset(Offset = "0x4")]
    public float Brightness;

    [Token(Token = "0x400003B")]
    [FieldOffset(Offset = "0x8")]
    public float Contrast;

    [Token(Token = "0x400003C")]
    [FieldOffset(Offset = "0xC")]
    public float Gamma;

    [Token(Token = "0x6000039")]
    [Address(RVA = "0x49F0740", Offset = "0x49EF140", VA = "0x1849F0740", Slot = "4")]
    public bool Equals(BrightnessContrastGammaSettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=0x49F0740");
    }

    [Token(Token = "0x600003A")]
    [Address(RVA = "0x49F07E0", Offset = "0x49EF1E0", VA = "0x1849F07E0")]
    public static void Normalize(ref BrightnessContrastGammaSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=0x49F07E0");
    }
}
