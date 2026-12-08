// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000563")]
public class UseSurgeKitReservWay : AReserveWayAction
{
    [Token(Token = "0x4001D94")]
    [FieldOffset(Offset = "0x30")]
    public Transform lookToPoint;

    [Token(Token = "0x4001D95")]
    [FieldOffset(Offset = "0x38")]
    public float ChaceToUse100;

    [Token(Token = "0x4001D96")]
    [FieldOffset(Offset = "0x3C")]
    public float ChaceToSit100;

    [Token(Token = "0x4001D97")]
    [FieldOffset(Offset = "0x40")]
    private bool _shallStartInteract;

    [Token(Token = "0x4001D98")]
    [FieldOffset(Offset = "0x44")]
    private EMedsType _curUseType;

    [Token(Token = "0x4001D99")]
    [FieldOffset(Offset = "0x48")]
    private bool _shallSit;

    [Token(Token = "0x4001D9A")]
    [FieldOffset(Offset = "0x4C")]
    private float _startTimeInteract;

    [Token(Token = "0x4001D9B")]
    [FieldOffset(Offset = "0x50")]
    private readonly List<EMedsType> _posibleTypes;

    [Token(Token = "0x17000656")]
    public override Vector3 GoTo
    {
        [Token(Token = "0x6002831")]
        [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002831 token=0x6002831 RVA=0x11FD4B0"); }
    }

    [Token(Token = "0x17000657")]
    public override Vector3 LookShootTo
    {
        [Token(Token = "0x6002832")]
        [Address(RVA = "0x1AFFA10", Offset = "0x1AFE410", VA = "0x181AFFA10", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002832 token=0x6002832 RVA=0x1AFFA10"); }
    }

    [Token(Token = "0x6002833")]
    [Address(RVA = "0x1B03F80", Offset = "0x1B02980", VA = "0x181B03F80", Slot = "6")]
    public override EReserveWayResult ManualUpdate(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002833 token=0x6002833 RVA=0x1B03F80");
    }

    [Token(Token = "0x6002834")]
    [Address(RVA = "0x1B041C0", Offset = "0x1B02BC0", VA = "0x181B041C0", Slot = "7")]
    public override void RefreshData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002834 token=0x6002834 RVA=0x1B041C0");
    }

    [Token(Token = "0x6002835")]
    [Address(RVA = "0x1B00270", Offset = "0x1AFEC70", VA = "0x181B00270", Slot = "8")]
    public override void RefreshBot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002835 token=0x6002835 RVA=0x1B00270");
    }

    [Token(Token = "0x6002836")]
    [Address(RVA = "0x1B047D0", Offset = "0x1B031D0", VA = "0x181B047D0", Slot = "12")]
    public override float TimeToUse(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002836 token=0x6002836 RVA=0x1B047D0");
    }

    [Token(Token = "0x6002837")]
    [Address(RVA = "0x1B04810", Offset = "0x1B03210", VA = "0x181B04810", Slot = "11")]
    public override void ComeTo(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002837 token=0x6002837 RVA=0x1B04810");
    }

    [Token(Token = "0x6002838")]
    [Address(RVA = "0x1B002F0", Offset = "0x1AFECF0", VA = "0x181B002F0", Slot = "10")]
    public override void AutoFix()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002838 token=0x6002838 RVA=0x1B002F0");
    }

    [Token(Token = "0x6002839")]
    [Address(RVA = "0x1B04AA0", Offset = "0x1B034A0", VA = "0x181B04AA0", Slot = "9")]
    public override void DrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002839 token=0x6002839 RVA=0x1B04AA0");
    }

    [Token(Token = "0x600283A")]
    [Address(RVA = "0x1B05110", Offset = "0x1B03B10", VA = "0x181B05110")]
    public UseSurgeKitReservWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600283A token=0x600283A RVA=0x1B05110");
    }
}
