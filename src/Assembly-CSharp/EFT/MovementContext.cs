// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using EFT.ObstacleCollision;
using EFT.Vaulting;
using EFT.WeaponMounting;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BDA")]
public class MovementContext : IVaultingContext
{
    [Token(Token = "0x2001BDB")]
    public delegate void OnStateChangeDelegate(EPlayerState previousState, EPlayerState nextState);

    [Token(Token = "0x2001BDC")]
    public delegate void OnClientAnimatorStateIndexChangedDelegate(int oldStateHashIndex, int newStateHashIndex);

    [Serializable]
    [Token(Token = "0x2001BDD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A307")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A308")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<IPlayerStateContainerBehaviour, int> _003C_003E9__595_0;

        [Token(Token = "0x400A309")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<IPlayerStateContainerBehaviour, int> _003C_003E9__595_1;

        [Token(Token = "0x400A30A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<IPlayerStateContainerBehaviour, EPlayerState> _003C_003E9__595_2;

        [Token(Token = "0x600B8C2")]
        [Address(RVA = "0x8A5AC0", Offset = "0x8A44C0", VA = "0x1808A5AC0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8C2 token=0x600B8C2 RVA=0x8A5AC0");
        }

        [Token(Token = "0x600B8C3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8C3 token=0x600B8C3 RVA=0x6C2000");
        }

        [Token(Token = "0x600B8C4")]
        [Address(RVA = "0x8A5B60", Offset = "0x8A4560", VA = "0x1808A5B60")]
        internal int _003CCreateStatesHashTable_003Eb__595_0(IPlayerStateContainerBehaviour x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8C4 token=0x600B8C4 RVA=0x8A5B60");
        }

        [Token(Token = "0x600B8C5")]
        [Address(RVA = "0x8A5BB0", Offset = "0x8A45B0", VA = "0x1808A5BB0")]
        internal int _003CCreateStatesHashTable_003Eb__595_1(IPlayerStateContainerBehaviour x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8C5 token=0x600B8C5 RVA=0x8A5BB0");
        }

        [Token(Token = "0x600B8C6")]
        [Address(RVA = "0x8A5C00", Offset = "0x8A4600", VA = "0x1808A5C00")]
        internal EPlayerState _003CCreateStatesHashTable_003Eb__595_2(IPlayerStateContainerBehaviour x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8C6 token=0x600B8C6 RVA=0x8A5C00");
        }

        [Token(Token = "0x600B8C7")]
        [Address(RVA = "0x8A5C50", Offset = "0x8A4650", VA = "0x1808A5C50")]
        internal void _003C_002Ecctor_003Eb__824_0(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8C7 token=0x600B8C7 RVA=0x8A5C50");
        }

        [Token(Token = "0x600B8C8")]
        [Address(RVA = "0x8A6700", Offset = "0x8A5100", VA = "0x1808A6700")]
        internal void _003C_002Ecctor_003Eb__824_1(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8C8 token=0x600B8C8 RVA=0x8A6700");
        }

        [Token(Token = "0x600B8C9")]
        [Address(RVA = "0x8A6D80", Offset = "0x8A5780", VA = "0x1808A6D80")]
        internal void _003C_002Ecctor_003Eb__824_2(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8C9 token=0x600B8C9 RVA=0x8A6D80");
        }

        [Token(Token = "0x600B8CA")]
        [Address(RVA = "0x8A73E0", Offset = "0x8A5DE0", VA = "0x1808A73E0")]
        internal void _003C_002Ecctor_003Eb__824_3(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8CA token=0x600B8CA RVA=0x8A73E0");
        }

        [Token(Token = "0x600B8CB")]
        [Address(RVA = "0x8A7C80", Offset = "0x8A6680", VA = "0x1808A7C80")]
        internal void _003C_002Ecctor_003Eb__824_4(Player player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8CB token=0x600B8CB RVA=0x8A7C80");
        }

        [Token(Token = "0x600B8CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003C_002Ecctor_003Eb__824_5(Player _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8CC token=0x600B8CC RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001BDE")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass231_0
    {
        [Token(Token = "0x400A30B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public MovementContext _003C_003E4__this;

        [Token(Token = "0x400A30C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public EPhysicalCondition conditions;
    }

    [Token(Token = "0x2001BDF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass779_0
    {
        [Token(Token = "0x400A30D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public MovementContext _003C_003E4__this;

        [Token(Token = "0x400A30E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action<Player.AbstractHandsController, Player.AbstractHandsController> callback;

        [Token(Token = "0x600B8CD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass779_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8CD token=0x600B8CD RVA=0x6C2000");
        }

        [Token(Token = "0x600B8CE")]
        [Address(RVA = "0x8A8380", Offset = "0x8A6D80", VA = "0x1808A8380")]
        internal void _003CSetStationaryWeapon_003Eg__Subscription_007C0(
            Player.AbstractHandsController controller,
            Player.AbstractHandsController handsController
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8CE token=0x600B8CE RVA=0x8A8380");
        }
    }

    [Token(Token = "0x2001BE0")]
    [CompilerGenerated]
    private sealed class _003CPlayerAnimatorSetWeaponIdSmooth_003Ed__668 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400A30F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400A310")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400A311")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MovementContext _003C_003E4__this;

        [Token(Token = "0x400A312")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PlayerAnimator.EWeaponAnimationType index;

        [Token(Token = "0x400A313")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private float _003CcurrentWeaponTypeFloat_003E5__2;

        [Token(Token = "0x400A314")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private float _003CnewWeaponTypeFloat_003E5__3;

        [Token(Token = "0x17001BDA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600B8D2")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8D2 token=0x600B8D2 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001BDB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600B8D4")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8D4 token=0x600B8D4 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600B8CF")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPlayerAnimatorSetWeaponIdSmooth_003Ed__668(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8CF token=0x600B8CF RVA=0x6C2010");
        }

        [Token(Token = "0x600B8D0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8D0 token=0x600B8D0 RVA=0x6C2000");
        }

        [Token(Token = "0x600B8D1")]
        [Address(RVA = "0x8A8700", Offset = "0x8A7100", VA = "0x1808A8700", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8D1 token=0x600B8D1 RVA=0x8A8700");
        }

        [Token(Token = "0x600B8D3")]
        [Address(RVA = "0x8A8A50", Offset = "0x8A7450", VA = "0x1808A8A50", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8D3 token=0x600B8D3 RVA=0x8A8A50");
        }
    }

    [Token(Token = "0x2001BE1")]
    [CompilerGenerated]
    private sealed class _003CUnignoreCollision_003Ed__635 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400A315")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400A316")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400A317")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MovementContext _003C_003E4__this;

        [Token(Token = "0x17001BDC")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600B8D8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8D8 token=0x600B8D8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001BDD")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600B8DA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8DA token=0x600B8DA RVA=0x765DD0"); }
        }

        [Token(Token = "0x600B8D5")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CUnignoreCollision_003Ed__635(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8D5 token=0x600B8D5 RVA=0x6C2010");
        }

        [Token(Token = "0x600B8D6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8D6 token=0x600B8D6 RVA=0x6C2000");
        }

        [Token(Token = "0x600B8D7")]
        [Address(RVA = "0x8A8A90", Offset = "0x8A7490", VA = "0x1808A8A90", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8D7 token=0x600B8D7 RVA=0x8A8A90");
        }

        [Token(Token = "0x600B8D9")]
        [Address(RVA = "0x8A8D50", Offset = "0x8A7750", VA = "0x1808A8D50", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8D9 token=0x600B8D9 RVA=0x8A8D50");
        }
    }

    [Token(Token = "0x400A232")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    protected BifacialTransform _playerTransform;

    [Token(Token = "0x400A233")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public InteractionInfo InteractionInfo;

    [Token(Token = "0x400A234")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private float _slopeTreshold;

    [Token(Token = "0x400A235")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    protected Player _player;

    [Token(Token = "0x400A236")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private bool _isBot;

    [Token(Token = "0x400A237")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private Func<ICharacterController> _characterControllerGetter;

    [Token(Token = "0x400A238")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public BaseMovementState PickUpState;

    [Token(Token = "0x400A239")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private BaseMovementState OverridenControlsState__BackingField;

    [Token(Token = "0x400A23A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public BaseMovementState OverridenState;

    [Token(Token = "0x400A23B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public BaseMovementState PlantState;

    [Token(Token = "0x400A23C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public BaseMovementState IdleWeaponMountingState;

    [Token(Token = "0x400A23D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public int BlindFire;

    [Token(Token = "0x400A23E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    public bool IgnoreDeltaMovement;

    [Token(Token = "0x400A23F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public float FreefallTime;

    [Token(Token = "0x400A240")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    private EMovementDirection _discreteDirection;

    [Token(Token = "0x400A241")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private float _smoothedPoseLevel;

    [Token(Token = "0x400A242")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    private float _poseLevel;

    [Token(Token = "0x400A243")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public bool CanSlope;

    [Token(Token = "0x400A244")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
    protected float _handsToBodyAngle;

    [Token(Token = "0x400A245")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private float _smoothedCharacterMovementSpeed;

    [Token(Token = "0x400A246")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private float _sprintSpeed;

    [Token(Token = "0x400A247")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private float _lastSprintTime;

    [Token(Token = "0x400A248")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    private float _tilt;

    [Token(Token = "0x400A249")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private float _smoothedTilt;

    [Token(Token = "0x400A24A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    private int _step;

    [Token(Token = "0x400A24B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Vector2 _movementDirection;

    [Token(Token = "0x400A24C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private Vector2 _rotation;

    [Token(Token = "0x400A24D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Vector2 _previousRotation;

    [Token(Token = "0x400A24E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    public float CheckGroundedRayDistance;

    [Token(Token = "0x400A24F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
    public float CheckGroundedCastedSphereContraction;

    [Token(Token = "0x400A250")]
    private const float IGNORE_GROUND_AFTER_JUMP_TIME = 0.25f;

    [Token(Token = "0x400A251")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private List<Collider> _ignoredColliders;

    [Token(Token = "0x400A252")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private Collider[] _coroutineColliders;

    [Token(Token = "0x400A253")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private float _lastSpeedCovertCheck;

    [Token(Token = "0x400A254")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
    private float _nextStepNoise;

    [Token(Token = "0x400A255")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private float _nextJumpNoise;

    [Token(Token = "0x400A256")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private IObstacleCollisionFacade _obstacleCollisionFacade;

    [Token(Token = "0x400A257")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private RollingMedian AverageRotationSpeed__BackingField;

    [Token(Token = "0x400A258")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    protected RaycastHitData _groundHit;

    [Token(Token = "0x400A259")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [CanBeNull]
    protected SpeedLimiter _speedLimiter;

    [Token(Token = "0x400A25A")]
    public const float TIME_TO_STRAIGHTEN_UP = 2f;

    [Token(Token = "0x400A25B")]
    private const float CC_PRONE_STEP_OFFSET = 0.15f;

    [Token(Token = "0x400A25C")]
    private const float CC_NORMAL_STEP_OFFSET = 0.25f;

    [Token(Token = "0x400A25D")]
    private const float CC_PRONE_SLOPLE_LIMIT = 45f;

    [Token(Token = "0x400A25E")]
    private const float CC_NORMAL_SLOPLE_LIMIT = 60f;

    [Token(Token = "0x400A25F")]
    public const float COVERT_MOVEMENT_THRESHOLD = 0.4f;

    [Token(Token = "0x400A260")]
    public const float COVERT_MOVEMENT_BLEND_RANGE = 0.2f;

    [Token(Token = "0x400A261")]
    private const float SPRINT_RESTART_DELAY = 0.4f;

    [Token(Token = "0x400A262")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    public float CovertEfficiency;

    [Token(Token = "0x400A263")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x134")]
    public bool SoftSurface;

    [Token(Token = "0x400A264")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x135")]
    private bool _patrolStatus;

    [Token(Token = "0x400A265")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private float _relativeSpeed;

    [Token(Token = "0x400A266")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x13C")]
    protected LayerMask _groundMask;

    [Token(Token = "0x400A267")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private LayerMask _groundMaskPlusWater;

    [Token(Token = "0x400A268")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x144")]
    protected LayerMask _groundMaskPlusPlayer;

    [Token(Token = "0x400A269")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private int _grounderMask;

    [Token(Token = "0x400A26A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
    private Vector2 _yawLimit;

    [Token(Token = "0x400A26B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x154")]
    private Vector2 _pitchLimit;

    [Token(Token = "0x400A26C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
    private Vector2 _pitchTargetLimit;

    [Token(Token = "0x400A26D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x164")]
    private Vector3 _prevSecPos;

    [Token(Token = "0x400A26E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private float _straightenTimer;

    [Token(Token = "0x400A26F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [CompilerGenerated]
    private Action<EPhysicalCondition, EPhysicalCondition> m_PhysicalConditionChanged;

    [Token(Token = "0x400A270")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private Action _unsubFromSprintExit;

    [Token(Token = "0x400A271")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [CompilerGenerated]
    private Action<ECantRotate> m_OnCantRotate;

    [Token(Token = "0x400A272")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private EPhysicalCondition _physicalCondition;

    [Token(Token = "0x400A273")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    protected readonly Collider[] _overlapColliders;

    [Token(Token = "0x400A274")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    [CompilerGenerated]
    private Action<float, float, float, int> m_OnMaxSpeedChangedEvent;

    [Token(Token = "0x400A275")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    [CompilerGenerated]
    private Action m_OnCharacterControllerSpeedLimitChanged;

    [Token(Token = "0x400A276")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    public bool NextBreachResult;

    [Token(Token = "0x400A277")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B1")]
    private bool _speedLimitIsDirty;

    [Token(Token = "0x400A278")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B4")]
    [CompilerGenerated]
    private float StateSpeedLimit__BackingField;

    [Token(Token = "0x400A279")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    [CompilerGenerated]
    private float StateSprintSpeedLimit__BackingField;

    [Token(Token = "0x400A27A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1BC")]
    public float LevelOnApproachStart;

    [Token(Token = "0x400A27B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    [CompilerGenerated]
    private bool IsAxesIgnored__BackingField;

    [Token(Token = "0x400A27C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private Action _unsubscribeOnStrengthSkillLevelChanged;

    [Token(Token = "0x400A27D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private LeftStanceController _leftStanceController;

    [Token(Token = "0x400A27E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private (Player.ESpeedLimit cause, float time) _nextSpeedLimitToExpire;

    [Token(Token = "0x400A27F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private bool _isInPronePose;

    [Token(Token = "0x400A280")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E1")]
    private bool _isAutoVaultingEnabled;

    [Token(Token = "0x400A281")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    [CompilerGenerated]
    private BaseMovementState CurrentState__BackingField;

    [Token(Token = "0x400A282")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    [CompilerGenerated]
    private BaseMovementState PreviousState__BackingField;

    [Token(Token = "0x400A283")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    [CompilerGenerated]
    private OnStateChangeDelegate m_OnStateChanged;

    [Token(Token = "0x400A284")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    [CompilerGenerated]
    private Action<int> m_OnPoseChanged;

    [Token(Token = "0x400A285")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    public BindableState<bool> CanUseProp;

    [Token(Token = "0x400A286")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    [CompilerGenerated]
    private OnClientAnimatorStateIndexChangedDelegate m_OnClientAnimatorStateIndexChanged;

    [Token(Token = "0x400A287")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    private int _currentClientAnimatorStateIndex;

    [Token(Token = "0x400A288")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    public WorldInteractiveObject.InteractionParameters InteractionParameters;

    [Token(Token = "0x400A289")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    [CompilerGenerated]
    private float LastDeltaTime__BackingField;

    [Token(Token = "0x400A28A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x25C")]
    private float _timeSinceLastJump;

    [Token(Token = "0x400A28B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    private bool _inMountedState;

    [Token(Token = "0x400A28C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x264")]
    private float _inertiaAppliedTime;

    [Token(Token = "0x400A28D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    protected float TiltInertia;

    [Token(Token = "0x400A28E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x26C")]
    private float _maxTiltStep;

    [Token(Token = "0x400A28F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    private float _tiltStepMultiplier;

    [Token(Token = "0x400A290")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x274")]
    private float _prevTilt;

    [Token(Token = "0x400A291")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    private float _levelOnJumpEnd;

    [Token(Token = "0x400A292")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x27C")]
    private float _speedOnJumpEnd;

    [Token(Token = "0x400A293")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    private RaycastHit _predictionHit;

    [Token(Token = "0x400A294")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
    private float _inertiaBackwardCoef;

    [Token(Token = "0x400A295")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B4")]
    private float _maxTiltSpeed;

    [Token(Token = "0x400A296")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
    private bool _isImpostorCastTried;

    [Token(Token = "0x400A297")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
    private ImpostorCharacterController _impostorCC;

    [Token(Token = "0x400A298")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
    private bool _isActiveHandsToBodyRotation;

    [Token(Token = "0x400A299")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
    private Dictionary<Player.ESpeedLimit, float> _speedLimits;

    [Token(Token = "0x400A29A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2D8")]
    private Dictionary<Player.ESpeedLimit, float> _speedLimitTimings;

    [Token(Token = "0x400A29B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E0")]
    private List<ObstacleCollider> _enteredObstacles;

    [Token(Token = "0x400A29C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2E8")]
    private bool _disablesVaultingByObstacles;

    [Token(Token = "0x400A29D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2EC")]
    private int _bushZoneCount;

    [Token(Token = "0x400A29E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F0")]
    [CompilerGenerated]
    private Action<float, int> m_OnSmoothedPoseLevelChange;

    [Token(Token = "0x400A29F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2F8")]
    public float MountedSmoothedTilt;

    [Token(Token = "0x400A2A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2FC")]
    public float MountedSmoothedTiltForCamera;

    [Token(Token = "0x400A2A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x300")]
    private MovingPlatform _platform;

    [Token(Token = "0x400A2A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x308")]
    [CompilerGenerated]
    private Vector3 PlatformMotion__BackingField;

    [Token(Token = "0x400A2A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x314")]
    public Quaternion PlatformRotation;

    [Token(Token = "0x400A2A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x324")]
    private bool _isOnPlatform;

    [Token(Token = "0x400A2A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x328")]
    private float _getOffFromPlatformTime;

    [Token(Token = "0x400A2A6")]
    private const float GET_OFF_FROM_PLATFORM_COOLDOWN = 2f;

    [Token(Token = "0x400A2A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x32C")]
    public Vector3 LastBlendMotionDelta;

    [Token(Token = "0x400A2A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x338")]
    public Vector3 InputMotion;

    [Token(Token = "0x400A2A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x344")]
    public Vector3 InputMotionBeforeLimit;

    [Token(Token = "0x400A2AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x350")]
    private int _motionFrame;

    [Token(Token = "0x400A2AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x358")]
    [CompilerGenerated]
    private Action<CollisionFlags, Vector3> m_OnMotionApplied;

    [Token(Token = "0x400A2AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x360")]
    private bool _scheduleDirectApplyMotion;

    [Token(Token = "0x400A2AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x364")]
    private Vector3 _scheduledMotion;

    [Token(Token = "0x400A2AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x370")]
    private float _scheduledDeltaTime;

    [Token(Token = "0x400A2AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x374")]
    private bool _impostorCCLateUpdRequested;

    [Token(Token = "0x400A2B0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x378")]
    public Vector3 PreviousPosition;

    [Token(Token = "0x400A2B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x384")]
    [CompilerGenerated]
    private float MaxSpeed__BackingField;

    [Token(Token = "0x400A2B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x388")]
    [CompilerGenerated]
    private float SprintingSpeed__BackingField;

    [Token(Token = "0x400A2B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38C")]
    [CompilerGenerated]
    private float SprintingSpeedPerkMultiplier__BackingField;

    [Token(Token = "0x400A2B4")]
    public const float HEIGHT_FOR_PRONE = 0.3f;

    [Token(Token = "0x400A2B5")]
    public const float HEIGHT_FROM_CROUCH = 1.2f;

    [Token(Token = "0x400A2B6")]
    public const float HEIGHT_TO_STAND = 1.6f;

    [Token(Token = "0x400A2B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly Vector2 CCCenterPoseLevel;

    [Token(Token = "0x400A2B8")]
    public const float CC_CENTER_POSE_LEVEL_FOR_PRONE = 0.35f;

    [Token(Token = "0x400A2B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x390")]
    private float _accumulatedDeltaPose;

    [Token(Token = "0x400A2BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x398")]
    [CompilerGenerated]
    private Action<float> m_OnTiltChanged;

    [Token(Token = "0x400A2BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A0")]
    [CompilerGenerated]
    private Action<float> m_StationaryTiltChanged;

    [Token(Token = "0x400A2BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3A8")]
    [CompilerGenerated]
    private float CharacterMovementSpeed__BackingField;

    [Token(Token = "0x400A2BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3AC")]
    private Vector2 _cachedRotation;

    [Token(Token = "0x400A2BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3B4")]
    private Vector2 _myRotation;

    [Token(Token = "0x400A2BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3BC")]
    private Quaternion _myTransformRotation;

    [Token(Token = "0x400A2C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3D0")]
    private MovingAverage _averageRotationX;

    [Token(Token = "0x400A2C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3D8")]
    private Vector3 _lookDirection;

    [Token(Token = "0x400A2C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3E4")]
    private Vector3 _playerRealForward;

    [Token(Token = "0x400A2C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3F0")]
    private bool _previousGroundResult;

    [Token(Token = "0x400A2C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3F1")]
    private bool _isGrounded;

    [Token(Token = "0x400A2C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3F4")]
    [CompilerGenerated]
    private Vector3 SurfaceNormal__BackingField;

    [Token(Token = "0x400A2C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x400")]
    [CompilerGenerated]
    private Vector3 PlayerSurfaceUpAlignNormal__BackingField;

    [Token(Token = "0x400A2C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x410")]
    private RollingMedian NormalDotHistory;

    [Token(Token = "0x400A2C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x418")]
    private List<ControllerColliderHit> CCHits;

    [Token(Token = "0x400A2C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x420")]
    private List<ControllerColliderHit> CCAllHits;

    [Token(Token = "0x400A2CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x428")]
    private float _timeSinceLastCCCollision;

    [Token(Token = "0x400A2CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x42C")]
    [CompilerGenerated]
    private Vector3 Slope__BackingField;

    [Token(Token = "0x400A2CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x438")]
    public RollingMedian VerticalSpeed;

    [Token(Token = "0x400A2CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x440")]
    [CompilerGenerated]
    private Action<int, int> m_OnStepChanged;

    [Token(Token = "0x400A2CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x448")]
    [CompilerGenerated]
    private Action PickupAction__BackingField;

    [Token(Token = "0x400A2CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x450")]
    [CompilerGenerated]
    private Action<bool> PlantAction__BackingField;

    [Token(Token = "0x400A2D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x458")]
    private float _startFallingHeight;

    [Token(Token = "0x400A2D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x45C")]
    private float _startFlyHeight;

    [Token(Token = "0x400A2D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x460")]
    public Action<float, float> OnGrounded;

    [Token(Token = "0x400A2D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x468")]
    [CompilerGenerated]
    private float FallHeight__BackingField;

    [Token(Token = "0x400A2D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x46C")]
    [CompilerGenerated]
    private float JumpHeight__BackingField;

    [Token(Token = "0x400A2D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x470")]
    public bool IsSprintButtonPressed;

    [Token(Token = "0x400A2D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x474")]
    [CompilerGenerated]
    private float VaultingSpeed__BackingField;

    [Token(Token = "0x400A2D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x478")]
    private float _surfacePitch;

    [Token(Token = "0x400A2D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x47C")]
    private Vector3 _surfaceDirection;

    [Token(Token = "0x400A2D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x488")]
    private Vector3 _surfaceNormalInterpolated;

    [Token(Token = "0x400A2DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x498")]
    private Collider[] _collidersAllocated;

    [Token(Token = "0x400A2DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4A0")]
    private readonly Dictionary<EPlayerState, BaseMovementState> _states;

    [Token(Token = "0x400A2DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4A8")]
    private List<int> _stateHashes;

    [Token(Token = "0x400A2DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4B0")]
    private Dictionary<int, int> _statesHashToIndex;

    [Token(Token = "0x400A2DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4B8")]
    private Dictionary<int, EPlayerState> _statesHashToName;

    [Token(Token = "0x400A2DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static Dictionary<int, EPlayerState> _statesIndexToName;

    [Token(Token = "0x400A2E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C0")]
    private int _lastNormalHashSuperCrutch;

    [Token(Token = "0x400A2E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C4")]
    private float _lastPlayerHeight;

    [Token(Token = "0x400A2E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C8")]
    private bool _hasLastHeight;

    [Token(Token = "0x400A2E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4D0")]
    private IPlayerStateContainerBehaviour[] _movementStates;

    [Token(Token = "0x400A2E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4D8")]
    private bool _isInPatrol;

    [Token(Token = "0x400A2E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4D9")]
    private bool _blockFirearms;

    [Token(Token = "0x400A2E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4DC")]
    [CompilerGenerated]
    private float WalkInertia__BackingField;

    [Token(Token = "0x400A2E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4E0")]
    [CompilerGenerated]
    private float SprintBrakeInertia__BackingField;

    [Token(Token = "0x400A2E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4E4")]
    [CompilerGenerated]
    private float CachedMaxTimeWithoutInput__BackingField;

    [Token(Token = "0x400A2E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4E8")]
    [CompilerGenerated]
    private float CachedExitSpeedThreshold__BackingField;

    [Token(Token = "0x400A2EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4EC")]
    [CompilerGenerated]
    private float CachedMoveTimeRange__BackingField;

    [Token(Token = "0x400A2EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4F0")]
    [CompilerGenerated]
    private float CachedDiagonalStayTime__BackingField;

    [Token(Token = "0x400A2EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4F4")]
    [CompilerGenerated]
    private float CachedProneSpeedAcceleration__BackingField;

    [Token(Token = "0x400A2ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4F8")]
    [CompilerGenerated]
    private float CachedProneDirectionAcceleration__BackingField;

    [Token(Token = "0x400A2EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4FC")]
    [CompilerGenerated]
    private float CachedMovementAccelerationRange__BackingField;

    [Token(Token = "0x400A2EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x500")]
    [CompilerGenerated]
    private float CachedSprintTransitionMotionPreservation__BackingField;

    [Token(Token = "0x400A2F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x504")]
    [CompilerGenerated]
    private float CachedTiltStartSideBackSpeed__BackingField;

    [Token(Token = "0x400A2F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x508")]
    [CompilerGenerated]
    private float CachedTiltAcceleration__BackingField;

    [Token(Token = "0x400A2F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50C")]
    [CompilerGenerated]
    private float CachedTiltMaxSideBackSpeed__BackingField;

    [Token(Token = "0x400A2F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x510")]
    private float _cachedSpeedInertiaAfterJump;

    [Token(Token = "0x400A2F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x514")]
    private float _sprintSpeedInertiaFloor;

    [Token(Token = "0x400A2F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private static float _sprintSpeedInertiaAtMax;

    [Token(Token = "0x400A2F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x518")]
    public float _poseInertia;

    [Token(Token = "0x400A2F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x51C")]
    public float _currentPoseInertia;

    [Token(Token = "0x400A2F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x520")]
    private StationaryWeapon _stationaryWeapon;

    [Token(Token = "0x400A2F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x528")]
    public Action<Player> RotationAction;

    [Token(Token = "0x400A2FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    public static Vector3 CachedVaultingRotation;

    [Token(Token = "0x400A2FB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public static Quaternion LastVaultingRotation;

    [Token(Token = "0x400A2FC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public static Action<Player> DefaultRotationFunction;

    [Token(Token = "0x400A2FD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public static Action<Player> VaultingRotationFunction;

    [Token(Token = "0x400A2FE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public static Action<Player> UtesRotationFunction;

    [Token(Token = "0x400A2FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public static Action<Player> AGSRotationFunction;

    [Token(Token = "0x400A300")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public static Action<Player> MountingRotationFunction;

    [Token(Token = "0x400A301")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public static Action<Player> NarrateRotationFunction;

    [Token(Token = "0x400A302")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x530")]
    [CompilerGenerated]
    private readonly WorldInteractiveObject InteractionDoor__BackingField;

    [Token(Token = "0x400A303")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x538")]
    [CompilerGenerated]
    private readonly InteractionResult InteractionDoorResult__BackingField;

    [Token(Token = "0x400A304")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x540")]
    public Quaternion VaultingCachedLookRotation;

    [Token(Token = "0x400A305")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x550")]
    [CompilerGenerated]
    private readonly PlayerMountingPointData PlayerMountingPointData__BackingField;

    [Token(Token = "0x400A306")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x558")]
    private readonly IProceduralAnimationStrategy _mountingStrategy;

    [Token(Token = "0x17001B51")]
    public ICharacterController CharacterController
    {
        [Token(Token = "0x600B6DC")]
        [Address(RVA = "0x8790C0", Offset = "0x877AC0", VA = "0x1808790C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6DC token=0x600B6DC RVA=0x8790C0"); }
    }

    [Token(Token = "0x17001B52")]
    public BaseMovementState OverridenControlsState
    {
        [Token(Token = "0x600B6DD")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B6DD nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OverridenControlsState__BackingField;
        }
        [Token(Token = "0x600B6DE")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6DE token=0x600B6DE RVA=0x7227D0"); }
    }

    [Token(Token = "0x17001B53")]
    public RollingMedian AverageRotationSpeed
    {
        [Token(Token = "0x600B6DF")]
        [Address(RVA = "0x723010", Offset = "0x721A10", VA = "0x180723010")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B6DF nativeRVA=0x723010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AverageRotationSpeed__BackingField;
        }
        [Token(Token = "0x600B6E0")]
        [Address(RVA = "0x723020", Offset = "0x721A20", VA = "0x180723020")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6E0 token=0x600B6E0 RVA=0x723020"); }
    }

    [Token(Token = "0x17001B54")]
    public RaycastHitData GroundHit
    {
        [Token(Token = "0x600B6E1")]
        [Address(RVA = "0x8790F0", Offset = "0x877AF0", VA = "0x1808790F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6E1 token=0x600B6E1 RVA=0x8790F0"); }
    }

    [Token(Token = "0x17001B55")]
    public float StraightenTimer
    {
        [Token(Token = "0x600B6E2")]
        [Address(RVA = "0x879120", Offset = "0x877B20", VA = "0x180879120")]
        get
        {
            // Reimplemented token=0x0600B6E2 nativeRVA=0x879120.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._straightenTimer;
        }
    }

    [Token(Token = "0x17001B56")]
    public float Overweight
    {
        [Token(Token = "0x600B6E3")]
        [Address(RVA = "0x879130", Offset = "0x877B30", VA = "0x180879130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6E3 token=0x600B6E3 RVA=0x879130"); }
    }

    [Token(Token = "0x17001B57")]
    public float Inertia
    {
        [Token(Token = "0x600B6E4")]
        [Address(RVA = "0x879160", Offset = "0x877B60", VA = "0x180879160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6E4 token=0x600B6E4 RVA=0x879160"); }
    }

    [Token(Token = "0x17001B58")]
    public float MoveSideInertia
    {
        [Token(Token = "0x600B6E5")]
        [Address(RVA = "0x879190", Offset = "0x877B90", VA = "0x180879190")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6E5 token=0x600B6E5 RVA=0x879190"); }
    }

    [Token(Token = "0x17001B59")]
    public float MoveDiagonalInertia
    {
        [Token(Token = "0x600B6E6")]
        [Address(RVA = "0x8791C0", Offset = "0x877BC0", VA = "0x1808791C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6E6 token=0x600B6E6 RVA=0x8791C0"); }
    }

    [Token(Token = "0x17001B5A")]
    public int GroundMask
    {
        [Token(Token = "0x600B6E7")]
        [Address(RVA = "0x729D90", Offset = "0x728790", VA = "0x180729D90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6E7 token=0x600B6E7 RVA=0x729D90"); }
    }

    [Token(Token = "0x17001B5B")]
    public EPhysicalCondition PhysicalCondition
    {
        [Token(Token = "0x600B6EC")]
        [Address(RVA = "0x879670", Offset = "0x878070", VA = "0x180879670")]
        get
        {
            // Reimplemented token=0x0600B6EC nativeRVA=0x879670.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._physicalCondition;
        }
    }

    [Token(Token = "0x17001B5C")]
    public float StateSpeedLimit
    {
        [Token(Token = "0x600B6F1")]
        [Address(RVA = "0x879AC0", Offset = "0x8784C0", VA = "0x180879AC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B6F1 nativeRVA=0x879AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StateSpeedLimit__BackingField;
        }
        [Token(Token = "0x600B6F2")]
        [Address(RVA = "0x879AD0", Offset = "0x8784D0", VA = "0x180879AD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B6F2 nativeRVA=0x879AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StateSpeedLimit__BackingField = value;
        }
    }

    [Token(Token = "0x17001B5D")]
    public float StateSprintSpeedLimit
    {
        [Token(Token = "0x600B6F3")]
        [Address(RVA = "0x879AE0", Offset = "0x8784E0", VA = "0x180879AE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B6F3 nativeRVA=0x879AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StateSprintSpeedLimit__BackingField;
        }
        [Token(Token = "0x600B6F4")]
        [Address(RVA = "0x879AF0", Offset = "0x8784F0", VA = "0x180879AF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B6F4 nativeRVA=0x879AF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StateSprintSpeedLimit__BackingField = value;
        }
    }

    [Token(Token = "0x17001B5E")]
    public SkillManager SkillManager
    {
        [Token(Token = "0x600B6F5")]
        [Address(RVA = "0x879B00", Offset = "0x878500", VA = "0x180879B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6F5 token=0x600B6F5 RVA=0x879B00"); }
    }

    [Token(Token = "0x17001B5F")]
    public EFTHardSettings Settings
    {
        [Token(Token = "0x600B6F6")]
        [Address(RVA = "0x879B30", Offset = "0x878530", VA = "0x180879B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6F6 token=0x600B6F6 RVA=0x879B30"); }
    }

    [Token(Token = "0x17001B60")]
    public LeftStanceController LeftStanceController
    {
        [Token(Token = "0x600B6F7")]
        [Address(RVA = "0x72C9E0", Offset = "0x72B3E0", VA = "0x18072C9E0")]
        get
        {
            // Reimplemented token=0x0600B6F7 nativeRVA=0x72C9E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._leftStanceController;
        }
    }

    [Token(Token = "0x17001B61")]
    public IObstacleCollisionFacade ObstacleCollisionFacade
    {
        [Token(Token = "0x600B6F8")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        get
        {
            // Reimplemented token=0x0600B6F8 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._obstacleCollisionFacade;
        }
    }

    [Token(Token = "0x17001B62")]
    public bool UsedSimplifiedSkeleton
    {
        [Token(Token = "0x600B6F9")]
        [Address(RVA = "0x879B40", Offset = "0x878540", VA = "0x180879B40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6F9 token=0x600B6F9 RVA=0x879B40"); }
    }

    [Token(Token = "0x17001B63")]
    public bool IsAxesIgnored
    {
        [Token(Token = "0x600B6FA")]
        [Address(RVA = "0x879B60", Offset = "0x878560", VA = "0x180879B60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B6FA nativeRVA=0x879B60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsAxesIgnored__BackingField;
        }
        [Token(Token = "0x600B6FB")]
        [Address(RVA = "0x879B70", Offset = "0x878570", VA = "0x180879B70")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600B6FB nativeRVA=0x879B70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsAxesIgnored__BackingField = value;
        }
    }

    [Token(Token = "0x17001B64")]
    public GlobalConfiguration.InertiaSettings InertiaSettings
    {
        [Token(Token = "0x600B6FC")]
        [Address(RVA = "0x879B80", Offset = "0x878580", VA = "0x180879B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6FC token=0x600B6FC RVA=0x879B80"); }
    }

    [Token(Token = "0x17001B65")]
    public bool AutoVaultingSettingEnabled
    {
        [Token(Token = "0x600B6FD")]
        [Address(RVA = "0x879BF0", Offset = "0x8785F0", VA = "0x180879BF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6FD token=0x600B6FD RVA=0x879BF0"); }
    }

    [Token(Token = "0x17001B66")]
    public virtual bool IsInPronePose
    {
        [Token(Token = "0x600B6FE")]
        [Address(RVA = "0x879D20", Offset = "0x878720", VA = "0x180879D20", Slot = "24")]
        get
        {
            // Reimplemented token=0x0600B6FE nativeRVA=0x879D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isInPronePose;
        }
        [Token(Token = "0x600B6FF")]
        [Address(RVA = "0x879D30", Offset = "0x878730", VA = "0x180879D30", Slot = "25")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6FF token=0x600B6FF RVA=0x879D30"); }
    }

    [Token(Token = "0x17001B67")]
    public float VaultingHeight
    {
        [Token(Token = "0x600B700")]
        [Address(RVA = "0x87A100", Offset = "0x878B00", VA = "0x18087A100")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B700 token=0x600B700 RVA=0x87A100"); }
    }

    [Token(Token = "0x17001B68")]
    public BaseMovementState CurrentState
    {
        [Token(Token = "0x600B701")]
        [Address(RVA = "0x809D60", Offset = "0x808760", VA = "0x180809D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B701 nativeRVA=0x809D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentState__BackingField;
        }
        [Token(Token = "0x600B702")]
        [Address(RVA = "0x809D70", Offset = "0x808770", VA = "0x180809D70")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B702 token=0x600B702 RVA=0x809D70"); }
    }

    [Token(Token = "0x17001B69")]
    public BaseMovementState PreviousState
    {
        [Token(Token = "0x600B703")]
        [Address(RVA = "0x809DD0", Offset = "0x8087D0", VA = "0x180809DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B703 nativeRVA=0x809DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PreviousState__BackingField;
        }
        [Token(Token = "0x600B704")]
        [Address(RVA = "0x809DE0", Offset = "0x8087E0", VA = "0x180809DE0")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B704 token=0x600B704 RVA=0x809DE0"); }
    }

    [Token(Token = "0x17001B6A")]
    public int PoseToInt
    {
        [Token(Token = "0x600B709")]
        [Address(RVA = "0x87A5A0", Offset = "0x878FA0", VA = "0x18087A5A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B709 token=0x600B709 RVA=0x87A5A0"); }
    }

    [Token(Token = "0x17001B6B")]
    public float LastDeltaTime
    {
        [Token(Token = "0x600B70E")]
        [Address(RVA = "0x87A950", Offset = "0x879350", VA = "0x18087A950")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B70E nativeRVA=0x87A950.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastDeltaTime__BackingField;
        }
        [Token(Token = "0x600B70F")]
        [Address(RVA = "0x87A960", Offset = "0x879360", VA = "0x18087A960")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B70F nativeRVA=0x87A960.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastDeltaTime__BackingField = value;
        }
    }

    [Token(Token = "0x17001B6C")]
    public bool InMountState
    {
        [Token(Token = "0x600B710")]
        [Address(RVA = "0x87A970", Offset = "0x879370", VA = "0x18087A970")]
        get
        {
            // Reimplemented token=0x0600B710 nativeRVA=0x87A970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._inMountedState;
        }
    }

    [Token(Token = "0x17001B6D")]
    private float CurrentTiltStep
    {
        [Token(Token = "0x600B711")]
        [Address(RVA = "0x87A980", Offset = "0x879380", VA = "0x18087A980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B711 token=0x600B711 RVA=0x87A980"); }
    }

    [Token(Token = "0x17001B6E")]
    public bool LeftStanceEnabled
    {
        [Token(Token = "0x600B712")]
        [Address(RVA = "0x87A9D0", Offset = "0x8793D0", VA = "0x18087A9D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B712 token=0x600B712 RVA=0x87A9D0"); }
    }

    [Token(Token = "0x17001B6F")]
    private ImpostorCharacterController ImpostorCC
    {
        [Token(Token = "0x600B713")]
        [Address(RVA = "0x87AA00", Offset = "0x879400", VA = "0x18087AA00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B713 token=0x600B713 RVA=0x87AA00"); }
    }

    [Token(Token = "0x17001B70")]
    public PlayerAnimator PlayerAnimator
    {
        [Token(Token = "0x600B716")]
        [Address(RVA = "0x87AED0", Offset = "0x8798D0", VA = "0x18087AED0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B716 token=0x600B716 RVA=0x87AED0"); }
    }

    [Token(Token = "0x17001B71")]
    public bool DisablesVaultingByObstacles
    {
        [Token(Token = "0x600B72D")]
        [Address(RVA = "0x87CA30", Offset = "0x87B430", VA = "0x18087CA30", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600B72D nativeRVA=0x87CA30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._disablesVaultingByObstacles;
        }
    }

    [Token(Token = "0x17001B72")]
    public bool IsInBushZone
    {
        [Token(Token = "0x600B72E")]
        [Address(RVA = "0x87CA40", Offset = "0x87B440", VA = "0x18087CA40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B72E token=0x600B72E RVA=0x87CA40"); }
    }

    [Token(Token = "0x17001B73")]
    public float SprintSpeed
    {
        [Token(Token = "0x600B734")]
        [Address(RVA = "0x87D260", Offset = "0x87BC60", VA = "0x18087D260")]
        get
        {
            // Reimplemented token=0x0600B734 nativeRVA=0x87D260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sprintSpeed;
        }
        [Token(Token = "0x600B735")]
        [Address(RVA = "0x87D270", Offset = "0x87BC70", VA = "0x18087D270")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B735 token=0x600B735 RVA=0x87D270"); }
    }

    [Token(Token = "0x17001B74")]
    public float SmoothedCharacterMovementSpeed
    {
        [Token(Token = "0x600B736")]
        [Address(RVA = "0x87D2B0", Offset = "0x87BCB0", VA = "0x18087D2B0")]
        get
        {
            // Reimplemented token=0x0600B736 nativeRVA=0x87D2B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._smoothedCharacterMovementSpeed;
        }
        [Token(Token = "0x600B737")]
        [Address(RVA = "0x87D2C0", Offset = "0x87BCC0", VA = "0x18087D2C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B737 token=0x600B737 RVA=0x87D2C0"); }
    }

    [Token(Token = "0x17001B75")]
    public float ActualLinearVelocity
    {
        [Token(Token = "0x600B73A")]
        [Address(RVA = "0x87D640", Offset = "0x87C040", VA = "0x18087D640")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B73A token=0x600B73A RVA=0x87D640"); }
    }

    [Token(Token = "0x17001B76")]
    public float SmoothedPoseLevel
    {
        [Token(Token = "0x600B73B")]
        [Address(RVA = "0x87D750", Offset = "0x87C150", VA = "0x18087D750")]
        get
        {
            // Reimplemented token=0x0600B73B nativeRVA=0x87D750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._smoothedPoseLevel;
        }
        [Token(Token = "0x600B73C")]
        [Address(RVA = "0x87D760", Offset = "0x87C160", VA = "0x18087D760")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B73C token=0x600B73C RVA=0x87D760"); }
    }

    [Token(Token = "0x17001B77")]
    public float SmoothedTilt
    {
        [Token(Token = "0x600B73D")]
        [Address(RVA = "0x71BCF0", Offset = "0x71A6F0", VA = "0x18071BCF0")]
        get
        {
            // Reimplemented token=0x0600B73D nativeRVA=0x71BCF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._smoothedTilt;
        }
        [Token(Token = "0x600B73E")]
        [Address(RVA = "0x87D780", Offset = "0x87C180", VA = "0x18087D780")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B73E token=0x600B73E RVA=0x87D780"); }
    }

    [Token(Token = "0x17001B78")]
    public float TiltDiff
    {
        [Token(Token = "0x600B73F")]
        [Address(RVA = "0x87D7D0", Offset = "0x87C1D0", VA = "0x18087D7D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B73F token=0x600B73F RVA=0x87D7D0"); }
    }

    [Token(Token = "0x17001B79")]
    public MovingPlatform Platform
    {
        [Token(Token = "0x600B74C")]
        [Address(RVA = "0x80ACB0", Offset = "0x8096B0", VA = "0x18080ACB0")]
        get
        {
            // Reimplemented token=0x0600B74C nativeRVA=0x80ACB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._platform;
        }
        [Token(Token = "0x600B74D")]
        [Address(RVA = "0x87FE30", Offset = "0x87E830", VA = "0x18087FE30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B74D token=0x600B74D RVA=0x87FE30"); }
    }

    [Token(Token = "0x17001B7A")]
    public virtual Vector3 PlatformMotion
    {
        [Token(Token = "0x600B74E")]
        [Address(RVA = "0x87FFB0", Offset = "0x87E9B0", VA = "0x18087FFB0", Slot = "31")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B74E token=0x600B74E RVA=0x87FFB0"); }
        [Token(Token = "0x600B74F")]
        [Address(RVA = "0x87FFD0", Offset = "0x87E9D0", VA = "0x18087FFD0", Slot = "32")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B74F token=0x600B74F RVA=0x87FFD0"); }
    }

    [Token(Token = "0x17001B7B")]
    public bool IsOnPlatformWithCooldown
    {
        [Token(Token = "0x600B750")]
        [Address(RVA = "0x87FFF0", Offset = "0x87E9F0", VA = "0x18087FFF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B750 token=0x600B750 RVA=0x87FFF0"); }
    }

    [Token(Token = "0x17001B7C")]
    public Quaternion TransformRotation
    {
        [Token(Token = "0x600B75E")]
        [Address(RVA = "0x880F00", Offset = "0x87F900", VA = "0x180880F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B75E token=0x600B75E RVA=0x880F00"); }
    }

    [Token(Token = "0x17001B7D")]
    public Vector3 TransformPosition
    {
        [Token(Token = "0x600B75F")]
        [Address(RVA = "0x880F40", Offset = "0x87F940", VA = "0x180880F40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B75F token=0x600B75F RVA=0x880F40"); }
        [Token(Token = "0x600B760")]
        [Address(RVA = "0x880F80", Offset = "0x87F980", VA = "0x180880F80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B760 token=0x600B760 RVA=0x880F80"); }
    }

    [Token(Token = "0x17001B7E")]
    public Vector3 TransformForwardVector
    {
        [Token(Token = "0x600B761")]
        [Address(RVA = "0x880FC0", Offset = "0x87F9C0", VA = "0x180880FC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B761 token=0x600B761 RVA=0x880FC0"); }
    }

    [Token(Token = "0x17001B7F")]
    public BifacialTransform PlayerTransform
    {
        [Token(Token = "0x600B765")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x0600B765 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._playerTransform;
        }
    }

    [Token(Token = "0x17001B80")]
    public bool IsAI
    {
        [Token(Token = "0x600B766")]
        [Address(RVA = "0x881240", Offset = "0x87FC40", VA = "0x180881240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B766 token=0x600B766 RVA=0x881240"); }
    }

    [Token(Token = "0x17001B81")]
    public bool IsAimingButtonPressing
    {
        [Token(Token = "0x600B767")]
        [Address(RVA = "0x8812B0", Offset = "0x87FCB0", VA = "0x1808812B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B767 token=0x600B767 RVA=0x8812B0"); }
    }

    [Token(Token = "0x17001B82")]
    public float MaxSpeed
    {
        [Token(Token = "0x600B769")]
        [Address(RVA = "0x881360", Offset = "0x87FD60", VA = "0x180881360")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B769 nativeRVA=0x881360.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxSpeed__BackingField;
        }
        [Token(Token = "0x600B76A")]
        [Address(RVA = "0x881370", Offset = "0x87FD70", VA = "0x180881370")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B76A nativeRVA=0x881370.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17001B83")]
    public float SprintingSpeed
    {
        [Token(Token = "0x600B76B")]
        [Address(RVA = "0x881380", Offset = "0x87FD80", VA = "0x180881380")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B76B nativeRVA=0x881380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SprintingSpeed__BackingField;
        }
        [Token(Token = "0x600B76C")]
        [Address(RVA = "0x881390", Offset = "0x87FD90", VA = "0x180881390")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B76C nativeRVA=0x881390.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SprintingSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17001B84")]
    public float SprintingSpeedPerkMultiplier
    {
        [Token(Token = "0x600B76D")]
        [Address(RVA = "0x8813A0", Offset = "0x87FDA0", VA = "0x1808813A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B76D nativeRVA=0x8813A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SprintingSpeedPerkMultiplier__BackingField;
        }
        [Token(Token = "0x600B76E")]
        [Address(RVA = "0x8813B0", Offset = "0x87FDB0", VA = "0x1808813B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B76E nativeRVA=0x8813B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SprintingSpeedPerkMultiplier__BackingField = value;
        }
    }

    [Token(Token = "0x17001B85")]
    public float PreviousYaw
    {
        [Token(Token = "0x600B76F")]
        [Address(RVA = "0x8813C0", Offset = "0x87FDC0", VA = "0x1808813C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B76F token=0x600B76F RVA=0x8813C0"); }
    }

    [Token(Token = "0x17001B86")]
    public float HandsToBodyAngle
    {
        [Token(Token = "0x600B770")]
        [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0")]
        get
        {
            // Reimplemented token=0x0600B770 nativeRVA=0x8813E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._handsToBodyAngle;
        }
    }

    [Token(Token = "0x17001B87")]
    public float TrunkRotationLimit
    {
        [Token(Token = "0x600B771")]
        [Address(RVA = "0x8813F0", Offset = "0x87FDF0", VA = "0x1808813F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B771 token=0x600B771 RVA=0x8813F0"); }
        [Token(Token = "0x600B772")]
        [Address(RVA = "0x881410", Offset = "0x87FE10", VA = "0x180881410")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B772 token=0x600B772 RVA=0x881410"); }
    }

    [Token(Token = "0x17001B88")]
    public Vector2 PitchLimit
    {
        [Token(Token = "0x600B773")]
        [Address(RVA = "0x881430", Offset = "0x87FE30", VA = "0x180881430")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B773 token=0x600B773 RVA=0x881430"); }
        [Token(Token = "0x600B774")]
        [Address(RVA = "0x881450", Offset = "0x87FE50", VA = "0x180881450")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B774 token=0x600B774 RVA=0x881450"); }
    }

    [Token(Token = "0x17001B89")]
    public Vector2 MovementDirection
    {
        [Token(Token = "0x600B775")]
        [Address(RVA = "0x881460", Offset = "0x87FE60", VA = "0x180881460")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B775 token=0x600B775 RVA=0x881460"); }
        [Token(Token = "0x600B776")]
        [Address(RVA = "0x881480", Offset = "0x87FE80", VA = "0x180881480")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B776 token=0x600B776 RVA=0x881480"); }
    }

    [Token(Token = "0x17001B8A")]
    public Vector3 AbsoluteMovementDirection
    {
        [Token(Token = "0x600B777")]
        [Address(RVA = "0x8814B0", Offset = "0x87FEB0", VA = "0x1808814B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B777 token=0x600B777 RVA=0x8814B0"); }
    }

    [Token(Token = "0x17001B8B")]
    public float TransitionSpeed
    {
        [Token(Token = "0x600B77A")]
        [Address(RVA = "0x8819F0", Offset = "0x8803F0", VA = "0x1808819F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B77A token=0x600B77A RVA=0x8819F0"); }
    }

    [Token(Token = "0x17001B8C")]
    public Vector3 PlayerColliderCenter
    {
        [Token(Token = "0x600B77E")]
        [Address(RVA = "0x882090", Offset = "0x880A90", VA = "0x180882090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B77E token=0x600B77E RVA=0x882090"); }
    }

    [Token(Token = "0x17001B8D")]
    public float CovertMovementVolume
    {
        [Token(Token = "0x600B792")]
        [Address(RVA = "0x884880", Offset = "0x883280", VA = "0x180884880")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B792 token=0x600B792 RVA=0x884880"); }
    }

    [Token(Token = "0x17001B8E")]
    public int CovertNoiseLevel
    {
        [Token(Token = "0x600B793")]
        [Address(RVA = "0x8848F0", Offset = "0x8832F0", VA = "0x1808848F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B793 token=0x600B793 RVA=0x8848F0"); }
    }

    [Token(Token = "0x17001B8F")]
    public float CovertMovementVolumeBySpeed
    {
        [Token(Token = "0x600B794")]
        [Address(RVA = "0x8849C0", Offset = "0x8833C0", VA = "0x1808849C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B794 token=0x600B794 RVA=0x8849C0"); }
    }

    [Token(Token = "0x17001B90")]
    public float CovertEquipmentNoise
    {
        [Token(Token = "0x600B795")]
        [Address(RVA = "0x884A40", Offset = "0x883440", VA = "0x180884A40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B795 token=0x600B795 RVA=0x884A40"); }
    }

    [Token(Token = "0x17001B91")]
    public float ClampedSpeed
    {
        [Token(Token = "0x600B798")]
        [Address(RVA = "0x884C70", Offset = "0x883670", VA = "0x180884C70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B798 token=0x600B798 RVA=0x884C70"); }
    }

    [Token(Token = "0x17001B92")]
    public float CharacterMovementSpeed
    {
        [Token(Token = "0x600B799")]
        [Address(RVA = "0x884C90", Offset = "0x883690", VA = "0x180884C90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B799 nativeRVA=0x884C90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CharacterMovementSpeed__BackingField;
        }
        [Token(Token = "0x600B79A")]
        [Address(RVA = "0x884CA0", Offset = "0x8836A0", VA = "0x180884CA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600B79A nativeRVA=0x884CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CharacterMovementSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17001B93")]
    public float PoseLevel
    {
        [Token(Token = "0x600B79B")]
        [Address(RVA = "0x884CB0", Offset = "0x8836B0", VA = "0x180884CB0")]
        get
        {
            // Reimplemented token=0x0600B79B nativeRVA=0x884CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._poseLevel;
        }
    }

    [Token(Token = "0x17001B94")]
    public float Tilt
    {
        [Token(Token = "0x600B79C")]
        [Address(RVA = "0x71BCE0", Offset = "0x71A6E0", VA = "0x18071BCE0")]
        get
        {
            // Reimplemented token=0x0600B79C nativeRVA=0x71BCE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._tilt;
        }
    }

    [Token(Token = "0x17001B95")]
    public Vector2 YawLimit
    {
        [Token(Token = "0x600B79D")]
        [Address(RVA = "0x884CC0", Offset = "0x8836C0", VA = "0x180884CC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B79D token=0x600B79D RVA=0x884CC0"); }
    }

    [Token(Token = "0x17001B96")]
    public float SurfacePitch
    {
        [Token(Token = "0x600B79E")]
        [Address(RVA = "0x884CE0", Offset = "0x8836E0", VA = "0x180884CE0")]
        get
        {
            // Reimplemented token=0x0600B79E nativeRVA=0x884CE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._surfacePitch;
        }
    }

    [Token(Token = "0x17001B97")]
    public Vector2 CachedRotation
    {
        [Token(Token = "0x600B7A0")]
        [Address(RVA = "0x884E10", Offset = "0x883810", VA = "0x180884E10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7A0 token=0x600B7A0 RVA=0x884E10"); }
        [Token(Token = "0x600B7A1")]
        [Address(RVA = "0x884E30", Offset = "0x883830", VA = "0x180884E30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7A1 token=0x600B7A1 RVA=0x884E30"); }
    }

    [Token(Token = "0x17001B98")]
    public Vector2 Rotation
    {
        [Token(Token = "0x600B7A2")]
        [Address(RVA = "0x884E70", Offset = "0x883870", VA = "0x180884E70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7A2 token=0x600B7A2 RVA=0x884E70"); }
        [Token(Token = "0x600B7A3")]
        [Address(RVA = "0x884F70", Offset = "0x883970", VA = "0x180884F70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7A3 token=0x600B7A3 RVA=0x884F70"); }
    }

    [Token(Token = "0x17001B99")]
    public Vector3 LookDirection
    {
        [Token(Token = "0x600B7A4")]
        [Address(RVA = "0x8854B0", Offset = "0x883EB0", VA = "0x1808854B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7A4 token=0x600B7A4 RVA=0x8854B0"); }
    }

    [Token(Token = "0x17001B9A")]
    public Vector3 PlayerRealForward
    {
        [Token(Token = "0x600B7A5")]
        [Address(RVA = "0x8854D0", Offset = "0x883ED0", VA = "0x1808854D0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7A5 token=0x600B7A5 RVA=0x8854D0"); }
    }

    [Token(Token = "0x17001B9B")]
    public Vector3 PlayerRealRight
    {
        [Token(Token = "0x600B7A6")]
        [Address(RVA = "0x8854F0", Offset = "0x883EF0", VA = "0x1808854F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7A6 token=0x600B7A6 RVA=0x8854F0"); }
    }

    [Token(Token = "0x17001B9C")]
    public Vector2 PreviousRotation
    {
        [Token(Token = "0x600B7A7")]
        [Address(RVA = "0x8855D0", Offset = "0x883FD0", VA = "0x1808855D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7A7 token=0x600B7A7 RVA=0x8855D0"); }
        [Token(Token = "0x600B7A8")]
        [Address(RVA = "0x8856D0", Offset = "0x8840D0", VA = "0x1808856D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7A8 token=0x600B7A8 RVA=0x8856D0"); }
    }

    [Token(Token = "0x17001B9D")]
    public float Yaw
    {
        [Token(Token = "0x600B7AE")]
        [Address(RVA = "0x885EC0", Offset = "0x8848C0", VA = "0x180885EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7AE token=0x600B7AE RVA=0x885EC0"); }
    }

    [Token(Token = "0x17001B9E")]
    public float Pitch
    {
        [Token(Token = "0x600B7AF")]
        [Address(RVA = "0x885EE0", Offset = "0x8848E0", VA = "0x180885EE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7AF token=0x600B7AF RVA=0x885EE0"); }
    }

    [Token(Token = "0x17001B9F")]
    public bool IsGrounded
    {
        [Token(Token = "0x600B7B0")]
        [Address(RVA = "0x885F00", Offset = "0x884900", VA = "0x180885F00", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600B7B0 nativeRVA=0x885F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isGrounded;
        }
        [Token(Token = "0x600B7B1")]
        [Address(RVA = "0x885F10", Offset = "0x884910", VA = "0x180885F10")]
        set
        {
            // Reimplemented token=0x0600B7B1 nativeRVA=0x885F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._isGrounded = value;
        }
    }

    [Token(Token = "0x17001BA0")]
    public Vector3 SurfaceNormal
    {
        [Token(Token = "0x600B7B2")]
        [Address(RVA = "0x885F20", Offset = "0x884920", VA = "0x180885F20")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7B2 token=0x600B7B2 RVA=0x885F20"); }
        [Token(Token = "0x600B7B3")]
        [Address(RVA = "0x885F40", Offset = "0x884940", VA = "0x180885F40")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7B3 token=0x600B7B3 RVA=0x885F40"); }
    }

    [Token(Token = "0x17001BA1")]
    public Vector3 PlayerSurfaceUpAlignNormal
    {
        [Token(Token = "0x600B7B4")]
        [Address(RVA = "0x885F60", Offset = "0x884960", VA = "0x180885F60")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7B4 token=0x600B7B4 RVA=0x885F60"); }
        [Token(Token = "0x600B7B5")]
        [Address(RVA = "0x885F80", Offset = "0x884980", VA = "0x180885F80")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7B5 token=0x600B7B5 RVA=0x885F80"); }
    }

    [Token(Token = "0x17001BA2")]
    public Vector3 Slope
    {
        [Token(Token = "0x600B7B6")]
        [Address(RVA = "0x885FA0", Offset = "0x8849A0", VA = "0x180885FA0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7B6 token=0x600B7B6 RVA=0x885FA0"); }
        [Token(Token = "0x600B7B7")]
        [Address(RVA = "0x885FC0", Offset = "0x8849C0", VA = "0x180885FC0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7B7 token=0x600B7B7 RVA=0x885FC0"); }
    }

    [Token(Token = "0x17001BA3")]
    public Vector3 Velocity
    {
        [Token(Token = "0x600B7BA")]
        [Address(RVA = "0x886220", Offset = "0x884C20", VA = "0x180886220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7BA token=0x600B7BA RVA=0x886220"); }
    }

    [Token(Token = "0x17001BA4")]
    public int Step
    {
        [Token(Token = "0x600B7BB")]
        [Address(RVA = "0x729950", Offset = "0x728350", VA = "0x180729950")]
        get
        {
            // Reimplemented token=0x0600B7BB nativeRVA=0x729950.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._step;
        }
        [Token(Token = "0x600B7BC")]
        [Address(RVA = "0x8862B0", Offset = "0x884CB0", VA = "0x1808862B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7BC token=0x600B7BC RVA=0x8862B0"); }
    }

    [Token(Token = "0x17001BA5")]
    public Action PickupAction
    {
        [Token(Token = "0x600B7BD")]
        [Address(RVA = "0x886320", Offset = "0x884D20", VA = "0x180886320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B7BD nativeRVA=0x886320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PickupAction__BackingField;
        }
        [Token(Token = "0x600B7BE")]
        [Address(RVA = "0x886330", Offset = "0x884D30", VA = "0x180886330")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7BE token=0x600B7BE RVA=0x886330"); }
    }

    [Token(Token = "0x17001BA6")]
    public Action<bool> PlantAction
    {
        [Token(Token = "0x600B7BF")]
        [Address(RVA = "0x886390", Offset = "0x884D90", VA = "0x180886390")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B7BF nativeRVA=0x886390.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlantAction__BackingField;
        }
        [Token(Token = "0x600B7C0")]
        [Address(RVA = "0x8863A0", Offset = "0x884DA0", VA = "0x1808863A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7C0 token=0x600B7C0 RVA=0x8863A0"); }
    }

    [Token(Token = "0x17001BA7")]
    private Vector3 SurfaceNormalAccordingToCapsule
    {
        [Token(Token = "0x600B7CF")]
        [Address(RVA = "0x8872D0", Offset = "0x885CD0", VA = "0x1808872D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7CF token=0x600B7CF RVA=0x8872D0"); }
    }

    [Token(Token = "0x17001BA8")]
    public float FallHeight
    {
        [Token(Token = "0x600B7D1")]
        [Address(RVA = "0x8879B0", Offset = "0x8863B0", VA = "0x1808879B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B7D1 nativeRVA=0x8879B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FallHeight__BackingField;
        }
        [Token(Token = "0x600B7D2")]
        [Address(RVA = "0x8879C0", Offset = "0x8863C0", VA = "0x1808879C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B7D2 nativeRVA=0x8879C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FallHeight__BackingField = value;
        }
    }

    [Token(Token = "0x17001BA9")]
    public float JumpHeight
    {
        [Token(Token = "0x600B7D3")]
        [Address(RVA = "0x8879D0", Offset = "0x8863D0", VA = "0x1808879D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B7D3 nativeRVA=0x8879D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.JumpHeight__BackingField;
        }
        [Token(Token = "0x600B7D4")]
        [Address(RVA = "0x8879E0", Offset = "0x8863E0", VA = "0x1808879E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B7D4 nativeRVA=0x8879E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.JumpHeight__BackingField = value;
        }
    }

    [Token(Token = "0x17001BAA")]
    public virtual bool CanSprint
    {
        [Token(Token = "0x600B7D5")]
        [Address(RVA = "0x8879F0", Offset = "0x8863F0", VA = "0x1808879F0", Slot = "54")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7D5 token=0x600B7D5 RVA=0x8879F0"); }
    }

    [Token(Token = "0x17001BAB")]
    public virtual bool CanJump
    {
        [Token(Token = "0x600B7D6")]
        [Address(RVA = "0x887C50", Offset = "0x886650", VA = "0x180887C50", Slot = "55")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7D6 token=0x600B7D6 RVA=0x887C50"); }
    }

    [Token(Token = "0x17001BAC")]
    public virtual bool CanWalk
    {
        [Token(Token = "0x600B7D7")]
        [Address(RVA = "0x887C80", Offset = "0x886680", VA = "0x180887C80", Slot = "56")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7D7 token=0x600B7D7 RVA=0x887C80"); }
    }

    [Token(Token = "0x17001BAD")]
    public bool IsSprintEnabled
    {
        [Token(Token = "0x600B7E0")]
        [Address(RVA = "0x889950", Offset = "0x888350", VA = "0x180889950", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7E0 token=0x600B7E0 RVA=0x889950"); }
    }

    [Token(Token = "0x17001BAE")]
    public float VaultingSpeed
    {
        [Token(Token = "0x600B7E9")]
        [Address(RVA = "0x88A440", Offset = "0x888E40", VA = "0x18088A440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B7E9 nativeRVA=0x88A440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VaultingSpeed__BackingField;
        }
        [Token(Token = "0x600B7EA")]
        [Address(RVA = "0x88A450", Offset = "0x888E50", VA = "0x18088A450")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B7EA nativeRVA=0x88A450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VaultingSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17001BAF")]
    public Vector3 ForwardProjectionOnSurface
    {
        [Token(Token = "0x600B809")]
        [Address(RVA = "0x88E390", Offset = "0x88CD90", VA = "0x18088E390")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B809 token=0x600B809 RVA=0x88E390"); }
    }

    [Token(Token = "0x17001BB0")]
    public virtual bool CanProne
    {
        [Token(Token = "0x600B80A")]
        [Address(RVA = "0x88E520", Offset = "0x88CF20", VA = "0x18088E520", Slot = "60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B80A token=0x600B80A RVA=0x88E520"); }
    }

    [Token(Token = "0x17001BB1")]
    public virtual bool CanMoveInProne
    {
        [Token(Token = "0x600B80C")]
        [Address(RVA = "0x88ECB0", Offset = "0x88D6B0", VA = "0x18088ECB0", Slot = "61")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B80C token=0x600B80C RVA=0x88ECB0"); }
    }

    [Token(Token = "0x17001BB2")]
    public bool CanSit
    {
        [Token(Token = "0x600B80D")]
        [Address(RVA = "0x88ECE0", Offset = "0x88D6E0", VA = "0x18088ECE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B80D token=0x600B80D RVA=0x88ECE0"); }
    }

    [Token(Token = "0x17001BB3")]
    public float Overlap
    {
        [Token(Token = "0x600B80F")]
        [Address(RVA = "0x88F280", Offset = "0x88DC80", VA = "0x18088F280")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B80F token=0x600B80F RVA=0x88F280"); }
    }

    [Token(Token = "0x17001BB4")]
    public float OverlapDepth
    {
        [Token(Token = "0x600B810")]
        [Address(RVA = "0x88F2C0", Offset = "0x88DCC0", VA = "0x18088F2C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B810 token=0x600B810 RVA=0x88F2C0"); }
    }

    [Token(Token = "0x17001BB5")]
    public Player.BetterValueBlender IK
    {
        [Token(Token = "0x600B811")]
        [Address(RVA = "0x88F320", Offset = "0x88DD20", VA = "0x18088F320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B811 token=0x600B811 RVA=0x88F320"); }
    }

    [Token(Token = "0x17001BB6")]
    public Dictionary<EPlayerState, BaseMovementState> States
    {
        [Token(Token = "0x600B816")]
        [Address(RVA = "0x88F5A0", Offset = "0x88DFA0", VA = "0x18088F5A0")]
        get
        {
            // Reimplemented token=0x0600B816 nativeRVA=0x88F5A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._states;
        }
    }

    [Token(Token = "0x17001BB7")]
    public int CurrentAnimatorStateIndex
    {
        [Token(Token = "0x600B81E")]
        [Address(RVA = "0x890220", Offset = "0x88EC20", VA = "0x180890220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B81E token=0x600B81E RVA=0x890220"); }
    }

    [Token(Token = "0x17001BB8")]
    public IPlayerStateContainerBehaviour[] GetInitedMovementState
    {
        [Token(Token = "0x600B822")]
        [Address(RVA = "0x890DD0", Offset = "0x88F7D0", VA = "0x180890DD0")]
        get
        {
            // Reimplemented token=0x0600B822 nativeRVA=0x890DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._movementStates;
        }
    }

    [Token(Token = "0x17001BB9")]
    public Vector3 POMOffset
    {
        [Token(Token = "0x600B824")]
        [Address(RVA = "0x891130", Offset = "0x88FB30", VA = "0x180891130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B824 token=0x600B824 RVA=0x891130"); }
    }

    [Token(Token = "0x17001BBA")]
    public bool BlockFirearms
    {
        [Token(Token = "0x600B82C")]
        [Address(RVA = "0x892B20", Offset = "0x891520", VA = "0x180892B20")]
        get
        {
            // Reimplemented token=0x0600B82C nativeRVA=0x892B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._blockFirearms;
        }
        [Token(Token = "0x600B82D")]
        [Address(RVA = "0x892B30", Offset = "0x891530", VA = "0x180892B30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B82D token=0x600B82D RVA=0x892B30"); }
    }

    [Token(Token = "0x17001BBB")]
    public Quaternion AnimatorDeltaRotation
    {
        [Token(Token = "0x600B82F")]
        [Address(RVA = "0x892C00", Offset = "0x891600", VA = "0x180892C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B82F token=0x600B82F RVA=0x892C00"); }
    }

    [Token(Token = "0x17001BBC")]
    public Vector3 PlayerAnimatorDeltaPosition
    {
        [Token(Token = "0x600B830")]
        [Address(RVA = "0x892CA0", Offset = "0x8916A0", VA = "0x180892CA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B830 token=0x600B830 RVA=0x892CA0"); }
    }

    [Token(Token = "0x17001BBD")]
    public float PlayerAnimatorTransitionSpeed
    {
        [Token(Token = "0x600B831")]
        [Address(RVA = "0x892D90", Offset = "0x891790", VA = "0x180892D90")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B831 token=0x600B831 RVA=0x892D90"); }
    }

    [Token(Token = "0x17001BBE")]
    public bool IsAnimatorInteractionOn
    {
        [Token(Token = "0x600B868")]
        [Address(RVA = "0x8952B0", Offset = "0x893CB0", VA = "0x1808952B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B868 token=0x600B868 RVA=0x8952B0"); }
    }

    [Token(Token = "0x17001BBF")]
    public virtual Error CanInteract
    {
        [Token(Token = "0x600B869")]
        [Address(RVA = "0x895460", Offset = "0x893E60", VA = "0x180895460", Slot = "95")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B869 token=0x600B869 RVA=0x895460"); }
    }

    [Token(Token = "0x17001BC0")]
    public virtual bool StateLocksInventory
    {
        [Token(Token = "0x600B86A")]
        [Address(RVA = "0x8956B0", Offset = "0x8940B0", VA = "0x1808956B0", Slot = "96")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B86A token=0x600B86A RVA=0x8956B0"); }
    }

    [Token(Token = "0x17001BC1")]
    public StationaryWeapon StationaryWeapon
    {
        [Token(Token = "0x600B86B")]
        [Address(RVA = "0x895700", Offset = "0x894100", VA = "0x180895700")]
        get
        {
            // Reimplemented token=0x0600B86B nativeRVA=0x895700.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stationaryWeapon;
        }
        [Token(Token = "0x600B86C")]
        [Address(RVA = "0x895710", Offset = "0x894110", VA = "0x180895710")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B86C token=0x600B86C RVA=0x895710"); }
    }

    [Token(Token = "0x17001BC2")]
    public bool IsStationaryWeaponInHands
    {
        [Token(Token = "0x600B86D")]
        [Address(RVA = "0x895770", Offset = "0x894170", VA = "0x180895770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B86D token=0x600B86D RVA=0x895770"); }
    }

    [Token(Token = "0x17001BC3")]
    public EMovementDirection DiscreteDirection
    {
        [Token(Token = "0x600B86E")]
        [Address(RVA = "0x8958C0", Offset = "0x8942C0", VA = "0x1808958C0")]
        get
        {
            // Reimplemented token=0x0600B86E nativeRVA=0x8958C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._discreteDirection;
        }
        [Token(Token = "0x600B86F")]
        [Address(RVA = "0x8958D0", Offset = "0x8942D0", VA = "0x1808958D0")]
        set
        {
            // Reimplemented token=0x0600B86F nativeRVA=0x8958D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._discreteDirection = value;
        }
    }

    [Token(Token = "0x17001BC4")]
    public float PoseInertia
    {
        [Token(Token = "0x600B870")]
        [Address(RVA = "0x8958E0", Offset = "0x8942E0", VA = "0x1808958E0")]
        get
        {
            // Reimplemented token=0x0600B870 nativeRVA=0x8958E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._poseInertia;
        }
        [Token(Token = "0x600B871")]
        [Address(RVA = "0x8958F0", Offset = "0x8942F0", VA = "0x1808958F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B871 token=0x600B871 RVA=0x8958F0"); }
    }

    [Token(Token = "0x17001BC5")]
    public float WalkInertia
    {
        [Token(Token = "0x600B872")]
        [Address(RVA = "0x895960", Offset = "0x894360", VA = "0x180895960")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B872 nativeRVA=0x895960.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WalkInertia__BackingField;
        }
        [Token(Token = "0x600B873")]
        [Address(RVA = "0x895970", Offset = "0x894370", VA = "0x180895970")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600B873 nativeRVA=0x895970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WalkInertia__BackingField = value;
        }
    }

    [Token(Token = "0x17001BC6")]
    public float SprintBrakeInertia
    {
        [Token(Token = "0x600B874")]
        [Address(RVA = "0x895980", Offset = "0x894380", VA = "0x180895980")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B874 nativeRVA=0x895980.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SprintBrakeInertia__BackingField;
        }
        [Token(Token = "0x600B875")]
        [Address(RVA = "0x895990", Offset = "0x894390", VA = "0x180895990")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600B875 nativeRVA=0x895990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SprintBrakeInertia__BackingField = value;
        }
    }

    [Token(Token = "0x17001BC7")]
    public float CachedMaxTimeWithoutInput
    {
        [Token(Token = "0x600B876")]
        [Address(RVA = "0x8959A0", Offset = "0x8943A0", VA = "0x1808959A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B876 nativeRVA=0x8959A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedMaxTimeWithoutInput__BackingField;
        }
        [Token(Token = "0x600B877")]
        [Address(RVA = "0x8959B0", Offset = "0x8943B0", VA = "0x1808959B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B877 nativeRVA=0x8959B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CachedMaxTimeWithoutInput__BackingField = value;
        }
    }

    [Token(Token = "0x17001BC8")]
    public float CachedExitSpeedThreshold
    {
        [Token(Token = "0x600B878")]
        [Address(RVA = "0x8959C0", Offset = "0x8943C0", VA = "0x1808959C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B878 nativeRVA=0x8959C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedExitSpeedThreshold__BackingField;
        }
        [Token(Token = "0x600B879")]
        [Address(RVA = "0x8959D0", Offset = "0x8943D0", VA = "0x1808959D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B879 nativeRVA=0x8959D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CachedExitSpeedThreshold__BackingField = value;
        }
    }

    [Token(Token = "0x17001BC9")]
    public float CachedMoveTimeRange
    {
        [Token(Token = "0x600B87A")]
        [Address(RVA = "0x8959E0", Offset = "0x8943E0", VA = "0x1808959E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B87A nativeRVA=0x8959E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedMoveTimeRange__BackingField;
        }
        [Token(Token = "0x600B87B")]
        [Address(RVA = "0x8959F0", Offset = "0x8943F0", VA = "0x1808959F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B87B nativeRVA=0x8959F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CachedMoveTimeRange__BackingField = value;
        }
    }

    [Token(Token = "0x17001BCA")]
    public float CachedDiagonalStayTime
    {
        [Token(Token = "0x600B87C")]
        [Address(RVA = "0x895A00", Offset = "0x894400", VA = "0x180895A00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B87C nativeRVA=0x895A00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedDiagonalStayTime__BackingField;
        }
        [Token(Token = "0x600B87D")]
        [Address(RVA = "0x895A10", Offset = "0x894410", VA = "0x180895A10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B87D nativeRVA=0x895A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CachedDiagonalStayTime__BackingField = value;
        }
    }

    [Token(Token = "0x17001BCB")]
    public float CachedProneSpeedAcceleration
    {
        [Token(Token = "0x600B87E")]
        [Address(RVA = "0x895A20", Offset = "0x894420", VA = "0x180895A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B87E nativeRVA=0x895A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedProneSpeedAcceleration__BackingField;
        }
        [Token(Token = "0x600B87F")]
        [Address(RVA = "0x895A30", Offset = "0x894430", VA = "0x180895A30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B87F nativeRVA=0x895A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CachedProneSpeedAcceleration__BackingField = value;
        }
    }

    [Token(Token = "0x17001BCC")]
    public float CachedProneDirectionAcceleration
    {
        [Token(Token = "0x600B880")]
        [Address(RVA = "0x895A40", Offset = "0x894440", VA = "0x180895A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B880 nativeRVA=0x895A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedProneDirectionAcceleration__BackingField;
        }
        [Token(Token = "0x600B881")]
        [Address(RVA = "0x895A50", Offset = "0x894450", VA = "0x180895A50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B881 nativeRVA=0x895A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CachedProneDirectionAcceleration__BackingField = value;
        }
    }

    [Token(Token = "0x17001BCD")]
    public float CachedMovementAccelerationRange
    {
        [Token(Token = "0x600B882")]
        [Address(RVA = "0x895A60", Offset = "0x894460", VA = "0x180895A60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B882 nativeRVA=0x895A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedMovementAccelerationRange__BackingField;
        }
        [Token(Token = "0x600B883")]
        [Address(RVA = "0x895A70", Offset = "0x894470", VA = "0x180895A70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B883 nativeRVA=0x895A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CachedMovementAccelerationRange__BackingField = value;
        }
    }

    [Token(Token = "0x17001BCE")]
    public float CachedSprintTransitionMotionPreservation
    {
        [Token(Token = "0x600B884")]
        [Address(RVA = "0x895A80", Offset = "0x894480", VA = "0x180895A80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B884 nativeRVA=0x895A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedSprintTransitionMotionPreservation__BackingField;
        }
        [Token(Token = "0x600B885")]
        [Address(RVA = "0x895A90", Offset = "0x894490", VA = "0x180895A90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B885 nativeRVA=0x895A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CachedSprintTransitionMotionPreservation__BackingField = value;
        }
    }

    [Token(Token = "0x17001BCF")]
    public float CachedTiltStartSideBackSpeed
    {
        [Token(Token = "0x600B886")]
        [Address(RVA = "0x895AA0", Offset = "0x8944A0", VA = "0x180895AA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B886 nativeRVA=0x895AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedTiltStartSideBackSpeed__BackingField;
        }
        [Token(Token = "0x600B887")]
        [Address(RVA = "0x895AB0", Offset = "0x8944B0", VA = "0x180895AB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B887 nativeRVA=0x895AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CachedTiltStartSideBackSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17001BD0")]
    public float CachedTiltAcceleration
    {
        [Token(Token = "0x600B888")]
        [Address(RVA = "0x895AC0", Offset = "0x8944C0", VA = "0x180895AC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B888 nativeRVA=0x895AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedTiltAcceleration__BackingField;
        }
        [Token(Token = "0x600B889")]
        [Address(RVA = "0x895AD0", Offset = "0x8944D0", VA = "0x180895AD0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B889 nativeRVA=0x895AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CachedTiltAcceleration__BackingField = value;
        }
    }

    [Token(Token = "0x17001BD1")]
    public float CachedTiltMaxSideBackSpeed
    {
        [Token(Token = "0x600B88A")]
        [Address(RVA = "0x895AE0", Offset = "0x8944E0", VA = "0x180895AE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B88A nativeRVA=0x895AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CachedTiltMaxSideBackSpeed__BackingField;
        }
        [Token(Token = "0x600B88B")]
        [Address(RVA = "0x895AF0", Offset = "0x8944F0", VA = "0x180895AF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600B88B nativeRVA=0x895AF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CachedTiltMaxSideBackSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17001BD2")]
    public float CachedInertiaBackwardCoef
    {
        [Token(Token = "0x600B88C")]
        [Address(RVA = "0x895B00", Offset = "0x894500", VA = "0x180895B00")]
        get
        {
            // Reimplemented token=0x0600B88C nativeRVA=0x895B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._inertiaBackwardCoef;
        }
    }

    [Token(Token = "0x17001BD3")]
    public float DeltaRotation
    {
        [Token(Token = "0x600B88D")]
        [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0")]
        get
        {
            // Reimplemented token=0x0600B88D nativeRVA=0x8813E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._handsToBodyAngle;
        }
    }

    [Token(Token = "0x17001BD4")]
    public WorldInteractiveObject InteractionDoor
    {
        [Token(Token = "0x600B8A6")]
        [Address(RVA = "0x896F90", Offset = "0x895990", VA = "0x180896F90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B8A6 nativeRVA=0x896F90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractionDoor__BackingField;
        }
    }

    [Token(Token = "0x17001BD5")]
    public InteractionResult InteractionDoorResult
    {
        [Token(Token = "0x600B8A7")]
        [Address(RVA = "0x896FA0", Offset = "0x8959A0", VA = "0x180896FA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B8A7 nativeRVA=0x896FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractionDoorResult__BackingField;
        }
    }

    [Token(Token = "0x17001BD6")]
    private Vector3 EFT_002EVaulting_002EIVaultingContext_002EMovementDirection
    {
        [Token(Token = "0x600B8AA")]
        [Address(RVA = "0x8970B0", Offset = "0x895AB0", VA = "0x1808970B0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8AA token=0x600B8AA RVA=0x8970B0"); }
    }

    [Token(Token = "0x17001BD7")]
    public Transform VaultingGridRoot
    {
        [Token(Token = "0x600B8AB")]
        [Address(RVA = "0x8970E0", Offset = "0x895AE0", VA = "0x1808970E0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8AB token=0x600B8AB RVA=0x8970E0"); }
    }

    [Token(Token = "0x17001BD8")]
    public bool IsInMountedState
    {
        [Token(Token = "0x600B8AC")]
        [Address(RVA = "0x897110", Offset = "0x895B10", VA = "0x180897110")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8AC token=0x600B8AC RVA=0x897110"); }
    }

    [Token(Token = "0x17001BD9")]
    public PlayerMountingPointData PlayerMountingPointData
    {
        [Token(Token = "0x600B8AD")]
        [Address(RVA = "0x897140", Offset = "0x895B40", VA = "0x180897140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B8AD nativeRVA=0x897140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerMountingPointData__BackingField;
        }
    }

    [Token(Token = "0x14000204")]
    public event Action<EPhysicalCondition, EPhysicalCondition> PhysicalConditionChanged
    {
        [Token(Token = "0x600B6E8")]
        [Address(RVA = "0x8791F0", Offset = "0x877BF0", VA = "0x1808791F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6E8 token=0x600B6E8 RVA=0x8791F0"); }
        [Token(Token = "0x600B6E9")]
        [Address(RVA = "0x879310", Offset = "0x877D10", VA = "0x180879310")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6E9 token=0x600B6E9 RVA=0x879310"); }
    }

    [Token(Token = "0x14000205")]
    public event Action<ECantRotate> OnCantRotate
    {
        [Token(Token = "0x600B6EA")]
        [Address(RVA = "0x879430", Offset = "0x877E30", VA = "0x180879430")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6EA token=0x600B6EA RVA=0x879430"); }
        [Token(Token = "0x600B6EB")]
        [Address(RVA = "0x879550", Offset = "0x877F50", VA = "0x180879550")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6EB token=0x600B6EB RVA=0x879550"); }
    }

    [Token(Token = "0x14000206")]
    public event Action<float, float, float, int> OnMaxSpeedChangedEvent
    {
        [Token(Token = "0x600B6ED")]
        [Address(RVA = "0x879680", Offset = "0x878080", VA = "0x180879680")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6ED token=0x600B6ED RVA=0x879680"); }
        [Token(Token = "0x600B6EE")]
        [Address(RVA = "0x8797A0", Offset = "0x8781A0", VA = "0x1808797A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6EE token=0x600B6EE RVA=0x8797A0"); }
    }

    [Token(Token = "0x14000207")]
    public event Action OnCharacterControllerSpeedLimitChanged
    {
        [Token(Token = "0x600B6EF")]
        [Address(RVA = "0x8798C0", Offset = "0x8782C0", VA = "0x1808798C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6EF token=0x600B6EF RVA=0x8798C0"); }
        [Token(Token = "0x600B6F0")]
        [Address(RVA = "0x8799C0", Offset = "0x8783C0", VA = "0x1808799C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6F0 token=0x600B6F0 RVA=0x8799C0"); }
    }

    [Token(Token = "0x14000208")]
    public event OnStateChangeDelegate OnStateChanged
    {
        [Token(Token = "0x600B705")]
        [Address(RVA = "0x87A160", Offset = "0x878B60", VA = "0x18087A160")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B705 token=0x600B705 RVA=0x87A160"); }
        [Token(Token = "0x600B706")]
        [Address(RVA = "0x87A260", Offset = "0x878C60", VA = "0x18087A260")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B706 token=0x600B706 RVA=0x87A260"); }
    }

    [Token(Token = "0x14000209")]
    public event Action<int> OnPoseChanged
    {
        [Token(Token = "0x600B707")]
        [Address(RVA = "0x87A360", Offset = "0x878D60", VA = "0x18087A360")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B707 token=0x600B707 RVA=0x87A360"); }
        [Token(Token = "0x600B708")]
        [Address(RVA = "0x87A480", Offset = "0x878E80", VA = "0x18087A480")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B708 token=0x600B708 RVA=0x87A480"); }
    }

    [Token(Token = "0x1400020A")]
    public event OnClientAnimatorStateIndexChangedDelegate OnClientAnimatorStateIndexChanged
    {
        [Token(Token = "0x600B70B")]
        [Address(RVA = "0x87A710", Offset = "0x879110", VA = "0x18087A710")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B70B token=0x600B70B RVA=0x87A710"); }
        [Token(Token = "0x600B70C")]
        [Address(RVA = "0x87A810", Offset = "0x879210", VA = "0x18087A810")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B70C token=0x600B70C RVA=0x87A810"); }
    }

    [Token(Token = "0x1400020B")]
    public event Action<float, int> OnSmoothedPoseLevelChange
    {
        [Token(Token = "0x600B738")]
        [Address(RVA = "0x87D400", Offset = "0x87BE00", VA = "0x18087D400")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B738 token=0x600B738 RVA=0x87D400"); }
        [Token(Token = "0x600B739")]
        [Address(RVA = "0x87D520", Offset = "0x87BF20", VA = "0x18087D520")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B739 token=0x600B739 RVA=0x87D520"); }
    }

    [Token(Token = "0x1400020C")]
    public event Action<CollisionFlags, Vector3> OnMotionApplied
    {
        [Token(Token = "0x600B751")]
        [Address(RVA = "0x880070", Offset = "0x87EA70", VA = "0x180880070")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B751 token=0x600B751 RVA=0x880070"); }
        [Token(Token = "0x600B752")]
        [Address(RVA = "0x880190", Offset = "0x87EB90", VA = "0x180880190")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B752 token=0x600B752 RVA=0x880190"); }
    }

    [Token(Token = "0x1400020D")]
    public event Action<float> OnTiltChanged
    {
        [Token(Token = "0x600B78C")]
        [Address(RVA = "0x884310", Offset = "0x882D10", VA = "0x180884310")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B78C token=0x600B78C RVA=0x884310"); }
        [Token(Token = "0x600B78D")]
        [Address(RVA = "0x884430", Offset = "0x882E30", VA = "0x180884430")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B78D token=0x600B78D RVA=0x884430"); }
    }

    [Token(Token = "0x1400020E")]
    public event Action<float> StationaryTiltChanged
    {
        [Token(Token = "0x600B78E")]
        [Address(RVA = "0x884550", Offset = "0x882F50", VA = "0x180884550")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B78E token=0x600B78E RVA=0x884550"); }
        [Token(Token = "0x600B78F")]
        [Address(RVA = "0x884670", Offset = "0x883070", VA = "0x180884670")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B78F token=0x600B78F RVA=0x884670"); }
    }

    [Token(Token = "0x1400020F")]
    public event Action<int, int> OnStepChanged
    {
        [Token(Token = "0x600B7B8")]
        [Address(RVA = "0x885FE0", Offset = "0x8849E0", VA = "0x180885FE0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7B8 token=0x600B7B8 RVA=0x885FE0"); }
        [Token(Token = "0x600B7B9")]
        [Address(RVA = "0x886100", Offset = "0x884B00", VA = "0x180886100")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7B9 token=0x600B7B9 RVA=0x886100"); }
    }

    [Token(Token = "0x14000210")]
    public event Action<Player.AbstractHandsController, Player.AbstractHandsController> OnHandsControllerChanged
    {
        [Token(Token = "0x600B894")]
        [Address(RVA = "0x8963D0", Offset = "0x894DD0", VA = "0x1808963D0")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B894 token=0x600B894 RVA=0x8963D0"); }
        [Token(Token = "0x600B895")]
        [Address(RVA = "0x8963F0", Offset = "0x894DF0", VA = "0x1808963F0")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B895 token=0x600B895 RVA=0x8963F0"); }
    }

    [Token(Token = "0x14000211")]
    public event Action HandsChangingEvent
    {
        [Token(Token = "0x600B896")]
        [Address(RVA = "0x896410", Offset = "0x894E10", VA = "0x180896410")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B896 token=0x600B896 RVA=0x896410"); }
        [Token(Token = "0x600B897")]
        [Address(RVA = "0x896430", Offset = "0x894E30", VA = "0x180896430")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B897 token=0x600B897 RVA=0x896430"); }
    }

    [Token(Token = "0x600B70A")]
    [Address(RVA = "0x87A660", Offset = "0x879060", VA = "0x18087A660")]
    public int StaminaPoseIndex(bool isInPronePose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B70A token=0x600B70A RVA=0x87A660");
    }

    [Token(Token = "0x600B70D")]
    [Address(RVA = "0x87A910", Offset = "0x879310", VA = "0x18087A910")]
    public void SetCurrentClientAnimatorStateIndex(int hashTableIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B70D token=0x600B70D RVA=0x87A910");
    }

    [Token(Token = "0x600B714")]
    [Address(RVA = "0x87AB00", Offset = "0x879500", VA = "0x18087AB00")]
    public void ResetPhysicalCondition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B714 token=0x600B714 RVA=0x87AB00");
    }

    [Token(Token = "0x600B715")]
    [Address(RVA = "0x87ACE0", Offset = "0x8796E0", VA = "0x18087ACE0")]
    public void CopyPhysicalCondition(EPhysicalCondition conditionForCopy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B715 token=0x600B715 RVA=0x87ACE0");
    }

    [Token(Token = "0x600B717")]
    [Address(RVA = "0x87AEF0", Offset = "0x8798F0", VA = "0x18087AEF0")]
    public void GrounderSetActive(bool grounderIsOn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B717 token=0x600B717 RVA=0x87AEF0");
    }

    [Token(Token = "0x600B718")]
    [Address(RVA = "0x87AF40", Offset = "0x879940", VA = "0x18087AF40")]
    public void OnJump()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B718 token=0x600B718 RVA=0x87AF40");
    }

    [Token(Token = "0x600B719")]
    [Address(RVA = "0x87AFB0", Offset = "0x8799B0", VA = "0x18087AFB0")]
    public void PlayBreachSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B719 token=0x600B719 RVA=0x87AFB0");
    }

    [Token(Token = "0x600B71A")]
    [Address(RVA = "0x87B150", Offset = "0x879B50", VA = "0x18087B150")]
    public void OnBreach()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B71A token=0x600B71A RVA=0x87B150");
    }

    [Token(Token = "0x600B71B")]
    [Address(RVA = "0x87B320", Offset = "0x879D20", VA = "0x18087B320")]
    public void OnJumpEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B71B token=0x600B71B RVA=0x87B320");
    }

    [Token(Token = "0x600B71C")]
    [Address(RVA = "0x87B480", Offset = "0x879E80", VA = "0x18087B480")]
    public Vector3 RibcagePosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B71C token=0x600B71C RVA=0x87B480");
    }

    [Token(Token = "0x600B71D")]
    [Address(RVA = "0x87B4E0", Offset = "0x879EE0", VA = "0x18087B4E0")]
    public void SetActiveHandsToBodyRotation(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B71D token=0x600B71D RVA=0x87B4E0");
    }

    [Token(Token = "0x600B71E")]
    [Address(RVA = "0x87B4F0", Offset = "0x879EF0", VA = "0x18087B4F0")]
    public Transform RootJointTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B71E token=0x600B71E RVA=0x87B4F0");
    }

    [Token(Token = "0x600B71F")]
    [Address(RVA = "0x87B520", Offset = "0x879F20", VA = "0x18087B520")]
    public bool PhysicalConditionIs(EPhysicalCondition c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B71F token=0x600B71F RVA=0x87B520");
    }

    [Token(Token = "0x600B720")]
    [Address(RVA = "0x87B530", Offset = "0x879F30", VA = "0x18087B530")]
    public bool PhysicalConditionContainsAny(EPhysicalCondition c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B720 token=0x600B720 RVA=0x87B530");
    }

    [Token(Token = "0x600B721")]
    [Address(RVA = "0x87B540", Offset = "0x879F40", VA = "0x18087B540")]
    public bool SetPhysicalCondition(EPhysicalCondition c, bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B721 token=0x600B721 RVA=0x87B540");
    }

    [Token(Token = "0x600B722")]
    [Address(RVA = "0x87B5B0", Offset = "0x879FB0", VA = "0x18087B5B0")]
    private void EmitStepNoise(Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B722 token=0x600B722 RVA=0x87B5B0");
    }

    [Token(Token = "0x600B723")]
    [Address(RVA = "0x87B940", Offset = "0x87A340", VA = "0x18087B940")]
    private void EmitJumpNoise(float powerCoef = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B723 token=0x600B723 RVA=0x87B940");
    }

    [Token(Token = "0x600B724")]
    [Address(RVA = "0x87BB90", Offset = "0x87A590", VA = "0x18087BB90")]
    private void DebugDrawRaysSound(float spreadDistance, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B724 token=0x600B724 RVA=0x87BB90");
    }

    [Token(Token = "0x600B725")]
    [Address(RVA = "0x87C070", Offset = "0x87AA70", VA = "0x18087C070")]
    public void RemoveStateSpeedLimit(Player.ESpeedLimit cause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B725 token=0x600B725 RVA=0x87C070");
    }

    [Token(Token = "0x600B726")]
    [Address(RVA = "0x87C0E0", Offset = "0x87AAE0", VA = "0x18087C0E0")]
    private void UpdateSpeedLimit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B726 token=0x600B726 RVA=0x87C0E0");
    }

    [Token(Token = "0x600B727")]
    [Address(RVA = "0x87C580", Offset = "0x87AF80", VA = "0x18087C580")]
    private void MarkSpeedLimitForUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B727 token=0x600B727 RVA=0x87C580");
    }

    [Token(Token = "0x600B728")]
    [Address(RVA = "0x87C590", Offset = "0x87AF90", VA = "0x18087C590")]
    public void SetAimingSlowdown(bool isAiming, float slow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B728 token=0x600B728 RVA=0x87C590");
    }

    [Token(Token = "0x600B729")]
    [Address(RVA = "0x87C610", Offset = "0x87B010", VA = "0x18087C610")]
    public float ClampSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B729 token=0x600B729 RVA=0x87C610");
    }

    [Token(Token = "0x600B72A")]
    [Address(RVA = "0x87C630", Offset = "0x87B030", VA = "0x18087C630")]
    public Vector2 CalculateLookAtDirection(Vector3 target, Vector3 playerPos, float relativeRootHeight = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B72A token=0x600B72A RVA=0x87C630");
    }

    [Token(Token = "0x600B72B")]
    [Address(RVA = "0x87C860", Offset = "0x87B260", VA = "0x18087C860")]
    public void AddStateSpeedLimit(float speedLimit, Player.ESpeedLimit cause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B72B token=0x600B72B RVA=0x87C860");
    }

    [Token(Token = "0x600B72C")]
    [Address(RVA = "0x87C930", Offset = "0x87B330", VA = "0x18087C930")]
    public void AddStateSpeedLimit(float speedLimit, Player.ESpeedLimit cause, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B72C token=0x600B72C RVA=0x87C930");
    }

    [Token(Token = "0x600B72F")]
    [Address(RVA = "0x87CA50", Offset = "0x87B450", VA = "0x18087CA50")]
    public void OnEnterObstacle(ObstacleCollider obstacle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B72F token=0x600B72F RVA=0x87CA50");
    }

    [Token(Token = "0x600B730")]
    [Address(RVA = "0x87CB50", Offset = "0x87B550", VA = "0x18087CB50")]
    public void OnExitObstacle(ObstacleCollider obstacle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B730 token=0x600B730 RVA=0x87CB50");
    }

    [Token(Token = "0x600B731")]
    [Address(RVA = "0x87CBC0", Offset = "0x87B5C0", VA = "0x18087CBC0")]
    public void OnEnterBush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B731 token=0x600B731 RVA=0x87CBC0");
    }

    [Token(Token = "0x600B732")]
    [Address(RVA = "0x87CBD0", Offset = "0x87B5D0", VA = "0x18087CBD0")]
    public void OnExitBush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B732 token=0x600B732 RVA=0x87CBD0");
    }

    [Token(Token = "0x600B733")]
    [Address(RVA = "0x87CBF0", Offset = "0x87B5F0", VA = "0x18087CBF0")]
    public void RefreshObstacleRestrictions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B733 token=0x600B733 RVA=0x87CBF0");
    }

    [Token(Token = "0x600B740")]
    [Address(RVA = "0x87D850", Offset = "0x87C250", VA = "0x18087D850")]
    public static MovementContext Create(Player player, Func<ICharacterController> characterControllerGetter, LayerMask groundMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B740 token=0x600B740 RVA=0x87D850");
    }

    [Token(Token = "0x600B741")]
    protected static TMovementContext Create<TMovementContext>(
        Player player,
        Func<ICharacterController> characterControllerGetter,
        LayerMask groundMask
    )
        where TMovementContext : MovementContext, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B741 token=0x600B741 RVA=unavailable");
    }

    [Token(Token = "0x600B742")]
    [Address(RVA = "0x87D8E0", Offset = "0x87C2E0", VA = "0x18087D8E0")]
    private static void InitInertiaValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B742 token=0x600B742 RVA=0x87D8E0");
    }

    [Token(Token = "0x600B743")]
    [Address(RVA = "0x87DFC0", Offset = "0x87C9C0", VA = "0x18087DFC0", Slot = "26")]
    protected virtual void InitComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B743 token=0x600B743 RVA=0x87DFC0");
    }

    [Token(Token = "0x600B744")]
    [Address(RVA = "0x87DFD0", Offset = "0x87C9D0", VA = "0x18087DFD0")]
    private void InitObstacleCollisionComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B744 token=0x600B744 RVA=0x87DFD0");
    }

    [Token(Token = "0x600B745")]
    [Address(RVA = "0x87E250", Offset = "0x87CC50", VA = "0x18087E250", Slot = "27")]
    protected virtual void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B745 token=0x600B745 RVA=0x87E250");
    }

    [Token(Token = "0x600B746")]
    [Address(RVA = "0x87E810", Offset = "0x87D210", VA = "0x18087E810")]
    private void UpdateInertiaCurveCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B746 token=0x600B746 RVA=0x87E810");
    }

    [Token(Token = "0x600B747")]
    [Address(RVA = "0x87EC20", Offset = "0x87D620", VA = "0x18087EC20")]
    private void UpdateStrengthCurveCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B747 token=0x600B747 RVA=0x87EC20");
    }

    [Token(Token = "0x600B748")]
    [Address(RVA = "0x87EE00", Offset = "0x87D800", VA = "0x18087EE00", Slot = "28")]
    protected virtual void WeightRelatedValuesUpdated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B748 token=0x600B748 RVA=0x87EE00");
    }

    [Token(Token = "0x600B749")]
    [Address(RVA = "0x87F4C0", Offset = "0x87DEC0", VA = "0x18087F4C0", Slot = "29")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B749 token=0x600B749 RVA=0x87F4C0");
    }

    [Token(Token = "0x600B74A")]
    [Address(RVA = "0x87FA50", Offset = "0x87E450", VA = "0x18087FA50")]
    public void InitMovementStates(IPlayerStateContainerBehaviour[] playerStates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B74A token=0x600B74A RVA=0x87FA50");
    }

    [Token(Token = "0x600B74B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "30")]
    public virtual void Flash(ref Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B74B token=0x600B74B RVA=0x6C2000");
    }

    [Token(Token = "0x600B753")]
    [Address(RVA = "0x8802B0", Offset = "0x87ECB0", VA = "0x1808802B0", Slot = "33")]
    public virtual void ApplyApproachMotion(Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B753 token=0x600B753 RVA=0x8802B0");
    }

    [Token(Token = "0x600B754")]
    [Address(RVA = "0x8802F0", Offset = "0x87ECF0", VA = "0x1808802F0", Slot = "34")]
    public virtual void ApplyMotion(Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B754 token=0x600B754 RVA=0x8802F0");
    }

    [Token(Token = "0x600B755")]
    [Address(RVA = "0x880320", Offset = "0x87ED20", VA = "0x180880320")]
    public void AnimatorStatesLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B755 token=0x600B755 RVA=0x880320");
    }

    [Token(Token = "0x600B756")]
    [Address(RVA = "0x880380", Offset = "0x87ED80", VA = "0x180880380", Slot = "35")]
    protected virtual void DirectApplyMotion(Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B756 token=0x600B756 RVA=0x880380");
    }

    [Token(Token = "0x600B757")]
    [Address(RVA = "0x880850", Offset = "0x87F250", VA = "0x180880850")]
    private void ExecuteDelayedMovementLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B757 token=0x600B757 RVA=0x880850");
    }

    [Token(Token = "0x600B758")]
    [Address(RVA = "0x880900", Offset = "0x87F300", VA = "0x180880900")]
    public bool ValidateMotion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B758 token=0x600B758 RVA=0x880900");
    }

    [Token(Token = "0x600B759")]
    [Address(RVA = "0x8809C0", Offset = "0x87F3C0", VA = "0x1808809C0")]
    private void DampPlatformMotion(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B759 token=0x600B759 RVA=0x8809C0");
    }

    [Token(Token = "0x600B75A")]
    [Address(RVA = "0x880A50", Offset = "0x87F450", VA = "0x180880A50", Slot = "36")]
    public virtual void ApplyRotation(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B75A token=0x600B75A RVA=0x880A50");
    }

    [Token(Token = "0x600B75B")]
    [Address(RVA = "0x880D60", Offset = "0x87F760", VA = "0x180880D60")]
    public void UpdateStationaryDeltaAngle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B75B token=0x600B75B RVA=0x880D60");
    }

    [Token(Token = "0x600B75C")]
    [Address(RVA = "0x880D80", Offset = "0x87F780", VA = "0x180880D80", Slot = "37")]
    public virtual void UpdateDeltaAngle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B75C token=0x600B75C RVA=0x880D80");
    }

    [Token(Token = "0x600B75D")]
    [Address(RVA = "0x880EA0", Offset = "0x87F8A0", VA = "0x180880EA0", Slot = "38")]
    public virtual void UpdateAnimatorRotationParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B75D token=0x600B75D RVA=0x880EA0");
    }

    [Token(Token = "0x600B762")]
    [Address(RVA = "0x881030", Offset = "0x87FA30", VA = "0x180881030")]
    public Vector3 TransformVector(Vector3 vector3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B762 token=0x600B762 RVA=0x881030");
    }

    [Token(Token = "0x600B763")]
    [Address(RVA = "0x881090", Offset = "0x87FA90", VA = "0x180881090")]
    public Vector3 InverseTransformVector(Vector3 vector3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B763 token=0x600B763 RVA=0x881090");
    }

    [Token(Token = "0x600B764")]
    [Address(RVA = "0x8810F0", Offset = "0x87FAF0", VA = "0x1808810F0")]
    public Vector3 InverseTransformPoint(Vector3 vector3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B764 token=0x600B764 RVA=0x8810F0");
    }

    [Token(Token = "0x600B768")]
    [Address(RVA = "0x881300", Offset = "0x87FD00", VA = "0x180881300")]
    public void AddRotaionDelta(float rotationDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B768 token=0x600B768 RVA=0x881300");
    }

    [Token(Token = "0x600B778")]
    [Address(RVA = "0x881520", Offset = "0x87FF20", VA = "0x180881520")]
    public void UpdatePoseAfterProne()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B778 token=0x600B778 RVA=0x881520");
    }

    [Token(Token = "0x600B779")]
    [Address(RVA = "0x881550", Offset = "0x87FF50", VA = "0x180881550")]
    public bool SetPoseLevel(float poseLevel, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B779 token=0x600B779 RVA=0x881550");
    }

    [Token(Token = "0x600B77B")]
    [Address(RVA = "0x881A60", Offset = "0x880460", VA = "0x180881A60")]
    public static void CalculatePoseLevelValues(
        float poseLevel,
        float maxPoseLevel,
        Vector3 characterControllerCenter,
        float characterControllerSkinWidth,
        bool prone,
        out float poseLevelResult,
        out float characterControllerHeight,
        out Vector3 characterControllerCenterResult
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B77B token=0x600B77B RVA=0x881A60");
    }

    [Token(Token = "0x600B77C")]
    [Address(RVA = "0x881BD0", Offset = "0x8805D0", VA = "0x180881BD0")]
    public static void CalculatePoseLevelValues(
        float poseLevel,
        Vector3 characterControllerCenter,
        float characterControllerSkinWidth,
        bool prone,
        out float characterControllerHeight,
        out Vector3 characterControllerCenterResult
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B77C token=0x600B77C RVA=0x881BD0");
    }

    [Token(Token = "0x600B77D")]
    [Address(RVA = "0x881D20", Offset = "0x880720", VA = "0x180881D20")]
    public void AdjustCharacterController(bool prone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B77D token=0x600B77D RVA=0x881D20");
    }

    [Token(Token = "0x600B77F")]
    [Address(RVA = "0x882160", Offset = "0x880B60", VA = "0x180882160")]
    public Vector3 PlayerColliderCenterOfHeight(float h)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B77F token=0x600B77F RVA=0x882160");
    }

    [Token(Token = "0x600B780")]
    [Address(RVA = "0x882280", Offset = "0x880C80", VA = "0x180882280")]
    public Vector3 PlayerColliderPointOnCenterAxis(float relativeHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B780 token=0x600B780 RVA=0x882280");
    }

    [Token(Token = "0x600B781")]
    [Address(RVA = "0x882400", Offset = "0x880E00", VA = "0x180882400", Slot = "39")]
    protected virtual void SmoothPoseLevel(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B781 token=0x600B781 RVA=0x882400");
    }

    [Token(Token = "0x600B782")]
    [Address(RVA = "0x8827F0", Offset = "0x8811F0", VA = "0x1808827F0")]
    private void AccumulatePoseRise(float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B782 token=0x600B782 RVA=0x8827F0");
    }

    [Token(Token = "0x600B783")]
    [Address(RVA = "0x8828D0", Offset = "0x8812D0", VA = "0x1808828D0", Slot = "40")]
    public virtual float GetPenetrationDepth([Optional] Vector3? axis, float extraCastLn = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B783 token=0x600B783 RVA=0x8828D0");
    }

    [Token(Token = "0x600B784")]
    [Address(RVA = "0x882C90", Offset = "0x881690", VA = "0x180882C90", Slot = "41")]
    public virtual float GetSpherePenetrationDepth([Optional] Vector3? axis, float radius = 0.1f, float extraCastLn = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B784 token=0x600B784 RVA=0x882C90");
    }

    [Token(Token = "0x600B785")]
    [Address(RVA = "0x882EE0", Offset = "0x8818E0", VA = "0x180882EE0", Slot = "42")]
    public virtual bool CanProneTilt(int direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B785 token=0x600B785 RVA=0x882EE0");
    }

    [Token(Token = "0x600B786")]
    [Address(RVA = "0x883010", Offset = "0x881A10", VA = "0x180883010", Slot = "43")]
    public virtual bool CanRoll(int direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B786 token=0x600B786 RVA=0x883010");
    }

    [Token(Token = "0x600B787")]
    [Address(RVA = "0x8830B0", Offset = "0x881AB0", VA = "0x1808830B0")]
    public bool CanRoll(int direction, Vector3 shift, Vector3 size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B787 token=0x600B787 RVA=0x8830B0");
    }

    [Token(Token = "0x600B788")]
    [Address(RVA = "0x8836E0", Offset = "0x8820E0", VA = "0x1808836E0", Slot = "44")]
    public virtual bool HeadBump(float velocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B788 token=0x600B788 RVA=0x8836E0");
    }

    [Token(Token = "0x600B789")]
    [Address(RVA = "0x8838C0", Offset = "0x8822C0", VA = "0x1808838C0")]
    public bool LegacyTwoPointSteadyGroundCheck(Vector3 origin, float castLn)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B789 token=0x600B789 RVA=0x8838C0");
    }

    [Token(Token = "0x600B78A")]
    [Address(RVA = "0x883CA0", Offset = "0x8826A0", VA = "0x180883CA0", Slot = "45")]
    public virtual bool OverlapOrHasNoGround(
        float depth,
        [Optional] Vector3? axis,
        float width = 0f,
        float heightDivider = 4f,
        float extraCastLn = 0f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B78A token=0x600B78A RVA=0x883CA0");
    }

    [Token(Token = "0x600B78B")]
    [Address(RVA = "0x884100", Offset = "0x882B00", VA = "0x180884100", Slot = "46")]
    public virtual bool HasGround(float depth, [Optional] Vector3? axis, float extraCastLn = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B78B token=0x600B78B RVA=0x884100");
    }

    [Token(Token = "0x600B790")]
    [Address(RVA = "0x884790", Offset = "0x883190", VA = "0x180884790")]
    public void SetBlindFire(float blind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B790 token=0x600B790 RVA=0x884790");
    }

    [Token(Token = "0x600B791")]
    [Address(RVA = "0x8847B0", Offset = "0x8831B0", VA = "0x1808847B0")]
    public void SetTilt(float tilt, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B791 token=0x600B791 RVA=0x8847B0");
    }

    [Token(Token = "0x600B796")]
    [Address(RVA = "0x884AA0", Offset = "0x8834A0", VA = "0x180884AA0")]
    public void UpdateCovertEfficiency(float speed, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B796 token=0x600B796 RVA=0x884AA0");
    }

    [Token(Token = "0x600B797")]
    [Address(RVA = "0x884BB0", Offset = "0x8835B0", VA = "0x180884BB0", Slot = "47")]
    public virtual void SetCharacterMovementSpeed(float characterMovementSpeed, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B797 token=0x600B797 RVA=0x884BB0");
    }

    [Token(Token = "0x600B79F")]
    [Address(RVA = "0x884CF0", Offset = "0x8836F0", VA = "0x180884CF0")]
    public Vector2 ClampRotation(Vector2 rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B79F token=0x600B79F RVA=0x884CF0");
    }

    [Token(Token = "0x600B7A9")]
    [Address(RVA = "0x8856E0", Offset = "0x8840E0", VA = "0x1808856E0")]
    private void SetRotation(Vector2 rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7A9 token=0x600B7A9 RVA=0x8856E0");
    }

    [Token(Token = "0x600B7AA")]
    [Address(RVA = "0x8857F0", Offset = "0x8841F0", VA = "0x1808857F0")]
    private void UpdateCachedDirections()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7AA token=0x600B7AA RVA=0x8857F0");
    }

    [Token(Token = "0x600B7AB")]
    [Address(RVA = "0x885C90", Offset = "0x884690", VA = "0x180885C90")]
    private void SetPreviousRotation(Vector2 rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7AB token=0x600B7AB RVA=0x885C90");
    }

    [Token(Token = "0x600B7AC")]
    [Address(RVA = "0x885DA0", Offset = "0x8847A0", VA = "0x180885DA0")]
    public void SetDirectlyLookRotations(Vector2 current, Vector2 previous)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7AC token=0x600B7AC RVA=0x885DA0");
    }

    [Token(Token = "0x600B7AD")]
    [Address(RVA = "0x885DC0", Offset = "0x8847C0", VA = "0x180885DC0")]
    public void RestorePreviousYaw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7AD token=0x600B7AD RVA=0x885DC0");
    }

    [Token(Token = "0x600B7C1")]
    [Address(RVA = "0x886400", Offset = "0x884E00", VA = "0x180886400")]
    public void SetYawLimit(Vector2 yawLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7C1 token=0x600B7C1 RVA=0x886400");
    }

    [Token(Token = "0x600B7C2")]
    [Address(RVA = "0x8864A0", Offset = "0x884EA0", VA = "0x1808864A0")]
    public void SetRotationLimit(Vector2 yawLimit, Vector2 pitchLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7C2 token=0x600B7C2 RVA=0x8864A0");
    }

    [Token(Token = "0x600B7C3")]
    [Address(RVA = "0x8864E0", Offset = "0x884EE0", VA = "0x1808864E0")]
    public void SetPitchSmoothly(Vector2 pitchLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7C3 token=0x600B7C3 RVA=0x8864E0");
    }

    [Token(Token = "0x600B7C4")]
    [Address(RVA = "0x8864F0", Offset = "0x884EF0", VA = "0x1808864F0")]
    public void SetPitchSmoothly(float upPith, float downPitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7C4 token=0x600B7C4 RVA=0x8864F0");
    }

    [Token(Token = "0x600B7C5")]
    [Address(RVA = "0x886510", Offset = "0x884F10", VA = "0x180886510")]
    public void SetPitchForce(float upPith, float downPitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7C5 token=0x600B7C5 RVA=0x886510");
    }

    [Token(Token = "0x600B7C6")]
    [Address(RVA = "0x886530", Offset = "0x884F30", VA = "0x180886530", Slot = "48")]
    public virtual void ManualUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7C6 token=0x600B7C6 RVA=0x886530");
    }

    [Token(Token = "0x600B7C7")]
    [Address(RVA = "0x886960", Offset = "0x885360", VA = "0x180886960")]
    public void LateFixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7C7 token=0x600B7C7 RVA=0x886960");
    }

    [Token(Token = "0x600B7C8")]
    [Address(RVA = "0x886A50", Offset = "0x885450", VA = "0x180886A50", Slot = "49")]
    protected virtual void SmoothPitchLimitations(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7C8 token=0x600B7C8 RVA=0x886A50");
    }

    [Token(Token = "0x600B7C9")]
    [Address(RVA = "0x886B00", Offset = "0x885500", VA = "0x180886B00", Slot = "50")]
    protected virtual void PreSprintAcceleration(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7C9 token=0x600B7C9 RVA=0x886B00");
    }

    [Token(Token = "0x600B7CA")]
    [Address(RVA = "0x886C20", Offset = "0x885620", VA = "0x180886C20")]
    public void SprintAcceleration(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7CA token=0x600B7CA RVA=0x886C20");
    }

    [Token(Token = "0x600B7CB")]
    [Address(RVA = "0x886E30", Offset = "0x885830", VA = "0x180886E30", Slot = "51")]
    public virtual void ProcessSpeedLimits(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7CB token=0x600B7CB RVA=0x886E30");
    }

    [Token(Token = "0x600B7CC")]
    [Address(RVA = "0x886F00", Offset = "0x885900", VA = "0x180886F00", Slot = "52")]
    protected virtual void CheckFlying(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7CC token=0x600B7CC RVA=0x886F00");
    }

    [Token(Token = "0x600B7CD")]
    [Address(RVA = "0x887040", Offset = "0x885A40", VA = "0x180887040", Slot = "53")]
    public virtual void ResetFlying()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7CD token=0x600B7CD RVA=0x887040");
    }

    [Token(Token = "0x600B7CE")]
    [Address(RVA = "0x8870B0", Offset = "0x885AB0", VA = "0x1808870B0")]
    public void StopInertia()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7CE token=0x600B7CE RVA=0x8870B0");
    }

    [Token(Token = "0x600B7D0")]
    [Address(RVA = "0x887600", Offset = "0x886000", VA = "0x180887600")]
    protected void DetectSurfaceNormal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7D0 token=0x600B7D0 RVA=0x887600");
    }

    [Token(Token = "0x600B7D8")]
    [Address(RVA = "0x887CF0", Offset = "0x8866F0", VA = "0x180887CF0", Slot = "57")]
    protected virtual void UpdateGroundCollision(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7D8 token=0x600B7D8 RVA=0x887CF0");
    }

    [Token(Token = "0x600B7D9")]
    [Address(RVA = "0x888A90", Offset = "0x887490", VA = "0x180888A90", Slot = "58")]
    protected virtual bool GroundCollisionRaycast(
        Ray ray,
        float groundDistance,
        float additionSearch,
        float deltaTime,
        out RaycastHit groundHit
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7D9 token=0x600B7D9 RVA=0x888A90");
    }

    [Token(Token = "0x600B7DA")]
    [Address(RVA = "0x888B40", Offset = "0x887540", VA = "0x180888B40")]
    protected bool GroundCollisionSpherecast(Ray ray, float radius, float groundDistance, float additionSearch, out RaycastHit groundHit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7DA token=0x600B7DA RVA=0x888B40");
    }

    [Token(Token = "0x600B7DB")]
    [Address(RVA = "0x889220", Offset = "0x887C20", VA = "0x180889220")]
    private float CheckDistanceToStop(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7DB token=0x600B7DB RVA=0x889220");
    }

    [Token(Token = "0x600B7DC")]
    [Address(RVA = "0x8892C0", Offset = "0x887CC0", VA = "0x1808892C0")]
    private void SmoothTilt(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7DC token=0x600B7DC RVA=0x8892C0");
    }

    [Token(Token = "0x600B7DD")]
    [Address(RVA = "0x889460", Offset = "0x887E60", VA = "0x180889460")]
    private void LegacySmoothTilt(float smoothDiff, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7DD token=0x600B7DD RVA=0x889460");
    }

    [Token(Token = "0x600B7DE")]
    [Address(RVA = "0x889570", Offset = "0x887F70", VA = "0x180889570")]
    private void InertiaSmoothTilt(float smoothDiff, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7DE token=0x600B7DE RVA=0x889570");
    }

    [Token(Token = "0x600B7DF")]
    [Address(RVA = "0x8898A0", Offset = "0x8882A0", VA = "0x1808898A0")]
    private void UpdateSmoothedTilt(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7DF token=0x600B7DF RVA=0x8898A0");
    }

    [Token(Token = "0x600B7E1")]
    [Address(RVA = "0x889990", Offset = "0x888390", VA = "0x180889990")]
    public Vector2 ApplyExternalSense(Vector2 deltaRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7E1 token=0x600B7E1 RVA=0x889990");
    }

    [Token(Token = "0x600B7E2")]
    [Address(RVA = "0x8899D0", Offset = "0x8883D0", VA = "0x1808899D0")]
    public bool IsHoldingBreath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7E2 token=0x600B7E2 RVA=0x8899D0");
    }

    [Token(Token = "0x600B7E3")]
    [Address(RVA = "0x889A10", Offset = "0x888410", VA = "0x180889A10")]
    public void EnableSprint(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7E3 token=0x600B7E3 RVA=0x889A10");
    }

    [Token(Token = "0x600B7E4")]
    [Address(RVA = "0x889C30", Offset = "0x888630", VA = "0x180889C30")]
    public void TryJump()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7E4 token=0x600B7E4 RVA=0x889C30");
    }

    [Token(Token = "0x600B7E5")]
    [Address(RVA = "0x889CC0", Offset = "0x8886C0", VA = "0x180889CC0")]
    public bool TryVaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7E5 token=0x600B7E5 RVA=0x889CC0");
    }

    [Token(Token = "0x600B7E6")]
    [Address(RVA = "0x889E00", Offset = "0x888800", VA = "0x180889E00")]
    public void OnVault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7E6 token=0x600B7E6 RVA=0x889E00");
    }

    [Token(Token = "0x600B7E7")]
    [Address(RVA = "0x889EE0", Offset = "0x8888E0", VA = "0x180889EE0")]
    public void OnClimb()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7E7 token=0x600B7E7 RVA=0x889EE0");
    }

    [Token(Token = "0x600B7E8")]
    [Address(RVA = "0x889FC0", Offset = "0x8889C0", VA = "0x180889FC0", Slot = "59")]
    public virtual void ApplyDamageByVaulting(float height, EVaultingStrategy strategy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7E8 token=0x600B7E8 RVA=0x889FC0");
    }

    [Token(Token = "0x600B7EB")]
    [Address(RVA = "0x88A460", Offset = "0x888E60", VA = "0x18088A460")]
    private void SetVaultingSpeed(Vector2 speedRange, EVaultingStrategy strategy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7EB token=0x600B7EB RVA=0x88A460");
    }

    [Token(Token = "0x600B7EC")]
    [Address(RVA = "0x88A880", Offset = "0x889280", VA = "0x18088A880")]
    public void HoldBreath(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7EC token=0x600B7EC RVA=0x88A880");
    }

    [Token(Token = "0x600B7ED")]
    [Address(RVA = "0x88AA10", Offset = "0x889410", VA = "0x18088AA10")]
    public void OverrideState(BaseMovementState enteredState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7ED token=0x600B7ED RVA=0x88AA10");
    }

    [Token(Token = "0x600B7EE")]
    [Address(RVA = "0x88AA80", Offset = "0x889480", VA = "0x18088AA80")]
    public void ExitOverridenState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7EE token=0x600B7EE RVA=0x88AA80");
    }

    [Token(Token = "0x600B7EF")]
    [Address(RVA = "0x88AAF0", Offset = "0x8894F0", VA = "0x18088AAF0")]
    public void ProcessStateEnter(BaseMovementState enteredState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7EF token=0x600B7EF RVA=0x88AAF0");
    }

    [Token(Token = "0x600B7F0")]
    [Address(RVA = "0x88ADF0", Offset = "0x8897F0", VA = "0x18088ADF0")]
    public void EnterMountedState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7F0 token=0x600B7F0 RVA=0x88ADF0");
    }

    [Token(Token = "0x600B7F1")]
    [Address(RVA = "0x88B170", Offset = "0x889B70", VA = "0x18088B170")]
    public void StartExitingMountedState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7F1 token=0x600B7F1 RVA=0x88B170");
    }

    [Token(Token = "0x600B7F2")]
    [Address(RVA = "0x88B4C0", Offset = "0x889EC0", VA = "0x18088B4C0")]
    public void ExitMountedState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7F2 token=0x600B7F2 RVA=0x88B4C0");
    }

    [Token(Token = "0x600B7F3")]
    [Address(RVA = "0x88B6F0", Offset = "0x88A0F0", VA = "0x18088B6F0")]
    public void ToggleFirearmAimByBodyAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7F3 token=0x600B7F3 RVA=0x88B6F0");
    }

    [Token(Token = "0x600B7F4")]
    [Address(RVA = "0x88B7C0", Offset = "0x88A1C0", VA = "0x18088B7C0")]
    private static bool IsSameStates(BaseMovementState enteredState, BaseMovementState previousState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7F4 token=0x600B7F4 RVA=0x88B7C0");
    }

    [Token(Token = "0x600B7F5")]
    [Address(RVA = "0x88B830", Offset = "0x88A230", VA = "0x18088B830")]
    public void SetPickupInHands(bool isPickup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7F5 token=0x600B7F5 RVA=0x88B830");
    }

    [Token(Token = "0x600B7F6")]
    [Address(RVA = "0x88B8A0", Offset = "0x88A2A0", VA = "0x18088B8A0")]
    public void SetSidebackSpeed(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7F6 token=0x600B7F6 RVA=0x88B8A0");
    }

    [Token(Token = "0x600B7F7")]
    [Address(RVA = "0x88B8D0", Offset = "0x88A2D0", VA = "0x18088B8D0")]
    public void SetSidestep(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7F7 token=0x600B7F7 RVA=0x88B8D0");
    }

    [Token(Token = "0x600B7F8")]
    [Address(RVA = "0x88BA40", Offset = "0x88A440", VA = "0x18088BA40")]
    public void SetBlindFireFloat(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7F8 token=0x600B7F8 RVA=0x88BA40");
    }

    [Token(Token = "0x600B7F9")]
    [Address(RVA = "0x88BAE0", Offset = "0x88A4E0", VA = "0x18088BAE0")]
    public float GetSidestep()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7F9 token=0x600B7F9 RVA=0x88BAE0");
    }

    [Token(Token = "0x600B7FA")]
    [Address(RVA = "0x88BBA0", Offset = "0x88A5A0", VA = "0x18088BBA0")]
    public void InteractWith(WorldInteractiveObject interactiveObject, InteractionResult interactionResult, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7FA token=0x600B7FA RVA=0x88BBA0");
    }

    [Token(Token = "0x600B7FB")]
    [Address(RVA = "0x88BBE0", Offset = "0x88A5E0", VA = "0x18088BBE0")]
    public void ExecuteInteraction(WorldInteractiveObject interactiveObject, InteractionResult interactionResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7FB token=0x600B7FB RVA=0x88BBE0");
    }

    [Token(Token = "0x600B7FC")]
    [Address(RVA = "0x88BC10", Offset = "0x88A610", VA = "0x18088BC10")]
    protected void StartInteraction(WorldInteractiveObject interactive, InteractionResult interactionResult, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7FC token=0x600B7FC RVA=0x88BC10");
    }

    [Token(Token = "0x600B7FD")]
    [Address(RVA = "0x88C1B0", Offset = "0x88ABB0", VA = "0x18088C1B0")]
    private void StartDoorBreak(WorldInteractiveObject interactive, InteractionResult interactionResult, Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7FD token=0x600B7FD RVA=0x88C1B0");
    }

    [Token(Token = "0x600B7FE")]
    [Address(RVA = "0x88C580", Offset = "0x88AF80", VA = "0x18088C580")]
    public void ReleaseDoorIfInteractingWithOne()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7FE token=0x600B7FE RVA=0x88C580");
    }

    [Token(Token = "0x600B7FF")]
    [Address(RVA = "0x88C6A0", Offset = "0x88B0A0", VA = "0x18088C6A0", Slot = "10")]
    public Vector3 VelocityProjectionOnRealForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B7FF token=0x600B7FF RVA=0x88C6A0");
    }

    [Token(Token = "0x600B800")]
    [Address(RVA = "0x88C840", Offset = "0x88B240", VA = "0x18088C840")]
    public void StopAnyInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B800 token=0x600B800 RVA=0x88C840");
    }

    [Token(Token = "0x600B801")]
    [Address(RVA = "0x88CA80", Offset = "0x88B480", VA = "0x18088CA80")]
    public float GetHandProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B801 token=0x600B801 RVA=0x88CA80");
    }

    [Token(Token = "0x600B802")]
    [Address(RVA = "0x88CC90", Offset = "0x88B690", VA = "0x18088CC90")]
    public void SetInteractInHands(EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B802 token=0x600B802 RVA=0x88CC90");
    }

    [Token(Token = "0x600B803")]
    [Address(RVA = "0x88CF80", Offset = "0x88B980", VA = "0x18088CF80")]
    public void SetIKInteraction(GripPose grip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B803 token=0x600B803 RVA=0x88CF80");
    }

    [Token(Token = "0x600B804")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void EndIkInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B804 token=0x600B804 RVA=0x6C2000");
    }

    [Token(Token = "0x600B805")]
    [Address(RVA = "0x88D130", Offset = "0x88BB30", VA = "0x18088D130")]
    public void RestoreDefaultAlignment(float normalTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B805 token=0x600B805 RVA=0x88D130");
    }

    [Token(Token = "0x600B806")]
    [Address(RVA = "0x88D540", Offset = "0x88BF40", VA = "0x18088D540")]
    public void AlignToSurface(float deltaTime, [Optional] Vector3? axis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B806 token=0x600B806 RVA=0x88D540");
    }

    [Token(Token = "0x600B807")]
    [Address(RVA = "0x88DED0", Offset = "0x88C8D0", VA = "0x18088DED0")]
    public void TwoPointAlignment(Vector3 anchorPoint1, Vector3 anchorPoint2, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B807 token=0x600B807 RVA=0x88DED0");
    }

    [Token(Token = "0x600B808")]
    [Address(RVA = "0x88E100", Offset = "0x88CB00", VA = "0x18088E100")]
    public void OnePointAlignment(Vector3 normal, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B808 token=0x600B808 RVA=0x88E100");
    }

    [Token(Token = "0x600B80B")]
    [Address(RVA = "0x88EAD0", Offset = "0x88D4D0", VA = "0x18088EAD0")]
    private bool CanProneCheck(Vector3 test)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B80B token=0x600B80B RVA=0x88EAD0");
    }

    [Token(Token = "0x600B80E")]
    [Address(RVA = "0x88ED00", Offset = "0x88D700", VA = "0x18088ED00", Slot = "62")]
    public virtual bool CanStandAt(float h)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B80E token=0x600B80E RVA=0x88ED00");
    }

    [Token(Token = "0x600B812")]
    [Address(RVA = "0x88F340", Offset = "0x88DD40", VA = "0x18088F340")]
    public void SpawnKeyInHands(Item item, string parentBone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B812 token=0x600B812 RVA=0x88F340");
    }

    [Token(Token = "0x600B813")]
    [Address(RVA = "0x88F360", Offset = "0x88DD60", VA = "0x18088F360")]
    public void RemoveKeyFromHand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B813 token=0x600B813 RVA=0x88F360");
    }

    [Token(Token = "0x600B814")]
    [Address(RVA = "0x88F4E0", Offset = "0x88DEE0", VA = "0x18088F4E0")]
    public bool IsHandsProcessing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B814 token=0x600B814 RVA=0x88F4E0");
    }

    [Token(Token = "0x600B815")]
    [Address(RVA = "0x88F530", Offset = "0x88DF30", VA = "0x18088F530")]
    public void LockedDoorOpened(bool breached)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B815 token=0x600B815 RVA=0x88F530");
    }

    [Token(Token = "0x600B817")]
    [Address(RVA = "0x88F5B0", Offset = "0x88DFB0", VA = "0x18088F5B0")]
    protected BaseMovementState GetNewStateFabric(EPlayerState name, int stateNameHash, bool createUnique)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B817 token=0x600B817 RVA=0x88F5B0");
    }

    [Token(Token = "0x600B818")]
    [Address(RVA = "0x88F6C0", Offset = "0x88E0C0", VA = "0x18088F6C0")]
    protected BaseMovementState GetNewAIStateFabric(EPlayerState name, int stateNameHash, bool createUnique)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B818 token=0x600B818 RVA=0x88F6C0");
    }

    [Token(Token = "0x600B819")]
    [Address(RVA = "0x88F7B0", Offset = "0x88E1B0", VA = "0x18088F7B0")]
    private void CreateStatesHashTable(IPlayerStateContainerBehaviour[] states)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B819 token=0x600B819 RVA=0x88F7B0");
    }

    [Token(Token = "0x600B81A")]
    [Address(RVA = "0x88FFB0", Offset = "0x88E9B0", VA = "0x18088FFB0")]
    public int GetStateHashTableIndex(int hash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B81A token=0x600B81A RVA=0x88FFB0");
    }

    [Token(Token = "0x600B81B")]
    [Address(RVA = "0x890070", Offset = "0x88EA70", VA = "0x180890070")]
    public int GetStateHash(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B81B token=0x600B81B RVA=0x890070");
    }

    [Token(Token = "0x600B81C")]
    [Address(RVA = "0x8900F0", Offset = "0x88EAF0", VA = "0x1808900F0")]
    public EPlayerState GetStateNameByHash(int hash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B81C token=0x600B81C RVA=0x8900F0");
    }

    [Token(Token = "0x600B81D")]
    [Address(RVA = "0x890150", Offset = "0x88EB50", VA = "0x180890150")]
    public static EPlayerState GetStateNameByIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B81D token=0x600B81D RVA=0x890150");
    }

    [Token(Token = "0x600B81F")]
    [Address(RVA = "0x890270", Offset = "0x88EC70", VA = "0x180890270", Slot = "63")]
    protected virtual BaseMovementState GetNewState(EPlayerState name, bool isAI = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B81F token=0x600B81F RVA=0x890270");
    }

    [Token(Token = "0x600B820")]
    [Address(RVA = "0x890B40", Offset = "0x88F540", VA = "0x180890B40")]
    public void FovCompensationOn(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B820 token=0x600B820 RVA=0x890B40");
    }

    [Token(Token = "0x600B821")]
    [Address(RVA = "0x890BB0", Offset = "0x88F5B0", VA = "0x180890BB0", Slot = "64")]
    public virtual void ProjectMotionToSurface(ref Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B821 token=0x600B821 RVA=0x890BB0");
    }

    [Token(Token = "0x600B823")]
    [Address(RVA = "0x890DE0", Offset = "0x88F7E0", VA = "0x180890DE0", Slot = "65")]
    public virtual void ApplyGravity(ref Vector3 motion, float deltaTime, bool stickToGround)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B823 token=0x600B823 RVA=0x890DE0");
    }

    [Token(Token = "0x600B825")]
    [Address(RVA = "0x891170", Offset = "0x88FB70", VA = "0x180891170", Slot = "66")]
    public virtual void LimitMotionXZ(ref Vector3 motion, float deltaTime, float threshold = 0.0001f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B825 token=0x600B825 RVA=0x891170");
    }

    [Token(Token = "0x600B826")]
    [Address(RVA = "0x891420", Offset = "0x88FE20", VA = "0x180891420")]
    public Vector3 RotationOverlapPrediction(Vector3 motion, Quaternion rotation, Transform rotationPivot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B826 token=0x600B826 RVA=0x891420");
    }

    [Token(Token = "0x600B827")]
    [Address(RVA = "0x891E20", Offset = "0x890820", VA = "0x180891E20")]
    public bool IsAbleToRotateProne(Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B827 token=0x600B827 RVA=0x891E20");
    }

    [Token(Token = "0x600B828")]
    [Address(RVA = "0x892180", Offset = "0x890B80", VA = "0x180892180", Slot = "67")]
    public virtual bool IsAbleToRotateProne(
        Vector3 motion,
        float deltaYaw,
        Quaternion predictionRotation,
        Transform pivot,
        out ECantRotate cause
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B828 token=0x600B828 RVA=0x892180");
    }

    [Token(Token = "0x600B829")]
    [Address(RVA = "0x892640", Offset = "0x891040", VA = "0x180892640", Slot = "68")]
    public virtual void LimitProneMotion(ref Vector3 motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B829 token=0x600B829 RVA=0x892640");
    }

    [Token(Token = "0x600B82A")]
    [Address(RVA = "0x892A80", Offset = "0x891480", VA = "0x180892A80")]
    public void SetPatrol(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B82A token=0x600B82A RVA=0x892A80");
    }

    [Token(Token = "0x600B82B")]
    [Address(RVA = "0x892AD0", Offset = "0x8914D0", VA = "0x180892AD0")]
    public void RestorePreviousPatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B82B token=0x600B82B RVA=0x892AD0");
    }

    [Token(Token = "0x600B82E")]
    [Address(RVA = "0x892B80", Offset = "0x891580", VA = "0x180892B80")]
    public void ResetSpeedAfterSprint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B82E token=0x600B82E RVA=0x892B80");
    }

    [Token(Token = "0x600B832")]
    [Address(RVA = "0x892DC0", Offset = "0x8917C0", VA = "0x180892DC0")]
    public void RaiseChangeSpeedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B832 token=0x600B832 RVA=0x892DC0");
    }

    [Token(Token = "0x600B833")]
    [Address(RVA = "0x892EA0", Offset = "0x8918A0", VA = "0x180892EA0")]
    public void IgnoreInteractionCollision(Collider c2, bool ignore)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B833 token=0x600B833 RVA=0x892EA0");
    }

    [Token(Token = "0x600B834")]
    [Address(RVA = "0x893430", Offset = "0x891E30", VA = "0x180893430")]
    [IteratorStateMachine(typeof(_003CUnignoreCollision_003Ed__635))]
    public IEnumerator UnignoreCollision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B834 token=0x600B834 RVA=0x893430");
    }

    [Token(Token = "0x600B835")]
    [Address(RVA = "0x8934D0", Offset = "0x891ED0", VA = "0x1808934D0", Slot = "69")]
    public virtual void OnControllerColliderHit(ControllerColliderHit hit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B835 token=0x600B835 RVA=0x8934D0");
    }

    [Token(Token = "0x600B836")]
    [Address(RVA = "0x893870", Offset = "0x892270", VA = "0x180893870")]
    protected string ControllerColliderHits()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B836 token=0x600B836 RVA=0x893870");
    }

    [Token(Token = "0x600B837")]
    [Address(RVA = "0x893A70", Offset = "0x892470", VA = "0x180893A70")]
    public void SetBlindFire(int b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B837 token=0x600B837 RVA=0x893A70");
    }

    [Token(Token = "0x600B838")]
    [Address(RVA = "0x893D20", Offset = "0x892720", VA = "0x180893D20")]
    public void ChangeSpeedLimit(float speedDelta, Player.ESpeedLimit cause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B838 token=0x600B838 RVA=0x893D20");
    }

    [Token(Token = "0x600B839")]
    [Address(RVA = "0x893E60", Offset = "0x892860", VA = "0x180893E60")]
    public void ChangeSpeedLimit(float speedDelta, Player.ESpeedLimit cause, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B839 token=0x600B839 RVA=0x893E60");
    }

    [Token(Token = "0x600B83A")]
    [Address(RVA = "0x894060", Offset = "0x892A60", VA = "0x180894060")]
    public void RotateFail(ECantRotate cantRotate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B83A token=0x600B83A RVA=0x894060");
    }

    [Token(Token = "0x600B83B")]
    [Address(RVA = "0x894080", Offset = "0x892A80", VA = "0x180894080", Slot = "70")]
    public virtual void PlayerAnimatorEnableInert(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B83B token=0x600B83B RVA=0x894080");
    }

    [Token(Token = "0x600B83C")]
    [Address(RVA = "0x8940B0", Offset = "0x892AB0", VA = "0x1808940B0", Slot = "71")]
    public virtual void PlayerAnimatorEnableSprint(bool enabled, bool dontChangeLeftStanceValue = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B83C token=0x600B83C RVA=0x8940B0");
    }

    [Token(Token = "0x600B83D")]
    [Address(RVA = "0x8940E0", Offset = "0x892AE0", VA = "0x1808940E0", Slot = "72")]
    public virtual void PlayerAnimatorSetSprintToIdleSpeed(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B83D token=0x600B83D RVA=0x8940E0");
    }

    [Token(Token = "0x600B83E")]
    [Address(RVA = "0x894170", Offset = "0x892B70", VA = "0x180894170", Slot = "73")]
    public virtual void PlayerAnimatorEnableKick(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B83E token=0x600B83E RVA=0x894170");
    }

    [Token(Token = "0x600B83F")]
    [Address(RVA = "0x8941A0", Offset = "0x892BA0", VA = "0x1808941A0", Slot = "74")]
    public virtual void PlayerAnimatorEnableLanding(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B83F token=0x600B83F RVA=0x8941A0");
    }

    [Token(Token = "0x600B840")]
    [Address(RVA = "0x8941D0", Offset = "0x892BD0", VA = "0x1808941D0", Slot = "75")]
    public virtual void PlayerAnimatorEnableJump(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B840 token=0x600B840 RVA=0x8941D0");
    }

    [Token(Token = "0x600B841")]
    [Address(RVA = "0x894200", Offset = "0x892C00", VA = "0x180894200", Slot = "76")]
    public virtual void PlayerAnimatorEnableLoot(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B841 token=0x600B841 RVA=0x894200");
    }

    [Token(Token = "0x600B842")]
    [Address(RVA = "0x8942D0", Offset = "0x892CD0", VA = "0x1808942D0", Slot = "77")]
    public virtual void PlayerAnimatorSetAimAngle(float movementContextPitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B842 token=0x600B842 RVA=0x8942D0");
    }

    [Token(Token = "0x600B843")]
    [Address(RVA = "0x894300", Offset = "0x892D00", VA = "0x180894300", Slot = "78")]
    public virtual void PlayerAnimatorSetDeltaRotation(float movementContextPitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B843 token=0x600B843 RVA=0x894300");
    }

    [Token(Token = "0x600B844")]
    [Address(RVA = "0x894330", Offset = "0x892D30", VA = "0x180894330", Slot = "79")]
    public virtual void PlayerAnimatorEnableFallingDown(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B844 token=0x600B844 RVA=0x894330");
    }

    [Token(Token = "0x600B845")]
    [Address(RVA = "0x894400", Offset = "0x892E00", VA = "0x180894400", Slot = "80")]
    public virtual void PlayerAnimatorEnableProneReload(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B845 token=0x600B845 RVA=0x894400");
    }

    [Token(Token = "0x600B846")]
    [Address(RVA = "0x894430", Offset = "0x892E30", VA = "0x180894430", Slot = "81")]
    public virtual void PlayerAnimatorSetDiscreteDirection(EMovementDirection discreteDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B846 token=0x600B846 RVA=0x894430");
    }

    [Token(Token = "0x600B847")]
    [Address(RVA = "0x894460", Offset = "0x892E60", VA = "0x180894460", Slot = "82")]
    public virtual void PlayerAnimatorEnableProne(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B847 token=0x600B847 RVA=0x894460");
    }

    [Token(Token = "0x600B848")]
    [Address(RVA = "0x894490", Offset = "0x892E90", VA = "0x180894490", Slot = "83")]
    public virtual void PlayerAnimatorSetCharacterMovementSpeed(float smoothedCharacterMovementSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B848 token=0x600B848 RVA=0x894490");
    }

    [Token(Token = "0x600B849")]
    [Address(RVA = "0x8944C0", Offset = "0x892EC0", VA = "0x1808944C0", Slot = "84")]
    public virtual void PlayerAnimatorSetPoseLevel(float smoothedPoseLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B849 token=0x600B849 RVA=0x8944C0");
    }

    [Token(Token = "0x600B84A")]
    [Address(RVA = "0x894500", Offset = "0x892F00", VA = "0x180894500", Slot = "85")]
    public virtual void PlayerAnimatorSetTilt(float smoothedTilt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B84A token=0x600B84A RVA=0x894500");
    }

    [Token(Token = "0x600B84B")]
    [Address(RVA = "0x894530", Offset = "0x892F30", VA = "0x180894530", Slot = "86")]
    public virtual void PlayerAnimatorSetBlindFire(float blindFire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B84B token=0x600B84B RVA=0x894530");
    }

    [Token(Token = "0x600B84C")]
    [Address(RVA = "0x894560", Offset = "0x892F60", VA = "0x180894560", Slot = "87")]
    public virtual void PlayerAnimatorSetMovementDirection(Vector2 movementDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B84C token=0x600B84C RVA=0x894560");
    }

    [Token(Token = "0x600B84D")]
    [Address(RVA = "0x894590", Offset = "0x892F90", VA = "0x180894590", Slot = "88")]
    public virtual void PlayerAnimatorSetStep(int step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B84D token=0x600B84D RVA=0x894590");
    }

    [Token(Token = "0x600B84E")]
    [Address(RVA = "0x8945C0", Offset = "0x892FC0", VA = "0x1808945C0", Slot = "89")]
    public virtual void PlayerAnimatorSetFallingDownFloat(float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B84E token=0x600B84E RVA=0x8945C0");
    }

    [Token(Token = "0x600B84F")]
    [Address(RVA = "0x894710", Offset = "0x893110", VA = "0x180894710", Slot = "90")]
    public virtual void PlayerAnimatorSetInteraction(bool isInteracting, bool approached = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B84F token=0x600B84F RVA=0x894710");
    }

    [Token(Token = "0x600B850")]
    [Address(RVA = "0x894740", Offset = "0x893140", VA = "0x180894740", Slot = "91")]
    public virtual void PlayerAnimatorSetKickSucceed(bool nextBreachResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B850 token=0x600B850 RVA=0x894740");
    }

    [Token(Token = "0x600B851")]
    [Address(RVA = "0x894770", Offset = "0x893170", VA = "0x180894770", Slot = "92")]
    public virtual void PlayerAnimatorSetDoorBreak(bool isInteracting, bool approached = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B851 token=0x600B851 RVA=0x894770");
    }

    [Token(Token = "0x600B852")]
    [Address(RVA = "0x8947A0", Offset = "0x8931A0", VA = "0x1808947A0", Slot = "93")]
    public virtual void PlayerAnimatorSetDeflected(bool deflected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B852 token=0x600B852 RVA=0x8947A0");
    }

    [Token(Token = "0x600B853")]
    [Address(RVA = "0x894890", Offset = "0x893290", VA = "0x180894890", Slot = "94")]
    public virtual void PlayerAnimatorSetSwingSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B853 token=0x600B853 RVA=0x894890");
    }

    [Token(Token = "0x600B854")]
    [Address(RVA = "0x894970", Offset = "0x893370", VA = "0x180894970")]
    public void PlayerAnimatorSetWeaponId(PlayerAnimator.EWeaponAnimationType index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B854 token=0x600B854 RVA=0x894970");
    }

    [Token(Token = "0x600B855")]
    [Address(RVA = "0x894B50", Offset = "0x893550", VA = "0x180894B50")]
    [IteratorStateMachine(typeof(_003CPlayerAnimatorSetWeaponIdSmooth_003Ed__668))]
    private IEnumerator PlayerAnimatorSetWeaponIdSmooth(PlayerAnimator.EWeaponAnimationType index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B855 token=0x600B855 RVA=0x894B50");
    }

    [Token(Token = "0x600B856")]
    [Address(RVA = "0x894C00", Offset = "0x893600", VA = "0x180894C00")]
    public void PlayerAnimatorSetApproached(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B856 token=0x600B856 RVA=0x894C00");
    }

    [Token(Token = "0x600B857")]
    [Address(RVA = "0x894C30", Offset = "0x893630", VA = "0x180894C30")]
    public void PlayerAnimatorSetStationary(bool b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B857 token=0x600B857 RVA=0x894C30");
    }

    [Token(Token = "0x600B858")]
    [Address(RVA = "0x894C60", Offset = "0x893660", VA = "0x180894C60")]
    public void PlayerAnimatorSetStationaryAnimation(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B858 token=0x600B858 RVA=0x894C60");
    }

    [Token(Token = "0x600B859")]
    [Address(RVA = "0x894C90", Offset = "0x893690", VA = "0x180894C90", Slot = "12")]
    public void PlayerAnimatorSetObstacleHeight(float height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B859 token=0x600B859 RVA=0x894C90");
    }

    [Token(Token = "0x600B85A")]
    [Address(RVA = "0x894CC0", Offset = "0x8936C0", VA = "0x180894CC0", Slot = "11")]
    public void PlayerAnimatorSetObstacleLength(float length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B85A token=0x600B85A RVA=0x894CC0");
    }

    [Token(Token = "0x600B85B")]
    [Address(RVA = "0x894CF0", Offset = "0x8936F0", VA = "0x180894CF0", Slot = "17")]
    public void PlayerAnimatorSetDoVault(bool doVault)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B85B token=0x600B85B RVA=0x894CF0");
    }

    [Token(Token = "0x600B85C")]
    [Address(RVA = "0x894D20", Offset = "0x893720", VA = "0x180894D20", Slot = "18")]
    public void PlayerAnimatorSetDoClimb(bool doClimb)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B85C token=0x600B85C RVA=0x894D20");
    }

    [Token(Token = "0x600B85D")]
    [Address(RVA = "0x894D50", Offset = "0x893750", VA = "0x180894D50", Slot = "20")]
    public void PlayerAnimatorSetAbsoluteForwardVelocity(float velocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B85D token=0x600B85D RVA=0x894D50");
    }

    [Token(Token = "0x600B85E")]
    [Address(RVA = "0x894D80", Offset = "0x893780", VA = "0x180894D80", Slot = "19")]
    public void PlayerAnimatorSetBehindObstacleRatio(float height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B85E token=0x600B85E RVA=0x894D80");
    }

    [Token(Token = "0x600B85F")]
    [Address(RVA = "0x894DB0", Offset = "0x8937B0", VA = "0x180894DB0", Slot = "13")]
    public float PlayerAnimatorGetObstacleLength()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B85F token=0x600B85F RVA=0x894DB0");
    }

    [Token(Token = "0x600B860")]
    [Address(RVA = "0x894DE0", Offset = "0x8937E0", VA = "0x180894DE0", Slot = "14")]
    public float PlayerAnimatorGetObstacleHeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B860 token=0x600B860 RVA=0x894DE0");
    }

    [Token(Token = "0x600B861")]
    [Address(RVA = "0x894E10", Offset = "0x893810", VA = "0x180894E10", Slot = "15")]
    public void PlayerAnimatorSetIsVaulting(bool isVaulting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B861 token=0x600B861 RVA=0x894E10");
    }

    [Token(Token = "0x600B862")]
    [Address(RVA = "0x894E40", Offset = "0x893840", VA = "0x180894E40")]
    public void PlayerAnimatorSetTutorialIntro()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B862 token=0x600B862 RVA=0x894E40");
    }

    [Token(Token = "0x600B863")]
    [Address(RVA = "0x894F40", Offset = "0x893940", VA = "0x180894F40", Slot = "16")]
    public bool PlayerAnimatorGetIsVaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B863 token=0x600B863 RVA=0x894F40");
    }

    [Token(Token = "0x600B864")]
    [Address(RVA = "0x895000", Offset = "0x893A00", VA = "0x180895000", Slot = "22")]
    public bool PlayerAnimatorIsJumpSetted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B864 token=0x600B864 RVA=0x895000");
    }

    [Token(Token = "0x600B865")]
    [Address(RVA = "0x8950C0", Offset = "0x893AC0", VA = "0x1808950C0", Slot = "23")]
    public void UpdateVaultingSpeedLimit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B865 token=0x600B865 RVA=0x8950C0");
    }

    [Token(Token = "0x600B866")]
    [Address(RVA = "0x895160", Offset = "0x893B60", VA = "0x180895160", Slot = "21")]
    public bool IsAnimatorInTransitionState(int layer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B866 token=0x600B866 RVA=0x895160");
    }

    [Token(Token = "0x600B867")]
    [Address(RVA = "0x8951F0", Offset = "0x893BF0", VA = "0x1808951F0")]
    public void PlayerAnimatorPointOfView(EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B867 token=0x600B867 RVA=0x8951F0");
    }

    [Token(Token = "0x600B88E")]
    [Address(RVA = "0x895B10", Offset = "0x894510", VA = "0x180895B10")]
    public void ToggleBlockInputPlayerRotation(bool block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B88E token=0x600B88E RVA=0x895B10");
    }

    [Token(Token = "0x600B88F")]
    [Address(RVA = "0x895C60", Offset = "0x894660", VA = "0x180895C60")]
    public void ResetInventory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B88F token=0x600B88F RVA=0x895C60");
    }

    [Token(Token = "0x600B890")]
    [Address(RVA = "0x895CA0", Offset = "0x8946A0", VA = "0x180895CA0")]
    public void CancelInventoryAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B890 token=0x600B890 RVA=0x895CA0");
    }

    [Token(Token = "0x600B891")]
    [Address(RVA = "0x895DD0", Offset = "0x8947D0", VA = "0x180895DD0")]
    public Vector3 GetProjectionOnRealForwardSurface(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B891 token=0x600B891 RVA=0x895DD0");
    }

    [Token(Token = "0x600B892")]
    [Address(RVA = "0x895EE0", Offset = "0x8948E0", VA = "0x180895EE0", Slot = "97")]
    public virtual void SetStationaryWeapon(Action<Player.AbstractHandsController, Player.AbstractHandsController> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B892 token=0x600B892 RVA=0x895EE0");
    }

    [Token(Token = "0x600B893")]
    [Address(RVA = "0x896320", Offset = "0x894D20", VA = "0x180896320", Slot = "98")]
    public virtual void DropStationary(StationaryWeaponPacket.EStationaryCommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B893 token=0x600B893 RVA=0x896320");
    }

    [Token(Token = "0x600B898")]
    [Address(RVA = "0x896450", Offset = "0x894E50", VA = "0x180896450")]
    public void UpdateStateValues(ref float stateSensitivity, ref float stateClamp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B898 token=0x600B898 RVA=0x896450");
    }

    [Token(Token = "0x600B899")]
    [Address(RVA = "0x8964F0", Offset = "0x894EF0", VA = "0x1808964F0")]
    public void AssignAnimatorPose(AnimatorPose animatorPose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B899 token=0x600B899 RVA=0x8964F0");
    }

    [Token(Token = "0x600B89A")]
    [Address(RVA = "0x896620", Offset = "0x895020", VA = "0x180896620")]
    public void SetPOMCollider(PlayerOverlapManager.EExtrusionCollider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B89A token=0x600B89A RVA=0x896620");
    }

    [Token(Token = "0x600B89B")]
    [Address(RVA = "0x896680", Offset = "0x895080", VA = "0x180896680")]
    public void CreateSpeedLimiter(SpeedLimiter.Config config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B89B token=0x600B89B RVA=0x896680");
    }

    [Token(Token = "0x600B89C")]
    [Address(RVA = "0x896890", Offset = "0x895290", VA = "0x180896890", Slot = "99")]
    protected virtual SpeedLimiter SpeedLimiterBuilder(SpeedLimiter.Config config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B89C token=0x600B89C RVA=0x896890");
    }

    [Token(Token = "0x600B89D")]
    [Address(RVA = "0x896940", Offset = "0x895340", VA = "0x180896940")]
    protected void UpdateCharacterControllerSpeedLimit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B89D token=0x600B89D RVA=0x896940");
    }

    [Token(Token = "0x600B89E")]
    [Address(RVA = "0x896AD0", Offset = "0x8954D0", VA = "0x180896AD0")]
    private void SyncCharacterControllerSpeedLimit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B89E token=0x600B89E RVA=0x896AD0");
    }

    [Token(Token = "0x600B89F")]
    [Address(RVA = "0x896BD0", Offset = "0x8955D0", VA = "0x180896BD0")]
    private void OnSpeedLimiterSpeedChanged(float maxSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B89F token=0x600B89F RVA=0x896BD0");
    }

    [Token(Token = "0x600B8A0")]
    [Address(RVA = "0x896BE0", Offset = "0x8955E0", VA = "0x180896BE0")]
    private void OnStrengthSkillLevelChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8A0 token=0x600B8A0 RVA=0x896BE0");
    }

    [Token(Token = "0x600B8A1")]
    [Address(RVA = "0x896C00", Offset = "0x895600", VA = "0x180896C00")]
    public void ResetCanUsePropState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8A1 token=0x600B8A1 RVA=0x896C00");
    }

    [Token(Token = "0x600B8A2")]
    [Address(RVA = "0x896C70", Offset = "0x895670", VA = "0x180896C70")]
    public void SetUpDiscreteDirection(EMovementDirection direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8A2 token=0x600B8A2 RVA=0x896C70");
    }

    [Token(Token = "0x600B8A3")]
    [Address(RVA = "0x896C90", Offset = "0x895690", VA = "0x180896C90")]
    public void UpdateSprintInertia()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8A3 token=0x600B8A3 RVA=0x896C90");
    }

    [Token(Token = "0x600B8A4")]
    [Address(RVA = "0x896D70", Offset = "0x895770", VA = "0x180896D70")]
    public void SubscribeToSprintResetAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8A4 token=0x600B8A4 RVA=0x896D70");
    }

    [Token(Token = "0x600B8A5")]
    [Address(RVA = "0x896F10", Offset = "0x895910", VA = "0x180896F10")]
    public void SprintExitDelegate(EPlayerState previousState, EPlayerState nextState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8A5 token=0x600B8A5 RVA=0x896F10");
    }

    [Token(Token = "0x600B8A8")]
    [Address(RVA = "0x896FB0", Offset = "0x8959B0", VA = "0x180896FB0")]
    private void SetAnimatorLeftStance(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8A8 token=0x600B8A8 RVA=0x896FB0");
    }

    [Token(Token = "0x600B8A9")]
    [Address(RVA = "0x897040", Offset = "0x895A40", VA = "0x180897040")]
    private void SetAnimatorLeftStanceInOneFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8A9 token=0x600B8A9 RVA=0x897040");
    }

    [Token(Token = "0x600B8AE")]
    [Address(RVA = "0x897150", Offset = "0x895B50", VA = "0x180897150")]
    public void SetStationaryStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8AE token=0x600B8AE RVA=0x897150");
    }

    [Token(Token = "0x600B8AF")]
    [Address(RVA = "0x8971C0", Offset = "0x895BC0", VA = "0x1808971C0")]
    public void SetMountingStratеgy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8AF token=0x600B8AF RVA=0x8971C0");
    }

    [Token(Token = "0x600B8B0")]
    [Address(RVA = "0x897200", Offset = "0x895C00", VA = "0x180897200", Slot = "100")]
    public virtual void SetTurnDeltaAngle(float deltaAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8B0 token=0x600B8B0 RVA=0x897200");
    }

    [Token(Token = "0x600B8B1")]
    [Address(RVA = "0x897230", Offset = "0x895C30", VA = "0x180897230")]
    public MovementContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8B1 token=0x600B8B1 RVA=0x897230");
    }

    [Token(Token = "0x600B8B2")]
    [Address(RVA = "0x897F50", Offset = "0x896950", VA = "0x180897F50")]
    static MovementContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8B2 token=0x600B8B2 RVA=0x897F50");
    }

    [Token(Token = "0x600B8B3")]
    [Address(RVA = "0x8984D0", Offset = "0x896ED0", VA = "0x1808984D0")]
    [CompilerGenerated]
    private void _003Cset_IsInPronePose_003Eb__137_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8B3 token=0x600B8B3 RVA=0x8984D0");
    }

    [Token(Token = "0x600B8B4")]
    [Address(RVA = "0x898580", Offset = "0x896F80", VA = "0x180898580")]
    [CompilerGenerated]
    private void _003CRefreshObstacleRestrictions_003Eg__RefreshCondition_007C231_0(
        EPhysicalCondition flag,
        ref _003C_003Ec__DisplayClass231_0 P_1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8B4 token=0x600B8B4 RVA=0x898580");
    }

    [Token(Token = "0x600B8B5")]
    [Address(RVA = "0x87D640", Offset = "0x87C040", VA = "0x18087D640")]
    [CompilerGenerated]
    private float _003CInitObstacleCollisionComponent_003Eb__257_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8B5 token=0x600B8B5 RVA=0x87D640");
    }

    [Token(Token = "0x600B8B6")]
    [Address(RVA = "0x881460", Offset = "0x87FE60", VA = "0x180881460")]
    [CompilerGenerated]
    private Vector2 _003CInitObstacleCollisionComponent_003Eb__257_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8B6 token=0x600B8B6 RVA=0x881460");
    }

    [Token(Token = "0x600B8B7")]
    [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0")]
    [CompilerGenerated]
    private float _003CInitObstacleCollisionComponent_003Eb__257_2()
    {
        // Reimplemented token=0x0600B8B7 nativeRVA=0x8813E0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._handsToBodyAngle;
    }

    [Token(Token = "0x600B8B8")]
    [Address(RVA = "0x8985A0", Offset = "0x896FA0", VA = "0x1808985A0")]
    [CompilerGenerated]
    private void _003CSetPoseLevel_003Eb__347_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8B8 token=0x600B8B8 RVA=0x8985A0");
    }

    [Token(Token = "0x600B8B9")]
    [Address(RVA = "0x898650", Offset = "0x897050", VA = "0x180898650")]
    [CompilerGenerated]
    private void _003CSubscribeToSprintResetAction_003Eb__799_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8B9 token=0x600B8B9 RVA=0x898650");
    }
}
