// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200060B")]
public class UnderbarrelLauncherBotAiming : IBotAiming
{
    [Token(Token = "0x400213B")]
    private const float MAX_ANGLE = 60f;

    [Token(Token = "0x400213C")]
    private const float OFFSET_DIST = 0.4f;

    [Token(Token = "0x400213D")]
    private const float SIT_HEIGHT = 0.9f;

    [Token(Token = "0x400213E")]
    private const float sqrMaxDist = 2.25f;

    [Token(Token = "0x400213F")]
    private const float STANDART_HEIGHT = 1.5f;

    [Token(Token = "0x4002140")]
    [FieldOffset(Offset = "0x10")]
    public bool CanChangePart;

    [Token(Token = "0x4002141")]
    [FieldOffset(Offset = "0x11")]
    private bool _aimingOnWay;

    [Token(Token = "0x4002142")]
    [FieldOffset(Offset = "0x14")]
    private float _curBetterAimTime;

    [Token(Token = "0x4002143")]
    [FieldOffset(Offset = "0x18")]
    private float _diffBetweenTrg;

    [Token(Token = "0x4002144")]
    [FieldOffset(Offset = "0x1C")]
    private float _endAimTime;

    [Token(Token = "0x4002145")]
    [FieldOffset(Offset = "0x20")]
    private Vector3 _endLookDir;

    [Token(Token = "0x4002146")]
    [FieldOffset(Offset = "0x2C")]
    private Vector3 _endTargetPoint;

    [Token(Token = "0x4002147")]
    [FieldOffset(Offset = "0x38")]
    private bool _lastFrameMove;

    [Token(Token = "0x4002148")]
    [FieldOffset(Offset = "0x3C")]
    private float _lastFrameMoveDelta;

    [Token(Token = "0x4002149")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _lastlookDir;

    [Token(Token = "0x400214A")]
    [FieldOffset(Offset = "0x4C")]
    private float _lastOffsetCalcTime;

    [Token(Token = "0x400214B")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _lastRoot;

    [Token(Token = "0x400214C")]
    [FieldOffset(Offset = "0x60")]
    private readonly BifacialTransform _myWeapon;

    [Token(Token = "0x400214D")]
    [FieldOffset(Offset = "0x68")]
    private float _nextAimingDelay;

    [Token(Token = "0x400214E")]
    [FieldOffset(Offset = "0x6C")]
    private bool _nextShootRecalc;

    [Token(Token = "0x400214F")]
    [FieldOffset(Offset = "0x70")]
    private int _nextShotMissCount;

    [Token(Token = "0x4002150")]
    [FieldOffset(Offset = "0x74")]
    private Vector3 _offsetStandart;

    [Token(Token = "0x4002151")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 _offsetBadShoots;

    [Token(Token = "0x4002152")]
    [FieldOffset(Offset = "0x90")]
    private readonly BotOwner _owner;

    [Token(Token = "0x4002153")]
    [FieldOffset(Offset = "0x98")]
    private float _hardAimRollTime;

    [Token(Token = "0x4002154")]
    [FieldOffset(Offset = "0x9C")]
    private bool _hardAimCachedRollResult;

    [Token(Token = "0x4002155")]
    [FieldOffset(Offset = "0xA0")]
    private float _panicEndTime;

    [Token(Token = "0x4002156")]
    [FieldOffset(Offset = "0xA8")]
    private readonly BotSettings _settings;

    [Token(Token = "0x4002157")]
    [FieldOffset(Offset = "0xB0")]
    private int _shootWithNoRecalc;

    [Token(Token = "0x4002158")]
    [FieldOffset(Offset = "0xB4")]
    private Vector3 _startLookDir;

    [Token(Token = "0x4002159")]
    [FieldOffset(Offset = "0xC0")]
    private AimStatus _status;

    [Token(Token = "0x400215A")]
    [FieldOffset(Offset = "0xC4")]
    private float _timeCoef;

    [Token(Token = "0x400215B")]
    [FieldOffset(Offset = "0xC8")]
    private readonly AimingAffection affection;

    [Token(Token = "0x400215C")]
    [FieldOffset(Offset = "0xD0")]
    private int changePartTimes;

    [Token(Token = "0x400215D")]
    [FieldOffset(Offset = "0xD4")]
    private int _nextTriggersToRecalc;

    [Token(Token = "0x400215E")]
    [FieldOffset(Offset = "0xD8")]
    private int _calculatedBadShoots;

    [Token(Token = "0x400215F")]
    [FieldOffset(Offset = "0xDC")]
    private BotAimTarget _aimTarget;

    [Token(Token = "0x4002160")]
    [FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private Action<Vector3> m_OnSettingsTarget;

    [Token(Token = "0x4002161")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private float LastSpreadCount__BackingField;

    [Token(Token = "0x4002162")]
    [FieldOffset(Offset = "0xFC")]
    [CompilerGenerated]
    private float LastAimTime__BackingField;

    [Token(Token = "0x4002163")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private bool HardAim__BackingField;

    [Token(Token = "0x4002164")]
    [FieldOffset(Offset = "0x108")]
    public BotUnderbarrelLauncherAimingSettings AimingSettings;

    [Token(Token = "0x4002165")]
    [FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private bool AlwaysTurnOnLight__BackingField;

    [Token(Token = "0x4002166")]
    [FieldOffset(Offset = "0x114")]
    [CompilerGenerated]
    private Vector3 RealTargetPoint__BackingField;

    [Token(Token = "0x4002167")]
    [FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private float LastDist2Target__BackingField;

    [Token(Token = "0x170007AA")]
    public float LastSpreadCount
    {
        [Token(Token = "0x6002E7D")]
        [Address(RVA = "0xE20260", Offset = "0xE1EC60", VA = "0x180E20260")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002E7D nativeRVA=0xE20260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastSpreadCount__BackingField;
        }
        [Token(Token = "0x6002E7E")]
        [Address(RVA = "0xE20270", Offset = "0xE1EC70", VA = "0x180E20270")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002E7E nativeRVA=0xE20270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastSpreadCount__BackingField = value;
        }
    }

    [Token(Token = "0x170007AB")]
    public float LastAimTime
    {
        [Token(Token = "0x6002E7F")]
        [Address(RVA = "0x776870", Offset = "0x775270", VA = "0x180776870")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002E7F nativeRVA=0x776870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastAimTime__BackingField;
        }
        [Token(Token = "0x6002E80")]
        [Address(RVA = "0x77E260", Offset = "0x77CC60", VA = "0x18077E260")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002E80 nativeRVA=0x77E260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastAimTime__BackingField = value;
        }
    }

    [Token(Token = "0x170007AC")]
    public bool HardAim
    {
        [Token(Token = "0x6002E81")]
        [Address(RVA = "0x1B88240", Offset = "0x1B86C40", VA = "0x181B88240", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002E81 nativeRVA=0x1B88240.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HardAim__BackingField;
        }
        [Token(Token = "0x6002E82")]
        [Address(RVA = "0x1B88250", Offset = "0x1B86C50", VA = "0x181B88250")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002E82 nativeRVA=0x1B88250.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HardAim__BackingField = value;
        }
    }

    [Token(Token = "0x170007AD")]
    public BotAimTarget AimTarget
    {
        [Token(Token = "0x6002E83")]
        [Address(RVA = "0x1B88260", Offset = "0x1B86C60", VA = "0x181B88260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E83 token=0x6002E83 RVA=0x1B88260"); }
    }

    [Token(Token = "0x170007AE")]
    private bool IsPanic
    {
        [Token(Token = "0x6002E84")]
        [Address(RVA = "0x1B88280", Offset = "0x1B86C80", VA = "0x181B88280")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E84 token=0x6002E84 RVA=0x1B88280"); }
    }

    [Token(Token = "0x170007AF")]
    public AimStatus Status
    {
        [Token(Token = "0x6002E86")]
        [Address(RVA = "0x7299B0", Offset = "0x7283B0", VA = "0x1807299B0")]
        get
        {
            // Reimplemented token=0x06002E86 nativeRVA=0x7299B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._status;
        }
        [Token(Token = "0x6002E85")]
        [Address(RVA = "0x1B921F0", Offset = "0x1B90BF0", VA = "0x181B921F0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E85 token=0x6002E85 RVA=0x1B921F0"); }
    }

    [Token(Token = "0x170007B0")]
    public Vector3 EndTargetPoint
    {
        [Token(Token = "0x6002E87")]
        [Address(RVA = "0xE3D2E0", Offset = "0xE3BCE0", VA = "0x180E3D2E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E87 token=0x6002E87 RVA=0xE3D2E0"); }
        [Token(Token = "0x6002E88")]
        [Address(RVA = "0x1B92610", Offset = "0x1B91010", VA = "0x181B92610")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E88 token=0x6002E88 RVA=0x1B92610"); }
    }

    [Token(Token = "0x170007B1")]
    public bool IsReady
    {
        [Token(Token = "0x6002E89")]
        [Address(RVA = "0x1B88720", Offset = "0x1B87120", VA = "0x181B88720", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E89 token=0x6002E89 RVA=0x1B88720"); }
    }

    [Token(Token = "0x170007B2")]
    public bool AlwaysTurnOnLight
    {
        [Token(Token = "0x6002E8A")]
        [Address(RVA = "0x1B88730", Offset = "0x1B87130", VA = "0x181B88730", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002E8A nativeRVA=0x1B88730.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AlwaysTurnOnLight__BackingField;
        }
        [Token(Token = "0x6002E8B")]
        [Address(RVA = "0x1B88740", Offset = "0x1B87140", VA = "0x181B88740")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002E8B nativeRVA=0x1B88740.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AlwaysTurnOnLight__BackingField = value;
        }
    }

    [Token(Token = "0x170007B3")]
    public Vector3 RealTargetPoint
    {
        [Token(Token = "0x6002E8C")]
        [Address(RVA = "0x1B88750", Offset = "0x1B87150", VA = "0x181B88750", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E8C token=0x6002E8C RVA=0x1B88750"); }
        [Token(Token = "0x6002E8D")]
        [Address(RVA = "0x1B88770", Offset = "0x1B87170", VA = "0x181B88770")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E8D token=0x6002E8D RVA=0x1B88770"); }
    }

    [Token(Token = "0x170007B4")]
    public float LastDist2Target
    {
        [Token(Token = "0x6002E8E")]
        [Address(RVA = "0x1B88790", Offset = "0x1B87190", VA = "0x181B88790", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002E8E nativeRVA=0x1B88790.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastDist2Target__BackingField;
        }
        [Token(Token = "0x6002E8F")]
        [Address(RVA = "0x1B887A0", Offset = "0x1B871A0", VA = "0x181B887A0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002E8F nativeRVA=0x1B887A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastDist2Target__BackingField = value;
        }
    }

    [Token(Token = "0x14000069")]
    public event Action<Vector3> OnSettingsTarget
    {
        [Token(Token = "0x6002E7B")]
        [Address(RVA = "0x1B91FB0", Offset = "0x1B909B0", VA = "0x181B91FB0", Slot = "29")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E7B token=0x6002E7B RVA=0x1B91FB0"); }
        [Token(Token = "0x6002E7C")]
        [Address(RVA = "0x1B920D0", Offset = "0x1B90AD0", VA = "0x181B920D0", Slot = "30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E7C token=0x6002E7C RVA=0x1B920D0"); }
    }

    [Token(Token = "0x6002E90")]
    [Address(RVA = "0x1B92630", Offset = "0x1B91030", VA = "0x181B92630")]
    public UnderbarrelLauncherBotAiming(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E90 token=0x6002E90 RVA=0x1B92630");
    }

    [Token(Token = "0x6002E91")]
    [Address(RVA = "0x1B92880", Offset = "0x1B91280", VA = "0x181B92880", Slot = "16")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E91 token=0x6002E91 RVA=0x1B92880");
    }

    [Token(Token = "0x6002E92")]
    [Address(RVA = "0x1B92A70", Offset = "0x1B91470", VA = "0x181B92A70", Slot = "17")]
    public void GetHit(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E92 token=0x6002E92 RVA=0x1B92A70");
    }

    [Token(Token = "0x6002E93")]
    [Address(RVA = "0x1B88D20", Offset = "0x1B87720", VA = "0x181B88D20", Slot = "18")]
    public void DrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E93 token=0x6002E93 RVA=0x1B88D20");
    }

    [Token(Token = "0x6002E94")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E94 token=0x6002E94 RVA=0x6C2000");
    }

    [Token(Token = "0x6002E95")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    public void RotateX(float angToRotate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E95 token=0x6002E95 RVA=0x6C2000");
    }

    [Token(Token = "0x6002E96")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    public void RotateY(float deltaAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E96 token=0x6002E96 RVA=0x6C2000");
    }

    [Token(Token = "0x6002E97")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public void SetWeapon(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E97 token=0x6002E97 RVA=0x6C2000");
    }

    [Token(Token = "0x6002E98")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    public void SetTracers(bool isTracers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E98 token=0x6002E98 RVA=0x6C2000");
    }

    [Token(Token = "0x6002E99")]
    [Address(RVA = "0x1B92B60", Offset = "0x1B91560", VA = "0x181B92B60", Slot = "10")]
    public void LoseTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E99 token=0x6002E99 RVA=0x1B92B60");
    }

    [Token(Token = "0x6002E9A")]
    [Address(RVA = "0x1B92BF0", Offset = "0x1B915F0", VA = "0x181B92BF0", Slot = "11")]
    public void SetTarget(BotAimTarget trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E9A token=0x6002E9A RVA=0x1B92BF0");
    }

    [Token(Token = "0x6002E9B")]
    [Address(RVA = "0x1B89090", Offset = "0x1B87A90", VA = "0x181B89090", Slot = "12")]
    public void SetNextAimingDelay(float nextAimingDelay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E9B token=0x6002E9B RVA=0x1B89090");
    }

    [Token(Token = "0x6002E9C")]
    [Address(RVA = "0x1B92D00", Offset = "0x1B91700", VA = "0x181B92D00", Slot = "14")]
    public void ShootDone(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E9C token=0x6002E9C RVA=0x1B92D00");
    }

    [Token(Token = "0x6002E9D")]
    [Address(RVA = "0x1B930E0", Offset = "0x1B91AE0", VA = "0x181B930E0", Slot = "15")]
    public void NodeUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E9D token=0x6002E9D RVA=0x1B930E0");
    }

    [Token(Token = "0x6002E9E")]
    [Address(RVA = "0x1B93310", Offset = "0x1B91D10", VA = "0x181B93310")]
    public void Panic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E9E token=0x6002E9E RVA=0x1B93310");
    }

    [Token(Token = "0x6002E9F")]
    [Address(RVA = "0x1B89720", Offset = "0x1B88120", VA = "0x181B89720", Slot = "26")]
    public void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002E9F token=0x6002E9F RVA=0x1B89720");
    }

    [Token(Token = "0x6002EA0")]
    [Address(RVA = "0x1B93380", Offset = "0x1B91D80", VA = "0x181B93380", Slot = "27")]
    public void DebugDraw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EA0 token=0x6002EA0 RVA=0x1B93380");
    }

    [Token(Token = "0x6002EA1")]
    [Address(RVA = "0x1B93650", Offset = "0x1B92050", VA = "0x181B93650", Slot = "24")]
    public void Move(float speed = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EA1 token=0x6002EA1 RVA=0x1B93650");
    }

    [Token(Token = "0x6002EA2")]
    [Address(RVA = "0xFCDD50", Offset = "0xFCC750", VA = "0x180FCDD50", Slot = "25")]
    public void NextShotMiss(int missCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EA2 token=0x6002EA2 RVA=0xFCDD50");
    }

    [Token(Token = "0x6002EA3")]
    [Address(RVA = "0x1B936F0", Offset = "0x1B920F0", VA = "0x181B936F0", Slot = "13")]
    public void TriggerPressedDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EA3 token=0x6002EA3 RVA=0x1B936F0");
    }

    [Token(Token = "0x6002EA4")]
    [Address(RVA = "0x1B89C30", Offset = "0x1B88630", VA = "0x181B89C30")]
    public float GetCurRadius()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EA4 token=0x6002EA4 RVA=0x1B89C30");
    }

    [Token(Token = "0x6002EA5")]
    [Address(RVA = "0x1B93790", Offset = "0x1B92190", VA = "0x181B93790", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EA5 token=0x6002EA5 RVA=0x1B93790");
    }

    [Token(Token = "0x6002EA6")]
    [Address(RVA = "0x1B938B0", Offset = "0x1B922B0", VA = "0x181B938B0")]
    private bool HardAimChance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EA6 token=0x6002EA6 RVA=0x1B938B0");
    }

    [Token(Token = "0x6002EA7")]
    [Address(RVA = "0x1B93A50", Offset = "0x1B92450", VA = "0x181B93A50")]
    private bool IsShooting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EA7 token=0x6002EA7 RVA=0x1B93A50");
    }

    [Token(Token = "0x6002EA8")]
    [Address(RVA = "0x1B93B60", Offset = "0x1B92560", VA = "0x181B93B60")]
    private void UpdateLookDir()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EA8 token=0x6002EA8 RVA=0x1B93B60");
    }

    [Token(Token = "0x6002EA9")]
    [Address(RVA = "0x1B8A3F0", Offset = "0x1B88DF0", VA = "0x181B8A3F0")]
    private float SDistHorizontal(Vector3 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EA9 token=0x6002EA9 RVA=0x1B8A3F0");
    }

    [Token(Token = "0x6002EAA")]
    [Address(RVA = "0x1B93F30", Offset = "0x1B92930", VA = "0x181B93F30")]
    private void CheckDistAndRecalc(BotAimTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EAA token=0x6002EAA RVA=0x1B93F30");
    }

    [Token(Token = "0x6002EAB")]
    [Address(RVA = "0x1B941C0", Offset = "0x1B92BC0", VA = "0x181B941C0")]
    private void RecalcTarget(BotAimTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EAB token=0x6002EAB RVA=0x1B941C0");
    }

    [Token(Token = "0x6002EAC")]
    [Address(RVA = "0x1B942B0", Offset = "0x1B92CB0", VA = "0x181B942B0")]
    private void RecalcOffset(bool withTimeRecalc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EAC token=0x6002EAC RVA=0x1B942B0");
    }

    [Token(Token = "0x6002EAD")]
    [Address(RVA = "0x1B944D0", Offset = "0x1B92ED0", VA = "0x181B944D0")]
    private float CalcTimeShoot(float dist, float ang)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EAD token=0x6002EAD RVA=0x1B944D0");
    }

    [Token(Token = "0x6002EAE")]
    [Address(RVA = "0x1B947C0", Offset = "0x1B931C0", VA = "0x181B947C0")]
    private float GetSpeadByDist(float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EAE token=0x6002EAE RVA=0x1B947C0");
    }

    [Token(Token = "0x6002EAF")]
    [Address(RVA = "0x1B948E0", Offset = "0x1B932E0", VA = "0x181B948E0")]
    private Vector3 CalcTargetOffset(float dist, float angCoef, float additionCoef = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EAF token=0x6002EAF RVA=0x1B948E0");
    }

    [Token(Token = "0x6002EB0")]
    [Address(RVA = "0x1B95120", Offset = "0x1B93B20", VA = "0x181B95120")]
    private int CalcBadShootsCount(float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EB0 token=0x6002EB0 RVA=0x1B95120");
    }

    [Token(Token = "0x6002EB1")]
    [Address(RVA = "0x1B8B740", Offset = "0x1B8A140", VA = "0x181B8B740")]
    private void LookTo(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EB1 token=0x6002EB1 RVA=0x1B8B740");
    }

    [Token(Token = "0x6002EB2")]
    [Address(RVA = "0x1B95180", Offset = "0x1B93B80", VA = "0x181B95180")]
    private void UpdateTarget(BotAimTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EB2 token=0x6002EB2 RVA=0x1B95180");
    }

    [Token(Token = "0x6002EB3")]
    [Address(RVA = "0x1B95230", Offset = "0x1B93C30", VA = "0x181B95230")]
    private void UpdateEndTargetPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EB3 token=0x6002EB3 RVA=0x1B95230");
    }

    [Token(Token = "0x6002EB4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "28")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EB4 token=0x6002EB4 RVA=0x6C2000");
    }
}
