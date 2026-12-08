// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.VolumePropagation;

[Token(Token = "0x200277E")]
public sealed class VolumePropagationSource : IVolumePropagationSourceReadOnly
{
    [Token(Token = "0x400DD72")]
    private const float DOOR_PROBE_RADIUS_FACTOR = 1.8f;

    [Token(Token = "0x400DD73")]
    [FieldOffset(Offset = "0x10")]
    private readonly VolumeCollisionHandler _collisionHandler;

    [Token(Token = "0x400DD74")]
    [FieldOffset(Offset = "0x18")]
    private readonly DoorVoxelTracker _doorTracker;

    [Token(Token = "0x400DD75")]
    [FieldOffset(Offset = "0x20")]
    private readonly WindowBreakerTracker _windowTracker;

    [Token(Token = "0x400DD76")]
    [FieldOffset(Offset = "0x28")]
    private readonly ChunkedGrid _grid;

    [Token(Token = "0x400DD77")]
    [FieldOffset(Offset = "0x30")]
    private readonly float _unitSize;

    [Token(Token = "0x400DD78")]
    [FieldOffset(Offset = "0x34")]
    private readonly float _maxRadius;

    [Token(Token = "0x400DD79")]
    [FieldOffset(Offset = "0x38")]
    private readonly float _lifetime;

    [Token(Token = "0x400DD7A")]
    [FieldOffset(Offset = "0x3C")]
    private readonly float _growTime;

    [Token(Token = "0x400DD7B")]
    [FieldOffset(Offset = "0x40")]
    private readonly int _theoreticalMaxUnits;

    [Token(Token = "0x400DD7C")]
    [FieldOffset(Offset = "0x48")]
    private readonly byte[] _directionOrder;

    [Token(Token = "0x400DD7D")]
    [FieldOffset(Offset = "0x50")]
    private readonly int _renderStride;

    [Token(Token = "0x400DD7E")]
    [FieldOffset(Offset = "0x58")]
    private readonly List<VoxelUnit> _frontier;

    [Token(Token = "0x400DD7F")]
    [FieldOffset(Offset = "0x60")]
    private readonly List<VoxelUnit> _all;

    [Token(Token = "0x400DD80")]
    [FieldOffset(Offset = "0x68")]
    private readonly List<VoxelUnit> _renderable;

    [Token(Token = "0x400DD81")]
    [FieldOffset(Offset = "0x70")]
    private readonly Queue<long> _bfsQueue;

    [Token(Token = "0x400DD82")]
    [FieldOffset(Offset = "0x78")]
    private readonly HashSet<long> _bfsVisited;

    [Token(Token = "0x400DD83")]
    [FieldOffset(Offset = "0x80")]
    private float _elapsed;

    [Token(Token = "0x400DD84")]
    [FieldOffset(Offset = "0x84")]
    private float _accumulatedCollisionEventTime;

    [Token(Token = "0x400DD85")]
    [FieldOffset(Offset = "0x88")]
    private float _currentReachRadius;

    [Token(Token = "0x400DD86")]
    [FieldOffset(Offset = "0x8C")]
    private bool _hasNewVoxelsSinceLastEvent;

    [Token(Token = "0x400DD87")]
    [FieldOffset(Offset = "0x8D")]
    private bool _trackersDisposed;

    [Token(Token = "0x400DD88")]
    [FieldOffset(Offset = "0x8E")]
    private bool _frozen;

    [Token(Token = "0x400DD89")]
    [FieldOffset(Offset = "0x90")]
    private int _currentFrontierIdx;

    [Token(Token = "0x400DD8A")]
    [FieldOffset(Offset = "0x94")]
    private int _renderStrideCounter;

    [Token(Token = "0x400DD8B")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private int NetBroadcastCursor__BackingField;

    [Token(Token = "0x400DD8C")]
    [FieldOffset(Offset = "0x9C")]
    [CompilerGenerated]
    private readonly int SourceId__BackingField;

    [Token(Token = "0x400DD8D")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private readonly Vector3 Position__BackingField;

    [Token(Token = "0x400DD8E")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private readonly IVolumePropagationSettings Settings__BackingField;

    [Token(Token = "0x400DD8F")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private readonly byte PresetId__BackingField;

    [Token(Token = "0x400DD90")]
    [FieldOffset(Offset = "0xBC")]
    [CompilerGenerated]
    private readonly float StartRemoteTime__BackingField;

    [Token(Token = "0x170023EE")]
    public int NetBroadcastCursor
    {
        [Token(Token = "0x600F6E9")]
        [Address(RVA = "0xA3E400", Offset = "0xA3CE00", VA = "0x180A3E400")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6E9 nativeRVA=0xA3E400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NetBroadcastCursor__BackingField;
        }
        [Token(Token = "0x600F6EA")]
        [Address(RVA = "0xA3E410", Offset = "0xA3CE10", VA = "0x180A3E410")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F6EA nativeRVA=0xA3E410.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NetBroadcastCursor__BackingField = value;
        }
    }

    [Token(Token = "0x170023EF")]
    public int SourceId
    {
        [Token(Token = "0x600F6EB")]
        [Address(RVA = "0x906230", Offset = "0x904C30", VA = "0x180906230", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6EB nativeRVA=0x906230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SourceId__BackingField;
        }
    }

    [Token(Token = "0x170023F0")]
    public Vector3 Position
    {
        [Token(Token = "0x600F6EC")]
        [Address(RVA = "0xE33710", Offset = "0xE32110", VA = "0x180E33710", Slot = "5")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6EC token=0x600F6EC RVA=0xE33710"); }
    }

    [Token(Token = "0x170023F1")]
    public IVolumePropagationSettings Settings
    {
        [Token(Token = "0x600F6ED")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6ED nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Settings__BackingField;
        }
    }

    [Token(Token = "0x170023F2")]
    public byte PresetId
    {
        [Token(Token = "0x600F6EE")]
        [Address(RVA = "0x72C300", Offset = "0x72AD00", VA = "0x18072C300", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6EE nativeRVA=0x72C300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PresetId__BackingField;
        }
    }

    [Token(Token = "0x170023F3")]
    public float StartRemoteTime
    {
        [Token(Token = "0x600F6EF")]
        [Address(RVA = "0x72C4D0", Offset = "0x72AED0", VA = "0x18072C4D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F6EF nativeRVA=0x72C4D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StartRemoteTime__BackingField;
        }
    }

    [Token(Token = "0x170023F4")]
    public float Lifetime
    {
        [Token(Token = "0x600F6F0")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600F6F0 nativeRVA=0xBE6B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._elapsed;
        }
    }

    [Token(Token = "0x170023F5")]
    public float CurrentReachRadius
    {
        [Token(Token = "0x600F6F1")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0", Slot = "7")]
        get
        {
            // Reimplemented token=0x0600F6F1 nativeRVA=0x8094C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentReachRadius;
        }
    }

    [Token(Token = "0x170023F6")]
    public bool IsAlive
    {
        [Token(Token = "0x600F6F2")]
        [Address(RVA = "0xE33730", Offset = "0xE32130", VA = "0x180E33730", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6F2 token=0x600F6F2 RVA=0xE33730"); }
    }

    [Token(Token = "0x170023F7")]
    public bool IsVolumeExhausted
    {
        [Token(Token = "0x600F6F3")]
        [Address(RVA = "0xE33740", Offset = "0xE32140", VA = "0x180E33740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6F3 token=0x600F6F3 RVA=0xE33740"); }
    }

    [Token(Token = "0x170023F8")]
    public IReadOnlyList<VoxelUnit> RenderableVoxels
    {
        [Token(Token = "0x600F6F4")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6F4 token=0x600F6F4 RVA=0x722830"); }
    }

    [Token(Token = "0x170023F9")]
    public IReadOnlyDictionary<WindowBreaker, HashSet<long>> WindowMasks
    {
        [Token(Token = "0x600F6F5")]
        [Address(RVA = "0xE33790", Offset = "0xE32190", VA = "0x180E33790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6F5 token=0x600F6F5 RVA=0xE33790"); }
    }

    [Token(Token = "0x170023FA")]
    public IReadOnlyDictionary<Door, HashSet<long>> DoorMasks
    {
        [Token(Token = "0x600F6F6")]
        [Address(RVA = "0xE337B0", Offset = "0xE321B0", VA = "0x180E337B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6F6 token=0x600F6F6 RVA=0xE337B0"); }
    }

    [Token(Token = "0x170023FB")]
    public DoorVoxelTracker DoorTracker
    {
        [Token(Token = "0x600F6F7")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600F6F7 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._doorTracker;
        }
    }

    [Token(Token = "0x170023FC")]
    public float AccumulatedCollisionEventTime
    {
        [Token(Token = "0x600F70D")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
        get
        {
            // Reimplemented token=0x0600F70D nativeRVA=0x8612B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._accumulatedCollisionEventTime;
        }
    }

    [Token(Token = "0x600F6F8")]
    [Address(RVA = "0xE337D0", Offset = "0xE321D0", VA = "0x180E337D0")]
    public VolumePropagationSource(
        int sourceId,
        Vector3 position,
        IVolumeSourceSettings sourceSettings,
        VolumeCollisionHandler collisionHandler,
        float startRemoteTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6F8 token=0x600F6F8 RVA=0xE337D0");
    }

    [Token(Token = "0x600F6F9")]
    [Address(RVA = "0xE34140", Offset = "0xE32B40", VA = "0x180E34140")]
    public void FormFirstGeneration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6F9 token=0x600F6F9 RVA=0xE34140");
    }

    [Token(Token = "0x600F6FA")]
    [Address(RVA = "0xE34690", Offset = "0xE33090", VA = "0x180E34690")]
    public void AdvanceTime(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6FA token=0x600F6FA RVA=0xE34690");
    }

    [Token(Token = "0x600F6FB")]
    [Address(RVA = "0xE346C0", Offset = "0xE330C0", VA = "0x180E346C0")]
    public int ExpectedCostThisFrame(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6FB token=0x600F6FB RVA=0xE346C0");
    }

    [Token(Token = "0x600F6FC")]
    [Address(RVA = "0xE34820", Offset = "0xE33220", VA = "0x180E34820")]
    public int Propagate(int budget, float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6FC token=0x600F6FC RVA=0xE34820");
    }

    [Token(Token = "0x600F6FD")]
    [Address(RVA = "0xE34A90", Offset = "0xE33490", VA = "0x180E34A90")]
    private bool ExpandOneFromParent(VoxelUnit parent, float weight, ref int budget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6FD token=0x600F6FD RVA=0xE34A90");
    }

    [Token(Token = "0x600F6FE")]
    [Address(RVA = "0xE351A0", Offset = "0xE33BA0", VA = "0x180E351A0")]
    private bool CheckAbilityToExpand(VoxelUnit parent, float weight, out int expandDirIdx)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6FE token=0x600F6FE RVA=0xE351A0");
    }

    [Token(Token = "0x600F6FF")]
    [Address(RVA = "0xE35530", Offset = "0xE33F30", VA = "0x180E35530")]
    private void ProcessTrackerEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F6FF token=0x600F6FF RVA=0xE35530");
    }

    [Token(Token = "0x600F700")]
    [Address(RVA = "0xE35720", Offset = "0xE34120", VA = "0x180E35720")]
    private void HandleDoorOpened(Door door)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F700 token=0x600F700 RVA=0xE35720");
    }

    [Token(Token = "0x600F701")]
    [Address(RVA = "0xE35A90", Offset = "0xE34490", VA = "0x180E35A90")]
    private void HandleDoorClosed(Door door)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F701 token=0x600F701 RVA=0xE35A90");
    }

    [Token(Token = "0x600F702")]
    [Address(RVA = "0xE35D40", Offset = "0xE34740", VA = "0x180E35D40")]
    private void HandleWindowBroken(WindowBreaker window)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F702 token=0x600F702 RVA=0xE35D40");
    }

    [Token(Token = "0x600F703")]
    [Address(RVA = "0xE36030", Offset = "0xE34A30", VA = "0x180E36030")]
    private void ReconcileFrontierWithEpicenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F703 token=0x600F703 RVA=0xE36030");
    }

    [Token(Token = "0x600F704")]
    [Address(RVA = "0xE364C0", Offset = "0xE34EC0", VA = "0x180E364C0")]
    private void PushToFrontier(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F704 token=0x600F704 RVA=0xE364C0");
    }

    [Token(Token = "0x600F705")]
    [Address(RVA = "0xE365D0", Offset = "0xE34FD0", VA = "0x180E365D0")]
    private void RemoveFromFrontierByPos(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F705 token=0x600F705 RVA=0xE365D0");
    }

    [Token(Token = "0x600F706")]
    [Address(RVA = "0xE366E0", Offset = "0xE350E0", VA = "0x180E366E0")]
    private void ClearFrontier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F706 token=0x600F706 RVA=0xE366E0");
    }

    [Token(Token = "0x600F707")]
    [Address(RVA = "0xE36800", Offset = "0xE35200", VA = "0x180E36800")]
    private void AppendToAll(VoxelUnit voxel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F707 token=0x600F707 RVA=0xE36800");
    }

    [Token(Token = "0x600F708")]
    [Address(RVA = "0xE36920", Offset = "0xE35320", VA = "0x180E36920")]
    private float ComputeWeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F708 token=0x600F708 RVA=0xE36920");
    }

    [Token(Token = "0x600F709")]
    [Address(RVA = "0xE369A0", Offset = "0xE353A0", VA = "0x180E369A0")]
    private void UpdateReachRadius(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F709 token=0x600F709 RVA=0xE369A0");
    }

    [Token(Token = "0x600F70A")]
    [Address(RVA = "0xE36A00", Offset = "0xE35400", VA = "0x180E36A00")]
    private void TryProbeDoorsForFrontierPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F70A token=0x600F70A RVA=0xE36A00");
    }

    [Token(Token = "0x600F70B")]
    [Address(RVA = "0xE36AA0", Offset = "0xE354A0", VA = "0x180E36AA0", Slot = "12")]
    public bool IsFilled(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F70B token=0x600F70B RVA=0xE36AA0");
    }

    [Token(Token = "0x600F70C")]
    [Address(RVA = "0xE36AD0", Offset = "0xE354D0", VA = "0x180E36AD0")]
    public bool ConsumeRenderFlag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F70C token=0x600F70C RVA=0xE36AD0");
    }

    [Token(Token = "0x600F70E")]
    [Address(RVA = "0xE36AF0", Offset = "0xE354F0", VA = "0x180E36AF0")]
    public void ResetCollisionAccumulator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F70E token=0x600F70E RVA=0xE36AF0");
    }

    [Token(Token = "0x600F70F")]
    [Address(RVA = "0xE36B00", Offset = "0xE35500", VA = "0x180E36B00")]
    public void FreezePropagation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F70F token=0x600F70F RVA=0xE36B00");
    }

    [Token(Token = "0x600F710")]
    [Address(RVA = "0xE36B60", Offset = "0xE35560", VA = "0x180E36B60")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F710 token=0x600F710 RVA=0xE36B60");
    }

    [Token(Token = "0x600F711")]
    [Address(RVA = "0xE36C30", Offset = "0xE35630", VA = "0x180E36C30")]
    private void DisposeTrackersIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F711 token=0x600F711 RVA=0xE36C30");
    }
}
