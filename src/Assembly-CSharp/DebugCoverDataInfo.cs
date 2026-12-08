// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x200021B")]
public class DebugCoverDataInfo : ICoverSearchBot, ICoversData
{
    [Token(Token = "0x4000A0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public DebugCoverSystemTester Tester;

    [Token(Token = "0x4000A0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public CustomNavigationPoint[] _coverPoints;

    [Token(Token = "0x4000A0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public CustomNavigationPoint[] _ambushPoints;

    [Token(Token = "0x4000A0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public CustomNavigationPoint[] _bushPoints;

    [Token(Token = "0x4000A0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public CustomNavigationPoint[] _allPoints;

    [Token(Token = "0x4000A0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public CustomNavigationPoint[] _allPointsWithBush;

    [Token(Token = "0x4000A10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private NavGraphContainer _container;

    [Token(Token = "0x4000A11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private DebugCoverFindGraphSearchData _lastDebug;

    [Token(Token = "0x4000A12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private WildSpawnType Type__BackingField;

    [Token(Token = "0x4000A13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private BotSettingsComponents Settings__BackingField;

    [Token(Token = "0x4000A14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private LayerMask LookSensorMask__BackingField;

    [Token(Token = "0x4000A15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly CustomNavigationPoint LastCover__BackingField;

    [Token(Token = "0x4000A16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly int ConnectionGroupId__BackingField;

    [Token(Token = "0x4000A17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private readonly CustomNavigationPoint LastCustomNavigationPoint__BackingField;

    [Token(Token = "0x170002BE")]
    public WildSpawnType Type
    {
        [Token(Token = "0x6000BAD")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000BAD nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Type__BackingField;
        }
        [Token(Token = "0x6000BAE")]
        [Address(RVA = "0x8F0E30", Offset = "0x8EF830", VA = "0x1808F0E30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000BAE nativeRVA=0x8F0E30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Type__BackingField = value;
        }
    }

    [Token(Token = "0x170002BF")]
    public Vector3 Position
    {
        [Token(Token = "0x6000BAF")]
        [Address(RVA = "0x1FE5520", Offset = "0x1FE3F20", VA = "0x181FE5520", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BAF token=0x6000BAF RVA=0x1FE5520"); }
    }

    [Token(Token = "0x170002C0")]
    public bool GetTrulyDist
    {
        [Token(Token = "0x6000BB0")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        get
        {
            // Reimplemented token=0x06000BB0 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170002C1")]
    public bool Protecting
    {
        [Token(Token = "0x6000BB1")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        get
        {
            // Reimplemented token=0x06000BB1 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170002C2")]
    public EnemyInfo GoalEnemy
    {
        [Token(Token = "0x6000BB2")]
        [Address(RVA = "0x1FE5610", Offset = "0x1FE4010", VA = "0x181FE5610", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BB2 token=0x6000BB2 RVA=0x1FE5610"); }
    }

    [Token(Token = "0x170002C3")]
    public BotSettingsComponents Settings
    {
        [Token(Token = "0x6000BB3")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000BB3 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Settings__BackingField;
        }
        [Token(Token = "0x6000BB4")]
        [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BB4 token=0x6000BB4 RVA=0x722760"); }
    }

    [Token(Token = "0x170002C4")]
    public IBossToFollow BossToFollow
    {
        [Token(Token = "0x6000BB5")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "8")]
        get
        {
            // Reimplemented token=0x06000BB5 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170002C5")]
    public ICoversData Covers
    {
        [Token(Token = "0x6000BB6")]
        [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BB6 token=0x6000BB6 RVA=0xCE87D0"); }
    }

    [Token(Token = "0x170002C6")]
    public int Id
    {
        [Token(Token = "0x6000BB7")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "10")]
        get
        {
            // Reimplemented token=0x06000BB7 nativeRVA=0xB5B000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 1;
        }
    }

    [Token(Token = "0x170002C7")]
    public bool IsDamaged
    {
        [Token(Token = "0x6000BB8")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x06000BB8 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170002C8")]
    public BotGrenadeController BotGrenadeController
    {
        [Token(Token = "0x6000BB9")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "12")]
        get
        {
            // Reimplemented token=0x06000BB9 nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170002C9")]
    public LayerMask LookSensorMask
    {
        [Token(Token = "0x6000BBA")]
        [Address(RVA = "0x73A000", Offset = "0x738A00", VA = "0x18073A000", Slot = "13")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BBA token=0x6000BBA RVA=0x73A000"); }
        [Token(Token = "0x6000BBB")]
        [Address(RVA = "0x1648390", Offset = "0x1646D90", VA = "0x181648390")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BBB token=0x6000BBB RVA=0x1648390"); }
    }

    [Token(Token = "0x170002CA")]
    public CustomNavigationPoint CurCustomCoverPoint
    {
        [Token(Token = "0x6000BBC")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "14")]
        get
        {
            // Reimplemented token=0x06000BBC nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170002CB")]
    public StandartBotBrain Brain
    {
        [Token(Token = "0x6000BBD")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "15")]
        get
        {
            // Reimplemented token=0x06000BBD nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x170002CC")]
    public CustomNavigationPoint LastCover
    {
        [Token(Token = "0x6000BBE")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000BBE nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastCover__BackingField;
        }
    }

    [Token(Token = "0x170002CD")]
    private bool IsPve
    {
        [Token(Token = "0x6000BBF")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
        get
        {
            // Reimplemented token=0x06000BBF nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170002CE")]
    public CustomNavigationPoint[] CoverPoints
    {
        [Token(Token = "0x6000BCC")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000BCC nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._coverPoints;
        }
    }

    [Token(Token = "0x170002CF")]
    public CustomNavigationPoint[] AmbushPoints
    {
        [Token(Token = "0x6000BCD")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000BCD nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ambushPoints;
        }
    }

    [Token(Token = "0x170002D0")]
    public CustomNavigationPoint[] BushPoints
    {
        [Token(Token = "0x6000BCE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000BCE nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bushPoints;
        }
    }

    [Token(Token = "0x170002D1")]
    public CustomNavigationPoint[] AllPoints
    {
        [Token(Token = "0x6000BCF")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000BCF nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._allPoints;
        }
    }

    [Token(Token = "0x170002D2")]
    public CustomNavigationPoint[] AllPointsWithBush
    {
        [Token(Token = "0x6000BD0")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000BD0 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._allPointsWithBush;
        }
    }

    [Token(Token = "0x170002D3")]
    public int ConnectionGroupId
    {
        [Token(Token = "0x6000BD3")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40", Slot = "29")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000BD3 nativeRVA=0xFCDD40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ConnectionGroupId__BackingField;
        }
    }

    [Token(Token = "0x170002D4")]
    public CustomNavigationPoint LastCustomNavigationPoint
    {
        [Token(Token = "0x6000BD4")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000BD4 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastCustomNavigationPoint__BackingField;
        }
    }

    [Token(Token = "0x6000BC0")]
    [Address(RVA = "0x1FE5630", Offset = "0x1FE4030", VA = "0x181FE5630")]
    public void Init(DebugCoverSystemTester tester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BC0 token=0x6000BC0 RVA=0x1FE5630");
    }

    [Token(Token = "0x6000BC1")]
    [Address(RVA = "0x1FE57A0", Offset = "0x1FE41A0", VA = "0x181FE57A0", Slot = "18")]
    public HashSet<Vector3> CarePositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BC1 token=0x6000BC1 RVA=0x1FE57A0");
    }

    [Token(Token = "0x6000BC2")]
    [Address(RVA = "0x1FE57C0", Offset = "0x1FE41C0", VA = "0x181FE57C0", Slot = "19")]
    public List<NavGraphVoxelSimple> GetVoxelesInRadius(int step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BC2 token=0x6000BC2 RVA=0x1FE57C0");
    }

    [Token(Token = "0x6000BC3")]
    [Address(RVA = "0x1FE5870", Offset = "0x1FE4270", VA = "0x181FE5870", Slot = "20")]
    public float MaxShootDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BC3 token=0x6000BC3 RVA=0x1FE5870");
    }

    [Token(Token = "0x6000BC4")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "21")]
    public NavGraphVoxelSimple GetVoxelSafe(Vector3 centerPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BC4 token=0x6000BC4 RVA=0x6C36F0");
    }

    [Token(Token = "0x6000BC5")]
    [Address(RVA = "0x1FE5890", Offset = "0x1FE4290", VA = "0x181FE5890")]
    public void SetPathToCover(CustomNavigationPoint resultPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BC5 token=0x6000BC5 RVA=0x1FE5890");
    }

    [Token(Token = "0x6000BC6")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0")]
    public NavGraphEditorPoint NextPointToGo()
    {
        // Reimplemented token=0x06000BC6 nativeRVA=0x6C36F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return null;
    }

    [Token(Token = "0x6000BC7")]
    [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
    public NavGraphContainer GetNavGraphContainer()
    {
        // Reimplemented token=0x06000BC7 nativeRVA=0x7397A0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._container;
    }

    [Token(Token = "0x6000BC8")]
    [Address(RVA = "0x1FE58F0", Offset = "0x1FE42F0", VA = "0x181FE58F0", Slot = "22")]
    public void SetLastSearchDebug(DebugCoverFindGraphSearchData debug)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BC8 token=0x6000BC8 RVA=0x1FE58F0");
    }

    [Token(Token = "0x6000BC9")]
    [Address(RVA = "0x1FE59B0", Offset = "0x1FE43B0", VA = "0x181FE59B0", Slot = "23")]
    public bool IsCurrentPointGood(CoverSearchType dataSearchType, CoverSearchData data, out CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BC9 token=0x6000BC9 RVA=0x1FE59B0");
    }

    [Token(Token = "0x6000BCA")]
    [Address(RVA = "0x1FE5A10", Offset = "0x1FE4410", VA = "0x181FE5A10", Slot = "24")]
    public List<NavGraphVoxelSimple> GetVoxelesExtended(Vector3 pos, int r, bool onlyWithPoints = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BCA token=0x6000BCA RVA=0x1FE5A10");
    }

    [Token(Token = "0x6000BCB")]
    [Address(RVA = "0x1FE5A50", Offset = "0x1FE4450", VA = "0x181FE5A50")]
    public List<NavGraphVoxelSimple> GetVoxelesExtended(Vector3 pos, int r)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BCB token=0x6000BCB RVA=0x1FE5A50");
    }

    [Token(Token = "0x6000BD1")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "27")]
    public CustomNavigationPoint FindClosestPoint(
        Vector3 dataCenterPos,
        [Optional] [DefaultParameterValue(false)] bool noRestrictions,
        [Optional] [CanBeNull] Func<GroupPoint, bool> goodFunc
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BD1 token=0x6000BD1 RVA=0x6C36F0");
    }

    [Token(Token = "0x6000BD2")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "28")]
    public CustomNavigationPoint GetFreeClosePoint(Vector3 pos, float minSDistToEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BD2 token=0x6000BD2 RVA=0x6C36F0");
    }

    [Token(Token = "0x6000BD5")]
    [Address(RVA = "0x1FE5A90", Offset = "0x1FE4490", VA = "0x181FE5A90", Slot = "31")]
    public GroupPoint GetClosest(Vector3 center, int connectionGroupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BD5 token=0x6000BD5 RVA=0x1FE5A90");
    }

    [Token(Token = "0x6000BD6")]
    [Address(RVA = "0x1FE5AD0", Offset = "0x1FE44D0", VA = "0x181FE5AD0", Slot = "26")]
    public GroupPoint GetClosestsPointVoxelesExtended(Vector3 pos, int rad, int connectionGroup, bool withFoliage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BD6 token=0x6000BD6 RVA=0x1FE5AD0");
    }

    [Token(Token = "0x6000BD7")]
    [Address(RVA = "0x1FE5B10", Offset = "0x1FE4510", VA = "0x181FE5B10", Slot = "32")]
    public GroupPoint GetClosestByClosestsVoxeles(Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BD7 token=0x6000BD7 RVA=0x1FE5B10");
    }

    [Token(Token = "0x6000BD8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DebugCoverDataInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BD8 token=0x6000BD8 RVA=0x6C2000");
    }
}
