// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BezierSplineTools;
using EFT;
using EFT.Vehicle;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200085C")]
public class VehicleBase : MonoBehaviour, IMoveByPath
{
    [Token(Token = "0x200085D")]
    [CompilerGenerated]
    private sealed class _003CSnapToSurfaceChangeState_003Ed__110 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400309E")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400309F")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40030A0")]
        [FieldOffset(Offset = "0x20")]
        public VehicleBase _003C_003E4__this;

        [Token(Token = "0x40030A1")]
        [FieldOffset(Offset = "0x28")]
        public bool state;

        [Token(Token = "0x17000987")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6003B64")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B64 token=0x6003B64 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000988")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6003B66")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B66 token=0x6003B66 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6003B61")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CSnapToSurfaceChangeState_003Ed__110(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B61 token=0x6003B61 RVA=0x6C2010");
        }

        [Token(Token = "0x6003B62")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B62 token=0x6003B62 RVA=0x6C2000");
        }

        [Token(Token = "0x6003B63")]
        [Address(RVA = "0x1CB9DD0", Offset = "0x1CB87D0", VA = "0x181CB9DD0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B63 token=0x6003B63 RVA=0x1CB9DD0");
        }

        [Token(Token = "0x6003B65")]
        [Address(RVA = "0x1CB9EA0", Offset = "0x1CB88A0", VA = "0x181CB9EA0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B65 token=0x6003B65 RVA=0x1CB9EA0");
        }
    }

    [Token(Token = "0x400304D")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private EBtrState BtrState__BackingField;

    [Token(Token = "0x400304E")]
    [FieldOffset(Offset = "0x21")]
    [CompilerGenerated]
    private EVehicleRouteState VehicleRouteState__BackingField;

    [Token(Token = "0x400304F")]
    [FieldOffset(Offset = "0x22")]
    [CompilerGenerated]
    private bool IsPaid__BackingField;

    [Token(Token = "0x4003050")]
    [FieldOffset(Offset = "0x28")]
    public BTRBodySpring bodySpring;

    [Token(Token = "0x4003051")]
    [FieldOffset(Offset = "0x30")]
    public float currentSpeed;

    [Token(Token = "0x4003052")]
    [FieldOffset(Offset = "0x34")]
    public float previousCurrentSpeed;

    [Token(Token = "0x4003053")]
    [FieldOffset(Offset = "0x38")]
    private float speedSumm;

    [Token(Token = "0x4003054")]
    [FieldOffset(Offset = "0x3C")]
    private float speedStackCapacity;

    [Token(Token = "0x4003055")]
    [FieldOffset(Offset = "0x40")]
    private int speedCount;

    [Token(Token = "0x4003056")]
    [FieldOffset(Offset = "0x44")]
    public float realAcceleration;

    [Token(Token = "0x4003057")]
    [FieldOffset(Offset = "0x48")]
    private float accelerationSumm;

    [Token(Token = "0x4003058")]
    [FieldOffset(Offset = "0x4C")]
    private float accelerationSummCapacity;

    [Token(Token = "0x4003059")]
    [FieldOffset(Offset = "0x50")]
    private int accelerationCount;

    [Token(Token = "0x400305A")]
    [FieldOffset(Offset = "0x54")]
    public float timeToEndPause;

    [Token(Token = "0x400305B")]
    [FieldOffset(Offset = "0x58")]
    public MapPathConfig MapPathConfig;

    [Token(Token = "0x400305C")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    public PathConfig _currentPathConfig;

    [Token(Token = "0x400305D")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private MoveByPathType MoveByPathType__BackingField;

    [Token(Token = "0x400305E")]
    [FieldOffset(Offset = "0x70")]
    private Dictionary<string, PathPartBase> _currentPathElements;

    [Token(Token = "0x400305F")]
    [FieldOffset(Offset = "0x78")]
    public GameObject turnCheckerObject;

    [Token(Token = "0x4003060")]
    [FieldOffset(Offset = "0x80")]
    public GameObject surfaceCheckerCenter;

    [Token(Token = "0x4003061")]
    [FieldOffset(Offset = "0x88")]
    public GameObject SurfaceCheckerFront;

    [Token(Token = "0x4003062")]
    [FieldOffset(Offset = "0x90")]
    public GameObject SurfaceCheckerBack;

    [Token(Token = "0x4003063")]
    [FieldOffset(Offset = "0x98")]
    public VehicleSuspension suspension;

    [Token(Token = "0x4003064")]
    [FieldOffset(Offset = "0xA0")]
    public bool lookForward;

    [Token(Token = "0x4003065")]
    [FieldOffset(Offset = "0xA1")]
    [CompilerGenerated]
    private EVehicleMoveDirection VehicleMoveDirection__BackingField;

    [Token(Token = "0x4003066")]
    [FieldOffset(Offset = "0xA4")]
    public float moveSpeed;

    [Token(Token = "0x4003067")]
    [FieldOffset(Offset = "0xA8")]
    public float readyToDeparture;

    [Token(Token = "0x4003068")]
    [FieldOffset(Offset = "0xAC")]
    public float checkTurnDistanceTime;

    [Token(Token = "0x4003069")]
    [FieldOffset(Offset = "0xB0")]
    public float turnCheckSensitivity;

    [Token(Token = "0x400306A")]
    [FieldOffset(Offset = "0xB4")]
    public float decreaseSpeedOnTurnLimit;

    [Token(Token = "0x400306B")]
    [FieldOffset(Offset = "0xB8")]
    public float endSplineDecelerationDistance;

    [Token(Token = "0x400306C")]
    [FieldOffset(Offset = "0xBC")]
    public float accelerationSpeed;

    [Token(Token = "0x400306D")]
    [FieldOffset(Offset = "0xC0")]
    public float decelerationSpeed;

    [Token(Token = "0x400306E")]
    [FieldOffset(Offset = "0xC4")]
    public float horizontalRotateLerp;

    [Token(Token = "0x400306F")]
    [FieldOffset(Offset = "0xC8")]
    public float verticalRotateLerp;

    [Token(Token = "0x4003070")]
    [FieldOffset(Offset = "0xCC")]
    public float snappingThresholdDistance;

    [Token(Token = "0x4003071")]
    private const float MAX_ROTATE_DEG_PER_SEC = 280f;

    [Token(Token = "0x4003072")]
    private const float START_ROTATE_DEG_PER_SEC = 0f;

    [Token(Token = "0x4003073")]
    private const float START_MOVE_BLEND_TIME = 0.75f;

    [Token(Token = "0x4003074")]
    private const float START_MOVE_BLEND_MIN = 0f;

    [Token(Token = "0x4003075")]
    [FieldOffset(Offset = "0xD0")]
    private PathSpline _currentPathSpline;

    [Token(Token = "0x4003076")]
    [FieldOffset(Offset = "0xD8")]
    private PathSpline _afetrReverseSpline;

    [Token(Token = "0x4003077")]
    [FieldOffset(Offset = "0xE0")]
    private PathDestination _targetPathDestination;

    [Token(Token = "0x4003078")]
    [FieldOffset(Offset = "0xE8")]
    private PathDestination _currentPathDestination;

    [Token(Token = "0x4003079")]
    [FieldOffset(Offset = "0xF0")]
    private PathReverseData _currentPathReverseData;

    [Token(Token = "0x400307A")]
    [FieldOffset(Offset = "0xF8")]
    private PathReversePart _currentPathReversePart;

    [Token(Token = "0x400307B")]
    [FieldOffset(Offset = "0x108")]
    private bool _moveByPath;

    [Token(Token = "0x400307C")]
    [FieldOffset(Offset = "0x109")]
    private bool _goingForward;

    [Token(Token = "0x400307D")]
    [FieldOffset(Offset = "0x10A")]
    private bool _moveBySplineOn;

    [Token(Token = "0x400307E")]
    [FieldOffset(Offset = "0x10B")]
    private bool _reverseOn;

    [Token(Token = "0x400307F")]
    [FieldOffset(Offset = "0x10C")]
    private bool _needCheckNextDestination;

    [Token(Token = "0x4003080")]
    [FieldOffset(Offset = "0x10D")]
    private bool _checkEndSpline;

    [Token(Token = "0x4003081")]
    [FieldOffset(Offset = "0x10E")]
    private bool _calibrateSpeed;

    [Token(Token = "0x4003082")]
    [FieldOffset(Offset = "0x110")]
    private float _progress;

    [Token(Token = "0x4003083")]
    [FieldOffset(Offset = "0x114")]
    private float _splineLenght;

    [Token(Token = "0x4003084")]
    [FieldOffset(Offset = "0x118")]
    private float _speedFactor;

    [Token(Token = "0x4003085")]
    [FieldOffset(Offset = "0x11C")]
    private float _changeSpeedMultiplier;

    [Token(Token = "0x4003086")]
    [FieldOffset(Offset = "0x120")]
    private float _stopDestinationDistance;

    [Token(Token = "0x4003087")]
    [FieldOffset(Offset = "0x124")]
    private float _startStopSpeedStart;

    [Token(Token = "0x4003088")]
    [FieldOffset(Offset = "0x128")]
    private float _targetStepSize;

    [Token(Token = "0x4003089")]
    [FieldOffset(Offset = "0x12C")]
    private float _lastStepSize;

    [Token(Token = "0x400308A")]
    [FieldOffset(Offset = "0x130")]
    private int _circleCount;

    [Token(Token = "0x400308B")]
    [FieldOffset(Offset = "0x134")]
    private int _reversePathIndex;

    [Token(Token = "0x400308C")]
    [FieldOffset(Offset = "0x138")]
    private int _calibrateCount;

    [Token(Token = "0x400308D")]
    [FieldOffset(Offset = "0x13C")]
    private float _pauseBeforeMove;

    [Token(Token = "0x400308E")]
    [FieldOffset(Offset = "0x140")]
    private float _pauseBeforeMoveTemp;

    [Token(Token = "0x400308F")]
    [FieldOffset(Offset = "0x144")]
    private float _startMoveBlend;

    [Token(Token = "0x4003090")]
    [FieldOffset(Offset = "0x148")]
    private Vector3 _pathOffset;

    [Token(Token = "0x4003091")]
    [FieldOffset(Offset = "0x154")]
    private Quaternion _rotationOffset;

    [Token(Token = "0x4003092")]
    [FieldOffset(Offset = "0x164")]
    private Vector3 _previousForward;

    [Token(Token = "0x4003093")]
    [FieldOffset(Offset = "0x170")]
    private Vector3 _previousSnapPosition;

    [Token(Token = "0x4003094")]
    [FieldOffset(Offset = "0x17C")]
    private Vector3 _previousSnapForward;

    [Token(Token = "0x4003095")]
    [FieldOffset(Offset = "0x188")]
    private bool _snapToSurfaceOn;

    [Token(Token = "0x4003096")]
    [FieldOffset(Offset = "0x18C")]
    public Vector2 pauseDurationRange;

    [Token(Token = "0x4003097")]
    [FieldOffset(Offset = "0x194")]
    private bool _pauseOn;

    [Token(Token = "0x4003098")]
    [FieldOffset(Offset = "0x195")]
    private bool _readyToMoveAttentionCompleted;

    [Token(Token = "0x4003099")]
    [FieldOffset(Offset = "0x198")]
    private float _pauseDuration;

    [Token(Token = "0x400309A")]
    [FieldOffset(Offset = "0x19C")]
    private float _tempPauseDuration;

    [Token(Token = "0x400309B")]
    [FieldOffset(Offset = "0x1A0")]
    public float sendSpawnEventTime;

    [Token(Token = "0x400309C")]
    [FieldOffset(Offset = "0x1A8")]
    public IncomingToDestinationEventHandler IncomingToDestinationEvent;

    [Token(Token = "0x400309D")]
    [FieldOffset(Offset = "0x1B0")]
    public ReadyToDepartureEventHandler ReadyToDepartureEvent;

    [Token(Token = "0x17000981")]
    public EBtrState BtrState
    {
        [Token(Token = "0x6003B26")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003B26 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BtrState__BackingField;
        }
        [Token(Token = "0x6003B27")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003B27 nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BtrState__BackingField = value;
        }
    }

    [Token(Token = "0x17000982")]
    public EVehicleRouteState VehicleRouteState
    {
        [Token(Token = "0x6003B28")]
        [Address(RVA = "0x6C3770", Offset = "0x6C2170", VA = "0x1806C3770")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003B28 nativeRVA=0x6C3770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VehicleRouteState__BackingField;
        }
        [Token(Token = "0x6003B29")]
        [Address(RVA = "0x6C3780", Offset = "0x6C2180", VA = "0x1806C3780")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06003B29 nativeRVA=0x6C3780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VehicleRouteState__BackingField = value;
        }
    }

    [Token(Token = "0x17000983")]
    public bool IsPaid
    {
        [Token(Token = "0x6003B2A")]
        [Address(RVA = "0x6C3790", Offset = "0x6C2190", VA = "0x1806C3790")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003B2A nativeRVA=0x6C3790.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsPaid__BackingField;
        }
        [Token(Token = "0x6003B2B")]
        [Address(RVA = "0x6C37A0", Offset = "0x6C21A0", VA = "0x1806C37A0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003B2B nativeRVA=0x6C37A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsPaid__BackingField = value;
        }
    }

    [Token(Token = "0x17000984")]
    public PathConfig CurrentPathConfig
    {
        [Token(Token = "0x6003B2C")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0", Slot = "4")]
        get
        {
            // Reimplemented token=0x06003B2C nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._currentPathConfig;
        }
        [Token(Token = "0x6003B2D")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B2D token=0x6003B2D RVA=0x7227D0"); }
    }

    [Token(Token = "0x17000985")]
    public MoveByPathType MoveByPathType
    {
        [Token(Token = "0x6003B2E")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003B2E nativeRVA=0x739D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MoveByPathType__BackingField;
        }
        [Token(Token = "0x6003B2F")]
        [Address(RVA = "0x8F0E70", Offset = "0x8EF870", VA = "0x1808F0E70", Slot = "7")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06003B2F nativeRVA=0x8F0E70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MoveByPathType__BackingField = value;
        }
    }

    [Token(Token = "0x17000986")]
    public EVehicleMoveDirection VehicleMoveDirection
    {
        [Token(Token = "0x6003B30")]
        [Address(RVA = "0x1CB2710", Offset = "0x1CB1110", VA = "0x181CB2710")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06003B30 nativeRVA=0x1CB2710.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VehicleMoveDirection__BackingField;
        }
        [Token(Token = "0x6003B31")]
        [Address(RVA = "0x1CB2720", Offset = "0x1CB1120", VA = "0x181CB2720")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06003B31 nativeRVA=0x1CB2720.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VehicleMoveDirection__BackingField = value;
        }
    }

    [Token(Token = "0x6003B32")]
    [Address(RVA = "0x1CB2730", Offset = "0x1CB1130", VA = "0x181CB2730", Slot = "18")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B32 token=0x6003B32 RVA=0x1CB2730");
    }

    [Token(Token = "0x6003B33")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B33 token=0x6003B33 RVA=0x6C2000");
    }

    [Token(Token = "0x6003B34")]
    [Address(RVA = "0x1CB2760", Offset = "0x1CB1160", VA = "0x181CB2760")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B34 token=0x6003B34 RVA=0x1CB2760");
    }

    [Token(Token = "0x6003B35")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "20")]
    protected virtual bool IsDoorsClosed()
    {
        // Reimplemented token=0x06003B35 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6003B36")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    public virtual void HitFromPlayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B36 token=0x6003B36 RVA=0x6C2000");
    }

    [Token(Token = "0x6003B37")]
    [Address(RVA = "0x1CB2BE0", Offset = "0x1CB15E0", VA = "0x181CB2BE0", Slot = "8")]
    public void Initialization(MapPathConfig mapPathsConfig)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B37 token=0x6003B37 RVA=0x1CB2BE0");
    }

    [Token(Token = "0x6003B38")]
    [Address(RVA = "0x1CB2D20", Offset = "0x1CB1720", VA = "0x181CB2D20")]
    public void SpawnInEnterPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B38 token=0x6003B38 RVA=0x1CB2D20");
    }

    [Token(Token = "0x6003B39")]
    [Address(RVA = "0x1CB3300", Offset = "0x1CB1D00", VA = "0x181CB3300", Slot = "9")]
    public void SpawnInPoint(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B39 token=0x6003B39 RVA=0x1CB3300");
    }

    [Token(Token = "0x6003B3A")]
    [Address(RVA = "0x1CB3650", Offset = "0x1CB2050", VA = "0x181CB3650", Slot = "10")]
    public void MoveEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B3A token=0x6003B3A RVA=0x1CB3650");
    }

    [Token(Token = "0x6003B3B")]
    [Address(RVA = "0x1CB3740", Offset = "0x1CB2140", VA = "0x181CB3740", Slot = "11")]
    public void MoveDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B3B token=0x6003B3B RVA=0x1CB3740");
    }

    [Token(Token = "0x6003B3C")]
    [Address(RVA = "0x1CB3760", Offset = "0x1CB2160", VA = "0x181CB3760", Slot = "12")]
    public void MoveToDestination(string destinationID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B3C token=0x6003B3C RVA=0x1CB3760");
    }

    [Token(Token = "0x6003B3D")]
    [Address(RVA = "0x1CB3990", Offset = "0x1CB2390", VA = "0x181CB3990")]
    [IteratorStateMachine(typeof(_003CSnapToSurfaceChangeState_003Ed__110))]
    private IEnumerator SnapToSurfaceChangeState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B3D token=0x6003B3D RVA=0x1CB3990");
    }

    [Token(Token = "0x6003B3E")]
    [Address(RVA = "0x1CB3A40", Offset = "0x1CB2440", VA = "0x181CB3A40", Slot = "13")]
    public void MovePauseOn(float pauseDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B3E token=0x6003B3E RVA=0x1CB3A40");
    }

    [Token(Token = "0x6003B3F")]
    [Address(RVA = "0x1CB3B00", Offset = "0x1CB2500", VA = "0x181CB3B00", Slot = "14")]
    public void MovePauseOff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B3F token=0x6003B3F RVA=0x1CB3B00");
    }

    [Token(Token = "0x6003B40")]
    [Address(RVA = "0x1CB3BD0", Offset = "0x1CB25D0", VA = "0x181CB3BD0")]
    private void SetAfterReverseSpline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B40 token=0x6003B40 RVA=0x1CB3BD0");
    }

    [Token(Token = "0x6003B41")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    protected virtual void ExtractPassengers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B41 token=0x6003B41 RVA=0x6C2000");
    }

    [Token(Token = "0x6003B42")]
    [Address(RVA = "0x1CB3C00", Offset = "0x1CB2600", VA = "0x181CB3C00", Slot = "15")]
    public void MoveProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B42 token=0x6003B42 RVA=0x1CB3C00");
    }

    [Token(Token = "0x6003B43")]
    [Address(RVA = "0x1CB3D10", Offset = "0x1CB2710", VA = "0x181CB3D10", Slot = "16")]
    public void PauseProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B43 token=0x6003B43 RVA=0x1CB3D10");
    }

    [Token(Token = "0x6003B44")]
    [Address(RVA = "0x1CB3E40", Offset = "0x1CB2840", VA = "0x181CB3E40", Slot = "17")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B44 token=0x6003B44 RVA=0x1CB3E40");
    }

    [Token(Token = "0x6003B45")]
    [Address(RVA = "0x1CB41D0", Offset = "0x1CB2BD0", VA = "0x181CB41D0")]
    private void InitReadyToRide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B45 token=0x6003B45 RVA=0x1CB41D0");
    }

    [Token(Token = "0x6003B46")]
    [Address(RVA = "0x1CB4210", Offset = "0x1CB2C10", VA = "0x181CB4210")]
    private void MoveByPathSpline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B46 token=0x6003B46 RVA=0x1CB4210");
    }

    [Token(Token = "0x6003B47")]
    [Address(RVA = "0x1CB6070", Offset = "0x1CB4A70", VA = "0x181CB6070")]
    private void InitPauseBeforeMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B47 token=0x6003B47 RVA=0x1CB6070");
    }

    [Token(Token = "0x6003B48")]
    [Address(RVA = "0x1CB6080", Offset = "0x1CB4A80", VA = "0x181CB6080")]
    private void ApplyStartMoveOffset(ref Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B48 token=0x6003B48 RVA=0x1CB6080");
    }

    [Token(Token = "0x6003B49")]
    [Address(RVA = "0x1CB6130", Offset = "0x1CB4B30", VA = "0x181CB6130")]
    private float CalculateMiddleSpeed(float newSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B49 token=0x6003B49 RVA=0x1CB6130");
    }

    [Token(Token = "0x6003B4A")]
    [Address(RVA = "0x1CB6170", Offset = "0x1CB4B70", VA = "0x181CB6170")]
    private void EndSpline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B4A token=0x6003B4A RVA=0x1CB6170");
    }

    [Token(Token = "0x6003B4B")]
    [Address(RVA = "0x1CB6340", Offset = "0x1CB4D40", VA = "0x181CB6340")]
    private void NextReversePart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B4B token=0x6003B4B RVA=0x1CB6340");
    }

    [Token(Token = "0x6003B4C")]
    [Address(RVA = "0x1CB64C0", Offset = "0x1CB4EC0", VA = "0x181CB64C0")]
    private void EndReverse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B4C token=0x6003B4C RVA=0x1CB64C0");
    }

    [Token(Token = "0x6003B4D")]
    [Address(RVA = "0x1CB6500", Offset = "0x1CB4F00", VA = "0x181CB6500")]
    private Vector3 GetFinalSplinePoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B4D token=0x6003B4D RVA=0x1CB6500");
    }

    [Token(Token = "0x6003B4E")]
    [Address(RVA = "0x1CB6640", Offset = "0x1CB5040", VA = "0x181CB6640")]
    private float CheckTheEndSpline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B4E token=0x6003B4E RVA=0x1CB6640");
    }

    [Token(Token = "0x6003B4F")]
    [Address(RVA = "0x1CB6950", Offset = "0x1CB5350", VA = "0x181CB6950")]
    private float CheckPathTurn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B4F token=0x6003B4F RVA=0x1CB6950");
    }

    [Token(Token = "0x6003B50")]
    [Address(RVA = "0x1CB6DD0", Offset = "0x1CB57D0", VA = "0x181CB6DD0")]
    private void ToNextDestination()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B50 token=0x6003B50 RVA=0x1CB6DD0");
    }

    [Token(Token = "0x6003B51")]
    [Address(RVA = "0x1CB73C0", Offset = "0x1CB5DC0", VA = "0x181CB73C0")]
    private void IncomingToDestination(PathDestination pathDestination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B51 token=0x6003B51 RVA=0x1CB73C0");
    }

    [Token(Token = "0x6003B52")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    protected virtual void OnIncomingToDestination(string pathID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B52 token=0x6003B52 RVA=0x6C2000");
    }

    [Token(Token = "0x6003B53")]
    [Address(RVA = "0x1CB79A0", Offset = "0x1CB63A0", VA = "0x181CB79A0")]
    private int GetIndexPathPath(PathPartBase pathPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B53 token=0x6003B53 RVA=0x1CB79A0");
    }

    [Token(Token = "0x6003B54")]
    [Address(RVA = "0x1CB7AD0", Offset = "0x1CB64D0", VA = "0x181CB7AD0")]
    private void InitPauseOnDestinationPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B54 token=0x6003B54 RVA=0x1CB7AD0");
    }

    [Token(Token = "0x6003B55")]
    [Address(RVA = "0x1CB7BB0", Offset = "0x1CB65B0", VA = "0x181CB7BB0")]
    private void SetPathDestinationAsCurrent(PathDestination pathDestination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B55 token=0x6003B55 RVA=0x1CB7BB0");
    }

    [Token(Token = "0x6003B56")]
    [Address(RVA = "0x1CB7C70", Offset = "0x1CB6670", VA = "0x181CB7C70")]
    private void SetPathSplineAsCurrent(PathSpline nextPathSpline)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B56 token=0x6003B56 RVA=0x1CB7C70");
    }

    [Token(Token = "0x6003B57")]
    [Address(RVA = "0x1CB8790", Offset = "0x1CB7190", VA = "0x181CB8790")]
    private void InitSpline(BezierSpline spline)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B57 token=0x6003B57 RVA=0x1CB8790");
    }

    [Token(Token = "0x6003B58")]
    [Address(RVA = "0x1CB87E0", Offset = "0x1CB71E0", VA = "0x181CB87E0")]
    private void FlipMoveOnSpline(bool needReverse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B58 token=0x6003B58 RVA=0x1CB87E0");
    }

    [Token(Token = "0x6003B59")]
    [Address(RVA = "0x1CB8820", Offset = "0x1CB7220", VA = "0x181CB8820")]
    private void SnapToSurface()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B59 token=0x6003B59 RVA=0x1CB8820");
    }

    [Token(Token = "0x6003B5A")]
    [Address(RVA = "0x1CB9480", Offset = "0x1CB7E80", VA = "0x181CB9480")]
    public void CheckNeedReverse(PathDestination pathDestination, PathSpline spline)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B5A token=0x6003B5A RVA=0x1CB9480");
    }

    [Token(Token = "0x6003B5B")]
    [Address(RVA = "0x1CB99D0", Offset = "0x1CB83D0", VA = "0x181CB99D0")]
    private bool IsMoveBackward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B5B token=0x6003B5B RVA=0x1CB99D0");
    }

    [Token(Token = "0x6003B5C")]
    [Address(RVA = "0x1CB99F0", Offset = "0x1CB83F0", VA = "0x181CB99F0")]
    private void ResetCurrentSpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B5C token=0x6003B5C RVA=0x1CB99F0");
    }

    [Token(Token = "0x6003B5D")]
    [Address(RVA = "0x1CB9A00", Offset = "0x1CB8400", VA = "0x181CB9A00")]
    private void ResetAccelerationSpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B5D token=0x6003B5D RVA=0x1CB9A00");
    }

    [Token(Token = "0x6003B5E")]
    [Address(RVA = "0x1CB9A10", Offset = "0x1CB8410", VA = "0x181CB9A10")]
    private void CalculateBodyInertia(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B5E token=0x6003B5E RVA=0x1CB9A10");
    }

    [Token(Token = "0x6003B5F")]
    [Address(RVA = "0x1CB9B20", Offset = "0x1CB8520", VA = "0x181CB9B20")]
    private float CalculateMiddleAcceleration(float newSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B5F token=0x6003B5F RVA=0x1CB9B20");
    }

    [Token(Token = "0x6003B60")]
    [Address(RVA = "0x1CB9B60", Offset = "0x1CB8560", VA = "0x181CB9B60")]
    public VehicleBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003B60 token=0x6003B60 RVA=0x1CB9B60");
    }
}
