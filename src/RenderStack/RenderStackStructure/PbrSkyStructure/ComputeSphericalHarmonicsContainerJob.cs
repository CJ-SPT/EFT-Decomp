// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Token(Token = "0x2000189")]
[BurstCompile]
public struct ComputeSphericalHarmonicsContainerJob : IJob
{
    [Token(Token = "0x4000BF4")]
    [FieldOffset(Offset = "0x0")]
    public float T;

    [Token(Token = "0x4000BF5")]
    [FieldOffset(Offset = "0x4")]
    public Color LightColor;

    [Token(Token = "0x4000BF6")]
    [FieldOffset(Offset = "0x14")]
    public Quaternion DomeRotation;

    [Token(Token = "0x4000BF7")]
    [FieldOffset(Offset = "0x24")]
    public float Cloudiness;

    [Token(Token = "0x4000BF8")]
    [FieldOffset(Offset = "0x28")]
    public HarmonicsParameters.Sampled HarmonicsParameters;

    [Token(Token = "0x4000BF9")]
    [FieldOffset(Offset = "0xA8")]
    public HarmonicValues HarmonicsValues;

    [Token(Token = "0x4000BFA")]
    [FieldOffset(Offset = "0x1FC")]
    public Vector3 SunDirection;

    [Token(Token = "0x4000BFB")]
    [FieldOffset(Offset = "0x208")]
    public float Fogginess;

    [Token(Token = "0x4000BFC")]
    [FieldOffset(Offset = "0x210")]
    [WriteOnly]
    public NativeArray<PbrSkyAmbient> Result;

    [Token(Token = "0x6000ACA")]
    [Address(RVA = "0x4B05A60", Offset = "0x4B04460", VA = "0x184B05A60", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ACA token=0x6000ACA RVA=0x4B05A60");
    }

    [Token(Token = "0x6000ACB")]
    [Address(RVA = "0x4B066E0", Offset = "0x4B050E0", VA = "0x184B066E0")]
    private Color ComputeTopHorizonLight(
        Vector3 dir,
        Color multiplier,
        float intensity,
        float ambientContrast,
        float ambientSaturation,
        float ambientBrightness,
        float fogginessContrastLight,
        float fogginessContrast
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ACB token=0x6000ACB RVA=0x4B066E0");
    }
}
