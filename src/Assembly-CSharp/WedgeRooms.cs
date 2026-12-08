// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000476")]
public class WedgeRooms : BaseWedgeLayer
{
    [Token(Token = "0x400179F")]
    private const float STIM_COOLDOWN_SEC = 30f;

    [Token(Token = "0x40017A0")]
    private const float STIM_NEED_NO_PERSONAL_SIGHT_SEC = 15f;

    [Token(Token = "0x40017A1")]
    [FieldOffset(Offset = "0xB0")]
    private readonly BossWedgeDistTracker _distTracker;

    [Token(Token = "0x40017A2")]
    [FieldOffset(Offset = "0xB8")]
    private new CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x40017A3")]
    [FieldOffset(Offset = "0xC0")]
    private float _nextRefreshCover;

    [Token(Token = "0x40017A4")]
    [FieldOffset(Offset = "0xC4")]
    private float _lastChangeCover;

    [Token(Token = "0x40017A5")]
    public const float STEP_AWAY_DIST = 5f;

    [Token(Token = "0x40017A6")]
    [FieldOffset(Offset = "0xC8")]
    private bool _endAttacklMoving;

    [Token(Token = "0x40017A7")]
    [FieldOffset(Offset = "0xCC")]
    private int _curPlaceId;

    [Token(Token = "0x600218A")]
    [Address(RVA = "0x1A334B0", Offset = "0x1A31EB0", VA = "0x181A334B0")]
    public WedgeRooms(BotOwner bot, int priority, BossWedgeDistTracker distTracker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600218A token=0x600218A RVA=0x1A334B0");
    }

    [Token(Token = "0x600218B")]
    [Address(RVA = "0x1A33530", Offset = "0x1A31F30", VA = "0x181A33530", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600218B token=0x600218B RVA=0x1A33530");
    }

    [Token(Token = "0x600218C")]
    [Address(RVA = "0x1A34530", Offset = "0x1A32F30", VA = "0x181A34530", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600218C token=0x600218C RVA=0x1A34530");
    }

    [Token(Token = "0x600218D")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600218D token=0x600218D RVA=0xF21D40");
    }

    [Token(Token = "0x600218E")]
    [Address(RVA = "0x1A345C0", Offset = "0x1A32FC0", VA = "0x181A345C0", Slot = "38")]
    protected override AICoreActionEnd EndAttackMovingFlankToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600218E token=0x600218E RVA=0x1A345C0");
    }

    [Token(Token = "0x600218F")]
    [Address(RVA = "0x1A347A0", Offset = "0x1A331A0", VA = "0x181A347A0")]
    private bool WannaHelp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600218F token=0x600218F RVA=0x1A347A0");
    }

    [Token(Token = "0x6002190")]
    [Address(RVA = "0x1A34870", Offset = "0x1A33270", VA = "0x181A34870")]
    private bool ShouldDoSuppress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002190 token=0x6002190 RVA=0x1A34870");
    }

    [Token(Token = "0x6002191")]
    [Address(RVA = "0x1A34910", Offset = "0x1A33310", VA = "0x181A34910")]
    private bool ShallTryStimulatorsInRooms(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002191 token=0x6002191 RVA=0x1A34910");
    }

    [Token(Token = "0x6002192")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002192 token=0x6002192 RVA=0xF21D40");
    }

    [Token(Token = "0x6002193")]
    [Address(RVA = "0x1A34AB0", Offset = "0x1A334B0", VA = "0x181A34AB0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002193 token=0x6002193 RVA=0x1A34AB0");
    }

    [Token(Token = "0x6002194")]
    [Address(RVA = "0x1A30E40", Offset = "0x1A2F840", VA = "0x181A30E40")]
    private bool SawEnemyLongTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002194 token=0x6002194 RVA=0x1A30E40");
    }

    [Token(Token = "0x6002195")]
    [Address(RVA = "0x1A34BA0", Offset = "0x1A335A0", VA = "0x181A34BA0")]
    private bool GetHitRecently()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002195 token=0x6002195 RVA=0x1A34BA0");
    }

    [Token(Token = "0x6002196")]
    [Address(RVA = "0x1A34C70", Offset = "0x1A33670", VA = "0x181A34C70", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002196 token=0x6002196 RVA=0x1A34C70");
    }

    [Token(Token = "0x6002197")]
    [Address(RVA = "0x1A35030", Offset = "0x1A33A30", VA = "0x181A35030", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002197 token=0x6002197 RVA=0x1A35030");
    }

    [Token(Token = "0x6002198")]
    [Address(RVA = "0x1A35120", Offset = "0x1A33B20", VA = "0x181A35120")]
    private void TryRefreshCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002198 token=0x6002198 RVA=0x1A35120");
    }

    [Token(Token = "0x6002199")]
    [Address(RVA = "0x1A35500", Offset = "0x1A33F00", VA = "0x181A35500")]
    private bool GoodPickCover(GroupPoint arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002199 token=0x6002199 RVA=0x1A35500");
    }

    [Token(Token = "0x600219A")]
    [Address(RVA = "0x1A35660", Offset = "0x1A34060", VA = "0x181A35660")]
    protected CoverSearchData ShootDataCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600219A token=0x600219A RVA=0x1A35660");
    }

    [Token(Token = "0x600219B")]
    [Address(RVA = "0x1A35BC0", Offset = "0x1A345C0", VA = "0x181A35BC0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600219B token=0x600219B RVA=0x1A35BC0");
    }

    [Token(Token = "0x600219C")]
    [Address(RVA = "0x1A35C10", Offset = "0x1A34610", VA = "0x181A35C10", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600219C token=0x600219C RVA=0x1A35C10");
    }
}
