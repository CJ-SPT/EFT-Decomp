// REVIEWED GAME SOURCE. Volume component behavior recovered from native code.
// Evidence: evidence/renderstack-volume-components-recovery.json and renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Token(Token = "0x2000228")]
[DisallowMultipleComponent]
[AddComponentMenu("RenderStack/Player Volume")]
public sealed class RenderStackPlayerVolume : RenderStackVolume
{
    [Token(Token = "0x4000F44")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _weight = 1f;

    [Token(Token = "0x1700064A")]
    public override bool IsLocal
    {
        [Token(Token = "0x6000F1A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
        get
        {
            // Reimplemented token=0x06000F1A nativeRVA=0x6C3680.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700064B")]
    public float Weight
    {
        [Token(Token = "0x6000F1B")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x06000F1B nativeRVA=0x927B40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._weight;
        }
        [Token(Token = "0x6000F1C")]
        [Address(RVA = "0x4B44930", Offset = "0x4B43330", VA = "0x184B44930")]
        set
        {
            // Reimplemented token=0x06000F1C nativeRVA=0x4B44930.
            // Evidence: evidence/renderstack-volume-components-native.json.
            _weight = Mathf.Clamp01(value);
        }
    }

    [Token(Token = "0x6000F1D")]
    [Address(RVA = "0x4B44950", Offset = "0x4B43350", VA = "0x184B44950")]
    public RenderStackPlayerVolume()
    {
        // Reimplemented token=0x06000F1D nativeRVA=0x4B44950.
        // Evidence: evidence/renderstack-volume-components-native.json.
    }
}
