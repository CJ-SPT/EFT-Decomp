// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Animations;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.ItemInHandSubsystem;
using EFT.WeaponMounting;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B11")]
public sealed class ObservedPlayerStateContext : IObservedPlayerStateContext
{
    [Token(Token = "0x400EE62")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private PlayerAnimator PlayerAnimator__BackingField;

    [Token(Token = "0x400EE63")]
    [FieldOffset(Offset = "0x18")]
    private float _enterTime;

    [Token(Token = "0x400EE64")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private BundleAnimationBones PlayerAnimationBones__BackingField;

    [Token(Token = "0x400EE65")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Vector2 Rotation__BackingField;

    [Token(Token = "0x400EE66")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Quaternion TargetBodyRotation__BackingField;

    [Token(Token = "0x400EE67")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float CurrentTilt__BackingField;

    [Token(Token = "0x400EE68")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private bool IsExitingMountedState__BackingField;

    [Token(Token = "0x400EE69")]
    [FieldOffset(Offset = "0x45")]
    [CompilerGenerated]
    private bool IsInMountedState__BackingField;

    [Token(Token = "0x400EE6A")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Vector3 MountingPoint__BackingField;

    [Token(Token = "0x400EE6B")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private float MountingStartTransitionTime__BackingField;

    [Token(Token = "0x400EE6C")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private float MountingTransitionTime__BackingField;

    [Token(Token = "0x400EE6D")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private float CurrentMountingPointVerticalOffset__BackingField;

    [Token(Token = "0x400EE6E")]
    [FieldOffset(Offset = "0x60")]
    public Action<float> OnEnterMountedState;

    [Token(Token = "0x400EE6F")]
    [FieldOffset(Offset = "0x68")]
    public Action<float> OnExitMountedState;

    [Token(Token = "0x400EE70")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private EMountSideDirection MountingDirection__BackingField;

    [Token(Token = "0x400EE71")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action<EPlayerState, EPlayerState> m_OnStateChanged;

    [Token(Token = "0x400EE72")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<float, float> m_OnGrounded;

    [Token(Token = "0x400EE73")]
    [FieldOffset(Offset = "0x88")]
    private BifacialTransform _playerTransform;

    [Token(Token = "0x400EE74")]
    [FieldOffset(Offset = "0x90")]
    private ICharacterController _characterController;

    [Token(Token = "0x400EE75")]
    [FieldOffset(Offset = "0x98")]
    private ILeftHandController _leftHandController;

    [Token(Token = "0x400EE76")]
    [FieldOffset(Offset = "0xA0")]
    private Dictionary<EPlayerState, BaseObservedPlayerState> _states;

    [Token(Token = "0x400EE77")]
    [FieldOffset(Offset = "0xA8")]
    private BaseObservedPlayerState _currentState;

    [Token(Token = "0x400EE78")]
    [FieldOffset(Offset = "0xB0")]
    private EPlayerState _previousStateName;

    [Token(Token = "0x400EE79")]
    [FieldOffset(Offset = "0xB1")]
    private EPlayerState _currentStateName;

    [Token(Token = "0x400EE7A")]
    [FieldOffset(Offset = "0xB4")]
    private Vector3 _lookDirection;

    [Token(Token = "0x400EE7B")]
    [FieldOffset(Offset = "0xC0")]
    private Vector3 _headRotation;

    [Token(Token = "0x400EE7C")]
    [FieldOffset(Offset = "0xCC")]
    private float _actualLinearSpeed;

    [Token(Token = "0x400EE7D")]
    [FieldOffset(Offset = "0xD0")]
    private Vector3 _actualMotion;

    [Token(Token = "0x400EE7E")]
    [FieldOffset(Offset = "0xDC")]
    private EPlayerPose _currentPlayerPose;

    [Token(Token = "0x400EE7F")]
    [FieldOffset(Offset = "0xE0")]
    private float _characterMovementSpeed;

    [Token(Token = "0x400EE80")]
    [FieldOffset(Offset = "0xE4")]
    private float _poseLevel;

    [Token(Token = "0x400EE81")]
    [FieldOffset(Offset = "0xE8")]
    private float _fallTime;

    [Token(Token = "0x400EE82")]
    [FieldOffset(Offset = "0xEC")]
    private float _handsToBodyAngle;

    [Token(Token = "0x400EE83")]
    [FieldOffset(Offset = "0xF0")]
    private float _handsToBodyAngleForSound;

    [Token(Token = "0x400EE84")]
    [FieldOffset(Offset = "0xF4")]
    private bool _isGrounded;

    [Token(Token = "0x400EE85")]
    [FieldOffset(Offset = "0xF8")]
    private Vector3 _velocity;

    [Token(Token = "0x400EE86")]
    [FieldOffset(Offset = "0x104")]
    private Vector2 _movementDirection;

    [Token(Token = "0x400EE87")]
    [FieldOffset(Offset = "0x10C")]
    private EMovementDirection _discreteDirection;

    [Token(Token = "0x400EE88")]
    [FieldOffset(Offset = "0x110")]
    private RollingMedian _averageRotationSpeed;

    [Token(Token = "0x400EE89")]
    [FieldOffset(Offset = "0x118")]
    private EMovementDirection _prevMovementNonZeroDirection;

    [Token(Token = "0x400EE8A")]
    [FieldOffset(Offset = "0x11C")]
    private float _smoothMovementDirectionTime;

    [Token(Token = "0x400EE8B")]
    [FieldOffset(Offset = "0x120")]
    private float _smoothMovementDirectionDuration;

    [Token(Token = "0x400EE8C")]
    [FieldOffset(Offset = "0x124")]
    private float _lastPoseLevel;

    [Token(Token = "0x400EE8D")]
    [FieldOffset(Offset = "0x128")]
    private EPlayerState _lastState;

    [Token(Token = "0x400EE8E")]
    [FieldOffset(Offset = "0x129")]
    private bool _gotFirstProperPosition;

    [Token(Token = "0x400EE8F")]
    [FieldOffset(Offset = "0x12A")]
    private bool _hasRotationSample;

    [Token(Token = "0x400EE90")]
    [FieldOffset(Offset = "0x12C")]
    private float _smoothedFootYaw;

    [Token(Token = "0x400EE91")]
    [FieldOffset(Offset = "0x130")]
    private float _smoothedAimRotation;

    [Token(Token = "0x400EE92")]
    [FieldOffset(Offset = "0x134")]
    private Vector2 _smoothedMovementDirection;

    [Token(Token = "0x400EE93")]
    [FieldOffset(Offset = "0x13C")]
    private float _smoothedMovementSpeed;

    [Token(Token = "0x400EE94")]
    [FieldOffset(Offset = "0x140")]
    private bool _hasTiltSample;

    [Token(Token = "0x400EE95")]
    [FieldOffset(Offset = "0x148")]
    private readonly ObservedPlayerView _player;

    [Token(Token = "0x400EE96")]
    [FieldOffset(Offset = "0x150")]
    private readonly ObservedPlayerHandsController _observedPlayerHandsController;

    [Token(Token = "0x400EE97")]
    private const float INERTIA = 0.12f;

    [Token(Token = "0x400EE98")]
    private const float POSITION_SMOOTH_RATE = 18f;

    [Token(Token = "0x400EE99")]
    private const float TILT_SMOOTH_RATE = 16f;

    [Token(Token = "0x400EE9A")]
    private const float ROTATION_INPUT_SMOOTH_RATE = 14f;

    [Token(Token = "0x400EE9B")]
    private const float MAX_POSITION_CORRECTION_SPEED = 24f;

    [Token(Token = "0x400EE9C")]
    private const float TELEPORT_SNAP_DISTANCE = 1.75f;

    [Token(Token = "0x400EE9D")]
    private const float MAX_FORCED_ROTATION_SPEED = 540f;

    [Token(Token = "0x400EE9E")]
    private const float MOVEMENT_DIRECTION_SMOOTH_RATE = 14f;

    [Token(Token = "0x400EE9F")]
    private const float MOVEMENT_SPEED_SMOOTH_RATE = 14f;

    [Token(Token = "0x400EEA0")]
    private const float MOVEMENT_STOP_THRESHOLD = 0.01f;

    [Token(Token = "0x400EEA1")]
    [FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private WorldInteractiveObject InteractionDoor__BackingField;

    [Token(Token = "0x400EEA2")]
    [FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private bool InteractionDoorResult__BackingField;

    [Token(Token = "0x400EEA3")]
    [FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private Item InteractionDoorKey__BackingField;

    [Token(Token = "0x170028B3")]
    public ICharacterController CharacterController
    {
        [Token(Token = "0x6010D1D")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "4")]
        get
        {
            // Reimplemented token=0x06010D1D nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._characterController;
        }
    }

    [Token(Token = "0x170028B4")]
    public ILeftHandController LeftHandController
    {
        [Token(Token = "0x6010D1E")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        get
        {
            // Reimplemented token=0x06010D1E nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._leftHandController;
        }
    }

    [Token(Token = "0x170028B5")]
    public PlayerAnimator PlayerAnimator
    {
        [Token(Token = "0x6010D1F")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D1F nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerAnimator__BackingField;
        }
        [Token(Token = "0x6010D20")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D20 token=0x6010D20 RVA=0x700780"); }
    }

    [Token(Token = "0x170028B6")]
    public FirearmsAnimator FirearmsAnimator
    {
        [Token(Token = "0x6010D21")]
        [Address(RVA = "0xFCD5F0", Offset = "0xFCBFF0", VA = "0x180FCD5F0", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D21 token=0x6010D21 RVA=0xFCD5F0"); }
    }

    [Token(Token = "0x170028B7")]
    public ProceduralWeaponAnimation ProceduralWeaponAnimation
    {
        [Token(Token = "0x6010D22")]
        [Address(RVA = "0xFCD620", Offset = "0xFCC020", VA = "0x180FCD620", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D22 token=0x6010D22 RVA=0xFCD620"); }
    }

    [Token(Token = "0x170028B8")]
    public BundleAnimationBones PlayerAnimationBones
    {
        [Token(Token = "0x6010D28")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D28 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerAnimationBones__BackingField;
        }
        [Token(Token = "0x6010D29")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D29 token=0x6010D29 RVA=0x710A20"); }
    }

    [Token(Token = "0x170028B9")]
    public Vector3 LookDirection
    {
        [Token(Token = "0x6010D2A")]
        [Address(RVA = "0xFCDA70", Offset = "0xFCC470", VA = "0x180FCDA70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D2A token=0x6010D2A RVA=0xFCDA70"); }
    }

    [Token(Token = "0x170028BA")]
    public Vector3 HeadRotation
    {
        [Token(Token = "0x6010D2B")]
        [Address(RVA = "0xFCDA90", Offset = "0xFCC490", VA = "0x180FCDA90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D2B token=0x6010D2B RVA=0xFCDA90"); }
    }

    [Token(Token = "0x170028BB")]
    public Vector3 ActualMotion
    {
        [Token(Token = "0x6010D2C")]
        [Address(RVA = "0xFCDAB0", Offset = "0xFCC4B0", VA = "0x180FCDAB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D2C token=0x6010D2C RVA=0xFCDAB0"); }
    }

    [Token(Token = "0x170028BC")]
    public float ActualLinearSpeed
    {
        [Token(Token = "0x6010D2D")]
        [Address(RVA = "0xFCDAD0", Offset = "0xFCC4D0", VA = "0x180FCDAD0")]
        get
        {
            // Reimplemented token=0x06010D2D nativeRVA=0xFCDAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._actualLinearSpeed;
        }
    }

    [Token(Token = "0x170028BD")]
    public EPlayerPose CurrentPose
    {
        [Token(Token = "0x6010D2E")]
        [Address(RVA = "0x729A90", Offset = "0x728490", VA = "0x180729A90")]
        get
        {
            // Reimplemented token=0x06010D2E nativeRVA=0x729A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentPlayerPose;
        }
    }

    [Token(Token = "0x170028BE")]
    public float CharacterMovementSpeed
    {
        [Token(Token = "0x6010D2F")]
        [Address(RVA = "0xFCDAE0", Offset = "0xFCC4E0", VA = "0x180FCDAE0")]
        get
        {
            // Reimplemented token=0x06010D2F nativeRVA=0xFCDAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._characterMovementSpeed;
        }
    }

    [Token(Token = "0x170028BF")]
    public float PoseLevel
    {
        [Token(Token = "0x6010D30")]
        [Address(RVA = "0xFCDAF0", Offset = "0xFCC4F0", VA = "0x180FCDAF0")]
        get
        {
            // Reimplemented token=0x06010D30 nativeRVA=0xFCDAF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._poseLevel;
        }
    }

    [Token(Token = "0x170028C0")]
    public float AverageRotationSpeed
    {
        [Token(Token = "0x6010D31")]
        [Address(RVA = "0xFCDB00", Offset = "0xFCC500", VA = "0x180FCDB00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D31 token=0x6010D31 RVA=0xFCDB00"); }
    }

    [Token(Token = "0x170028C1")]
    public EPlayerState CurrentStateName
    {
        [Token(Token = "0x6010D32")]
        [Address(RVA = "0xFCDB30", Offset = "0xFCC530", VA = "0x180FCDB30")]
        get
        {
            // Reimplemented token=0x06010D32 nativeRVA=0xFCDB30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentStateName;
        }
    }

    [Token(Token = "0x170028C2")]
    public float FallTime
    {
        [Token(Token = "0x6010D33")]
        [Address(RVA = "0xFCDB40", Offset = "0xFCC540", VA = "0x180FCDB40")]
        get
        {
            // Reimplemented token=0x06010D33 nativeRVA=0xFCDB40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fallTime;
        }
    }

    [Token(Token = "0x170028C3")]
    public float HandsToBodyAngleForSound
    {
        [Token(Token = "0x6010D34")]
        [Address(RVA = "0xFCDB50", Offset = "0xFCC550", VA = "0x180FCDB50")]
        get
        {
            // Reimplemented token=0x06010D34 nativeRVA=0xFCDB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._handsToBodyAngleForSound;
        }
    }

    [Token(Token = "0x170028C4")]
    public bool IsGrounded
    {
        [Token(Token = "0x6010D35")]
        [Address(RVA = "0xFCDB60", Offset = "0xFCC560", VA = "0x180FCDB60", Slot = "11")]
        get
        {
            // Reimplemented token=0x06010D35 nativeRVA=0xFCDB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isGrounded;
        }
    }

    [Token(Token = "0x170028C5")]
    public Vector3 Velocity
    {
        [Token(Token = "0x6010D36")]
        [Address(RVA = "0x72C700", Offset = "0x72B100", VA = "0x18072C700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D36 token=0x6010D36 RVA=0x72C700"); }
    }

    [Token(Token = "0x170028C6")]
    public Vector2 MovementDirection
    {
        [Token(Token = "0x6010D37")]
        [Address(RVA = "0xFCDB70", Offset = "0xFCC570", VA = "0x180FCDB70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D37 token=0x6010D37 RVA=0xFCDB70"); }
    }

    [Token(Token = "0x170028C7")]
    public float Yaw
    {
        [Token(Token = "0x6010D38")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D38 token=0x6010D38 RVA=0x8BCB50"); }
    }

    [Token(Token = "0x170028C8")]
    public float Pitch
    {
        [Token(Token = "0x6010D39")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D39 token=0x6010D39 RVA=0x8E9200"); }
    }

    [Token(Token = "0x170028C9")]
    public Quaternion HandsRotation
    {
        [Token(Token = "0x6010D3A")]
        [Address(RVA = "0xFCDB90", Offset = "0xFCC590", VA = "0x180FCDB90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D3A token=0x6010D3A RVA=0xFCDB90"); }
    }

    [Token(Token = "0x170028CA")]
    public Vector2 Rotation
    {
        [Token(Token = "0x6010D3B")]
        [Address(RVA = "0xFCDC30", Offset = "0xFCC630", VA = "0x180FCDC30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D3B token=0x6010D3B RVA=0xFCDC30"); }
        [Token(Token = "0x6010D3C")]
        [Address(RVA = "0xEBD8D0", Offset = "0xEBC2D0", VA = "0x180EBD8D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D3C token=0x6010D3C RVA=0xEBD8D0"); }
    }

    [Token(Token = "0x170028CB")]
    public Quaternion TargetBodyRotation
    {
        [Token(Token = "0x6010D3D")]
        [Address(RVA = "0xCD24C0", Offset = "0xCD0EC0", VA = "0x180CD24C0", Slot = "8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D3D token=0x6010D3D RVA=0xCD24C0"); }
        [Token(Token = "0x6010D3E")]
        [Address(RVA = "0xEBD8E0", Offset = "0xEBC2E0", VA = "0x180EBD8E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D3E token=0x6010D3E RVA=0xEBD8E0"); }
    }

    [Token(Token = "0x170028CC")]
    public Vector3 BodyPosition
    {
        [Token(Token = "0x6010D3F")]
        [Address(RVA = "0xFCDC50", Offset = "0xFCC650", VA = "0x180FCDC50", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D3F token=0x6010D3F RVA=0xFCDC50"); }
    }

    [Token(Token = "0x170028CD")]
    public Quaternion BodyRotation
    {
        [Token(Token = "0x6010D40")]
        [Address(RVA = "0xFCDC90", Offset = "0xFCC690", VA = "0x180FCDC90", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D40 token=0x6010D40 RVA=0xFCDC90"); }
    }

    [Token(Token = "0x170028CE")]
    public EPlayerState PreviousStateName
    {
        [Token(Token = "0x6010D41")]
        [Address(RVA = "0xBD0070", Offset = "0xBCEA70", VA = "0x180BD0070")]
        get
        {
            // Reimplemented token=0x06010D41 nativeRVA=0xBD0070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._previousStateName;
        }
    }

    [Token(Token = "0x170028CF")]
    public float CurrentTilt
    {
        [Token(Token = "0x6010D42")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D42 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentTilt__BackingField;
        }
        [Token(Token = "0x6010D43")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010D43 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentTilt__BackingField = value;
        }
    }

    [Token(Token = "0x170028D0")]
    public float CurrentAnimatorTilt
    {
        [Token(Token = "0x6010D44")]
        [Address(RVA = "0xFCDCD0", Offset = "0xFCC6D0", VA = "0x180FCDCD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D44 token=0x6010D44 RVA=0xFCDCD0"); }
    }

    [Token(Token = "0x170028D1")]
    public bool IsExitingMountedState
    {
        [Token(Token = "0x6010D45")]
        [Address(RVA = "0x8A8D90", Offset = "0x8A7790", VA = "0x1808A8D90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D45 nativeRVA=0x8A8D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsExitingMountedState__BackingField;
        }
        [Token(Token = "0x6010D46")]
        [Address(RVA = "0x8A8DA0", Offset = "0x8A77A0", VA = "0x1808A8DA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010D46 nativeRVA=0x8A8DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsExitingMountedState__BackingField = value;
        }
    }

    [Token(Token = "0x170028D2")]
    public bool IsInMountedState
    {
        [Token(Token = "0x6010D47")]
        [Address(RVA = "0x8A8DB0", Offset = "0x8A77B0", VA = "0x1808A8DB0", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D47 nativeRVA=0x8A8DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInMountedState__BackingField;
        }
        [Token(Token = "0x6010D48")]
        [Address(RVA = "0x8A8DC0", Offset = "0x8A77C0", VA = "0x1808A8DC0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010D48 nativeRVA=0x8A8DC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInMountedState__BackingField = value;
        }
    }

    [Token(Token = "0x170028D3")]
    public Vector3 MountingPoint
    {
        [Token(Token = "0x6010D49")]
        [Address(RVA = "0xFCDD10", Offset = "0xFCC710", VA = "0x180FCDD10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D49 token=0x6010D49 RVA=0xFCDD10"); }
        [Token(Token = "0x6010D4A")]
        [Address(RVA = "0xFCDD30", Offset = "0xFCC730", VA = "0x180FCDD30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D4A token=0x6010D4A RVA=0xFCDD30"); }
    }

    [Token(Token = "0x170028D4")]
    public float MountingStartTransitionTime
    {
        [Token(Token = "0x6010D4B")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D4B nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MountingStartTransitionTime__BackingField;
        }
        [Token(Token = "0x6010D4C")]
        [Address(RVA = "0xE7E6E0", Offset = "0xE7D0E0", VA = "0x180E7E6E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010D4C nativeRVA=0xE7E6E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MountingStartTransitionTime__BackingField = value;
        }
    }

    [Token(Token = "0x170028D5")]
    public float MountingTransitionTime
    {
        [Token(Token = "0x6010D4D")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D4D nativeRVA=0x927B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MountingTransitionTime__BackingField;
        }
        [Token(Token = "0x6010D4E")]
        [Address(RVA = "0xE83490", Offset = "0xE81E90", VA = "0x180E83490")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010D4E nativeRVA=0xE83490.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MountingTransitionTime__BackingField = value;
        }
    }

    [Token(Token = "0x170028D6")]
    public float CurrentMountingPointVerticalOffset
    {
        [Token(Token = "0x6010D4F")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D4F nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentMountingPointVerticalOffset__BackingField;
        }
        [Token(Token = "0x6010D50")]
        [Address(RVA = "0xD99320", Offset = "0xD97D20", VA = "0x180D99320")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010D50 nativeRVA=0xD99320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentMountingPointVerticalOffset__BackingField = value;
        }
    }

    [Token(Token = "0x170028D7")]
    public EMountSideDirection MountingDirection
    {
        [Token(Token = "0x6010D51")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D51 nativeRVA=0xFCDD40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MountingDirection__BackingField;
        }
        [Token(Token = "0x6010D52")]
        [Address(RVA = "0xFCDD50", Offset = "0xFCC750", VA = "0x180FCDD50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010D52 nativeRVA=0xFCDD50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MountingDirection__BackingField = value;
        }
    }

    [Token(Token = "0x170028D8")]
    public WorldInteractiveObject InteractionDoor
    {
        [Token(Token = "0x6010D7C")]
        [Address(RVA = "0x809690", Offset = "0x808090", VA = "0x180809690", Slot = "17")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D7C nativeRVA=0x809690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractionDoor__BackingField;
        }
        [Token(Token = "0x6010D7D")]
        [Address(RVA = "0x8096A0", Offset = "0x8080A0", VA = "0x1808096A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D7D token=0x6010D7D RVA=0x8096A0"); }
    }

    [Token(Token = "0x170028D9")]
    public bool InteractionDoorResult
    {
        [Token(Token = "0x6010D7E")]
        [Address(RVA = "0xFD2410", Offset = "0xFD0E10", VA = "0x180FD2410", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D7E nativeRVA=0xFD2410.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractionDoorResult__BackingField;
        }
        [Token(Token = "0x6010D7F")]
        [Address(RVA = "0xFD2420", Offset = "0xFD0E20", VA = "0x180FD2420")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010D7F nativeRVA=0xFD2420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InteractionDoorResult__BackingField = value;
        }
    }

    [Token(Token = "0x170028DA")]
    public Item InteractionDoorKey
    {
        [Token(Token = "0x6010D80")]
        [Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D80 nativeRVA=0x809770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractionDoorKey__BackingField;
        }
        [Token(Token = "0x6010D81")]
        [Address(RVA = "0x809780", Offset = "0x808180", VA = "0x180809780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D81 token=0x6010D81 RVA=0x809780"); }
    }

    [Token(Token = "0x1400033C")]
    public event Action<EPlayerState, EPlayerState> OnStateChanged
    {
        [Token(Token = "0x6010D53")]
        [Address(RVA = "0xFCDD60", Offset = "0xFCC760", VA = "0x180FCDD60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D53 token=0x6010D53 RVA=0xFCDD60"); }
        [Token(Token = "0x6010D54")]
        [Address(RVA = "0xFCDE70", Offset = "0xFCC870", VA = "0x180FCDE70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D54 token=0x6010D54 RVA=0xFCDE70"); }
    }

    [Token(Token = "0x1400033D")]
    public event Action<float, float> OnGrounded
    {
        [Token(Token = "0x6010D55")]
        [Address(RVA = "0xFCDF80", Offset = "0xFCC980", VA = "0x180FCDF80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D55 token=0x6010D55 RVA=0xFCDF80"); }
        [Token(Token = "0x6010D56")]
        [Address(RVA = "0xFCE0A0", Offset = "0xFCCAA0", VA = "0x180FCE0A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D56 token=0x6010D56 RVA=0xFCE0A0"); }
    }

    [Token(Token = "0x6010D23")]
    [Address(RVA = "0xFCD650", Offset = "0xFCC050", VA = "0x180FCD650", Slot = "22")]
    public void CreateKeyInHand(Item key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D23 token=0x6010D23 RVA=0xFCD650");
    }

    [Token(Token = "0x6010D24")]
    [Address(RVA = "0xFCD6B0", Offset = "0xFCC0B0", VA = "0x180FCD6B0", Slot = "23")]
    public void DestroyKeyInHand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D24 token=0x6010D24 RVA=0xFCD6B0");
    }

    [Token(Token = "0x6010D25")]
    [Address(RVA = "0xFCD830", Offset = "0xFCC230", VA = "0x180FCD830", Slot = "24")]
    public void SetIKInteract(GripPose grip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D25 token=0x6010D25 RVA=0xFCD830");
    }

    [Token(Token = "0x6010D26")]
    [Address(RVA = "0xFCD900", Offset = "0xFCC300", VA = "0x180FCD900", Slot = "25")]
    public float UpdateIKInteract()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D26 token=0x6010D26 RVA=0xFCD900");
    }

    [Token(Token = "0x6010D27")]
    [Address(RVA = "0xFCD9A0", Offset = "0xFCC3A0", VA = "0x180FCD9A0", Slot = "26")]
    public void ClearIKInteract()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D27 token=0x6010D27 RVA=0xFCD9A0");
    }

    [Token(Token = "0x6010D57")]
    [Address(RVA = "0xFCE1C0", Offset = "0xFCCBC0", VA = "0x180FCE1C0")]
    public ObservedPlayerStateContext(ObservedPlayerView player, ObservedPlayerHandsController observedPlayerHandsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D57 token=0x6010D57 RVA=0xFCE1C0");
    }

    [Token(Token = "0x6010D58")]
    [Address(RVA = "0xFCE5C0", Offset = "0xFCCFC0", VA = "0x180FCE5C0")]
    private void InitializationStates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D58 token=0x6010D58 RVA=0xFCE5C0");
    }

    [Token(Token = "0x6010D59")]
    [Address(RVA = "0xFCF990", Offset = "0xFCE390", VA = "0x180FCF990")]
    public BaseMovementState CreateInstanceState(EPlayerState name, int stateNameHash, bool createUnique)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D59 token=0x6010D59 RVA=0xFCF990");
    }

    [Token(Token = "0x6010D5A")]
    [Address(RVA = "0xFCFA90", Offset = "0xFCE490", VA = "0x180FCFA90", Slot = "5")]
    public void OnStateEnter(BaseMovementState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D5A token=0x6010D5A RVA=0xFCFA90");
    }

    [Token(Token = "0x6010D5B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void OnStateExit(BaseMovementState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D5B token=0x6010D5B RVA=0x6C2000");
    }

    [Token(Token = "0x6010D5C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void OnStateMove(BaseMovementState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D5C token=0x6010D5C RVA=0x6C2000");
    }

    [Token(Token = "0x6010D5D")]
    [Address(RVA = "0xFCFC60", Offset = "0xFCE660", VA = "0x180FCFC60")]
    public void SetBodyPosition(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D5D token=0x6010D5D RVA=0xFCFC60");
    }

    [Token(Token = "0x6010D5E")]
    [Address(RVA = "0xFD0150", Offset = "0xFCEB50", VA = "0x180FD0150")]
    public void SetMovementDirection(Vector2 movementDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D5E token=0x6010D5E RVA=0xFD0150");
    }

    [Token(Token = "0x6010D5F")]
    [Address(RVA = "0xFD02B0", Offset = "0xFCECB0", VA = "0x180FD02B0")]
    public void SetPose(EPlayerPose pose, float poseLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D5F token=0x6010D5F RVA=0xFD02B0");
    }

    [Token(Token = "0x6010D60")]
    [Address(RVA = "0xFD0320", Offset = "0xFCED20", VA = "0x180FD0320")]
    public void SetTilt(float tilt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D60 token=0x6010D60 RVA=0xFD0320");
    }

    [Token(Token = "0x6010D61")]
    [Address(RVA = "0xFD0460", Offset = "0xFCEE60", VA = "0x180FD0460")]
    public void RefreshTilt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D61 token=0x6010D61 RVA=0xFD0460");
    }

    [Token(Token = "0x6010D62")]
    [Address(RVA = "0xFD04C0", Offset = "0xFCEEC0", VA = "0x180FD04C0")]
    public void SetStep(int step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D62 token=0x6010D62 RVA=0xFD04C0");
    }

    [Token(Token = "0x6010D63")]
    [Address(RVA = "0xFD0500", Offset = "0xFCEF00", VA = "0x180FD0500")]
    public void SetTransitionSpeed(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D63 token=0x6010D63 RVA=0xFD0500");
    }

    [Token(Token = "0x6010D64")]
    [Address(RVA = "0xFD0540", Offset = "0xFCEF40", VA = "0x180FD0540")]
    public void SetBlindFire(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D64 token=0x6010D64 RVA=0xFD0540");
    }

    [Token(Token = "0x6010D65")]
    [Address(RVA = "0xFD0690", Offset = "0xFCF090", VA = "0x180FD0690")]
    public ObservedPlayerAnimatorModel ProcessState(ObservedPlayerAnimatorModel model, ObservedPlayerMovementModel state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D65 token=0x6010D65 RVA=0xFD0690");
    }

    [Token(Token = "0x6010D66")]
    [Address(RVA = "0xFD0700", Offset = "0xFCF100", VA = "0x180FD0700")]
    public void InitStates(IPlayerStateContainerBehaviour[] playerStates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D66 token=0x6010D66 RVA=0xFD0700");
    }

    [Token(Token = "0x6010D67")]
    [Address(RVA = "0xFD0B50", Offset = "0xFCF550", VA = "0x180FD0B50", Slot = "13")]
    public void SetRotation(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D67 token=0x6010D67 RVA=0xFD0B50");
    }

    [Token(Token = "0x6010D68")]
    [Address(RVA = "0xFD0B80", Offset = "0xFCF580", VA = "0x180FD0B80")]
    public void ForceHandsLookRotation(Vector2 yawPitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D68 token=0x6010D68 RVA=0xFD0B80");
    }

    [Token(Token = "0x6010D69")]
    [Address(RVA = "0xFD0BB0", Offset = "0xFCF5B0", VA = "0x180FD0BB0")]
    public void SetRotations(float aimRotation, Quaternion footRotation, Vector3 headRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D69 token=0x6010D69 RVA=0xFD0BB0");
    }

    [Token(Token = "0x6010D6A")]
    [Address(RVA = "0xFD1620", Offset = "0xFD0020", VA = "0x180FD1620")]
    public void CalculateHandToBodyRotationForSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D6A token=0x6010D6A RVA=0xFD1620");
    }

    [Token(Token = "0x6010D6B")]
    [Address(RVA = "0xFD18F0", Offset = "0xFD02F0", VA = "0x180FD18F0")]
    public void SetMovementSpeed(float movementSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D6B token=0x6010D6B RVA=0xFD18F0");
    }

    [Token(Token = "0x6010D6C")]
    [Address(RVA = "0xFD19E0", Offset = "0xFD03E0", VA = "0x180FD19E0")]
    public void SetSprintSpeed(float sprintSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D6C token=0x6010D6C RVA=0xFD19E0");
    }

    [Token(Token = "0x6010D6D")]
    [Address(RVA = "0x72C720", Offset = "0x72B120", VA = "0x18072C720")]
    public void SetVelocity(Vector3 velocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D6D token=0x6010D6D RVA=0x72C720");
    }

    [Token(Token = "0x6010D6E")]
    [Address(RVA = "0xFD1A20", Offset = "0xFD0420", VA = "0x180FD1A20")]
    public void SetGrounded(bool isGrounded, float lastFallHeight, float lastJumpHeight, float fallTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D6E token=0x6010D6E RVA=0xFD1A20");
    }

    [Token(Token = "0x6010D6F")]
    [Address(RVA = "0xFD1AA0", Offset = "0xFD04A0", VA = "0x180FD1AA0")]
    public void SetPoseLevel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D6F token=0x6010D6F RVA=0xFD1AA0");
    }

    [Token(Token = "0x6010D70")]
    [Address(RVA = "0xFD1DD0", Offset = "0xFD07D0", VA = "0x180FD1DD0")]
    public void AddForceReact(Vector2 force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D70 token=0x6010D70 RVA=0xFD1DD0");
    }

    [Token(Token = "0x6010D71")]
    [Address(RVA = "0xFD1E00", Offset = "0xFD0800", VA = "0x180FD1E00")]
    public void SetDiscreteDirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D71 token=0x6010D71 RVA=0xFD1E00");
    }

    [Token(Token = "0x6010D72")]
    [Address(RVA = "0xFD1EE0", Offset = "0xFD08E0", VA = "0x180FD1EE0")]
    private void SetSmoothDiscreteDirection(EMovementDirection direction, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D72 token=0x6010D72 RVA=0xFD1EE0");
    }

    [Token(Token = "0x6010D73")]
    [Address(RVA = "0xFD2160", Offset = "0xFD0B60", VA = "0x180FD2160")]
    private void SetMovementDiscreteDirection(EMovementDirection direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D73 token=0x6010D73 RVA=0xFD2160");
    }

    [Token(Token = "0x6010D74")]
    [Address(RVA = "0xFD21C0", Offset = "0xFD0BC0", VA = "0x180FD21C0")]
    public void SetUpDiscreteDirection(EMovementDirection direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D74 token=0x6010D74 RVA=0xFD21C0");
    }

    [Token(Token = "0x6010D75")]
    [Address(RVA = "0xFD2200", Offset = "0xFD0C00", VA = "0x180FD2200")]
    public void EnableDoorBreachInteraction(bool breachResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D75 token=0x6010D75 RVA=0xFD2200");
    }

    [Token(Token = "0x6010D76")]
    [Address(RVA = "0xFD2250", Offset = "0xFD0C50", VA = "0x180FD2250")]
    public void EnableDoorInteraction(bool approached)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D76 token=0x6010D76 RVA=0xFD2250");
    }

    [Token(Token = "0x6010D77")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetInteractInHands(bool interacting, int animation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D77 token=0x6010D77 RVA=0x6C2000");
    }

    [Token(Token = "0x6010D78")]
    [Address(RVA = "0xFD2280", Offset = "0xFD0C80", VA = "0x180FD2280")]
    public Vector3 PlayerColliderPointOnCenterAxis(float relativeHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D78 token=0x6010D78 RVA=0xFD2280");
    }

    [Token(Token = "0x6010D79")]
    [Address(RVA = "0xFD23B0", Offset = "0xFD0DB0", VA = "0x180FD23B0", Slot = "14")]
    public void EnableApproached(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D79 token=0x6010D79 RVA=0xFD23B0");
    }

    [Token(Token = "0x6010D7A")]
    [Address(RVA = "0xFD23D0", Offset = "0xFD0DD0", VA = "0x180FD23D0", Slot = "15")]
    public void EnableKick(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D7A token=0x6010D7A RVA=0xFD23D0");
    }

    [Token(Token = "0x6010D7B")]
    [Address(RVA = "0xFD23F0", Offset = "0xFD0DF0", VA = "0x180FD23F0", Slot = "16")]
    public void EnableKickSucceed(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D7B token=0x6010D7B RVA=0xFD23F0");
    }

    [Token(Token = "0x6010D82")]
    [Address(RVA = "0xFD2430", Offset = "0xFD0E30", VA = "0x180FD2430", Slot = "27")]
    public void EnterStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D82 token=0x6010D82 RVA=0xFD2430");
    }

    [Token(Token = "0x6010D83")]
    [Address(RVA = "0xFD25E0", Offset = "0xFD0FE0", VA = "0x180FD25E0", Slot = "28")]
    public void UpdateStationaryWeaponPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D83 token=0x6010D83 RVA=0xFD25E0");
    }

    [Token(Token = "0x6010D84")]
    [Address(RVA = "0xFD2600", Offset = "0xFD1000", VA = "0x180FD2600", Slot = "29")]
    public void ExitFromStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D84 token=0x6010D84 RVA=0xFD2600");
    }

    [Token(Token = "0x6010D85")]
    [Address(RVA = "0xFD2620", Offset = "0xFD1020", VA = "0x180FD2620", Slot = "30")]
    public void ObservedSetLeftStanceState(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D85 token=0x6010D85 RVA=0xFD2620");
    }

    [Token(Token = "0x6010D86")]
    [Address(RVA = "0xFD26A0", Offset = "0xFD10A0", VA = "0x180FD26A0", Slot = "31")]
    public void ObservedSetAnimatorLeftStanceToCacheValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D86 token=0x6010D86 RVA=0xFD26A0");
    }

    [Token(Token = "0x6010D87")]
    [Address(RVA = "0xFD26F0", Offset = "0xFD10F0", VA = "0x180FD26F0", Slot = "32")]
    public void ObservedDisableLeftStanceAnim()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D87 token=0x6010D87 RVA=0xFD26F0");
    }
}
