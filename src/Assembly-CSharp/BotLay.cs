// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000342")]
public class BotLay : BotData
{
    [Token(Token = "0x40010F2")]
    public const float LAY_SHOOT_HEIGHT = 0.14f;

    [Token(Token = "0x40010F3")]
    [FieldOffset(Offset = "0x18")]
    private int _damageTimes;

    [Token(Token = "0x40010F4")]
    [FieldOffset(Offset = "0x1C")]
    private float _layTime;

    [Token(Token = "0x40010F5")]
    [FieldOffset(Offset = "0x20")]
    private float _nextAttackCheckCanLay;

    [Token(Token = "0x40010F6")]
    [FieldOffset(Offset = "0x24")]
    private float _nextPosibleCheckCanLay;

    [Token(Token = "0x40010F7")]
    [FieldOffset(Offset = "0x28")]
    private float _nextPosibleGetUp;

    [Token(Token = "0x40010F8")]
    [FieldOffset(Offset = "0x2C")]
    private readonly float _tan;

    [Token(Token = "0x40010F9")]
    [FieldOffset(Offset = "0x30")]
    private readonly MovementContext _movementContext;

    [Token(Token = "0x40010FA")]
    [FieldOffset(Offset = "0x38")]
    private float _endPeriodNoCheck;

    [Token(Token = "0x40010FB")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<bool> m_OnLay;

    [Token(Token = "0x170004D8")]
    public bool IsLay
    {
        [Token(Token = "0x600152F")]
        [Address(RVA = "0xA5F4A0", Offset = "0xA5DEA0", VA = "0x180A5F4A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600152F token=0x600152F RVA=0xA5F4A0"); }
        [Token(Token = "0x6001530")]
        [Address(RVA = "0xA5F4D0", Offset = "0xA5DED0", VA = "0x180A5F4D0")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001530 token=0x6001530 RVA=0xA5F4D0"); }
    }

    [Token(Token = "0x170004D9")]
    public bool CanProne
    {
        [Token(Token = "0x6001531")]
        [Address(RVA = "0xA5FA40", Offset = "0xA5E440", VA = "0x180A5FA40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001531 token=0x6001531 RVA=0xA5FA40"); }
    }

    [Token(Token = "0x14000036")]
    public event Action<bool> OnLay
    {
        [Token(Token = "0x600152D")]
        [Address(RVA = "0xA5F280", Offset = "0xA5DC80", VA = "0x180A5F280")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600152D token=0x600152D RVA=0xA5F280"); }
        [Token(Token = "0x600152E")]
        [Address(RVA = "0xA5F390", Offset = "0xA5DD90", VA = "0x180A5F390")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600152E token=0x600152E RVA=0xA5F390"); }
    }

    [Token(Token = "0x6001532")]
    [Address(RVA = "0xA5FAB0", Offset = "0xA5E4B0", VA = "0x180A5FAB0")]
    public BotLay(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001532 token=0x6001532 RVA=0xA5FAB0");
    }

    [Token(Token = "0x6001533")]
    [Address(RVA = "0xA5FC50", Offset = "0xA5E650", VA = "0x180A5FC50")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001533 token=0x6001533 RVA=0xA5FC50");
    }

    [Token(Token = "0x6001534")]
    [Address(RVA = "0xA5FCB0", Offset = "0xA5E6B0", VA = "0x180A5FCB0")]
    public void DelayPosibleLayFor(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001534 token=0x6001534 RVA=0xA5FCB0");
    }

    [Token(Token = "0x6001535")]
    [Address(RVA = "0xA5FD20", Offset = "0xA5E720", VA = "0x180A5FD20")]
    public bool CanLayByPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001535 token=0x6001535 RVA=0xA5FD20");
    }

    [Token(Token = "0x6001536")]
    [Address(RVA = "0xA5FD80", Offset = "0xA5E780", VA = "0x180A5FD80")]
    public bool TryLay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001536 token=0x6001536 RVA=0xA5FD80");
    }

    [Token(Token = "0x6001537")]
    [Address(RVA = "0xA5FF40", Offset = "0xA5E940", VA = "0x180A5FF40")]
    public bool CanShootPos([CanBeNull] EnemyInfo goalEnemy, bool withCheckShoot, bool withFriendlyFire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001537 token=0x6001537 RVA=0xA5FF40");
    }

    [Token(Token = "0x6001538")]
    [Address(RVA = "0xA5FFC0", Offset = "0xA5E9C0", VA = "0x180A5FFC0")]
    public bool CanShootPos(Vector3 goalEnemy, bool withCheckShoot, bool withFriendlyFire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001538 token=0x6001538 RVA=0xA5FFC0");
    }

    [Token(Token = "0x6001539")]
    [Address(RVA = "0xA60350", Offset = "0xA5ED50", VA = "0x180A60350")]
    public void GetUp(bool withCheck)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001539 token=0x6001539 RVA=0xA60350");
    }

    [Token(Token = "0x600153A")]
    [Address(RVA = "0xA603C0", Offset = "0xA5EDC0", VA = "0x180A603C0")]
    public void CheckGetUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600153A token=0x600153A RVA=0xA603C0");
    }

    [Token(Token = "0x600153B")]
    [Address(RVA = "0xA603F0", Offset = "0xA5EDF0", VA = "0x180A603F0")]
    public void Damaged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600153B token=0x600153B RVA=0xA603F0");
    }

    [Token(Token = "0x600153C")]
    [Address(RVA = "0xA60440", Offset = "0xA5EE40", VA = "0x180A60440")]
    public bool CheckDistGood()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600153C token=0x600153C RVA=0xA60440");
    }

    [Token(Token = "0x600153D")]
    [Address(RVA = "0xA604A0", Offset = "0xA5EEA0", VA = "0x180A604A0")]
    public bool CanLayWithoutCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600153D token=0x600153D RVA=0xA604A0");
    }

    [Token(Token = "0x600153E")]
    [Address(RVA = "0xA604E0", Offset = "0xA5EEE0", VA = "0x180A604E0")]
    private void OnCantRotate(ECantRotate cause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600153E token=0x600153E RVA=0xA604E0");
    }

    [Token(Token = "0x600153F")]
    [Address(RVA = "0xA60530", Offset = "0xA5EF30", VA = "0x180A60530")]
    private bool ShallIGetUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600153F token=0x600153F RVA=0xA60530");
    }

    [Token(Token = "0x6001540")]
    [Address(RVA = "0xA60920", Offset = "0xA5F320", VA = "0x180A60920")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001540 token=0x6001540 RVA=0xA60920");
    }
}
