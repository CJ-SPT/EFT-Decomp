// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x2000515")]
public class BotMoveByMiddleGraph : BotData
{
    [Token(Token = "0x4001BEE")]
    private const float CornerMergeSqrEpsilon = 0.0001f;

    [Token(Token = "0x4001BEF")]
    private const float GoRoundEnemyRecalcMinInterval = 10f;

    [Token(Token = "0x4001BF0")]
    private const float SD_CLOSEST_TO_TARGET_POINT = 225f;

    [Token(Token = "0x4001BF1")]
    [FieldOffset(Offset = "0x18")]
    private readonly NavMeshPath _navPathScratch;

    [Token(Token = "0x4001BF2")]
    [FieldOffset(Offset = "0x20")]
    private bool _hasStoredSuccessfulGoRoundPath;

    [Token(Token = "0x4001BF3")]
    [FieldOffset(Offset = "0x28")]
    private BotMoveByMiddleGraphPathResult _storedGoRoundPath;

    [Token(Token = "0x4001BF4")]
    [FieldOffset(Offset = "0x60")]
    private int _storedEnemyNearestGraphPointId;

    [Token(Token = "0x4001BF5")]
    [FieldOffset(Offset = "0x64")]
    private float _lastGoRoundPathCalculatedTime;

    [Token(Token = "0x4001BF6")]
    [FieldOffset(Offset = "0x68")]
    private float _nextPossibelCalc;

    [Token(Token = "0x4001BF7")]
    [FieldOffset(Offset = "0x6C")]
    private bool _trackingGoRoundMoveActive;

    [Token(Token = "0x4001BF8")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private float LastGoRoundPathCompletedTime__BackingField;

    [Token(Token = "0x4001BF9")]
    [FieldOffset(Offset = "0x74")]
    [CompilerGenerated]
    private bool TotalyBlocked__BackingField;

    [Token(Token = "0x170005F8")]
    public float LastGoRoundPathCompletedTime
    {
        [Token(Token = "0x600259C")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600259C nativeRVA=0xA6F990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastGoRoundPathCompletedTime__BackingField;
        }
        [Token(Token = "0x600259D")]
        [Address(RVA = "0xFD3A80", Offset = "0xFD2480", VA = "0x180FD3A80")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600259D nativeRVA=0xFD3A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastGoRoundPathCompletedTime__BackingField = value;
        }
    }

    [Token(Token = "0x170005F9")]
    public bool IsTrackingGoRoundMove
    {
        [Token(Token = "0x600259F")]
        [Address(RVA = "0x8F0E80", Offset = "0x8EF880", VA = "0x1808F0E80")]
        get
        {
            // Reimplemented token=0x0600259F nativeRVA=0x8F0E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._trackingGoRoundMoveActive;
        }
    }

    [Token(Token = "0x170005FA")]
    public bool TotalyBlocked
    {
        [Token(Token = "0x60025A0")]
        [Address(RVA = "0x1271520", Offset = "0x126FF20", VA = "0x181271520")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060025A0 nativeRVA=0x1271520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TotalyBlocked__BackingField;
        }
        [Token(Token = "0x60025A1")]
        [Address(RVA = "0x1271530", Offset = "0x126FF30", VA = "0x181271530")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060025A1 nativeRVA=0x1271530.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TotalyBlocked__BackingField = value;
        }
    }

    [Token(Token = "0x600259E")]
    [Address(RVA = "0x1ABFDC0", Offset = "0x1ABE7C0", VA = "0x181ABFDC0")]
    public bool TryGetStoredSuccessfulGoRoundPath(out BotMoveByMiddleGraphPathResult path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600259E token=0x600259E RVA=0x1ABFDC0");
    }

    [Token(Token = "0x60025A2")]
    [Address(RVA = "0x1ABFE40", Offset = "0x1ABE840", VA = "0x181ABFE40")]
    public BotMoveByMiddleGraph(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025A2 token=0x60025A2 RVA=0x1ABFE40");
    }

    [Token(Token = "0x60025A3")]
    [Address(RVA = "0x1ABFF90", Offset = "0x1ABE990", VA = "0x181ABFF90")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025A3 token=0x60025A3 RVA=0x1ABFF90");
    }

    [Token(Token = "0x60025A4")]
    [Address(RVA = "0x1AC0150", Offset = "0x1ABEB50", VA = "0x181AC0150")]
    private bool HasAnyGraphVertexInBotConnectionGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025A4 token=0x60025A4 RVA=0x1AC0150");
    }

    [Token(Token = "0x60025A5")]
    [Address(RVA = "0x1AC0440", Offset = "0x1ABEE40", VA = "0x181AC0440")]
    public void TryGoRoundEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025A5 token=0x60025A5 RVA=0x1AC0440");
    }

    [Token(Token = "0x60025A6")]
    [Address(RVA = "0x1AC0930", Offset = "0x1ABF330", VA = "0x181AC0930")]
    public BotMoveByMiddleGraphPathResult GoToPoint(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025A6 token=0x60025A6 RVA=0x1AC0930");
    }

    [Token(Token = "0x60025A7")]
    [Address(RVA = "0x1AC1120", Offset = "0x1ABFB20", VA = "0x181AC1120")]
    private static MiddleGraphPoint FindNearestPointInConnectionGroup(
        IReadOnlyList<MiddleGraphPoint> points,
        Vector3 worldPosition,
        int connectionGroupId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025A7 token=0x60025A7 RVA=0x1AC1120");
    }

    [Token(Token = "0x60025A8")]
    [Address(RVA = "0x1AC13F0", Offset = "0x1ABFDF0", VA = "0x181AC13F0")]
    private bool TryAppendNavMeshSegment(Vector3 from, Vector3 to, List<Vector3> cornersAcc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025A8 token=0x60025A8 RVA=0x1AC13F0");
    }
}
