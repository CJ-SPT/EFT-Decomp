// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vehicle;

[Token(Token = "0x2003220")]
public class BTRTurretServer : MonoBehaviour
{
    [Token(Token = "0x40103D9")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsCanShoot__BackingField;

    [Token(Token = "0x40103DA")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float MachineGunAngleToTarget__BackingField;

    [Token(Token = "0x40103DB")]
    [FieldOffset(Offset = "0x28")]
    public Transform gunsBlockRoot;

    [Token(Token = "0x40103DC")]
    [FieldOffset(Offset = "0x30")]
    public Transform machineGunRoot;

    [Token(Token = "0x40103DD")]
    [FieldOffset(Offset = "0x38")]
    public Transform machineGunLaunchPoint;

    [Token(Token = "0x40103DE")]
    [FieldOffset(Offset = "0x40")]
    public Transform targetTransform;

    [Token(Token = "0x40103DF")]
    [FieldOffset(Offset = "0x48")]
    public float horizontalRotateSpeed;

    [Token(Token = "0x40103E0")]
    [FieldOffset(Offset = "0x4C")]
    public float verticalRotateSpeed;

    [Token(Token = "0x40103E1")]
    [FieldOffset(Offset = "0x50")]
    public Vector3 defaultAimingPosition;

    [Token(Token = "0x40103E2")]
    [FieldOffset(Offset = "0x5C")]
    public Vector3 targetPosition;

    [Token(Token = "0x40103E3")]
    [FieldOffset(Offset = "0x68")]
    public Vector2 verticalRotateLimits;

    [Token(Token = "0x40103E4")]
    [FieldOffset(Offset = "0x70")]
    private bool _lastHorizontalRotateRight;

    [Token(Token = "0x40103E5")]
    [FieldOffset(Offset = "0x71")]
    private bool _lastVerticalRotateUp;

    [Token(Token = "0x40103E6")]
    [FieldOffset(Offset = "0x72")]
    private bool _verticalLimitOn;

    [Token(Token = "0x40103E7")]
    [FieldOffset(Offset = "0x74")]
    private float _deltaVerticalAfterBlockAngle;

    [Token(Token = "0x40103E8")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform defaultTargetTransform;

    [Token(Token = "0x40103E9")]
    private const float DELTA_DOT_PRODUCT_VERTICAL = 0.02f;

    [Token(Token = "0x40103EA")]
    private const float DELTA_DOT_PRODUCT_HORIZONTAL = 0.02f;

    [Token(Token = "0x40103EB")]
    private const float SQRT_DIST_TO_USE_AIM_TUNE_ANGLE = 100f;

    [Token(Token = "0x40103EC")]
    private const float AIM_TUNE_ANGLE = 1.5f;

    [Token(Token = "0x170030DB")]
    public bool IsCanShoot
    {
        [Token(Token = "0x6013039")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013039 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsCanShoot__BackingField;
        }
        [Token(Token = "0x601303A")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601303A nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsCanShoot__BackingField = value;
        }
    }

    [Token(Token = "0x170030DC")]
    public float MachineGunAngleToTarget
    {
        [Token(Token = "0x601303B")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601303B nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MachineGunAngleToTarget__BackingField;
        }
        [Token(Token = "0x601303C")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601303C nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MachineGunAngleToTarget__BackingField = value;
        }
    }

    [Token(Token = "0x601303D")]
    [Address(RVA = "0x11E75B0", Offset = "0x11E5FB0", VA = "0x1811E75B0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601303D token=0x601303D RVA=0x11E75B0");
    }

    [Token(Token = "0x601303E")]
    [Address(RVA = "0x11E7680", Offset = "0x11E6080", VA = "0x1811E7680")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601303E token=0x601303E RVA=0x11E7680");
    }

    [Token(Token = "0x601303F")]
    [Address(RVA = "0x11E78C0", Offset = "0x11E62C0", VA = "0x1811E78C0")]
    public void DisableAiming()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601303F token=0x601303F RVA=0x11E78C0");
    }

    [Token(Token = "0x6013040")]
    [Address(RVA = "0x11E7960", Offset = "0x11E6360", VA = "0x1811E7960")]
    public void EnableAimingPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013040 token=0x6013040 RVA=0x11E7960");
    }

    [Token(Token = "0x6013041")]
    [Address(RVA = "0x11E79D0", Offset = "0x11E63D0", VA = "0x1811E79D0")]
    public void EnableAimingObject(Transform targetObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013041 token=0x6013041 RVA=0x11E79D0");
    }

    [Token(Token = "0x6013042")]
    [Address(RVA = "0x11E7A70", Offset = "0x11E6470", VA = "0x1811E7A70")]
    public bool CheckPositionInAimingZone(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013042 token=0x6013042 RVA=0x11E7A70");
    }

    [Token(Token = "0x6013043")]
    [Address(RVA = "0x11E7B50", Offset = "0x11E6550", VA = "0x1811E7B50")]
    private void CalculateMachineGunAngleToTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013043 token=0x6013043 RVA=0x11E7B50");
    }

    [Token(Token = "0x6013044")]
    [Address(RVA = "0x11E7D70", Offset = "0x11E6770", VA = "0x1811E7D70")]
    private void CheckCanShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013044 token=0x6013044 RVA=0x11E7D70");
    }

    [Token(Token = "0x6013045")]
    [Address(RVA = "0x11E7F50", Offset = "0x11E6950", VA = "0x1811E7F50")]
    private bool TargetInAimingZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013045 token=0x6013045 RVA=0x11E7F50");
    }

    [Token(Token = "0x6013046")]
    [Address(RVA = "0x11E8170", Offset = "0x11E6B70", VA = "0x1811E8170")]
    private void HorizontalRotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013046 token=0x6013046 RVA=0x11E8170");
    }

    [Token(Token = "0x6013047")]
    [Address(RVA = "0x11E8750", Offset = "0x11E7150", VA = "0x1811E8750")]
    private void VerticalRotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013047 token=0x6013047 RVA=0x11E8750");
    }

    [Token(Token = "0x6013048")]
    [Address(RVA = "0x11E8C70", Offset = "0x11E7670", VA = "0x1811E8C70")]
    private void VerticalRotateToSide(bool rotateUp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013048 token=0x6013048 RVA=0x11E8C70");
    }

    [Token(Token = "0x6013049")]
    [Address(RVA = "0x11E8DD0", Offset = "0x11E77D0", VA = "0x1811E8DD0")]
    private void HorizontalRotateToSide(bool rotateRight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013049 token=0x6013049 RVA=0x11E8DD0");
    }

    [Token(Token = "0x601304A")]
    [Address(RVA = "0x11E8F20", Offset = "0x11E7920", VA = "0x1811E8F20")]
    private Vector3 GetTargetPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601304A token=0x601304A RVA=0x11E8F20");
    }

    [Token(Token = "0x601304B")]
    [Address(RVA = "0x11E93A0", Offset = "0x11E7DA0", VA = "0x1811E93A0")]
    private float CalcDeltaRotateLimits(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601304B token=0x601304B RVA=0x11E93A0");
    }

    [Token(Token = "0x601304C")]
    [Address(RVA = "0x11E93C0", Offset = "0x11E7DC0", VA = "0x1811E93C0")]
    private bool CheckVerticalRotateLimits(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601304C token=0x601304C RVA=0x11E93C0");
    }

    [Token(Token = "0x601304D")]
    [Address(RVA = "0x11E93E0", Offset = "0x11E7DE0", VA = "0x1811E93E0")]
    public BTRTurretServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601304D token=0x601304D RVA=0x11E93E0");
    }
}
