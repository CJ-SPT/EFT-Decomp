// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling;

[Serializable]
[Token(Token = "0x2001621")]
public struct ArtilleryShellingZone
{
    [Token(Token = "0x40084BD")]
    [FieldOffset(Offset = "0x0")]
    public string ID;

    [Token(Token = "0x40084BE")]
    [FieldOffset(Offset = "0x8")]
    public Vector2 PointsInShellings;

    [Token(Token = "0x40084BF")]
    [FieldOffset(Offset = "0x10")]
    public int ShellingRounds;

    [Token(Token = "0x40084C0")]
    [FieldOffset(Offset = "0x14")]
    public int ShotCount;

    [Token(Token = "0x40084C1")]
    [FieldOffset(Offset = "0x18")]
    public Vector2 PauseBetweenRounds;

    [Token(Token = "0x40084C2")]
    [FieldOffset(Offset = "0x20")]
    public Vector2 PauseBetweenShots;

    [Token(Token = "0x40084C3")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 Center;

    [Token(Token = "0x40084C4")]
    [FieldOffset(Offset = "0x34")]
    public Vector2 ExplosionDistanceRange;

    [Token(Token = "0x40084C5")]
    [FieldOffset(Offset = "0x3C")]
    public float Rotate;

    [Token(Token = "0x40084C6")]
    [FieldOffset(Offset = "0x40")]
    public Vector2 GridStep;

    [Token(Token = "0x40084C7")]
    [FieldOffset(Offset = "0x48")]
    public Vector2 Points;

    [Token(Token = "0x40084C8")]
    [FieldOffset(Offset = "0x50")]
    public Vector3[] PointsWorldPositions;

    [Token(Token = "0x40084C9")]
    [FieldOffset(Offset = "0x58")]
    public float PointRadius;

    [Token(Token = "0x40084CA")]
    [FieldOffset(Offset = "0x60")]
    public AlarmStage[] AlarmStages;

    [Token(Token = "0x40084CB")]
    [FieldOffset(Offset = "0x68")]
    public int LootTemplateId;

    [Token(Token = "0x40084CC")]
    [FieldOffset(Offset = "0x6C")]
    public bool UsedInPlanedShelling;

    [Token(Token = "0x40084CD")]
    [FieldOffset(Offset = "0x6D")]
    public bool UseInCalledShelling;

    [Token(Token = "0x40084CE")]
    [FieldOffset(Offset = "0x6E")]
    public bool IsActive;

    [Token(Token = "0x40084CF")]
    [FieldOffset(Offset = "0x70")]
    public List<Vector2> ZoneBounds;

    [Token(Token = "0x40084D0")]
    [FieldOffset(Offset = "0x78")]
    public string TriggerInclude;

    [Token(Token = "0x40084D1")]
    [FieldOffset(Offset = "0x80")]
    public string TriggerExclude;
}
