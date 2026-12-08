// NATIVE-BACKED GAME SOURCE. Digital Glitch; prior reviewed leaf bodies retained.
// Evidence: evidence/renderstack-digital-glitch-recovery.json; evidence/renderstack-digital-glitch-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.DigitalGlitchStructure;

[Token(Token = "0x200009C")]
public class DigitalGlitchUtils
{
    [Token(Token = "0x600043F")]
    [Address(RVA = "0x4A97AB0", Offset = "0x4A964B0", VA = "0x184A97AB0")]
    public static string GetBlurQualityKeyword(int quality)
    {
        // Reimplemented token=0x0600043F; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        switch (quality)
        {
            case 1:
                return DigitalGlitchIds.BLUR_QUALITY_1_KEYWORD;
            case 3:
                return DigitalGlitchIds.BLUR_QUALITY_3_KEYWORD;
            case 4:
                return DigitalGlitchIds.BLUR_QUALITY_4_KEYWORD;
            default:
                return DigitalGlitchIds.BLUR_QUALITY_2_KEYWORD;
        }
    }

    [Token(Token = "0x6000440")]
    [Address(RVA = "0x1F7DDD0", Offset = "0x1F7C7D0", VA = "0x181F7DDD0")]
    public static int HashToAtlasCell(int frame, int seed)
    {
        // Reimplemented token=0x06000440; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        unchecked
        {
            uint input = (uint)frame;
            uint hash = input ^ ((uint)seed + (input << 6) + (input >> 2) + 0x9E3779B9u);
            hash = (hash ^ (hash >> 16)) * 0x7FEB352Du;
            hash = (hash ^ (hash >> 15)) * 0x846CA68Bu;
            return (int)((hash ^ (hash >> 16)) & 15u);
        }
    }

    [Token(Token = "0x6000441")]
    [Address(RVA = "0x1F7DE10", Offset = "0x1F7C810", VA = "0x181F7DE10")]
    public static int PositiveModulo(int value, int modulo)
    {
        // Reimplemented token=0x06000441; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        int result = value % modulo;
        return result < 0 ? unchecked(result + modulo) : result;
    }

    [Token(Token = "0x6000442")]
    [Address(RVA = "0x1F7DE30", Offset = "0x1F7C830", VA = "0x181F7DE30")]
    public static float EvaluateStageProgress(float elapsed, float startTime, float duration, float fadeInTime, float speed)
    {
        // Reimplemented token=0x06000442; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        if (speed <= 0.0001f)
            return 0f;
        float stageDuration = Mathf.Max(0.001f, duration);
        float localTime = Mathf.Max(0f, elapsed - Mathf.Max(0f, startTime)) * speed;
        if (localTime <= 0f)
            return 0f;
        if (localTime >= stageDuration)
            return 1f;
        float fade = Mathf.Min(Mathf.Max(0f, fadeInTime), stageDuration);
        if (fade <= 0.0001f)
            return 1f;
        return Smooth01(Mathf.Clamp01(localTime / fade));
    }

    [Token(Token = "0x6000443")]
    [Address(RVA = "0x1F7DF20", Offset = "0x1F7C920", VA = "0x181F7DF20")]
    public static float CalculateStageEndTime(float startTime, float duration, float speed)
    {
        // Reimplemented token=0x06000443; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        if (speed <= 0.0001f)
            return float.PositiveInfinity;
        return Mathf.Max(0f, startTime) + Mathf.Max(0.001f, duration) / speed;
    }

    [Token(Token = "0x6000444")]
    [Address(RVA = "0x1F7DF60", Offset = "0x1F7C960", VA = "0x181F7DF60")]
    public static float Smooth01(float value)
    {
        // Reimplemented token=0x06000444; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        value = Mathf.Clamp01(value);
        return (3f - (value + value)) * (value * value);
    }

    [Token(Token = "0x6000445")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DigitalGlitchUtils()
    {
        // Reimplemented token=0x06000445; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
    }
}
