// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using EFT;
using Il2CppDummyDll;
using Microsoft.Extensions.Logging;
using UnityEngine;

[Token(Token = "0x20004FF")]
public sealed class EnemyPartVision
{
    [Token(Token = "0x4001B6C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool Visible__BackingField;

    [Token(Token = "0x4001B6D")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private EEnemyPartVisibleType VisibleType__BackingField;

    [Token(Token = "0x4001B6E")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool HasLineOfSight__BackingField;

    [Token(Token = "0x4001B6F")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private ELookObstacleType BotToTargetObstacleType__BackingField;

    [Token(Token = "0x4001B70")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float VisibilityDuration__BackingField;

    [Token(Token = "0x4001B71")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float ObstaclePenetrationDepth__BackingField;

    [Token(Token = "0x4001B72")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private byte ObstacleType__BackingField;

    [Token(Token = "0x4001B73")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float VisibilityLevel__BackingField;

    [Token(Token = "0x4001B74")]
    [FieldOffset(Offset = "0x30")]
    public RaycastHit BotToTargetHit;

    [Token(Token = "0x4001B75")]
    [FieldOffset(Offset = "0x60")]
    private float _lastVisibleTime;

    [Token(Token = "0x4001B76")]
    [FieldOffset(Offset = "0x64")]
    private float _timeSinceLastVisible;

    [Token(Token = "0x4001B77")]
    [FieldOffset(Offset = "0x68")]
    private bool _isGreen;

    [Token(Token = "0x4001B78")]
    [FieldOffset(Offset = "0x6C")]
    private float _visibilityLevelDelta;

    [Token(Token = "0x4001B79")]
    [FieldOffset(Offset = "0x70")]
    private int _grenadesCountAlongLine;

    [Token(Token = "0x4001B7A")]
    [FieldOffset(Offset = "0x74")]
    private bool _botToTargetLineOfSight;

    [Token(Token = "0x4001B7B")]
    [FieldOffset(Offset = "0x78")]
    private float _greenK;

    [Token(Token = "0x4001B7C")]
    [FieldOffset(Offset = "0x7C")]
    private bool _greenTransparent;

    [Token(Token = "0x4001B7D")]
    [FieldOffset(Offset = "0x80")]
    private SphereCollider _smokeCollider;

    [Token(Token = "0x4001B7E")]
    [FieldOffset(Offset = "0x88")]
    private float _visibilityChangeSpeed;

    [Token(Token = "0x4001B7F")]
    [FieldOffset(Offset = "0x8C")]
    private bool _canShoot;

    [Token(Token = "0x4001B80")]
    [FieldOffset(Offset = "0x8D")]
    private bool _canShootLastValue;

    [Token(Token = "0x4001B81")]
    [FieldOffset(Offset = "0x8E")]
    private readonly bool _canAimToPart;

    [Token(Token = "0x4001B82")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Vector3 LastShootCastOffsetLocal__BackingField;

    [Token(Token = "0x4001B83")]
    [FieldOffset(Offset = "0x9C")]
    private Vector3 _lastVisibilityCastOffsetLocal;

    [Token(Token = "0x4001B84")]
    [FieldOffset(Offset = "0xA8")]
    private bool _visCastForShootIsTried;

    [Token(Token = "0x170005D6")]
    public bool Visible
    {
        [Token(Token = "0x60024E2")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024E2 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Visible__BackingField;
        }
        [Token(Token = "0x60024E3")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060024E3 nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Visible__BackingField = value;
        }
    }

    [Token(Token = "0x170005D7")]
    public EEnemyPartVisibleType VisibleType
    {
        [Token(Token = "0x60024E4")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024E4 nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VisibleType__BackingField;
        }
        [Token(Token = "0x60024E5")]
        [Address(RVA = "0x871A30", Offset = "0x870430", VA = "0x180871A30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060024E5 nativeRVA=0x871A30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VisibleType__BackingField = value;
        }
    }

    [Token(Token = "0x170005D8")]
    public bool HasLineOfSight
    {
        [Token(Token = "0x60024E6")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024E6 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HasLineOfSight__BackingField;
        }
        [Token(Token = "0x60024E7")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060024E7 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HasLineOfSight__BackingField = value;
        }
    }

    [Token(Token = "0x170005D9")]
    public ELookObstacleType BotToTargetObstacleType
    {
        [Token(Token = "0x60024E8")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024E8 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotToTargetObstacleType__BackingField;
        }
        [Token(Token = "0x60024E9")]
        [Address(RVA = "0x7DDD30", Offset = "0x7DC730", VA = "0x1807DDD30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060024E9 nativeRVA=0x7DDD30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.BotToTargetObstacleType__BackingField = value;
        }
    }

    [Token(Token = "0x170005DA")]
    public float VisibilityDuration
    {
        [Token(Token = "0x60024EA")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024EA nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VisibilityDuration__BackingField;
        }
        [Token(Token = "0x60024EB")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060024EB nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VisibilityDuration__BackingField = value;
        }
    }

    [Token(Token = "0x170005DB")]
    public float ObstaclePenetrationDepth
    {
        [Token(Token = "0x60024EC")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024EC nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObstaclePenetrationDepth__BackingField;
        }
        [Token(Token = "0x60024ED")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060024ED nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ObstaclePenetrationDepth__BackingField = value;
        }
    }

    [Token(Token = "0x170005DC")]
    public byte ObstacleType
    {
        [Token(Token = "0x60024EE")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024EE nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObstacleType__BackingField;
        }
        [Token(Token = "0x60024EF")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060024EF nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ObstacleType__BackingField = value;
        }
    }

    [Token(Token = "0x170005DD")]
    public float VisibilityLevel
    {
        [Token(Token = "0x60024F0")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060024F0 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VisibilityLevel__BackingField;
        }
        [Token(Token = "0x60024F1")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060024F1 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VisibilityLevel__BackingField = value;
        }
    }

    [Token(Token = "0x170005DE")]
    public bool CanShoot
    {
        [Token(Token = "0x60024F2")]
        [Address(RVA = "0x8958C0", Offset = "0x8942C0", VA = "0x1808958C0")]
        get
        {
            // Reimplemented token=0x060024F2 nativeRVA=0x8958C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._canShoot;
        }
        [Token(Token = "0x60024F3")]
        [Address(RVA = "0x1AB2420", Offset = "0x1AB0E20", VA = "0x181AB2420")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024F3 token=0x60024F3 RVA=0x1AB2420"); }
    }

    [Token(Token = "0x170005DF")]
    public Vector3 LastShootCastOffsetLocal
    {
        [Token(Token = "0x60024F4")]
        [Address(RVA = "0x1AB2430", Offset = "0x1AB0E30", VA = "0x181AB2430")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024F4 token=0x60024F4 RVA=0x1AB2430"); }
        [Token(Token = "0x60024F5")]
        [Address(RVA = "0x1AB2450", Offset = "0x1AB0E50", VA = "0x181AB2450")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024F5 token=0x60024F5 RVA=0x1AB2450"); }
    }

    [Token(Token = "0x60024F6")]
    [Address(RVA = "0xC20EF0", Offset = "0xC1F8F0", VA = "0x180C20EF0")]
    public EnemyPartVision(bool canAimToPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024F6 token=0x60024F6 RVA=0xC20EF0");
    }

    [Token(Token = "0x60024F7")]
    [Address(RVA = "0x1AB2470", Offset = "0x1AB0E70", VA = "0x181AB2470")]
    public void CalculatePartVisibility(
        BotOwner owner,
        EnemyPart enemyPart,
        LayerMask lookSensorMask,
        bool onSense,
        bool onSenceGreen,
        float addSensorDistance,
        float visibilityChangeSpeedK,
        float deltaTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024F7 token=0x60024F7 RVA=0x1AB2470");
    }

    [Token(Token = "0x60024F8")]
    [Address(RVA = "0x1AB2520", Offset = "0x1AB0F20", VA = "0x181AB2520")]
    private bool IsFullDisappearForShoot(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024F8 token=0x60024F8 RVA=0x1AB2520");
    }

    [Token(Token = "0x60024F9")]
    [Address(RVA = "0x1AB2560", Offset = "0x1AB0F60", VA = "0x181AB2560")]
    private void UpdateVisibility(BotOwner owner, bool onSence, bool onSenceGreen, float deltaTime, float visibilityChangeSpeedK = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024F9 token=0x60024F9 RVA=0x1AB2560");
    }

    [Token(Token = "0x60024FA")]
    [Address(RVA = "0x1AB27C0", Offset = "0x1AB11C0", VA = "0x181AB27C0")]
    private float UpdateVisibilityLevel(BotOwner owner, float visibilityChangeSpeedK, float visibleTime, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024FA token=0x60024FA RVA=0x1AB27C0");
    }

    [Token(Token = "0x60024FB")]
    [Address(RVA = "0x1AB2850", Offset = "0x1AB1250", VA = "0x181AB2850")]
    private float UpdateVisibleTime(BotOwner owner, float deltaTime, bool isOnSenceAny)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024FB token=0x60024FB RVA=0x1AB2850");
    }

    [Token(Token = "0x60024FC")]
    [Address(RVA = "0x1AB2920", Offset = "0x1AB1320", VA = "0x181AB2920")]
    private EEnemyPartVisibleType GetVisibilityType(bool onSence, bool onSenceGreen)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024FC token=0x60024FC RVA=0x1AB2920");
    }

    [Token(Token = "0x60024FD")]
    [Address(RVA = "0x1AB2960", Offset = "0x1AB1360", VA = "0x181AB2960")]
    private void CheckLineOfSight(
        BotOwner owner,
        EnemyPart part,
        LayerMask lookSensorMask,
        float addSensorDistance,
        ref float visibilityChangeSpeedK
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024FD token=0x60024FD RVA=0x1AB2960");
    }

    [Token(Token = "0x60024FE")]
    [Address(RVA = "0x1AB2C50", Offset = "0x1AB1650", VA = "0x181AB2C50")]
    private void DoCastAndCacheObstacles(BotOwner botOwner, LayerMask lookSensorMask, Vector3 sensorOrigin, Vector3 partRaycastTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024FE token=0x60024FE RVA=0x1AB2C50");
    }

    [Token(Token = "0x60024FF")]
    [Address(RVA = "0x1AB3520", Offset = "0x1AB1F20", VA = "0x181AB3520")]
    private static bool OwnerFullInFoliage(BotOwner botOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060024FF token=0x60024FF RVA=0x1AB3520");
    }

    [Token(Token = "0x6002500")]
    [Address(RVA = "0x1AB35A0", Offset = "0x1AB1FA0", VA = "0x181AB35A0")]
    private static ELookObstacleType GetLookObstacleTypeAndCacheIt(
        Dictionary<GameObject, ELookObstacleType> lookObstaclesCache,
        Collider hittedCollider
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002500 token=0x6002500 RVA=0x1AB35A0");
    }

    [Token(Token = "0x6002501")]
    [Address(RVA = "0x1AB37C0", Offset = "0x1AB21C0", VA = "0x181AB37C0")]
    private void ProcessVisionObstacles(
        BotOwner botOwner,
        IPlayer enemyPlayer,
        Vector3 sensorOrigin,
        Vector3 raycastTargetPosition,
        Vector3 castDirection,
        float fullCastDistance,
        ref float visibilityChangeSpeedK
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002501 token=0x6002501 RVA=0x1AB37C0");
    }

    [Token(Token = "0x6002502")]
    [Address(RVA = "0x1AB3AA0", Offset = "0x1AB24A0", VA = "0x181AB3AA0")]
    private static float GetMaxPenetrationDepth(BotOwner botOwner, IPlayer enemyPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002502 token=0x6002502 RVA=0x1AB3AA0");
    }

    [Token(Token = "0x6002503")]
    [Address(RVA = "0x1AB3BA0", Offset = "0x1AB25A0", VA = "0x181AB3BA0")]
    private float CalculatePenetration(Vector3 sensorOrigin, Vector3 raycastTargetPosition, Vector3 castDirection, float fullCastDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002503 token=0x6002503 RVA=0x1AB3BA0");
    }

    [Token(Token = "0x6002504")]
    [Address(RVA = "0x1AB4080", Offset = "0x1AB2A80", VA = "0x181AB4080")]
    private void ProcessTransparentObstacle(IPlayer enemyPlayer, float fullCastDistance, float maxVisionPenetrationDepth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002504 token=0x6002504 RVA=0x1AB4080");
    }

    [Token(Token = "0x6002505")]
    [Address(RVA = "0x1AB4750", Offset = "0x1AB3150", VA = "0x181AB4750")]
    private static float SphereIntersectionLength(
        Vector3 center,
        float radius,
        Vector3 segmentStart,
        Vector3 segmentEnd,
        Vector3 castDirection,
        float castLength
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002505 token=0x6002505 RVA=0x1AB4750");
    }

    [Token(Token = "0x6002506")]
    [Address(RVA = "0x1AB4A40", Offset = "0x1AB3440", VA = "0x181AB4A40")]
    private static float CalcGreenK(float maxVisionPenetrationDepth, float dist, out bool greenTransparent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002506 token=0x6002506 RVA=0x1AB4A40");
    }

    [Token(Token = "0x6002507")]
    [Address(RVA = "0x1AB4AC0", Offset = "0x1AB34C0", VA = "0x181AB4AC0")]
    public void CheckCanShoot(BotOwner botOwner, EnemyPart enemyPart, bool checkOnlyIfVisible = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002507 token=0x6002507 RVA=0x1AB4AC0");
    }

    [Token(Token = "0x6002508")]
    [Address(RVA = "0x1AB50C0", Offset = "0x1AB3AC0", VA = "0x181AB50C0")]
    private Vector3 GetPartRaycastTarget(EnemyPart enemyPart, bool hasLineOfSight, Vector3 sensorOrigin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002508 token=0x6002508 RVA=0x1AB50C0");
    }

    [Token(Token = "0x6002509")]
    [Address(RVA = "0x1AB53B0", Offset = "0x1AB3DB0", VA = "0x181AB53B0")]
    public void AppendLogInfo(StringBuilder builder, LogLevel level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002509 token=0x6002509 RVA=0x1AB53B0");
    }
}
