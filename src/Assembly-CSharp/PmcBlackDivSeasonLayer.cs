// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000446")]
public class PmcBlackDivSeasonLayer : BaseLogicLayer
{
    [Token(Token = "0x4001607")]
    protected const float _checkStatusPeriod = 1f;

    [Token(Token = "0x4001608")]
    protected const float DistToEnemyToCanRun = 10f;

    [Token(Token = "0x4001609")]
    [FieldOffset(Offset = "0x90")]
    protected float sDistToCloseToBoss;

    [Token(Token = "0x400160A")]
    [FieldOffset(Offset = "0x94")]
    protected float distToPointCloseToBoss;

    [Token(Token = "0x400160B")]
    [FieldOffset(Offset = "0x98")]
    protected float _nextCanCheckCoversNearBoss;

    [Token(Token = "0x400160C")]
    [FieldOffset(Offset = "0x9C")]
    protected bool _haveCoverNearBoss;

    [Token(Token = "0x400160D")]
    [FieldOffset(Offset = "0x9D")]
    protected bool erorrLoged;

    [Token(Token = "0x400160E")]
    [FieldOffset(Offset = "0x9E")]
    protected bool _canDoFlank;

    [Token(Token = "0x400160F")]
    [FieldOffset(Offset = "0xA0")]
    private Vector3 _sampled;

    [Token(Token = "0x4001610")]
    [FieldOffset(Offset = "0xB0")]
    private CustomNavigationPoint _coverNearBoss;

    [Token(Token = "0x4001611")]
    [FieldOffset(Offset = "0xB8")]
    private readonly BotFollower _botFollower;

    [Token(Token = "0x4001612")]
    [FieldOffset(Offset = "0xC0")]
    private float _nextTimeCheckCover;

    [Token(Token = "0x4001613")]
    [FieldOffset(Offset = "0xC4")]
    private float _lastEndGoToPoint;

    [Token(Token = "0x4001614")]
    private const float END_SHOOT_FLANK = 5f;

    [Token(Token = "0x4001615")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private bool HaveCoverToShoot__BackingField;

    [Token(Token = "0x4001616")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private CustomNavigationPoint PointToShoot__BackingField;

    [Token(Token = "0x1700056C")]
    public bool HaveCoverToShoot
    {
        [Token(Token = "0x6001F21")]
        [Address(RVA = "0x171B860", Offset = "0x171A260", VA = "0x18171B860")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001F21 nativeRVA=0x171B860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveCoverToShoot__BackingField;
        }
        [Token(Token = "0x6001F22")]
        [Address(RVA = "0x171B870", Offset = "0x171A270", VA = "0x18171B870")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001F22 nativeRVA=0x171B870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveCoverToShoot__BackingField = value;
        }
    }

    [Token(Token = "0x1700056D")]
    public CustomNavigationPoint PointToShoot
    {
        [Token(Token = "0x6001F23")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001F23 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointToShoot__BackingField;
        }
        [Token(Token = "0x6001F24")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F24 token=0x6001F24 RVA=0x722D80"); }
    }

    [Token(Token = "0x6001F25")]
    [Address(RVA = "0x1256190", Offset = "0x1254B90", VA = "0x181256190")]
    public PmcBlackDivSeasonLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F25 token=0x6001F25 RVA=0x1256190");
    }

    [Token(Token = "0x6001F26")]
    [Address(RVA = "0x171EDC0", Offset = "0x171D7C0", VA = "0x18171EDC0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F26 token=0x6001F26 RVA=0x171EDC0");
    }

    [Token(Token = "0x6001F27")]
    [Address(RVA = "0x171F070", Offset = "0x171DA70", VA = "0x18171F070", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F27 token=0x6001F27 RVA=0x171F070");
    }

    [Token(Token = "0x6001F28")]
    [Address(RVA = "0x17204B0", Offset = "0x171EEB0", VA = "0x1817204B0")]
    private bool IsFarDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F28 token=0x6001F28 RVA=0x17204B0");
    }

    [Token(Token = "0x6001F29")]
    [Address(RVA = "0x1720640", Offset = "0x171F040", VA = "0x181720640")]
    public CustomNavigationPoint FollowerCheckData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F29 token=0x6001F29 RVA=0x1720640");
    }

    [Token(Token = "0x6001F2A")]
    [Address(RVA = "0x1720A00", Offset = "0x171F400", VA = "0x181720A00", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F2A token=0x6001F2A RVA=0x1720A00");
    }

    [Token(Token = "0x6001F2B")]
    [Address(RVA = "0x1720A40", Offset = "0x171F440", VA = "0x181720A40")]
    protected void CheckCoversNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F2B token=0x6001F2B RVA=0x1720A40");
    }

    [Token(Token = "0x6001F2C")]
    [Address(RVA = "0x1720E40", Offset = "0x171F840", VA = "0x181720E40", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F2C token=0x6001F2C RVA=0x1720E40");
    }

    [Token(Token = "0x6001F2D")]
    [Address(RVA = "0x1721010", Offset = "0x171FA10", VA = "0x181721010", Slot = "37")]
    protected override AICoreActionEnd EndAttackMovingFlank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F2D token=0x6001F2D RVA=0x1721010");
    }

    [Token(Token = "0x6001F2E")]
    [Address(RVA = "0x17211B0", Offset = "0x171FBB0", VA = "0x1817211B0")]
    protected void CheckEnemyStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F2E token=0x6001F2E RVA=0x17211B0");
    }

    [Token(Token = "0x6001F2F")]
    [Address(RVA = "0x1721600", Offset = "0x1720000", VA = "0x181721600", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F2F token=0x6001F2F RVA=0x1721600");
    }

    [Token(Token = "0x6001F30")]
    [Address(RVA = "0x171DCF0", Offset = "0x171C6F0", VA = "0x18171DCF0")]
    protected bool CanShootAndVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F30 token=0x6001F30 RVA=0x171DCF0");
    }

    [Token(Token = "0x6001F31")]
    [Address(RVA = "0x1721900", Offset = "0x1720300", VA = "0x181721900", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F31 token=0x6001F31 RVA=0x1721900");
    }

    [Token(Token = "0x6001F32")]
    [Address(RVA = "0x171DE40", Offset = "0x171C840", VA = "0x18171DE40", Slot = "117")]
    protected virtual bool ProtectWantKill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F32 token=0x6001F32 RVA=0x171DE40");
    }

    [Token(Token = "0x6001F33")]
    [Address(RVA = "0x171DEE0", Offset = "0x171C8E0", VA = "0x18171DEE0", Slot = "118")]
    protected virtual bool ProtectCareKill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F33 token=0x6001F33 RVA=0x171DEE0");
    }

    [Token(Token = "0x6001F34")]
    [Address(RVA = "0x17219E0", Offset = "0x17203E0", VA = "0x1817219E0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F34 token=0x6001F34 RVA=0x17219E0");
    }

    [Token(Token = "0x6001F35")]
    [Address(RVA = "0x1721B00", Offset = "0x1720500", VA = "0x181721B00", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F35 token=0x6001F35 RVA=0x1721B00");
    }

    [Token(Token = "0x6001F36")]
    [Address(RVA = "0x1721C10", Offset = "0x1720610", VA = "0x181721C10", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F36 token=0x6001F36 RVA=0x1721C10");
    }

    [Token(Token = "0x6001F37")]
    [Address(RVA = "0x1721D00", Offset = "0x1720700", VA = "0x181721D00", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F37 token=0x6001F37 RVA=0x1721D00");
    }

    [Token(Token = "0x6001F38")]
    [Address(RVA = "0x1721DB0", Offset = "0x17207B0", VA = "0x181721DB0")]
    private AICoreActionEnd SubEndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F38 token=0x6001F38 RVA=0x1721DB0");
    }

    [Token(Token = "0x6001F39")]
    [Address(RVA = "0x1722040", Offset = "0x1720A40", VA = "0x181722040", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F39 token=0x6001F39 RVA=0x1722040");
    }

    [Token(Token = "0x6001F3A")]
    [Address(RVA = "0x1722250", Offset = "0x1720C50", VA = "0x181722250")]
    protected Vector3 GetBossPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F3A token=0x6001F3A RVA=0x1722250");
    }

    [Token(Token = "0x6001F3B")]
    [Address(RVA = "0x1722320", Offset = "0x1720D20", VA = "0x181722320")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> GoNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F3B token=0x6001F3B RVA=0x1722320");
    }

    [Token(Token = "0x6001F3C")]
    [Address(RVA = "0x171ED50", Offset = "0x171D750", VA = "0x18171ED50")]
    private float LastSeenTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F3C token=0x6001F3C RVA=0x171ED50");
    }
}
