// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Unity.Mathematics;

namespace RenderStackStructure.VolumetricsStructure;

[Token(Token = "0x2000119")]
public struct VolumetricGpuData
{
    [Token(Token = "0x40008BD")]
    [FieldOffset(Offset = "0x0")]
    public float4x4 ObjectToWorld;

    [Token(Token = "0x40008BE")]
    [FieldOffset(Offset = "0x40")]
    public float4x4 LightMatrix;

    [Token(Token = "0x40008BF")]
    [FieldOffset(Offset = "0x80")]
    public float4 LightPos;

    [Token(Token = "0x40008C0")]
    [FieldOffset(Offset = "0x90")]
    public float4 LightColor;

    [Token(Token = "0x40008C1")]
    [FieldOffset(Offset = "0xA0")]
    public float4 VolumetricLight;

    [Token(Token = "0x40008C2")]
    [FieldOffset(Offset = "0xB0")]
    public float4 MieG;

    [Token(Token = "0x40008C3")]
    [FieldOffset(Offset = "0xC0")]
    public float4 NoiseData;

    [Token(Token = "0x40008C4")]
    [FieldOffset(Offset = "0xD0")]
    public float4 NoiseVelocity;

    [Token(Token = "0x40008C5")]
    [FieldOffset(Offset = "0xE0")]
    public float4 HeightFog;

    [Token(Token = "0x40008C6")]
    [FieldOffset(Offset = "0xF0")]
    public float4 ConeApex;

    [Token(Token = "0x40008C7")]
    [FieldOffset(Offset = "0x100")]
    public float4 ConeAxis;

    [Token(Token = "0x40008C8")]
    [FieldOffset(Offset = "0x110")]
    public int SampleCount;

    [Token(Token = "0x40008C9")]
    [FieldOffset(Offset = "0x114")]
    public uint Flags;

    [Token(Token = "0x40008CA")]
    [FieldOffset(Offset = "0x118")]
    public int2 Padding;
}
