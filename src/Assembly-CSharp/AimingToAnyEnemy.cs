// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200015E")]
public class AimingToAnyEnemy : Aiming
{
    [Token(Token = "0x400081D")]
    private const float SUPPRESS_PERIOD = 4f;

    [Token(Token = "0x400081E")]
    [FieldOffset(Offset = "0x38")]
    private AIPeriodAction _checkPlaceToAttack;

    [Token(Token = "0x400081F")]
    [FieldOffset(Offset = "0x40")]
    private AIPeriodAction _periodRaycast;

    [Token(Token = "0x4000820")]
    [FieldOffset(Offset = "0x48")]
    private Vector3? _placeToShoot;

    [Token(Token = "0x4000821")]
    [FieldOffset(Offset = "0x58")]
    private bool _isRaycastOk;

    [Token(Token = "0x60008F6")]
    [Address(RVA = "0x1B6F510", Offset = "0x1B6DF10", VA = "0x181B6F510")]
    public AimingToAnyEnemy(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008F6 token=0x60008F6 RVA=0x1B6F510");
    }

    [Token(Token = "0x60008F7")]
    [Address(RVA = "0x1B6F800", Offset = "0x1B6E200", VA = "0x181B6F800")]
    private void RaycastCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008F7 token=0x60008F7 RVA=0x1B6F800");
    }

    [Token(Token = "0x60008F8")]
    [Address(RVA = "0x1B6FC10", Offset = "0x1B6E610", VA = "0x181B6FC10")]
    private void FindPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008F8 token=0x60008F8 RVA=0x1B6FC10");
    }

    [Token(Token = "0x60008F9")]
    [Address(RVA = "0x1B6FDF0", Offset = "0x1B6E7F0", VA = "0x181B6FDF0", Slot = "10")]
    protected override BotAimTarget? GetTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008F9 token=0x60008F9 RVA=0x1B6FDF0");
    }
}
