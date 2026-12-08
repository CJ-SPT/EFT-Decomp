// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D03")]
public static class SoundOcclusionObstacleChecker
{
    [Token(Token = "0x4004CE2")]
    private const float MIN_WALL_HEIGHT = 2.2f;

    [Token(Token = "0x4004CE3")]
    private const float MIN_WALL_WIDENESS = 3f;

    [Token(Token = "0x4004CE4")]
    private const float MIN_OBJECT_SIZE = 4f;

    [Token(Token = "0x4004CE5")]
    private const float MAX_OBSTACLE_EFFECT = 1f;

    [Token(Token = "0x4004CE6")]
    private const float MIN_OBSTACLE_EFFECT = 0.1f;

    [Token(Token = "0x4004CE7")]
    private const float SQR_MIN_DISTANCE_BETWEEN_OBSTACLES = 9f;

    [Token(Token = "0x4004CE8")]
    private const short MAX_BUFFER_SIZE = 2000;

    [Token(Token = "0x4004CE9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<Vector3, BallisticCollider> _tempHitsBallisticCache;

    [Token(Token = "0x4004CEA")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Dictionary<EntityId, BallisticCollider> _cachedBallisticColliders;

    [Token(Token = "0x4004CEB")]
    [FieldOffset(Offset = "0x10")]
    private static BallisticCollider _cachedBallisticCollider;

    [Token(Token = "0x4004CEC")]
    [FieldOffset(Offset = "0x18")]
    private static Vector3 _hitPoint;

    [Token(Token = "0x4004CED")]
    [FieldOffset(Offset = "0x24")]
    private static Vector3 _prevHit;

    [Token(Token = "0x4004CEE")]
    [FieldOffset(Offset = "0x30")]
    private static Vector3 _colliderSize;

    [Token(Token = "0x4004CEF")]
    [FieldOffset(Offset = "0x3C")]
    private static float _thickness;

    [Token(Token = "0x4004CF0")]
    [FieldOffset(Offset = "0x40")]
    private static EntityId _tempColliderHash;

    [Token(Token = "0x6005959")]
    [Address(RVA = "0x1F3D690", Offset = "0x1F3C090", VA = "0x181F3D690")]
    public static float FindObstaclesEffect(RaycastHit[] hits, bool verticalCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005959 token=0x6005959 RVA=0x1F3D690");
    }

    [Token(Token = "0x600595A")]
    [Address(RVA = "0x1F3D850", Offset = "0x1F3C250", VA = "0x181F3D850")]
    private static void CheckHit(RaycastHit hit, bool verticalCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600595A token=0x600595A RVA=0x1F3D850");
    }

    [Token(Token = "0x600595B")]
    [Address(RVA = "0x1F3DF00", Offset = "0x1F3C900", VA = "0x181F3DF00")]
    private static float CalculateObstaclesEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600595B token=0x600595B RVA=0x1F3DF00");
    }

    [Token(Token = "0x600595C")]
    [Address(RVA = "0x1F3E530", Offset = "0x1F3CF30", VA = "0x181F3E530")]
    private static bool IsHitsDifferent(Vector3 firstHit, Vector3 secondHit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600595C token=0x600595C RVA=0x1F3E530");
    }

    [Token(Token = "0x600595D")]
    [Address(RVA = "0x1F3E580", Offset = "0x1F3CF80", VA = "0x181F3E580")]
    public static void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600595D token=0x600595D RVA=0x1F3E580");
    }

    [Token(Token = "0x600595E")]
    [Address(RVA = "0x1F3E630", Offset = "0x1F3D030", VA = "0x181F3E630")]
    static SoundOcclusionObstacleChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600595E token=0x600595E RVA=0x1F3E630");
    }
}
