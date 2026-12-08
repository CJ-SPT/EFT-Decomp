// REIMPLEMENTED GAME SOURCE. Native-backed color grading; prior reviewed leaves retained.
// Evidence: evidence/renderstack-color-grading-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ColorCorrectionStructure;

[Token(Token = "0x20000B3")]
public abstract class ColorCorrectionHelper
{
    [Token(Token = "0x60004EA")]
    [Address(RVA = "0x4AA5710", Offset = "0x4AA4110", VA = "0x184AA5710")]
    public static bool AreAdjustmentsNeutral(ColorCorrectionProfile profile)
    {
        // Reimplemented token=0x060004EA; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        return AreAdjustmentsNeutral(profile.Brightness, profile.Contrast, profile.Gamma, profile.Saturation);
    }

    [Token(Token = "0x60004EB")]
    [Address(RVA = "0x4AA5750", Offset = "0x4AA4150", VA = "0x184AA5750")]
    public static bool AreAdjustmentsNeutral(float brightness, float contrast, float gamma, float saturation)
    {
        // Reimplemented token=0x060004EB; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        return Mathf.Approximately(brightness, 0f)
            && Mathf.Approximately(contrast, 1f)
            && Mathf.Approximately(gamma, 1f)
            && Mathf.Approximately(saturation, 1f);
    }

    [Token(Token = "0x60004EC")]
    [Address(RVA = "0x4AA57D0", Offset = "0x4AA41D0", VA = "0x184AA57D0")]
    public static int GetCurvesHash(ColorCorrectionProfile profile)
    {
        // Reimplemented token=0x060004EC; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        int red = GetCurveHash(profile.RedChannel);
        int green = GetCurveHash(profile.GreenChannel);
        int blue = GetCurveHash(profile.BlueChannel);
        return unchecked(((17 * 31 + red) * 31 + green) * 31 + blue);
    }

    [Token(Token = "0x60004ED")]
    [Address(RVA = "0x4AA5840", Offset = "0x4AA4240", VA = "0x184AA5840")]
    private static int GetCurveHash(AnimationCurve curve)
    {
        // Reimplemented token=0x060004ED; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        if (curve == null)
        {
            return 0;
        }
        int hash = unchecked(17 * 31 + curve.length);
        for (int i = 0; i < curve.length; i++)
        {
            Keyframe key = curve[i];
            hash = unchecked(hash * 31 + key.time.GetHashCode());
            hash = unchecked(hash * 31 + key.value.GetHashCode());
            hash = unchecked(hash * 31 + key.inTangent.GetHashCode());
            hash = unchecked(hash * 31 + key.outTangent.GetHashCode());
            hash = unchecked(hash * 31 + key.inWeight.GetHashCode());
            hash = unchecked(hash * 31 + key.outWeight.GetHashCode());
            hash = unchecked(hash * 31 + key.weightedMode.GetHashCode());
        }
        return hash;
    }

    [Token(Token = "0x60004EE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected ColorCorrectionHelper()
    {
        // Reimplemented token=0x060004EE; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
    }
}
