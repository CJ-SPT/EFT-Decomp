// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000560")]
public class ShootReservWay : AReserveWayAction
{
    [Token(Token = "0x4001D80")]
    [FieldOffset(Offset = "0x30")]
    public List<Transform> TargetToShoot;

    [Token(Token = "0x4001D81")]
    [FieldOffset(Offset = "0x38")]
    public float StayPeriod;

    [Token(Token = "0x4001D82")]
    [FieldOffset(Offset = "0x3C")]
    public float ShootPeriod;

    [Token(Token = "0x4001D83")]
    [FieldOffset(Offset = "0x40")]
    private float _nextChangeTime;

    [Token(Token = "0x4001D84")]
    [FieldOffset(Offset = "0x44")]
    private bool _atPlace;

    [Token(Token = "0x4001D85")]
    [FieldOffset(Offset = "0x45")]
    private bool _isShootingSNow;

    [Token(Token = "0x4001D86")]
    [FieldOffset(Offset = "0x48")]
    private Vector3 _curSelectedTarget;

    [Token(Token = "0x17000652")]
    public override Vector3 GoTo
    {
        [Token(Token = "0x6002819")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002819 token=0x6002819 RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x17000653")]
    public override Vector3 LookShootTo
    {
        [Token(Token = "0x600281A")]
        [Address(RVA = "0xFCDD10", Offset = "0xFCC710", VA = "0x180FCDD10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600281A token=0x600281A RVA=0xFCDD10"); }
    }

    [Token(Token = "0x600281B")]
    [Address(RVA = "0x1B01AE0", Offset = "0x1B004E0", VA = "0x181B01AE0", Slot = "6")]
    public override EReserveWayResult ManualUpdate(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600281B token=0x600281B RVA=0x1B01AE0");
    }

    [Token(Token = "0x600281C")]
    [Address(RVA = "0x1B01C10", Offset = "0x1B00610", VA = "0x181B01C10", Slot = "11")]
    public override void ComeTo(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600281C token=0x600281C RVA=0x1B01C10");
    }

    [Token(Token = "0x600281D")]
    [Address(RVA = "0x1B002F0", Offset = "0x1AFECF0", VA = "0x181B002F0", Slot = "10")]
    public override void AutoFix()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600281D token=0x600281D RVA=0x1B002F0");
    }

    [Token(Token = "0x600281E")]
    [Address(RVA = "0x1B01D40", Offset = "0x1B00740", VA = "0x181B01D40", Slot = "7")]
    public override void RefreshData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600281E token=0x600281E RVA=0x1B01D40");
    }

    [Token(Token = "0x600281F")]
    [Address(RVA = "0x1B025A0", Offset = "0x1B00FA0", VA = "0x181B025A0", Slot = "8")]
    public override void RefreshBot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600281F token=0x600281F RVA=0x1B025A0");
    }

    [Token(Token = "0x6002820")]
    [Address(RVA = "0x1B025B0", Offset = "0x1B00FB0", VA = "0x181B025B0", Slot = "9")]
    public override void DrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002820 token=0x6002820 RVA=0x1B025B0");
    }

    [Token(Token = "0x6002821")]
    [Address(RVA = "0x1B02E90", Offset = "0x1B01890", VA = "0x181B02E90")]
    public ShootReservWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002821 token=0x6002821 RVA=0x1B02E90");
    }
}
