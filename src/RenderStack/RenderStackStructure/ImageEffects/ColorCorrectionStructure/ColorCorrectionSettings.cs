// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ColorCorrectionStructure;

[Token(Token = "0x20000B7")]
public struct ColorCorrectionSettings : IEquatable<ColorCorrectionSettings>
{
    [Token(Token = "0x40005B4")]
    public const float MinBrightness = -1f;

    [Token(Token = "0x40005B5")]
    public const float MaxBrightness = 1f;

    [Token(Token = "0x40005B6")]
    public const float MaxContrast = 2f;

    [Token(Token = "0x40005B7")]
    public const float MinGamma = 0.1f;

    [Token(Token = "0x40005B8")]
    public const float MaxGamma = 5f;

    [Token(Token = "0x40005B9")]
    public const float MaxSaturation = 2f;

    [Token(Token = "0x40005BA")]
    public const float MinTemperature = -100f;

    [Token(Token = "0x40005BB")]
    public const float MaxTemperature = 100f;

    [Token(Token = "0x40005BC")]
    public const float MinTint = -100f;

    [Token(Token = "0x40005BD")]
    public const float MaxTint = 100f;

    [Token(Token = "0x40005BE")]
    public const float MinHueShift = -180f;

    [Token(Token = "0x40005BF")]
    public const float MaxHueShift = 180f;

    [Token(Token = "0x40005C0")]
    public const float MinWheel = -1f;

    [Token(Token = "0x40005C1")]
    public const float MaxWheel = 1f;

    [Token(Token = "0x40005C2")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x40005C3")]
    [FieldOffset(Offset = "0x4")]
    public ECorrectionMode Mode;

    [Token(Token = "0x40005C4")]
    [FieldOffset(Offset = "0x8")]
    public Texture2D Lut;

    [Token(Token = "0x40005C5")]
    [FieldOffset(Offset = "0x10")]
    public RgbCurves Curves;

    [Token(Token = "0x40005C6")]
    [FieldOffset(Offset = "0x28")]
    public float Brightness;

    [Token(Token = "0x40005C7")]
    [FieldOffset(Offset = "0x2C")]
    public float Contrast;

    [Token(Token = "0x40005C8")]
    [FieldOffset(Offset = "0x30")]
    public float Gamma;

    [Token(Token = "0x40005C9")]
    [FieldOffset(Offset = "0x34")]
    public float Saturation;

    [Token(Token = "0x40005CA")]
    [FieldOffset(Offset = "0x38")]
    public float Temperature;

    [Token(Token = "0x40005CB")]
    [FieldOffset(Offset = "0x3C")]
    public float Tint;

    [Token(Token = "0x40005CC")]
    [FieldOffset(Offset = "0x40")]
    public float HueShift;

    [Token(Token = "0x40005CD")]
    [FieldOffset(Offset = "0x44")]
    public Color ColorFilter;

    [Token(Token = "0x40005CE")]
    [FieldOffset(Offset = "0x54")]
    public Vector4 Lift;

    [Token(Token = "0x40005CF")]
    [FieldOffset(Offset = "0x64")]
    public Vector4 GammaWheel;

    [Token(Token = "0x40005D0")]
    [FieldOffset(Offset = "0x74")]
    public Vector4 Gain;

    [Token(Token = "0x6000509")]
    [Address(RVA = "0x4AA62D0", Offset = "0x4AA4CD0", VA = "0x184AA62D0", Slot = "4")]
    public bool Equals(ColorCorrectionSettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000509 token=0x6000509 RVA=0x4AA62D0");
    }

    [Token(Token = "0x600050A")]
    [Address(RVA = "0x4AA6730", Offset = "0x4AA5130", VA = "0x184AA6730")]
    public static void Normalize(ref ColorCorrectionSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600050A token=0x600050A RVA=0x4AA6730");
    }

    [Token(Token = "0x600050B")]
    [Address(RVA = "0x4AA6AF0", Offset = "0x4AA54F0", VA = "0x184AA6AF0")]
    private static Vector4 ClampWheel(Vector4 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600050B token=0x600050B RVA=0x4AA6AF0");
    }
}
