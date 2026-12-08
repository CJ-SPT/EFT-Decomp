// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000448")]
public class PmcLayer : BaseLogicLayer
{
    [Token(Token = "0x400161A")]
    protected const float _checkStatusPeriod = 1f;

    [Token(Token = "0x400161B")]
    protected const float DistToEnemyToCanRun = 10f;

    [Token(Token = "0x400161C")]
    [FieldOffset(Offset = "0x90")]
    protected float sDistToCloseToBoss;

    [Token(Token = "0x400161D")]
    [FieldOffset(Offset = "0x94")]
    protected float distToPointCloseToBoss;

    [Token(Token = "0x400161E")]
    [FieldOffset(Offset = "0x98")]
    protected float _nextCanCheckCoversNearBoss;

    [Token(Token = "0x400161F")]
    [FieldOffset(Offset = "0x9C")]
    protected bool _haveCoverNearBoss;

    [Token(Token = "0x4001620")]
    [FieldOffset(Offset = "0x9D")]
    protected bool erorrLoged;

    [Token(Token = "0x4001621")]
    [FieldOffset(Offset = "0x9E")]
    protected bool _canDoFlank;

    [Token(Token = "0x4001622")]
    [FieldOffset(Offset = "0xA0")]
    private Vector3 _sampled;

    [Token(Token = "0x4001623")]
    [FieldOffset(Offset = "0xB0")]
    private CustomNavigationPoint _coverNearBoss;

    [Token(Token = "0x4001624")]
    [FieldOffset(Offset = "0xB8")]
    private readonly BotFollower _botFollower;

    [Token(Token = "0x4001625")]
    [FieldOffset(Offset = "0xC0")]
    private float _nextTimeCheckCover;

    [Token(Token = "0x4001626")]
    [FieldOffset(Offset = "0xC4")]
    private float _lastEndGoToPoint;

    [Token(Token = "0x4001627")]
    private const float END_SHOOT_FLANK = 5f;

    [Token(Token = "0x4001628")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private bool HaveCoverToShoot__BackingField;

    [Token(Token = "0x4001629")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private CustomNavigationPoint PointToShoot__BackingField;

    [Token(Token = "0x1700056E")]
    public bool HaveCoverToShoot
    {
        [Token(Token = "0x6001F4A")]
        [Address(RVA = "0x171B860", Offset = "0x171A260", VA = "0x18171B860")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001F4A nativeRVA=0x171B860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveCoverToShoot__BackingField;
        }
        [Token(Token = "0x6001F4B")]
        [Address(RVA = "0x171B870", Offset = "0x171A270", VA = "0x18171B870")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001F4B nativeRVA=0x171B870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveCoverToShoot__BackingField = value;
        }
    }

    [Token(Token = "0x1700056F")]
    public CustomNavigationPoint PointToShoot
    {
        [Token(Token = "0x6001F4C")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001F4C nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointToShoot__BackingField;
        }
        [Token(Token = "0x6001F4D")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F4D token=0x6001F4D RVA=0x722D80"); }
    }

    [Token(Token = "0x6001F4E")]
    [Address(RVA = "0x1256190", Offset = "0x1254B90", VA = "0x181256190")]
    public PmcLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F4E token=0x6001F4E RVA=0x1256190");
    }

    [Token(Token = "0x6001F4F")]
    [Address(RVA = "0x171B920", Offset = "0x171A320", VA = "0x18171B920", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F4F token=0x6001F4F RVA=0x171B920");
    }

    [Token(Token = "0x6001F50")]
    [Address(RVA = "0x17239B0", Offset = "0x17223B0", VA = "0x1817239B0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F50 token=0x6001F50 RVA=0x17239B0");
    }

    [Token(Token = "0x6001F51")]
    [Address(RVA = "0x1724E00", Offset = "0x1723800", VA = "0x181724E00")]
    public CustomNavigationPoint FollowerCheckData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F51 token=0x6001F51 RVA=0x1724E00");
    }

    [Token(Token = "0x6001F52")]
    [Address(RVA = "0x17251C0", Offset = "0x1723BC0", VA = "0x1817251C0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F52 token=0x6001F52 RVA=0x17251C0");
    }

    [Token(Token = "0x6001F53")]
    [Address(RVA = "0x1725200", Offset = "0x1723C00", VA = "0x181725200")]
    protected void CheckCoversNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F53 token=0x6001F53 RVA=0x1725200");
    }

    [Token(Token = "0x6001F54")]
    [Address(RVA = "0x1725600", Offset = "0x1724000", VA = "0x181725600", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F54 token=0x6001F54 RVA=0x1725600");
    }

    [Token(Token = "0x6001F55")]
    [Address(RVA = "0x17257D0", Offset = "0x17241D0", VA = "0x1817257D0", Slot = "37")]
    protected override AICoreActionEnd EndAttackMovingFlank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F55 token=0x6001F55 RVA=0x17257D0");
    }

    [Token(Token = "0x6001F56")]
    [Address(RVA = "0x1725970", Offset = "0x1724370", VA = "0x181725970")]
    protected void CheckEnemyStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F56 token=0x6001F56 RVA=0x1725970");
    }

    [Token(Token = "0x6001F57")]
    [Address(RVA = "0x1725DC0", Offset = "0x17247C0", VA = "0x181725DC0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F57 token=0x6001F57 RVA=0x1725DC0");
    }

    [Token(Token = "0x6001F58")]
    [Address(RVA = "0x171DCF0", Offset = "0x171C6F0", VA = "0x18171DCF0")]
    protected bool CanShootAndVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F58 token=0x6001F58 RVA=0x171DCF0");
    }

    [Token(Token = "0x6001F59")]
    [Address(RVA = "0x17260C0", Offset = "0x1724AC0", VA = "0x1817260C0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F59 token=0x6001F59 RVA=0x17260C0");
    }

    [Token(Token = "0x6001F5A")]
    [Address(RVA = "0x171DE40", Offset = "0x171C840", VA = "0x18171DE40", Slot = "117")]
    protected virtual bool ProtectWantKill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F5A token=0x6001F5A RVA=0x171DE40");
    }

    [Token(Token = "0x6001F5B")]
    [Address(RVA = "0x171DEE0", Offset = "0x171C8E0", VA = "0x18171DEE0", Slot = "118")]
    protected virtual bool ProtectCareKill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F5B token=0x6001F5B RVA=0x171DEE0");
    }

    [Token(Token = "0x6001F5C")]
    [Address(RVA = "0x17261A0", Offset = "0x1724BA0", VA = "0x1817261A0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F5C token=0x6001F5C RVA=0x17261A0");
    }

    [Token(Token = "0x6001F5D")]
    [Address(RVA = "0x17262C0", Offset = "0x1724CC0", VA = "0x1817262C0", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F5D token=0x6001F5D RVA=0x17262C0");
    }

    [Token(Token = "0x6001F5E")]
    [Address(RVA = "0x17263D0", Offset = "0x1724DD0", VA = "0x1817263D0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F5E token=0x6001F5E RVA=0x17263D0");
    }

    [Token(Token = "0x6001F5F")]
    [Address(RVA = "0x17264C0", Offset = "0x1724EC0", VA = "0x1817264C0", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F5F token=0x6001F5F RVA=0x17264C0");
    }

    [Token(Token = "0x6001F60")]
    [Address(RVA = "0x1726570", Offset = "0x1724F70", VA = "0x181726570")]
    private AICoreActionEnd SubEndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F60 token=0x6001F60 RVA=0x1726570");
    }

    [Token(Token = "0x6001F61")]
    [Address(RVA = "0x1726800", Offset = "0x1725200", VA = "0x181726800", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F61 token=0x6001F61 RVA=0x1726800");
    }

    [Token(Token = "0x6001F62")]
    [Address(RVA = "0x1726A10", Offset = "0x1725410", VA = "0x181726A10")]
    protected Vector3 GetBossPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F62 token=0x6001F62 RVA=0x1726A10");
    }

    [Token(Token = "0x6001F63")]
    [Address(RVA = "0x1726AE0", Offset = "0x17254E0", VA = "0x181726AE0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> GoNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F63 token=0x6001F63 RVA=0x1726AE0");
    }

    [Token(Token = "0x6001F64")]
    [Address(RVA = "0x171ED50", Offset = "0x171D750", VA = "0x18171ED50")]
    private float LastSeenTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F64 token=0x6001F64 RVA=0x171ED50");
    }
}
