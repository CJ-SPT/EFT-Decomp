// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.ColorCorrectionStructure;

namespace ImageEffects.ColorCorrectionCurvesStructure;

[Token(Token = "0x200000C")]
public struct ColorCorrectionCurvesSettings : IEquatable<ColorCorrectionCurvesSettings>
{
    [Token(Token = "0x4000022")]
    public const float MaxSaturation = 2f;

    [Token(Token = "0x4000023")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x4000024")]
    [FieldOffset(Offset = "0x8")]
    public RgbCurves Curves;

    [Token(Token = "0x4000025")]
    [FieldOffset(Offset = "0x20")]
    public float Saturation;

    [Token(Token = "0x6000027")]
    [Address(RVA = "0x49EFB70", Offset = "0x49EE570", VA = "0x1849EFB70", Slot = "4")]
    public bool Equals(ColorCorrectionCurvesSettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=0x49EFB70");
    }

    [Token(Token = "0x6000028")]
    [Address(RVA = "0x49EFBF0", Offset = "0x49EE5F0", VA = "0x1849EFBF0")]
    public static void Normalize(ref ColorCorrectionCurvesSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x49EFBF0");
    }
}
