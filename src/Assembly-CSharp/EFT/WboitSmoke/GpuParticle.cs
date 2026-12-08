// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Unity.Mathematics;

namespace EFT.WboitSmoke;

[Token(Token = "0x200221D")]
public struct GpuParticle
{
    [Token(Token = "0x400C42C")]
    [FieldOffset(Offset = "0x0")]
    public uint Id;

    [Token(Token = "0x400C42D")]
    [FieldOffset(Offset = "0x4")]
    public float3 WorldPos;

    [Token(Token = "0x400C42E")]
    [FieldOffset(Offset = "0x10")]
    public float SpawnTime;

    [Token(Token = "0x400C42F")]
    [FieldOffset(Offset = "0x14")]
    public float WboitDist;

    [Token(Token = "0x400C430")]
    [FieldOffset(Offset = "0x18")]
    public float CullingFactor;

    [Token(Token = "0x400C431")]
    [FieldOffset(Offset = "0x1C")]
    public float StencilFactor;
}
