// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000619")]
public class LookSensor : IAITaskUpdatable
{
    [Token(Token = "0x4002197")]
    [FieldOffset(Offset = "0x10")]
    public readonly float VISIBLE_ANGLE;

    [Token(Token = "0x4002198")]
    [FieldOffset(Offset = "0x14")]
    public readonly float VISIBLE_ANGLE_LIGHT;

    [Token(Token = "0x4002199")]
    [FieldOffset(Offset = "0x18")]
    public readonly float VISIBLE_ANGLE_NIGHTVISION;

    [Token(Token = "0x400219A")]
    [FieldOffset(Offset = "0x20")]
    private readonly BotOwner _botOwner;

    [Token(Token = "0x400219B")]
    [FieldOffset(Offset = "0x28")]
    private readonly BifacialTransform _weaponRootTransform;

    [Token(Token = "0x400219C")]
    [FieldOffset(Offset = "0x30")]
    private readonly BifacialTransform _ownerTransform;

    [Token(Token = "0x400219D")]
    [FieldOffset(Offset = "0x38")]
    private Vector3 _weaponRootPoint;

    [Token(Token = "0x400219E")]
    [FieldOffset(Offset = "0x48")]
    private LookSensorShootPosition _lookSensorShootPosition;

    [Token(Token = "0x400219F")]
    [FieldOffset(Offset = "0x50")]
    public Vector3 HeadPoint;

    [Token(Token = "0x40021A0")]
    [FieldOffset(Offset = "0x5C")]
    private float _updateTimer;

    [Token(Token = "0x40021A1")]
    [FieldOffset(Offset = "0x60")]
    private int _lookCount;

    [Token(Token = "0x40021A2")]
    [FieldOffset(Offset = "0x68")]
    private readonly AnimationCurve _visionCurve;

    [Token(Token = "0x40021A3")]
    [FieldOffset(Offset = "0x70")]
    private bool _isTaskCompleted;

    [Token(Token = "0x40021A4")]
    [FieldOffset(Offset = "0x78")]
    private readonly BotSettings _botSettings;

    [Token(Token = "0x40021A5")]
    [FieldOffset(Offset = "0x80")]
    private float _weaponShootDistMaxSqr;

    [Token(Token = "0x40021A6")]
    [FieldOffset(Offset = "0x84")]
    private float _preferedFireDist;

    [Token(Token = "0x40021A7")]
    [FieldOffset(Offset = "0x88")]
    private float _nextUpdateVisibleDist;

    [Token(Token = "0x40021A8")]
    [FieldOffset(Offset = "0x8C")]
    private bool _isBossOrFollower;

    [Token(Token = "0x40021A9")]
    [FieldOffset(Offset = "0x90")]
    private float _taskMaxWaitPeriod;

    [Token(Token = "0x40021AA")]
    [FieldOffset(Offset = "0x98")]
    private readonly List<EnemyInfo> _cacheToLookEnemyInfos;

    [Token(Token = "0x40021AB")]
    [FieldOffset(Offset = "0xA0")]
    private float _timeAddTask;

    [Token(Token = "0x40021AC")]
    [FieldOffset(Offset = "0xA4")]
    private bool _canLookThroughGrassBySettings;

    [Token(Token = "0x40021AD")]
    [FieldOffset(Offset = "0xA8")]
    private readonly LookAllData _checkEnemiesLookAllData;

    [Token(Token = "0x40021AE")]
    [FieldOffset(Offset = "0xB0")]
    private bool _lookingThroughGrassTemporary;

    [Token(Token = "0x40021AF")]
    [FieldOffset(Offset = "0xB4")]
    private float _endLookingThroughGrassTemporary;

    [Token(Token = "0x40021B0")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private LayerMask Mask__BackingField;

    [Token(Token = "0x40021B1")]
    [FieldOffset(Offset = "0xC0")]
    private AITaskManager _taskManager;

    [Token(Token = "0x40021B2")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private float MaxShootDist__BackingField;

    [Token(Token = "0x40021B3")]
    [FieldOffset(Offset = "0xCC")]
    [CompilerGenerated]
    private float VisibleDist__BackingField;

    [Token(Token = "0x40021B4")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private float ClearVisibleDist__BackingField;

    [Token(Token = "0x40021B5")]
    [FieldOffset(Offset = "0xD4")]
    [CompilerGenerated]
    private int HourServer__BackingField;

    [Token(Token = "0x40021B6")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private bool CurLookThroughGrass__BackingField;

    [Token(Token = "0x40021B7")]
    [FieldOffset(Offset = "0xD9")]
    public bool ShootFromEyes;

    [Token(Token = "0x40021B8")]
    [FieldOffset(Offset = "0xDA")]
    private bool _isFullSectorView;

    [Token(Token = "0x40021B9")]
    [FieldOffset(Offset = "0xE0")]
    private readonly Collider[] _lookObstaclesBuffer;

    [Token(Token = "0x170007B5")]
    public Vector3 ShootStartPos
    {
        [Token(Token = "0x6002EE8")]
        [Address(RVA = "0x1B9A430", Offset = "0x1B98E30", VA = "0x181B9A430")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EE8 token=0x6002EE8 RVA=0x1B9A430"); }
    }

    [Token(Token = "0x170007B6")]
    public LayerMask Mask
    {
        [Token(Token = "0x6002EE9")]
        [Address(RVA = "0x729970", Offset = "0x728370", VA = "0x180729970")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EE9 token=0x6002EE9 RVA=0x729970"); }
        [Token(Token = "0x6002EEA")]
        [Address(RVA = "0x729980", Offset = "0x728380", VA = "0x180729980")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EEA token=0x6002EEA RVA=0x729980"); }
    }

    [Token(Token = "0x170007B7")]
    public float PreferedShootDist
    {
        [Token(Token = "0x6002EEB")]
        [Address(RVA = "0x1B9A480", Offset = "0x1B98E80", VA = "0x181B9A480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EEB token=0x6002EEB RVA=0x1B9A480"); }
    }

    [Token(Token = "0x170007B8")]
    public float MaxShootDist
    {
        [Token(Token = "0x6002EEC")]
        [Address(RVA = "0x12DDB50", Offset = "0x12DC550", VA = "0x1812DDB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002EEC nativeRVA=0x12DDB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxShootDist__BackingField;
        }
        [Token(Token = "0x6002EED")]
        [Address(RVA = "0x1B9A4B0", Offset = "0x1B98EB0", VA = "0x181B9A4B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002EED nativeRVA=0x1B9A4B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxShootDist__BackingField = value;
        }
    }

    [Token(Token = "0x170007B9")]
    public float VisibleDist
    {
        [Token(Token = "0x6002EEE")]
        [Address(RVA = "0xFCDAD0", Offset = "0xFCC4D0", VA = "0x180FCDAD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002EEE nativeRVA=0xFCDAD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VisibleDist__BackingField;
        }
        [Token(Token = "0x6002EEF")]
        [Address(RVA = "0x1B6A1E0", Offset = "0x1B68BE0", VA = "0x181B6A1E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002EEF nativeRVA=0x1B6A1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VisibleDist__BackingField = value;
        }
    }

    [Token(Token = "0x170007BA")]
    public float ClearVisibleDist
    {
        [Token(Token = "0x6002EF0")]
        [Address(RVA = "0x1526BE0", Offset = "0x15255E0", VA = "0x181526BE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002EF0 nativeRVA=0x1526BE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClearVisibleDist__BackingField;
        }
        [Token(Token = "0x6002EF1")]
        [Address(RVA = "0x1526BF0", Offset = "0x15255F0", VA = "0x181526BF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002EF1 nativeRVA=0x1526BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ClearVisibleDist__BackingField = value;
        }
    }

    [Token(Token = "0x170007BB")]
    public int HourServer
    {
        [Token(Token = "0x6002EF2")]
        [Address(RVA = "0x729A50", Offset = "0x728450", VA = "0x180729A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002EF2 nativeRVA=0x729A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HourServer__BackingField;
        }
        [Token(Token = "0x6002EF3")]
        [Address(RVA = "0x729A60", Offset = "0x728460", VA = "0x180729A60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002EF3 nativeRVA=0x729A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HourServer__BackingField = value;
        }
    }

    [Token(Token = "0x170007BC")]
    public bool CurLookThroughGrass
    {
        [Token(Token = "0x6002EF4")]
        [Address(RVA = "0x7D7860", Offset = "0x7D6260", VA = "0x1807D7860")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002EF4 nativeRVA=0x7D7860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurLookThroughGrass__BackingField;
        }
        [Token(Token = "0x6002EF5")]
        [Address(RVA = "0xAF52B0", Offset = "0xAF3CB0", VA = "0x180AF52B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002EF5 nativeRVA=0xAF52B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurLookThroughGrass__BackingField = value;
        }
    }

    [Token(Token = "0x170007BD")]
    public bool IsFullSectorView
    {
        [Token(Token = "0x6002EF6")]
        [Address(RVA = "0xAF54A0", Offset = "0xAF3EA0", VA = "0x180AF54A0")]
        get
        {
            // Reimplemented token=0x06002EF6 nativeRVA=0xAF54A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isFullSectorView;
        }
    }

    [Token(Token = "0x6002EF7")]
    [Address(RVA = "0x1B9A4C0", Offset = "0x1B98EC0", VA = "0x181B9A4C0")]
    public LookSensor(BotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EF7 token=0x6002EF7 RVA=0x1B9A4C0");
    }

    [Token(Token = "0x6002EF8")]
    [Address(RVA = "0x1B9ADE0", Offset = "0x1B997E0", VA = "0x181B9ADE0")]
    public void UpdateZoneValue(BotZone botZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EF8 token=0x6002EF8 RVA=0x1B9ADE0");
    }

    [Token(Token = "0x6002EF9")]
    [Address(RVA = "0x1B9AE10", Offset = "0x1B99810", VA = "0x181B9AE10")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EF9 token=0x6002EF9 RVA=0x1B9AE10");
    }

    [Token(Token = "0x6002EFA")]
    [Address(RVA = "0x1B9AF20", Offset = "0x1B99920", VA = "0x181B9AF20")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EFA token=0x6002EFA RVA=0x1B9AF20");
    }

    [Token(Token = "0x6002EFB")]
    [Address(RVA = "0x1B9B4C0", Offset = "0x1B99EC0", VA = "0x181B9B4C0")]
    public void UpdateGroupsValue(BotsGroup botsGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EFB token=0x6002EFB RVA=0x1B9B4C0");
    }

    [Token(Token = "0x6002EFC")]
    [Address(RVA = "0x1B9B550", Offset = "0x1B99F50", VA = "0x181B9B550")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EFC token=0x6002EFC RVA=0x1B9B550");
    }

    [Token(Token = "0x6002EFD")]
    [Address(RVA = "0x1B9B620", Offset = "0x1B9A020", VA = "0x181B9B620")]
    public bool CheckLookSimple(IPlayer from, IPlayer to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EFD token=0x6002EFD RVA=0x1B9B620");
    }

    [Token(Token = "0x6002EFE")]
    [Address(RVA = "0x1B9B930", Offset = "0x1B9A330", VA = "0x181B9B930")]
    public bool EnoughDistToShoot(out bool canRunNoAmmo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EFE token=0x6002EFE RVA=0x1B9B930");
    }

    [Token(Token = "0x6002EFF")]
    [Address(RVA = "0x1B9BAA0", Offset = "0x1B9A4A0", VA = "0x181B9BAA0")]
    public void DrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002EFF token=0x6002EFF RVA=0x1B9BAA0");
    }

    [Token(Token = "0x6002F00")]
    [Address(RVA = "0x1B9BCA0", Offset = "0x1B9A6A0", VA = "0x181B9BCA0")]
    private void OnGetHit(DamageInfo arg1, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F00 token=0x6002F00 RVA=0x1B9BCA0");
    }

    [Token(Token = "0x6002F01")]
    [Address(RVA = "0x1B9BD90", Offset = "0x1B9A790", VA = "0x181B9BD90")]
    private void SetLookThroughGrass(bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F01 token=0x6002F01 RVA=0x1B9BD90");
    }

    [Token(Token = "0x6002F02")]
    [Address(RVA = "0x1B9BE40", Offset = "0x1B9A840", VA = "0x181B9BE40")]
    private void CalcVisibleDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F02 token=0x6002F02 RVA=0x1B9BE40");
    }

    [Token(Token = "0x6002F03")]
    [Address(RVA = "0x1B9C430", Offset = "0x1B9AE30", VA = "0x181B9C430", Slot = "4")]
    private void IAITaskUpdatable_002EAIPeriodicUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F03 token=0x6002F03 RVA=0x1B9C430");
    }

    [Token(Token = "0x6002F04")]
    [Address(RVA = "0x1B9C440", Offset = "0x1B9AE40", VA = "0x181B9C440")]
    private void UpdateLook(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F04 token=0x6002F04 RVA=0x1B9C440");
    }

    [Token(Token = "0x6002F05")]
    [Address(RVA = "0x1B9C8E0", Offset = "0x1B9B2E0", VA = "0x181B9C8E0")]
    public void CheckAllEnemies(LookAllData lookAll, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F05 token=0x6002F05 RVA=0x1B9C8E0");
    }

    [Token(Token = "0x6002F06")]
    [Address(RVA = "0x1B9D370", Offset = "0x1B9BD70", VA = "0x181B9D370")]
    public bool IsPointInVisibleSector(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F06 token=0x6002F06 RVA=0x1B9D370");
    }

    [Token(Token = "0x6002F07")]
    [Address(RVA = "0x1B9D680", Offset = "0x1B9C080", VA = "0x181B9D680")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F07 token=0x6002F07 RVA=0x1B9D680");
    }

    [Token(Token = "0x6002F08")]
    [Address(RVA = "0x1B9D9F0", Offset = "0x1B9C3F0", VA = "0x181B9D9F0")]
    private float GetFogDensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F08 token=0x6002F08 RVA=0x1B9D9F0");
    }

    [Token(Token = "0x6002F09")]
    [Address(RVA = "0x1B9DAF0", Offset = "0x1B9C4F0", VA = "0x181B9DAF0")]
    private float GetRainIntensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F09 token=0x6002F09 RVA=0x1B9DAF0");
    }

    [Token(Token = "0x6002F0A")]
    [Address(RVA = "0x1B9DBF0", Offset = "0x1B9C5F0", VA = "0x181B9DBF0")]
    public float WeatherVisibilityK(
        float rainMaxInfluenceK,
        float fogMaxInfluenceK,
        float enemyDistance,
        Vector3 directionToEnemy,
        out float rainK,
        out float fogK
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F0A token=0x6002F0A RVA=0x1B9DBF0");
    }

    [Token(Token = "0x6002F0B")]
    [Address(RVA = "0x1B9DCD0", Offset = "0x1B9C6D0", VA = "0x181B9DCD0")]
    private float WeatherVisibilityK(float rainMaxInfluenceK, float fogMaxInfluenceK)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F0B token=0x6002F0B RVA=0x1B9DCD0");
    }

    [Token(Token = "0x6002F0C")]
    [Address(RVA = "0x1B9DDE0", Offset = "0x1B9C7E0", VA = "0x181B9DDE0")]
    public bool HardToSeeFor(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F0C token=0x6002F0C RVA=0x1B9DDE0");
    }
}
