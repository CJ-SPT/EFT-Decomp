// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000BB")]
public class TOD_SunParameters
{
    [Token(Token = "0x40003CB")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Color of the sun spot.\nInterpolates from left (day) to right (night).")]
    public Gradient MeshColor;

    [Token(Token = "0x40003CC")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Size of the sun spot in degrees.")]
    [TOD_Min(0f)]
    public float MeshSize;

    [Token(Token = "0x40003CD")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Brightness of the sun spot.")]
    [TOD_Min(0f)]
    public float MeshBrightness;

    [Token(Token = "0x40003CE")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Contrast of the sun spot.")]
    [TOD_Min(0f)]
    public float MeshContrast;

    [Token(Token = "0x600043F")]
    [Address(RVA = "0x727DE0", Offset = "0x7267E0", VA = "0x180727DE0")]
    public TOD_SunParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600043F token=0x600043F RVA=0x727DE0");
    }
}
