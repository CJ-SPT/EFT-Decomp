// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20001CF")]
public class SuppressFromCover : ShootFromCover
{
    [Token(Token = "0x40008F9")]
    private const float MIN_SHOOT_DISTANCE_M_MIN = 5f;

    [Token(Token = "0x40008FA")]
    private const float MIN_SHOOT_DISTANCE_M_MAX = 7f;

    [Token(Token = "0x40008FB")]
    private const float BURST_DELAY_MIN = 0.15f;

    [Token(Token = "0x40008FC")]
    private const float BURST_DELAY_MAX = 0.35f;

    [Token(Token = "0x40008FD")]
    private const float BURST_TIME_MIN = 0.35f;

    [Token(Token = "0x40008FE")]
    private const float BURST_TIME_MAX = 0.75f;

    [Token(Token = "0x40008FF")]
    private const float HIDE_AFTER_BURST_MIN = 0.25f;

    [Token(Token = "0x4000900")]
    private const float HIDE_AFTER_BURST_MAX = 0.8f;

    [Token(Token = "0x4000901")]
    private const float LINECAST_RECHECK_PERIOD = 0.2f;

    [Token(Token = "0x4000902")]
    private const float LINECAST_FREE_PAUSE = 2.5f;

    [Token(Token = "0x4000903")]
    private const float LINECAST_START_OFFSET = 0.1f;

    [Token(Token = "0x4000904")]
    [FieldOffset(Offset = "0x50")]
    private readonly AimingToSuppressionPoint _supressAimig;

    [Token(Token = "0x4000905")]
    [FieldOffset(Offset = "0x58")]
    private ShootCoverStatus _lastCoverStatus;

    [Token(Token = "0x4000906")]
    [FieldOffset(Offset = "0x5C")]
    private bool _cycleActive;

    [Token(Token = "0x4000907")]
    [FieldOffset(Offset = "0x60")]
    private float _burstStartTime;

    [Token(Token = "0x4000908")]
    [FieldOffset(Offset = "0x64")]
    private float _burstEndTime;

    [Token(Token = "0x4000909")]
    [FieldOffset(Offset = "0x68")]
    private float _peekEndTime;

    [Token(Token = "0x400090A")]
    [FieldOffset(Offset = "0x6C")]
    private float _minShootDistanceThisCycle;

    [Token(Token = "0x400090B")]
    [FieldOffset(Offset = "0x70")]
    private float _nextLineCastCheck;

    [Token(Token = "0x400090C")]
    [FieldOffset(Offset = "0x74")]
    private bool _lastFreeCast;

    [Token(Token = "0x400090D")]
    [FieldOffset(Offset = "0x78")]
    private Vector3 _lastShootResult;

    [Token(Token = "0x400090E")]
    [FieldOffset(Offset = "0x84")]
    private float _nextChangeShoot;

    [Token(Token = "0x400090F")]
    private const float SHOOT_PERIOD = 7f;

    [Token(Token = "0x4000910")]
    private const float NOT_SHOOT_PERIOD = 15f;

    [Token(Token = "0x4000911")]
    [FieldOffset(Offset = "0x88")]
    private bool _canShoot;

    [Token(Token = "0x6000A87")]
    [Address(RVA = "0x1E64BD0", Offset = "0x1E635D0", VA = "0x181E64BD0")]
    public SuppressFromCover(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A87 token=0x6000A87 RVA=0x1E64BD0");
    }

    [Token(Token = "0x6000A88")]
    [Address(RVA = "0x1E64CA0", Offset = "0x1E636A0", VA = "0x181E64CA0", Slot = "10")]
    protected override void UpdateMoveToShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A88 token=0x6000A88 RVA=0x1E64CA0");
    }

    [Token(Token = "0x6000A89")]
    [Address(RVA = "0x1E64CB0", Offset = "0x1E636B0", VA = "0x181E64CB0", Slot = "9")]
    protected override bool ShootStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A89 token=0x6000A89 RVA=0x1E64CB0");
    }

    [Token(Token = "0x6000A8A")]
    [Address(RVA = "0x1E65090", Offset = "0x1E63A90", VA = "0x181E65090")]
    private void ChangeShootPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A8A token=0x6000A8A RVA=0x1E65090");
    }

    [Token(Token = "0x6000A8B")]
    [Address(RVA = "0x1E651B0", Offset = "0x1E63BB0", VA = "0x181E651B0")]
    private void ShootingPeriod(Vector3 correctedPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A8B token=0x6000A8B RVA=0x1E651B0");
    }

    [Token(Token = "0x6000A8C")]
    [Address(RVA = "0x1E65280", Offset = "0x1E63C80", VA = "0x181E65280")]
    private void OnCoverStatusChanged(ShootCoverStatus from, ShootCoverStatus to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A8C token=0x6000A8C RVA=0x1E65280");
    }

    [Token(Token = "0x6000A8D")]
    [Address(RVA = "0x1E652C0", Offset = "0x1E63CC0", VA = "0x181E652C0")]
    private void EnsureCycleInitialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A8D token=0x6000A8D RVA=0x1E652C0");
    }

    [Token(Token = "0x6000A8E")]
    [Address(RVA = "0x1E65550", Offset = "0x1E63F50", VA = "0x181E65550")]
    private bool TryGetSuppressionPoint(out Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A8E token=0x6000A8E RVA=0x1E65550");
    }

    [Token(Token = "0x6000A8F")]
    [Address(RVA = "0x1E65770", Offset = "0x1E64170", VA = "0x181E65770")]
    private bool IsLineFree(Vector3 toShoot, out Vector3 shootResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A8F token=0x6000A8F RVA=0x1E65770");
    }
}
