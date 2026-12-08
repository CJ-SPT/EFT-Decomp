// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BD2")]
public class JumpPlayerState : MovementState
{
    [Token(Token = "0x2001BD3")]
    protected enum EJumpState
    {
        [Token(Token = "0x400A1EC")]
        PushingFromTheGround,

        [Token(Token = "0x400A1ED")]
        Jump,

        [Token(Token = "0x400A1EE")]
        Bumbped,
    }

    [Token(Token = "0x400A1D6")]
    [FieldOffset(Offset = "0xA0")]
    private Vector2 _moveDirection;

    [Token(Token = "0x400A1D7")]
    [FieldOffset(Offset = "0xA8")]
    protected Vector3 _initialNormalizedDirection;

    [Token(Token = "0x400A1D8")]
    [FieldOffset(Offset = "0xB4")]
    private float _currentMagnitude;

    [Token(Token = "0x400A1D9")]
    [FieldOffset(Offset = "0xB8")]
    private float _initialMagnitude;

    [Token(Token = "0x400A1DA")]
    [FieldOffset(Offset = "0xBC")]
    protected Vector3 _liftForce;

    [Token(Token = "0x400A1DB")]
    [FieldOffset(Offset = "0xC8")]
    protected bool _isSprintWasPreviousState;

    [Token(Token = "0x400A1DC")]
    [FieldOffset(Offset = "0xCC")]
    private float _stateTime;

    [Token(Token = "0x400A1DD")]
    [FieldOffset(Offset = "0xD0")]
    private float _liftDelay;

    [Token(Token = "0x400A1DE")]
    [FieldOffset(Offset = "0xD4")]
    protected EJumpState _jumpState;

    [Token(Token = "0x400A1DF")]
    [FieldOffset(Offset = "0xD8")]
    private float _peakTime;

    [Token(Token = "0x400A1E0")]
    [FieldOffset(Offset = "0xDC")]
    private float _skilledBoost;

    [Token(Token = "0x400A1E1")]
    [FieldOffset(Offset = "0xE0")]
    private int _framesWithoutMotion;

    [Token(Token = "0x400A1E2")]
    private const float MoveDirectionThreshold = 0.1f;

    [Token(Token = "0x400A1E3")]
    private const int MaxFramesWithoutMotion = 3;

    [Token(Token = "0x400A1E4")]
    [FieldOffset(Offset = "0xE4")]
    private LayerMask _grounderLayers;

    [Token(Token = "0x400A1E5")]
    [FieldOffset(Offset = "0xE8")]
    private float _initialLevelPose;

    [Token(Token = "0x400A1E6")]
    [FieldOffset(Offset = "0xEC")]
    private float _lastPlayerHeight;

    [Token(Token = "0x400A1E7")]
    [FieldOffset(Offset = "0xF0")]
    private bool _hasLastHeight;

    [Token(Token = "0x400A1E8")]
    [FieldOffset(Offset = "0xF4")]
    private float _potentialH;

    [Token(Token = "0x400A1E9")]
    [FieldOffset(Offset = "0xF8")]
    private float _timeDescending;

    [Token(Token = "0x400A1EA")]
    [FieldOffset(Offset = "0xFC")]
    private Vector3 _currentLiftforce;

    [Token(Token = "0x600B6A1")]
    [Address(RVA = "0x8A0AE0", Offset = "0x89F4E0", VA = "0x1808A0AE0")]
    public JumpPlayerState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6A1 token=0x600B6A1 RVA=0x8A0AE0");
    }

    [Token(Token = "0x600B6A2")]
    [Address(RVA = "0x8A0B50", Offset = "0x89F550", VA = "0x1808A0B50", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6A2 token=0x600B6A2 RVA=0x8A0B50");
    }

    [Token(Token = "0x600B6A3")]
    [Address(RVA = "0x8A14E0", Offset = "0x89FEE0", VA = "0x1808A14E0", Slot = "13")]
    public override void ResetInertia()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6A3 token=0x600B6A3 RVA=0x8A14E0");
    }

    [Token(Token = "0x600B6A4")]
    [Address(RVA = "0x8A1670", Offset = "0x8A0070", VA = "0x1808A1670", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6A4 token=0x600B6A4 RVA=0x8A1670");
    }

    [Token(Token = "0x600B6A5")]
    [Address(RVA = "0x8A18E0", Offset = "0x8A02E0", VA = "0x1808A18E0", Slot = "14")]
    protected override void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6A5 token=0x600B6A5 RVA=0x8A18E0");
    }

    [Token(Token = "0x600B6A6")]
    [Address(RVA = "0x8A1D20", Offset = "0x8A0720", VA = "0x1808A1D20")]
    private void Halt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6A6 token=0x600B6A6 RVA=0x8A1D20");
    }

    [Token(Token = "0x600B6A7")]
    [Address(RVA = "0x8A1D80", Offset = "0x8A0780", VA = "0x1808A1D80", Slot = "48")]
    protected virtual void ApplyMovementAndRotation(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6A7 token=0x600B6A7 RVA=0x8A1D80");
    }

    [Token(Token = "0x600B6A8")]
    [Address(RVA = "0x8A1FA0", Offset = "0x8A09A0", VA = "0x1808A1FA0", Slot = "40")]
    public override void EnableSprint(bool enable, bool isToggle = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6A8 token=0x600B6A8 RVA=0x8A1FA0");
    }

    [Token(Token = "0x600B6A9")]
    [Address(RVA = "0x8A2000", Offset = "0x8A0A00", VA = "0x1808A2000")]
    private void ProcessJumpMovement(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6A9 token=0x600B6A9 RVA=0x8A2000");
    }

    [Token(Token = "0x600B6AA")]
    [Address(RVA = "0x8A0AD0", Offset = "0x89F4D0", VA = "0x1808A0AD0", Slot = "23")]
    public override void Move(Vector2 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6AA token=0x600B6AA RVA=0x8A0AD0");
    }

    [Token(Token = "0x600B6AB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "34")]
    public override void SetTilt(float tilt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6AB token=0x600B6AB RVA=0x6C2000");
    }
}
