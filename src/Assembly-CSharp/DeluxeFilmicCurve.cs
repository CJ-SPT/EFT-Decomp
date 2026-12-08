// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000A82")]
public class DeluxeFilmicCurve
{
    [Token(Token = "0x4003F0E")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    public float m_BlackPoint;

    [Token(Token = "0x4003F0F")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    public float m_WhitePoint;

    [Token(Token = "0x4003F10")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    public float m_CrossOverPoint;

    [Token(Token = "0x4003F11")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    public float m_ToeStrength;

    [Token(Token = "0x4003F12")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public float m_ShoulderStrength;

    [Token(Token = "0x4003F13")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    public float m_Highlights;

    [Token(Token = "0x4003F14")]
    [FieldOffset(Offset = "0x28")]
    public float m_k;

    [Token(Token = "0x4003F15")]
    [FieldOffset(Offset = "0x2C")]
    public Vector4 m_ToeCoef;

    [Token(Token = "0x4003F16")]
    [FieldOffset(Offset = "0x3C")]
    public Vector4 m_ShoulderCoef;

    [Token(Token = "0x6004AA6")]
    [Address(RVA = "0x1DFACD0", Offset = "0x1DF96D0", VA = "0x181DFACD0")]
    public float GetExposure()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AA6 token=0x6004AA6 RVA=0x1DFACD0");
    }

    [Token(Token = "0x6004AA7")]
    [Address(RVA = "0x1DFAD10", Offset = "0x1DF9710", VA = "0x181DFAD10")]
    public float ComputeK(float t, float c, float b, float s, float w)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AA7 token=0x6004AA7 RVA=0x1DFAD10");
    }

    [Token(Token = "0x6004AA8")]
    [Address(RVA = "0x1DFAD50", Offset = "0x1DF9750", VA = "0x181DFAD50")]
    public float Toe(float x, float t, float c, float b, float s, float w, float k)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AA8 token=0x6004AA8 RVA=0x1DFAD50");
    }

    [Token(Token = "0x6004AA9")]
    [Address(RVA = "0x1DFAD70", Offset = "0x1DF9770", VA = "0x181DFAD70")]
    public float Shoulder(float x, float t, float c, float b, float s, float w, float k)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AA9 token=0x6004AA9 RVA=0x1DFAD70");
    }

    [Token(Token = "0x6004AAA")]
    [Address(RVA = "0x1DFADA0", Offset = "0x1DF97A0", VA = "0x181DFADA0")]
    public float Graph(float x, float t, float c, float b, float s, float w, float k)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AAA token=0x6004AAA RVA=0x1DFADA0");
    }

    [Token(Token = "0x6004AAB")]
    [Address(RVA = "0x1DFADF0", Offset = "0x1DF97F0", VA = "0x181DFADF0")]
    public void StoreK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AAB token=0x6004AAB RVA=0x1DFADF0");
    }

    [Token(Token = "0x6004AAC")]
    [Address(RVA = "0x1DFAE40", Offset = "0x1DF9840", VA = "0x181DFAE40")]
    public void ComputeShaderCoefficients(float t, float c, float b, float s, float w, float k)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AAC token=0x6004AAC RVA=0x1DFAE40");
    }

    [Token(Token = "0x6004AAD")]
    [Address(RVA = "0x1DFAF60", Offset = "0x1DF9960", VA = "0x181DFAF60")]
    public void UpdateCoefficients()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AAD token=0x6004AAD RVA=0x1DFAF60");
    }

    [Token(Token = "0x6004AAE")]
    [Address(RVA = "0x1DFB0B0", Offset = "0x1DF9AB0", VA = "0x181DFB0B0")]
    public DeluxeFilmicCurve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004AAE token=0x6004AAE RVA=0x1DFB0B0");
    }
}
