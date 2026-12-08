// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002CB")]
public class PlantedMineAIInfo
{
    [Token(Token = "0x4000E5A")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<PlantedMineAIInfo> m_OnDisposed;

    [Token(Token = "0x4000E5B")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly TripwireSynchronizableObject MineObject__BackingField;

    [Token(Token = "0x4000E5C")]
    [FieldOffset(Offset = "0x20")]
    public readonly int Id;

    [Token(Token = "0x4000E5D")]
    [FieldOffset(Offset = "0x24")]
    public readonly Vector3 MidPosition;

    [Token(Token = "0x4000E5E")]
    [FieldOffset(Offset = "0x30")]
    public readonly Vector3 FromPosition;

    [Token(Token = "0x4000E5F")]
    [FieldOffset(Offset = "0x3C")]
    public readonly Vector3 ToPosition;

    [Token(Token = "0x4000E60")]
    [FieldOffset(Offset = "0x48")]
    public readonly bool OnNavmesh;

    [Token(Token = "0x4000E61")]
    [FieldOffset(Offset = "0x50")]
    private List<NavGraphVoxelSimple> _connectedVoxeles;

    [Token(Token = "0x4000E62")]
    [FieldOffset(Offset = "0x58")]
    private bool _isDisposed;

    [Token(Token = "0x4000E63")]
    [FieldOffset(Offset = "0x5C")]
    private int _deactivatingBotId;

    [Token(Token = "0x4000E64")]
    [FieldOffset(Offset = "0x60")]
    private float _deactivatingTimeEnd;

    [Token(Token = "0x4000E65")]
    [FieldOffset(Offset = "0x64")]
    private bool _isDeactivating;

    [Token(Token = "0x4000E66")]
    [FieldOffset(Offset = "0x68")]
    private Vector3 _cachedClosestPoint;

    [Token(Token = "0x4000E67")]
    [FieldOffset(Offset = "0x74")]
    private float _cachedClosestPointTime;

    [Token(Token = "0x17000423")]
    public bool IsActive
    {
        [Token(Token = "0x60010A3")]
        [Address(RVA = "0x2448D50", Offset = "0x2447750", VA = "0x182448D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A3 token=0x60010A3 RVA=0x2448D50"); }
    }

    [Token(Token = "0x17000424")]
    public TripwireSynchronizableObject MineObject
    {
        [Token(Token = "0x60010A4")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060010A4 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MineObject__BackingField;
        }
    }

    [Token(Token = "0x14000015")]
    public event Action<PlantedMineAIInfo> OnDisposed
    {
        [Token(Token = "0x60010A1")]
        [Address(RVA = "0x2448B30", Offset = "0x2447530", VA = "0x182448B30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A1 token=0x60010A1 RVA=0x2448B30"); }
        [Token(Token = "0x60010A2")]
        [Address(RVA = "0x2448C40", Offset = "0x2447640", VA = "0x182448C40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A2 token=0x60010A2 RVA=0x2448C40"); }
    }

    [Token(Token = "0x60010A5")]
    [Address(RVA = "0x2448E40", Offset = "0x2447840", VA = "0x182448E40")]
    public PlantedMineAIInfo(TripwireSynchronizableObject tripwire, Vector3 midPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A5 token=0x60010A5 RVA=0x2448E40");
    }

    [Token(Token = "0x60010A6")]
    [Address(RVA = "0x2449150", Offset = "0x2447B50", VA = "0x182449150")]
    public void Init(List<NavGraphVoxelSimple> allNearVoxeles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A6 token=0x60010A6 RVA=0x2449150");
    }

    [Token(Token = "0x60010A7")]
    [Address(RVA = "0x24493B0", Offset = "0x2447DB0", VA = "0x1824493B0")]
    public void SetDeactivate(int botId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A7 token=0x60010A7 RVA=0x24493B0");
    }

    [Token(Token = "0x60010A8")]
    [Address(RVA = "0x2449410", Offset = "0x2447E10", VA = "0x182449410")]
    public bool CanTakeToDeactivate(int botId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A8 token=0x60010A8 RVA=0x2449410");
    }

    [Token(Token = "0x60010A9")]
    [Address(RVA = "0x24494E0", Offset = "0x2447EE0", VA = "0x1824494E0")]
    private void OnDestroyed(TripwireSynchronizableObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A9 token=0x60010A9 RVA=0x24494E0");
    }

    [Token(Token = "0x60010AA")]
    [Address(RVA = "0x24494F0", Offset = "0x2447EF0", VA = "0x1824494F0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010AA token=0x60010AA RVA=0x24494F0");
    }

    [Token(Token = "0x60010AB")]
    [Address(RVA = "0x24494E0", Offset = "0x2447EE0", VA = "0x1824494E0")]
    public void Deativate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010AB token=0x60010AB RVA=0x24494E0");
    }

    [Token(Token = "0x60010AC")]
    [Address(RVA = "0x2449850", Offset = "0x2448250", VA = "0x182449850")]
    public Vector3 GetCachedClosestPoint(Vector3 target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010AC token=0x60010AC RVA=0x2449850");
    }

    [Token(Token = "0x60010AD")]
    [Address(RVA = "0x2449A10", Offset = "0x2448410", VA = "0x182449A10")]
    private bool IsDeactivatingNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010AD token=0x60010AD RVA=0x2449A10");
    }
}
