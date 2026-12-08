// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20000BC")]
public class TOD_MoonParameters
{
    [Token(Token = "0x40003CF")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Color of the moon mesh.\nInterpolates from left (day) to right (night).")]
    public Gradient MeshColor;

    [Token(Token = "0x40003D0")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Size of the moon mesh in degrees.")]
    [TOD_Min(0f)]
    public float MeshSize;

    [Token(Token = "0x40003D1")]
    [FieldOffset(Offset = "0x1C")]
    [Tooltip("Brightness of the moon mesh.")]
    [TOD_Min(0f)]
    public float MeshBrightness;

    [Token(Token = "0x40003D2")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Contrast of the moon mesh.")]
    [TOD_Min(0f)]
    public float MeshContrast;

    [Token(Token = "0x40003D3")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Color of the moon halo.\nInterpolates from left (day) to right (night).")]
    public Gradient HaloColor;

    [Token(Token = "0x40003D4")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Size of the moon halo.")]
    [TOD_Min(0f)]
    public float HaloSize;

    [Token(Token = "0x40003D5")]
    [FieldOffset(Offset = "0x34")]
    [Tooltip("Type of the moon position calculation.")]
    public TOD_MoonPositionType Position;

    [Token(Token = "0x6000440")]
    [Address(RVA = "0x728090", Offset = "0x726A90", VA = "0x180728090")]
    public TOD_MoonParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000440 token=0x6000440 RVA=0x728090");
    }
}
