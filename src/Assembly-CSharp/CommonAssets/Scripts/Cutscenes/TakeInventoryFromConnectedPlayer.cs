// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Cutscenes;

[Token(Token = "0x20015EC")]
public class TakeInventoryFromConnectedPlayer : MonoBehaviour
{
    [Token(Token = "0x40083C3")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<PrivateLootableContainer> containers;

    [Token(Token = "0x40083C4")]
    [FieldOffset(Offset = "0x28")]
    private readonly IEnumerable<string> _slotsToIgnoreFirstPart;

    [Token(Token = "0x6008D64")]
    [Address(RVA = "0x246F480", Offset = "0x246DE80", VA = "0x18246F480")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D64 token=0x6008D64 RVA=0x246F480");
    }

    [Token(Token = "0x6008D65")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    public bool TryTakeAwayInventory(Profile profile, int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D65 token=0x6008D65 RVA=0x746A10");
    }

    [Token(Token = "0x6008D66")]
    [Address(RVA = "0x246F540", Offset = "0x246DF40", VA = "0x18246F540")]
    private PrivateLootableContainer GetRandomFreeContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D66 token=0x6008D66 RVA=0x246F540");
    }

    [Token(Token = "0x6008D67")]
    [Address(RVA = "0x246F6B0", Offset = "0x246E0B0", VA = "0x18246F6B0")]
    public TakeInventoryFromConnectedPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008D67 token=0x6008D67 RVA=0x246F6B0");
    }
}
