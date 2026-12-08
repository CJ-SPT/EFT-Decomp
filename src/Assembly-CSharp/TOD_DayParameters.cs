// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000B9")]
public class TOD_DayParameters
{
    [Token(Token = "0x40003B7")]
    [FieldOffset(Offset = "0x10")]
    [Header("left (day) to right (night) (2 hours)")]
    [Tooltip("Color of the light that hits the atmosphere at day.\nInterpolates from left (day) to right (night).")]
    public Gradient SkyColor;

    [Token(Token = "0x40003B8")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Color of the light that hits the ground at day.\nInterpolates from left (day) to right (night).")]
    public Gradient LightColor;

    [Token(Token = "0x40003B9")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Color of the god rays at day.\nInterpolates from left (day) to right (night).")]
    public Gradient RayColor;

    [Token(Token = "0x40003BA")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Color of the clouds at day.\nInterpolates from left (day) to right (night).")]
    public Gradient CloudColor;

    [Token(Token = "0x40003BB")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Color of the ambient light at day.\nInterpolates from left (day) to right (night).")]
    public Gradient AmbientColor;

    [Token(Token = "0x40003BC")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Intensity of the light source.")]
    [TOD_Min(0f)]
    public float LightIntensity;

    [Token(Token = "0x40003BD")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Opacity of the shadows dropped by the light source.")]
    [TOD_Range(0f, 1f)]
    public float ShadowStrength;

    [Token(Token = "0x40003BE")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Brightness multiplier of the color gradients at day.")]
    [Range(0f, 1f)]
    public float ColorMultiplier;

    [Token(Token = "0x40003BF")]
    [FieldOffset(Offset = "0x44")]
    [Tooltip("Brightness multiplier of the ambient light at day.")]
    [Range(0f, 1f)]
    public float AmbientMultiplier;

    [Token(Token = "0x40003C0")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Brightness multiplier of the reflection probe at day.")]
    [Range(0f, 1f)]
    public float ReflectionMultiplier;

    [Token(Token = "0x600043D")]
    [Address(RVA = "0x7267C0", Offset = "0x7251C0", VA = "0x1807267C0")]
    public TOD_DayParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600043D token=0x600043D RVA=0x7267C0");
    }
}
