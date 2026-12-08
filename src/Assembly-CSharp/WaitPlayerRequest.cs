// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20005FE")]
internal class WaitPlayerRequest : BotRequest
{
    [Token(Token = "0x40020A2")]
    [FieldOffset(Offset = "0x70")]
    private float _endTime;

    [Token(Token = "0x40020A3")]
    private const float PERIOD_WAIT = 5f;

    [Token(Token = "0x1700077F")]
    public override EBotRequestMode RequestMode
    {
        [Token(Token = "0x6002D92")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D92 token=0x6002D92 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x6002D91")]
    [Address(RVA = "0x1B84E80", Offset = "0x1B83880", VA = "0x181B84E80")]
    public WaitPlayerRequest(Player requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D91 token=0x6002D91 RVA=0x1B84E80");
    }

    [Token(Token = "0x6002D93")]
    [Address(RVA = "0x1B84EB0", Offset = "0x1B838B0", VA = "0x181B84EB0", Slot = "7")]
    public override bool CanRequest(BotOwner requester)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D93 token=0x6002D93 RVA=0x1B84EB0");
    }

    [Token(Token = "0x6002D94")]
    [Address(RVA = "0x1B84F00", Offset = "0x1B83900", VA = "0x181B84F00", Slot = "10")]
    public override void Take(BotOwner executor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D94 token=0x6002D94 RVA=0x1B84F00");
    }

    [Token(Token = "0x6002D95")]
    [Address(RVA = "0x1B84F80", Offset = "0x1B83980", VA = "0x181B84F80", Slot = "8")]
    public override bool CanProceed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D95 token=0x6002D95 RVA=0x1B84F80");
    }

    [Token(Token = "0x6002D96")]
    [Address(RVA = "0x1B85040", Offset = "0x1B83A40", VA = "0x181B85040", Slot = "16")]
    public override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D96 token=0x6002D96 RVA=0x1B85040");
    }
}
