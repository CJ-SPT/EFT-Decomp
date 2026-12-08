// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ColorCorrectionStructure;

[Token(Token = "0x20000B4")]
public static class ColorCorrectionMath
{
    [Token(Token = "0x4000598")]
    private const float LumR = 0.2126f;

    [Token(Token = "0x4000599")]
    private const float LumG = 0.7152f;

    [Token(Token = "0x400059A")]
    private const float LumB = 0.0722f;

    [Token(Token = "0x60004EF")]
    [Address(RVA = "0x4AA5A90", Offset = "0x4AA4490", VA = "0x184AA5A90")]
    public static Vector4 ColorBalance(float temperature, float tint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004EF token=0x60004EF RVA=0x4AA5A90");
    }

    [Token(Token = "0x60004F0")]
    [Address(RVA = "0x4AA5BD0", Offset = "0x4AA45D0", VA = "0x184AA5BD0")]
    public static Vector4 ToLift(Vector4 wheel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F0 token=0x60004F0 RVA=0x4AA5BD0");
    }

    [Token(Token = "0x60004F1")]
    [Address(RVA = "0x4AA5C40", Offset = "0x4AA4640", VA = "0x184AA5C40")]
    public static Vector4 ToInverseGamma(Vector4 wheel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F1 token=0x60004F1 RVA=0x4AA5C40");
    }

    [Token(Token = "0x60004F2")]
    [Address(RVA = "0x4AA5CF0", Offset = "0x4AA46F0", VA = "0x184AA5CF0")]
    public static Vector4 ToGain(Vector4 wheel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F2 token=0x60004F2 RVA=0x4AA5CF0");
    }

    [Token(Token = "0x60004F3")]
    [Address(RVA = "0x4AA5D80", Offset = "0x4AA4780", VA = "0x184AA5D80")]
    public static bool IsNeutral(in ColorCorrectionSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F3 token=0x60004F3 RVA=0x4AA5D80");
    }

    [Token(Token = "0x60004F4")]
    [Address(RVA = "0x4AA6000", Offset = "0x4AA4A00", VA = "0x184AA6000")]
    private static Vector3 CIExyToLms(float x, float y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004F4 token=0x60004F4 RVA=0x4AA6000");
    }
}
