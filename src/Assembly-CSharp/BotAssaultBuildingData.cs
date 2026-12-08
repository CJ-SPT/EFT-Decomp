// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000312")]
public class BotAssaultBuildingData : BotData
{
    [Token(Token = "0x4000FD6")]
    [FieldOffset(Offset = "0x18")]
    private bool _isActive;

    [Token(Token = "0x4000FD7")]
    [FieldOffset(Offset = "0x20")]
    private TimerManager.ITimer _timer;

    [Token(Token = "0x4000FD8")]
    [FieldOffset(Offset = "0x28")]
    private int _taskId;

    [Token(Token = "0x4000FD9")]
    [FieldOffset(Offset = "0x2C")]
    private float _wantAssault;

    [Token(Token = "0x4000FDA")]
    private const float ATTACK_PERIOD = 60f;

    [Token(Token = "0x4000FDB")]
    private const float SDIST_TO_START_ATTACK = 625f;

    [Token(Token = "0x1700048A")]
    public bool IsActive
    {
        [Token(Token = "0x600139D")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        get
        {
            // Reimplemented token=0x0600139D nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isActive;
        }
    }

    [Token(Token = "0x600139C")]
    [Address(RVA = "0x8BBBE0", Offset = "0x8BA5E0", VA = "0x1808BBBE0")]
    public BotAssaultBuildingData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600139C token=0x600139C RVA=0x8BBBE0");
    }

    [Token(Token = "0x600139E")]
    [Address(RVA = "0x8BBC50", Offset = "0x8BA650", VA = "0x1808BBC50")]
    public void StartFor(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600139E token=0x600139E RVA=0x8BBC50");
    }

    [Token(Token = "0x600139F")]
    [Address(RVA = "0x8BBEB0", Offset = "0x8BA8B0", VA = "0x1808BBEB0")]
    public void PeriodCheckStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600139F token=0x600139F RVA=0x8BBEB0");
    }

    [Token(Token = "0x60013A0")]
    [Address(RVA = "0x8BC470", Offset = "0x8BAE70", VA = "0x1808BC470")]
    private void AttackAllGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A0 token=0x60013A0 RVA=0x8BC470");
    }

    [Token(Token = "0x60013A1")]
    [Address(RVA = "0x8BC670", Offset = "0x8BB070", VA = "0x1808BC670")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A1 token=0x60013A1 RVA=0x8BC670");
    }

    [Token(Token = "0x60013A2")]
    [Address(RVA = "0x8BC6C0", Offset = "0x8BB0C0", VA = "0x1808BC6C0")]
    private void OnStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A2 token=0x60013A2 RVA=0x8BC6C0");
    }

    [Token(Token = "0x60013A3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013A3 token=0x60013A3 RVA=0x6C2000");
    }
}
