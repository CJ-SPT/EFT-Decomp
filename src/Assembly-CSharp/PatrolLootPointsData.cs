// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200056D")]
public class PatrolLootPointsData : BotData
{
    [Token(Token = "0x200056E")]
    private enum EAIDropLootPointCause
    {
        [Token(Token = "0x4001DDE")]
        Used,

        [Token(Token = "0x4001DDF")]
        Dist,

        [Token(Token = "0x4001DE0")]
        NotFree,

        [Token(Token = "0x4001DE1")]
        Period,
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200056F")]
    [CompilerGenerated]
    private struct _003CStartLooting_003Ed__47 : IAsyncStateMachine
    {
        [Token(Token = "0x4001DE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4001DE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4001DE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PatrolLootPointsData _003C_003E4__this;

        [Token(Token = "0x4001DE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4001DE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private EBotLootSource _003ClootSource_003E5__2;

        [Token(Token = "0x4001DE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Task<bool> _003ClootTask_003E5__3;

        [Token(Token = "0x4001DE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<bool> _003C_003Eu__2;

        [Token(Token = "0x6002888")]
        [Address(RVA = "0x1B0B290", Offset = "0x1B09C90", VA = "0x181B0B290", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002888 token=0x6002888 RVA=0x1B0B290");
        }

        [Token(Token = "0x6002889")]
        [Address(RVA = "0x1B0C960", Offset = "0x1B0B360", VA = "0x181B0C960", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002889 token=0x6002889 RVA=0x1B0C960");
        }
    }

    [Token(Token = "0x4001DC6")]
    private const float MAX_FAR_SDIST = 400f;

    [Token(Token = "0x4001DC7")]
    private const int MIN_COUNT_TO_DROP_VISITED = 12;

    [Token(Token = "0x4001DC8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private float _nextCheck;

    [Token(Token = "0x4001DC9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private int _lastRealLootSearchFrame;

    [Token(Token = "0x4001DCA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool LastLootSearchSkipped__BackingField;

    [Token(Token = "0x4001DCB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    private float _dropPointTime;

    [Token(Token = "0x4001DCC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private float _lastTimeToPoint;

    [Token(Token = "0x4001DCD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    private float _timeDropVisited;

    [Token(Token = "0x4001DCE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private float _stayAtPointPeriod;

    [Token(Token = "0x4001DCF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private AILootPoint _cachedLootPoint;

    [Token(Token = "0x4001DD0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private AILootPoint _lastCachedLootPoint;

    [Token(Token = "0x4001DD1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private HashSet<int> _visited;

    [Token(Token = "0x4001DD2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private bool _clusterError;

    [Token(Token = "0x4001DD3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x51")]
    private bool _cachedLootPointError;

    [Token(Token = "0x4001DD4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x52")]
    private bool _atPointNow;

    [Token(Token = "0x4001DD5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private EAIDropLootPointCause _cause;

    [Token(Token = "0x4001DD6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private AILootPointsCluster _targetLootCluster;

    [Token(Token = "0x4001DD7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private float _beginLootClusterTime;

    [Token(Token = "0x4001DD8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private CancellationTokenSource _lootingTokenSource;

    [Token(Token = "0x4001DD9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private bool _currentPointHasItemsBeforeLooting;

    [Token(Token = "0x4001DDA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private ItemAddress _replaceTargetEquipmentSlot;

    [Token(Token = "0x4001DDB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private IResult _throwResult;

    [Token(Token = "0x4001DDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private Item _itemToThrow;

    [Token(Token = "0x1700065F")]
    public bool LastLootSearchSkipped
    {
        [Token(Token = "0x6002871")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002871 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastLootSearchSkipped__BackingField;
        }
        [Token(Token = "0x6002872")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002872 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastLootSearchSkipped__BackingField = value;
        }
    }

    [Token(Token = "0x17000660")]
    public AILootPoint CachedLootPoint
    {
        [Token(Token = "0x6002873")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06002873 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cachedLootPoint;
        }
    }

    [Token(Token = "0x17000661")]
    public bool IsAtLootPoint
    {
        [Token(Token = "0x6002874")]
        [Address(RVA = "0xDBE300", Offset = "0xDBCD00", VA = "0x180DBE300")]
        get
        {
            // Reimplemented token=0x06002874 nativeRVA=0xDBE300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._atPointNow;
        }
    }

    [Token(Token = "0x17000662")]
    public AILootPointsCluster TargetLootCluster
    {
        [Token(Token = "0x6002875")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06002875 nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._targetLootCluster;
        }
    }

    [Token(Token = "0x17000663")]
    public float BeginLootClusterTime
    {
        [Token(Token = "0x6002876")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x06002876 nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._beginLootClusterTime;
        }
    }

    [Token(Token = "0x6002877")]
    [Address(RVA = "0x1B09500", Offset = "0x1B07F00", VA = "0x181B09500")]
    public PatrolLootPointsData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002877 token=0x6002877 RVA=0x1B09500");
    }

    [Token(Token = "0x6002878")]
    [Address(RVA = "0x1B09630", Offset = "0x1B08030", VA = "0x181B09630")]
    public bool HaveActions(float maxFarSDist = 400f, int voxelsRadius = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002878 token=0x6002878 RVA=0x1B09630");
    }

    [Token(Token = "0x6002879")]
    [Address(RVA = "0x1B096D0", Offset = "0x1B080D0", VA = "0x181B096D0")]
    public bool HaveActions(Vector3 positionToSearch, float maxFarSDist = 400f, int voxelsRadius = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002879 token=0x6002879 RVA=0x1B096D0");
    }

    [Token(Token = "0x600287A")]
    [Address(RVA = "0x1B098C0", Offset = "0x1B082C0", VA = "0x181B098C0")]
    private void DropCachedPoint(EAIDropLootPointCause cause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600287A token=0x600287A RVA=0x1B098C0");
    }

    [Token(Token = "0x600287B")]
    [Address(RVA = "0x1B09A50", Offset = "0x1B08450", VA = "0x181B09A50")]
    public void UpdateFindNextLootPoint(float maxFarSDist = 400f, int voxelsRadius = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600287B token=0x600287B RVA=0x1B09A50");
    }

    [Token(Token = "0x600287C")]
    [Address(RVA = "0x1B09AF0", Offset = "0x1B084F0", VA = "0x181B09AF0")]
    public void UpdateFindNextLootPoint(Vector3 pointToSearch, float maxFarSDist = 400f, int voxelsRadius = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600287C token=0x600287C RVA=0x1B09AF0");
    }

    [Token(Token = "0x600287D")]
    [Address(RVA = "0x1B0A470", Offset = "0x1B08E70", VA = "0x181B0A470")]
    public void ComeToLootPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600287D token=0x600287D RVA=0x1B0A470");
    }

    [Token(Token = "0x600287E")]
    [Address(RVA = "0x1B0A830", Offset = "0x1B09230", VA = "0x181B0A830")]
    public void BeginLootCluster()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600287E token=0x600287E RVA=0x1B0A830");
    }

    [Token(Token = "0x600287F")]
    [Address(RVA = "0x1B0AA30", Offset = "0x1B09430", VA = "0x181B0AA30")]
    public void StopLootCluster()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600287F token=0x600287F RVA=0x1B0AA30");
    }

    [Token(Token = "0x6002880")]
    [Address(RVA = "0x1B0AA40", Offset = "0x1B09440", VA = "0x181B0AA40")]
    public bool ClusterLootingNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002880 token=0x6002880 RVA=0x1B0AA40");
    }

    [Token(Token = "0x6002881")]
    [Address(RVA = "0x1B0AA50", Offset = "0x1B09450", VA = "0x181B0AA50")]
    public void SetTargetLootCluster(AILootPointsCluster targetCluster)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002881 token=0x6002881 RVA=0x1B0AA50");
    }

    [Token(Token = "0x6002882")]
    [Address(RVA = "0x1B0AC80", Offset = "0x1B09680", VA = "0x181B0AC80")]
    private bool PointHasAnyItems(AILootPoint lootPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002882 token=0x6002882 RVA=0x1B0AC80");
    }

    [Token(Token = "0x6002883")]
    [Address(RVA = "0x1B0ACA0", Offset = "0x1B096A0", VA = "0x181B0ACA0")]
    [AsyncStateMachine(typeof(_003CStartLooting_003Ed__47))]
    public Task StartLooting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002883 token=0x6002883 RVA=0x1B0ACA0");
    }

    [Token(Token = "0x6002884")]
    [Address(RVA = "0x1B0AE60", Offset = "0x1B09860", VA = "0x181B0AE60")]
    private static Item GetLootFromLootPoint(AILootPoint lootPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002884 token=0x6002884 RVA=0x1B0AE60");
    }

    [Token(Token = "0x6002885")]
    [Address(RVA = "0x1B0AFC0", Offset = "0x1B099C0", VA = "0x181B0AFC0")]
    public bool AllGroupWantLootCluster()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002885 token=0x6002885 RVA=0x1B0AFC0");
    }

    [Token(Token = "0x6002886")]
    [Address(RVA = "0x1B0B110", Offset = "0x1B09B10", VA = "0x181B0B110")]
    public void CancelLootingProcessIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002886 token=0x6002886 RVA=0x1B0B110");
    }

    [Token(Token = "0x6002887")]
    [Address(RVA = "0x1B0B260", Offset = "0x1B09C60", VA = "0x181B0B260")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002887 token=0x6002887 RVA=0x1B0B260");
    }
}
