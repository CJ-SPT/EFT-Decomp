// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000231")]
public struct DebugEnemyPartVisionData
{
    [Token(Token = "0x4000AEC")]
    [FieldOffset(Offset = "0x0")]
    public Vector3 RaycastTargetPosition;

    [Token(Token = "0x4000AED")]
    [FieldOffset(Offset = "0xC")]
    public bool Visible;

    [Token(Token = "0x4000AEE")]
    [FieldOffset(Offset = "0x10")]
    public float VisibilityLevel;

    [Token(Token = "0x4000AEF")]
    [FieldOffset(Offset = "0x14")]
    public float VisibilityDuration;

    [Token(Token = "0x4000AF0")]
    [FieldOffset(Offset = "0x18")]
    public EEnemyPartVisibleType VisibleType;

    [Token(Token = "0x4000AF1")]
    [FieldOffset(Offset = "0x1C")]
    public bool HasLineOfSight;

    [Token(Token = "0x4000AF2")]
    [FieldOffset(Offset = "0x20")]
    public ELookObstacleType BotToTargetObstacleType;

    [Token(Token = "0x4000AF3")]
    [FieldOffset(Offset = "0x24")]
    public Vector3 BotToTargetHitPosition;

    [Token(Token = "0x4000AF4")]
    [FieldOffset(Offset = "0x30")]
    public float ObstaclePenetrationDepth;
}
