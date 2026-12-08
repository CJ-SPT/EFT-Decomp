// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000564")]
public class WalkReservWay : AReserveWayAction
{
    [Token(Token = "0x4001D9C")]
    [FieldOffset(Offset = "0x30")]
    public List<Vector3> PositionsToWalk;

    [Token(Token = "0x4001D9D")]
    [FieldOffset(Offset = "0x38")]
    private float _nextChangeTime;

    [Token(Token = "0x4001D9E")]
    [FieldOffset(Offset = "0x3C")]
    private float _nextCheckTime;

    [Token(Token = "0x4001D9F")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _targetToGo;

    [Token(Token = "0x17000658")]
    public override Vector3 GoTo
    {
        [Token(Token = "0x600283B")]
        [Address(RVA = "0x1B05210", Offset = "0x1B03C10", VA = "0x181B05210", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600283B token=0x600283B RVA=0x1B05210"); }
    }

    [Token(Token = "0x17000659")]
    public override Vector3 LookShootTo
    {
        [Token(Token = "0x600283C")]
        [Address(RVA = "0x1B05230", Offset = "0x1B03C30", VA = "0x181B05230", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600283C token=0x600283C RVA=0x1B05230"); }
    }

    [Token(Token = "0x600283D")]
    [Address(RVA = "0x1B05280", Offset = "0x1B03C80", VA = "0x181B05280")]
    private void StartStay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600283D token=0x600283D RVA=0x1B05280");
    }

    [Token(Token = "0x600283E")]
    [Address(RVA = "0x1B052E0", Offset = "0x1B03CE0", VA = "0x181B052E0", Slot = "6")]
    public override EReserveWayResult ManualUpdate(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600283E token=0x600283E RVA=0x1B052E0");
    }

    [Token(Token = "0x600283F")]
    [Address(RVA = "0x1B05570", Offset = "0x1B03F70", VA = "0x181B05570", Slot = "7")]
    public override void RefreshData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600283F token=0x600283F RVA=0x1B05570");
    }

    [Token(Token = "0x6002840")]
    [Address(RVA = "0x1B05CF0", Offset = "0x1B046F0", VA = "0x181B05CF0", Slot = "8")]
    public override void RefreshBot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002840 token=0x6002840 RVA=0x1B05CF0");
    }

    [Token(Token = "0x6002841")]
    [Address(RVA = "0x1B05D00", Offset = "0x1B04700", VA = "0x181B05D00", Slot = "9")]
    public override void DrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002841 token=0x6002841 RVA=0x1B05D00");
    }

    [Token(Token = "0x6002842")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public override void ComeTo(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002842 token=0x6002842 RVA=0x6C2000");
    }

    [Token(Token = "0x6002843")]
    [Address(RVA = "0x1B06190", Offset = "0x1B04B90", VA = "0x181B06190", Slot = "10")]
    public override void AutoFix()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002843 token=0x6002843 RVA=0x1B06190");
    }

    [Token(Token = "0x6002844")]
    [Address(RVA = "0x1B061F0", Offset = "0x1B04BF0", VA = "0x181B061F0")]
    public WalkReservWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002844 token=0x6002844 RVA=0x1B061F0");
    }
}
