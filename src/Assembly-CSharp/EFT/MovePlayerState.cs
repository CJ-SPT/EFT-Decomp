// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BD7")]
public class MovePlayerState : MovementState
{
    [Token(Token = "0x400A1FD")]
    [FieldOffset(Offset = "0x0")]
    private static float MAX_WITHOUT_MOVE_CALL;

    [Token(Token = "0x400A1FE")]
    [FieldOffset(Offset = "0xA0")]
    protected bool IsStateHasExit;

    [Token(Token = "0x400A1FF")]
    [FieldOffset(Offset = "0xA4")]
    protected Vector2 InertiaDirection;

    [Token(Token = "0x400A200")]
    [FieldOffset(Offset = "0xAC")]
    protected Vector2 LastNonZeroDirectionInput;

    [Token(Token = "0x400A201")]
    [FieldOffset(Offset = "0xB4")]
    protected Vector2 LastDirectionInput;

    [Token(Token = "0x400A202")]
    [FieldOffset(Offset = "0xBC")]
    protected float TransitionCoef;

    [Token(Token = "0x400A203")]
    [FieldOffset(Offset = "0xC0")]
    private float _timeWithoutInput;

    [Token(Token = "0x400A204")]
    [FieldOffset(Offset = "0xC4")]
    private float _smoothedYawRotation;

    [Token(Token = "0x400A205")]
    [FieldOffset(Offset = "0xC8")]
    private bool _sprintPressedAndPostponed;

    [Token(Token = "0x400A206")]
    private const float SPRINT_POSE_THRESHOLD = 0.7f;

    [Token(Token = "0x400A207")]
    [FieldOffset(Offset = "0xCC")]
    private float _timeWithOutExternalMoveCall;

    [Token(Token = "0x400A208")]
    [FieldOffset(Offset = "0xD0")]
    private bool _moveCalled;

    [Token(Token = "0x400A209")]
    [FieldOffset(Offset = "0xD4")]
    private Vector2 _speed;

    [Token(Token = "0x400A20A")]
    [FieldOffset(Offset = "0xDC")]
    private Vector2 _velocity;

    [Token(Token = "0x400A20B")]
    [FieldOffset(Offset = "0xE4")]
    private Vector2 _velocity2;

    [Token(Token = "0x400A20C")]
    [FieldOffset(Offset = "0xEC")]
    private float _previousSpeed;

    [Token(Token = "0x400A20D")]
    [FieldOffset(Offset = "0xF0")]
    private Vector3 _original;

    [Token(Token = "0x400A20E")]
    [FieldOffset(Offset = "0xFC")]
    private float _targetSpeed;

    [Token(Token = "0x400A20F")]
    [FieldOffset(Offset = "0x100")]
    private float _lowerRange;

    [Token(Token = "0x400A210")]
    [FieldOffset(Offset = "0x104")]
    private float _speedAcceleration;

    [Token(Token = "0x400A211")]
    [FieldOffset(Offset = "0x108")]
    private float _directionSpeedAcceleration;

    [Token(Token = "0x400A212")]
    [FieldOffset(Offset = "0x10C")]
    private float _initialSidestepValue;

    [Token(Token = "0x400A213")]
    [FieldOffset(Offset = "0x110")]
    private bool _resetSidestepValue;

    [Token(Token = "0x400A214")]
    [FieldOffset(Offset = "0x114")]
    private float _resetSidestepTime;

    [Token(Token = "0x400A215")]
    [FieldOffset(Offset = "0x118")]
    private float _resetSidestepDuration;

    [Token(Token = "0x400A216")]
    [FieldOffset(Offset = "0x11C")]
    private EMovementDirection prevMovementNonZeroDirection;

    [Token(Token = "0x400A217")]
    [FieldOffset(Offset = "0x120")]
    private float smoothMovementDirectionTime;

    [Token(Token = "0x400A218")]
    [FieldOffset(Offset = "0x124")]
    private float smoothMovementDirectionDuration;

    [Token(Token = "0x400A219")]
    [FieldOffset(Offset = "0x128")]
    [CompilerGenerated]
    private readonly float velocityThreshold__BackingField;

    [Token(Token = "0x400A21A")]
    [FieldOffset(Offset = "0x12C")]
    [CompilerGenerated]
    private bool velocityThresholdReached__BackingField;

    [Token(Token = "0x400A21B")]
    [FieldOffset(Offset = "0x130")]
    private float moveTime;

    [Token(Token = "0x400A21C")]
    [FieldOffset(Offset = "0x134")]
    private Vector2 nextDirection;

    [Token(Token = "0x400A21D")]
    [FieldOffset(Offset = "0x13C")]
    private Vector2 prevDirection;

    [Token(Token = "0x400A21E")]
    [FieldOffset(Offset = "0x144")]
    private Vector2 _rawDirection;

    [Token(Token = "0x17001B4D")]
    protected virtual float velocityThreshold
    {
        [Token(Token = "0x600B6C2")]
        [Address(RVA = "0x8A3080", Offset = "0x8A1A80", VA = "0x1808A3080", Slot = "48")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B6C2 nativeRVA=0x8A3080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.velocityThreshold__BackingField;
        }
    }

    [Token(Token = "0x17001B4E")]
    protected virtual bool velocityThresholdReached
    {
        [Token(Token = "0x600B6C3")]
        [Address(RVA = "0x8A3090", Offset = "0x8A1A90", VA = "0x1808A3090", Slot = "49")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B6C3 nativeRVA=0x8A3090.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.velocityThresholdReached__BackingField;
        }
        [Token(Token = "0x600B6C4")]
        [Address(RVA = "0x8A30A0", Offset = "0x8A1AA0", VA = "0x1808A30A0", Slot = "50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600B6C4 nativeRVA=0x8A30A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.velocityThresholdReached__BackingField = value;
        }
    }

    [Token(Token = "0x17001B4F")]
    public bool FirstNonZeroDirection
    {
        [Token(Token = "0x600B6C5")]
        [Address(RVA = "0x8A30B0", Offset = "0x8A1AB0", VA = "0x1808A30B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6C5 token=0x600B6C5 RVA=0x8A30B0"); }
    }

    [Token(Token = "0x17001B50")]
    public bool FirstZeroDirection
    {
        [Token(Token = "0x600B6C6")]
        [Address(RVA = "0x8A3170", Offset = "0x8A1B70", VA = "0x1808A3170")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6C6 token=0x600B6C6 RVA=0x8A3170"); }
    }

    [Token(Token = "0x600B6C1")]
    [Address(RVA = "0x8A2FF0", Offset = "0x8A19F0", VA = "0x1808A2FF0")]
    public MovePlayerState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6C1 token=0x600B6C1 RVA=0x8A2FF0");
    }

    [Token(Token = "0x600B6C7")]
    [Address(RVA = "0x8A3230", Offset = "0x8A1C30", VA = "0x1808A3230", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6C7 token=0x600B6C7 RVA=0x8A3230");
    }

    [Token(Token = "0x600B6C8")]
    [Address(RVA = "0x78D750", Offset = "0x78C150", VA = "0x18078D750", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6C8 token=0x600B6C8 RVA=0x78D750");
    }

    [Token(Token = "0x600B6C9")]
    [Address(RVA = "0x8A3790", Offset = "0x8A2190", VA = "0x1808A3790", Slot = "14")]
    protected override void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6C9 token=0x600B6C9 RVA=0x8A3790");
    }

    [Token(Token = "0x600B6CA")]
    [Address(RVA = "0x8A3C10", Offset = "0x8A2610", VA = "0x1808A3C10", Slot = "51")]
    protected virtual bool HasNoInputForLongTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6CA token=0x600B6CA RVA=0x8A3C10");
    }

    [Token(Token = "0x600B6CB")]
    [Address(RVA = "0x8A3C80", Offset = "0x8A2680", VA = "0x1808A3C80", Slot = "52")]
    protected virtual void UpdateRotationAndPosition(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6CB token=0x600B6CB RVA=0x8A3C80");
    }

    [Token(Token = "0x600B6CC")]
    [Address(RVA = "0x8A3CC0", Offset = "0x8A26C0", VA = "0x1808A3CC0")]
    protected void UpdateRotation(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6CC token=0x600B6CC RVA=0x8A3CC0");
    }

    [Token(Token = "0x600B6CD")]
    [Address(RVA = "0x8A40A0", Offset = "0x8A2AA0", VA = "0x1808A40A0", Slot = "53")]
    protected virtual void UpdatePosition(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6CD token=0x600B6CD RVA=0x8A40A0");
    }

    [Token(Token = "0x600B6CE")]
    [Address(RVA = "0x8A4140", Offset = "0x8A2B40", VA = "0x1808A4140")]
    private void UpdateMovementDirection(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6CE token=0x600B6CE RVA=0x8A4140");
    }

    [Token(Token = "0x600B6CF")]
    [Address(RVA = "0x8A4DC0", Offset = "0x8A37C0", VA = "0x1808A4DC0")]
    protected void ProcessDirection(float deltaTime, float smoothTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6CF token=0x600B6CF RVA=0x8A4DC0");
    }

    [Token(Token = "0x600B6D0")]
    [Address(RVA = "0x8A5110", Offset = "0x8A3B10", VA = "0x1808A5110", Slot = "23")]
    public override void Move(Vector2 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6D0 token=0x600B6D0 RVA=0x8A5110");
    }

    [Token(Token = "0x600B6D1")]
    [Address(RVA = "0x8A5130", Offset = "0x8A3B30", VA = "0x1808A5130", Slot = "40")]
    public override void EnableSprint(bool enabled, bool isToggle = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6D1 token=0x600B6D1 RVA=0x8A5130");
    }

    [Token(Token = "0x600B6D2")]
    [Address(RVA = "0x8A0470", Offset = "0x89EE70", VA = "0x1808A0470", Slot = "36")]
    public override void Jump()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6D2 token=0x600B6D2 RVA=0x8A0470");
    }

    [Token(Token = "0x600B6D3")]
    [Address(RVA = "0x8A04E0", Offset = "0x89EEE0", VA = "0x1808A04E0", Slot = "37")]
    public override void Vaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6D3 token=0x600B6D3 RVA=0x8A04E0");
    }

    [Token(Token = "0x600B6D4")]
    [Address(RVA = "0x8A52C0", Offset = "0x8A3CC0", VA = "0x1808A52C0", Slot = "31")]
    public override void ChangePose(float poseDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6D4 token=0x600B6D4 RVA=0x8A52C0");
    }

    [Token(Token = "0x600B6D5")]
    [Address(RVA = "0x8A5390", Offset = "0x8A3D90", VA = "0x1808A5390")]
    private void SetSmoothDiscreteDirection(EMovementDirection direction, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6D5 token=0x600B6D5 RVA=0x8A5390");
    }

    [Token(Token = "0x600B6D6")]
    [Address(RVA = "0x8A5590", Offset = "0x8A3F90", VA = "0x1808A5590")]
    private void SetMovementDiscreteDirection(EMovementDirection direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6D6 token=0x600B6D6 RVA=0x8A5590");
    }

    [Token(Token = "0x600B6D7")]
    [Address(RVA = "0x8A55E0", Offset = "0x8A3FE0", VA = "0x1808A55E0")]
    private void TransformDirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6D7 token=0x600B6D7 RVA=0x8A55E0");
    }

    [Token(Token = "0x600B6D8")]
    [Address(RVA = "0x8A5640", Offset = "0x8A4040", VA = "0x1808A5640")]
    private void InverseTransformDirection(Vector3 inertia)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6D8 token=0x600B6D8 RVA=0x8A5640");
    }

    [Token(Token = "0x600B6D9")]
    [Address(RVA = "0x8A5700", Offset = "0x8A4100", VA = "0x1808A5700")]
    private Vector2 ConvertDirectionFromLocalToGlobal(Vector2 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6D9 token=0x600B6D9 RVA=0x8A5700");
    }

    [Token(Token = "0x600B6DA")]
    [Address(RVA = "0x8A5770", Offset = "0x8A4170", VA = "0x1808A5770")]
    private Vector2 ConvertDirectionFromGlobalToLocal(Vector2 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6DA token=0x600B6DA RVA=0x8A5770");
    }

    [Token(Token = "0x600B6DB")]
    [Address(RVA = "0x8A57E0", Offset = "0x8A41E0", VA = "0x1808A57E0")]
    static MovePlayerState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6DB token=0x600B6DB RVA=0x8A57E0");
    }
}
