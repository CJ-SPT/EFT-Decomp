// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x20004B6")]
public class BossKolontayLayersStrategy : BaseBrain
{
    [Token(Token = "0x20004B7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x40019A4")]
        [FieldOffset(Offset = "0x10")]
        public IBotOwner mem;

        [Token(Token = "0x6002301")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002301 token=0x6002301 RVA=0x6C2000");
        }

        [Token(Token = "0x6002302")]
        [Address(RVA = "0x1A81B70", Offset = "0x1A80570", VA = "0x181A81B70")]
        internal void _003CAllTrySay_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002302 token=0x6002302 RVA=0x1A81B70");
        }
    }

    [Token(Token = "0x4001999")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x400199A")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x400199B")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x400199C")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x400199D")]
    private const int ENEMY_LOGIC_SOLO = 7;

    [Token(Token = "0x400199E")]
    private const int ENEMY_LOGIC_PROTECT = 8;

    [Token(Token = "0x400199F")]
    private const int ENEMY_NOT_MY_HOUSE = 11;

    [Token(Token = "0x40019A0")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x40019A1")]
    private const float ENEMY_TO_DISTANCE_TO_STOP_MELEE = 5f;

    [Token(Token = "0x40019A2")]
    [FieldOffset(Offset = "0x58")]
    private BossKolontaySoloFight _soloFightLayer;

    [Token(Token = "0x40019A3")]
    [FieldOffset(Offset = "0x60")]
    private BossKolontayFightLayer _fightLayer;

    [Token(Token = "0x60022F9")]
    [Address(RVA = "0x1A80C70", Offset = "0x1A7F670", VA = "0x181A80C70")]
    public BossKolontayLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022F9 token=0x60022F9 RVA=0x1A80C70");
    }

    [Token(Token = "0x60022FA")]
    [Address(RVA = "0x1A81270", Offset = "0x1A7FC70", VA = "0x181A81270")]
    private void OnTryHit(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022FA token=0x60022FA RVA=0x1A81270");
    }

    [Token(Token = "0x60022FB")]
    [Address(RVA = "0x1A81280", Offset = "0x1A7FC80", VA = "0x181A81280")]
    private void AllTrySay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022FB token=0x60022FB RVA=0x1A81280");
    }

    [Token(Token = "0x60022FC")]
    [Address(RVA = "0x1A81510", Offset = "0x1A7FF10", VA = "0x181A81510")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022FC token=0x60022FC RVA=0x1A81510");
    }

    [Token(Token = "0x60022FD")]
    [Address(RVA = "0x1A81590", Offset = "0x1A7FF90", VA = "0x181A81590", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022FD token=0x60022FD RVA=0x1A81590");
    }

    [Token(Token = "0x60022FE")]
    [Address(RVA = "0x1A81600", Offset = "0x1A80000", VA = "0x181A81600")]
    private void OnBeingHit(DamageInfo damageInfo, EBodyPart bodyPart, float damageReducedByArmor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022FE token=0x60022FE RVA=0x1A81600");
    }

    [Token(Token = "0x60022FF")]
    [Address(RVA = "0x1A81890", Offset = "0x1A80290", VA = "0x181A81890", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022FF token=0x60022FF RVA=0x1A81890");
    }

    [Token(Token = "0x6002300")]
    [Address(RVA = "0x1A81B30", Offset = "0x1A80530", VA = "0x181A81B30", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002300 token=0x6002300 RVA=0x1A81B30");
    }
}
