// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003C3")]
public class BlackDivisionDefence : BlackDivisionAbstract
{
    [Token(Token = "0x4001399")]
    [FieldOffset(Offset = "0x98")]
    private readonly BotFindPlaceToShoot _finder;

    [Token(Token = "0x400139A")]
    [FieldOffset(Offset = "0xA0")]
    protected int MIN_ERFECT_ATTACK_DIST;

    [Token(Token = "0x400139B")]
    [FieldOffset(Offset = "0xA4")]
    protected int PERFECT_ATTACK_DIST;

    [Token(Token = "0x400139C")]
    [FieldOffset(Offset = "0xA8")]
    protected int PERIOD_TO_HEAL;

    [Token(Token = "0x60019EB")]
    [Address(RVA = "0x109D8D0", Offset = "0x109C2D0", VA = "0x18109D8D0")]
    public BlackDivisionDefence(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019EB token=0x60019EB RVA=0x109D8D0");
    }

    [Token(Token = "0x60019EC")]
    [Address(RVA = "0x109D990", Offset = "0x109C390", VA = "0x18109D990")]
    private bool ShouldHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019EC token=0x60019EC RVA=0x109D990");
    }

    [Token(Token = "0x60019ED")]
    [Address(RVA = "0x109DAB0", Offset = "0x109C4B0", VA = "0x18109DAB0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019ED token=0x60019ED RVA=0x109DAB0");
    }

    [Token(Token = "0x60019EE")]
    [Address(RVA = "0x109DF80", Offset = "0x109C980", VA = "0x18109DF80", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019EE token=0x60019EE RVA=0x109DF80");
    }

    [Token(Token = "0x60019EF")]
    [Address(RVA = "0x109E3B0", Offset = "0x109CDB0", VA = "0x18109E3B0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019EF token=0x60019EF RVA=0x109E3B0");
    }

    [Token(Token = "0x60019F0")]
    [Address(RVA = "0x109E5B0", Offset = "0x109CFB0", VA = "0x18109E5B0")]
    private ShootToPoint ShootTo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F0 token=0x60019F0 RVA=0x109E5B0");
    }

    [Token(Token = "0x60019F1")]
    [Address(RVA = "0x109E6B0", Offset = "0x109D0B0", VA = "0x18109E6B0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F1 token=0x60019F1 RVA=0x109E6B0");
    }

    [Token(Token = "0x60019F2")]
    [Address(RVA = "0x109E9C0", Offset = "0x109D3C0", VA = "0x18109E9C0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F2 token=0x60019F2 RVA=0x109E9C0");
    }

    [Token(Token = "0x60019F3")]
    [Address(RVA = "0x109EAF0", Offset = "0x109D4F0", VA = "0x18109EAF0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F3 token=0x60019F3 RVA=0x109EAF0");
    }

    [Token(Token = "0x60019F4")]
    [Address(RVA = "0x109EB80", Offset = "0x109D580", VA = "0x18109EB80", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F4 token=0x60019F4 RVA=0x109EB80");
    }
}
