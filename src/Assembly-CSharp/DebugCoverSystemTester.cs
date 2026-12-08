// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200021D")]
public class DebugCoverSystemTester : MonoBehaviour
{
    [Token(Token = "0x4000A1F")]
    [FieldOffset(Offset = "0x20")]
    public float MaxShootDist;

    [Token(Token = "0x4000A20")]
    [FieldOffset(Offset = "0x24")]
    public WildSpawnType WildSpawnType;

    [Token(Token = "0x4000A21")]
    [FieldOffset(Offset = "0x28")]
    public List<Transform> CarePos;

    [Token(Token = "0x4000A22")]
    [FieldOffset(Offset = "0x30")]
    public Transform ShotPos;

    [Token(Token = "0x4000A23")]
    [FieldOffset(Offset = "0x38")]
    public bool DrawLast;

    [Token(Token = "0x4000A24")]
    [FieldOffset(Offset = "0x3C")]
    public ESearchCoverEngine SearchToDraw;

    [Token(Token = "0x4000A25")]
    [FieldOffset(Offset = "0x40")]
    public bool UseLineCastToCover;

    [Token(Token = "0x4000A26")]
    [FieldOffset(Offset = "0x41")]
    public bool RefreshWayBlockerTester;

    [Token(Token = "0x4000A27")]
    [FieldOffset(Offset = "0x44")]
    public int StepConstrain;

    [Token(Token = "0x4000A28")]
    [FieldOffset(Offset = "0x48")]
    public float RadiusConstrain;

    [Token(Token = "0x4000A29")]
    [FieldOffset(Offset = "0x4C")]
    public CoverShootType ShootType;

    [Token(Token = "0x4000A2A")]
    [FieldOffset(Offset = "0x50")]
    private DebugCoverDataInfo CoverDataInfo;

    [Token(Token = "0x4000A2B")]
    [FieldOffset(Offset = "0x58")]
    private readonly Dictionary<ESearchCoverEngine, NavGraphFindDebug> LastSearch;

    [Token(Token = "0x6000BDC")]
    [Address(RVA = "0x1FE5E50", Offset = "0x1FE4850", VA = "0x181FE5E50")]
    public HashSet<Vector3> CarePositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BDC token=0x6000BDC RVA=0x1FE5E50");
    }

    [Token(Token = "0x6000BDD")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
    public EnemyInfo GetGoalEnemy()
    {
        // Reimplemented token=0x06000BDD nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6000BDE")]
    [Address(RVA = "0x1FE6100", Offset = "0x1FE4B00", VA = "0x181FE6100")]
    public void DoFind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BDE token=0x6000BDE RVA=0x1FE6100");
    }

    [Token(Token = "0x6000BDF")]
    [Address(RVA = "0x1FE6160", Offset = "0x1FE4B60", VA = "0x181FE6160")]
    public void PrintLastInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BDF token=0x6000BDF RVA=0x1FE6160");
    }

    [Token(Token = "0x6000BE0")]
    [Address(RVA = "0x1FE61E0", Offset = "0x1FE4BE0", VA = "0x181FE61E0")]
    private void OnSearchPoint(CustomNavigationPoint point, NavGraphFindDebug debug, ESearchCoverEngine coverengine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BE0 token=0x6000BE0 RVA=0x1FE61E0");
    }

    [Token(Token = "0x6000BE1")]
    [Address(RVA = "0x1FE62E0", Offset = "0x1FE4CE0", VA = "0x181FE62E0")]
    private void RefreshWayBlocker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BE1 token=0x6000BE1 RVA=0x1FE62E0");
    }

    [Token(Token = "0x6000BE2")]
    [Address(RVA = "0xC68500", Offset = "0xC66F00", VA = "0x180C68500")]
    private void DrawLastSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BE2 token=0x6000BE2 RVA=0xC68500");
    }

    [Token(Token = "0x6000BE3")]
    [Address(RVA = "0x1FE6560", Offset = "0x1FE4F60", VA = "0x181FE6560")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BE3 token=0x6000BE3 RVA=0x1FE6560");
    }

    [Token(Token = "0x6000BE4")]
    [Address(RVA = "0x1FE66E0", Offset = "0x1FE50E0", VA = "0x181FE66E0")]
    public DebugCoverSystemTester()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BE4 token=0x6000BE4 RVA=0x1FE66E0");
    }
}
