// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000118")]
public class AISegmentGroup
{
    [Serializable]
    [Token(Token = "0x2000119")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40006B5")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40006B6")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AIPointsCounterSegment, float> _003C_003E9__13_0;

        [Token(Token = "0x6000745")]
        [Address(RVA = "0x17121A0", Offset = "0x1710BA0", VA = "0x1817121A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000745 token=0x6000745 RVA=0x17121A0");
        }

        [Token(Token = "0x6000746")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000746 token=0x6000746 RVA=0x6C2000");
        }

        [Token(Token = "0x6000747")]
        [Address(RVA = "0x1712240", Offset = "0x1710C40", VA = "0x181712240")]
        internal float _003CGetTotalDist_003Eb__13_0(AIPointsCounterSegment x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000747 token=0x6000747 RVA=0x1712240");
        }
    }

    [Token(Token = "0x40006B0")]
    [FieldOffset(Offset = "0x10")]
    private AIPointsCounter Parent;

    [Token(Token = "0x40006B1")]
    [FieldOffset(Offset = "0x18")]
    public int Id;

    [Token(Token = "0x40006B2")]
    [FieldOffset(Offset = "0x1C")]
    public float collectedAng;

    [Token(Token = "0x40006B3")]
    [FieldOffset(Offset = "0x20")]
    public List<AIPointsCounterSegment> Segments;

    [Token(Token = "0x40006B4")]
    [FieldOffset(Offset = "0x28")]
    private Dictionary<NavPoint, List<AIPointsCounterSegment>> _pointsSegments;

    [Token(Token = "0x170001F6")]
    public int Count
    {
        [Token(Token = "0x600073D")]
        [Address(RVA = "0x1711610", Offset = "0x1710010", VA = "0x181711610")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600073D token=0x600073D RVA=0x1711610"); }
    }

    [Token(Token = "0x600073C")]
    [Address(RVA = "0x1711440", Offset = "0x170FE40", VA = "0x181711440")]
    public AISegmentGroup(int id, AIPointsCounter parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600073C token=0x600073C RVA=0x1711440");
    }

    [Token(Token = "0x600073E")]
    [Address(RVA = "0x1711660", Offset = "0x1710060", VA = "0x181711660")]
    public bool TryAdd(PairSegmentsWithAng pair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600073E token=0x600073E RVA=0x1711660");
    }

    [Token(Token = "0x600073F")]
    [Address(RVA = "0x17116E0", Offset = "0x17100E0", VA = "0x1817116E0")]
    public bool TryAdd(AIPointsCounterSegment s1, float ang)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600073F token=0x600073F RVA=0x17116E0");
    }

    [Token(Token = "0x6000740")]
    [Address(RVA = "0x1711730", Offset = "0x1710130", VA = "0x181711730")]
    public List<PointWithSegment> GetBorderPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000740 token=0x6000740 RVA=0x1711730");
    }

    [Token(Token = "0x6000741")]
    [Address(RVA = "0x17119F0", Offset = "0x17103F0", VA = "0x1817119F0")]
    public PointWithSegment GetNextPoint(PointWithSegment prev)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000741 token=0x6000741 RVA=0x17119F0");
    }

    [Token(Token = "0x6000742")]
    [Address(RVA = "0x1711C30", Offset = "0x1710630", VA = "0x181711C30")]
    private void AddSegment(AIPointsCounterSegment segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000742 token=0x6000742 RVA=0x1711C30");
    }

    [Token(Token = "0x6000743")]
    [Address(RVA = "0x1711E20", Offset = "0x1710820", VA = "0x181711E20")]
    public float GetTotalDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000743 token=0x6000743 RVA=0x1711E20");
    }

    [Token(Token = "0x6000744")]
    [Address(RVA = "0x1711FB0", Offset = "0x17109B0", VA = "0x181711FB0")]
    public void DebugDraw(float up)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000744 token=0x6000744 RVA=0x1711FB0");
    }
}
