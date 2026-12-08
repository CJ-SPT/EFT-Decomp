// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000477")]
public class WedgeTargetLayer : BaseWedgeLayer
{
    [Token(Token = "0x40017A8")]
    [FieldOffset(Offset = "0xB0")]
    private float _nextCoverChnage;

    [Token(Token = "0x40017A9")]
    private const float SDIST_FAR_OK = 289f;

    [Token(Token = "0x600219D")]
    [Address(RVA = "0x1A35C50", Offset = "0x1A34650", VA = "0x181A35C50")]
    public WedgeTargetLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600219D token=0x600219D RVA=0x1A35C50");
    }

    [Token(Token = "0x600219E")]
    [Address(RVA = "0x1A35C60", Offset = "0x1A34660", VA = "0x181A35C60", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600219E token=0x600219E RVA=0x1A35C60");
    }

    [Token(Token = "0x600219F")]
    [Address(RVA = "0x1A35EF0", Offset = "0x1A348F0", VA = "0x181A35EF0", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600219F token=0x600219F RVA=0x1A35EF0");
    }

    [Token(Token = "0x60021A0")]
    [Address(RVA = "0x1A361B0", Offset = "0x1A34BB0", VA = "0x181A361B0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021A0 token=0x60021A0 RVA=0x1A361B0");
    }

    [Token(Token = "0x60021A1")]
    [Address(RVA = "0x1A36490", Offset = "0x1A34E90", VA = "0x181A36490", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021A1 token=0x60021A1 RVA=0x1A36490");
    }

    [Token(Token = "0x60021A2")]
    [Address(RVA = "0x1A36760", Offset = "0x1A35160", VA = "0x181A36760")]
    private bool IsFarEnought(GroupPoint arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021A2 token=0x60021A2 RVA=0x1A36760");
    }

    [Token(Token = "0x60021A3")]
    [Address(RVA = "0x10AABF0", Offset = "0x10A95F0", VA = "0x1810AABF0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021A3 token=0x60021A3 RVA=0x10AABF0");
    }

    [Token(Token = "0x60021A4")]
    [Address(RVA = "0x1A36810", Offset = "0x1A35210", VA = "0x181A36810", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060021A4 token=0x60021A4 RVA=0x1A36810");
    }
}
