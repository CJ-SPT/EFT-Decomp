// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine.AI;

[Token(Token = "0x2000496")]
public sealed class BossWedgeDistTracker
{
    [Token(Token = "0x400187D")]
    private const float CHECK_PERIOD = 3f;

    [Token(Token = "0x400187E")]
    private const float CLOSE_DIST = 12f;

    [Token(Token = "0x400187F")]
    private const float MID_DIST = 27f;

    [Token(Token = "0x4001880")]
    [FieldOffset(Offset = "0x10")]
    private readonly BotOwner _owner;

    [Token(Token = "0x4001881")]
    [FieldOffset(Offset = "0x18")]
    private readonly NavMeshPath _path;

    [Token(Token = "0x4001882")]
    [FieldOffset(Offset = "0x20")]
    private readonly AIPeriodAction _checkDist;

    [Token(Token = "0x4001883")]
    [FieldOffset(Offset = "0x28")]
    private float _lastPath;

    [Token(Token = "0x4001884")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private EBossWedgeDist WedgeDist__BackingField;

    [Token(Token = "0x1700058A")]
    public EBossWedgeDist WedgeDist
    {
        [Token(Token = "0x600224F")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600224F nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WedgeDist__BackingField;
        }
        [Token(Token = "0x6002250")]
        [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002250 nativeRVA=0x871A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WedgeDist__BackingField = value;
        }
    }

    [Token(Token = "0x6002251")]
    [Address(RVA = "0x1A6EDD0", Offset = "0x1A6D7D0", VA = "0x181A6EDD0")]
    public BossWedgeDistTracker(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002251 token=0x6002251 RVA=0x1A6EDD0");
    }

    [Token(Token = "0x6002252")]
    [Address(RVA = "0x1A6F0A0", Offset = "0x1A6DAA0", VA = "0x181A6F0A0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002252 token=0x6002252 RVA=0x1A6F0A0");
    }

    [Token(Token = "0x6002253")]
    [Address(RVA = "0x1A6F0C0", Offset = "0x1A6DAC0", VA = "0x181A6F0C0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002253 token=0x6002253 RVA=0x1A6F0C0");
    }

    [Token(Token = "0x6002254")]
    [Address(RVA = "0x1A6F160", Offset = "0x1A6DB60", VA = "0x181A6F160")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002254 token=0x6002254 RVA=0x1A6F160");
    }

    [Token(Token = "0x6002255")]
    [Address(RVA = "0x1A6F240", Offset = "0x1A6DC40", VA = "0x181A6F240")]
    private void CheckDistPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002255 token=0x6002255 RVA=0x1A6F240");
    }

    [Token(Token = "0x6002256")]
    [Address(RVA = "0x1A6F2D0", Offset = "0x1A6DCD0", VA = "0x181A6F2D0")]
    private void CalcDistByPath(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002256 token=0x6002256 RVA=0x1A6F2D0");
    }

    [Token(Token = "0x6002257")]
    [Address(RVA = "0x1A6F640", Offset = "0x1A6E040", VA = "0x181A6F640")]
    private void SetState(EBossWedgeDist next)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002257 token=0x6002257 RVA=0x1A6F640");
    }
}
