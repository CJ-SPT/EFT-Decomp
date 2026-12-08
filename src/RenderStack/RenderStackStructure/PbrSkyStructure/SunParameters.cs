// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Serializable]
[Token(Token = "0x200019E")]
public class SunParameters
{
    [Token(Token = "0x4000C7C")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Color of the sun spot.\nInterpolates from left (day) to right (night).")]
    [SerializeField]
    private Gradient _meshColor;

    [Token(Token = "0x4000C7D")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private float _meshSize;

    [Token(Token = "0x4000C7E")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    private float _meshBrightness;

    [Token(Token = "0x4000C7F")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _meshContrast;

    [Token(Token = "0x170004BC")]
    public Gradient MeshColor
    {
        [Token(Token = "0x6000B37")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000B37 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._meshColor;
        }
    }

    [Token(Token = "0x170004BD")]
    public float MeshSize
    {
        [Token(Token = "0x6000B38")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x06000B38 nativeRVA=0x8B9A90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._meshSize;
        }
    }

    [Token(Token = "0x170004BE")]
    public float MeshBrightness
    {
        [Token(Token = "0x6000B39")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        get
        {
            // Reimplemented token=0x06000B39 nativeRVA=0x8ADD10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._meshBrightness;
        }
    }

    [Token(Token = "0x170004BF")]
    public float MeshContrast
    {
        [Token(Token = "0x6000B3A")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get
        {
            // Reimplemented token=0x06000B3A nativeRVA=0x7D5CA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._meshContrast;
        }
    }

    [Token(Token = "0x6000B3B")]
    [Address(RVA = "0x4B0ABE0", Offset = "0x4B095E0", VA = "0x184B0ABE0")]
    public SunParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B3B token=0x6000B3B RVA=0x4B0ABE0");
    }
}
