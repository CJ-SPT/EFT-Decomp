// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Unity.Mathematics;
using UnityEngine;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011BB")]
public struct EdgeCheckResult
{
    [Token(Token = "0x4006C83")]
    [FieldOffset(Offset = "0x0")]
    public bool needsEdgeSearch;

    [Token(Token = "0x4006C84")]
    [FieldOffset(Offset = "0x4")]
    public float3 sourceHitPoint;

    [Token(Token = "0x4006C85")]
    [FieldOffset(Offset = "0x10")]
    public float3 listenerHitPoint;

    [Token(Token = "0x4006C86")]
    [FieldOffset(Offset = "0x1C")]
    public float3 sourceHitNormal;

    [Token(Token = "0x4006C87")]
    [FieldOffset(Offset = "0x28")]
    public float3 listenerHitNormal;

    [Token(Token = "0x4006C88")]
    [FieldOffset(Offset = "0x38")]
    public EntityId sourceHitColliderId;

    [Token(Token = "0x4006C89")]
    [FieldOffset(Offset = "0x40")]
    public EntityId listenerHitColliderId;

    [Token(Token = "0x4006C8A")]
    [FieldOffset(Offset = "0x48")]
    public float sourceToHitDist;

    [Token(Token = "0x4006C8B")]
    [FieldOffset(Offset = "0x4C")]
    public float listenerToHitDist;

    [Token(Token = "0x4006C8C")]
    [FieldOffset(Offset = "0x50")]
    public float3 dirSl;

    [Token(Token = "0x4006C8D")]
    [FieldOffset(Offset = "0x5C")]
    public float3 dirLs;

    [Token(Token = "0x4006C8E")]
    [FieldOffset(Offset = "0x68")]
    public float directDistance;
}
