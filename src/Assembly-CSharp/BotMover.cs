// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x2000519")]
public abstract class BotMover : BotData
{
    [Token(Token = "0x4001C08")]
    public const float MAX_DIST_PER_FRAME = 0.2f;

    [Token(Token = "0x4001C09")]
    public const float MAX_SDIST_PER_FRAME = 0.040000003f;

    [Token(Token = "0x4001C0A")]
    public const float MaxSprintSpeed = 2f;

    [Token(Token = "0x4001C0B")]
    public const float SlowEndDist = 0.5f;

    [Token(Token = "0x4001C0C")]
    public const float SlowPeriod = 0.5f;

    [Token(Token = "0x4001C0D")]
    private const float RELINK_DISTANCE_LIMIT = 2f;

    [Token(Token = "0x4001C0E")]
    private const float MAX_DIST_OUT_OF_NAVMESH = 7f;

    [Token(Token = "0x4001C0F")]
    private const float MAX_Y_DELTA_PER_STEP = 0.5f;

    [Token(Token = "0x4001C10")]
    private const float STOP_MOVE_SPEED_THRESHOLD = 0.02f;

    [Token(Token = "0x4001C11")]
    private const float MAX_SUPERFAIL_CASCADE_DIST = 5f;

    [Token(Token = "0x4001C12")]
    private const float MAX_SUPERFAIL_CASCADE_SDIST = 25f;

    [Token(Token = "0x4001C13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public BotLocalAvoidance LocalAvoidance;

    [Token(Token = "0x4001C14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private Vector3 _lastNoWayPos;

    [Token(Token = "0x4001C15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    protected readonly Player _player;

    [Token(Token = "0x4001C16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    protected Vector3 _positionOnWay;

    [Token(Token = "0x4001C17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    private float _lastError;

    [Token(Token = "0x4001C18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private float _lastTimePosChanged;

    [Token(Token = "0x4001C19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private Vector3 _lastPos;

    [Token(Token = "0x4001C1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    protected Vector3 _dirCurPoint;

    [Token(Token = "0x4001C1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
    protected Vector3 _currentTargetPoint;

    [Token(Token = "0x4001C1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    protected float _endSlowTime;

    [Token(Token = "0x4001C1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    protected float _nextLogForTp;

    [Token(Token = "0x4001C1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    protected bool _startSlowActivated;

    [Token(Token = "0x4001C1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x79")]
    protected bool _firstTurnComplete;

    [Token(Token = "0x4001C20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7A")]
    protected bool _firstTurnBigSpeed;

    [Token(Token = "0x4001C21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private int _collectedErrors;

    [Token(Token = "0x4001C22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    protected BotMoverStateMachine _moverStateMachine;

    [Token(Token = "0x4001C23")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    protected BotMoverDebug _debugerWay;

    [Token(Token = "0x4001C24")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    protected BotMoverDebug _debuger;

    [Token(Token = "0x4001C25")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private readonly Vector3 _offsetCastUp;

    [Token(Token = "0x4001C26")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private readonly float _poseSpeedChangeFactor;

    [Token(Token = "0x4001C27")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private float _pauseEndTime;

    [Token(Token = "0x4001C28")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    private float _sprintStopEnd;

    [Token(Token = "0x4001C29")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private float _nextCheckVoxel;

    [Token(Token = "0x4001C2A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    private bool _linkedToNavmeshInitially;

    [Token(Token = "0x4001C2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private int _wrongTargetError;

    [Token(Token = "0x4001C2C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    private Vector3 _prevSuccessLinkedFrom;

    [Token(Token = "0x4001C2D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private float _prevPosLinkedTime;

    [Token(Token = "0x4001C2E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
    private EBotLinkResult _prevLinkResult;

    [Token(Token = "0x4001C2F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private readonly BotPathFinderCorePoints _pathFinder;

    [Token(Token = "0x4001C30")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Vector3 _prevSuccsesLinkedFrom;

    [Token(Token = "0x4001C31")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    private Vector3 _prevLinkPos;

    [Token(Token = "0x4001C32")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private readonly BotMoverDebugGameObject DebugHolder;

    [Token(Token = "0x4001C33")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private Vector3 _lastGoodCastPoint;

    [Token(Token = "0x4001C34")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x104")]
    private float _lastGoodCastPointTime;

    [Token(Token = "0x4001C35")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private int _navMeshLinkFailAttempts;

    [Token(Token = "0x4001C36")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10C")]
    private Vector3 _superFailCascadeOrigin;

    [Token(Token = "0x4001C37")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private bool _hasSuperFailCascadeOrigin;

    [Token(Token = "0x4001C38")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private NavGraphVoxelSimple _lastVoxel;

    [Token(Token = "0x4001C39")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private Vector3 _positionOnWayCasted;

    [Token(Token = "0x4001C3A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private Action<float> m_OnPoseChange;

    [Token(Token = "0x4001C3B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private bool Sprinting__BackingField;

    [Token(Token = "0x4001C3C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x144")]
    [CompilerGenerated]
    private float TargetPose__BackingField;

    [Token(Token = "0x4001C3D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private bool IsMoving__BackingField;

    [Token(Token = "0x4001C3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private Action<bool> m_OnWayChanged;

    [Token(Token = "0x4001C3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private float SDistDestination__BackingField;

    [Token(Token = "0x4001C40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
    [CompilerGenerated]
    private Vector3 NormDirCurPoint__BackingField;

    [Token(Token = "0x4001C41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private bool Pause__BackingField;

    [Token(Token = "0x4001C42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x16C")]
    [CompilerGenerated]
    private float MoveSpeed__BackingField;

    [Token(Token = "0x4001C43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private Vector3 _lastCorrectPositionOnWay;

    [Token(Token = "0x4001C44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x17C")]
    private float _lastCorrectPositionOnWayTime;

    [Token(Token = "0x4001C45")]
    private const float LAST_CORRECT_POSITION_MAX_AGE = 5f;

    [Token(Token = "0x4001C46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private readonly int terrainMask;

    [Token(Token = "0x4001C47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x184")]
    private Vector3 _prevFramePos;

    [Token(Token = "0x4001C48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private float _prevFrameTime;

    [Token(Token = "0x4001C49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x194")]
    private float _lastTimeCheckNeedMove;

    [Token(Token = "0x4001C4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private Vector3 _prevOffsetGoodCasted;

    [Token(Token = "0x4001C4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A4")]
    private float _prevOffsetGoodCastedTime;

    [Token(Token = "0x4001C4C")]
    private const float RELINK_SDIST = 0.0025000002f;

    [Token(Token = "0x4001C4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    private float _next;

    [Token(Token = "0x4001C4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1AC")]
    private bool _allowTeleport;

    [Token(Token = "0x170005FC")]
    protected BotPathController ActualPathController
    {
        [Token(Token = "0x60025B3")]
        [Address(RVA = "0x1AC3540", Offset = "0x1AC1F40", VA = "0x181AC3540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025B3 token=0x60025B3 RVA=0x1AC3540"); }
    }

    [Token(Token = "0x170005FD")]
    protected BotPathFinderCorePoints ActualPathFinder
    {
        [Token(Token = "0x60025B4")]
        [Address(RVA = "0x1AC3570", Offset = "0x1AC1F70", VA = "0x181AC3570")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025B4 token=0x60025B4 RVA=0x1AC3570"); }
    }

    [Token(Token = "0x170005FE")]
    public EBotMoverState CurrentState
    {
        [Token(Token = "0x60025B5")]
        [Address(RVA = "0x1AC35A0", Offset = "0x1AC1FA0", VA = "0x181AC35A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025B5 token=0x60025B5 RVA=0x1AC35A0"); }
    }

    [Token(Token = "0x170005FF")]
    public string CallstackPathComeFrom
    {
        [Token(Token = "0x60025B6")]
        [Address(RVA = "0x1AC35D0", Offset = "0x1AC1FD0", VA = "0x181AC35D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025B6 token=0x60025B6 RVA=0x1AC35D0"); }
    }

    [Token(Token = "0x17000600")]
    public Vector3 PrevSuccessLinkedFrom
    {
        [Token(Token = "0x60025B7")]
        [Address(RVA = "0x1AC3610", Offset = "0x1AC2010", VA = "0x181AC3610")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025B7 token=0x60025B7 RVA=0x1AC3610"); }
    }

    [Token(Token = "0x17000601")]
    public float PrevPosLinkedTime
    {
        [Token(Token = "0x60025B8")]
        [Address(RVA = "0x12DDB50", Offset = "0x12DC550", VA = "0x1812DDB50")]
        get
        {
            // Reimplemented token=0x060025B8 nativeRVA=0x12DDB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._prevPosLinkedTime;
        }
    }

    [Token(Token = "0x17000602")]
    private string pathStack
    {
        [Token(Token = "0x60025B9")]
        [Address(RVA = "0x1AC3630", Offset = "0x1AC2030", VA = "0x181AC3630")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025B9 token=0x60025B9 RVA=0x1AC3630"); }
    }

    [Token(Token = "0x17000603")]
    public bool Sprinting
    {
        [Token(Token = "0x60025BC")]
        [Address(RVA = "0x15EADE0", Offset = "0x15E97E0", VA = "0x1815EADE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060025BC nativeRVA=0x15EADE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Sprinting__BackingField;
        }
        [Token(Token = "0x60025BD")]
        [Address(RVA = "0x15EADF0", Offset = "0x15E97F0", VA = "0x1815EADF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060025BD nativeRVA=0x15EADF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Sprinting__BackingField = value;
        }
    }

    [Token(Token = "0x17000604")]
    public float TargetPose
    {
        [Token(Token = "0x60025BE")]
        [Address(RVA = "0x1AC38B0", Offset = "0x1AC22B0", VA = "0x181AC38B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060025BE nativeRVA=0x1AC38B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TargetPose__BackingField;
        }
        [Token(Token = "0x60025BF")]
        [Address(RVA = "0x1AC38C0", Offset = "0x1AC22C0", VA = "0x181AC38C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060025BF nativeRVA=0x1AC38C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.TargetPose__BackingField = value;
        }
    }

    [Token(Token = "0x17000605")]
    public bool IsMoving
    {
        [Token(Token = "0x60025C0")]
        [Address(RVA = "0xF78F30", Offset = "0xF77930", VA = "0x180F78F30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060025C0 nativeRVA=0xF78F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMoving__BackingField;
        }
        [Token(Token = "0x60025C1")]
        [Address(RVA = "0xF78F40", Offset = "0xF77940", VA = "0x180F78F40")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x060025C1 nativeRVA=0xF78F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsMoving__BackingField = value;
        }
    }

    [Token(Token = "0x17000606")]
    public Vector3? TargetPoint
    {
        [Token(Token = "0x60025C2")]
        [Address(RVA = "0x1AC38D0", Offset = "0x1AC22D0", VA = "0x181AC38D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025C2 token=0x60025C2 RVA=0x1AC38D0"); }
    }

    [Token(Token = "0x17000607")]
    public bool HasPathAndNoComplete
    {
        [Token(Token = "0x60025C3")]
        [Address(RVA = "0x1AC3920", Offset = "0x1AC2320", VA = "0x181AC3920")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025C3 token=0x60025C3 RVA=0x1AC3920"); }
    }

    [Token(Token = "0x17000608")]
    public Action<int, Vector3[]> onPathCornerChanged
    {
        [Token(Token = "0x60025C4")]
        [Address(RVA = "0x1AC3960", Offset = "0x1AC2360", VA = "0x181AC3960")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025C4 token=0x60025C4 RVA=0x1AC3960"); }
        [Token(Token = "0x60025C5")]
        [Address(RVA = "0x1AC39A0", Offset = "0x1AC23A0", VA = "0x181AC39A0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025C5 token=0x60025C5 RVA=0x1AC39A0"); }
    }

    [Token(Token = "0x17000609")]
    public Vector3 DirCurPoint
    {
        [Token(Token = "0x60025C8")]
        [Address(RVA = "0x1AC3C60", Offset = "0x1AC2660", VA = "0x181AC3C60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025C8 token=0x60025C8 RVA=0x1AC3C60"); }
    }

    [Token(Token = "0x1700060A")]
    public Vector3 PositionOnWay
    {
        [Token(Token = "0x60025C9")]
        [Address(RVA = "0xEDC850", Offset = "0xEDB250", VA = "0x180EDC850")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025C9 token=0x60025C9 RVA=0xEDC850"); }
    }

    [Token(Token = "0x1700060B")]
    public float DistDestination
    {
        [Token(Token = "0x60025CA")]
        [Address(RVA = "0x1AC3C80", Offset = "0x1AC2680", VA = "0x181AC3C80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025CA token=0x60025CA RVA=0x1AC3C80"); }
    }

    [Token(Token = "0x1700060C")]
    public float SDistDestination
    {
        [Token(Token = "0x60025CB")]
        [Address(RVA = "0x10DD570", Offset = "0x10DBF70", VA = "0x1810DD570")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060025CB nativeRVA=0x10DD570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SDistDestination__BackingField;
        }
        [Token(Token = "0x60025CC")]
        [Address(RVA = "0x1AC3CC0", Offset = "0x1AC26C0", VA = "0x181AC3CC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060025CC nativeRVA=0x1AC3CC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SDistDestination__BackingField = value;
        }
    }

    [Token(Token = "0x1700060D")]
    public Vector3 NormDirCurPoint
    {
        [Token(Token = "0x60025CD")]
        [Address(RVA = "0x140D270", Offset = "0x140BC70", VA = "0x18140D270")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025CD token=0x60025CD RVA=0x140D270"); }
        [Token(Token = "0x60025CE")]
        [Address(RVA = "0x1AC3CD0", Offset = "0x1AC26D0", VA = "0x181AC3CD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025CE token=0x60025CE RVA=0x1AC3CD0"); }
    }

    [Token(Token = "0x1700060E")]
    public Vector3 RealDestPoint
    {
        [Token(Token = "0x60025CF")]
        [Address(RVA = "0xE834A0", Offset = "0xE81EA0", VA = "0x180E834A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025CF token=0x60025CF RVA=0xE834A0"); }
    }

    [Token(Token = "0x1700060F")]
    public bool Pause
    {
        [Token(Token = "0x60025D0")]
        [Address(RVA = "0x1869D10", Offset = "0x1868710", VA = "0x181869D10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060025D0 nativeRVA=0x1869D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Pause__BackingField;
        }
        [Token(Token = "0x60025D1")]
        [Address(RVA = "0x1AC3CF0", Offset = "0x1AC26F0", VA = "0x181AC3CF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060025D1 nativeRVA=0x1AC3CF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Pause__BackingField = value;
        }
    }

    [Token(Token = "0x17000610")]
    public float RemainPause
    {
        [Token(Token = "0x60025D2")]
        [Address(RVA = "0x1AC3D00", Offset = "0x1AC2700", VA = "0x181AC3D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025D2 token=0x60025D2 RVA=0x1AC3D00"); }
    }

    [Token(Token = "0x17000611")]
    public float MoveSpeed
    {
        [Token(Token = "0x60025D3")]
        [Address(RVA = "0x1AC3D60", Offset = "0x1AC2760", VA = "0x181AC3D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060025D3 nativeRVA=0x1AC3D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MoveSpeed__BackingField;
        }
        [Token(Token = "0x60025D4")]
        [Address(RVA = "0x1AC3D70", Offset = "0x1AC2770", VA = "0x181AC3D70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060025D4 nativeRVA=0x1AC3D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MoveSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17000612")]
    public virtual bool IsImpostorWorks
    {
        [Token(Token = "0x60025D5")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x060025D5 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000613")]
    public virtual bool Blocked
    {
        [Token(Token = "0x60025D6")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "5")]
        get
        {
            // Reimplemented token=0x060025D6 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17000614")]
    public bool NoSprint
    {
        [Token(Token = "0x60025D7")]
        [Address(RVA = "0x1AC3D80", Offset = "0x1AC2780", VA = "0x181AC3D80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025D7 token=0x60025D7 RVA=0x1AC3D80"); }
    }

    [Token(Token = "0x17000615")]
    public Vector3 CurrentCornerPoint
    {
        [Token(Token = "0x60025D8")]
        [Address(RVA = "0x1AC3DE0", Offset = "0x1AC27E0", VA = "0x181AC3DE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025D8 token=0x60025D8 RVA=0x1AC3DE0"); }
    }

    [Token(Token = "0x17000616")]
    public bool ShallSlowAtStart
    {
        [Token(Token = "0x60025D9")]
        [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0")]
        get
        {
            // Reimplemented token=0x060025D9 nativeRVA=0xA8CCC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._startSlowActivated;
        }
    }

    [Token(Token = "0x17000617")]
    public bool FirstTurnComplete
    {
        [Token(Token = "0x60025DA")]
        [Address(RVA = "0x1AC3E20", Offset = "0x1AC2820", VA = "0x181AC3E20")]
        get
        {
            // Reimplemented token=0x060025DA nativeRVA=0x1AC3E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._firstTurnComplete;
        }
    }

    [Token(Token = "0x17000618")]
    public bool FirstTurnBigSpeed
    {
        [Token(Token = "0x60025DB")]
        [Address(RVA = "0x1AC3E30", Offset = "0x1AC2830", VA = "0x181AC3E30")]
        get
        {
            // Reimplemented token=0x060025DB nativeRVA=0x1AC3E30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._firstTurnBigSpeed;
        }
    }

    [Token(Token = "0x17000619")]
    public float LastPathSetTime
    {
        [Token(Token = "0x60025DC")]
        [Address(RVA = "0x1AC3E40", Offset = "0x1AC2840", VA = "0x181AC3E40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025DC token=0x60025DC RVA=0x1AC3E40"); }
    }

    [Token(Token = "0x1700061A")]
    public float LastEndPathTime
    {
        [Token(Token = "0x60025DD")]
        [Address(RVA = "0x1AC3E80", Offset = "0x1AC2880", VA = "0x181AC3E80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025DD token=0x60025DD RVA=0x1AC3E80"); }
    }

    [Token(Token = "0x1700061B")]
    protected Vector3 PositionOnWayInner
    {
        [Token(Token = "0x60025DE")]
        [Address(RVA = "0xEDC850", Offset = "0xEDB250", VA = "0x180EDC850")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025DE token=0x60025DE RVA=0xEDC850"); }
        [Token(Token = "0x60025DF")]
        [Address(RVA = "0x1AC3EC0", Offset = "0x1AC28C0", VA = "0x181AC3EC0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025DF token=0x60025DF RVA=0x1AC3EC0"); }
    }

    [Token(Token = "0x1700061C")]
    public AbstractBotPath CurPath
    {
        [Token(Token = "0x60025E0")]
        [Address(RVA = "0x1AC3ED0", Offset = "0x1AC28D0", VA = "0x181AC3ED0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025E0 token=0x60025E0 RVA=0x1AC3ED0"); }
    }

    [Token(Token = "0x14000044")]
    public event Action<float> OnPoseChange
    {
        [Token(Token = "0x60025BA")]
        [Address(RVA = "0x1AC3670", Offset = "0x1AC2070", VA = "0x181AC3670")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025BA token=0x60025BA RVA=0x1AC3670"); }
        [Token(Token = "0x60025BB")]
        [Address(RVA = "0x1AC3790", Offset = "0x1AC2190", VA = "0x181AC3790")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025BB token=0x60025BB RVA=0x1AC3790"); }
    }

    [Token(Token = "0x14000045")]
    public event Action<bool> OnWayChanged
    {
        [Token(Token = "0x60025C6")]
        [Address(RVA = "0x1AC3A20", Offset = "0x1AC2420", VA = "0x181AC3A20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025C6 token=0x60025C6 RVA=0x1AC3A20"); }
        [Token(Token = "0x60025C7")]
        [Address(RVA = "0x1AC3B40", Offset = "0x1AC2540", VA = "0x181AC3B40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025C7 token=0x60025C7 RVA=0x1AC3B40"); }
    }

    [Token(Token = "0x60025E1")]
    [Address(RVA = "0x1AC3F10", Offset = "0x1AC2910", VA = "0x181AC3F10")]
    public static BotMover Create(BotOwner owner, AICoversData covers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025E1 token=0x60025E1 RVA=0x1AC3F10");
    }

    [Token(Token = "0x60025E2")]
    [Address(RVA = "0x1AC4070", Offset = "0x1AC2A70", VA = "0x181AC4070")]
    protected BotMover(BotOwner owner, Player player, AICoversData covers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025E2 token=0x60025E2 RVA=0x1AC4070");
    }

    [Token(Token = "0x60025E3")]
    [Address(RVA = "0x1AC4680", Offset = "0x1AC3080", VA = "0x181AC4680", Slot = "6")]
    protected virtual void WayChanged(bool obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025E3 token=0x60025E3 RVA=0x1AC4680");
    }

    [Token(Token = "0x60025E4")]
    [Address(RVA = "0x1AC46A0", Offset = "0x1AC30A0", VA = "0x181AC46A0")]
    public Vector3 LastDestination()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025E4 token=0x60025E4 RVA=0x1AC46A0");
    }

    [Token(Token = "0x60025E5")]
    [Address(RVA = "0x1AC46E0", Offset = "0x1AC30E0", VA = "0x181AC46E0")]
    public void SetReachDist(float reachDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025E5 token=0x60025E5 RVA=0x1AC46E0");
    }

    [Token(Token = "0x60025E6")]
    [Address(RVA = "0x1AC4720", Offset = "0x1AC3120", VA = "0x181AC4720")]
    public bool IsComeTo(float dist2check, bool onCover, [Optional] CustomNavigationPoint p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025E6 token=0x60025E6 RVA=0x1AC4720");
    }

    [Token(Token = "0x60025E7")]
    [Address(RVA = "0x1AC48B0", Offset = "0x1AC32B0", VA = "0x181AC48B0")]
    public bool IsPointOnCurrentWay(Vector3 point, float maxDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025E7 token=0x60025E7 RVA=0x1AC48B0");
    }

    [Token(Token = "0x60025E8")]
    [Address(RVA = "0x1AC49A0", Offset = "0x1AC33A0", VA = "0x181AC49A0", Slot = "7")]
    public virtual void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025E8 token=0x60025E8 RVA=0x1AC49A0");
    }

    [Token(Token = "0x60025E9")]
    [Address(RVA = "0x1AC4C90", Offset = "0x1AC3690", VA = "0x181AC4C90", Slot = "8")]
    public virtual void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025E9 token=0x60025E9 RVA=0x1AC4C90");
    }

    [Token(Token = "0x60025EA")]
    [Address(RVA = "0x1AC4F40", Offset = "0x1AC3940", VA = "0x181AC4F40")]
    private void CheckPathAndSetCollidersState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025EA token=0x60025EA RVA=0x1AC4F40");
    }

    [Token(Token = "0x60025EB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void DebugTestStep()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025EB token=0x60025EB RVA=0x6C2000");
    }

    [Token(Token = "0x60025EC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void DebugTestOnWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025EC token=0x60025EC RVA=0x6C2000");
    }

    [Token(Token = "0x60025ED")]
    [Address(RVA = "0x1AC5130", Offset = "0x1AC3B30", VA = "0x181AC5130")]
    private void CheckStuck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025ED token=0x60025ED RVA=0x1AC5130");
    }

    [Token(Token = "0x60025EE")]
    [Address(RVA = "0x1AC5450", Offset = "0x1AC3E50", VA = "0x181AC5450")]
    public void ManualFixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025EE token=0x60025EE RVA=0x1AC5450");
    }

    [Token(Token = "0x60025EF")]
    [Address(RVA = "0x1AC5480", Offset = "0x1AC3E80", VA = "0x181AC5480")]
    private void CheckIsIamneedToMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025EF token=0x60025EF RVA=0x1AC5480");
    }

    [Token(Token = "0x60025F0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void LateFixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025F0 token=0x60025F0 RVA=0x6C2000");
    }

    [Token(Token = "0x60025F1")]
    [Address(RVA = "0x1AC59A0", Offset = "0x1AC43A0", VA = "0x181AC59A0")]
    public Vector3 ModifVectorByWallSide(Vector3 directionLook, Vector3 toWallVector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025F1 token=0x60025F1 RVA=0x1AC59A0");
    }

    [Token(Token = "0x60025F2")]
    [Address(RVA = "0x1AC5B10", Offset = "0x1AC4510", VA = "0x181AC5B10")]
    public void GoToPointNoWay(Vector3? v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025F2 token=0x60025F2 RVA=0x1AC5B10");
    }

    [Token(Token = "0x60025F3")]
    [Address(RVA = "0x1AC5CF0", Offset = "0x1AC46F0", VA = "0x181AC5CF0", Slot = "9")]
    public virtual void GoToByWay(Vector3[] way, float reachDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025F3 token=0x60025F3 RVA=0x1AC5CF0");
    }

    [Token(Token = "0x60025F4")]
    [Address(RVA = "0x1AC5D80", Offset = "0x1AC4780", VA = "0x181AC5D80")]
    public void DoProne(bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025F4 token=0x60025F4 RVA=0x1AC5D80");
    }

    [Token(Token = "0x60025F5")]
    [Address(RVA = "0x1AC5E10", Offset = "0x1AC4810", VA = "0x181AC5E10")]
    public void MovementPause(float pauseTime, bool pauseOnlyIfNot = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025F5 token=0x60025F5 RVA=0x1AC5E10");
    }

    [Token(Token = "0x60025F6")]
    [Address(RVA = "0x1AC5E90", Offset = "0x1AC4890", VA = "0x181AC5E90")]
    public void MovementResume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025F6 token=0x60025F6 RVA=0x1AC5E90");
    }

    [Token(Token = "0x60025F7")]
    [Address(RVA = "0x1AC5EA0", Offset = "0x1AC48A0", VA = "0x181AC5EA0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025F7 token=0x60025F7 RVA=0x1AC5EA0");
    }

    [Token(Token = "0x60025F8")]
    [Address(RVA = "0x1AC5EE0", Offset = "0x1AC48E0", VA = "0x181AC5EE0")]
    public void SprintPause(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025F8 token=0x60025F8 RVA=0x1AC5EE0");
    }

    [Token(Token = "0x60025F9")]
    [Address(RVA = "0x1AC5F50", Offset = "0x1AC4950", VA = "0x181AC5F50")]
    public float ComputePathLengthToPoint(Vector3 targetPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025F9 token=0x60025F9 RVA=0x1AC5F50");
    }

    [Token(Token = "0x60025FA")]
    [Address(RVA = "0x1AC38C0", Offset = "0x1AC22C0", VA = "0x181AC38C0", Slot = "10")]
    public virtual void SetPose(float targetPose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025FA token=0x60025FA RVA=0x1AC38C0");
    }

    [Token(Token = "0x60025FB")]
    [Address(RVA = "0x1AC5FA0", Offset = "0x1AC49A0", VA = "0x181AC5FA0", Slot = "11")]
    public virtual void Sprint(bool val, bool withDebugCallback = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025FB token=0x60025FB RVA=0x1AC5FA0");
    }

    [Token(Token = "0x60025FC")]
    [Address(RVA = "0x1AC3D70", Offset = "0x1AC2770", VA = "0x181AC3D70")]
    public void SetTargetMoveSpeed(float target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025FC token=0x60025FC RVA=0x1AC3D70");
    }

    [Token(Token = "0x60025FD")]
    [Address(RVA = "0x1AC60C0", Offset = "0x1AC4AC0", VA = "0x181AC60C0")]
    public Vector3[] CalcPath(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025FD token=0x60025FD RVA=0x1AC60C0");
    }

    [Token(Token = "0x60025FE")]
    [Address(RVA = "0x1AC63D0", Offset = "0x1AC4DD0", VA = "0x181AC63D0", Slot = "12")]
    public virtual void OnDrawGizmosPrevWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025FE token=0x60025FE RVA=0x1AC63D0");
    }

    [Token(Token = "0x60025FF")]
    [Address(RVA = "0x1AC65B0", Offset = "0x1AC4FB0", VA = "0x181AC65B0")]
    public void DrawVisionLines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060025FF token=0x60025FF RVA=0x1AC65B0");
    }

    [Token(Token = "0x6002600")]
    [Address(RVA = "0x1AC6870", Offset = "0x1AC5270", VA = "0x181AC6870")]
    public NavMeshPathStatus GoToPoint(CustomNavigationPoint targetPoint, bool slowAtTheEnd = false, bool getUpWithCheck = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002600 token=0x6002600 RVA=0x1AC6870");
    }

    [Token(Token = "0x6002601")]
    [Address(RVA = "0x1AC7680", Offset = "0x1AC6080", VA = "0x181AC7680")]
    public NavMeshPathStatus GoToPoint(
        Vector3 pos,
        bool slowAtTheEnd,
        float reachDist,
        bool getUpWithCheck = false,
        bool mustHaveWay = true,
        bool onlyShortTrie = false,
        bool force = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002601 token=0x6002601 RVA=0x1AC7680");
    }

    [Token(Token = "0x6002602")]
    [Address(RVA = "0x1AC7780", Offset = "0x1AC6180", VA = "0x181AC7780")]
    public NavMeshPathStatus CurrentStateGoToPoint(
        Vector3 pos,
        bool slowAtTheEnd,
        float reachDist,
        bool getUpWithCheck = false,
        bool mustHaveWay = true,
        bool onlyShortTrie = false,
        bool force = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002602 token=0x6002602 RVA=0x1AC7780");
    }

    [Token(Token = "0x6002603")]
    [Address(RVA = "0x1AC7810", Offset = "0x1AC6210", VA = "0x181AC7810")]
    public void SetMoverState(EBotMoverState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002603 token=0x6002603 RVA=0x1AC7810");
    }

    [Token(Token = "0x6002604")]
    [Address(RVA = "0x1AC7840", Offset = "0x1AC6240", VA = "0x181AC7840")]
    public Vector3 LastTargetPoint(float distCoef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002604 token=0x6002604 RVA=0x1AC7840");
    }

    [Token(Token = "0x6002605")]
    [Address(RVA = "0x1AC78A0", Offset = "0x1AC62A0", VA = "0x181AC78A0")]
    public Vector3 PrevCorner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002605 token=0x6002605 RVA=0x1AC78A0");
    }

    [Token(Token = "0x6002606")]
    [Address(RVA = "0x1AC78E0", Offset = "0x1AC62E0", VA = "0x181AC78E0")]
    public void DrawSelectedGizmosWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002606 token=0x6002606 RVA=0x1AC78E0");
    }

    [Token(Token = "0x6002607")]
    [Address(RVA = "0x1AC7A90", Offset = "0x1AC6490", VA = "0x181AC7A90")]
    public void DebugDrawLastPath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002607 token=0x6002607 RVA=0x1AC7A90");
    }

    [Token(Token = "0x6002608")]
    [Address(RVA = "0x1AC7AD0", Offset = "0x1AC64D0", VA = "0x181AC7AD0")]
    public void RecalcWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002608 token=0x6002608 RVA=0x1AC7AD0");
    }

    [Token(Token = "0x6002609")]
    [Address(RVA = "0x1AC7BD0", Offset = "0x1AC65D0", VA = "0x181AC7BD0", Slot = "13")]
    protected virtual void CantFindWayErrorTraceLog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002609 token=0x6002609 RVA=0x1AC7BD0");
    }

    [Token(Token = "0x600260A")]
    protected abstract bool CheckCornerIndexByReachDist(float distCur, Vector3 position);

    [Token(Token = "0x600260B")]
    protected abstract void SetLastContex(float remainDist, Vector3 directionMove, Vector3 targetPos);

    [Token(Token = "0x600260C")]
    protected abstract bool CheckIsOnPoint(Vector3 position);

    [Token(Token = "0x600260D")]
    [Address(RVA = "0x1AC7C10", Offset = "0x1AC6610", VA = "0x181AC7C10", Slot = "17")]
    protected virtual EBotLinkResult SetPlayerToNavMesh(Vector3 castPoint, Vector3 deltaMove, out bool onTerrain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600260D token=0x600260D RVA=0x1AC7C10");
    }

    [Token(Token = "0x600260E")]
    [Address(RVA = "0x1AC9CB0", Offset = "0x1AC86B0", VA = "0x181AC9CB0")]
    private bool IsWithinSuperFailCascade(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600260E token=0x600260E RVA=0x1AC9CB0");
    }

    [Token(Token = "0x600260F")]
    [Address(RVA = "0x1AC9D40", Offset = "0x1AC8740", VA = "0x181AC9D40")]
    private void ShiftSuperFailCascadeOrigin(Vector3 newPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600260F token=0x600260F RVA=0x1AC9D40");
    }

    [Token(Token = "0x6002610")]
    [Address(RVA = "0x1AC9D60", Offset = "0x1AC8760", VA = "0x181AC9D60")]
    private bool FindBetterPosition(Vector3 castPoint, out Vector3 betterPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002610 token=0x6002610 RVA=0x1AC9D60");
    }

    [Token(Token = "0x6002611")]
    [Address(RVA = "0x6E30E0", Offset = "0x6E1AE0", VA = "0x1806E30E0", Slot = "18")]
    protected virtual Vector3 InertionOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002611 token=0x6002611 RVA=0x6E30E0");
    }

    [Token(Token = "0x6002612")]
    [Address(RVA = "0x1ACA670", Offset = "0x1AC9070", VA = "0x181ACA670")]
    protected float UseFuncAcceleration(float x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002612 token=0x6002612 RVA=0x1ACA670");
    }

    [Token(Token = "0x6002613")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnSetPositionFromDebug(Vector3 obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002613 token=0x6002613 RVA=0x6C2000");
    }

    [Token(Token = "0x6002614")]
    [Address(RVA = "0x1ACA710", Offset = "0x1AC9110", VA = "0x181ACA710")]
    private bool TryExtraSample(Vector3 castPoint, out EBotLinkResult debugType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002614 token=0x6002614 RVA=0x1ACA710");
    }

    [Token(Token = "0x6002615")]
    [Address(RVA = "0x1ACA8F0", Offset = "0x1AC92F0", VA = "0x181ACA8F0")]
    private EBotLinkResult PhysicsRaycast(Vector3? hitPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002615 token=0x6002615 RVA=0x1ACA8F0");
    }

    [Token(Token = "0x6002616")]
    [Address(RVA = "0x1ACA960", Offset = "0x1AC9360", VA = "0x181ACA960")]
    private bool FindSamplePoint(Vector3 castPoint, float sampleRad, out Vector3? hitPos, out bool onTerrain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002616 token=0x6002616 RVA=0x1ACA960");
    }

    [Token(Token = "0x6002617")]
    [Address(RVA = "0x1ACAB30", Offset = "0x1AC9530", VA = "0x181ACAB30")]
    private EBotLinkResult SetPosition(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002617 token=0x6002617 RVA=0x1ACAB30");
    }

    [Token(Token = "0x6002618")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    protected virtual void InertionUpdateOnCoef(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002618 token=0x6002618 RVA=0x6C2000");
    }

    [Token(Token = "0x6002619")]
    [Address(RVA = "0x1ACB0A0", Offset = "0x1AC9AA0", VA = "0x181ACB0A0")]
    private EBotLinkResult CastFromPos(Vector3 posiblePos, bool withExtra)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002619 token=0x6002619 RVA=0x1ACB0A0");
    }

    [Token(Token = "0x600261A")]
    [Address(RVA = "0x1ACB4B0", Offset = "0x1AC9EB0", VA = "0x181ACB4B0")]
    private void SetMyVoxel(NavGraphVoxelSimple centerVoxel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600261A token=0x600261A RVA=0x1ACB4B0");
    }

    [Token(Token = "0x600261B")]
    [Address(RVA = "0x1ACB560", Offset = "0x1AC9F60", VA = "0x181ACB560")]
    public void AllowTeleport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600261B token=0x600261B RVA=0x1ACB560");
    }

    [Token(Token = "0x600261C")]
    [Address(RVA = "0x1ACB570", Offset = "0x1AC9F70", VA = "0x181ACB570")]
    private void NavMeshLinker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600261C token=0x600261C RVA=0x1ACB570");
    }

    [Token(Token = "0x600261D")]
    [Address(RVA = "0x1ACB990", Offset = "0x1ACA390", VA = "0x181ACB990")]
    private void OnEndInteract()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600261D token=0x600261D RVA=0x1ACB990");
    }

    [Token(Token = "0x600261E")]
    [Address(RVA = "0x1ACBA80", Offset = "0x1ACA480", VA = "0x181ACBA80")]
    private void CheckPause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600261E token=0x600261E RVA=0x1ACBA80");
    }

    [Token(Token = "0x600261F")]
    [Address(RVA = "0x1ACBB00", Offset = "0x1ACA500", VA = "0x181ACBB00")]
    private void SetSprintSpeed(float val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600261F token=0x600261F RVA=0x1ACBB00");
    }

    [Token(Token = "0x6002620")]
    [Address(RVA = "0x1ACBB50", Offset = "0x1ACA550", VA = "0x181ACBB50")]
    private void MovePlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002620 token=0x6002620 RVA=0x1ACBB50");
    }

    [Token(Token = "0x6002621")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    protected virtual void CheckForRecalcPath()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002621 token=0x6002621 RVA=0x6C2000");
    }

    [Token(Token = "0x6002622")]
    [Address(RVA = "0x1ACCA40", Offset = "0x1ACB440", VA = "0x181ACCA40")]
    private Vector2 TurnMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002622 token=0x6002622 RVA=0x1ACCA40");
    }

    [Token(Token = "0x6002623")]
    [Address(RVA = "0x1ACCD60", Offset = "0x1ACB760", VA = "0x181ACCD60")]
    private void ChangePose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002623 token=0x6002623 RVA=0x1ACCD60");
    }

    [Token(Token = "0x6002624")]
    [Address(RVA = "0x1ACCEA0", Offset = "0x1ACB8A0", VA = "0x181ACCEA0")]
    private void ChangeMoveSpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002624 token=0x6002624 RVA=0x1ACCEA0");
    }

    [Token(Token = "0x6002625")]
    [Address(RVA = "0x1ACCF90", Offset = "0x1ACB990", VA = "0x181ACCF90", Slot = "21")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002625 token=0x6002625 RVA=0x1ACCF90");
    }

    [Token(Token = "0x6002626")]
    [Address(RVA = "0x1AC3EC0", Offset = "0x1AC28C0", VA = "0x181AC3EC0")]
    public void SetPointOnWay(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002626 token=0x6002626 RVA=0x1AC3EC0");
    }

    [Token(Token = "0x6002627")]
    [Address(RVA = "0x1ACD1C0", Offset = "0x1ACBBC0", VA = "0x181ACD1C0")]
    public Vector3[] GetWayPoints(int maxWayPoints)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002627 token=0x6002627 RVA=0x1ACD1C0");
    }

    [Token(Token = "0x6002628")]
    [Address(RVA = "0x1ACD320", Offset = "0x1ACBD20", VA = "0x181ACD320")]
    public bool TryRelacePathAround(Vector3 point, [CanBeNull] List<Vector3> subAvoids, out AbstractBotPath curPath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002628 token=0x6002628 RVA=0x1ACD320");
    }

    [Token(Token = "0x6002629")]
    [Address(RVA = "0x1ACD380", Offset = "0x1ACBD80", VA = "0x181ACD380")]
    public Vector3? FindPointFarThan(float dist, out int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002629 token=0x6002629 RVA=0x1ACD380");
    }

    [Token(Token = "0x600262A")]
    [Address(RVA = "0x1ACD3D0", Offset = "0x1ACBDD0", VA = "0x181ACD3D0")]
    public List<Vector3> GetCornersFromIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600262A token=0x600262A RVA=0x1ACD3D0");
    }

    [Token(Token = "0x600262B")]
    [Address(RVA = "0x1ACD420", Offset = "0x1ACBE20", VA = "0x181ACD420")]
    public bool Teleport(Vector3 rPosition, bool withDropErrors = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600262B token=0x600262B RVA=0x1ACD420");
    }

    [Token(Token = "0x600262C")]
    [Address(RVA = "0x1ACDB00", Offset = "0x1ACC500", VA = "0x181ACDB00")]
    private bool TryFindLinkedTeleportPosition(Vector3 origin, out Vector3 linkedPos, out EBotLinkResult linkRes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600262C token=0x600262C RVA=0x1ACDB00");
    }

    [Token(Token = "0x600262D")]
    [Address(RVA = "0x1ACE330", Offset = "0x1ACCD30", VA = "0x181ACE330")]
    public float CalculatePathLength()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600262D token=0x600262D RVA=0x1ACE330");
    }
}
