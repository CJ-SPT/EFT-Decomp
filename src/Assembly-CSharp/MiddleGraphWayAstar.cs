// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200029D")]
public class MiddleGraphWayAstar
{
    [Token(Token = "0x4000D57")]
    private const float PENALTY = 100f;

    [Token(Token = "0x4000D58")]
    [FieldOffset(Offset = "0x0")]
    private static int _nextSearchId;

    [Token(Token = "0x4000D59")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<MiddleGraphPoint> _path;

    [Token(Token = "0x4000D5A")]
    [FieldOffset(Offset = "0x18")]
    private readonly PriorityQueue<MiddleGraphPoint> _queue;

    [Token(Token = "0x4000D5B")]
    [FieldOffset(Offset = "0x20")]
    private int _searchId;

    [Token(Token = "0x6000F3C")]
    [Address(RVA = "0x22C9360", Offset = "0x22C7D60", VA = "0x1822C9360")]
    private static int GetNextSearchId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F3C token=0x6000F3C RVA=0x22C9360");
    }

    [Token(Token = "0x6000F3D")]
    [Address(RVA = "0x22C93B0", Offset = "0x22C7DB0", VA = "0x1822C93B0")]
    public bool GetWayPoints(
        MiddleGraphPoint beginPoint,
        MiddleGraphPoint endPoint,
        out MiddleGraphPoint[] wayOut,
        bool disableLogs = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F3D token=0x6000F3D RVA=0x22C93B0");
    }

    [Token(Token = "0x6000F3E")]
    [Address(RVA = "0x22C9A90", Offset = "0x22C8490", VA = "0x1822C9A90")]
    public bool GetWayPointsPenalizingExistingPath(
        MiddleGraphPoint beginPoint,
        MiddleGraphPoint endPoint,
        IReadOnlyList<IMiddleGraphPoint> existingPathPoints,
        out MiddleGraphPoint[] wayOut,
        bool disableLogs = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F3E token=0x6000F3E RVA=0x22C9A90");
    }

    [Token(Token = "0x6000F3F")]
    [Address(RVA = "0x22C9EB0", Offset = "0x22C88B0", VA = "0x1822C9EB0")]
    public static bool TryCollectWaysAlongPath(IReadOnlyList<IMiddleGraphPoint> pathPoints, out List<MiddleGraphWay> waysOut)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F3F token=0x6000F3F RVA=0x22C9EB0");
    }

    [Token(Token = "0x6000F40")]
    [Address(RVA = "0x22CA1A0", Offset = "0x22C8BA0", VA = "0x1822CA1A0")]
    private static bool TryFindOutgoingWay(MiddleGraphPoint from, MiddleGraphPoint to, out MiddleGraphWay way)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F40 token=0x6000F40 RVA=0x22CA1A0");
    }

    [Token(Token = "0x6000F41")]
    [Address(RVA = "0x22CA2E0", Offset = "0x22C8CE0", VA = "0x1822CA2E0")]
    private static void ApplyPenalty(IReadOnlyList<MiddleGraphWay> pathWays, HashSet<MiddleGraphWay> penalized)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F41 token=0x6000F41 RVA=0x22CA2E0");
    }

    [Token(Token = "0x6000F42")]
    [Address(RVA = "0x22CA530", Offset = "0x22C8F30", VA = "0x1822CA530")]
    private static void ApplyPenaltyToEdge(MiddleGraphWay way, HashSet<MiddleGraphWay> penalized)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F42 token=0x6000F42 RVA=0x22CA530");
    }

    [Token(Token = "0x6000F43")]
    [Address(RVA = "0x22CA610", Offset = "0x22C9010", VA = "0x1822CA610")]
    private static void RestoreCosts(HashSet<MiddleGraphWay> penalized)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F43 token=0x6000F43 RVA=0x22CA610");
    }

    [Token(Token = "0x6000F44")]
    [Address(RVA = "0x22CA770", Offset = "0x22C9170", VA = "0x1822CA770")]
    private static float HeuristicDistance(Vector3 from, Vector3 goal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F44 token=0x6000F44 RVA=0x22CA770");
    }

    [Token(Token = "0x6000F45")]
    [Address(RVA = "0x22CA850", Offset = "0x22C9250", VA = "0x1822CA850")]
    private static float GetAStarG(MiddleGraphPoint node, int searchGen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F45 token=0x6000F45 RVA=0x22CA850");
    }

    [Token(Token = "0x6000F46")]
    [Address(RVA = "0x22CA880", Offset = "0x22C9280", VA = "0x1822CA880")]
    private MiddleGraphPoint[] RestorePath(MiddleGraphPoint lastNode, MiddleGraphPoint firstNode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F46 token=0x6000F46 RVA=0x22CA880");
    }

    [Token(Token = "0x6000F47")]
    [Address(RVA = "0x22CAA00", Offset = "0x22C9400", VA = "0x1822CAA00")]
    public static void DrawWayGizmos(IReadOnlyList<IMiddleGraphPointIncome> way, int restrict = 900)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F47 token=0x6000F47 RVA=0x22CAA00");
    }

    [Token(Token = "0x6000F48")]
    [Address(RVA = "0x22CAF70", Offset = "0x22C9970", VA = "0x1822CAF70")]
    public MiddleGraphWayAstar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F48 token=0x6000F48 RVA=0x22CAF70");
    }
}
