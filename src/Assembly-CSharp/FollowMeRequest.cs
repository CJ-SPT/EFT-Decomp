// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005F0")]
public class FollowMeRequest : BotRequest
{
    [Token(Token = "0x4002075")]
    public const float EXECUTER_FAR_SQRT = 64f;

    [Token(Token = "0x4002076")]
    public const float MAX_SQRT_DIST = 2500f;

    [Token(Token = "0x4002077")]
    public const float MAX_SQRT_DIST_FROM_TAKE_POINT = 40000f;

    [Token(Token = "0x4002078")]
    [FieldOffset(Offset = "0x70")]
    public Vector3 StartExecuterPosition;

    [Token(Token = "0x4002079")]
    [FieldOffset(Offset = "0x7C")]
    private float _startExecute;

    [Token(Token = "0x1700076E")]
    public override EBotRequestMode RequestMode
    {
        [Token(Token = "0x6002D22")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D22 token=0x6002D22 RVA=0xB5B000"); }
    }

    [Token(Token = "0x6002D21")]
    [Address(RVA = "0x1B7DF60", Offset = "0x1B7C960", VA = "0x181B7DF60")]
    public FollowMeRequest(Player requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D21 token=0x6002D21 RVA=0x1B7DF60");
    }

    [Token(Token = "0x6002D23")]
    [Address(RVA = "0x1B7DF80", Offset = "0x1B7C980", VA = "0x181B7DF80", Slot = "6")]
    public override bool CanStartExecute(BotOwner executor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D23 token=0x6002D23 RVA=0x1B7DF80");
    }

    [Token(Token = "0x6002D24")]
    [Address(RVA = "0x1B7E1A0", Offset = "0x1B7CBA0", VA = "0x181B7E1A0", Slot = "8")]
    public override bool CanProceed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D24 token=0x6002D24 RVA=0x1B7E1A0");
    }

    [Token(Token = "0x6002D25")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public override void PlayerDestroy(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D25 token=0x6002D25 RVA=0x6C2000");
    }

    [Token(Token = "0x6002D26")]
    [Address(RVA = "0x1B7E520", Offset = "0x1B7CF20", VA = "0x181B7E520")]
    public Vector3 CurTragte()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D26 token=0x6002D26 RVA=0x1B7E520");
    }

    [Token(Token = "0x6002D27")]
    [Address(RVA = "0x1B7E6D0", Offset = "0x1B7D0D0", VA = "0x181B7E6D0")]
    public bool IsExecuterFar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D27 token=0x6002D27 RVA=0x1B7E6D0");
    }

    [Token(Token = "0x6002D28")]
    [Address(RVA = "0x1B7E900", Offset = "0x1B7D300", VA = "0x181B7E900")]
    public bool IsExecuterTooFar()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D28 token=0x6002D28 RVA=0x1B7E900");
    }

    [Token(Token = "0x6002D29")]
    [Address(RVA = "0x1B7EA00", Offset = "0x1B7D400", VA = "0x181B7EA00", Slot = "16")]
    public override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D29 token=0x6002D29 RVA=0x1B7EA00");
    }

    [Token(Token = "0x6002D2A")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool CanRequest(BotOwner requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D2A token=0x6002D2A RVA=0x746A10");
    }

    [Token(Token = "0x6002D2B")]
    [Address(RVA = "0x1B7EA90", Offset = "0x1B7D490", VA = "0x181B7EA90")]
    private bool IsIamFarMyZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D2B token=0x6002D2B RVA=0x1B7EA90");
    }
}
