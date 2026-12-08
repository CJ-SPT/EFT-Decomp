// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20002AA")]
public class NavGraphEditorPoint : IPositionPoint
{
    [NonSerialized]
    [Token(Token = "0x4000D97")]
    [FieldOffset(Offset = "0x10")]
    public HashSet<NavGraphEditorPoint> ClosestPointsAsPoints;

    [Token(Token = "0x4000D98")]
    [FieldOffset(Offset = "0x18")]
    public List<int> ClosestPointsWaysIds;

    [NonSerialized]
    [Token(Token = "0x4000D99")]
    [FieldOffset(Offset = "0x20")]
    public List<NavGraphEditorPointWay> ClosestPointsWaysArray;

    [NonSerialized]
    [Token(Token = "0x4000D9A")]
    [FieldOffset(Offset = "0x28")]
    public NavGraphEditorPointReachable Reachable;

    [Token(Token = "0x4000D9B")]
    [FieldOffset(Offset = "0x30")]
    public int Id;

    [Token(Token = "0x4000D9C")]
    [FieldOffset(Offset = "0x34")]
    public Vector3 _position;

    [NonSerialized]
    [Token(Token = "0x4000D9D")]
    [FieldOffset(Offset = "0x40")]
    public bool IsInited;

    [NonSerialized]
    [Token(Token = "0x4000D9E")]
    [FieldOffset(Offset = "0x44")]
    public float pathLength;

    [Token(Token = "0x4000D9F")]
    [FieldOffset(Offset = "0x48")]
    public int _coverId;

    [Token(Token = "0x4000DA0")]
    [FieldOffset(Offset = "0x50")]
    public NavGraphEditorPoint _parentPointSearchWay;

    [NonSerialized]
    [Token(Token = "0x4000DA1")]
    [FieldOffset(Offset = "0x58")]
    public int SearchWayId;

    [NonSerialized]
    [Token(Token = "0x4000DA2")]
    [FieldOffset(Offset = "0x5C")]
    public uint SearchCoverId;

    [NonSerialized]
    [Token(Token = "0x4000DA3")]
    [FieldOffset(Offset = "0x60")]
    private PatrolPoint PatrolPoint;

    [NonSerialized]
    [Token(Token = "0x4000DA4")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private GroupPoint CoverData__BackingField;

    [Token(Token = "0x4000DA5")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private NavGraphEditorPoint nodeFrom__BackingField;

    [Token(Token = "0x4000DA6")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private FloatNavGraphPoint FloatNavGraphPoint__BackingField;

    [Token(Token = "0x4000DA7")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private int ParentPointSearchWayId__BackingField;

    [Token(Token = "0x170003F9")]
    public GroupPoint CoverData
    {
        [Token(Token = "0x6000FA4")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000FA4 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CoverData__BackingField;
        }
        [Token(Token = "0x6000FA5")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA5 token=0x6000FA5 RVA=0x722840"); }
    }

    [Token(Token = "0x170003FA")]
    public int CoverDataId
    {
        [Token(Token = "0x6000FA6")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        get
        {
            // Reimplemented token=0x06000FA6 nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._coverId;
        }
    }

    [Token(Token = "0x170003FB")]
    public NavGraphEditorPoint nodeFrom
    {
        [Token(Token = "0x6000FA7")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000FA7 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.nodeFrom__BackingField;
        }
        [Token(Token = "0x6000FA8")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA8 token=0x6000FA8 RVA=0x7228A0"); }
    }

    [Token(Token = "0x170003FC")]
    public Vector3 Position
    {
        [Token(Token = "0x6000FA9")]
        [Address(RVA = "0xDC7250", Offset = "0xDC5C50", VA = "0x180DC7250", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA9 token=0x6000FA9 RVA=0xDC7250"); }
    }

    [Token(Token = "0x170003FD")]
    public bool HaveLinkedCover
    {
        [Token(Token = "0x6000FAA")]
        [Address(RVA = "0x145FDE0", Offset = "0x145E7E0", VA = "0x18145FDE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FAA token=0x6000FAA RVA=0x145FDE0"); }
    }

    [Token(Token = "0x170003FE")]
    public bool HaveCoverId
    {
        [Token(Token = "0x6000FAB")]
        [Address(RVA = "0x22D7400", Offset = "0x22D5E00", VA = "0x1822D7400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FAB token=0x6000FAB RVA=0x22D7400"); }
    }

    [Token(Token = "0x170003FF")]
    public bool HavePatrol
    {
        [Token(Token = "0x6000FAC")]
        [Address(RVA = "0x22D7410", Offset = "0x22D5E10", VA = "0x1822D7410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FAC token=0x6000FAC RVA=0x22D7410"); }
    }

    [Token(Token = "0x17000400")]
    public bool HaveData
    {
        [Token(Token = "0x6000FAD")]
        [Address(RVA = "0x22D74E0", Offset = "0x22D5EE0", VA = "0x1822D74E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FAD token=0x6000FAD RVA=0x22D74E0"); }
    }

    [Token(Token = "0x17000401")]
    public FloatNavGraphPoint FloatNavGraphPoint
    {
        [Token(Token = "0x6000FAE")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000FAE nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FloatNavGraphPoint__BackingField;
        }
        [Token(Token = "0x6000FAF")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FAF token=0x6000FAF RVA=0x722910"); }
    }

    [Token(Token = "0x17000402")]
    public NavGraphEditorPoint ParentPointSearchWay
    {
        [Token(Token = "0x6000FB0")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x06000FB0 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._parentPointSearchWay;
        }
        [Token(Token = "0x6000FB1")]
        [Address(RVA = "0x22D7510", Offset = "0x22D5F10", VA = "0x1822D7510")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB1 token=0x6000FB1 RVA=0x22D7510"); }
    }

    [Token(Token = "0x17000403")]
    public int ParentPointSearchWayId
    {
        [Token(Token = "0x6000FB4")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000FB4 nativeRVA=0xBAC3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ParentPointSearchWayId__BackingField;
        }
        [Token(Token = "0x6000FB5")]
        [Address(RVA = "0xBAC400", Offset = "0xBAAE00", VA = "0x180BAC400")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000FB5 nativeRVA=0xBAC400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ParentPointSearchWayId__BackingField = value;
        }
    }

    [Token(Token = "0x6000FA1")]
    [Address(RVA = "0x22D7060", Offset = "0x22D5A60", VA = "0x1822D7060")]
    public static NavGraphEditorPoint Create(
        Vector3 p,
        GroupPoint coverPoint,
        int id,
        NavGraphVoxel voxel,
        NavGraphContainer container,
        NavGraphEditorPointReachable reachable
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA1 token=0x6000FA1 RVA=0x22D7060");
    }

    [Token(Token = "0x6000FA2")]
    [Address(RVA = "0x22D71C0", Offset = "0x22D5BC0", VA = "0x1822D71C0")]
    public static NavGraphEditorPoint Create(
        Vector3 p,
        PatrolPoint pointToAdd,
        int id,
        NavGraphVoxel voxel,
        NavGraphContainer container,
        NavGraphEditorPointReachable reachable
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA2 token=0x6000FA2 RVA=0x22D71C0");
    }

    [Token(Token = "0x6000FA3")]
    [Address(RVA = "0x22D7310", Offset = "0x22D5D10", VA = "0x1822D7310")]
    public static NavGraphEditorPoint Create(
        Vector3 p,
        int id,
        NavGraphVoxel voxel,
        NavGraphContainer container,
        NavGraphEditorPointReachable reachable
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA3 token=0x6000FA3 RVA=0x22D7310");
    }

    [Token(Token = "0x6000FB2")]
    [Address(RVA = "0x22D75A0", Offset = "0x22D5FA0", VA = "0x1822D75A0")]
    public bool CanReach(NavGraphEditorPoint navGraphEditor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB2 token=0x6000FB2 RVA=0x22D75A0");
    }

    [Token(Token = "0x6000FB3")]
    [Address(RVA = "0x22D75D0", Offset = "0x22D5FD0", VA = "0x1822D75D0")]
    public static void ConnectPoints(NavGraphEditorPoint p1, NavGraphEditorPoint p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB3 token=0x6000FB3 RVA=0x22D75D0");
    }

    [Token(Token = "0x6000FB6")]
    [Address(RVA = "0x22D7A30", Offset = "0x22D6430", VA = "0x1822D7A30")]
    private NavGraphEditorPoint(Vector3 p, int id, NavGraphEditorPointReachable reachable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB6 token=0x6000FB6 RVA=0x22D7A30");
    }

    [Token(Token = "0x6000FB7")]
    [Address(RVA = "0x22D7CC0", Offset = "0x22D66C0", VA = "0x1822D7CC0")]
    public void SetCoverData(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB7 token=0x6000FB7 RVA=0x22D7CC0");
    }

    [Token(Token = "0x6000FB8")]
    [Address(RVA = "0x22D7D30", Offset = "0x22D6730", VA = "0x1822D7D30")]
    public void AddWay(NavGraphEditorPointWay p1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB8 token=0x6000FB8 RVA=0x22D7D30");
    }

    [Token(Token = "0x6000FB9")]
    [Address(RVA = "0x22D7DF0", Offset = "0x22D67F0", VA = "0x1822D7DF0")]
    public void Copy(NavGraphVoxel voxel, NavGraphContainer nContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB9 token=0x6000FB9 RVA=0x22D7DF0");
    }

    [Token(Token = "0x6000FBA")]
    [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
    private void SetPatrolData(PatrolPoint pointToAdd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FBA token=0x6000FBA RVA=0x7227D0");
    }
}
