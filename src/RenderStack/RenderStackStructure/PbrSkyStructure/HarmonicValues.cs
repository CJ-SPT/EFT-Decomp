// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Token(Token = "0x200018A")]
public readonly struct HarmonicValues
{
    [Token(Token = "0x4000BFD")]
    private const int TodSamples = 2;

    [Token(Token = "0x4000BFE")]
    [FieldOffset(Offset = "0x0")]
    private readonly ScatteringValues _scatteringValues;

    [Token(Token = "0x4000BFF")]
    [FieldOffset(Offset = "0x50")]
    private readonly ColorValues _colorValues;

    [Token(Token = "0x4000C00")]
    [FieldOffset(Offset = "0xEC")]
    private readonly LightSourcesValues _lightSourcesValues;

    [Token(Token = "0x4000C01")]
    [FieldOffset(Offset = "0x138")]
    private readonly AtmosphereValues _atmosphere;

    [Token(Token = "0x4000C02")]
    [FieldOffset(Offset = "0x150")]
    private readonly float _moonHaloPower;

    [Token(Token = "0x6000ACC")]
    [Address(RVA = "0x4B068D0", Offset = "0x4B052D0", VA = "0x184B068D0")]
    public HarmonicValues(
        ScatteringValues scatteringValues,
        ColorValues colorValues,
        LightSourcesValues lightSourcesValues,
        AtmosphereValues atmosphere,
        float moonHaloSize
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ACC token=0x6000ACC RVA=0x4B068D0");
    }

    [Token(Token = "0x6000ACD")]
    [Address(RVA = "0x4B06A00", Offset = "0x4B05400", VA = "0x184B06A00")]
    public Color SampleAtmosphereRawMT(Quaternion rotation, Vector3 direction, bool directLight = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ACD token=0x6000ACD RVA=0x4B06A00");
    }

    [Token(Token = "0x6000ACE")]
    [Address(RVA = "0x4B06BE0", Offset = "0x4B055E0", VA = "0x184B06BE0")]
    private Color ShaderScatteringColor(Vector3 dir, bool directLight = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ACE token=0x6000ACE RVA=0x4B06BE0");
    }

    [Token(Token = "0x6000ACF")]
    [Address(RVA = "0x4B07460", Offset = "0x4B05E60", VA = "0x184B07460")]
    private static Vector3 InverseDirection(Quaternion rotation, Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ACF token=0x6000ACF RVA=0x4B07460");
    }

    [Token(Token = "0x6000AD0")]
    [Address(RVA = "0x4B07600", Offset = "0x4B06000", VA = "0x184B07600")]
    private Color HdrToLdr(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD0 token=0x6000AD0 RVA=0x4B07600");
    }

    [Token(Token = "0x6000AD1")]
    [Address(RVA = "0x4B076D0", Offset = "0x4B060D0", VA = "0x184B076D0")]
    private static Color LinearToGamme(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD1 token=0x6000AD1 RVA=0x4B076D0");
    }

    [Token(Token = "0x6000AD2")]
    [Address(RVA = "0x4B07760", Offset = "0x4B06160", VA = "0x184B07760")]
    private float ShaderMiePhase(float eyeCos, float eyeCos2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD2 token=0x6000AD2 RVA=0x4B07760");
    }

    [Token(Token = "0x6000AD3")]
    [Address(RVA = "0x732730", Offset = "0x731130", VA = "0x180732730")]
    private float ShaderRayleighPhase(float eyeCos2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD3 token=0x6000AD3 RVA=0x732730");
    }

    [Token(Token = "0x6000AD4")]
    [Address(RVA = "0x4B077B0", Offset = "0x4B061B0", VA = "0x184B077B0")]
    private Color ShaderNightSkyColor(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD4 token=0x6000AD4 RVA=0x4B077B0");
    }

    [Token(Token = "0x6000AD5")]
    [Address(RVA = "0x4B07860", Offset = "0x4B06260", VA = "0x184B07860")]
    private Color ShaderMoonHaloColor(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD5 token=0x6000AD5 RVA=0x4B07860");
    }

    [Token(Token = "0x6000AD6")]
    [Address(RVA = "0x4B07920", Offset = "0x4B06320", VA = "0x184B07920")]
    private static float ShaderScale(float inCos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AD6 token=0x6000AD6 RVA=0x4B07920");
    }
}
