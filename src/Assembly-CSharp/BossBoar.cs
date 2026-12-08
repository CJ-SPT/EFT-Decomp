// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002D5")]
public class BossBoar : ABossLogic, IBossAskingForSuppress
{
    [Token(Token = "0x20002D6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x4000EB7")]
        [FieldOffset(Offset = "0x10")]
        public BotOwner bot;

        [Token(Token = "0x4000EB8")]
        [FieldOffset(Offset = "0x18")]
        public BossBoar _003C_003E4__this;

        [Token(Token = "0x6001112")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001112 token=0x6001112 RVA=0x6C2000");
        }

        [Token(Token = "0x6001113")]
        [Address(RVA = "0x2451F30", Offset = "0x2450930", VA = "0x182451F30")]
        internal void _003COnBotAdd_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001113 token=0x6001113 RVA=0x2451F30");
        }
    }

    [Token(Token = "0x20002D7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x4000EB9")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 posToSuppress;

        [Token(Token = "0x4000EBA")]
        [FieldOffset(Offset = "0x20")]
        public Func<Vector3> _003C_003E9__0;

        [Token(Token = "0x6001114")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001114 token=0x6001114 RVA=0x6C2000");
        }

        [Token(Token = "0x6001115")]
        [Address(RVA = "0xBDCA10", Offset = "0xBDB410", VA = "0x180BDCA10")]
        internal Vector3 _003COnBulletNear_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001115 token=0x6001115 RVA=0xBDCA10");
        }
    }

    [Token(Token = "0x4000EA7")]
    private const float BOSS_HIT_RUSH_PERIOD = 10f;

    [Token(Token = "0x4000EA8")]
    private const float CHECK_SMOKE_PERIOD = 4f;

    [Token(Token = "0x4000EA9")]
    private const float DIST_TO_ATTACK_NOW = 30f;

    [Token(Token = "0x4000EAA")]
    private const string EVENT_ID = "BossBoarBorn";

    [Token(Token = "0x4000EAB")]
    private const int NEED_ENEMIES_TO_SMOKE = 2;

    [Token(Token = "0x4000EAC")]
    private const float PERIOD_SUPPRESS = 5f;

    [Token(Token = "0x4000EAD")]
    private const float PeriodToStopHoldAndAttack = 5f;

    [Token(Token = "0x4000EAE")]
    private const float SDIST_TO_SUPPRESS_AGS = 6400f;

    [Token(Token = "0x4000EAF")]
    [FieldOffset(Offset = "0x20")]
    public float _lastTimeHit;

    [Token(Token = "0x4000EB0")]
    [FieldOffset(Offset = "0x24")]
    private float _nextPossibleSuppress;

    [Token(Token = "0x4000EB1")]
    [FieldOffset(Offset = "0x28")]
    private float _nextSmokeCheck;

    [Token(Token = "0x4000EB2")]
    [FieldOffset(Offset = "0x2C")]
    private readonly float _periodToStopHoldAndAttack;

    [Token(Token = "0x4000EB3")]
    [FieldOffset(Offset = "0x30")]
    private float _lastFollowerStartAttack;

    [Token(Token = "0x4000EB4")]
    [FieldOffset(Offset = "0x34")]
    private float _lastGoalSetted;

    [Token(Token = "0x4000EB5")]
    [FieldOffset(Offset = "0x38")]
    private float _endWantSuppress;

    [Token(Token = "0x4000EB6")]
    [FieldOffset(Offset = "0x3C")]
    private float _nextPossibleWant;

    [Token(Token = "0x1700042F")]
    public bool IsHitted
    {
        [Token(Token = "0x6001100")]
        [Address(RVA = "0x244FC80", Offset = "0x244E680", VA = "0x18244FC80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001100 token=0x6001100 RVA=0x244FC80"); }
    }

    [Token(Token = "0x6001101")]
    [Address(RVA = "0x244FCE0", Offset = "0x244E6E0", VA = "0x18244FCE0")]
    public BossBoar(BotOwner owner, BotBoss bossLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001101 token=0x6001101 RVA=0x244FCE0");
    }

    [Token(Token = "0x6001102")]
    [Address(RVA = "0xA6E240", Offset = "0xA6CC40", VA = "0x180A6E240")]
    public void StartMoveToAttackPoint(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001102 token=0x6001102 RVA=0xA6E240");
    }

    [Token(Token = "0x6001103")]
    [Address(RVA = "0x244FDC0", Offset = "0x244E7C0", VA = "0x18244FDC0")]
    public bool CanStartMoveToAttackPoint(BotOwner askingBot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001103 token=0x6001103 RVA=0x244FDC0");
    }

    [Token(Token = "0x6001104")]
    [Address(RVA = "0x244FE90", Offset = "0x244E890", VA = "0x18244FE90", Slot = "5")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001104 token=0x6001104 RVA=0x244FE90");
    }

    [Token(Token = "0x6001105")]
    [Address(RVA = "0x24506B0", Offset = "0x244F0B0", VA = "0x1824506B0", Slot = "6")]
    public override void BossLogicUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001105 token=0x6001105 RVA=0x24506B0");
    }

    [Token(Token = "0x6001106")]
    [Address(RVA = "0x73DD90", Offset = "0x73C790", VA = "0x18073DD90", Slot = "4")]
    public override void SetPatrolMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001106 token=0x6001106 RVA=0x73DD90");
    }

    [Token(Token = "0x6001107")]
    [Address(RVA = "0x24506C0", Offset = "0x244F0C0", VA = "0x1824506C0", Slot = "10")]
    public bool WantSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001107 token=0x6001107 RVA=0x24506C0");
    }

    [Token(Token = "0x6001108")]
    [Address(RVA = "0x2450720", Offset = "0x244F120", VA = "0x182450720", Slot = "11")]
    public void SetWantSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001108 token=0x6001108 RVA=0x2450720");
    }

    [Token(Token = "0x6001109")]
    [Address(RVA = "0x2450820", Offset = "0x244F220", VA = "0x182450820", Slot = "12")]
    public void ReportEnemy(IPlayer enemy, Vector3 enemypos, EEnemyPartVisibleType visibleType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001109 token=0x6001109 RVA=0x2450820");
    }

    [Token(Token = "0x600110A")]
    [Address(RVA = "0x926400", Offset = "0x924E00", VA = "0x180926400")]
    private void OnBossGetHit(DamageInfo arg1, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600110A token=0x600110A RVA=0x926400");
    }

    [Token(Token = "0x600110B")]
    [Address(RVA = "0x24508E0", Offset = "0x244F2E0", VA = "0x1824508E0")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600110B token=0x600110B RVA=0x24508E0");
    }

    [Token(Token = "0x600110C")]
    [Address(RVA = "0x2450970", Offset = "0x244F370", VA = "0x182450970")]
    private void OnBotAdd(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600110C token=0x600110C RVA=0x2450970");
    }

    [Token(Token = "0x600110D")]
    [Address(RVA = "0x2450B90", Offset = "0x244F590", VA = "0x182450B90")]
    private void OnBulletNear(BotOwner bot, IPlayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600110D token=0x600110D RVA=0x2450B90");
    }

    [Token(Token = "0x600110E")]
    [Address(RVA = "0x2450FF0", Offset = "0x244F9F0", VA = "0x182450FF0")]
    private void OnFollowerStatusChange(IBotOwner follower, FollowerStatusChange status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600110E token=0x600110E RVA=0x2450FF0");
    }

    [Token(Token = "0x600110F")]
    [Address(RVA = "0x2451110", Offset = "0x244FB10", VA = "0x182451110")]
    private void CheckingSmokeGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600110F token=0x600110F RVA=0x2451110");
    }

    [Token(Token = "0x6001110")]
    [Address(RVA = "0x2451A80", Offset = "0x2450480", VA = "0x182451A80")]
    private bool HaveSmokeGrenade(IBotOwner mem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001110 token=0x6001110 RVA=0x2451A80");
    }

    [Token(Token = "0x6001111")]
    [Address(RVA = "0x2451AE0", Offset = "0x24504E0", VA = "0x182451AE0", Slot = "8")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001111 token=0x6001111 RVA=0x2451AE0");
    }
}
