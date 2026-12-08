// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Animations;
using EFT.Interactive;
using EFT.MovingPlatforms;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.WeaponMounting;

[Token(Token = "0x2002837")]
public sealed class WeaponMountingComponent : IWeaponMountingComponent, IDisposable
{
    [Token(Token = "0x400E0D8")]
    private const float PITCH_DEGREE_TO_POSE_LEVEL = 50f;

    [Token(Token = "0x400E0D9")]
    [FieldOffset(Offset = "0x10")]
    private readonly Vector3 _localRsOffset;

    [Token(Token = "0x400E0DA")]
    [FieldOffset(Offset = "0x1C")]
    private readonly Vector3 _localSitRsOffset;

    [Token(Token = "0x400E0DB")]
    [FieldOffset(Offset = "0x28")]
    private readonly Vector3 _localLsOffset;

    [Token(Token = "0x400E0DC")]
    [FieldOffset(Offset = "0x34")]
    private readonly Vector3 _localSitLsOffset;

    [Token(Token = "0x400E0DD")]
    [FieldOffset(Offset = "0x40")]
    private readonly WeaponMountingView _view;

    [Token(Token = "0x400E0DE")]
    [FieldOffset(Offset = "0x48")]
    private readonly MovementContext _movementContext;

    [Token(Token = "0x400E0DF")]
    [FieldOffset(Offset = "0x50")]
    private readonly ProceduralWeaponAnimation _proceduralWeaponAnimation;

    [Token(Token = "0x400E0E0")]
    [FieldOffset(Offset = "0x58")]
    private readonly PlayerSpring _playerSpring;

    [Token(Token = "0x400E0E1")]
    [FieldOffset(Offset = "0x60")]
    private MountingPointDetectionSystem _detectionSystem;

    [Token(Token = "0x400E0E2")]
    [FieldOffset(Offset = "0x68")]
    private readonly Collider[] _secondaryCheckColliders;

    [Token(Token = "0x400E0E3")]
    [FieldOffset(Offset = "0x70")]
    private readonly RaycastHit[] _boxCastHits;

    [Token(Token = "0x400E0E4")]
    [FieldOffset(Offset = "0x78")]
    private Player.FirearmController _currentController;

    [Token(Token = "0x400E0E5")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly IMountingPointDetectionSettings MountingPointDetectionSettings__BackingField;

    [Token(Token = "0x400E0E6")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private readonly IMountingMovementSettings MountingMovementSettings__BackingField;

    [Token(Token = "0x400E0E7")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action OnNothingFound__BackingField;

    [Token(Token = "0x17002520")]
    public IMountingPointDetectionSettings MountingPointDetectionSettings
    {
        [Token(Token = "0x600FB93")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB93 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MountingPointDetectionSettings__BackingField;
        }
    }

    [Token(Token = "0x17002521")]
    public IMountingMovementSettings MountingMovementSettings
    {
        [Token(Token = "0x600FB94")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB94 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MountingMovementSettings__BackingField;
        }
    }

    [Token(Token = "0x17002522")]
    public Action OnNothingFound
    {
        [Token(Token = "0x600FB95")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FB95 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OnNothingFound__BackingField;
        }
        [Token(Token = "0x600FB96")]
        [Address(RVA = "0x722A40", Offset = "0x721440", VA = "0x180722A40", Slot = "8")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB96 token=0x600FB96 RVA=0x722A40"); }
    }

    [Token(Token = "0x600FB91")]
    [Address(RVA = "0xE83D00", Offset = "0xE82700", VA = "0x180E83D00")]
    public WeaponMountingComponent(
        WeaponMountingView view,
        MovementContext movementContext,
        ProceduralWeaponAnimation proceduralWeaponAnimation,
        IMountingPointDetectionSettings mountingPointDetectionSettings,
        IMountingMovementSettings mountingMovementSettings,
        PlayerSpring playerSpring
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB91 token=0x600FB91 RVA=0xE83D00");
    }

    [Token(Token = "0x600FB92")]
    [Address(RVA = "0xDCFC80", Offset = "0xDCE680", VA = "0x180DCFC80")]
    private void NoPointFound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB92 token=0x600FB92 RVA=0xDCFC80");
    }

    [Token(Token = "0x600FB97")]
    [Address(RVA = "0xE84380", Offset = "0xE82D80", VA = "0x180E84380", Slot = "4")]
    public void TryMountWeapon(Player.FirearmController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB97 token=0x600FB97 RVA=0xE84380");
    }

    [Token(Token = "0x600FB98")]
    [Address(RVA = "0xE84690", Offset = "0xE83090", VA = "0x180E84690", Slot = "5")]
    public void CancelFindingPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB98 token=0x600FB98 RVA=0xE84690");
    }

    [Token(Token = "0x600FB99")]
    [Address(RVA = "0xE84700", Offset = "0xE83100", VA = "0x180E84700")]
    private void OnFoundPoint(MountPointData mountPointData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB99 token=0x600FB99 RVA=0xE84700");
    }

    [Token(Token = "0x600FB9A")]
    [Address(RVA = "0xE84B80", Offset = "0xE83580", VA = "0x180E84B80")]
    private bool TryFoundMovingPlatformObject(Vector3 mountPoint, out MovingPlatform movingPlatform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB9A token=0x600FB9A RVA=0xE84B80");
    }

    [Token(Token = "0x600FB9B")]
    [Address(RVA = "0xE84DC0", Offset = "0xE837C0", VA = "0x180E84DC0")]
    private bool TryFoundInteractiveObject(Vector3 mountPoint, out WorldInteractiveObject interactive)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB9B token=0x600FB9B RVA=0xE84DC0");
    }

    [Token(Token = "0x600FB9C")]
    [Address(RVA = "0xE85000", Offset = "0xE83A00", VA = "0x180E85000")]
    private bool TrySetPlayerMountingPointData(MountPointData mountPointData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB9C token=0x600FB9C RVA=0xE85000");
    }

    [Token(Token = "0x600FB9D")]
    [Address(RVA = "0xE86350", Offset = "0xE84D50", VA = "0x180E86350")]
    private bool CheckIfTargetPosReachable(Vector3 targetPos, Quaternion targetBodyRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB9D token=0x600FB9D RVA=0xE86350");
    }

    [Token(Token = "0x600FB9E")]
    [Address(RVA = "0xE86970", Offset = "0xE85370", VA = "0x180E86970", Slot = "9")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FB9E token=0x600FB9E RVA=0xE86970");
    }
}
