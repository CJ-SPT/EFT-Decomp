// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Serializable]
[Token(Token = "0x200019A")]
public class MoonParameters
{
    [Token(Token = "0x4000C6C")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Color of the moon mesh.\nInterpolates from left (day) to right (night).")]
    [SerializeField]
    private Gradient _meshColor;

    [Token(Token = "0x4000C6D")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Color of the moon halo.\nInterpolates from left (day) to right (night).")]
    [SerializeField]
    private Gradient _haloColor;

    [Token(Token = "0x4000C6E")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Size of the moon mesh in degrees.")]
    [SerializeField]
    [Min(0f)]
    private float _meshSize;

    [Token(Token = "0x4000C6F")]
    [FieldOffset(Offset = "0x24")]
    [Tooltip("Brightness of the moon mesh.")]
    [SerializeField]
    [Min(0f)]
    private float _meshBrightness;

    [Token(Token = "0x4000C70")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Contrast of the moon mesh.")]
    [SerializeField]
    [Min(0f)]
    private float _meshContrast;

    [Token(Token = "0x4000C71")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("Size of the moon halo.")]
    [SerializeField]
    [Min(0f)]
    private float _haloSize;

    [Token(Token = "0x170004AC")]
    public Gradient MeshColor
    {
        [Token(Token = "0x6000B23")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000B23 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._meshColor;
        }
    }

    [Token(Token = "0x170004AD")]
    public Gradient HaloColor
    {
        [Token(Token = "0x6000B24")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000B24 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._haloColor;
        }
    }

    [Token(Token = "0x170004AE")]
    public float MeshSize
    {
        [Token(Token = "0x6000B25")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get
        {
            // Reimplemented token=0x06000B25 nativeRVA=0x7D5CA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._meshSize;
        }
    }

    [Token(Token = "0x170004AF")]
    public float MeshBrightness
    {
        [Token(Token = "0x6000B26")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        get
        {
            // Reimplemented token=0x06000B26 nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._meshBrightness;
        }
    }

    [Token(Token = "0x170004B0")]
    public float MeshContrast
    {
        [Token(Token = "0x6000B27")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x06000B27 nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._meshContrast;
        }
    }

    [Token(Token = "0x170004B1")]
    public float HaloSize
    {
        [Token(Token = "0x6000B28")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x06000B28 nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._haloSize;
        }
    }

    [Token(Token = "0x6000B29")]
    [Address(RVA = "0x4B0ABA0", Offset = "0x4B095A0", VA = "0x184B0ABA0")]
    public MoonParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B29 token=0x6000B29 RVA=0x4B0ABA0");
    }
}
