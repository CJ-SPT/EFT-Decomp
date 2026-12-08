// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.WeaponMounting;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.WeaponMountingStates;

[Token(Token = "0x20028D0")]
public sealed class IdleWeaponMountingState : MovementState
{
    [Token(Token = "0x400E3EA")]
    [FieldOffset(Offset = "0xA0")]
    private readonly IMountingMovementSettings _movementSettings;

    [Token(Token = "0x400E3EB")]
    [FieldOffset(Offset = "0xA8")]
    private readonly Player _player;

    [Token(Token = "0x400E3EC")]
    private const float MAX_MOUNTING_POINT_OFFSET = -0.1f;

    [Token(Token = "0x400E3ED")]
    private const float POSSIBLE_POSITON_DELTASQR = 0.008f;

    [Token(Token = "0x400E3EE")]
    private const float DOWN_PITCH_CHECKER_RAY_DIST = 0.04f;

    [Token(Token = "0x400E3EF")]
    private const float DOWN_PITCH_LIMITATION_THRESHOLD = 2f;

    [Token(Token = "0x400E3F0")]
    [FieldOffset(Offset = "0xB0")]
    private PlayerMountingPointData _mountingPointData;

    [Token(Token = "0x400E3F1")]
    [FieldOffset(Offset = "0xB8")]
    private Vector2 _startHandsRotation;

    [Token(Token = "0x400E3F2")]
    [FieldOffset(Offset = "0xC0")]
    private Quaternion _startBodyRotation;

    [Token(Token = "0x400E3F3")]
    [FieldOffset(Offset = "0xD0")]
    private float _timer;

    [Token(Token = "0x400E3F4")]
    [FieldOffset(Offset = "0xD4")]
    private Vector3 _startPos;

    [Token(Token = "0x400E3F5")]
    [FieldOffset(Offset = "0xE0")]
    private bool _cachedCompass;

    [Token(Token = "0x400E3F6")]
    [FieldOffset(Offset = "0xE4")]
    private float _targetPitchAngle;

    [Token(Token = "0x400E3F7")]
    [FieldOffset(Offset = "0xE8")]
    private float _targetYawAngle;

    [Token(Token = "0x400E3F8")]
    [FieldOffset(Offset = "0xEC")]
    private float _startingTilt;

    [Token(Token = "0x400E3F9")]
    [FieldOffset(Offset = "0xF0")]
    private float _targetTilt;

    [Token(Token = "0x400E3FA")]
    [FieldOffset(Offset = "0xF4")]
    private int _mountSideDirection;

    [Token(Token = "0x400E3FB")]
    [FieldOffset(Offset = "0xF8")]
    private float _enterRotation;

    [Token(Token = "0x400E3FC")]
    [FieldOffset(Offset = "0xFC")]
    private float _currentRotation;

    [Token(Token = "0x400E3FD")]
    [FieldOffset(Offset = "0x100")]
    private float _maxRotation;

    [Token(Token = "0x400E3FE")]
    [FieldOffset(Offset = "0x104")]
    private bool _exiting;

    [Token(Token = "0x400E3FF")]
    [FieldOffset(Offset = "0x108")]
    private float _currentDownLimit;

    [Token(Token = "0x400E400")]
    [FieldOffset(Offset = "0x10C")]
    private bool _downLimitSetted;

    [Token(Token = "0x400E401")]
    [FieldOffset(Offset = "0x110")]
    private Ray _dynamicDownLimitRay;

    [Token(Token = "0x170026A8")]
    private float UpPitchLimit
    {
        [Token(Token = "0x6010057")]
        [Address(RVA = "0xECB400", Offset = "0xEC9E00", VA = "0x180ECB400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010057 token=0x6010057 RVA=0xECB400"); }
    }

    [Token(Token = "0x170026A9")]
    private float DownPitchLimit
    {
        [Token(Token = "0x6010058")]
        [Address(RVA = "0x702D90", Offset = "0x701790", VA = "0x180702D90")]
        get
        {
            // Reimplemented token=0x06010058 nativeRVA=0x702D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentDownLimit;
        }
    }

    [Token(Token = "0x6010056")]
    [Address(RVA = "0xECB210", Offset = "0xEC9C10", VA = "0x180ECB210")]
    public IdleWeaponMountingState(MovementContext movementContext, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010056 token=0x6010056 RVA=0xECB210");
    }

    [Token(Token = "0x6010059")]
    [Address(RVA = "0xECB420", Offset = "0xEC9E20", VA = "0x180ECB420", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010059 token=0x6010059 RVA=0xECB420");
    }

    [Token(Token = "0x601005A")]
    [Address(RVA = "0xECBE30", Offset = "0xECA830", VA = "0x180ECBE30")]
    public void StartExiting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601005A token=0x601005A RVA=0xECBE30");
    }

    [Token(Token = "0x601005B")]
    [Address(RVA = "0xECBF70", Offset = "0xECA970", VA = "0x180ECBF70", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601005B token=0x601005B RVA=0xECBF70");
    }

    [Token(Token = "0x601005C")]
    [Address(RVA = "0xECC2D0", Offset = "0xECACD0", VA = "0x180ECC2D0", Slot = "14")]
    protected override void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601005C token=0x601005C RVA=0xECC2D0");
    }

    [Token(Token = "0x601005D")]
    [Address(RVA = "0xECC770", Offset = "0xECB170", VA = "0x180ECC770")]
    private void UpdatePlayerBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601005D token=0x601005D RVA=0xECC770");
    }

    [Token(Token = "0x601005E")]
    [Address(RVA = "0xECC8D0", Offset = "0xECB2D0", VA = "0x180ECC8D0")]
    private void UpdatePoseLevel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601005E token=0x601005E RVA=0xECC8D0");
    }

    [Token(Token = "0x601005F")]
    [Address(RVA = "0xECC9B0", Offset = "0xECB3B0", VA = "0x180ECC9B0")]
    private void TryApproachTargetPosition(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601005F token=0x601005F RVA=0xECC9B0");
    }

    [Token(Token = "0x6010060")]
    [Address(RVA = "0xECD100", Offset = "0xECBB00", VA = "0x180ECD100")]
    private void UpdateCurrentTilt(float currentRotationFactor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010060 token=0x6010060 RVA=0xECD100");
    }

    [Token(Token = "0x6010061")]
    [Address(RVA = "0xECD290", Offset = "0xECBC90", VA = "0x180ECD290")]
    private void CalculateDynamicDownLimit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010061 token=0x6010061 RVA=0xECD290");
    }

    [Token(Token = "0x6010062")]
    [Address(RVA = "0xECD380", Offset = "0xECBD80", VA = "0x180ECD380", Slot = "24")]
    public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010062 token=0x6010062 RVA=0xECD380");
    }

    [Token(Token = "0x6010063")]
    [Address(RVA = "0xECD900", Offset = "0xECC300", VA = "0x180ECD900", Slot = "23")]
    public override void Move(Vector2 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010063 token=0x6010063 RVA=0xECD900");
    }

    [Token(Token = "0x6010064")]
    [Address(RVA = "0xECD950", Offset = "0xECC350", VA = "0x180ECD950", Slot = "34")]
    public override void SetTilt(float tilt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010064 token=0x6010064 RVA=0xECD950");
    }

    [Token(Token = "0x6010065")]
    [Address(RVA = "0x8A0550", Offset = "0x89EF50", VA = "0x1808A0550", Slot = "41")]
    public override void EnableBreath(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010065 token=0x6010065 RVA=0x8A0550");
    }

    [Token(Token = "0x6010066")]
    [Address(RVA = "0xECD980", Offset = "0xECC380", VA = "0x180ECD980", Slot = "36")]
    public override void Jump()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010066 token=0x6010066 RVA=0xECD980");
    }

    [Token(Token = "0x6010067")]
    [Address(RVA = "0xECDA20", Offset = "0xECC420", VA = "0x180ECDA20", Slot = "38")]
    public override void Prone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010067 token=0x6010067 RVA=0xECDA20");
    }

    [Token(Token = "0x6010068")]
    [Address(RVA = "0xECDAC0", Offset = "0xECC4C0", VA = "0x180ECDAC0", Slot = "46")]
    public override void BlindFire(int b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010068 token=0x6010068 RVA=0xECDAC0");
    }

    [Token(Token = "0x6010069")]
    [Address(RVA = "0xECDB70", Offset = "0xECC570", VA = "0x180ECDB70", Slot = "31")]
    public override void ChangePose(float poseDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010069 token=0x6010069 RVA=0xECDB70");
    }

    [Token(Token = "0x601006A")]
    [Address(RVA = "0xECDC20", Offset = "0xECC620", VA = "0x180ECDC20", Slot = "43")]
    public override void SetStep(int step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601006A token=0x601006A RVA=0xECDC20");
    }

    [Token(Token = "0x601006B")]
    [Address(RVA = "0xECDCD0", Offset = "0xECC6D0", VA = "0x180ECDCD0", Slot = "37")]
    public override void Vaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601006B token=0x601006B RVA=0xECDCD0");
    }

    [Token(Token = "0x601006C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "40")]
    public override void EnableSprint(bool enable, bool isToggle = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601006C token=0x601006C RVA=0x6C2000");
    }

    [Token(Token = "0x601006D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "32")]
    public override void ChangeSpeed(float speedDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601006D token=0x601006D RVA=0x6C2000");
    }

    [Token(Token = "0x601006E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "33")]
    public override void SetBlindFireAnim(float blindFire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601006E token=0x601006E RVA=0x6C2000");
    }
}
