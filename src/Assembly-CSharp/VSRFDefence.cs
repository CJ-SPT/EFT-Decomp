// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000469")]
public class VSRFDefence : BaseLogicLayer
{
    [Token(Token = "0x4001778")]
    [FieldOffset(Offset = "0x90")]
    protected int MAX_SDIST_FROM_BOSS;

    [Token(Token = "0x4001779")]
    [FieldOffset(Offset = "0x94")]
    protected int PERIOD_TO_HEAL;

    [Token(Token = "0x400177A")]
    [FieldOffset(Offset = "0x98")]
    protected int MIN_ERFECT_ATTACK_DIST;

    [Token(Token = "0x400177B")]
    [FieldOffset(Offset = "0x9C")]
    protected int PERFECT_ATTACK_DIST;

    [Token(Token = "0x400177C")]
    [FieldOffset(Offset = "0xA0")]
    protected int PERFECT_DIST;

    [Token(Token = "0x400177D")]
    [FieldOffset(Offset = "0xA8")]
    protected CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x400177E")]
    [FieldOffset(Offset = "0xB0")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x400177F")]
    [FieldOffset(Offset = "0xB8")]
    private readonly BotFindPlaceToShoot _finder;

    [Token(Token = "0x6002126")]
    [Address(RVA = "0x1A2A6D0", Offset = "0x1A290D0", VA = "0x181A2A6D0")]
    public VSRFDefence(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002126 token=0x6002126 RVA=0x1A2A6D0");
    }

    [Token(Token = "0x6002127")]
    [Address(RVA = "0x1A2A7A0", Offset = "0x1A291A0", VA = "0x181A2A7A0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002127 token=0x6002127 RVA=0x1A2A7A0");
    }

    [Token(Token = "0x6002128")]
    [Address(RVA = "0x1A2B150", Offset = "0x1A29B50", VA = "0x181A2B150")]
    protected void RecheckCoverAtMiddle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002128 token=0x6002128 RVA=0x1A2B150");
    }

    [Token(Token = "0x6002129")]
    [Address(RVA = "0x1A2B3D0", Offset = "0x1A29DD0", VA = "0x181A2B3D0")]
    protected CoverSearchData ShootData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002129 token=0x6002129 RVA=0x1A2B3D0");
    }

    [Token(Token = "0x600212A")]
    [Address(RVA = "0x1A2B6C0", Offset = "0x1A2A0C0", VA = "0x181A2B6C0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600212A token=0x600212A RVA=0x1A2B6C0");
    }

    [Token(Token = "0x600212B")]
    [Address(RVA = "0x1A2B9C0", Offset = "0x1A2A3C0", VA = "0x181A2B9C0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600212B token=0x600212B RVA=0x1A2B9C0");
    }

    [Token(Token = "0x600212C")]
    [Address(RVA = "0x1A2BED0", Offset = "0x1A2A8D0", VA = "0x181A2BED0")]
    private bool ShouldHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600212C token=0x600212C RVA=0x1A2BED0");
    }

    [Token(Token = "0x600212D")]
    [Address(RVA = "0x1A2C0A0", Offset = "0x1A2AAA0", VA = "0x181A2C0A0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600212D token=0x600212D RVA=0x1A2C0A0");
    }

    [Token(Token = "0x600212E")]
    [Address(RVA = "0x1A2C2E0", Offset = "0x1A2ACE0", VA = "0x181A2C2E0")]
    private ShootToPoint ShootTo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600212E token=0x600212E RVA=0x1A2C2E0");
    }

    [Token(Token = "0x600212F")]
    [Address(RVA = "0x1A2C3E0", Offset = "0x1A2ADE0", VA = "0x181A2C3E0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600212F token=0x600212F RVA=0x1A2C3E0");
    }

    [Token(Token = "0x6002130")]
    [Address(RVA = "0x1A2C460", Offset = "0x1A2AE60", VA = "0x181A2C460", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002130 token=0x6002130 RVA=0x1A2C460");
    }
}
