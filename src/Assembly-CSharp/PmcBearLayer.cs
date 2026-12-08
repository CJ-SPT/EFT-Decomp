// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000445")]
public class PmcBearLayer : BaseLogicLayer
{
    [Token(Token = "0x40015F9")]
    protected const float _checkStatusPeriod = 1f;

    [Token(Token = "0x40015FA")]
    protected const float DistToEnemyToCanRun = 10f;

    [Token(Token = "0x40015FB")]
    [FieldOffset(Offset = "0x90")]
    protected float sDistToCloseToBoss;

    [Token(Token = "0x40015FC")]
    [FieldOffset(Offset = "0x94")]
    protected float distToPointCloseToBoss;

    [Token(Token = "0x40015FD")]
    [FieldOffset(Offset = "0x98")]
    protected float _nextCanCheckCoversNearBoss;

    [Token(Token = "0x40015FE")]
    [FieldOffset(Offset = "0x9C")]
    protected bool _haveCoverNearBoss;

    [Token(Token = "0x40015FF")]
    [FieldOffset(Offset = "0x9D")]
    protected bool erorrLoged;

    [Token(Token = "0x4001600")]
    [FieldOffset(Offset = "0xA0")]
    private Vector3 _sampled;

    [Token(Token = "0x4001601")]
    [FieldOffset(Offset = "0xB0")]
    private CustomNavigationPoint _coverNearBoss;

    [Token(Token = "0x4001602")]
    [FieldOffset(Offset = "0xB8")]
    private readonly BotFollower _botFollower;

    [Token(Token = "0x4001603")]
    [FieldOffset(Offset = "0xC0")]
    private float _nextTimeCheckCover;

    [Token(Token = "0x4001604")]
    [FieldOffset(Offset = "0xC4")]
    private float _lastEndGoToPoint;

    [Token(Token = "0x4001605")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private bool HaveCoverToShoot__BackingField;

    [Token(Token = "0x4001606")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private CustomNavigationPoint PointToShoot__BackingField;

    [Token(Token = "0x1700056A")]
    public bool HaveCoverToShoot
    {
        [Token(Token = "0x6001F08")]
        [Address(RVA = "0x171B860", Offset = "0x171A260", VA = "0x18171B860")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001F08 nativeRVA=0x171B860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HaveCoverToShoot__BackingField;
        }
        [Token(Token = "0x6001F09")]
        [Address(RVA = "0x171B870", Offset = "0x171A270", VA = "0x18171B870")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001F09 nativeRVA=0x171B870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HaveCoverToShoot__BackingField = value;
        }
    }

    [Token(Token = "0x1700056B")]
    public CustomNavigationPoint PointToShoot
    {
        [Token(Token = "0x6001F0A")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001F0A nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointToShoot__BackingField;
        }
        [Token(Token = "0x6001F0B")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F0B token=0x6001F0B RVA=0x722D80"); }
    }

    [Token(Token = "0x6001F0C")]
    [Address(RVA = "0x171B880", Offset = "0x171A280", VA = "0x18171B880")]
    public PmcBearLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F0C token=0x6001F0C RVA=0x171B880");
    }

    [Token(Token = "0x6001F0D")]
    [Address(RVA = "0x171B920", Offset = "0x171A320", VA = "0x18171B920", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F0D token=0x6001F0D RVA=0x171B920");
    }

    [Token(Token = "0x6001F0E")]
    [Address(RVA = "0x171B9F0", Offset = "0x171A3F0", VA = "0x18171B9F0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F0E token=0x6001F0E RVA=0x171B9F0");
    }

    [Token(Token = "0x6001F0F")]
    [Address(RVA = "0x171CDA0", Offset = "0x171B7A0", VA = "0x18171CDA0")]
    public CustomNavigationPoint FollowerCheckData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F0F token=0x6001F0F RVA=0x171CDA0");
    }

    [Token(Token = "0x6001F10")]
    [Address(RVA = "0x171D160", Offset = "0x171BB60", VA = "0x18171D160", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F10 token=0x6001F10 RVA=0x171D160");
    }

    [Token(Token = "0x6001F11")]
    [Address(RVA = "0x171D1A0", Offset = "0x171BBA0", VA = "0x18171D1A0")]
    protected void CheckCoversNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F11 token=0x6001F11 RVA=0x171D1A0");
    }

    [Token(Token = "0x6001F12")]
    [Address(RVA = "0x171D5A0", Offset = "0x171BFA0", VA = "0x18171D5A0")]
    protected void CheckEnemyStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F12 token=0x6001F12 RVA=0x171D5A0");
    }

    [Token(Token = "0x6001F13")]
    [Address(RVA = "0x171D9F0", Offset = "0x171C3F0", VA = "0x18171D9F0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F13 token=0x6001F13 RVA=0x171D9F0");
    }

    [Token(Token = "0x6001F14")]
    [Address(RVA = "0x171DCF0", Offset = "0x171C6F0", VA = "0x18171DCF0")]
    protected bool CanShootAndVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F14 token=0x6001F14 RVA=0x171DCF0");
    }

    [Token(Token = "0x6001F15")]
    [Address(RVA = "0x171DD60", Offset = "0x171C760", VA = "0x18171DD60", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F15 token=0x6001F15 RVA=0x171DD60");
    }

    [Token(Token = "0x6001F16")]
    [Address(RVA = "0x171DE40", Offset = "0x171C840", VA = "0x18171DE40", Slot = "117")]
    protected virtual bool ProtectWantKill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F16 token=0x6001F16 RVA=0x171DE40");
    }

    [Token(Token = "0x6001F17")]
    [Address(RVA = "0x171DEE0", Offset = "0x171C8E0", VA = "0x18171DEE0", Slot = "118")]
    protected virtual bool ProtectCareKill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F17 token=0x6001F17 RVA=0x171DEE0");
    }

    [Token(Token = "0x6001F18")]
    [Address(RVA = "0x171DFB0", Offset = "0x171C9B0", VA = "0x18171DFB0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F18 token=0x6001F18 RVA=0x171DFB0");
    }

    [Token(Token = "0x6001F19")]
    [Address(RVA = "0x171E0D0", Offset = "0x171CAD0", VA = "0x18171E0D0", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F19 token=0x6001F19 RVA=0x171E0D0");
    }

    [Token(Token = "0x6001F1A")]
    [Address(RVA = "0x171E1E0", Offset = "0x171CBE0", VA = "0x18171E1E0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F1A token=0x6001F1A RVA=0x171E1E0");
    }

    [Token(Token = "0x6001F1B")]
    [Address(RVA = "0x171E2D0", Offset = "0x171CCD0", VA = "0x18171E2D0", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F1B token=0x6001F1B RVA=0x171E2D0");
    }

    [Token(Token = "0x6001F1C")]
    [Address(RVA = "0x171E380", Offset = "0x171CD80", VA = "0x18171E380")]
    private AICoreActionEnd SubEndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F1C token=0x6001F1C RVA=0x171E380");
    }

    [Token(Token = "0x6001F1D")]
    [Address(RVA = "0x171E610", Offset = "0x171D010", VA = "0x18171E610", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F1D token=0x6001F1D RVA=0x171E610");
    }

    [Token(Token = "0x6001F1E")]
    [Address(RVA = "0x171E820", Offset = "0x171D220", VA = "0x18171E820")]
    protected Vector3 GetBossPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F1E token=0x6001F1E RVA=0x171E820");
    }

    [Token(Token = "0x6001F1F")]
    [Address(RVA = "0x171E8F0", Offset = "0x171D2F0", VA = "0x18171E8F0")]
    private BotLogicDecision GoNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F1F token=0x6001F1F RVA=0x171E8F0");
    }

    [Token(Token = "0x6001F20")]
    [Address(RVA = "0x171ED50", Offset = "0x171D750", VA = "0x18171ED50")]
    private float LastSeenTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F20 token=0x6001F20 RVA=0x171ED50");
    }
}
