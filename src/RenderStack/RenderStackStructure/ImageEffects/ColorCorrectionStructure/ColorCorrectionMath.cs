// REIMPLEMENTED GAME SOURCE. Native-backed color grading; prior reviewed leaves retained.
// Evidence: evidence/renderstack-color-grading-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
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
        // Reimplemented token=0x060004EF; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        float t1 = temperature / 65f;
        float t2 = tint / 65f;
        float x = 0.31271f - (t1 < 0f ? 0.1f : 0.05f) * t1;
        float y = 2.87f * x - 3f * x * x - 0.27509507f + t2 * 0.05f;
        Vector3 lms = CIExyToLms(x, Mathf.Max(y, 0.0001f));
        return new Vector4(
            0.94923663f / Mathf.Max(lms.x, 0.0001f),
            1.0354209f / Mathf.Max(lms.y, 0.0001f),
            1.087276f / Mathf.Max(lms.z, 0.0001f),
            0f
        );
    }

    [Token(Token = "0x60004F0")]
    [Address(RVA = "0x4AA5BD0", Offset = "0x4AA45D0", VA = "0x184AA5BD0")]
    public static Vector4 ToLift(Vector4 wheel)
    {
        // Reimplemented token=0x060004F0; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        float luminance = wheel.y * LumG + wheel.x * LumR + wheel.z * LumB;
        return new Vector4(wheel.x - luminance + wheel.w, wheel.y - luminance + wheel.w, wheel.z - luminance + wheel.w, 0f);
    }

    [Token(Token = "0x60004F1")]
    [Address(RVA = "0x4AA5C40", Offset = "0x4AA4640", VA = "0x184AA5C40")]
    public static Vector4 ToInverseGamma(Vector4 wheel)
    {
        // Reimplemented token=0x060004F1; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        float luminance = wheel.y * LumG + wheel.x * LumR + wheel.z * LumB;
        return new Vector4(
            1f / Mathf.Max(wheel.x - luminance + wheel.w + 1f, 0.001f),
            1f / Mathf.Max(wheel.y - luminance + wheel.w + 1f, 0.001f),
            1f / Mathf.Max(wheel.z - luminance + wheel.w + 1f, 0.001f),
            0f
        );
    }

    [Token(Token = "0x60004F2")]
    [Address(RVA = "0x4AA5CF0", Offset = "0x4AA46F0", VA = "0x184AA5CF0")]
    public static Vector4 ToGain(Vector4 wheel)
    {
        // Reimplemented token=0x060004F2; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        float luminance = wheel.y * LumG + wheel.x * LumR + wheel.z * LumB;
        return new Vector4(wheel.x - luminance + wheel.w + 1f, wheel.y - luminance + wheel.w + 1f, wheel.z - luminance + wheel.w + 1f, 0f);
    }

    [Token(Token = "0x60004F3")]
    [Address(RVA = "0x4AA5D80", Offset = "0x4AA4780", VA = "0x184AA5D80")]
    public static bool IsNeutral(in ColorCorrectionSettings settings)
    {
        // Reimplemented token=0x060004F3; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        return Mathf.Approximately(settings.Temperature, 0f)
            && Mathf.Approximately(settings.Tint, 0f)
            && Mathf.Approximately(settings.HueShift, 0f)
            && Mathf.Approximately(settings.ColorFilter.r, 1f)
            && Mathf.Approximately(settings.ColorFilter.g, 1f)
            && Mathf.Approximately(settings.ColorFilter.b, 1f)
            && settings.Lift == Vector4.zero
            && settings.GammaWheel == Vector4.zero
            && settings.Gain == Vector4.zero;
    }

    [Token(Token = "0x60004F4")]
    [Address(RVA = "0x4AA6000", Offset = "0x4AA4A00", VA = "0x184AA6000")]
    private static Vector3 CIExyToLms(float x, float y)
    {
        // Reimplemented token=0x060004F4; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        float X = x / y;
        float Z = (1f - x - y) / y;
        return new Vector3(0.7328f * X + 0.4296f - 0.1624f * Z, -0.7036f * X + 1.6975f + 0.0061f * Z, 0.003f * X + 0.0136f + 0.9834f * Z);
    }
}
