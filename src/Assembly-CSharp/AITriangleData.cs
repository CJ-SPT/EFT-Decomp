// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000273")]
public class AITriangleData : MonoBehaviour
{
    [Token(Token = "0x4000CA1")]
    [FieldOffset(Offset = "0x20")]
    public List<NavPoint> Points;

    [Token(Token = "0x4000CA2")]
    [FieldOffset(Offset = "0x28")]
    public List<NavTriangle> Triangles;

    [Token(Token = "0x4000CA3")]
    [FieldOffset(Offset = "0x30")]
    public List<NavEdge> Edge;

    [Token(Token = "0x4000CA4")]
    [FieldOffset(Offset = "0x38")]
    public TriangleCounters Counters;

    [NonSerialized]
    [Token(Token = "0x4000CA5")]
    [FieldOffset(Offset = "0x40")]
    public bool Restored;

    [NonSerialized]
    [Token(Token = "0x4000CA6")]
    [FieldOffset(Offset = "0x48")]
    public Dictionary<NavEdge, List<NavPoint>> ToCut;

    [Token(Token = "0x4000CA7")]
    [FieldOffset(Offset = "0x50")]
    public bool HaveExternalEdges;

    [Token(Token = "0x4000CA8")]
    [FieldOffset(Offset = "0x51")]
    public bool DrawPoints;

    [Token(Token = "0x4000CA9")]
    [FieldOffset(Offset = "0x52")]
    public bool DrawPointsWithEdges;

    [Token(Token = "0x4000CAA")]
    [FieldOffset(Offset = "0x53")]
    public bool DrawEdges;

    [Token(Token = "0x4000CAB")]
    [FieldOffset(Offset = "0x54")]
    public bool DrawTriags;

    [Token(Token = "0x4000CAC")]
    [FieldOffset(Offset = "0x55")]
    public bool DrawCounters;

    [Token(Token = "0x4000CAD")]
    [FieldOffset(Offset = "0x56")]
    public bool DrawWithIndex;

    [Token(Token = "0x4000CAE")]
    [FieldOffset(Offset = "0x58")]
    public int DistDraw;

    [Token(Token = "0x4000CAF")]
    [FieldOffset(Offset = "0x5C")]
    public int CountExternalEdges;

    [Token(Token = "0x4000CB0")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private int _idIndex;

    [Token(Token = "0x4000CB1")]
    [FieldOffset(Offset = "0x64")]
    public int wrongAddsToCutList;

    [Token(Token = "0x4000CB2")]
    [FieldOffset(Offset = "0x68")]
    public int goodAddsToCutList;

    [Token(Token = "0x4000CB3")]
    [FieldOffset(Offset = "0x70")]
    private Dictionary<int, NavPoint> _dcPoints;

    [Token(Token = "0x4000CB4")]
    [FieldOffset(Offset = "0x78")]
    private Dictionary<int, NavTriangle> _dcTriangles;

    [Token(Token = "0x4000CB5")]
    [FieldOffset(Offset = "0x80")]
    private Dictionary<int, NavEdge> _dcEdge;

    [Token(Token = "0x4000CB6")]
    [FieldOffset(Offset = "0x88")]
    private readonly Vector3 distDrawPoints;

    [Token(Token = "0x4000CB7")]
    [FieldOffset(Offset = "0x94")]
    private readonly Vector3 distDrawEdges;

    [Token(Token = "0x4000CB8")]
    [FieldOffset(Offset = "0xA0")]
    private readonly Vector3 distDrawTriags;

    [Token(Token = "0x4000CB9")]
    [FieldOffset(Offset = "0xAC")]
    private readonly Vector3 distDrawCounters;

    [Token(Token = "0x4000CBA")]
    [FieldOffset(Offset = "0xB8")]
    public float SizeToCutOff;

    [Token(Token = "0x4000CBB")]
    [FieldOffset(Offset = "0xC0")]
    public List<GameObject> ObjectsToDelete;

    [Token(Token = "0x170003BE")]
    public int LastUsedId
    {
        [Token(Token = "0x6000E27")]
        [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000")]
        get
        {
            // Reimplemented token=0x06000E27 nativeRVA=0x73A000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._idIndex;
        }
    }

    [Token(Token = "0x6000E28")]
    [Address(RVA = "0x215E6E0", Offset = "0x215D0E0", VA = "0x18215E6E0")]
    public int GetId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E28 token=0x6000E28 RVA=0x215E6E0");
    }

    [Token(Token = "0x6000E29")]
    [Address(RVA = "0x215E6F0", Offset = "0x215D0F0", VA = "0x18215E6F0")]
    public static AITriangleData CreateOrFind(bool withClear)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E29 token=0x6000E29 RVA=0x215E6F0");
    }

    [Token(Token = "0x6000E2A")]
    [Address(RVA = "0x215EA80", Offset = "0x215D480", VA = "0x18215EA80")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E2A token=0x6000E2A RVA=0x215EA80");
    }

    [Token(Token = "0x6000E2B")]
    [Address(RVA = "0x2160760", Offset = "0x215F160", VA = "0x182160760")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E2B token=0x6000E2B RVA=0x2160760");
    }

    [Token(Token = "0x6000E2C")]
    [Address(RVA = "0x2160980", Offset = "0x215F380", VA = "0x182160980")]
    public void SetDictionaries(
        Dictionary<int, NavPoint> dcPoints,
        Dictionary<int, NavEdge> dcEdge,
        Dictionary<int, NavTriangle> dcTriangles
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E2C token=0x6000E2C RVA=0x2160980");
    }

    [Token(Token = "0x6000E2D")]
    [Address(RVA = "0x2160AA0", Offset = "0x215F4A0", VA = "0x182160AA0")]
    public void DeleteTriangle(NavTriangle triagToDel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E2D token=0x6000E2D RVA=0x2160AA0");
    }

    [Token(Token = "0x6000E2E")]
    [Address(RVA = "0x2160D60", Offset = "0x215F760", VA = "0x182160D60")]
    public void AddTriag(NavTriangle trianlge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E2E token=0x6000E2E RVA=0x2160D60");
    }

    [Token(Token = "0x6000E2F")]
    [Address(RVA = "0x2160FD0", Offset = "0x215F9D0", VA = "0x182160FD0")]
    public NavPoint GetPointNew(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E2F token=0x6000E2F RVA=0x2160FD0");
    }

    [Token(Token = "0x6000E30")]
    [Address(RVA = "0x21610F0", Offset = "0x215FAF0", VA = "0x1821610F0")]
    public NavPoint GetPoint(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E30 token=0x6000E30 RVA=0x21610F0");
    }

    [Token(Token = "0x6000E31")]
    [Address(RVA = "0x21612B0", Offset = "0x215FCB0", VA = "0x1821612B0")]
    public NavEdge GetEdge(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E31 token=0x6000E31 RVA=0x21612B0");
    }

    [Token(Token = "0x6000E32")]
    [Address(RVA = "0x2161430", Offset = "0x215FE30", VA = "0x182161430")]
    public bool AddCut(PointAtCounter point, NavEdge edge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E32 token=0x6000E32 RVA=0x2161430");
    }

    [Token(Token = "0x6000E33")]
    [Address(RVA = "0x2161750", Offset = "0x2160150", VA = "0x182161750")]
    public void RemoveEdge(NavEdge navEgde)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E33 token=0x6000E33 RVA=0x2161750");
    }

    [Token(Token = "0x6000E34")]
    [Address(RVA = "0x2161840", Offset = "0x2160240", VA = "0x182161840")]
    public void AddEdgeExternal(NavEdge nEdge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E34 token=0x6000E34 RVA=0x2161840");
    }

    [Token(Token = "0x6000E35")]
    [Address(RVA = "0x21618F0", Offset = "0x21602F0", VA = "0x1821618F0")]
    public string EdgeDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E35 token=0x6000E35 RVA=0x21618F0");
    }

    [Token(Token = "0x6000E36")]
    [Address(RVA = "0x21619F0", Offset = "0x21603F0", VA = "0x1821619F0")]
    public int CalcZeroDistEdges()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E36 token=0x6000E36 RVA=0x21619F0");
    }

    [Token(Token = "0x6000E37")]
    [Address(RVA = "0x2161C80", Offset = "0x2160680", VA = "0x182161C80")]
    public void TryAddPoint(NavPoint p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E37 token=0x6000E37 RVA=0x2161C80");
    }

    [Token(Token = "0x6000E38")]
    [Address(RVA = "0x2161D60", Offset = "0x2160760", VA = "0x182161D60")]
    public AITriangleData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E38 token=0x6000E38 RVA=0x2161D60");
    }
}
