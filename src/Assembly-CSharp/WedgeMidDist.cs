// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000475")]
public class WedgeMidDist : BaseWedgeLayer
{
    [Token(Token = "0x400179B")]
    [FieldOffset(Offset = "0xB0")]
    private readonly BossWedgeDistTracker _distTracker;

    [Token(Token = "0x400179C")]
    [FieldOffset(Offset = "0xB8")]
    private float _possibleSuppress;

    [Token(Token = "0x400179D")]
    [FieldOffset(Offset = "0xBC")]
    private float _startSuppress;

    [Token(Token = "0x400179E")]
    [FieldOffset(Offset = "0xC0")]
    private float _endAttackMoving;

    [Token(Token = "0x6002177")]
    [Address(RVA = "0x1A31AE0", Offset = "0x1A304E0", VA = "0x181A31AE0")]
    public WedgeMidDist(BotOwner bot, int priority, BossWedgeDistTracker distTracker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002177 token=0x6002177 RVA=0x1A31AE0");
    }

    [Token(Token = "0x6002178")]
    [Address(RVA = "0x1A31B50", Offset = "0x1A30550", VA = "0x181A31B50")]
    private bool WannaSupress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002178 token=0x6002178 RVA=0x1A31B50");
    }

    [Token(Token = "0x6002179")]
    [Address(RVA = "0x1A31BD0", Offset = "0x1A305D0", VA = "0x181A31BD0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002179 token=0x6002179 RVA=0x1A31BD0");
    }

    [Token(Token = "0x600217A")]
    [Address(RVA = "0x1A32100", Offset = "0x1A30B00", VA = "0x181A32100", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600217A token=0x600217A RVA=0x1A32100");
    }

    [Token(Token = "0x600217B")]
    [Address(RVA = "0x1A32210", Offset = "0x1A30C10", VA = "0x181A32210", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600217B token=0x600217B RVA=0x1A32210");
    }

    [Token(Token = "0x600217C")]
    [Address(RVA = "0x1A32420", Offset = "0x1A30E20", VA = "0x181A32420", Slot = "38")]
    protected override AICoreActionEnd EndAttackMovingFlankToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600217C token=0x600217C RVA=0x1A32420");
    }

    [Token(Token = "0x600217D")]
    [Address(RVA = "0x1A32600", Offset = "0x1A31000", VA = "0x181A32600")]
    private bool WannaHelp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600217D token=0x600217D RVA=0x1A32600");
    }

    [Token(Token = "0x600217E")]
    [Address(RVA = "0x1A32690", Offset = "0x1A31090", VA = "0x181A32690", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600217E token=0x600217E RVA=0x1A32690");
    }

    [Token(Token = "0x600217F")]
    [Address(RVA = "0x1A327E0", Offset = "0x1A311E0", VA = "0x181A327E0")]
    private bool GettedHitSoon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600217F token=0x600217F RVA=0x1A327E0");
    }

    [Token(Token = "0x6002180")]
    [Address(RVA = "0x1A32860", Offset = "0x1A31260", VA = "0x181A32860", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002180 token=0x6002180 RVA=0x1A32860");
    }

    [Token(Token = "0x6002181")]
    [Address(RVA = "0x1A32C40", Offset = "0x1A31640", VA = "0x181A32C40", Slot = "31")]
    protected override AICoreActionEnd EndSuppressFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002181 token=0x6002181 RVA=0x1A32C40");
    }

    [Token(Token = "0x6002182")]
    [Address(RVA = "0x1A32D40", Offset = "0x1A31740", VA = "0x181A32D40")]
    private bool SawEnemyLongTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002182 token=0x6002182 RVA=0x1A32D40");
    }

    [Token(Token = "0x6002183")]
    [Address(RVA = "0x1A32DF0", Offset = "0x1A317F0", VA = "0x181A32DF0", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002183 token=0x6002183 RVA=0x1A32DF0");
    }

    [Token(Token = "0x6002184")]
    [Address(RVA = "0x1A32F00", Offset = "0x1A31900", VA = "0x181A32F00", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002184 token=0x6002184 RVA=0x1A32F00");
    }

    [Token(Token = "0x6002185")]
    [Address(RVA = "0x1A33000", Offset = "0x1A31A00", VA = "0x181A33000", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002185 token=0x6002185 RVA=0x1A33000");
    }

    [Token(Token = "0x6002186")]
    [Address(RVA = "0x1A33330", Offset = "0x1A31D30", VA = "0x181A33330", Slot = "37")]
    protected override AICoreActionEnd EndAttackMovingFlank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002186 token=0x6002186 RVA=0x1A33330");
    }

    [Token(Token = "0x6002187")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002187 token=0x6002187 RVA=0xF21D40");
    }

    [Token(Token = "0x6002188")]
    [Address(RVA = "0x1A33420", Offset = "0x1A31E20", VA = "0x181A33420", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002188 token=0x6002188 RVA=0x1A33420");
    }

    [Token(Token = "0x6002189")]
    [Address(RVA = "0x1A33470", Offset = "0x1A31E70", VA = "0x181A33470", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002189 token=0x6002189 RVA=0x1A33470");
    }
}
