// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004A3")]
public class ExUsecFreeLayersStrategy : ExUsecAbstractStrategy
{
    [Token(Token = "0x40018D2")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x40018D3")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x40018D4")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x40018D5")]
    private const int PATROL_REQUEST = 4;

    [Token(Token = "0x40018D6")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x40018D7")]
    private const int ENEMY_LOGIC2 = 6;

    [Token(Token = "0x40018D8")]
    private const int PATROL_FOLLOWER_LOGIC = 7;

    [Token(Token = "0x40018D9")]
    private const int PATROL_UTILITY = 8;

    [Token(Token = "0x40018DA")]
    private const int FIGHT_REQUEST = 9;

    [Token(Token = "0x40018DB")]
    private const int MALFUNCTION_LAYER = 11;

    [Token(Token = "0x40018DC")]
    private const int WARNS_LAYER = 12;

    [Token(Token = "0x40018DD")]
    private const int EXUSEC_REQUEST = 15;

    [Token(Token = "0x40018DE")]
    private const int FORCE_ATTACK_LAYER = 17;

    [Token(Token = "0x40018DF")]
    private const int STAY_AT_CORE = 18;

    [Token(Token = "0x40018E0")]
    private const float PERSONAL_CORE_OFFSET_MIN = 5f;

    [Token(Token = "0x40018E1")]
    private const float PERSONAL_CORE_OFFSET_MAX = 10f;

    [Token(Token = "0x40018E2")]
    private const float FALLBACK_CORE_OFFSET_MIN = 1f;

    [Token(Token = "0x40018E3")]
    private const float FALLBACK_CORE_OFFSET_MAX = 5f;

    [Token(Token = "0x40018E4")]
    private const int FALLBACK_CORE_OFFSET_ATTEMPTS = 5;

    [Token(Token = "0x40018E5")]
    private const int APPLY_CORE_FROM_BOSS_MAX_ATTEMPTS = 3;

    [Token(Token = "0x40018E6")]
    [FieldOffset(Offset = "0x60")]
    private readonly HashSet<IPlayer> _insidePlayers;

    [Token(Token = "0x40018E7")]
    [FieldOffset(Offset = "0x68")]
    private readonly PatrolStayAtPositionLayerWithIndoor _patrolStayAtCore;

    [Token(Token = "0x40018E8")]
    [FieldOffset(Offset = "0x70")]
    private readonly BossFinder<ExUsecFreeBossLogic> _bossFinder;

    [Token(Token = "0x40018E9")]
    [FieldOffset(Offset = "0x78")]
    private readonly Vector3 _personalCoreOffset;

    [Token(Token = "0x40018EA")]
    [FieldOffset(Offset = "0x84")]
    private bool _doOffKilla;

    [Token(Token = "0x40018EB")]
    [FieldOffset(Offset = "0x88")]
    private float _killaTimeOff;

    [Token(Token = "0x40018EC")]
    [FieldOffset(Offset = "0x8C")]
    private bool _corePointApplied;

    [Token(Token = "0x40018ED")]
    [FieldOffset(Offset = "0x90")]
    private int _applyCoreFromBossAttempts;

    [Token(Token = "0x600228C")]
    [Address(RVA = "0x1A74C80", Offset = "0x1A73680", VA = "0x181A74C80")]
    public ExUsecFreeLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600228C token=0x600228C RVA=0x1A74C80");
    }

    [Token(Token = "0x600228D")]
    [Address(RVA = "0x1A757B0", Offset = "0x1A741B0", VA = "0x181A757B0", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600228D token=0x600228D RVA=0x1A757B0");
    }

    [Token(Token = "0x600228E")]
    [Address(RVA = "0x1A75820", Offset = "0x1A74220", VA = "0x181A75820", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600228E token=0x600228E RVA=0x1A75820");
    }

    [Token(Token = "0x600228F")]
    [Address(RVA = "0x1A75990", Offset = "0x1A74390", VA = "0x181A75990", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600228F token=0x600228F RVA=0x1A75990");
    }

    [Token(Token = "0x6002290")]
    [Address(RVA = "0x1A759D0", Offset = "0x1A743D0", VA = "0x181A759D0")]
    private void OnBecomeBoss(BotOwner boss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002290 token=0x6002290 RVA=0x1A759D0");
    }

    [Token(Token = "0x6002291")]
    [Address(RVA = "0x1A75B00", Offset = "0x1A74500", VA = "0x181A75B00")]
    private void OnBossFound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002291 token=0x6002291 RVA=0x1A75B00");
    }

    [Token(Token = "0x6002292")]
    [Address(RVA = "0x1A75B10", Offset = "0x1A74510", VA = "0x181A75B10")]
    private void TryApplyCoreFromBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002292 token=0x6002292 RVA=0x1A75B10");
    }

    [Token(Token = "0x6002293")]
    [Address(RVA = "0x1A76060", Offset = "0x1A74A60", VA = "0x181A76060")]
    private static Vector3 ResolvePersonalCorePosition(Vector3 corePoint, Vector3 personalOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002293 token=0x6002293 RVA=0x1A76060");
    }

    [Token(Token = "0x6002294")]
    [Address(RVA = "0x1A76460", Offset = "0x1A74E60", VA = "0x181A76460")]
    private static bool IsEnvironmentIndoor(EnvironmentManagerBase env, Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002294 token=0x6002294 RVA=0x1A76460");
    }

    [Token(Token = "0x6002295")]
    [Address(RVA = "0x1A764A0", Offset = "0x1A74EA0", VA = "0x181A764A0")]
    private static Vector3 CreatePersonalCoreOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002295 token=0x6002295 RVA=0x1A764A0");
    }

    [Token(Token = "0x6002296")]
    [Address(RVA = "0x1A764E0", Offset = "0x1A74EE0", VA = "0x181A764E0")]
    private static Vector3 CreateRandomHorizontalOffset(float minDist, float maxDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002296 token=0x6002296 RVA=0x1A764E0");
    }

    [Token(Token = "0x6002297")]
    [Address(RVA = "0x1A76740", Offset = "0x1A75140", VA = "0x181A76740")]
    private void ActivateAttackZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002297 token=0x6002297 RVA=0x1A76740");
    }

    [Token(Token = "0x6002298")]
    [Address(RVA = "0x1A76CC0", Offset = "0x1A756C0", VA = "0x181A76CC0")]
    private void OnEnemyRemove(IPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002298 token=0x6002298 RVA=0x1A76CC0");
    }

    [Token(Token = "0x6002299")]
    [Address(RVA = "0x1A76CC0", Offset = "0x1A756C0", VA = "0x181A76CC0")]
    private void OnPlayerExit(Player obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002299 token=0x6002299 RVA=0x1A76CC0");
    }

    [Token(Token = "0x600229A")]
    [Address(RVA = "0x1A76CD0", Offset = "0x1A756D0", VA = "0x181A76CD0")]
    private void RemovePlayer(IPlayer person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600229A token=0x600229A RVA=0x1A76CD0");
    }

    [Token(Token = "0x600229B")]
    [Address(RVA = "0x1A76EA0", Offset = "0x1A758A0", VA = "0x181A76EA0")]
    private void OnPlayerEnter(Player obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600229B token=0x600229B RVA=0x1A76EA0");
    }

    [Token(Token = "0x600229C")]
    [Address(RVA = "0x1A774B0", Offset = "0x1A75EB0", VA = "0x181A774B0")]
    private void TryOffAttackMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600229C token=0x600229C RVA=0x1A774B0");
    }

    [Token(Token = "0x600229D")]
    [Address(RVA = "0x1A775E0", Offset = "0x1A75FE0", VA = "0x181A775E0")]
    private void OnSomeBodyBeingHit(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600229D token=0x600229D RVA=0x1A775E0");
    }

    [Token(Token = "0x600229E")]
    [Address(RVA = "0x1A77860", Offset = "0x1A76260", VA = "0x181A77860", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600229E token=0x600229E RVA=0x1A77860");
    }

    [Token(Token = "0x600229F")]
    [Address(RVA = "0x1A77AA0", Offset = "0x1A764A0", VA = "0x181A77AA0")]
    private void DisposeAttackZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600229F token=0x600229F RVA=0x1A77AA0");
    }
}
