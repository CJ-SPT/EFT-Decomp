// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Serializable]
[Token(Token = "0x200019B")]
public class NightParameters
{
    [Token(Token = "0x4000C72")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Color of the light that hits the atmosphere at night.\nInterpolates from left (day) to right (night).")]
    [SerializeField]
    private Gradient _skyColor;

    [Token(Token = "0x4000C73")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Color of the light that hits the ground at night.\nInterpolates from left (day) to right (night).")]
    [SerializeField]
    private Gradient _lightColor;

    [Token(Token = "0x4000C74")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Color of the ambient light at night.\nInterpolates from left (day) to right (night).")]
    [SerializeField]
    private Gradient _ambientColor;

    [Token(Token = "0x4000C75")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Intensity of the light source at night.")]
    [SerializeField]
    [Min(0f)]
    private float _lightIntensity;

    [Token(Token = "0x4000C76")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("Opacity of the shadows dropped by the light source at night.")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _shadowStrength;

    [Token(Token = "0x170004B2")]
    public Gradient SkyColor
    {
        [Token(Token = "0x6000B2A")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000B2A nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._skyColor;
        }
    }

    [Token(Token = "0x170004B3")]
    public Gradient LightColor
    {
        [Token(Token = "0x6000B2B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000B2B nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lightColor;
        }
    }

    [Token(Token = "0x170004B4")]
    public Gradient AmbientColor
    {
        [Token(Token = "0x6000B2C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000B2C nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._ambientColor;
        }
    }

    [Token(Token = "0x170004B5")]
    public float LightIntensity
    {
        [Token(Token = "0x6000B2D")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x06000B2D nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lightIntensity;
        }
    }

    [Token(Token = "0x170004B6")]
    public float ShadowStrength
    {
        [Token(Token = "0x6000B2E")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x06000B2E nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowStrength;
        }
    }

    [Token(Token = "0x6000B2F")]
    [Address(RVA = "0x4B0ABC0", Offset = "0x4B095C0", VA = "0x184B0ABC0")]
    public NightParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B2F token=0x6000B2F RVA=0x4B0ABC0");
    }
}
