// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200044B")]
public class PmcUsecLayer : BaseLogicLayer
{
    [Token(Token = "0x400162D")]
    protected const float _checkStatusPeriod = 1f;

    [Token(Token = "0x400162E")]
    protected const float DistToEnemyToCanRun = 10f;

    [Token(Token = "0x400162F")]
    [FieldOffset(Offset = "0x90")]
    protected float sDistToCloseToBoss;

    [Token(Token = "0x4001630")]
    [FieldOffset(Offset = "0x94")]
    protected float distToPointCloseToBoss;

    [Token(Token = "0x4001631")]
    [FieldOffset(Offset = "0x98")]
    protected float _nextCanCheckCoversNearBoss;

    [Token(Token = "0x4001632")]
    [FieldOffset(Offset = "0x9C")]
    protected bool _haveCoverNearBoss;

    [Token(Token = "0x4001633")]
    [FieldOffset(Offset = "0x9D")]
    protected bool erorrLoged;

    [Token(Token = "0x4001634")]
    [FieldOffset(Offset = "0xA0")]
    private Vector3 _sampled;

    [Token(Token = "0x4001635")]
    [FieldOffset(Offset = "0xB0")]
    private CustomNavigationPoint _coverNearBoss;

    [Token(Token = "0x4001636")]
    [FieldOffset(Offset = "0xB8")]
    private readonly BotFollower _botFollower;

    [Token(Token = "0x4001637")]
    [FieldOffset(Offset = "0xC0")]
    private float _nextTimeCheckCover;

    [Token(Token = "0x4001638")]
    [FieldOffset(Offset = "0xC4")]
    private float _lastEndGoToPoint;

    [Token(Token = "0x4001639")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private bool HaveCoverToShoot__BackingField;

    [Token(Token = "0x400163A")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private CustomNavigationPoint PointToShoot__BackingField;

    [Token(Token = "0x17000570")]
    public bool HaveCoverToShoot
    {
        [Token(Token = "0x6001F74")]
        [Address(RVA = "0x171B860", Offset = "0x171A260", VA = "0x18171B860")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001F74 nativeRVA=0x171B860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveCoverToShoot__BackingField;
        }
        [Token(Token = "0x6001F75")]
        [Address(RVA = "0x171B870", Offset = "0x171A270", VA = "0x18171B870")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001F75 nativeRVA=0x171B870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveCoverToShoot__BackingField = value;
        }
    }

    [Token(Token = "0x17000571")]
    public CustomNavigationPoint PointToShoot
    {
        [Token(Token = "0x6001F76")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001F76 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointToShoot__BackingField;
        }
        [Token(Token = "0x6001F77")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F77 token=0x6001F77 RVA=0x722D80"); }
    }

    [Token(Token = "0x6001F78")]
    [Address(RVA = "0x171B880", Offset = "0x171A280", VA = "0x18171B880")]
    public PmcUsecLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F78 token=0x6001F78 RVA=0x171B880");
    }

    [Token(Token = "0x6001F79")]
    [Address(RVA = "0x171B920", Offset = "0x171A320", VA = "0x18171B920", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F79 token=0x6001F79 RVA=0x171B920");
    }

    [Token(Token = "0x6001F7A")]
    [Address(RVA = "0x1727D50", Offset = "0x1726750", VA = "0x181727D50", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F7A token=0x6001F7A RVA=0x1727D50");
    }

    [Token(Token = "0x6001F7B")]
    [Address(RVA = "0x1729100", Offset = "0x1727B00", VA = "0x181729100")]
    public CustomNavigationPoint FollowerCheckData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F7B token=0x6001F7B RVA=0x1729100");
    }

    [Token(Token = "0x6001F7C")]
    [Address(RVA = "0x17294C0", Offset = "0x1727EC0", VA = "0x1817294C0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F7C token=0x6001F7C RVA=0x17294C0");
    }

    [Token(Token = "0x6001F7D")]
    [Address(RVA = "0x1729500", Offset = "0x1727F00", VA = "0x181729500")]
    protected void CheckCoversNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F7D token=0x6001F7D RVA=0x1729500");
    }

    [Token(Token = "0x6001F7E")]
    [Address(RVA = "0x1729900", Offset = "0x1728300", VA = "0x181729900")]
    protected void CheckEnemyStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F7E token=0x6001F7E RVA=0x1729900");
    }

    [Token(Token = "0x6001F7F")]
    [Address(RVA = "0x1729D50", Offset = "0x1728750", VA = "0x181729D50", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F7F token=0x6001F7F RVA=0x1729D50");
    }

    [Token(Token = "0x6001F80")]
    [Address(RVA = "0x171DCF0", Offset = "0x171C6F0", VA = "0x18171DCF0")]
    protected bool CanShootAndVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F80 token=0x6001F80 RVA=0x171DCF0");
    }

    [Token(Token = "0x6001F81")]
    [Address(RVA = "0x172A050", Offset = "0x1728A50", VA = "0x18172A050", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F81 token=0x6001F81 RVA=0x172A050");
    }

    [Token(Token = "0x6001F82")]
    [Address(RVA = "0x171DE40", Offset = "0x171C840", VA = "0x18171DE40", Slot = "117")]
    protected virtual bool ProtectWantKill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F82 token=0x6001F82 RVA=0x171DE40");
    }

    [Token(Token = "0x6001F83")]
    [Address(RVA = "0x171DEE0", Offset = "0x171C8E0", VA = "0x18171DEE0", Slot = "118")]
    protected virtual bool ProtectCareKill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F83 token=0x6001F83 RVA=0x171DEE0");
    }

    [Token(Token = "0x6001F84")]
    [Address(RVA = "0x172A130", Offset = "0x1728B30", VA = "0x18172A130", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F84 token=0x6001F84 RVA=0x172A130");
    }

    [Token(Token = "0x6001F85")]
    [Address(RVA = "0x172A250", Offset = "0x1728C50", VA = "0x18172A250", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F85 token=0x6001F85 RVA=0x172A250");
    }

    [Token(Token = "0x6001F86")]
    [Address(RVA = "0x172A360", Offset = "0x1728D60", VA = "0x18172A360", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F86 token=0x6001F86 RVA=0x172A360");
    }

    [Token(Token = "0x6001F87")]
    [Address(RVA = "0x172A450", Offset = "0x1728E50", VA = "0x18172A450", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F87 token=0x6001F87 RVA=0x172A450");
    }

    [Token(Token = "0x6001F88")]
    [Address(RVA = "0x172A500", Offset = "0x1728F00", VA = "0x18172A500")]
    private AICoreActionEnd SubEndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F88 token=0x6001F88 RVA=0x172A500");
    }

    [Token(Token = "0x6001F89")]
    [Address(RVA = "0x172A790", Offset = "0x1729190", VA = "0x18172A790", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F89 token=0x6001F89 RVA=0x172A790");
    }

    [Token(Token = "0x6001F8A")]
    [Address(RVA = "0x172A9A0", Offset = "0x17293A0", VA = "0x18172A9A0")]
    protected Vector3 GetBossPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F8A token=0x6001F8A RVA=0x172A9A0");
    }

    [Token(Token = "0x6001F8B")]
    [Address(RVA = "0x172AA70", Offset = "0x1729470", VA = "0x18172AA70")]
    private BotLogicDecision GoNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F8B token=0x6001F8B RVA=0x172AA70");
    }

    [Token(Token = "0x6001F8C")]
    [Address(RVA = "0x171ED50", Offset = "0x171D750", VA = "0x18171ED50")]
    private float LastSeenTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F8C token=0x6001F8C RVA=0x171ED50");
    }
}
