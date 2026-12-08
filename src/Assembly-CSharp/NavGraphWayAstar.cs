// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002B1")]
public class NavGraphWayAstar
{
    [Token(Token = "0x4000DD7")]
    [FieldOffset(Offset = "0x0")]
    private static int _nextSearchId;

    [Token(Token = "0x4000DD8")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<NavGraphEditorPoint> _path;

    [Token(Token = "0x4000DD9")]
    [FieldOffset(Offset = "0x18")]
    private NavGraphEditorPoint[] _arrayPath;

    [Token(Token = "0x4000DDA")]
    [FieldOffset(Offset = "0x20")]
    private float _distWay;

    [Token(Token = "0x4000DDB")]
    [FieldOffset(Offset = "0x28")]
    private readonly PriorityQueue<NavGraphEditorPoint> _queue;

    [Token(Token = "0x4000DDC")]
    [FieldOffset(Offset = "0x30")]
    private int _searchId;

    [Token(Token = "0x4000DDD")]
    [FieldOffset(Offset = "0x38")]
    private NavGraphEditorPoint _beginPoint;

    [Token(Token = "0x4000DDE")]
    [FieldOffset(Offset = "0x40")]
    private NavGraphEditorPoint _endPoint;

    [Token(Token = "0x6000FF8")]
    [Address(RVA = "0x22DC8F0", Offset = "0x22DB2F0", VA = "0x1822DC8F0")]
    public static void DrawWayGizmos(IPositionPoint[] way, int restrict = 900)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF8 token=0x6000FF8 RVA=0x22DC8F0");
    }

    [Token(Token = "0x6000FF9")]
    [Address(RVA = "0x22DCEC0", Offset = "0x22DB8C0", VA = "0x1822DCEC0")]
    private static int GetNextSearchId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FF9 token=0x6000FF9 RVA=0x22DCEC0");
    }

    [Token(Token = "0x6000FFA")]
    [Address(RVA = "0x22DCF10", Offset = "0x22DB910", VA = "0x1822DCF10")]
    public bool GetWayPoints(
        NavGraphEditorPoint beginPoint,
        NavGraphEditorPoint endPoint,
        out NavGraphEditorPoint[] wayOut,
        bool disableLogs = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FFA token=0x6000FFA RVA=0x22DCF10");
    }

    [Token(Token = "0x6000FFB")]
    [Address(RVA = "0x22DD540", Offset = "0x22DBF40", VA = "0x1822DD540")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FFB token=0x6000FFB RVA=0x22DD540");
    }

    [Token(Token = "0x6000FFC")]
    [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
    public float CalcDist()
    {
        // Reimplemented token=0x06000FFC nativeRVA=0x7D5CA0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._distWay;
    }

    [Token(Token = "0x6000FFD")]
    [Address(RVA = "0x22DD560", Offset = "0x22DBF60", VA = "0x1822DD560")]
    private NavGraphEditorPoint[] RestorePath(NavGraphEditorPoint lastNode, NavGraphEditorPoint firstNode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FFD token=0x6000FFD RVA=0x22DD560");
    }

    [Token(Token = "0x6000FFE")]
    [Address(RVA = "0x22DD860", Offset = "0x22DC260", VA = "0x1822DD860")]
    private float HeuristicFunction(NavGraphEditorPointWay node, Vector3 targetPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FFE token=0x6000FFE RVA=0x22DD860");
    }

    [Token(Token = "0x6000FFF")]
    [Address(RVA = "0x22DD960", Offset = "0x22DC360", VA = "0x1822DD960")]
    private float HeuristicFunction2(NavGraphEditorPointWay node, Vector3 targetPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FFF token=0x6000FFF RVA=0x22DD960");
    }

    [Token(Token = "0x6001000")]
    [Address(RVA = "0x22DDA70", Offset = "0x22DC470", VA = "0x1822DDA70")]
    private void SetWayLength(NavGraphEditorPoint neighbour, float length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001000 token=0x6001000 RVA=0x22DDA70");
    }

    [Token(Token = "0x6001001")]
    [Address(RVA = "0x22DDA90", Offset = "0x22DC490", VA = "0x1822DDA90")]
    private float GetWayLength(NavGraphEditorPoint currentNode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001001 token=0x6001001 RVA=0x22DDA90");
    }

    [Token(Token = "0x6001002")]
    [Address(RVA = "0x22DDAB0", Offset = "0x22DC4B0", VA = "0x1822DDAB0")]
    private bool IsVisited(NavGraphEditorPoint currentNode, int searchId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001002 token=0x6001002 RVA=0x22DDAB0");
    }

    [Token(Token = "0x6001003")]
    [Address(RVA = "0x22DDAD0", Offset = "0x22DC4D0", VA = "0x1822DDAD0")]
    private void MarkAsVisited(NavGraphEditorPoint currentNode, int searchId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001003 token=0x6001003 RVA=0x22DDAD0");
    }

    [Token(Token = "0x6001004")]
    [Address(RVA = "0x22DDAF0", Offset = "0x22DC4F0", VA = "0x1822DDAF0")]
    public NavGraphWayAstar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001004 token=0x6001004 RVA=0x22DDAF0");
    }
}
