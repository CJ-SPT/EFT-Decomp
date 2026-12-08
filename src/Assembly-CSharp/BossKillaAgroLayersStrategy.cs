// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200048B")]
public class BossKillaAgroLayersStrategy : BaseBrain
{
    [Token(Token = "0x4001829")]
    private const int AMBUSH_LOGIC = 1;

    [Token(Token = "0x400182A")]
    private const int ENEMY_LOGIC = 2;

    [Token(Token = "0x400182B")]
    private const int PATROL_LOGIC = 3;

    [Token(Token = "0x400182C")]
    private const int TARGET_LOGIC = 4;

    [Token(Token = "0x400182D")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x400182E")]
    private const int PATROL_REQUEST = 6;

    [Token(Token = "0x400182F")]
    private const int FIGHT_REQUEST = 7;

    [Token(Token = "0x4001830")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001831")]
    [FieldOffset(Offset = "0x58")]
    private AIPeriodAction _checkEnemy;

    [Token(Token = "0x4001832")]
    [FieldOffset(Offset = "0x60")]
    private Vector3 _corePos;

    [Token(Token = "0x6002225")]
    [Address(RVA = "0x1A6B270", Offset = "0x1A69C70", VA = "0x181A6B270")]
    public BossKillaAgroLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002225 token=0x6002225 RVA=0x1A6B270");
    }

    [Token(Token = "0x6002226")]
    [Address(RVA = "0x1A6B9B0", Offset = "0x1A6A3B0", VA = "0x181A6B9B0", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002226 token=0x6002226 RVA=0x1A6B9B0");
    }

    [Token(Token = "0x6002227")]
    [Address(RVA = "0x1A6BA00", Offset = "0x1A6A400", VA = "0x181A6BA00")]
    private void UpdateCheckEnemyInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002227 token=0x6002227 RVA=0x1A6BA00");
    }

    [Token(Token = "0x6002228")]
    [Address(RVA = "0x1A6BEB0", Offset = "0x1A6A8B0", VA = "0x181A6BEB0", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002228 token=0x6002228 RVA=0x1A6BEB0");
    }

    [Token(Token = "0x6002229")]
    [Address(RVA = "0x1A6BF20", Offset = "0x1A6A920", VA = "0x181A6BF20", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002229 token=0x6002229 RVA=0x1A6BF20");
    }
}
