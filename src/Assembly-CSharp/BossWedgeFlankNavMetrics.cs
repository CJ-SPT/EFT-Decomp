// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine.AI;

[Token(Token = "0x20002FA")]
public sealed class BossWedgeFlankNavMetrics
{
    [Token(Token = "0x4000F8B")]
    public const float COOLDOWN = 10f;

    [Token(Token = "0x4000F8C")]
    public const float COOLDOWN_GOTO_ENEMY = 10f;

    [Token(Token = "0x4000F8D")]
    private const float PATH_CACHE_PERIOD = 5f;

    [Token(Token = "0x4000F8E")]
    [FieldOffset(Offset = "0x10")]
    private readonly NavMeshPath _navPathBuffer;

    [Token(Token = "0x4000F8F")]
    [FieldOffset(Offset = "0x18")]
    private float _pathToEnemyCacheTime;

    [Token(Token = "0x4000F90")]
    [FieldOffset(Offset = "0x1C")]
    private float _pathToEnemyCacheLength;

    [Token(Token = "0x4000F91")]
    [FieldOffset(Offset = "0x20")]
    private int _pathToEnemyCacheBotId;

    [Token(Token = "0x4000F92")]
    [FieldOffset(Offset = "0x24")]
    private int _pathToEnemyCacheGoalEnemyRaidId;

    [Token(Token = "0x4000F93")]
    [FieldOffset(Offset = "0x28")]
    private float _lastFlankToPointStartTime;

    [Token(Token = "0x4000F94")]
    [FieldOffset(Offset = "0x2C")]
    private float _lastGoToEnemyStartTime;

    [Token(Token = "0x4000F95")]
    [FieldOffset(Offset = "0x30")]
    private BotOwner _lastFlankToPointStarter;

    [Token(Token = "0x4000F96")]
    [FieldOffset(Offset = "0x38")]
    private BotOwner _lastGoToEnemyStarter;

    [Token(Token = "0x60012A0")]
    [Address(RVA = "0x750D10", Offset = "0x74F710", VA = "0x180750D10")]
    public void CopyFrom(BossWedgeFlankNavMetrics other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A0 token=0x60012A0 RVA=0x750D10");
    }

    [Token(Token = "0x60012A1")]
    [Address(RVA = "0x750DF0", Offset = "0x74F7F0", VA = "0x180750DF0")]
    public void OnGroupMemberRemoved(BotOwner removedMember)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A1 token=0x60012A1 RVA=0x750DF0");
    }

    [Token(Token = "0x60012A2")]
    [Address(RVA = "0x7510D0", Offset = "0x74FAD0", VA = "0x1807510D0")]
    public void RegisterAttackMovingFlankToPointStarted(BotOwner starter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A2 token=0x60012A2 RVA=0x7510D0");
    }

    [Token(Token = "0x60012A3")]
    [Address(RVA = "0x751180", Offset = "0x74FB80", VA = "0x180751180")]
    public void RegisterGoToEnemyStarted(BotOwner starter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A3 token=0x60012A3 RVA=0x751180");
    }

    [Token(Token = "0x60012A4")]
    [Address(RVA = "0x751230", Offset = "0x74FC30", VA = "0x180751230")]
    public bool ShallDeferFlankBecauseRecentGroupFlank(BotOwner requestingBot, out BotLogicDecision substituteDecision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A4 token=0x60012A4 RVA=0x751230");
    }

    [Token(Token = "0x60012A5")]
    [Address(RVA = "0x7513D0", Offset = "0x74FDD0", VA = "0x1807513D0")]
    public bool ShallHoldBecauseRecentGroupGoToEnemy(BotOwner requestingBot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A5 token=0x60012A5 RVA=0x7513D0");
    }

    [Token(Token = "0x60012A6")]
    [Address(RVA = "0x751640", Offset = "0x750040", VA = "0x180751640")]
    public static float GetRemainingDistanceAlongActivePath(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A6 token=0x60012A6 RVA=0x751640");
    }

    [Token(Token = "0x60012A7")]
    [Address(RVA = "0x7516B0", Offset = "0x7500B0", VA = "0x1807516B0")]
    public float GetPathLengthToGoalEnemy(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A7 token=0x60012A7 RVA=0x7516B0");
    }

    [Token(Token = "0x60012A8")]
    [Address(RVA = "0x751AB0", Offset = "0x7504B0", VA = "0x180751AB0")]
    public BossWedgeFlankNavMetrics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012A8 token=0x60012A8 RVA=0x751AB0");
    }
}
