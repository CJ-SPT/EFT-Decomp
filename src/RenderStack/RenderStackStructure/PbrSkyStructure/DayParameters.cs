// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Serializable]
[Token(Token = "0x2000197")]
public class DayParameters
{
    [Token(Token = "0x4000C3A")]
    [FieldOffset(Offset = "0x10")]
    [Tooltip("Color of the light that hits the atmosphere at day.\nInterpolates from left (day) to right (night).")]
    [SerializeField]
    private Gradient _skyColor;

    [Token(Token = "0x4000C3B")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Color of the light that hits the ground at day.\nInterpolates from left (day) to right (night).")]
    [SerializeField]
    private Gradient _lightColor;

    [Token(Token = "0x4000C3C")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Color of the ambient light at day.\nInterpolates from left (day) to right (night).")]
    [SerializeField]
    private Gradient _ambientColor;

    [Token(Token = "0x4000C3D")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Intensity of the light source.")]
    [SerializeField]
    [Min(0f)]
    private float _lightIntensity;

    [Token(Token = "0x4000C3E")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("Opacity of the shadows dropped by the light source.")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _shadowStrength;

    [Token(Token = "0x4000C3F")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("Brightness multiplier of the color gradients at day.")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _colorMultiplier;

    [Token(Token = "0x4000C40")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _minimumSunHeight;

    [Token(Token = "0x170004A5")]
    public Gradient SkyColor
    {
        [Token(Token = "0x6000B1A")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06000B1A nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._skyColor;
        }
    }

    [Token(Token = "0x170004A6")]
    public Gradient LightColor
    {
        [Token(Token = "0x6000B1B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000B1B nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lightColor;
        }
    }

    [Token(Token = "0x170004A7")]
    public Gradient AmbientColor
    {
        [Token(Token = "0x6000B1C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000B1C nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._ambientColor;
        }
    }

    [Token(Token = "0x170004A8")]
    public float LightIntensity
    {
        [Token(Token = "0x6000B1D")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x06000B1D nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lightIntensity;
        }
    }

    [Token(Token = "0x170004A9")]
    public float ShadowStrength
    {
        [Token(Token = "0x6000B1E")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x06000B1E nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowStrength;
        }
    }

    [Token(Token = "0x170004AA")]
    public float ColorMultiplier
    {
        [Token(Token = "0x6000B1F")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06000B1F nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._colorMultiplier;
        }
    }

    [Token(Token = "0x170004AB")]
    public float MinimumSunHeight
    {
        [Token(Token = "0x6000B20")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06000B20 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._minimumSunHeight;
        }
    }

    [Token(Token = "0x6000B21")]
    [Address(RVA = "0x4B0A5E0", Offset = "0x4B08FE0", VA = "0x184B0A5E0")]
    public DayParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B21 token=0x6000B21 RVA=0x4B0A5E0");
    }
}
