// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Unity.Mathematics;

namespace RenderStackStructure.VolumetricsStructure;

[Token(Token = "0x200011E")]
public struct VolumetricCullData
{
    [Token(Token = "0x40008E0")]
    [FieldOffset(Offset = "0x0")]
    public float3 Position;

    [Token(Token = "0x40008E1")]
    [FieldOffset(Offset = "0xC")]
    public float3 Forward;

    [Token(Token = "0x40008E2")]
    [FieldOffset(Offset = "0x18")]
    public float Range;

    [Token(Token = "0x40008E3")]
    [FieldOffset(Offset = "0x1C")]
    public float SpotAngle;

    [Token(Token = "0x40008E4")]
    [FieldOffset(Offset = "0x20")]
    public VolumetricLightKind Kind;

    [Token(Token = "0x40008E5")]
    [FieldOffset(Offset = "0x24")]
    public int BatchIndex;
}
