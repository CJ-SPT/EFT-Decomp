// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016CB")]
public sealed class FoliageIntersectionSystem
{
    [Token(Token = "0x4008839")]
    [FieldOffset(Offset = "0x10")]
    public float FoliageIntersectionPercent;

    [Token(Token = "0x400883A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Collider CurrentFoliageTrigger__BackingField;

    [Token(Token = "0x400883B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Transform CurrentFoliageRoot__BackingField;

    [Token(Token = "0x400883C")]
    private const float FOLIAGE_INTERSECTION_UPDATE_TIME = 1f;

    [Token(Token = "0x400883D")]
    [FieldOffset(Offset = "0x0")]
    private static Vector3Int _playerVolumeDescretizationAccuracy;

    [Token(Token = "0x400883E")]
    [FieldOffset(Offset = "0x28")]
    private float _foliageLastUpdateTime;

    [Token(Token = "0x400883F")]
    [FieldOffset(Offset = "0x2C")]
    private float _descretizationStepVolume;

    [Token(Token = "0x4008840")]
    [FieldOffset(Offset = "0x30")]
    private Vector3 _descretizationStepSize;

    [Token(Token = "0x4008841")]
    [FieldOffset(Offset = "0x40")]
    private CapsuleCollider _playerCapsuleCollider;

    [Token(Token = "0x4008842")]
    [FieldOffset(Offset = "0x48")]
    private Transform _playerCapsuleTransform;

    [Token(Token = "0x4008843")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _playerCapsuleGlobalCenter;

    [Token(Token = "0x4008844")]
    [FieldOffset(Offset = "0x5C")]
    private float _playerCapsuleRadius;

    [Token(Token = "0x4008845")]
    [FieldOffset(Offset = "0x60")]
    private float _playerCapsuleHeight;

    [Token(Token = "0x4008846")]
    [FieldOffset(Offset = "0x64")]
    private float _playerCapsuleVolume;

    [Token(Token = "0x4008847")]
    [FieldOffset(Offset = "0x68")]
    private readonly Vector3[] _playerCapsuleLocalPoints;

    [Token(Token = "0x4008848")]
    [FieldOffset(Offset = "0x70")]
    private readonly HashSet<int> _foliageIntersectedLocalPointsIds;

    [Token(Token = "0x4008849")]
    [FieldOffset(Offset = "0x78")]
    private bool _needUpdateFoliage;

    [Token(Token = "0x17001614")]
    public Collider CurrentFoliageTrigger
    {
        [Token(Token = "0x6009496")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009496 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentFoliageTrigger__BackingField;
        }
        [Token(Token = "0x6009497")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009497 token=0x6009497 RVA=0x759C30"); }
    }

    [Token(Token = "0x17001615")]
    public Transform CurrentFoliageRoot
    {
        [Token(Token = "0x6009498")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009498 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentFoliageRoot__BackingField;
        }
        [Token(Token = "0x6009499")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009499 token=0x6009499 RVA=0x710A20"); }
    }

    [Token(Token = "0x600949A")]
    [Address(RVA = "0x24EE300", Offset = "0x24ECD00", VA = "0x1824EE300")]
    public FoliageIntersectionSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600949A token=0x600949A RVA=0x24EE300");
    }

    [Token(Token = "0x600949B")]
    [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
    public void SetOwnerCollider(CapsuleCollider playerCapsule)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600949B token=0x600949B RVA=0x7397B0");
    }

    [Token(Token = "0x600949C")]
    [Address(RVA = "0x24EE5A0", Offset = "0x24ECFA0", VA = "0x1824EE5A0")]
    public void StayInTreeUpdate(Collider enteredCollider, Collider triggerCollider, bool isAI)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600949C token=0x600949C RVA=0x24EE5A0");
    }

    [Token(Token = "0x600949D")]
    [Address(RVA = "0x24EE770", Offset = "0x24ED170", VA = "0x1824EE770")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600949D token=0x600949D RVA=0x24EE770");
    }

    [Token(Token = "0x600949E")]
    [Address(RVA = "0x24EE880", Offset = "0x24ED280", VA = "0x1824EE880")]
    public void RecalculateLocalPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600949E token=0x600949E RVA=0x24EE880");
    }

    [Token(Token = "0x600949F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void DrawGizmosFoliageIntersection(bool isAI, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600949F token=0x600949F RVA=0x6C2000");
    }

    [Token(Token = "0x60094A0")]
    [Address(RVA = "0x24EEA40", Offset = "0x24ED440", VA = "0x1824EEA40")]
    private static bool IsPointInsideCapsule(
        Vector3 pointToCheckWorld,
        Vector3 capsuleCenterWorld,
        float capsuleHeight,
        float capsuleRadius,
        Quaternion capsuleRotationWorld,
        Vector3 worldScale,
        out Vector3 pointToCheckLocal
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094A0 token=0x60094A0 RVA=0x24EEA40");
    }

    [Token(Token = "0x60094A1")]
    [Address(RVA = "0x24EED90", Offset = "0x24ED790", VA = "0x1824EED90")]
    private void GenerateLocalPoints(CapsuleCollider capsuleCollider, out float stepVolume, out Vector3 stepSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094A1 token=0x60094A1 RVA=0x24EED90");
    }

    [Token(Token = "0x60094A2")]
    [Address(RVA = "0x24EF550", Offset = "0x24EDF50", VA = "0x1824EF550")]
    private float CalculateIntersectionPercentage(Collider colliderToCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094A2 token=0x60094A2 RVA=0x24EF550");
    }

    [Token(Token = "0x60094A3")]
    [Address(RVA = "0x24EF590", Offset = "0x24EDF90", VA = "0x1824EF590")]
    private float CalculateIntersectionVolume(Collider colliderToCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094A3 token=0x60094A3 RVA=0x24EF590");
    }

    [Token(Token = "0x60094A4")]
    [Address(RVA = "0x24F0400", Offset = "0x24EEE00", VA = "0x1824F0400")]
    static FoliageIntersectionSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060094A4 token=0x60094A4 RVA=0x24F0400");
    }
}
