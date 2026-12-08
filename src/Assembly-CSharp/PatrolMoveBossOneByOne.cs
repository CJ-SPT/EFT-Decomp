// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000576")]
public class PatrolMoveBossOneByOne : PatrolMoveSimple
{
    [Token(Token = "0x4001DF3")]
    [FieldOffset(Offset = "0x30")]
    private bool _closeToPoint;

    [Token(Token = "0x4001DF4")]
    [FieldOffset(Offset = "0x34")]
    private float _nextCheckTime;

    [Token(Token = "0x4001DF5")]
    [FieldOffset(Offset = "0x38")]
    private float _periodLogic;

    [Token(Token = "0x4001DF6")]
    [FieldOffset(Offset = "0x40")]
    public Dictionary<IBotOwner, EBossBlackDivisionPatrol> _botOrders;

    [Token(Token = "0x4001DF7")]
    [FieldOffset(Offset = "0x48")]
    private List<EBossBlackDivisionPatrol> _order;

    [Token(Token = "0x60028AA")]
    [Address(RVA = "0x1B0EB10", Offset = "0x1B0D510", VA = "0x181B0EB10")]
    public PatrolMoveBossOneByOne(BotOwner owner, PatrollingData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028AA token=0x60028AA RVA=0x1B0EB10");
    }

    [Token(Token = "0x60028AB")]
    [Address(RVA = "0x1B0F0A0", Offset = "0x1B0DAA0", VA = "0x181B0F0A0")]
    private void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028AB token=0x60028AB RVA=0x1B0F0A0");
    }

    [Token(Token = "0x60028AC")]
    [Address(RVA = "0x1B0F3E0", Offset = "0x1B0DDE0", VA = "0x181B0F3E0", Slot = "10")]
    protected virtual void RefreshFollower(IBotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028AC token=0x60028AC RVA=0x1B0F3E0");
    }

    [Token(Token = "0x60028AD")]
    [Address(RVA = "0x1B0F540", Offset = "0x1B0DF40", VA = "0x181B0F540", Slot = "7")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028AD token=0x60028AD RVA=0x1B0F540");
    }

    [Token(Token = "0x60028AE")]
    [Address(RVA = "0x1B0F5C0", Offset = "0x1B0DFC0", VA = "0x181B0F5C0")]
    protected void UpdateClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028AE token=0x60028AE RVA=0x1B0F5C0");
    }

    [Token(Token = "0x60028AF")]
    [Address(RVA = "0x1B0F950", Offset = "0x1B0E350", VA = "0x181B0F950")]
    protected void UpdateLogic(Action baseUpdate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028AF token=0x60028AF RVA=0x1B0F950");
    }

    [Token(Token = "0x60028B0")]
    [Address(RVA = "0x1B0FDE0", Offset = "0x1B0E7E0", VA = "0x181B0FDE0")]
    private void AddBot(IBotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028B0 token=0x60028B0 RVA=0x1B0FDE0");
    }

    [Token(Token = "0x60028B1")]
    [Address(RVA = "0x1B0FF80", Offset = "0x1B0E980", VA = "0x181B0FF80")]
    private void OnFollowerStatusChange(IBotOwner bot, FollowerStatusChange status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028B1 token=0x60028B1 RVA=0x1B0FF80");
    }

    [Token(Token = "0x60028B2")]
    [Address(RVA = "0x1B0FF90", Offset = "0x1B0E990", VA = "0x181B0FF90", Slot = "9")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028B2 token=0x60028B2 RVA=0x1B0FF90");
    }
}
