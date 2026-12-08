// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003EB")]
public abstract class BirdEyeAbstractLayer : BaseLogicLayer
{
    [Token(Token = "0x4001435")]
    [FieldOffset(Offset = "0x90")]
    protected CustomNavigationPoint _cacheCover;

    [Token(Token = "0x4001436")]
    protected const float DIST_SHOOT_FROM_PLACE = 30f;

    [Token(Token = "0x4001437")]
    [FieldOffset(Offset = "0x98")]
    protected int MIN_ERFECT_ATTACK_DIST;

    [Token(Token = "0x4001438")]
    [FieldOffset(Offset = "0x9C")]
    protected int PERFECT_ATTACK_DIST;

    [Token(Token = "0x4001439")]
    [FieldOffset(Offset = "0xA0")]
    private float _nextRefreshFindPoint;

    [Token(Token = "0x400143A")]
    [FieldOffset(Offset = "0xA4")]
    protected float _blockRunUntil;

    [Token(Token = "0x400143B")]
    [FieldOffset(Offset = "0xA8")]
    protected float _waitShootUntil;

    [Token(Token = "0x400143C")]
    [FieldOffset(Offset = "0xB0")]
    protected ShootToPoint _pointICanShoot;

    [Token(Token = "0x6001B3E")]
    [Address(RVA = "0x1241220", Offset = "0x123FC20", VA = "0x181241220")]
    protected BirdEyeAbstractLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B3E token=0x6001B3E RVA=0x1241220");
    }

    [Token(Token = "0x6001B3F")]
    [Address(RVA = "0x1241240", Offset = "0x123FC40", VA = "0x181241240")]
    protected AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetFinalDecision(
        bool replaceShoot,
        BotFindPlaceToShoot findPlaceToShoot,
        ShootToPoint shootToPoint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B3F token=0x6001B3F RVA=0x1241240");
    }

    [Token(Token = "0x6001B40")]
    [Address(RVA = "0x1241AC0", Offset = "0x12404C0", VA = "0x181241AC0")]
    protected AICoreActionResult<BotLogicDecision, CoreActionResultParams> ShootFromPlaceWithTime(string cause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B40 token=0x6001B40 RVA=0x1241AC0");
    }

    [Token(Token = "0x6001B41")]
    [Address(RVA = "0x1241B90", Offset = "0x1240590", VA = "0x181241B90")]
    protected void PeriodRefreshFindPoint(ShootToPoint curShootPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B41 token=0x6001B41 RVA=0x1241B90");
    }

    [Token(Token = "0x6001B42")]
    protected abstract ShootToPoint GetShootPoint();

    [Token(Token = "0x6001B43")]
    [Address(RVA = "0x1241D00", Offset = "0x1240700", VA = "0x181241D00")]
    private void FindCachePoint(ShootToPoint posibleTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B43 token=0x6001B43 RVA=0x1241D00");
    }

    [Token(Token = "0x6001B44")]
    [Address(RVA = "0x1242AD0", Offset = "0x12414D0", VA = "0x181242AD0", Slot = "40")]
    protected override AICoreActionEnd EndLayNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B44 token=0x6001B44 RVA=0x1242AD0");
    }

    [Token(Token = "0x6001B45")]
    [Address(RVA = "0x1242D10", Offset = "0x1241710", VA = "0x181242D10", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B45 token=0x6001B45 RVA=0x1242D10");
    }
}
