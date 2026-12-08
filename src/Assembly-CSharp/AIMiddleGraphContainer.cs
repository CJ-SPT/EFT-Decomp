// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200028F")]
public class AIMiddleGraphContainer : MonoBehaviour
{
    [Token(Token = "0x4000D1F")]
    [FieldOffset(Offset = "0x20")]
    public float PathOptimizationMaxPathVsDirectRatio;

    [Token(Token = "0x4000D20")]
    [FieldOffset(Offset = "0x24")]
    public bool UsePathOptimizationMaxPathVsDirectRatio;

    [Token(Token = "0x4000D21")]
    [FieldOffset(Offset = "0x28")]
    public float MaxNavMeshPathVsDirectRatio;

    [Token(Token = "0x4000D22")]
    [FieldOffset(Offset = "0x2C")]
    public bool UseMaxNavMeshPathVsDirectRatio;

    [Token(Token = "0x4000D23")]
    [FieldOffset(Offset = "0x2D")]
    public bool RequireNavMeshPath;

    [Token(Token = "0x4000D24")]
    [FieldOffset(Offset = "0x2E")]
    public bool CheckEdgeSegmentIntersectionXZ;

    [Token(Token = "0x4000D25")]
    [FieldOffset(Offset = "0x2F")]
    public bool UseMaxConnectionsPerPoint;

    [Token(Token = "0x4000D26")]
    [FieldOffset(Offset = "0x30")]
    [Min(1f)]
    public int MaxConnectionsPerPoint;

    [Token(Token = "0x4000D27")]
    [FieldOffset(Offset = "0x34")]
    public float EdgeIntersectionYGapIgnorePlanarThreshold;

    [Token(Token = "0x4000D28")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool _drawGraphInScene;

    [Token(Token = "0x4000D29")]
    [FieldOffset(Offset = "0x39")]
    [SerializeField]
    private bool _drawNodes;

    [Token(Token = "0x4000D2A")]
    [FieldOffset(Offset = "0x3A")]
    [SerializeField]
    private bool _drawEdges;

    [Token(Token = "0x4000D2B")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Min(0.1f)]
    private float _drawGraphRange;

    [Token(Token = "0x4000D2C")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private bool _useSceneCameraForCulling;

    [Token(Token = "0x4000D2D")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [HideInInspector]
    private List<Vector3> _savedPositions;

    [Token(Token = "0x4000D2E")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [HideInInspector]
    private List<MiddleGraphStoredEdge> _savedEdges;

    [Token(Token = "0x4000D2F")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [HideInInspector]
    private List<int> _savedCorePointIds;

    [Token(Token = "0x4000D30")]
    [FieldOffset(Offset = "0x60")]
    private readonly List<MiddleGraphPoint> _points;

    [Token(Token = "0x4000D31")]
    [FieldOffset(Offset = "0x68")]
    private readonly List<MiddleGraphWay> _ways;

    [Token(Token = "0x4000D32")]
    [FieldOffset(Offset = "0x70")]
    private bool _runtimeGraphDirty;

    [Token(Token = "0x170003D2")]
    internal List<MiddleGraphPoint> MiddleGraphPoints
    {
        [Token(Token = "0x6000ED0")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06000ED0 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._points;
        }
    }

    [Token(Token = "0x170003D3")]
    internal List<MiddleGraphWay> MiddleGraphWays
    {
        [Token(Token = "0x6000ED1")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06000ED1 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ways;
        }
    }

    [Token(Token = "0x170003D4")]
    public IReadOnlyList<MiddleGraphPoint> Points
    {
        [Token(Token = "0x6000ED2")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ED2 token=0x6000ED2 RVA=0x7227C0"); }
    }

    [Token(Token = "0x170003D5")]
    public IReadOnlyList<MiddleGraphWay> Ways
    {
        [Token(Token = "0x6000ED3")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ED3 token=0x6000ED3 RVA=0x722830"); }
    }

    [Token(Token = "0x170003D6")]
    public bool DrawGraphInScene
    {
        [Token(Token = "0x6000ED4")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70")]
        get
        {
            // Reimplemented token=0x06000ED4 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._drawGraphInScene;
        }
        [Token(Token = "0x6000ED5")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80")]
        set
        {
            // Reimplemented token=0x06000ED5 nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._drawGraphInScene = value;
        }
    }

    [Token(Token = "0x170003D7")]
    public bool DrawNodes
    {
        [Token(Token = "0x6000ED6")]
        [Address(RVA = "0x1AAF3F0", Offset = "0x1AADDF0", VA = "0x181AAF3F0")]
        get
        {
            // Reimplemented token=0x06000ED6 nativeRVA=0x1AAF3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._drawNodes;
        }
        [Token(Token = "0x6000ED7")]
        [Address(RVA = "0x1AAF400", Offset = "0x1AADE00", VA = "0x181AAF400")]
        set
        {
            // Reimplemented token=0x06000ED7 nativeRVA=0x1AAF400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._drawNodes = value;
        }
    }

    [Token(Token = "0x170003D8")]
    public bool DrawEdges
    {
        [Token(Token = "0x6000ED8")]
        [Address(RVA = "0x1AAF410", Offset = "0x1AADE10", VA = "0x181AAF410")]
        get
        {
            // Reimplemented token=0x06000ED8 nativeRVA=0x1AAF410.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._drawEdges;
        }
        [Token(Token = "0x6000ED9")]
        [Address(RVA = "0x1AAF420", Offset = "0x1AADE20", VA = "0x181AAF420")]
        set
        {
            // Reimplemented token=0x06000ED9 nativeRVA=0x1AAF420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._drawEdges = value;
        }
    }

    [Token(Token = "0x170003D9")]
    public float DrawGraphRange
    {
        [Token(Token = "0x6000EDA")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06000EDA nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._drawGraphRange;
        }
        [Token(Token = "0x6000EDB")]
        [Address(RVA = "0x22BEF90", Offset = "0x22BD990", VA = "0x1822BEF90")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EDB token=0x6000EDB RVA=0x22BEF90"); }
    }

    [Token(Token = "0x170003DA")]
    public bool UseSceneCameraForCulling
    {
        [Token(Token = "0x6000EDC")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        get
        {
            // Reimplemented token=0x06000EDC nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._useSceneCameraForCulling;
        }
        [Token(Token = "0x6000EDD")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        set
        {
            // Reimplemented token=0x06000EDD nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._useSceneCameraForCulling = value;
        }
    }

    [Token(Token = "0x170003DB")]
    public IReadOnlyList<Vector3> SavedPositions
    {
        [Token(Token = "0x6000EDE")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EDE token=0x6000EDE RVA=0x718780"); }
    }

    [Token(Token = "0x170003DC")]
    public IReadOnlyList<MiddleGraphStoredEdge> SavedEdges
    {
        [Token(Token = "0x6000EDF")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EDF token=0x6000EDF RVA=0x7226E0"); }
    }

    [Token(Token = "0x170003DD")]
    public IReadOnlyList<int> SavedCorePointIds
    {
        [Token(Token = "0x6000EE0")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EE0 token=0x6000EE0 RVA=0x722750"); }
    }

    [Token(Token = "0x6000EE1")]
    [Address(RVA = "0x12B1340", Offset = "0x12AFD40", VA = "0x1812B1340")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EE1 token=0x6000EE1 RVA=0x12B1340");
    }

    [Token(Token = "0x6000EE2")]
    [Address(RVA = "0x22BEFB0", Offset = "0x22BD9B0", VA = "0x1822BEFB0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EE2 token=0x6000EE2 RVA=0x22BEFB0");
    }

    [Token(Token = "0x6000EE3")]
    [Address(RVA = "0x22BF0C0", Offset = "0x22BDAC0", VA = "0x1822BF0C0")]
    internal void MarkRuntimeGraphClean()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EE3 token=0x6000EE3 RVA=0x22BF0C0");
    }

    [Token(Token = "0x6000EE4")]
    [Address(RVA = "0x22BF0D0", Offset = "0x22BDAD0", VA = "0x1822BF0D0")]
    public void EnsureRuntimeGraphLoaded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EE4 token=0x6000EE4 RVA=0x22BF0D0");
    }

    [Token(Token = "0x6000EE5")]
    [Address(RVA = "0x22BF1D0", Offset = "0x22BDBD0", VA = "0x1822BF1D0")]
    public void CollectPointForGraph()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EE5 token=0x6000EE5 RVA=0x22BF1D0");
    }

    [Token(Token = "0x6000EE6")]
    [Address(RVA = "0x22BF380", Offset = "0x22BDD80", VA = "0x1822BF380")]
    public void BuildFromIncomePoints(IReadOnlyList<IMiddleGraphPointIncome> incomes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EE6 token=0x6000EE6 RVA=0x22BF380");
    }

    [Token(Token = "0x6000EE7")]
    [Address(RVA = "0x22BF390", Offset = "0x22BDD90", VA = "0x1822BF390")]
    public void PersistGraphToSerialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EE7 token=0x6000EE7 RVA=0x22BF390");
    }

    [Token(Token = "0x6000EE8")]
    [Address(RVA = "0x22BF7D0", Offset = "0x22BE1D0", VA = "0x1822BF7D0")]
    private void RebuildRuntimeFromSerialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EE8 token=0x6000EE8 RVA=0x22BF7D0");
    }

    [Token(Token = "0x6000EE9")]
    [Address(RVA = "0x22BFC50", Offset = "0x22BE650", VA = "0x1822BFC50")]
    private void BindCorePointsResolvedFromIds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EE9 token=0x6000EE9 RVA=0x22BFC50");
    }

    [Token(Token = "0x6000EEA")]
    [Address(RVA = "0x22BFDC0", Offset = "0x22BE7C0", VA = "0x1822BFDC0")]
    private void AddBidirectionalEdge(MiddleGraphPoint a, MiddleGraphPoint b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EEA token=0x6000EEA RVA=0x22BFDC0");
    }

    [Token(Token = "0x6000EEB")]
    [Address(RVA = "0x22C00C0", Offset = "0x22BEAC0", VA = "0x1822C00C0")]
    private static bool HasDirectEdge(MiddleGraphPoint a, MiddleGraphPoint b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EEB token=0x6000EEB RVA=0x22C00C0");
    }

    [Token(Token = "0x6000EEC")]
    [Address(RVA = "0x22C0270", Offset = "0x22BEC70", VA = "0x1822C0270")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EEC token=0x6000EEC RVA=0x22C0270");
    }

    [Token(Token = "0x6000EED")]
    [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0")]
    private Vector3 GetGizmoCullOrigin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EED token=0x6000EED RVA=0x11FD4B0");
    }

    [Token(Token = "0x6000EEE")]
    [Address(RVA = "0x22C09A0", Offset = "0x22BF3A0", VA = "0x1822C09A0")]
    private static bool EdgeWithinRange(Vector3 a, Vector3 b, Vector3 origin, float rangeSq)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EEE token=0x6000EEE RVA=0x22C09A0");
    }

    [Token(Token = "0x6000EEF")]
    [Address(RVA = "0x22C0BB0", Offset = "0x22BF5B0", VA = "0x1822C0BB0")]
    private static Vector3 ClosestPointOnSegment(Vector3 p, Vector3 a, Vector3 b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EEF token=0x6000EEF RVA=0x22C0BB0");
    }

    [Token(Token = "0x6000EF0")]
    [Address(RVA = "0x22C0CD0", Offset = "0x22BF6D0", VA = "0x1822C0CD0")]
    public AIMiddleGraphContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EF0 token=0x6000EF0 RVA=0x22C0CD0");
    }
}
