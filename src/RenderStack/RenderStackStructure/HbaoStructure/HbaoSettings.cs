// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.HbaoStructure;

[Token(Token = "0x2000277")]
public struct HbaoSettings : IEquatable<HbaoSettings>
{
    [Token(Token = "0x40010DC")]
    public const float MaxIntensity = 10f;

    [Token(Token = "0x40010DD")]
    public const float MinRadius = 0.01f;

    [Token(Token = "0x40010DE")]
    [FieldOffset(Offset = "0x0")]
    public bool Enabled;

    [Token(Token = "0x40010DF")]
    [FieldOffset(Offset = "0x4")]
    public float Intensity;

    [Token(Token = "0x40010E0")]
    [FieldOffset(Offset = "0x8")]
    public float Radius;

    [Token(Token = "0x40010E1")]
    [FieldOffset(Offset = "0xC")]
    public float MaxDistance;

    [Token(Token = "0x40010E2")]
    [FieldOffset(Offset = "0x10")]
    public float DistanceFalloff;

    [Token(Token = "0x60010AF")]
    [Address(RVA = "0x4AAA0E0", Offset = "0x4AA8AE0", VA = "0x184AAA0E0", Slot = "4")]
    public bool Equals(HbaoSettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010AF token=0x60010AF RVA=0x4AAA0E0");
    }

    [Token(Token = "0x60010B0")]
    [Address(RVA = "0x4B5C450", Offset = "0x4B5AE50", VA = "0x184B5C450")]
    public static void Normalize(ref HbaoSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010B0 token=0x60010B0 RVA=0x4B5C450");
    }
}
