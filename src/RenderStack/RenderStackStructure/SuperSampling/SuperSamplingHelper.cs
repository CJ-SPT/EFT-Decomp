// RECOVERED GAME SOURCE. Native-backed resampling command/resource behavior with retained reviewed leaves.
// Evidence: evidence/renderstack-resampling-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.SuperSampling;

[Token(Token = "0x200037F")]
public static class SuperSamplingHelper
{
    [Token(Token = "0x6001778")]
    [Address(RVA = "0x4A5FA80", Offset = "0x4A5E480", VA = "0x184A5FA80")]
    public static Vector2Int GetResampledSize(float scale, Vector2Int size)
    {
        // Reimplemented token=0x06001778; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        return new Vector2Int(Mathf.FloorToInt(size.x * scale), Mathf.FloorToInt(size.y * scale));
    }

    [Token(Token = "0x6001779")]
    [Address(RVA = "0x4A5FAD0", Offset = "0x4A5E4D0", VA = "0x184A5FAD0")]
    public static float GetResampledScale(ESuperSamplingMode mode)
    {
        // Reimplemented token=0x06001779; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        return mode switch
        {
            ESuperSamplingMode.DownX05 => Mathf.Sqrt(0.5f),
            ESuperSamplingMode.DownX075 => Mathf.Sqrt(0.75f),
            ESuperSamplingMode.SuperX2 => Mathf.Sqrt(2f),
            ESuperSamplingMode.SuperX4 => 2f,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null),
        };
    }
}
