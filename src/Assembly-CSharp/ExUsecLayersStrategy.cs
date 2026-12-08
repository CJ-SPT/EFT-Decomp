// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004A4")]
public class ExUsecLayersStrategy : ExUsecAbstractStrategy
{
    [Token(Token = "0x20004A5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_0
    {
        [Token(Token = "0x400190F")]
        [FieldOffset(Offset = "0x10")]
        public EnemyInfo enemy;

        [Token(Token = "0x60022B1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022B1 token=0x60022B1 RVA=0x6C2000");
        }

        [Token(Token = "0x60022B2")]
        [Address(RVA = "0x10ADB30", Offset = "0x10AC530", VA = "0x1810ADB30")]
        internal Vector3 _003CFindToSuppressForMG_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022B2 token=0x60022B2 RVA=0x10ADB30");
        }
    }

    [Token(Token = "0x20004A6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass48_0
    {
        [Token(Token = "0x4001910")]
        [FieldOffset(Offset = "0x10")]
        public KeyValuePair<IPlayer, EnemyInfo> enemyInfo;

        [Token(Token = "0x60022B3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass48_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022B3 token=0x60022B3 RVA=0x6C2000");
        }

        [Token(Token = "0x60022B4")]
        [Address(RVA = "0x1A7B0F0", Offset = "0x1A79AF0", VA = "0x181A7B0F0")]
        internal Vector3 _003CFindToSuppressForGrenade_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022B4 token=0x60022B4 RVA=0x1A7B0F0");
        }
    }

    [Token(Token = "0x40018EE")]
    private const float AGGRESSION_TO_ASSAULTS_SDIST = 2500f;

    [Token(Token = "0x40018EF")]
    private const float ACTIVATE_STATIONARY_IFNO_ENEMY_SEC = 45f;

    [Token(Token = "0x40018F0")]
    private const float ACTIVATE_STATIONARY_NOVISIBLE_ENEMY_SEC = 60f;

    [Token(Token = "0x40018F1")]
    private const float CANT_SHOOT_TO_LEAVE_DIST = 50f;

    [Token(Token = "0x40018F2")]
    private const float CANT_SHOOT_TO_LEAVE_PERIOD = 3f;

    [Token(Token = "0x40018F3")]
    private const float DIST_TO_DROP_STATIONARY_BY_SOUND = 10f;

    [Token(Token = "0x40018F4")]
    private const float MAX_DIST_TO_SUPPRESS = 250f;

    [Token(Token = "0x40018F5")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x40018F6")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x40018F7")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x40018F8")]
    private const int PATROL_REQUEST = 4;

    [Token(Token = "0x40018F9")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x40018FA")]
    private const int ENEMY_LOGIC2 = 6;

    [Token(Token = "0x40018FB")]
    private const int PATROL_FOLLOWER_LOGIC = 7;

    [Token(Token = "0x40018FC")]
    private const int PATROL_UTILITY = 8;

    [Token(Token = "0x40018FD")]
    private const int FIGHT_REQUEST = 9;

    [Token(Token = "0x40018FE")]
    private const int STATIONARY_LAYER = 10;

    [Token(Token = "0x40018FF")]
    private const int MALFUNCTION_LAYER = 11;

    [Token(Token = "0x4001900")]
    private const int WARNS_LAYER = 12;

    [Token(Token = "0x4001901")]
    private const int KHOROVOD_CHRISTMAS_EVENT_LAYER = 13;

    [Token(Token = "0x4001902")]
    private const int EXUSEC_REQUEST = 15;

    [Token(Token = "0x4001903")]
    private const int FORCE_ATTACK_LAYER = 17;

    [Token(Token = "0x4001904")]
    [FieldOffset(Offset = "0x60")]
    private float _canFightNoStationary;

    [Token(Token = "0x4001905")]
    [FieldOffset(Offset = "0x64")]
    private float _nextCheckForSupperss;

    [Token(Token = "0x4001906")]
    [FieldOffset(Offset = "0x68")]
    private readonly bool _canUseStationary;

    [Token(Token = "0x4001907")]
    [FieldOffset(Offset = "0x69")]
    private bool _isStationaryActivated;

    [Token(Token = "0x4001908")]
    [FieldOffset(Offset = "0x6A")]
    private readonly bool _isGrenade;

    [Token(Token = "0x4001909")]
    [FieldOffset(Offset = "0x6B")]
    private readonly bool _tryFindForSuppress;

    [Token(Token = "0x400190A")]
    [FieldOffset(Offset = "0x70")]
    private readonly StationaryWeaponLink _stationaryClose;

    [Token(Token = "0x400190B")]
    [FieldOffset(Offset = "0x78")]
    private readonly HashSet<IPlayer> _insidePlayers;

    [Token(Token = "0x400190C")]
    [FieldOffset(Offset = "0x80")]
    private bool _doOffKilla;

    [Token(Token = "0x400190D")]
    [FieldOffset(Offset = "0x81")]
    private bool _isKillaActive;

    [Token(Token = "0x400190E")]
    [FieldOffset(Offset = "0x84")]
    private float _killaTimeOff;

    [Token(Token = "0x1700058D")]
    private AbstractSuppressStationary _suppressLogic
    {
        [Token(Token = "0x60022A0")]
        [Address(RVA = "0x1A77F80", Offset = "0x1A76980", VA = "0x181A77F80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022A0 token=0x60022A0 RVA=0x1A77F80"); }
    }

    [Token(Token = "0x60022A1")]
    [Address(RVA = "0x1A77FB0", Offset = "0x1A769B0", VA = "0x181A77FB0")]
    public ExUsecLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022A1 token=0x60022A1 RVA=0x1A77FB0");
    }

    [Token(Token = "0x60022A2")]
    [Address(RVA = "0x1A787C0", Offset = "0x1A771C0", VA = "0x181A787C0", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022A2 token=0x60022A2 RVA=0x1A787C0");
    }

    [Token(Token = "0x60022A3")]
    [Address(RVA = "0x1A78830", Offset = "0x1A77230", VA = "0x181A78830", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022A3 token=0x60022A3 RVA=0x1A78830");
    }

    [Token(Token = "0x60022A4")]
    [Address(RVA = "0x1A78A50", Offset = "0x1A77450", VA = "0x181A78A50", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022A4 token=0x60022A4 RVA=0x1A78A50");
    }

    [Token(Token = "0x60022A5")]
    [Address(RVA = "0x1A78A90", Offset = "0x1A77490", VA = "0x181A78A90")]
    private void ActivateAttackZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022A5 token=0x60022A5 RVA=0x1A78A90");
    }

    [Token(Token = "0x60022A6")]
    [Address(RVA = "0x1A79010", Offset = "0x1A77A10", VA = "0x181A79010")]
    private void OnEnemyRemove(IPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022A6 token=0x60022A6 RVA=0x1A79010");
    }

    [Token(Token = "0x60022A7")]
    [Address(RVA = "0x1A79010", Offset = "0x1A77A10", VA = "0x181A79010")]
    private void OnPlayerExit(Player obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022A7 token=0x60022A7 RVA=0x1A79010");
    }

    [Token(Token = "0x60022A8")]
    [Address(RVA = "0x1A79020", Offset = "0x1A77A20", VA = "0x181A79020")]
    private void RemovePlayer(IPlayer person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022A8 token=0x60022A8 RVA=0x1A79020");
    }

    [Token(Token = "0x60022A9")]
    [Address(RVA = "0x1A791F0", Offset = "0x1A77BF0", VA = "0x181A791F0")]
    private void OnPlayerEnter(Player obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022A9 token=0x60022A9 RVA=0x1A791F0");
    }

    [Token(Token = "0x60022AA")]
    [Address(RVA = "0x1A79810", Offset = "0x1A78210", VA = "0x181A79810")]
    private void TryOffAttackMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022AA token=0x60022AA RVA=0x1A79810");
    }

    [Token(Token = "0x60022AB")]
    [Address(RVA = "0x1A79940", Offset = "0x1A78340", VA = "0x181A79940")]
    private void OnSomeBodyBeingHit(DamageInfo damageinfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022AB token=0x60022AB RVA=0x1A79940");
    }

    [Token(Token = "0x60022AC")]
    [Address(RVA = "0x1A79FF0", Offset = "0x1A789F0", VA = "0x181A79FF0")]
    private void PeriodCheckSomeBodyToSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022AC token=0x60022AC RVA=0x1A79FF0");
    }

    [Token(Token = "0x60022AD")]
    [Address(RVA = "0x1A7A0D0", Offset = "0x1A78AD0", VA = "0x181A7A0D0")]
    private void FindToSuppressForMG()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022AD token=0x60022AD RVA=0x1A7A0D0");
    }

    [Token(Token = "0x60022AE")]
    [Address(RVA = "0x1A7A450", Offset = "0x1A78E50", VA = "0x181A7A450")]
    private void FindToSuppressForGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022AE token=0x60022AE RVA=0x1A7A450");
    }

    [Token(Token = "0x60022AF")]
    [Address(RVA = "0x1A7AAF0", Offset = "0x1A794F0", VA = "0x181A7AAF0", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022AF token=0x60022AF RVA=0x1A7AAF0");
    }

    [Token(Token = "0x60022B0")]
    [Address(RVA = "0x1A7AC10", Offset = "0x1A79610", VA = "0x181A7AC10")]
    private void DisposeAttackZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022B0 token=0x60022B0 RVA=0x1A7AC10");
    }
}
