// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Serializable]
[Token(Token = "0x200019D")]
public class StarParameters
{
    [Token(Token = "0x4000C7A")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Tiling of the stars texture.")]
    [SerializeField]
    [Min(0f)]
    private float _tiling;

    [Token(Token = "0x4000C7B")]
    [FieldOffset(Offset = "0x14")]
    [Tooltip("Brightness of the stars.")]
    [SerializeField]
    [Min(0f)]
    private float _brightness;

    [Token(Token = "0x170004BA")]
    public float Tiling
    {
        [Token(Token = "0x6000B34")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        get
        {
            // Reimplemented token=0x06000B34 nativeRVA=0x7262B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._tiling;
        }
    }

    [Token(Token = "0x170004BB")]
    public float Brightness
    {
        [Token(Token = "0x6000B35")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x06000B35 nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._brightness;
        }
    }

    [Token(Token = "0x6000B36")]
    [Address(RVA = "0x4B0ABD0", Offset = "0x4B095D0", VA = "0x184B0ABD0")]
    public StarParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B36 token=0x6000B36 RVA=0x4B0ABD0");
    }
}
