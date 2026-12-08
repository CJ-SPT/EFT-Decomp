// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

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
    public float m_WhitePoint;

    [Token(Token = "0x4000117")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    public float m_CrossOverPoint;

    [Token(Token = "0x4000118")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    public float m_ToeStrength;

    [Token(Token = "0x4000119")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public float m_ShoulderStrength;

    [Token(Token = "0x400011A")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    public float m_Highlights;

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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000106 token=0x6000106 RVA=0x1DFACD0");
    }

    [Token(Token = "0x6000107")]
    [Address(RVA = "0x1DFAD10", Offset = "0x1DF9710", VA = "0x181DFAD10")]
    public float ComputeK(float t, float c, float b, float s, float w)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000107 token=0x6000107 RVA=0x1DFAD10");
    }

    [Token(Token = "0x6000108")]
    [Address(RVA = "0x1DFAD50", Offset = "0x1DF9750", VA = "0x181DFAD50")]
    public float Toe(float x, float t, float c, float b, float s, float w, float k)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000108 token=0x6000108 RVA=0x1DFAD50");
    }

    [Token(Token = "0x6000109")]
    [Address(RVA = "0x1DFAD70", Offset = "0x1DF9770", VA = "0x181DFAD70")]
    public float Shoulder(float x, float t, float c, float b, float s, float w, float k)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000109 token=0x6000109 RVA=0x1DFAD70");
    }

    [Token(Token = "0x600010A")]
    [Address(RVA = "0x1DFADA0", Offset = "0x1DF97A0", VA = "0x181DFADA0")]
    public float Graph(float x, float t, float c, float b, float s, float w, float k)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010A token=0x600010A RVA=0x1DFADA0");
    }

    [Token(Token = "0x600010B")]
    [Address(RVA = "0x1DFADF0", Offset = "0x1DF97F0", VA = "0x181DFADF0")]
    public void StoreK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010B token=0x600010B RVA=0x1DFADF0");
    }

    [Token(Token = "0x600010C")]
    [Address(RVA = "0x1DFAE40", Offset = "0x1DF9840", VA = "0x181DFAE40")]
    public void ComputeShaderCoefficients(float t, float c, float b, float s, float w, float k)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010C token=0x600010C RVA=0x1DFAE40");
    }

    [Token(Token = "0x600010D")]
    [Address(RVA = "0x1DFAF60", Offset = "0x1DF9960", VA = "0x181DFAF60")]
    public void UpdateCoefficients()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010D token=0x600010D RVA=0x1DFAF60");
    }

    [Token(Token = "0x600010E")]
    [Address(RVA = "0x1DFB0B0", Offset = "0x1DF9AB0", VA = "0x181DFB0B0")]
    public DeluxeFilmicCurve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010E token=0x600010E RVA=0x1DFB0B0");
    }
}
