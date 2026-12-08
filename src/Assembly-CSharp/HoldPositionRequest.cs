// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005F4")]
public class HoldPositionRequest : BotRequest
{
    [Token(Token = "0x4002081")]
    private const float distToCatchHit = 12f;

    [Token(Token = "0x4002082")]
    private const float freeSignDistMeters = 25f;

    [Token(Token = "0x4002083")]
    [FieldOffset(Offset = "0x70")]
    public Vector3? Direction;

    [Token(Token = "0x17000773")]
    public override EBotRequestMode RequestMode
    {
        [Token(Token = "0x6002D44")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D44 token=0x6002D44 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6002D43")]
    [Address(RVA = "0x1B7FDA0", Offset = "0x1B7E7A0", VA = "0x181B7FDA0")]
    public HoldPositionRequest(Player requester, Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D43 token=0x6002D43 RVA=0x1B7FDA0");
    }

    [Token(Token = "0x6002D45")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public override void PlayerDestroy(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D45 token=0x6002D45 RVA=0x6C2000");
    }

    [Token(Token = "0x6002D46")]
    [Address(RVA = "0x1B7FED0", Offset = "0x1B7E8D0", VA = "0x181B7FED0", Slot = "10")]
    public override void Take(BotOwner executor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D46 token=0x6002D46 RVA=0x1B7FED0");
    }

    [Token(Token = "0x6002D47")]
    [Address(RVA = "0x113D180", Offset = "0x113BB80", VA = "0x18113D180", Slot = "16")]
    public override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D47 token=0x6002D47 RVA=0x113D180");
    }

    [Token(Token = "0x6002D48")]
    [Address(RVA = "0x1B7FCB0", Offset = "0x1B7E6B0", VA = "0x181B7FCB0", Slot = "8")]
    public override bool CanProceed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D48 token=0x6002D48 RVA=0x1B7FCB0");
    }

    [Token(Token = "0x6002D49")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool CanRequest(BotOwner requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D49 token=0x6002D49 RVA=0x746A10");
    }

    [Token(Token = "0x6002D4A")]
    [Address(RVA = "0x1B80010", Offset = "0x1B7EA10", VA = "0x181B80010")]
    public void SetDirection(Vector3 dir, Vector3 headPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D4A token=0x6002D4A RVA=0x1B80010");
    }

    [Token(Token = "0x6002D4B")]
    [Address(RVA = "0x1B805D0", Offset = "0x1B7EFD0", VA = "0x181B805D0")]
    private void ApplyDir(Vector3 dir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D4B token=0x6002D4B RVA=0x1B805D0");
    }
}
