// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000574")]
public class PatrolMoveBossCovers : PatrolMoveSimple
{
    [Token(Token = "0x4001DEE")]
    [FieldOffset(Offset = "0x30")]
    protected readonly List<IBotOwner> backFollowers;

    [Token(Token = "0x4001DEF")]
    [FieldOffset(Offset = "0x38")]
    protected readonly List<IBotOwner> frontFollowers;

    [Token(Token = "0x4001DF0")]
    [FieldOffset(Offset = "0x40")]
    private bool _closeToPoint;

    [Token(Token = "0x4001DF1")]
    [FieldOffset(Offset = "0x44")]
    private float _nextCheckTime;

    [Token(Token = "0x4001DF2")]
    [FieldOffset(Offset = "0x48")]
    private float _periodLogic;

    [Token(Token = "0x600289F")]
    [Address(RVA = "0x1B0CF60", Offset = "0x1B0B960", VA = "0x181B0CF60")]
    public PatrolMoveBossCovers(BotOwner owner, PatrollingData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600289F token=0x600289F RVA=0x1B0CF60");
    }

    [Token(Token = "0x60028A0")]
    [Address(RVA = "0x1B0D2B0", Offset = "0x1B0BCB0", VA = "0x181B0D2B0", Slot = "7")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028A0 token=0x60028A0 RVA=0x1B0D2B0");
    }

    [Token(Token = "0x60028A1")]
    [Address(RVA = "0x1B0D330", Offset = "0x1B0BD30", VA = "0x181B0D330")]
    protected void UpdateClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028A1 token=0x60028A1 RVA=0x1B0D330");
    }

    [Token(Token = "0x60028A2")]
    [Address(RVA = "0x1B0D870", Offset = "0x1B0C270", VA = "0x181B0D870")]
    protected void UpdateLogic(Action baseUpdate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028A2 token=0x60028A2 RVA=0x1B0D870");
    }

    [Token(Token = "0x60028A3")]
    [Address(RVA = "0x1B0E290", Offset = "0x1B0CC90", VA = "0x181B0E290")]
    protected bool CheckFront(List<IBotOwner> followers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028A3 token=0x60028A3 RVA=0x1B0E290");
    }

    [Token(Token = "0x60028A4")]
    [Address(RVA = "0x1B0E440", Offset = "0x1B0CE40", VA = "0x181B0E440")]
    private void AddBot(IBotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028A4 token=0x60028A4 RVA=0x1B0E440");
    }

    [Token(Token = "0x60028A5")]
    [Address(RVA = "0x1B0E820", Offset = "0x1B0D220", VA = "0x181B0E820")]
    private void OnFollowerStatusChange(IBotOwner bot, FollowerStatusChange status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028A5 token=0x60028A5 RVA=0x1B0E820");
    }

    [Token(Token = "0x60028A6")]
    [Address(RVA = "0x1B0E8D0", Offset = "0x1B0D2D0", VA = "0x181B0E8D0", Slot = "9")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060028A6 token=0x60028A6 RVA=0x1B0E8D0");
    }
}
