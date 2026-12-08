// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000266")]
public class AILootPointsCluster
{
    [Token(Token = "0x4000C6F")]
    [FieldOffset(Offset = "0x10")]
    private List<AILootPoint> _lootPoints;

    [Token(Token = "0x4000C70")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private int _centralPointId;

    [Token(Token = "0x4000C71")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    private Vector3 _centerPosition;

    [Token(Token = "0x4000C72")]
    [FieldOffset(Offset = "0x28")]
    private Vector3 _pointsCoordSum;

    [Token(Token = "0x4000C73")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private bool CenterRebalanced__BackingField;

    [Token(Token = "0x4000C74")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private int _clusterId;

    [Token(Token = "0x4000C75")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _squareRadius;

    [Token(Token = "0x4000C76")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _radius;

    [Token(Token = "0x4000C77")]
    [FieldOffset(Offset = "0x44")]
    private float _evaluatedCostRuntime;

    [Token(Token = "0x4000C78")]
    [FieldOffset(Offset = "0x0")]
    private static int NextClusterId;

    [Token(Token = "0x4000C79")]
    private const float SEPARATE_CLUSTERS_Y_DIST = 6f;

    [Token(Token = "0x4000C7A")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool Inited__BackingField;

    [Token(Token = "0x4000C7B")]
    [FieldOffset(Offset = "0x49")]
    [CompilerGenerated]
    private bool Looted__BackingField;

    [Token(Token = "0x4000C7C")]
    [FieldOffset(Offset = "0x50")]
    private BotsGroup _reservedForGroup;

    [Token(Token = "0x4000C7D")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private int _connectionGroup;

    [Token(Token = "0x4000C7E")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private BotZone _botZone;

    [Token(Token = "0x170003AD")]
    public int CentralPointId
    {
        [Token(Token = "0x6000DDE")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x06000DDE nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._centralPointId;
        }
    }

    [Token(Token = "0x170003AE")]
    public Vector3 CenterPosition
    {
        [Token(Token = "0x6000DDF")]
        [Address(RVA = "0x1228DE0", Offset = "0x12277E0", VA = "0x181228DE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DDF token=0x6000DDF RVA=0x1228DE0"); }
    }

    [Token(Token = "0x170003AF")]
    public bool CenterRebalanced
    {
        [Token(Token = "0x6000DE0")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000DE0 nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CenterRebalanced__BackingField;
        }
        [Token(Token = "0x6000DE1")]
        [Address(RVA = "0xA1E650", Offset = "0xA1D050", VA = "0x180A1E650")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000DE1 nativeRVA=0xA1E650.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CenterRebalanced__BackingField = value;
        }
    }

    [Token(Token = "0x170003B0")]
    public int PointsCount
    {
        [Token(Token = "0x6000DE2")]
        [Address(RVA = "0x2159CF0", Offset = "0x21586F0", VA = "0x182159CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DE2 token=0x6000DE2 RVA=0x2159CF0"); }
    }

    [Token(Token = "0x170003B1")]
    public int ClusterId
    {
        [Token(Token = "0x6000DE3")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x06000DE3 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._clusterId;
        }
    }

    [Token(Token = "0x170003B2")]
    public float SquareRadius
    {
        [Token(Token = "0x6000DE4")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06000DE4 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._squareRadius;
        }
    }

    [Token(Token = "0x170003B3")]
    public float Radius
    {
        [Token(Token = "0x6000DE5")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06000DE5 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._radius;
        }
    }

    [Token(Token = "0x170003B4")]
    public float EvaluatedCostRuntime
    {
        [Token(Token = "0x6000DE6")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x06000DE6 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._evaluatedCostRuntime;
        }
    }

    [Token(Token = "0x170003B5")]
    public bool Inited
    {
        [Token(Token = "0x6000DE7")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000DE7 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Inited__BackingField;
        }
        [Token(Token = "0x6000DE8")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000DE8 nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Inited__BackingField = value;
        }
    }

    [Token(Token = "0x170003B6")]
    public bool Looted
    {
        [Token(Token = "0x6000DE9")]
        [Address(RVA = "0x181C230", Offset = "0x181AC30", VA = "0x18181C230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000DE9 nativeRVA=0x181C230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Looted__BackingField;
        }
        [Token(Token = "0x6000DEA")]
        [Address(RVA = "0x181C240", Offset = "0x181AC40", VA = "0x18181C240")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000DEA nativeRVA=0x181C240.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Looted__BackingField = value;
        }
    }

    [Token(Token = "0x170003B7")]
    public BotsGroup ReservedForGroup
    {
        [Token(Token = "0x6000DEB")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x06000DEB nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._reservedForGroup;
        }
    }

    [Token(Token = "0x170003B8")]
    public int ConnectionGroup
    {
        [Token(Token = "0x6000DEC")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        get
        {
            // Reimplemented token=0x06000DEC nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._connectionGroup;
        }
    }

    [Token(Token = "0x170003B9")]
    public BotZone BotZone
    {
        [Token(Token = "0x6000DED")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06000DED nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._botZone;
        }
    }

    [Token(Token = "0x6000DEE")]
    [Address(RVA = "0x2159D40", Offset = "0x2158740", VA = "0x182159D40")]
    public AILootPointsCluster(AILootPoint centralPoint, float radius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DEE token=0x6000DEE RVA=0x2159D40");
    }

    [Token(Token = "0x6000DEF")]
    [Address(RVA = "0x2159F70", Offset = "0x2158970", VA = "0x182159F70")]
    public AILootPointsCluster(int centralPointId, Vector3 centerPosition, float radius, int connectionGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DEF token=0x6000DEF RVA=0x2159F70");
    }

    [Token(Token = "0x6000DF0")]
    [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
    public void LinkToBotZone(BotZone botZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DF0 token=0x6000DF0 RVA=0x7227D0");
    }

    [Token(Token = "0x6000DF1")]
    [Address(RVA = "0x215A180", Offset = "0x2158B80", VA = "0x18215A180")]
    public void CollectActualSpawnedLoot(List<JsonLootItem> allLoot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DF1 token=0x6000DF1 RVA=0x215A180");
    }

    [Token(Token = "0x6000DF2")]
    [Address(RVA = "0x215A330", Offset = "0x2158D30", VA = "0x18215A330")]
    private float EvaluatePrice(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DF2 token=0x6000DF2 RVA=0x215A330");
    }

    [Token(Token = "0x6000DF3")]
    [Address(RVA = "0x215A440", Offset = "0x2158E40", VA = "0x18215A440")]
    public bool IsPointInClusterArea(AILootPoint pointToCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DF3 token=0x6000DF3 RVA=0x215A440");
    }

    [Token(Token = "0x6000DF4")]
    [Address(RVA = "0x215A550", Offset = "0x2158F50", VA = "0x18215A550")]
    public float Evaluate(IBotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DF4 token=0x6000DF4 RVA=0x215A550");
    }

    [Token(Token = "0x6000DF5")]
    [Address(RVA = "0x215A6B0", Offset = "0x21590B0", VA = "0x18215A6B0")]
    public int CalcRarityScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DF5 token=0x6000DF5 RVA=0x215A6B0");
    }

    [Token(Token = "0x6000DF6")]
    [Address(RVA = "0x215AA50", Offset = "0x2159450", VA = "0x18215AA50")]
    public void RebalanceCluster()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DF6 token=0x6000DF6 RVA=0x215AA50");
    }

    [Token(Token = "0x6000DF7")]
    [Address(RVA = "0x215AC90", Offset = "0x2159690", VA = "0x18215AC90")]
    public void MarkLooted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DF7 token=0x6000DF7 RVA=0x215AC90");
    }

    [Token(Token = "0x6000DF8")]
    [Address(RVA = "0x215ADE0", Offset = "0x21597E0", VA = "0x18215ADE0")]
    public void AddPoint(AILootPoint lootPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DF8 token=0x6000DF8 RVA=0x215ADE0");
    }

    [Token(Token = "0x6000DF9")]
    [Address(RVA = "0x215AFA0", Offset = "0x21599A0", VA = "0x18215AFA0")]
    public void ReserveForGroup(BotsGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DF9 token=0x6000DF9 RVA=0x215AFA0");
    }

    [Token(Token = "0x6000DFA")]
    [Address(RVA = "0x215B090", Offset = "0x2159A90", VA = "0x18215B090")]
    public bool CheckClusterInBossZone(BotsGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DFA token=0x6000DFA RVA=0x215B090");
    }

    [Token(Token = "0x6000DFB")]
    [Address(RVA = "0x215B470", Offset = "0x2159E70", VA = "0x18215B470")]
    public void DrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DFB token=0x6000DFB RVA=0x215B470");
    }
}
