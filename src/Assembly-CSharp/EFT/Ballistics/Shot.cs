// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.GameRandoms;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Ballistics;

[Token(Token = "0x2003647")]
public class Shot
{
    [Token(Token = "0x2003648")]
    public enum EBulletState
    {
        [Token(Token = "0x401162B")]
        Flying,

        [Token(Token = "0x401162C")]
        DeviationHit,

        [Token(Token = "0x401162D")]
        RicochetHit,

        [Token(Token = "0x401162E")]
        FragmentationHit,

        [Token(Token = "0x401162F")]
        StopHit,
    }

    [Token(Token = "0x40115E5")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private EBulletState BulletState__BackingField;

    [Token(Token = "0x40115E6")]
    public const float AIR_DENSITY = 1.2f;

    [Token(Token = "0x40115E7")]
    public const float MIN_PENETRATION_POWER = 0f;

    [Token(Token = "0x40115E8")]
    public const float MAX_PENETRATION_POWER = 100f;

    [Token(Token = "0x40115E9")]
    private const float DRAG_CONSTANT = 0.00033f;

    [Token(Token = "0x40115EA")]
    private const float FRAGMENT_EXTENSION = 0.002f;

    [Token(Token = "0x40115EB")]
    public const float AERODYNAMIC_COEFFICIENT = 0.0014223f;

    [Token(Token = "0x40115EC")]
    public const float TRAJECTORY_STEP = 0.01f;

    [Token(Token = "0x40115ED")]
    public const int MAX_RICOCHET_COUNT = 2;

    [Token(Token = "0x40115EE")]
    public const float MIN_RICOCHET_ANGLE = 85f;

    [Token(Token = "0x40115EF")]
    public const float MAX_RICOCHET_ANGLE = 160f;

    [Token(Token = "0x40115F0")]
    [FieldOffset(Offset = "0x18")]
    public Item Ammo;

    [Token(Token = "0x40115F1")]
    [FieldOffset(Offset = "0x20")]
    public float AmmoLifeTime;

    [Token(Token = "0x40115F2")]
    [FieldOffset(Offset = "0x24")]
    public int FragmentIndex;

    [Token(Token = "0x40115F3")]
    [FieldOffset(Offset = "0x28")]
    public int RandomSeed;

    [Token(Token = "0x40115F4")]
    [FieldOffset(Offset = "0x2C")]
    public float ArmorDamage;

    [Token(Token = "0x40115F5")]
    [FieldOffset(Offset = "0x30")]
    public readonly List<Vector3> PositionHistory;

    [Token(Token = "0x40115F6")]
    [FieldOffset(Offset = "0x38")]
    public Vector3 MasterOrigin;

    [Token(Token = "0x40115F7")]
    [FieldOffset(Offset = "0x44")]
    public Vector3 Direction;

    [Token(Token = "0x40115F8")]
    [FieldOffset(Offset = "0x50")]
    public float InitialSpeed;

    [Token(Token = "0x40115F9")]
    [FieldOffset(Offset = "0x54")]
    public float Speed;

    [Token(Token = "0x40115FA")]
    [FieldOffset(Offset = "0x58")]
    public float DamageDegradationCoefficient;

    [Token(Token = "0x40115FB")]
    [FieldOffset(Offset = "0x5C")]
    public float Damage;

    [Token(Token = "0x40115FC")]
    [FieldOffset(Offset = "0x60")]
    public float PenetrationPower;

    [Token(Token = "0x40115FD")]
    [FieldOffset(Offset = "0x64")]
    public float BulletMassGram;

    [Token(Token = "0x40115FE")]
    [FieldOffset(Offset = "0x68")]
    public float BulletDiameterMilimeters;

    [Token(Token = "0x40115FF")]
    [FieldOffset(Offset = "0x6C")]
    public float PenetrationChance;

    [Token(Token = "0x4011600")]
    [FieldOffset(Offset = "0x70")]
    public float RicochetChance;

    [Token(Token = "0x4011601")]
    [FieldOffset(Offset = "0x74")]
    public float FragmentationChance;

    [Token(Token = "0x4011602")]
    [FieldOffset(Offset = "0x78")]
    public float DeviationChance;

    [Token(Token = "0x4011603")]
    [FieldOffset(Offset = "0x80")]
    public MongoID? BlockedBy;

    [Token(Token = "0x4011604")]
    [FieldOffset(Offset = "0xA0")]
    public bool DelayedDamage;

    [Token(Token = "0x4011605")]
    [FieldOffset(Offset = "0xA8")]
    public MongoID? DeflectedBy;

    [Token(Token = "0x4011606")]
    [FieldOffset(Offset = "0xC8")]
    public MongoID? HitArmorItemID;

    [Token(Token = "0x4011607")]
    [FieldOffset(Offset = "0xE8")]
    public int MinFragmentsCount;

    [Token(Token = "0x4011608")]
    [FieldOffset(Offset = "0xEC")]
    public int MaxFragmentsCount;

    [Token(Token = "0x4011609")]
    [FieldOffset(Offset = "0xF0")]
    public float TimeSinceShot;

    [Token(Token = "0x401160A")]
    [FieldOffset(Offset = "0xF4")]
    public Vector3 StartPosition;

    [Token(Token = "0x401160B")]
    [FieldOffset(Offset = "0x100")]
    public Vector3 StartVelocity;

    [Token(Token = "0x401160C")]
    [FieldOffset(Offset = "0x110")]
    public TrajectoryCalculator TrajectoryInfo;

    [Token(Token = "0x401160D")]
    [FieldOffset(Offset = "0x118")]
    private Vector3 _currentPosition;

    [Token(Token = "0x401160E")]
    [FieldOffset(Offset = "0x124")]
    private Vector3 _velocity;

    [Token(Token = "0x401160F")]
    [FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private float BallisticCoefficient__BackingField;

    [Token(Token = "0x4011610")]
    [FieldOffset(Offset = "0x138")]
    public BallisticCollider HittedBallisticCollider;

    [Token(Token = "0x4011611")]
    [FieldOffset(Offset = "0x140")]
    [CanBeNull]
    private BallisticCollider _defaultHitBody;

    [Token(Token = "0x4011612")]
    [FieldOffset(Offset = "0x148")]
    public IRandom Randoms;

    [Token(Token = "0x4011613")]
    [FieldOffset(Offset = "0x150")]
    private RaycastHit _hit;

    [Token(Token = "0x4011614")]
    [FieldOffset(Offset = "0x180")]
    public bool IsForwardHit;

    [Token(Token = "0x4011615")]
    [FieldOffset(Offset = "0x181")]
    public bool AvoidAdditionalDamage;

    [Token(Token = "0x4011616")]
    [FieldOffset(Offset = "0x184")]
    private float _hitCosDirectionToNormal;

    [Token(Token = "0x4011617")]
    [FieldOffset(Offset = "0x188")]
    public readonly List<Shot> Fragments;

    [Token(Token = "0x4011618")]
    [FieldOffset(Offset = "0x190")]
    public IObserverToPlayerBridge Player;

    [Token(Token = "0x4011619")]
    [FieldOffset(Offset = "0x198")]
    public int PlayerRaidId;

    [Token(Token = "0x401161A")]
    [FieldOffset(Offset = "0x1A0")]
    public Item Weapon;

    [Token(Token = "0x401161B")]
    [FieldOffset(Offset = "0x1A8")]
    public int FireIndex;

    [Token(Token = "0x401161C")]
    [FieldOffset(Offset = "0x1B0")]
    public Shot Parent;

    [Token(Token = "0x401161D")]
    [FieldOffset(Offset = "0x1B8")]
    private IPlayer _playerHitWhereCollidersIntersect;

    [Token(Token = "0x401161E")]
    [FieldOffset(Offset = "0x1C0")]
    private Func<RaycastHit, bool> _isHitIgnoredTest;

    [Token(Token = "0x401161F")]
    [FieldOffset(Offset = "0x1C8")]
    private readonly Collider[] _hitColliders;

    [Token(Token = "0x4011620")]
    [FieldOffset(Offset = "0x1D0")]
    public bool ShotProcessed;

    [Token(Token = "0x4011621")]
    [FieldOffset(Offset = "0x1D4")]
    public float A;

    [Token(Token = "0x4011622")]
    [FieldOffset(Offset = "0x1D8")]
    public float B;

    [Token(Token = "0x4011623")]
    [FieldOffset(Offset = "0x1DC")]
    public float C;

    [Token(Token = "0x4011624")]
    private const int POOL_SIZE = 200;

    [Token(Token = "0x4011625")]
    [FieldOffset(Offset = "0x0")]
    private static Stack<Shot> _poolOfShots;

    [Token(Token = "0x4011626")]
    [FieldOffset(Offset = "0x1E0")]
    private Vector3 _lastDeltaPositionVector3;

    [Token(Token = "0x4011627")]
    [FieldOffset(Offset = "0x8")]
    private static readonly List<BallisticCoefficientValues> G1;

    [Token(Token = "0x4011628")]
    [FieldOffset(Offset = "0x1EC")]
    public float TimeLeftSinceFrameStart;

    [Token(Token = "0x4011629")]
    [FieldOffset(Offset = "0x10")]
    private static RaycastHit[] _hits;

    [Token(Token = "0x1700367E")]
    public EBulletState BulletState
    {
        [Token(Token = "0x6014CC3")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014CC3 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BulletState__BackingField;
        }
        [Token(Token = "0x6014CC4")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014CC4 nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BulletState__BackingField = value;
        }
    }

    [Token(Token = "0x1700367F")]
    public Vector3 CurrentPosition
    {
        [Token(Token = "0x6014CC5")]
        [Address(RVA = "0x140A5E0", Offset = "0x1408FE0", VA = "0x18140A5E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CC5 token=0x6014CC5 RVA=0x140A5E0"); }
    }

    [Token(Token = "0x17003680")]
    public Vector3 CurrentDirection
    {
        [Token(Token = "0x6014CC6")]
        [Address(RVA = "0x140A600", Offset = "0x1409000", VA = "0x18140A600")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CC6 token=0x6014CC6 RVA=0x140A600"); }
    }

    [Token(Token = "0x17003681")]
    public Vector3 CurrentVelocity
    {
        [Token(Token = "0x6014CC7")]
        [Address(RVA = "0x140A700", Offset = "0x1409100", VA = "0x18140A700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CC7 token=0x6014CC7 RVA=0x140A700"); }
    }

    [Token(Token = "0x17003682")]
    public float VelocitySqrMagnitude
    {
        [Token(Token = "0x6014CC8")]
        [Address(RVA = "0x140A720", Offset = "0x1409120", VA = "0x18140A720")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CC8 token=0x6014CC8 RVA=0x140A720"); }
    }

    [Token(Token = "0x17003683")]
    public float BallisticCoefficient
    {
        [Token(Token = "0x6014CC9")]
        [Address(RVA = "0x140A750", Offset = "0x1409150", VA = "0x18140A750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014CC9 nativeRVA=0x140A750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BallisticCoefficient__BackingField;
        }
        [Token(Token = "0x6014CCA")]
        [Address(RVA = "0x140A760", Offset = "0x1409160", VA = "0x18140A760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014CCA nativeRVA=0x140A760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BallisticCoefficient__BackingField = value;
        }
    }

    [Token(Token = "0x17003684")]
    public float HitCosDirectionToNormal
    {
        [Token(Token = "0x6014CCB")]
        [Address(RVA = "0x10DD5F0", Offset = "0x10DBFF0", VA = "0x1810DD5F0")]
        get
        {
            // Reimplemented token=0x06014CCB nativeRVA=0x10DD5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hitCosDirectionToNormal;
        }
    }

    [Token(Token = "0x17003685")]
    public bool IsFirstFragment
    {
        [Token(Token = "0x6014CCC")]
        [Address(RVA = "0x140A770", Offset = "0x1409170", VA = "0x18140A770")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CCC token=0x6014CCC RVA=0x140A770"); }
    }

    [Token(Token = "0x17003686")]
    public virtual Vector3 HitPoint
    {
        [Token(Token = "0x6014CD8")]
        [Address(RVA = "0x140D250", Offset = "0x140BC50", VA = "0x18140D250", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CD8 token=0x6014CD8 RVA=0x140D250"); }
    }

    [Token(Token = "0x17003687")]
    public virtual Vector3 HitNormal
    {
        [Token(Token = "0x6014CD9")]
        [Address(RVA = "0x140D270", Offset = "0x140BC70", VA = "0x18140D270", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CD9 token=0x6014CD9 RVA=0x140D270"); }
    }

    [Token(Token = "0x17003688")]
    public virtual Collider HitCollider
    {
        [Token(Token = "0x6014CDA")]
        [Address(RVA = "0x140D290", Offset = "0x140BC90", VA = "0x18140D290", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CDA token=0x6014CDA RVA=0x140D290"); }
    }

    [Token(Token = "0x17003689")]
    public bool HasAchievedTarget
    {
        [Token(Token = "0x6014CDB")]
        [Address(RVA = "0x140D2A0", Offset = "0x140BCA0", VA = "0x18140D2A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CDB token=0x6014CDB RVA=0x140D2A0"); }
    }

    [Token(Token = "0x1700368A")]
    public float GetTimeSinceShot
    {
        [Token(Token = "0x6014CDC")]
        [Address(RVA = "0xFCDB50", Offset = "0xFCC550", VA = "0x180FCDB50")]
        get
        {
            // Reimplemented token=0x06014CDC nativeRVA=0xFCDB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.TimeSinceShot;
        }
    }

    [Token(Token = "0x1700368B")]
    public bool IsFlyingOutOfTime
    {
        [Token(Token = "0x6014CDD")]
        [Address(RVA = "0x140D370", Offset = "0x140BD70", VA = "0x18140D370")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CDD token=0x6014CDD RVA=0x140D370"); }
    }

    [Token(Token = "0x1700368C")]
    public bool IsShotFinished
    {
        [Token(Token = "0x6014CDE")]
        [Address(RVA = "0x140D380", Offset = "0x140BD80", VA = "0x18140D380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CDE token=0x6014CDE RVA=0x140D380"); }
    }

    [Token(Token = "0x1700368D")]
    public bool IsShotAndParentFinished
    {
        [Token(Token = "0x6014CDF")]
        [Address(RVA = "0x140D3C0", Offset = "0x140BDC0", VA = "0x18140D3C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CDF token=0x6014CDF RVA=0x140D3C0"); }
    }

    [Token(Token = "0x1700368E")]
    public bool AreAllFragmentsFinished
    {
        [Token(Token = "0x6014CE0")]
        [Address(RVA = "0x140D400", Offset = "0x140BE00", VA = "0x18140D400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CE0 token=0x6014CE0 RVA=0x140D400"); }
    }

    [Token(Token = "0x1700368F")]
    public float VelocityMagnitude
    {
        [Token(Token = "0x6014CE1")]
        [Address(RVA = "0x140D510", Offset = "0x140BF10", VA = "0x18140D510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CE1 token=0x6014CE1 RVA=0x140D510"); }
    }

    [Token(Token = "0x17003690")]
    public bool IsFirstHit
    {
        [Token(Token = "0x6014CE2")]
        [Address(RVA = "0x140D520", Offset = "0x140BF20", VA = "0x18140D520")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CE2 token=0x6014CE2 RVA=0x140D520"); }
    }

    [Token(Token = "0x6014CCD")]
    [Address(RVA = "0x140A780", Offset = "0x1409180", VA = "0x18140A780")]
    static Shot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CCD token=0x6014CCD RVA=0x140A780");
    }

    [Token(Token = "0x6014CCE")]
    [Address(RVA = "0x140B520", Offset = "0x1409F20", VA = "0x18140B520")]
    public static void Warmup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CCE token=0x6014CCE RVA=0x140B520");
    }

    [Token(Token = "0x6014CCF")]
    [Address(RVA = "0x140B5D0", Offset = "0x1409FD0", VA = "0x18140B5D0")]
    public static void FillPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CCF token=0x6014CCF RVA=0x140B5D0");
    }

    [Token(Token = "0x6014CD0")]
    [Address(RVA = "0x140B7F0", Offset = "0x140A1F0", VA = "0x18140B7F0")]
    private static Shot GetShotFromPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CD0 token=0x6014CD0 RVA=0x140B7F0");
    }

    [Token(Token = "0x6014CD1")]
    [Address(RVA = "0x140B9C0", Offset = "0x140A3C0", VA = "0x18140B9C0")]
    private static void ReturnShotToPool(Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CD1 token=0x6014CD1 RVA=0x140B9C0");
    }

    [Token(Token = "0x6014CD2")]
    [Address(RVA = "0x140BC80", Offset = "0x140A680", VA = "0x18140BC80")]
    private void PrepareToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CD2 token=0x6014CD2 RVA=0x140BC80");
    }

    [Token(Token = "0x6014CD3")]
    [Address(RVA = "0x140C050", Offset = "0x140AA50", VA = "0x18140C050")]
    public static Shot Create(
        Item ammo,
        int fragmentIndex,
        int seed,
        Vector3 origin,
        Vector3 direction,
        float initialSpeed,
        float speed,
        float bulletMassGram,
        float bulletDiameterMilimeters,
        float damage,
        float penetrationPower,
        float penetrationChance,
        float ricochetChance,
        float fragmentationChance,
        float deviationChance,
        int minFragmentsCount,
        int maxFragmentsCount,
        [CanBeNull] BallisticCollider defaultBallisticCollider,
        [CanBeNull] IRandom randoms,
        float ballisticCoefficient,
        Vector3 abc,
        int player,
        [CanBeNull] Item weapon,
        int fireIndex,
        [CanBeNull] Shot parent,
        bool delayedDamage = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CD3 token=0x6014CD3 RVA=0x140C050");
    }

    [Token(Token = "0x6014CD4")]
    [Address(RVA = "0x140C2C0", Offset = "0x140ACC0", VA = "0x18140C2C0")]
    public static void Release(Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CD4 token=0x6014CD4 RVA=0x140C2C0");
    }

    [Token(Token = "0x6014CD5")]
    [Address(RVA = "0x140C310", Offset = "0x140AD10", VA = "0x18140C310")]
    protected Shot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CD5 token=0x6014CD5 RVA=0x140C310");
    }

    [Token(Token = "0x6014CD6")]
    [Address(RVA = "0x140C6B0", Offset = "0x140B0B0", VA = "0x18140C6B0")]
    protected void Init(
        Item ammo,
        int fragmentIndex,
        int seed,
        Vector3 origin,
        Vector3 direction,
        float initialSpeed,
        float speed,
        float bulletMassKg,
        float bulletDiameterM,
        float damage,
        float penetrationPower,
        float penetrationChance,
        float ricochetChance,
        float fragmentationChance,
        float deviationChance,
        int minFragmentsCount,
        int maxFragmentsCount,
        [CanBeNull] BallisticCollider defaultBallisticCollider,
        [CanBeNull] IRandom randoms,
        float ballisticCoefficient,
        Vector3 abc,
        int playerRaidId,
        [CanBeNull] Item weapon,
        int fireIndex,
        [CanBeNull] Shot parent,
        bool delayedDamage
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CD6 token=0x6014CD6 RVA=0x140C6B0");
    }

    [Token(Token = "0x6014CD7")]
    [Address(RVA = "0x140D170", Offset = "0x140BB70", VA = "0x18140D170")]
    private bool IsPlayerNotAIWithGrenade(IObserverToPlayerBridge player, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CD7 token=0x6014CD7 RVA=0x140D170");
    }

    [Token(Token = "0x6014CE3")]
    [Address(RVA = "0x140D550", Offset = "0x140BF50", VA = "0x18140D550")]
    public void Tick(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CE3 token=0x6014CE3 RVA=0x140D550");
    }

    [Token(Token = "0x6014CE4")]
    [Address(RVA = "0x140D7A0", Offset = "0x140C1A0", VA = "0x18140D7A0")]
    private Vector3 GetDeviatedTrajectory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CE4 token=0x6014CE4 RVA=0x140D7A0");
    }

    [Token(Token = "0x6014CE5")]
    [Address(RVA = "0x140D930", Offset = "0x140C330", VA = "0x18140D930")]
    private void Update(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CE5 token=0x6014CE5 RVA=0x140D930");
    }

    [Token(Token = "0x6014CE6")]
    [Address(RVA = "0x140DB40", Offset = "0x140C540", VA = "0x18140DB40")]
    private void HandleCollision(float deltaTime, Vector3 prevVector3, Vector3 prevVelocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CE6 token=0x6014CE6 RVA=0x140DB40");
    }

    [Token(Token = "0x6014CE7")]
    [Address(RVA = "0x140E230", Offset = "0x140CC30", VA = "0x18140E230")]
    private void AvoidAdditionalDamageWhereCollidersIntersect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CE7 token=0x6014CE7 RVA=0x140E230");
    }

    [Token(Token = "0x6014CE8")]
    [Address(RVA = "0x140E390", Offset = "0x140CD90", VA = "0x18140E390")]
    private static bool IsParentHasSameBodyPart(Shot shot, Shot parent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CE8 token=0x6014CE8 RVA=0x140E390");
    }

    [Token(Token = "0x6014CE9")]
    [Address(RVA = "0x140E600", Offset = "0x140D000", VA = "0x18140E600")]
    private static bool IsArmorPlateTheSame(ArmorPlateCollider one, ArmorPlateCollider other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CE9 token=0x6014CE9 RVA=0x140E600");
    }

    [Token(Token = "0x6014CEA")]
    [Address(RVA = "0x140E640", Offset = "0x140D040", VA = "0x18140E640")]
    private bool IsShotDeflectedByHeavyArmor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CEA token=0x6014CEA RVA=0x140E640");
    }

    [Token(Token = "0x6014CEB")]
    [Address(RVA = "0x140E940", Offset = "0x140D340", VA = "0x18140E940")]
    private void CreateFragments()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CEB token=0x6014CEB RVA=0x140E940");
    }

    [Token(Token = "0x6014CEC")]
    [Address(RVA = "0x140ED40", Offset = "0x140D740", VA = "0x18140ED40")]
    private static void ApplyPenetratedDegradation(BallisticCollider parentBallisticCollider, bool isForwardHit, Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CEC token=0x6014CEC RVA=0x140ED40");
    }

    [Token(Token = "0x6014CED")]
    [Address(RVA = "0x140EE40", Offset = "0x140D840", VA = "0x18140EE40")]
    private bool CheckTrajectoryDeviationChance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CED token=0x6014CED RVA=0x140EE40");
    }

    [Token(Token = "0x6014CEE")]
    [Address(RVA = "0x140EED0", Offset = "0x140D8D0", VA = "0x18140EED0")]
    private bool IsBulletFragmented()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CEE token=0x6014CEE RVA=0x140EED0");
    }

    [Token(Token = "0x6014CEF")]
    [Address(RVA = "0x140EF90", Offset = "0x140D990", VA = "0x18140EF90")]
    private bool IsBulletDeviated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CEF token=0x6014CEF RVA=0x140EF90");
    }

    [Token(Token = "0x6014CF0")]
    [Address(RVA = "0x140EFA0", Offset = "0x140D9A0", VA = "0x18140EFA0")]
    private bool IsTargetPenetrated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CF0 token=0x6014CF0 RVA=0x140EFA0");
    }

    [Token(Token = "0x6014CF1")]
    [Address(RVA = "0x140F060", Offset = "0x140DA60", VA = "0x18140F060")]
    private bool IsRicocheted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CF1 token=0x6014CF1 RVA=0x140F060");
    }

    [Token(Token = "0x6014CF2")]
    [Address(RVA = "0x140F250", Offset = "0x140DC50", VA = "0x18140F250")]
    private static int GetRicochetCount(Shot shot, int count = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CF2 token=0x6014CF2 RVA=0x140F250");
    }

    [Token(Token = "0x6014CF3")]
    [Address(RVA = "0x140F2F0", Offset = "0x140DCF0", VA = "0x18140F2F0")]
    private bool CheckCollision(Vector3 prevPosition, Vector3 nextPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CF3 token=0x6014CF3 RVA=0x140F2F0");
    }

    [Token(Token = "0x6014CF4")]
    [Address(RVA = "0x140F5E0", Offset = "0x140DFE0", VA = "0x18140F5E0")]
    private bool CheckCollisionForSpirit(Vector3 prevPosition, Vector3 nextPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CF4 token=0x6014CF4 RVA=0x140F5E0");
    }

    [Token(Token = "0x6014CF5")]
    [Address(RVA = "0x140F7E0", Offset = "0x140E1E0", VA = "0x18140F7E0")]
    public static bool LinecastInBothSides(
        Vector3 start,
        Vector3 end,
        out RaycastHit bestHit,
        out bool isForwardHit,
        LayerMask forwardLayerMask,
        LayerMask backwardLayerMask,
        Func<RaycastHit, bool> isHitIgnoredTest
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CF5 token=0x6014CF5 RVA=0x140F7E0");
    }

    [Token(Token = "0x6014CF6")]
    [Address(RVA = "0x140F900", Offset = "0x140E300", VA = "0x18140F900")]
    public static bool IsHitIgnored(IObserverToPlayerBridge player, RaycastHit hit, bool isFirstFragment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CF6 token=0x6014CF6 RVA=0x140F900");
    }

    [Token(Token = "0x6014CF7")]
    [Address(RVA = "0x140FB90", Offset = "0x140E590", VA = "0x18140FB90")]
    private bool CheckCollision(
        Vector3 prevPosition,
        Vector3 nextPosition,
        LayerMask forwardLayerMask,
        LayerMask backwardLayerMask,
        Func<RaycastHit, bool> isHitIgnoredTest
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CF7 token=0x6014CF7 RVA=0x140FB90");
    }

    [Token(Token = "0x6014CF8")]
    [Address(RVA = "0x140FCE0", Offset = "0x140E6E0", VA = "0x18140FCE0")]
    private bool IsHitIgnored(RaycastHit hit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CF8 token=0x6014CF8 RVA=0x140FCE0");
    }

    [Token(Token = "0x6014CF9")]
    [Address(RVA = "0x140FDC0", Offset = "0x140E7C0", VA = "0x18140FDC0")]
    private bool IsIgnoreSameCollider(RaycastHit hit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CF9 token=0x6014CF9 RVA=0x140FDC0");
    }

    [Token(Token = "0x6014CFA")]
    [Address(RVA = "0x1410080", Offset = "0x140EA80", VA = "0x181410080")]
    public static bool TryGetBallisticCollider(RaycastHit hit, out BaseBallistic ballisticCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CFA token=0x6014CFA RVA=0x1410080");
    }

    [Token(Token = "0x6014CFB")]
    [Address(RVA = "0x1410310", Offset = "0x140ED10", VA = "0x181410310")]
    private PlayerSpirit CheckCollisionWithSpirit(Vector3 prevPosition, Vector3 nextPosition, LayerMask layerMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CFB token=0x6014CFB RVA=0x1410310");
    }

    [Token(Token = "0x6014CFC")]
    [Address(RVA = "0x14107C0", Offset = "0x140F1C0", VA = "0x1814107C0")]
    private void UpdateBulletPosition(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CFC token=0x6014CFC RVA=0x14107C0");
    }

    [Token(Token = "0x6014CFD")]
    [Address(RVA = "0x1410900", Offset = "0x140F300", VA = "0x181410900")]
    public static float CalculateG1DragCoefficient(float velocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CFD token=0x6014CFD RVA=0x1410900");
    }

    [Token(Token = "0x6014CFE")]
    [Address(RVA = "0x1410B40", Offset = "0x140F540", VA = "0x181410B40")]
    public static void FormTrajectory(
        Vector3 zeroPosition,
        Vector3 zeroVelocity,
        float bulletMassGram,
        float bulletDiameterMilimeters,
        float ballisticCoefficient,
        out TrajectoryCalculator trajectoryInfo
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CFE token=0x6014CFE RVA=0x1410B40");
    }

    [Token(Token = "0x6014CFF")]
    [Address(RVA = "0x1410CC0", Offset = "0x140F6C0", VA = "0x181410CC0")]
    public static void PredictedTrajectoryCalculation(
        out Vector3 currentPosition,
        out Vector3 velocity,
        TrajectoryCalculator trajectoryInfo,
        float time
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014CFF token=0x6014CFF RVA=0x1410CC0");
    }

    [Token(Token = "0x6014D00")]
    [Address(RVA = "0x1411170", Offset = "0x140FB70", VA = "0x181411170")]
    public static void CalculateStartVelocity(float currentPosition, float startPosition, out float startVelocity, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D00 token=0x6014D00 RVA=0x1411170");
    }

    [Token(Token = "0x6014D01")]
    [Address(RVA = "0x1411290", Offset = "0x140FC90", VA = "0x181411290")]
    public static float TimeToZeroLevel(float startVelocity, float speedRetardation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D01 token=0x6014D01 RVA=0x1411290");
    }

    [Token(Token = "0x6014D02")]
    [Address(RVA = "0x14113A0", Offset = "0x140FDA0", VA = "0x1814113A0")]
    public static float TimeToLevel(float deltaHeight, float startVelocity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D02 token=0x6014D02 RVA=0x14113A0");
    }

    [Token(Token = "0x6014D03")]
    [Address(RVA = "0x14115F0", Offset = "0x140FFF0", VA = "0x1814115F0")]
    public static Tuple<float, float> SquareRoots(float a, float b, float c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D03 token=0x6014D03 RVA=0x14115F0");
    }

    [Token(Token = "0x6014D04")]
    [Address(RVA = "0x14116F0", Offset = "0x14100F0", VA = "0x1814116F0")]
    public void DrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D04 token=0x6014D04 RVA=0x14116F0");
    }

    [Token(Token = "0x6014D05")]
    [Address(RVA = "0x14118C0", Offset = "0x14102C0", VA = "0x1814118C0")]
    private void CreateBulletFragments()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D05 token=0x6014D05 RVA=0x14118C0");
    }

    [Token(Token = "0x6014D06")]
    [Address(RVA = "0x1412200", Offset = "0x1410C00", VA = "0x181412200")]
    private void CreateRicochetedFragment(bool isHeavyArmorRicochet = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D06 token=0x6014D06 RVA=0x1412200");
    }

    [Token(Token = "0x6014D07")]
    [Address(RVA = "0x1412930", Offset = "0x1411330", VA = "0x181412930")]
    private void CreateDeviatedFragment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D07 token=0x6014D07 RVA=0x1412930");
    }

    [Token(Token = "0x6014D08")]
    [Address(RVA = "0x14132F0", Offset = "0x1411CF0", VA = "0x1814132F0")]
    public int GetAllFragmentsRecursively(Shot[] shots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D08 token=0x6014D08 RVA=0x14132F0");
    }

    [Token(Token = "0x6014D09")]
    [Address(RVA = "0x1413470", Offset = "0x1411E70", VA = "0x181413470")]
    public void AddClientHitPosition(PlayerHitInfo playerHitInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D09 token=0x6014D09 RVA=0x1413470");
    }
}
