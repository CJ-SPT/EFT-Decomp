// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000BA")]
public class TOD_NightParameters
{
    [Token(Token = "0x40003C1")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Color of the light that hits the atmosphere at night.\nInterpolates from left (day) to right (night).")]
    public Gradient SkyColor;

    [Token(Token = "0x40003C2")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Color of the light that hits the ground at night.\nInterpolates from left (day) to right (night).")]
    public Gradient LightColor;

    [Token(Token = "0x40003C3")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Color of the god rays at night.\nInterpolates from left (day) to right (night).")]
    public Gradient RayColor;

    [Token(Token = "0x40003C4")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Color of the clouds at night.\nInterpolates from left (day) to right (night).")]
    public Gradient CloudColor;

    [Token(Token = "0x40003C5")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Color of the ambient light at night.\nInterpolates from left (day) to right (night).")]
    public Gradient AmbientColor;

    [Token(Token = "0x40003C6")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Intensity of the light source at night.")]
    [TOD_Min(0f)]
    public float LightIntensity;

    [Token(Token = "0x40003C7")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Opacity of the shadows dropped by the light source at night.")]
    [TOD_Range(0f, 1f)]
    public float ShadowStrength;

    [Token(Token = "0x40003C8")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Brightness multiplier of the color gradients at night.")]
    [Range(0f, 1f)]
    public float ColorMultiplier;

    [Token(Token = "0x40003C9")]
    [FieldOffset(Offset = "0x44")]
    [Tooltip("Brightness multiplier of the ambient light at night.")]
    [Range(0f, 1f)]
    public float AmbientMultiplier;

    [Token(Token = "0x40003CA")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Brightness multiplier of the reflection probe at night.")]
    [Range(0f, 1f)]
    public float ReflectionMultiplier;

    [Token(Token = "0x600043E")]
    [Address(RVA = "0x7272D0", Offset = "0x725CD0", VA = "0x1807272D0")]
    public TOD_NightParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600043E token=0x600043E RVA=0x7272D0");
    }
}
