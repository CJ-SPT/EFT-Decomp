// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Unity.Mathematics;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000E7")]
public struct GpuParticle
{
    [Token(Token = "0x40006FD")]
    [FieldOffset(Offset = "0x0")]
    public uint Id;

    [Token(Token = "0x40006FE")]
    [FieldOffset(Offset = "0x4")]
    public float3 WorldPos;

    [Token(Token = "0x40006FF")]
    [FieldOffset(Offset = "0x10")]
    public float SpawnTime;

    [Token(Token = "0x4000700")]
    [FieldOffset(Offset = "0x14")]
    public float WboitDist;

    [Token(Token = "0x4000701")]
    [FieldOffset(Offset = "0x18")]
    public float CullingFactor;

    [Token(Token = "0x4000702")]
    [FieldOffset(Offset = "0x1C")]
    public float StencilFactor;
}
