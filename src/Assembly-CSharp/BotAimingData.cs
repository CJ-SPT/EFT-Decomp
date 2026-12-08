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

[Token(Token = "0x2000604")]
public class BotAimingData : IBotAiming
{
    [Token(Token = "0x40020D5")]
    private const float MAX_ANGLE = 60f;

    [Token(Token = "0x40020D6")]
    private const float OFFSET_DIST = 0.4f;

    [Token(Token = "0x40020D7")]
    private const float SIT_HEIGHT = 0.9f;

    [Token(Token = "0x40020D8")]
    private const float sqrMaxDist = 2.25f;

    [Token(Token = "0x40020D9")]
    private const float STANDART_HEIGHT = 1.5f;

    [Token(Token = "0x40020DA")]
    [FieldOffset(Offset = "0x10")]
    public bool CanChangePart;

    [Token(Token = "0x40020DB")]
    [FieldOffset(Offset = "0x11")]
    private bool _aimingOnWay;

    [Token(Token = "0x40020DC")]
    [FieldOffset(Offset = "0x14")]
    private float _curBetterAimTime;

    [Token(Token = "0x40020DD")]
    [FieldOffset(Offset = "0x18")]
    private float _diffBetweenTrg;

    [Token(Token = "0x40020DE")]
    [FieldOffset(Offset = "0x1C")]
    private float _endAimTime;

    [Token(Token = "0x40020DF")]
    [FieldOffset(Offset = "0x20")]
    private Vector3 _endLookDir;

    [Token(Token = "0x40020E0")]
    [FieldOffset(Offset = "0x2C")]
    private Vector3 _endTargetPoint;

    [Token(Token = "0x40020E1")]
    [FieldOffset(Offset = "0x38")]
    private bool _lastFrameMove;

    [Token(Token = "0x40020E2")]
    [FieldOffset(Offset = "0x3C")]
    private float _lastFrameMoveDelta;

    [Token(Token = "0x40020E3")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _lastlookDir;

    [Token(Token = "0x40020E4")]
    [FieldOffset(Offset = "0x4C")]
    private float _lastOffsetCalcTime;

    [Token(Token = "0x40020E5")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _lastRoot;

    [Token(Token = "0x40020E6")]
    [FieldOffset(Offset = "0x60")]
    private readonly BifacialTransform _myWeapon;

    [Token(Token = "0x40020E7")]
    [FieldOffset(Offset = "0x68")]
    private float _nextAimingDelay;

    [Token(Token = "0x40020E8")]
    [FieldOffset(Offset = "0x6C")]
    private bool _nextShootRecalc;

    [Token(Token = "0x40020E9")]
    [FieldOffset(Offset = "0x70")]
    private int _nextShotMissCount;

    [Token(Token = "0x40020EA")]
    [FieldOffset(Offset = "0x74")]
    private Vector3 _offsetStandart;

    [Token(Token = "0x40020EB")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 _offsetBadShoots;

    [Token(Token = "0x40020EC")]
    [FieldOffset(Offset = "0x90")]
    private readonly BotOwner _owner;

    [Token(Token = "0x40020ED")]
    [FieldOffset(Offset = "0x98")]
    private float _hardAimRollTime;

    [Token(Token = "0x40020EE")]
    [FieldOffset(Offset = "0x9C")]
    private bool _hardAimCachedRollResult;

    [Token(Token = "0x40020EF")]
    [FieldOffset(Offset = "0xA0")]
    private float _panicEndTime;

    [Token(Token = "0x40020F0")]
    [FieldOffset(Offset = "0xA8")]
    private readonly BotSettings _settings;

    [Token(Token = "0x40020F1")]
    [FieldOffset(Offset = "0xB0")]
    private int _shootWithNoRecalc;

    [Token(Token = "0x40020F2")]
    [FieldOffset(Offset = "0xB4")]
    private Vector3 _startLookDir;

    [Token(Token = "0x40020F3")]
    [FieldOffset(Offset = "0xC0")]
    private AimStatus _status;

    [Token(Token = "0x40020F4")]
    [FieldOffset(Offset = "0xC4")]
    private float _timeCoef;

    [Token(Token = "0x40020F5")]
    [FieldOffset(Offset = "0xC8")]
    private readonly AimingAffection affection;

    [Token(Token = "0x40020F6")]
    [FieldOffset(Offset = "0xD0")]
    private int changePartTimes;

    [Token(Token = "0x40020F7")]
    [FieldOffset(Offset = "0xD4")]
    private int _nextTriggersToRecalc;

    [Token(Token = "0x40020F8")]
    [FieldOffset(Offset = "0xD8")]
    private int _calculatedBadShoots;

    [Token(Token = "0x40020F9")]
    [FieldOffset(Offset = "0xDC")]
    private BotAimTarget _aimTarget;

    [Token(Token = "0x40020FA")]
    [FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private Action<Vector3> m_OnSettingsTarget;

    [Token(Token = "0x40020FB")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private float LastSpreadCount__BackingField;

    [Token(Token = "0x40020FC")]
    [FieldOffset(Offset = "0xFC")]
    [CompilerGenerated]
    private float LastAimTime__BackingField;

    [Token(Token = "0x40020FD")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private bool HardAim__BackingField;

    [Token(Token = "0x40020FE")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private BotGlobalAimingSettings AimingSettings__BackingField;

    [Token(Token = "0x40020FF")]
    [FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private bool AlwaysTurnOnLight__BackingField;

    [Token(Token = "0x4002100")]
    [FieldOffset(Offset = "0x114")]
    [CompilerGenerated]
    private Vector3 RealTargetPoint__BackingField;

    [Token(Token = "0x4002101")]
    [FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private float LastDist2Target__BackingField;

    [Token(Token = "0x17000783")]
    public float LastSpreadCount
    {
        [Token(Token = "0x6002DBA")]
        [Address(RVA = "0xE20260", Offset = "0xE1EC60", VA = "0x180E20260")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002DBA nativeRVA=0xE20260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastSpreadCount__BackingField;
        }
        [Token(Token = "0x6002DBB")]
        [Address(RVA = "0xE20270", Offset = "0xE1EC70", VA = "0x180E20270")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002DBB nativeRVA=0xE20270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastSpreadCount__BackingField = value;
        }
    }

    [Token(Token = "0x17000784")]
    public float LastAimTime
    {
        [Token(Token = "0x6002DBC")]
        [Address(RVA = "0x776870", Offset = "0x775270", VA = "0x180776870")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002DBC nativeRVA=0x776870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastAimTime__BackingField;
        }
        [Token(Token = "0x6002DBD")]
        [Address(RVA = "0x77E260", Offset = "0x77CC60", VA = "0x18077E260")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002DBD nativeRVA=0x77E260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastAimTime__BackingField = value;
        }
    }

    [Token(Token = "0x17000785")]
    public bool HardAim
    {
        [Token(Token = "0x6002DBE")]
        [Address(RVA = "0x1B88240", Offset = "0x1B86C40", VA = "0x181B88240", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002DBE nativeRVA=0x1B88240.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HardAim__BackingField;
        }
        [Token(Token = "0x6002DBF")]
        [Address(RVA = "0x1B88250", Offset = "0x1B86C50", VA = "0x181B88250")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002DBF nativeRVA=0x1B88250.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HardAim__BackingField = value;
        }
    }

    [Token(Token = "0x17000786")]
    public BotAimTarget AimTarget
    {
        [Token(Token = "0x6002DC0")]
        [Address(RVA = "0x1B88260", Offset = "0x1B86C60", VA = "0x181B88260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DC0 token=0x6002DC0 RVA=0x1B88260"); }
    }

    [Token(Token = "0x17000787")]
    public BotGlobalAimingSettings AimingSettings
    {
        [Token(Token = "0x6002DC1")]
        [Address(RVA = "0x723080", Offset = "0x721A80", VA = "0x180723080")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002DC1 nativeRVA=0x723080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AimingSettings__BackingField;
        }
        [Token(Token = "0x6002DC2")]
        [Address(RVA = "0x723090", Offset = "0x721A90", VA = "0x180723090")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DC2 token=0x6002DC2 RVA=0x723090"); }
    }

    [Token(Token = "0x17000788")]
    private bool IsPanic
    {
        [Token(Token = "0x6002DC3")]
        [Address(RVA = "0x1B88280", Offset = "0x1B86C80", VA = "0x181B88280")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DC3 token=0x6002DC3 RVA=0x1B88280"); }
    }

    [Token(Token = "0x17000789")]
    public AimStatus Status
    {
        [Token(Token = "0x6002DC5")]
        [Address(RVA = "0x7299B0", Offset = "0x7283B0", VA = "0x1807299B0")]
        get
        {
            // Reimplemented token=0x06002DC5 nativeRVA=0x7299B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._status;
        }
        [Token(Token = "0x6002DC4")]
        [Address(RVA = "0x1B882E0", Offset = "0x1B86CE0", VA = "0x181B882E0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DC4 token=0x6002DC4 RVA=0x1B882E0"); }
    }

    [Token(Token = "0x1700078A")]
    public Vector3 EndTargetPoint
    {
        [Token(Token = "0x6002DC6")]
        [Address(RVA = "0xE3D2E0", Offset = "0xE3BCE0", VA = "0x180E3D2E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DC6 token=0x6002DC6 RVA=0xE3D2E0"); }
        [Token(Token = "0x6002DC7")]
        [Address(RVA = "0x1B88700", Offset = "0x1B87100", VA = "0x181B88700")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DC7 token=0x6002DC7 RVA=0x1B88700"); }
    }

    [Token(Token = "0x1700078B")]
    public bool IsReady
    {
        [Token(Token = "0x6002DC8")]
        [Address(RVA = "0x1B88720", Offset = "0x1B87120", VA = "0x181B88720", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DC8 token=0x6002DC8 RVA=0x1B88720"); }
    }

    [Token(Token = "0x1700078C")]
    public bool AlwaysTurnOnLight
    {
        [Token(Token = "0x6002DC9")]
        [Address(RVA = "0x1B88730", Offset = "0x1B87130", VA = "0x181B88730", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002DC9 nativeRVA=0x1B88730.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AlwaysTurnOnLight__BackingField;
        }
        [Token(Token = "0x6002DCA")]
        [Address(RVA = "0x1B88740", Offset = "0x1B87140", VA = "0x181B88740")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002DCA nativeRVA=0x1B88740.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AlwaysTurnOnLight__BackingField = value;
        }
    }

    [Token(Token = "0x1700078D")]
    public Vector3 RealTargetPoint
    {
        [Token(Token = "0x6002DCB")]
        [Address(RVA = "0x1B88750", Offset = "0x1B87150", VA = "0x181B88750", Slot = "7")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DCB token=0x6002DCB RVA=0x1B88750"); }
        [Token(Token = "0x6002DCC")]
        [Address(RVA = "0x1B88770", Offset = "0x1B87170", VA = "0x181B88770")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DCC token=0x6002DCC RVA=0x1B88770"); }
    }

    [Token(Token = "0x1700078E")]
    public float LastDist2Target
    {
        [Token(Token = "0x6002DCD")]
        [Address(RVA = "0x1B88790", Offset = "0x1B87190", VA = "0x181B88790", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002DCD nativeRVA=0x1B88790.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastDist2Target__BackingField;
        }
        [Token(Token = "0x6002DCE")]
        [Address(RVA = "0x1B887A0", Offset = "0x1B871A0", VA = "0x181B887A0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002DCE nativeRVA=0x1B887A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastDist2Target__BackingField = value;
        }
    }

    [Token(Token = "0x14000065")]
    public event Action<Vector3> OnSettingsTarget
    {
        [Token(Token = "0x6002DB8")]
        [Address(RVA = "0x1B88000", Offset = "0x1B86A00", VA = "0x181B88000", Slot = "29")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DB8 token=0x6002DB8 RVA=0x1B88000"); }
        [Token(Token = "0x6002DB9")]
        [Address(RVA = "0x1B88120", Offset = "0x1B86B20", VA = "0x181B88120", Slot = "30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DB9 token=0x6002DB9 RVA=0x1B88120"); }
    }

    [Token(Token = "0x6002DCF")]
    [Address(RVA = "0x1B887B0", Offset = "0x1B871B0", VA = "0x181B887B0")]
    public BotAimingData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DCF token=0x6002DCF RVA=0x1B887B0");
    }

    [Token(Token = "0x6002DD0")]
    [Address(RVA = "0x1B88A00", Offset = "0x1B87400", VA = "0x181B88A00", Slot = "16")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DD0 token=0x6002DD0 RVA=0x1B88A00");
    }

    [Token(Token = "0x6002DD1")]
    [Address(RVA = "0x1B88BF0", Offset = "0x1B875F0", VA = "0x181B88BF0", Slot = "17")]
    public void GetHit(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DD1 token=0x6002DD1 RVA=0x1B88BF0");
    }

    [Token(Token = "0x6002DD2")]
    [Address(RVA = "0x1B88D20", Offset = "0x1B87720", VA = "0x181B88D20", Slot = "18")]
    public void DrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DD2 token=0x6002DD2 RVA=0x1B88D20");
    }

    [Token(Token = "0x6002DD3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DD3 token=0x6002DD3 RVA=0x6C2000");
    }

    [Token(Token = "0x6002DD4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    public void RotateX(float angToRotate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DD4 token=0x6002DD4 RVA=0x6C2000");
    }

    [Token(Token = "0x6002DD5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    public void RotateY(float deltaAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DD5 token=0x6002DD5 RVA=0x6C2000");
    }

    [Token(Token = "0x6002DD6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public void SetWeapon(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DD6 token=0x6002DD6 RVA=0x6C2000");
    }

    [Token(Token = "0x6002DD7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "23")]
    public void SetTracers(bool isTracers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DD7 token=0x6002DD7 RVA=0x6C2000");
    }

    [Token(Token = "0x6002DD8")]
    [Address(RVA = "0x1B88EF0", Offset = "0x1B878F0", VA = "0x181B88EF0", Slot = "10")]
    public void LoseTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DD8 token=0x6002DD8 RVA=0x1B88EF0");
    }

    [Token(Token = "0x6002DD9")]
    [Address(RVA = "0x1B88F80", Offset = "0x1B87980", VA = "0x181B88F80", Slot = "11")]
    public void SetTarget(BotAimTarget trg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DD9 token=0x6002DD9 RVA=0x1B88F80");
    }

    [Token(Token = "0x6002DDA")]
    [Address(RVA = "0x1B89090", Offset = "0x1B87A90", VA = "0x181B89090", Slot = "12")]
    public void SetNextAimingDelay(float nextAimingDelay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DDA token=0x6002DDA RVA=0x1B89090");
    }

    [Token(Token = "0x6002DDB")]
    [Address(RVA = "0x1B890A0", Offset = "0x1B87AA0", VA = "0x181B890A0", Slot = "14")]
    public void ShootDone(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DDB token=0x6002DDB RVA=0x1B890A0");
    }

    [Token(Token = "0x6002DDC")]
    [Address(RVA = "0x1B89480", Offset = "0x1B87E80", VA = "0x181B89480", Slot = "15")]
    public void NodeUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DDC token=0x6002DDC RVA=0x1B89480");
    }

    [Token(Token = "0x6002DDD")]
    [Address(RVA = "0x1B896B0", Offset = "0x1B880B0", VA = "0x181B896B0")]
    public void Panic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DDD token=0x6002DDD RVA=0x1B896B0");
    }

    [Token(Token = "0x6002DDE")]
    [Address(RVA = "0x1B89720", Offset = "0x1B88120", VA = "0x181B89720", Slot = "26")]
    public void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DDE token=0x6002DDE RVA=0x1B89720");
    }

    [Token(Token = "0x6002DDF")]
    [Address(RVA = "0x1B89820", Offset = "0x1B88220", VA = "0x181B89820", Slot = "27")]
    public void DebugDraw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DDF token=0x6002DDF RVA=0x1B89820");
    }

    [Token(Token = "0x6002DE0")]
    [Address(RVA = "0x1B89AF0", Offset = "0x1B884F0", VA = "0x181B89AF0", Slot = "24")]
    public void Move(float speed = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DE0 token=0x6002DE0 RVA=0x1B89AF0");
    }

    [Token(Token = "0x6002DE1")]
    [Address(RVA = "0xFCDD50", Offset = "0xFCC750", VA = "0x180FCDD50", Slot = "25")]
    public void NextShotMiss(int missCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DE1 token=0x6002DE1 RVA=0xFCDD50");
    }

    [Token(Token = "0x6002DE2")]
    [Address(RVA = "0x1B89B90", Offset = "0x1B88590", VA = "0x181B89B90", Slot = "13")]
    public void TriggerPressedDone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DE2 token=0x6002DE2 RVA=0x1B89B90");
    }

    [Token(Token = "0x6002DE3")]
    [Address(RVA = "0x1B89C30", Offset = "0x1B88630", VA = "0x181B89C30")]
    public float GetCurRadius()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DE3 token=0x6002DE3 RVA=0x1B89C30");
    }

    [Token(Token = "0x6002DE4")]
    [Address(RVA = "0x1B89C50", Offset = "0x1B88650", VA = "0x181B89C50", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DE4 token=0x6002DE4 RVA=0x1B89C50");
    }

    [Token(Token = "0x6002DE5")]
    [Address(RVA = "0x1B89D70", Offset = "0x1B88770", VA = "0x181B89D70")]
    private bool HardAimChance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DE5 token=0x6002DE5 RVA=0x1B89D70");
    }

    [Token(Token = "0x6002DE6")]
    [Address(RVA = "0x1B89F10", Offset = "0x1B88910", VA = "0x181B89F10")]
    private bool IsShooting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DE6 token=0x6002DE6 RVA=0x1B89F10");
    }

    [Token(Token = "0x6002DE7")]
    [Address(RVA = "0x1B8A020", Offset = "0x1B88A20", VA = "0x181B8A020")]
    private void UpdateLookDir()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DE7 token=0x6002DE7 RVA=0x1B8A020");
    }

    [Token(Token = "0x6002DE8")]
    [Address(RVA = "0x1B8A3F0", Offset = "0x1B88DF0", VA = "0x181B8A3F0")]
    private float SDistHorizontal(Vector3 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DE8 token=0x6002DE8 RVA=0x1B8A3F0");
    }

    [Token(Token = "0x6002DE9")]
    [Address(RVA = "0x1B8A410", Offset = "0x1B88E10", VA = "0x181B8A410")]
    private void CheckDistAndRecalc(BotAimTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DE9 token=0x6002DE9 RVA=0x1B8A410");
    }

    [Token(Token = "0x6002DEA")]
    [Address(RVA = "0x1B8A6B0", Offset = "0x1B890B0", VA = "0x181B8A6B0")]
    private void RecalcTarget(BotAimTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DEA token=0x6002DEA RVA=0x1B8A6B0");
    }

    [Token(Token = "0x6002DEB")]
    [Address(RVA = "0x1B8A7B0", Offset = "0x1B891B0", VA = "0x181B8A7B0")]
    private void RecalcOffset(bool withTimeRecalc, bool isInSmoke)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DEB token=0x6002DEB RVA=0x1B8A7B0");
    }

    [Token(Token = "0x6002DEC")]
    [Address(RVA = "0x1B8A9E0", Offset = "0x1B893E0", VA = "0x181B8A9E0")]
    private float CalcTimeShoot(float dist, float ang)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DEC token=0x6002DEC RVA=0x1B8A9E0");
    }

    [Token(Token = "0x6002DED")]
    [Address(RVA = "0x1B8ACD0", Offset = "0x1B896D0", VA = "0x181B8ACD0")]
    private float GetSpeadByDist(float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DED token=0x6002DED RVA=0x1B8ACD0");
    }

    [Token(Token = "0x6002DEE")]
    [Address(RVA = "0x1B8ADF0", Offset = "0x1B897F0", VA = "0x181B8ADF0")]
    private Vector3 CalcTargetOffset(float dist, float angCoef, bool isInSmoke, float additionCoef = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DEE token=0x6002DEE RVA=0x1B8ADF0");
    }

    [Token(Token = "0x6002DEF")]
    [Address(RVA = "0x1B8B6E0", Offset = "0x1B8A0E0", VA = "0x181B8B6E0")]
    private int CalcBadShootsCount(float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DEF token=0x6002DEF RVA=0x1B8B6E0");
    }

    [Token(Token = "0x6002DF0")]
    [Address(RVA = "0x1B8B740", Offset = "0x1B8A140", VA = "0x181B8B740")]
    private void LookTo(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DF0 token=0x6002DF0 RVA=0x1B8B740");
    }

    [Token(Token = "0x6002DF1")]
    [Address(RVA = "0x1B8B820", Offset = "0x1B8A220", VA = "0x181B8B820")]
    private void UpdateTarget(BotAimTarget target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DF1 token=0x6002DF1 RVA=0x1B8B820");
    }

    [Token(Token = "0x6002DF2")]
    [Address(RVA = "0x1B8B8E0", Offset = "0x1B8A2E0", VA = "0x181B8B8E0")]
    private void UpdateEndTargetPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DF2 token=0x6002DF2 RVA=0x1B8B8E0");
    }

    [Token(Token = "0x6002DF3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "28")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002DF3 token=0x6002DF3 RVA=0x6C2000");
    }
}
