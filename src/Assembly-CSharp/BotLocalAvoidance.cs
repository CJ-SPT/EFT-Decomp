// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000513")]
public class BotLocalAvoidance : BotData
{
    [Token(Token = "0x4001BDB")]
    [FieldOffset(Offset = "0x18")]
    private Vector3 _totalOffset;

    [Token(Token = "0x4001BDC")]
    [FieldOffset(Offset = "0x24")]
    private Vector3 _notLinkedOffset;

    [Token(Token = "0x4001BDD")]
    [FieldOffset(Offset = "0x30")]
    private bool _haveOffset;

    [Token(Token = "0x4001BDE")]
    [FieldOffset(Offset = "0x34")]
    private float _blockUntil;

    [Token(Token = "0x4001BDF")]
    private const float SpeedDesrease = 0.9f;

    [Token(Token = "0x4001BE0")]
    private const float SpeedIncrease = 1.2f;

    [Token(Token = "0x4001BE1")]
    private const float MaxDistToOfBypass = 0.3f;

    [Token(Token = "0x4001BE2")]
    private const float DistToBeClose = 2.1f;

    [Token(Token = "0x4001BE3")]
    private const float DistToBeCloseExt = 2.52f;

    [Token(Token = "0x4001BE4")]
    [FieldOffset(Offset = "0x38")]
    private bool thisFrameDecrease;

    [Token(Token = "0x4001BE5")]
    [FieldOffset(Offset = "0x39")]
    private bool ClientDisableAvoidance;

    [Token(Token = "0x4001BE6")]
    [FieldOffset(Offset = "0x3A")]
    private bool DisableAvoidance;

    [Token(Token = "0x170005F6")]
    public Vector3 TotalOffset
    {
        [Token(Token = "0x6002594")]
        [Address(RVA = "0xE833D0", Offset = "0xE81DD0", VA = "0x180E833D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002594 token=0x6002594 RVA=0xE833D0"); }
    }

    [Token(Token = "0x170005F7")]
    public Vector3 NotLinkedOffset
    {
        [Token(Token = "0x6002595")]
        [Address(RVA = "0x75CC30", Offset = "0x75B630", VA = "0x18075CC30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002595 token=0x6002595 RVA=0x75CC30"); }
    }

    [Token(Token = "0x6002596")]
    [Address(RVA = "0x1ABEF00", Offset = "0x1ABD900", VA = "0x181ABEF00")]
    public BotLocalAvoidance(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002596 token=0x6002596 RVA=0x1ABEF00");
    }

    [Token(Token = "0x6002597")]
    [Address(RVA = "0x1ABEFE0", Offset = "0x1ABD9E0", VA = "0x181ABEFE0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002597 token=0x6002597 RVA=0x1ABEFE0");
    }

    [Token(Token = "0x6002598")]
    [Address(RVA = "0x1ABF950", Offset = "0x1ABE350", VA = "0x181ABF950")]
    private void OffsetDecrease()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002598 token=0x6002598 RVA=0x1ABF950");
    }

    [Token(Token = "0x6002599")]
    [Address(RVA = "0x1ABFAC0", Offset = "0x1ABE4C0", VA = "0x181ABFAC0")]
    private void AddPower(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002599 token=0x6002599 RVA=0x1ABFAC0");
    }

    [Token(Token = "0x600259A")]
    [Address(RVA = "0x1ABFC80", Offset = "0x1ABE680", VA = "0x181ABFC80")]
    public void UpdateTotal(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600259A token=0x600259A RVA=0x1ABFC80");
    }

    [Token(Token = "0x600259B")]
    [Address(RVA = "0x1ABFD30", Offset = "0x1ABE730", VA = "0x181ABFD30")]
    public void DropOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600259B token=0x600259B RVA=0x1ABFD30");
    }
}
