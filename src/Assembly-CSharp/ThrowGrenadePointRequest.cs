// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005FC")]
public class ThrowGrenadePointRequest : ThrowGrenadeRequest
{
    [Token(Token = "0x400209D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static List<AIGreandeAng> angsToTestStub;

    [Token(Token = "0x400209E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly Vector3 _placeToThrow;

    [Token(Token = "0x400209F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    private readonly ThrowWeapType? _throwType;

    [Token(Token = "0x1700077A")]
    public override Vector3 PlaceToThrow
    {
        [Token(Token = "0x6002D7D")]
        [Address(RVA = "0x1B842E0", Offset = "0x1B82CE0", VA = "0x181B842E0", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D7D token=0x6002D7D RVA=0x1B842E0"); }
    }

    [Token(Token = "0x6002D7C")]
    [Address(RVA = "0x1B836E0", Offset = "0x1B820E0", VA = "0x181B836E0")]
    public static AIGreanageThrowData GetThrowTraectory(
        Vector3 placeToThrow,
        BotOwner executor,
        ThrowWeapType? throwType,
        Vector3? fromThrowPlace,
        [Optional] List<AIGreandeAng> angsToTest
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D7C token=0x6002D7C RVA=0x1B836E0");
    }

    [Token(Token = "0x6002D7E")]
    [Address(RVA = "0x1B84310", Offset = "0x1B82D10", VA = "0x181B84310")]
    public ThrowGrenadePointRequest(IPlayer requester, Vector3 placeToThrow, [Optional] ThrowWeapType? throwType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D7E token=0x6002D7E RVA=0x1B84310");
    }

    [Token(Token = "0x6002D7F")]
    [Address(RVA = "0x1B84370", Offset = "0x1B82D70", VA = "0x181B84370")]
    public ThrowGrenadePointRequest(IPlayer requester, AIGreanageThrowData throwData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D7F token=0x6002D7F RVA=0x1B84370");
    }

    [Token(Token = "0x6002D80")]
    [Address(RVA = "0x1B84410", Offset = "0x1B82E10", VA = "0x181B84410", Slot = "10")]
    public override void Take(BotOwner executor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D80 token=0x6002D80 RVA=0x1B84410");
    }

    [Token(Token = "0x6002D81")]
    [Address(RVA = "0x1B84760", Offset = "0x1B83160", VA = "0x181B84760")]
    static ThrowGrenadePointRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D81 token=0x6002D81 RVA=0x1B84760");
    }
}
