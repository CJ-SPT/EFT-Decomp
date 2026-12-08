// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Mathematics;
using UnityEngine;

namespace RenderStackStructure.VolumetricsStructure;

[Token(Token = "0x200011C")]
public struct VolumetricLightData
{
    [Token(Token = "0x40008D0")]
    [FieldOffset(Offset = "0x0")]
    public VolumetricLightKind Kind;

    [Token(Token = "0x40008D1")]
    [FieldOffset(Offset = "0x4")]
    public int BatchIndex;

    [Token(Token = "0x40008D2")]
    [FieldOffset(Offset = "0x8")]
    public bool HasCookie;

    [Token(Token = "0x40008D3")]
    [FieldOffset(Offset = "0xC")]
    public int SampleCount;

    [Token(Token = "0x40008D4")]
    [FieldOffset(Offset = "0x10")]
    public uint Flags;

    [Token(Token = "0x40008D5")]
    [FieldOffset(Offset = "0x14")]
    public float Scattering;

    [Token(Token = "0x40008D6")]
    [FieldOffset(Offset = "0x18")]
    public float Extinction;

    [Token(Token = "0x40008D7")]
    [FieldOffset(Offset = "0x1C")]
    public float SkyboxTransmittance;

    [Token(Token = "0x40008D8")]
    [FieldOffset(Offset = "0x20")]
    public float4 MieG;

    [Token(Token = "0x40008D9")]
    [FieldOffset(Offset = "0x30")]
    public float4 NoiseData;

    [Token(Token = "0x40008DA")]
    [FieldOffset(Offset = "0x40")]
    public float4 NoiseVelocity;

    [Token(Token = "0x40008DB")]
    [FieldOffset(Offset = "0x50")]
    public float4 HeightFog;

    [Token(Token = "0x60007A1")]
    [Address(RVA = "0x4AD0540", Offset = "0x4ACEF40", VA = "0x184AD0540")]
    public static VolumetricLightData Create(VolumetricLight light, Light source, int batchIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A1 token=0x60007A1 RVA=0x4AD0540");
    }
}
