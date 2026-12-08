// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NetworkPackets;

[Token(Token = "0x200000B")]
public struct CorpseImpulse
{
    [Token(Token = "0x4000038")]
    [FieldOffset(Offset = "0x0")]
    public EBodyPartColliderType BodyPartColliderType;

    [Token(Token = "0x4000039")]
    [FieldOffset(Offset = "0x4")]
    public Vector3 Direction;

    [Token(Token = "0x400003A")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 Point;

    [Token(Token = "0x400003B")]
    [FieldOffset(Offset = "0x1C")]
    public float Force;

    [Token(Token = "0x400003C")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 OverallVelocity;
}
