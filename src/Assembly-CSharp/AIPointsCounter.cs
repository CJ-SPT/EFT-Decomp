// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.EnvironmentEffect;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200011A")]
public class AIPointsCounter
{
    [Token(Token = "0x40006B7")]
    public const float POSSIBLE_TOTAL_ANG = 35f;

    [Token(Token = "0x40006B8")]
    private const float MIN_SEGMENT_LENGHT_TO_ADD_INSIDE = 0.4f;

    [Token(Token = "0x40006B9")]
    private const float MIN_SEGMENT_LENGHT_TO_ADD_OUTSIDE = 1.4f;

    [Token(Token = "0x40006BA")]
    private const int SEGMENTS_TO_ADD_ANYWAY = 1;

    [Token(Token = "0x40006BB")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private List<NavEdge> _edges;

    [Token(Token = "0x40006BC")]
    [FieldOffset(Offset = "0x18")]
    public bool IsAlwaysGood;

    [Token(Token = "0x40006BD")]
    [FieldOffset(Offset = "0x20")]
    private AITriangleData _triangle;

    [Token(Token = "0x40006BE")]
    [FieldOffset(Offset = "0x28")]
    public int CorePointId;

    [Token(Token = "0x170001F7")]
    public int EdgeCount
    {
        [Token(Token = "0x6000748")]
        [Address(RVA = "0x1712260", Offset = "0x1710C60", VA = "0x181712260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000748 token=0x6000748 RVA=0x1712260"); }
    }

    [Token(Token = "0x6000749")]
    [Address(RVA = "0x17122B0", Offset = "0x1710CB0", VA = "0x1817122B0")]
    public AIPointsCounter(AITriangleData triangle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000749 token=0x6000749 RVA=0x17122B0");
    }

    [Token(Token = "0x600074A")]
    [Address(RVA = "0x17123D0", Offset = "0x1710DD0", VA = "0x1817123D0")]
    public void Add(NavEdge edge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600074A token=0x600074A RVA=0x17123D0");
    }

    [Token(Token = "0x600074B")]
    [Address(RVA = "0x1712430", Offset = "0x1710E30", VA = "0x181712430")]
    public List<AISegmentGroup> CalculateSegments(List<IndoorTrigger> allTriggers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600074B token=0x600074B RVA=0x1712430");
    }

    [Token(Token = "0x600074C")]
    [Address(RVA = "0x1712E90", Offset = "0x1711890", VA = "0x181712E90")]
    private bool IsInside(List<IndoorTrigger> allTriggers, Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600074C token=0x600074C RVA=0x1712E90");
    }

    [Token(Token = "0x600074D")]
    [Address(RVA = "0x17130F0", Offset = "0x1711AF0", VA = "0x1817130F0")]
    private int SortSegments(AIPointsCounterSegment x, AIPointsCounterSegment y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600074D token=0x600074D RVA=0x17130F0");
    }

    [Token(Token = "0x600074E")]
    [Address(RVA = "0x1713130", Offset = "0x1711B30", VA = "0x181713130")]
    private Dictionary<int, AISegmentGroup> ConnectToGroups(List<PairSegmentsWithAng> pairs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600074E token=0x600074E RVA=0x1713130");
    }

    [Token(Token = "0x600074F")]
    [Address(RVA = "0x17135B0", Offset = "0x1711FB0", VA = "0x1817135B0")]
    private int SortByAng(PairSegmentsWithAng x, PairSegmentsWithAng y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600074F token=0x600074F RVA=0x17135B0");
    }

    [Token(Token = "0x6000750")]
    [Address(RVA = "0x17135F0", Offset = "0x1711FF0", VA = "0x1817135F0")]
    public void DebugDrawCounter(float duration = 10f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000750 token=0x6000750 RVA=0x17135F0");
    }

    [Token(Token = "0x6000751")]
    [Address(RVA = "0x1713970", Offset = "0x1712370", VA = "0x181713970")]
    public Vector3 GetCenterPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000751 token=0x6000751 RVA=0x1713970");
    }

    [Token(Token = "0x6000752")]
    [Address(RVA = "0x1713C20", Offset = "0x1712620", VA = "0x181713C20")]
    public NavPoint RandomPointFirst()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000752 token=0x6000752 RVA=0x1713C20");
    }

    [Token(Token = "0x6000753")]
    [Address(RVA = "0x1713C70", Offset = "0x1712670", VA = "0x181713C70")]
    public void SetCorePoint(AICorePoint holderTestObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000753 token=0x6000753 RVA=0x1713C70");
    }
}
