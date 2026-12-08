// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000554")]
public class FollowerOneByOne : PatrolFollowerAIBase
{
    [Token(Token = "0x4001D46")]
    [FieldOffset(Offset = "0x80")]
    private float _nextLookTime;

    [Token(Token = "0x4001D47")]
    [FieldOffset(Offset = "0x84")]
    private float _lastMyRemain;

    [Token(Token = "0x4001D48")]
    [FieldOffset(Offset = "0x88")]
    private float _lastMyRemainTime;

    [Token(Token = "0x4001D49")]
    [FieldOffset(Offset = "0x8C")]
    private float _rnd;

    [Token(Token = "0x4001D4A")]
    [FieldOffset(Offset = "0x90")]
    private float nextCheckSpeedPeriod;

    [Token(Token = "0x4001D4B")]
    [FieldOffset(Offset = "0x94")]
    private Color _lastColor;

    [Token(Token = "0x60027C1")]
    [Address(RVA = "0x1AF5EC0", Offset = "0x1AF48C0", VA = "0x181AF5EC0")]
    public FollowerOneByOne(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027C1 token=0x60027C1 RVA=0x1AF5EC0");
    }

    [Token(Token = "0x60027C2")]
    [Address(RVA = "0x1AF9930", Offset = "0x1AF8330", VA = "0x181AF9930", Slot = "4")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027C2 token=0x60027C2 RVA=0x1AF9930");
    }

    [Token(Token = "0x60027C3")]
    [Address(RVA = "0x1AF9A10", Offset = "0x1AF8410", VA = "0x181AF9A10", Slot = "5")]
    public override bool SetTarget(FollowerPatrolTargetStruct trg, Vector3? lookSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027C3 token=0x60027C3 RVA=0x1AF9A10");
    }

    [Token(Token = "0x60027C4")]
    [Address(RVA = "0x1AF8CE0", Offset = "0x1AF76E0", VA = "0x181AF8CE0", Slot = "10")]
    protected virtual void ObserveUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027C4 token=0x60027C4 RVA=0x1AF8CE0");
    }

    [Token(Token = "0x60027C5")]
    [Address(RVA = "0x1AF9D20", Offset = "0x1AF8720", VA = "0x181AF9D20", Slot = "11")]
    protected virtual void LookDirectionUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027C5 token=0x60027C5 RVA=0x1AF9D20");
    }

    [Token(Token = "0x60027C6")]
    [Address(RVA = "0x1AF9E30", Offset = "0x1AF8830", VA = "0x181AF9E30", Slot = "6")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027C6 token=0x60027C6 RVA=0x1AF9E30");
    }

    [Token(Token = "0x60027C7")]
    [Address(RVA = "0x1AF9D20", Offset = "0x1AF8720", VA = "0x181AF9D20")]
    private void LookDiriction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027C7 token=0x60027C7 RVA=0x1AF9D20");
    }

    [Token(Token = "0x60027C8")]
    [Address(RVA = "0x1AFADE0", Offset = "0x1AF97E0", VA = "0x181AFADE0")]
    private void LookLeft()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027C8 token=0x60027C8 RVA=0x1AFADE0");
    }

    [Token(Token = "0x60027C9")]
    [Address(RVA = "0x1AFAF50", Offset = "0x1AF9950", VA = "0x181AFAF50")]
    private void LookRight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027C9 token=0x60027C9 RVA=0x1AFAF50");
    }

    [Token(Token = "0x60027CA")]
    [Address(RVA = "0x1AFB0C0", Offset = "0x1AF9AC0", VA = "0x181AFB0C0")]
    private void PeriodRdnAng()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027CA token=0x60027CA RVA=0x1AFB0C0");
    }

    [Token(Token = "0x60027CB")]
    [Address(RVA = "0x1AFB250", Offset = "0x1AF9C50", VA = "0x181AFB250")]
    private void LookFront()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027CB token=0x60027CB RVA=0x1AFB250");
    }

    [Token(Token = "0x60027CC")]
    [Address(RVA = "0x1AF6850", Offset = "0x1AF5250", VA = "0x181AF6850")]
    private void OnStatusChanged(PatrolStatus obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027CC token=0x60027CC RVA=0x1AF6850");
    }

    [Token(Token = "0x60027CD")]
    [Address(RVA = "0x1AF69C0", Offset = "0x1AF53C0", VA = "0x181AF69C0")]
    private void GoTo(Vector3 v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027CD token=0x60027CD RVA=0x1AF69C0");
    }

    [Token(Token = "0x60027CE")]
    [Address(RVA = "0x1AFB2B0", Offset = "0x1AF9CB0", VA = "0x181AFB2B0", Slot = "9")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027CE token=0x60027CE RVA=0x1AFB2B0");
    }
}
