// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000423")]
public abstract class KolontayAbstractFightLayer : BaseLogicLayer
{
    [Token(Token = "0x400155A")]
    [FieldOffset(Offset = "0x90")]
    protected float TRY_SEARCH_COVER_PERIOD;

    [Token(Token = "0x400155B")]
    [FieldOffset(Offset = "0x94")]
    protected float _notFoundCoverTime;

    [Token(Token = "0x400155C")]
    [FieldOffset(Offset = "0x98")]
    protected float _blockTunUntil;

    [Token(Token = "0x6001D9D")]
    [Address(RVA = "0x156D780", Offset = "0x156C180", VA = "0x18156D780")]
    protected KolontayAbstractFightLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D9D token=0x6001D9D RVA=0x156D780");
    }

    [Token(Token = "0x6001D9E")]
    [Address(RVA = "0x156D7A0", Offset = "0x156C1A0", VA = "0x18156D7A0", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D9E token=0x6001D9E RVA=0x156D7A0");
    }

    [Token(Token = "0x6001D9F")]
    [Address(RVA = "0x156D9C0", Offset = "0x156C3C0", VA = "0x18156D9C0")]
    protected AICoreActionResult<BotLogicDecision, CoreActionResultParams> HoldOrCoverRunKolontay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D9F token=0x6001D9F RVA=0x156D9C0");
    }

    [Token(Token = "0x6001DA0")]
    [Address(RVA = "0x156DC50", Offset = "0x156C650", VA = "0x18156DC50", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DA0 token=0x6001DA0 RVA=0x156DC50");
    }

    [Token(Token = "0x6001DA1")]
    [Address(RVA = "0x156DDB0", Offset = "0x156C7B0", VA = "0x18156DDB0")]
    protected bool CoverNotFound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DA1 token=0x6001DA1 RVA=0x156DDB0");
    }

    [Token(Token = "0x6001DA2")]
    [Address(RVA = "0x156DE10", Offset = "0x156C810", VA = "0x18156DE10")]
    protected AICoreActionResult<BotLogicDecision, CoreActionResultParams> ShootOrDogFight(string info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DA2 token=0x6001DA2 RVA=0x156DE10");
    }
}
