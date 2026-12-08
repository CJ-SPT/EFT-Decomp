// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005F1")]
internal class GetInCoverRequest : BotRequest
{
    [Token(Token = "0x400207A")]
    [FieldOffset(Offset = "0x70")]
    private Vector3? _nearestPoint;

    [Token(Token = "0x400207B")]
    [FieldOffset(Offset = "0x80")]
    protected CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x400207C")]
    [FieldOffset(Offset = "0x88")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x400207D")]
    [FieldOffset(Offset = "0x8C")]
    private float _endAfterTake;

    [Token(Token = "0x1700076F")]
    public override EBotRequestMode RequestMode
    {
        [Token(Token = "0x6002D2C")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D2C token=0x6002D2C RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6002D2D")]
    [Address(RVA = "0x1B7EBC0", Offset = "0x1B7D5C0", VA = "0x181B7EBC0")]
    public GetInCoverRequest(Player requester, Vector3? nearestPoint, float period = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D2D token=0x6002D2D RVA=0x1B7EBC0");
    }

    [Token(Token = "0x6002D2E")]
    [Address(RVA = "0x1B7EDB0", Offset = "0x1B7D7B0", VA = "0x181B7EDB0", Slot = "7")]
    public override bool CanRequest(BotOwner requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D2E token=0x6002D2E RVA=0x1B7EDB0");
    }

    [Token(Token = "0x6002D2F")]
    [Address(RVA = "0x1B7EE50", Offset = "0x1B7D850", VA = "0x181B7EE50")]
    protected void RecheckCoverAtMiddle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D2F token=0x6002D2F RVA=0x1B7EE50");
    }

    [Token(Token = "0x6002D30")]
    [Address(RVA = "0x1B7F020", Offset = "0x1B7DA20", VA = "0x181B7F020", Slot = "16")]
    public override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D30 token=0x6002D30 RVA=0x1B7F020");
    }

    [Token(Token = "0x6002D31")]
    [Address(RVA = "0x1B7F0A0", Offset = "0x1B7DAA0", VA = "0x181B7F0A0", Slot = "8")]
    public override bool CanProceed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D31 token=0x6002D31 RVA=0x1B7F0A0");
    }

    [Token(Token = "0x6002D32")]
    [Address(RVA = "0x1B7F200", Offset = "0x1B7DC00", VA = "0x181B7F200", Slot = "15")]
    public override bool FindPoint(
        CoverSearchData data,
        Func<CoverSearchData, CustomNavigationPoint> func,
        bool checkCurrent,
        out CustomNavigationPoint customNavigationPoint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D32 token=0x6002D32 RVA=0x1B7F200");
    }

    [Token(Token = "0x6002D33")]
    [Address(RVA = "0x1B7F6B0", Offset = "0x1B7E0B0", VA = "0x181B7F6B0")]
    protected CoverSearchData CoverData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D33 token=0x6002D33 RVA=0x1B7F6B0");
    }

    [Token(Token = "0x6002D34")]
    [Address(RVA = "0x1B7F920", Offset = "0x1B7E320", VA = "0x181B7F920", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D34 token=0x6002D34 RVA=0x1B7F920");
    }
}
