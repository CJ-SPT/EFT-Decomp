// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Unity.Mathematics;

namespace MultiFlare;

[Token(Token = "0x2000F48")]
public struct FlareGpuData
{
    [Token(Token = "0x4005F3E")]
    [FieldOffset(Offset = "0x0")]
    public float3 WorldPos;

    [Token(Token = "0x4005F3F")]
    [FieldOffset(Offset = "0xC")]
    public float4 UvRect;

    [Token(Token = "0x4005F40")]
    [FieldOffset(Offset = "0x1C")]
    public float2 Scale;

    [Token(Token = "0x4005F41")]
    [FieldOffset(Offset = "0x24")]
    public float4 Color;

    [Token(Token = "0x4005F42")]
    [FieldOffset(Offset = "0x34")]
    public float MinDist;

    [Token(Token = "0x4005F43")]
    [FieldOffset(Offset = "0x38")]
    public float DistInverse;

    [Token(Token = "0x4005F44")]
    [FieldOffset(Offset = "0x3C")]
    public float ScaleRange;

    [Token(Token = "0x4005F45")]
    [FieldOffset(Offset = "0x40")]
    public float AlphaRange;

    [Token(Token = "0x4005F46")]
    [FieldOffset(Offset = "0x44")]
    public float CullDistance;
}
