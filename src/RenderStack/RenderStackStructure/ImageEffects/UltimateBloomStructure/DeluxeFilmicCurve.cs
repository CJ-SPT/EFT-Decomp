// NATIVE-BACKED GAME SOURCE. Tone-mapping and curve behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-tone-mapping-recovery.json; evidence/renderstack-tone-mapping-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.UltimateBloomStructure;

[Serializable]
[Token(Token = "0x2000032")]
public class DeluxeFilmicCurve
{
    [Token(Token = "0x4000115")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    public float m_BlackPoint;

    [Token(Token = "0x4000116")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    public float m_WhitePoint = 1f;

    [Token(Token = "0x4000117")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    public float m_CrossOverPoint = 0.3f;

    [Token(Token = "0x4000118")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    public float m_ToeStrength = 0.98f;

    [Token(Token = "0x4000119")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public float m_ShoulderStrength;

    [Token(Token = "0x400011A")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    public float m_Highlights = 0.5f;

    [Token(Token = "0x400011B")]
    [FieldOffset(Offset = "0x28")]
    public float m_k;

    [Token(Token = "0x400011C")]
    [FieldOffset(Offset = "0x2C")]
    public Vector4 m_ToeCoef;

    [Token(Token = "0x400011D")]
    [FieldOffset(Offset = "0x3C")]
    public Vector4 m_ShoulderCoef;

    [Token(Token = "0x6000106")]
    [Address(RVA = "0x1DFACD0", Offset = "0x1DF96D0", VA = "0x181DFACD0")]
    public float GetExposure()
    {
        // Reimplemented token=0x06000106; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        return Mathf.Exp(-2f) * ((1f - m_Highlights) * 20f + 2f);
    }

    [Token(Token = "0x6000107")]
    [Address(RVA = "0x1DFAD10", Offset = "0x1DF9710", VA = "0x181DFAD10")]
    public float ComputeK(float t, float c, float b, float s, float w)
    {
        // Reimplemented token=0x06000107; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        float numerator = (c - b) * (1f - t);
        return numerator / ((w - c) * (1f - s) + numerator);
    }

    [Token(Token = "0x6000108")]
    [Address(RVA = "0x1DFAD50", Offset = "0x1DF9750", VA = "0x181DFAD50")]
    public float Toe(float x, float t, float c, float b, float s, float w, float k)
    {
        // Reimplemented token=0x06000108; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        return (x * m_ToeCoef.x + m_ToeCoef.z) / (x * m_ToeCoef.y + m_ToeCoef.w);
    }

    [Token(Token = "0x6000109")]
    [Address(RVA = "0x1DFAD70", Offset = "0x1DF9770", VA = "0x181DFAD70")]
    public float Shoulder(float x, float t, float c, float b, float s, float w, float k)
    {
        // Reimplemented token=0x06000109; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        return (x * m_ShoulderCoef.x + m_ShoulderCoef.z) / (x * m_ShoulderCoef.y + m_ShoulderCoef.w) + k;
    }

    [Token(Token = "0x600010A")]
    [Address(RVA = "0x1DFADA0", Offset = "0x1DF97A0", VA = "0x181DFADA0")]
    public float Graph(float x, float t, float c, float b, float s, float w, float k)
    {
        // Reimplemented token=0x0600010A; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        return m_CrossOverPoint >= x ? Toe(x, t, c, b, s, w, k) : Shoulder(x, t, c, b, s, w, k);
    }

    [Token(Token = "0x600010B")]
    [Address(RVA = "0x1DFADF0", Offset = "0x1DF97F0", VA = "0x181DFADF0")]
    public void StoreK()
    {
        // Reimplemented token=0x0600010B; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        m_k = ComputeK(m_ToeStrength, m_CrossOverPoint, m_BlackPoint, m_ShoulderStrength, m_WhitePoint);
    }

    [Token(Token = "0x600010C")]
    [Address(RVA = "0x1DFAE40", Offset = "0x1DF9840", VA = "0x181DFAE40")]
    public void ComputeShaderCoefficients(float t, float c, float b, float s, float w, float k)
    {
        // Reimplemented token=0x0600010C; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        float a = (1f - t) * k;
        m_ToeCoef = new Vector4(a, -t, a * -b, c - (1f - t) * b);
        m_ShoulderCoef = new Vector4(1f - k, s, (1f - k) * -c, (1f - s) * w - c);
    }

    [Token(Token = "0x600010D")]
    [Address(RVA = "0x1DFAF60", Offset = "0x1DF9960", VA = "0x181DFAF60")]
    public void UpdateCoefficients()
    {
        // Reimplemented token=0x0600010D; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        StoreK();
        ComputeShaderCoefficients(m_ToeStrength, m_CrossOverPoint, m_BlackPoint, m_ShoulderStrength, m_WhitePoint, m_k);
    }

    [Token(Token = "0x600010E")]
    [Address(RVA = "0x1DFB0B0", Offset = "0x1DF9AB0", VA = "0x181DFB0B0")]
    public DeluxeFilmicCurve()
    {
        // Reimplemented token=0x0600010E; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
    }
}
