// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BEC")]
public class RollPlayerState : PronePlayerState
{
    [Token(Token = "0x400A349")]
    private const float MIN_TIME_FOR_SMOOTH_LS_RESET = 0.5f;

    [Token(Token = "0x400A34A")]
    private const float MAX_TIME_FOR_SMOOTH_LS_RESET = 0.8f;

    [Token(Token = "0x400A34B")]
    [FieldOffset(Offset = "0xC0")]
    private float _smoothedYawRotation;

    [Token(Token = "0x400A34C")]
    [FieldOffset(Offset = "0xC4")]
    private float _enterYaw;

    [Token(Token = "0x400A34D")]
    [FieldOffset(Offset = "0xC8")]
    private float _normalTime;

    [Token(Token = "0x400A34E")]
    [FieldOffset(Offset = "0xCC")]
    private bool _leftStanceSmoothReseted;

    [Token(Token = "0x400A34F")]
    [FieldOffset(Offset = "0xD0")]
    private Vector2 _outVelocity;

    [Token(Token = "0x600B955")]
    [Address(RVA = "0x8ACED0", Offset = "0x8AB8D0", VA = "0x1808ACED0")]
    public RollPlayerState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B955 token=0x600B955 RVA=0x8ACED0");
    }

    [Token(Token = "0x600B956")]
    [Address(RVA = "0x8ACF30", Offset = "0x8AB930", VA = "0x1808ACF30", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B956 token=0x600B956 RVA=0x8ACF30");
    }

    [Token(Token = "0x600B957")]
    [Address(RVA = "0x8AD2C0", Offset = "0x8ABCC0", VA = "0x1808AD2C0", Slot = "9")]
    public override void ReEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B957 token=0x600B957 RVA=0x8AD2C0");
    }

    [Token(Token = "0x600B958")]
    [Address(RVA = "0x8AD300", Offset = "0x8ABD00", VA = "0x1808AD300", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B958 token=0x600B958 RVA=0x8AD300");
    }

    [Token(Token = "0x600B959")]
    [Address(RVA = "0x8AD530", Offset = "0x8ABF30", VA = "0x1808AD530")]
    private void UpdateRotation(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B959 token=0x600B959 RVA=0x8AD530");
    }

    [Token(Token = "0x600B95A")]
    [Address(RVA = "0x8AD840", Offset = "0x8AC240", VA = "0x1808AD840", Slot = "48")]
    public virtual void UpdateYawLimit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B95A token=0x600B95A RVA=0x8AD840");
    }

    [Token(Token = "0x600B95B")]
    [Address(RVA = "0x8ACE00", Offset = "0x8AB800", VA = "0x1808ACE00", Slot = "24")]
    public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B95B token=0x600B95B RVA=0x8ACE00");
    }

    [Token(Token = "0x600B95C")]
    [Address(RVA = "0x8AD9D0", Offset = "0x8AC3D0", VA = "0x1808AD9D0", Slot = "14")]
    protected override void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B95C token=0x600B95C RVA=0x8AD9D0");
    }

    [Token(Token = "0x600B95D")]
    [Address(RVA = "0x8ADAA0", Offset = "0x8AC4A0", VA = "0x1808ADAA0")]
    private void SmoothResetLeftStanceToCacheValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B95D token=0x600B95D RVA=0x8ADAA0");
    }

    [Token(Token = "0x600B95E")]
    [Address(RVA = "0x8AD2C0", Offset = "0x8ABCC0", VA = "0x1808AD2C0")]
    private void DisableLeftStanceOnEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B95E token=0x600B95E RVA=0x8AD2C0");
    }

    [Token(Token = "0x600B95F")]
    [Address(RVA = "0x8ADB30", Offset = "0x8AC530", VA = "0x1808ADB30", Slot = "20")]
    protected override void ProcessAnimatorMovement(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B95F token=0x600B95F RVA=0x8ADB30");
    }

    [Token(Token = "0x600B960")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "34")]
    public override void SetTilt(float tilt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B960 token=0x600B960 RVA=0x6C2000");
    }

    [Token(Token = "0x600B961")]
    [Address(RVA = "0x8ADC20", Offset = "0x8AC620", VA = "0x1808ADC20", Slot = "43")]
    public override void SetStep(int step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B961 token=0x600B961 RVA=0x8ADC20");
    }

    [Token(Token = "0x600B962")]
    [Address(RVA = "0x8ADCF0", Offset = "0x8AC6F0", VA = "0x1808ADCF0", Slot = "36")]
    public override void Jump()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B962 token=0x600B962 RVA=0x8ADCF0");
    }
}
