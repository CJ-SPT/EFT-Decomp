// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.GameTriggers;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Game.GameTriggers.Handlers;

[Token(Token = "0x2001590")]
public sealed class HandlerSniperZoneImmunity : BaseTriggerHandler
{
    [Token(Token = "0x2001591")]
    private enum ETargetAction
    {
        [Token(Token = "0x4008284")]
        Add = 1,

        [Token(Token = "0x4008285")]
        Remove,
    }

    [Token(Token = "0x4008281")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private PlayersWithImmuneToSniperFire _playersWithImmune;

    [Token(Token = "0x4008282")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ETargetAction _targetAction;

    [Token(Token = "0x6008B94")]
    [Address(RVA = "0x2427790", Offset = "0x2426190", VA = "0x182427790")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B94 token=0x6008B94 RVA=0x2427790");
    }

    [Token(Token = "0x6008B95")]
    [Address(RVA = "0x2427840", Offset = "0x2426240", VA = "0x182427840")]
    private void OnTriggerEvent(TriggerEvent triggerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B95 token=0x6008B95 RVA=0x2427840");
    }

    [Token(Token = "0x6008B96")]
    [Address(RVA = "0x24278C0", Offset = "0x24262C0", VA = "0x1824278C0")]
    public HandlerSniperZoneImmunity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008B96 token=0x6008B96 RVA=0x24278C0");
    }
}
