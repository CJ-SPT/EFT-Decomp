// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005F9")]
public class ThrowGrenadePlaceRequest : ThrowGrenadeRequest
{
    [Token(Token = "0x4002093")]
    [FieldOffset(Offset = "0x88")]
    private readonly ThrowGrenadePlace _placeToThrow;

    [Token(Token = "0x4002094")]
    [FieldOffset(Offset = "0x90")]
    private readonly Action _callbackFinish;

    [Token(Token = "0x4002095")]
    [FieldOffset(Offset = "0x98")]
    private readonly OpenDoorRequest _doorOpenRequest;

    [Token(Token = "0x4002096")]
    [FieldOffset(Offset = "0xA0")]
    private bool isDoorOpened;

    [Token(Token = "0x17000777")]
    public override Vector3 PlaceToThrow
    {
        [Token(Token = "0x6002D6B")]
        [Address(RVA = "0x1B81F30", Offset = "0x1B80930", VA = "0x181B81F30", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D6B token=0x6002D6B RVA=0x1B81F30"); }
    }

    [Token(Token = "0x6002D6C")]
    [Address(RVA = "0x1B82030", Offset = "0x1B80A30", VA = "0x181B82030")]
    public ThrowGrenadePlaceRequest(Player requester, ThrowGrenadePlace pos, OpenDoorRequest doorOpenRequest, Action callbackFinish)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D6C token=0x6002D6C RVA=0x1B82030");
    }

    [Token(Token = "0x6002D6D")]
    [Address(RVA = "0x1B82310", Offset = "0x1B80D10", VA = "0x181B82310", Slot = "10")]
    public override void Take(BotOwner executor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D6D token=0x6002D6D RVA=0x1B82310");
    }

    [Token(Token = "0x6002D6E")]
    [Address(RVA = "0x1B82480", Offset = "0x1B80E80", VA = "0x181B82480", Slot = "6")]
    public override bool CanStartExecute(BotOwner executer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D6E token=0x6002D6E RVA=0x1B82480");
    }

    [Token(Token = "0x6002D6F")]
    [Address(RVA = "0x1B825A0", Offset = "0x1B80FA0", VA = "0x181B825A0", Slot = "8")]
    public override bool CanProceed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D6F token=0x6002D6F RVA=0x1B825A0");
    }

    [Token(Token = "0x6002D70")]
    [Address(RVA = "0xD2D350", Offset = "0xD2BD50", VA = "0x180D2D350", Slot = "18")]
    public override bool CanThrow()
    {
        // Reimplemented token=0x06002D70 nativeRVA=0xD2D350.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.isDoorOpened;
    }

    [Token(Token = "0x6002D71")]
    [Address(RVA = "0x1B827F0", Offset = "0x1B811F0", VA = "0x181B827F0")]
    private void OnDoorOpened(bool obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D71 token=0x6002D71 RVA=0x1B827F0");
    }

    [Token(Token = "0x6002D72")]
    [Address(RVA = "0x1B82890", Offset = "0x1B81290", VA = "0x181B82890", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D72 token=0x6002D72 RVA=0x1B82890");
    }
}
