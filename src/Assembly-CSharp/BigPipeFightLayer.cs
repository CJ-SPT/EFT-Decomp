// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x20003EA")]
public class BigPipeFightLayer : BossKillaLayer
{
    [Token(Token = "0x400142A")]
    private const float LAST_SUPPRESS_DELTA_SDIST = 4f;

    [Token(Token = "0x400142B")]
    private const float PERIOD_AFTER_START = 60f;

    [Token(Token = "0x400142C")]
    private const float PERIOD_CHECK = 10f;

    [Token(Token = "0x400142D")]
    private const float CHECK_BAD_VAL_PERIOD = 10f;

    [Token(Token = "0x400142E")]
    [FieldOffset(Offset = "0xD0")]
    private readonly BigPipeBotWeaponSelector _weaponController;

    [Token(Token = "0x400142F")]
    [FieldOffset(Offset = "0xD8")]
    private readonly List<Vector3> _massSuppressCenter;

    [Token(Token = "0x4001430")]
    [FieldOffset(Offset = "0xE0")]
    private NavMeshPath _path;

    [Token(Token = "0x4001431")]
    [FieldOffset(Offset = "0xE8")]
    private float _nextSuppressCheck;

    [Token(Token = "0x4001432")]
    [FieldOffset(Offset = "0xEC")]
    private float _prevBadValTime;

    [Token(Token = "0x4001433")]
    [FieldOffset(Offset = "0xF0")]
    private float _lastShootSuppress;

    [Token(Token = "0x4001434")]
    [FieldOffset(Offset = "0xF4")]
    private Vector3 _lastSuppressPointEnemy;

    [Token(Token = "0x6001B2F")]
    [Address(RVA = "0x123E890", Offset = "0x123D290", VA = "0x18123E890")]
    public BigPipeFightLayer([NotNull] BotOwner owner, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B2F token=0x6001B2F RVA=0x123E890");
    }

    [Token(Token = "0x6001B30")]
    [Address(RVA = "0x123EA60", Offset = "0x123D460", VA = "0x18123EA60", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B30 token=0x6001B30 RVA=0x123EA60");
    }

    [Token(Token = "0x6001B31")]
    [Address(RVA = "0x123EAA0", Offset = "0x123D4A0", VA = "0x18123EAA0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B31 token=0x6001B31 RVA=0x123EAA0");
    }

    [Token(Token = "0x6001B32")]
    [Address(RVA = "0x123F480", Offset = "0x123DE80", VA = "0x18123F480", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B32 token=0x6001B32 RVA=0x123F480");
    }

    [Token(Token = "0x6001B33")]
    [Address(RVA = "0x123F610", Offset = "0x123E010", VA = "0x18123F610", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B33 token=0x6001B33 RVA=0x123F610");
    }

    [Token(Token = "0x6001B34")]
    [Address(RVA = "0x123F730", Offset = "0x123E130", VA = "0x18123F730", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B34 token=0x6001B34 RVA=0x123F730");
    }

    [Token(Token = "0x6001B35")]
    [Address(RVA = "0x123FA20", Offset = "0x123E420", VA = "0x18123FA20", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B35 token=0x6001B35 RVA=0x123FA20");
    }

    [Token(Token = "0x6001B36")]
    [Address(RVA = "0x123FC00", Offset = "0x123E600", VA = "0x18123FC00", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B36 token=0x6001B36 RVA=0x123FC00");
    }

    [Token(Token = "0x6001B37")]
    [Address(RVA = "0x123FE10", Offset = "0x123E810", VA = "0x18123FE10", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B37 token=0x6001B37 RVA=0x123FE10");
    }

    [Token(Token = "0x6001B38")]
    [Address(RVA = "0x123FEE0", Offset = "0x123E8E0", VA = "0x18123FEE0")]
    private BotLogicDecision AttackOrSuppressZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B38 token=0x6001B38 RVA=0x123FEE0");
    }

    [Token(Token = "0x6001B39")]
    [Address(RVA = "0x1240440", Offset = "0x123EE40", VA = "0x181240440")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> MainFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B39 token=0x6001B39 RVA=0x1240440");
    }

    [Token(Token = "0x6001B3A")]
    [Address(RVA = "0x1240670", Offset = "0x123F070", VA = "0x181240670")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> MidDistPipe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B3A token=0x6001B3A RVA=0x1240670");
    }

    [Token(Token = "0x6001B3B")]
    [Address(RVA = "0x1240C70", Offset = "0x123F670", VA = "0x181240C70", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B3B token=0x6001B3B RVA=0x1240C70");
    }

    [Token(Token = "0x6001B3C")]
    [Address(RVA = "0x1240D00", Offset = "0x123F700", VA = "0x181240D00")]
    private BotLogicDecision SuppressFireEnemy(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B3C token=0x6001B3C RVA=0x1240D00");
    }

    [Token(Token = "0x6001B3D")]
    [Address(RVA = "0x1240E70", Offset = "0x123F870", VA = "0x181240E70")]
    private bool TryWannaMassSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B3D token=0x6001B3D RVA=0x1240E70");
    }
}
