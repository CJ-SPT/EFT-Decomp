// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000458")]
public class BossKillaAgroFightLayerClose : BaseLogicLayer
{
    [Token(Token = "0x40016D4")]
    private const float ENEMY_PURSUIT_TIME = 20f;

    [Token(Token = "0x40016D5")]
    private const float SUPPRESSED_STATE_DURATION = 7f;

    [Token(Token = "0x40016D6")]
    [FieldOffset(Offset = "0x90")]
    private CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x40016D7")]
    [FieldOffset(Offset = "0x98")]
    private readonly List<EnemyInfo> _curentInfos;

    [Token(Token = "0x40016D8")]
    [FieldOffset(Offset = "0xA0")]
    private bool _nextFindAnyway;

    [Token(Token = "0x40016D9")]
    [FieldOffset(Offset = "0xA8")]
    private readonly BotsConnections _connections;

    [Token(Token = "0x40016DA")]
    [FieldOffset(Offset = "0xB0")]
    private float _lastSuppressFireTime;

    [Token(Token = "0x40016DB")]
    [FieldOffset(Offset = "0xB4")]
    private int _cachedCloseEnemies;

    [Token(Token = "0x40016DC")]
    [FieldOffset(Offset = "0xB8")]
    private float _prevCloseEnemiesTimeCompute;

    [Token(Token = "0x40016DD")]
    [FieldOffset(Offset = "0xBC")]
    private float _blockZIgZagUntil;

    [Token(Token = "0x40016DE")]
    [FieldOffset(Offset = "0xC0")]
    private bool _cachedAnywayAttack;

    [Token(Token = "0x40016DF")]
    [FieldOffset(Offset = "0xC4")]
    private float _nextPossibleThrow;

    [Token(Token = "0x40016E0")]
    [FieldOffset(Offset = "0xC8")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x17000577")]
    private float MELEE_ATTACK_DIST
    {
        [Token(Token = "0x6002037")]
        [Address(RVA = "0x1012CE0", Offset = "0x10116E0", VA = "0x181012CE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002037 token=0x6002037 RVA=0x1012CE0"); }
    }

    [Token(Token = "0x17000578")]
    private float CLOSE_ATTACK_DIST
    {
        [Token(Token = "0x6002038")]
        [Address(RVA = "0x13AAAD0", Offset = "0x13A94D0", VA = "0x1813AAAD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002038 token=0x6002038 RVA=0x13AAAD0"); }
    }

    [Token(Token = "0x17000579")]
    private BotGlobalsBossSettings BossSettings
    {
        [Token(Token = "0x6002039")]
        [Address(RVA = "0x18961E0", Offset = "0x1894BE0", VA = "0x1818961E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002039 token=0x6002039 RVA=0x18961E0"); }
    }

    [Token(Token = "0x600203A")]
    [Address(RVA = "0x1896210", Offset = "0x1894C10", VA = "0x181896210")]
    public BossKillaAgroFightLayerClose(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600203A token=0x600203A RVA=0x1896210");
    }

    [Token(Token = "0x600203B")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600203B token=0x600203B RVA=0xF29F60");
    }

    [Token(Token = "0x600203C")]
    [Address(RVA = "0x1896300", Offset = "0x1894D00", VA = "0x181896300", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600203C token=0x600203C RVA=0x1896300");
    }

    [Token(Token = "0x600203D")]
    [Address(RVA = "0x1896340", Offset = "0x1894D40", VA = "0x181896340", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600203D token=0x600203D RVA=0x1896340");
    }

    [Token(Token = "0x600203E")]
    [Address(RVA = "0x1896AF0", Offset = "0x18954F0", VA = "0x181896AF0")]
    private bool IsCoverReliable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600203E token=0x600203E RVA=0x1896AF0");
    }

    [Token(Token = "0x600203F")]
    [Address(RVA = "0x1896BA0", Offset = "0x18955A0", VA = "0x181896BA0")]
    protected CoverSearchData ShootData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600203F token=0x600203F RVA=0x1896BA0");
    }

    [Token(Token = "0x6002040")]
    [Address(RVA = "0x1896EE0", Offset = "0x18958E0", VA = "0x181896EE0")]
    protected void RecheckCoverAtMiddle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002040 token=0x6002040 RVA=0x1896EE0");
    }

    [Token(Token = "0x6002041")]
    [Address(RVA = "0x1897330", Offset = "0x1895D30", VA = "0x181897330", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002041 token=0x6002041 RVA=0x1897330");
    }

    [Token(Token = "0x6002042")]
    [Address(RVA = "0x1897760", Offset = "0x1896160", VA = "0x181897760", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002042 token=0x6002042 RVA=0x1897760");
    }

    [Token(Token = "0x6002043")]
    [Address(RVA = "0x18979B0", Offset = "0x18963B0", VA = "0x1818979B0", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002043 token=0x6002043 RVA=0x18979B0");
    }

    [Token(Token = "0x6002044")]
    [Address(RVA = "0x10AA080", Offset = "0x10A8A80", VA = "0x1810AA080", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002044 token=0x6002044 RVA=0x10AA080");
    }

    [Token(Token = "0x6002045")]
    [Address(RVA = "0x1897C30", Offset = "0x1896630", VA = "0x181897C30", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002045 token=0x6002045 RVA=0x1897C30");
    }

    [Token(Token = "0x6002046")]
    [Address(RVA = "0x1897DF0", Offset = "0x18967F0", VA = "0x181897DF0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002046 token=0x6002046 RVA=0x1897DF0");
    }

    [Token(Token = "0x6002047")]
    [Address(RVA = "0x1897F90", Offset = "0x1896990", VA = "0x181897F90", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002047 token=0x6002047 RVA=0x1897F90");
    }

    [Token(Token = "0x6002048")]
    [Address(RVA = "0x1898240", Offset = "0x1896C40", VA = "0x181898240", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002048 token=0x6002048 RVA=0x1898240");
    }

    [Token(Token = "0x6002049")]
    [Address(RVA = "0x18984F0", Offset = "0x1896EF0", VA = "0x1818984F0", Slot = "48")]
    protected override AICoreActionEnd EndSuppressGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002049 token=0x6002049 RVA=0x18984F0");
    }

    [Token(Token = "0x600204A")]
    [Address(RVA = "0xF299C0", Offset = "0xF283C0", VA = "0x180F299C0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600204A token=0x600204A RVA=0xF299C0");
    }

    [Token(Token = "0x600204B")]
    [Address(RVA = "0x1898520", Offset = "0x1896F20", VA = "0x181898520", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600204B token=0x600204B RVA=0x1898520");
    }

    [Token(Token = "0x600204C")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600204C token=0x600204C RVA=0xF21D40");
    }

    [Token(Token = "0x600204D")]
    [Address(RVA = "0x18985D0", Offset = "0x1896FD0", VA = "0x1818985D0")]
    private bool IsEnemiesSuppressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600204D token=0x600204D RVA=0x18985D0");
    }

    [Token(Token = "0x600204E")]
    [Address(RVA = "0x1898790", Offset = "0x1897190", VA = "0x181898790")]
    private bool IsSuppressed(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600204E token=0x600204E RVA=0x1898790");
    }

    [Token(Token = "0x600204F")]
    [Address(RVA = "0x1898820", Offset = "0x1897220", VA = "0x181898820", Slot = "41")]
    protected override AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600204F token=0x600204F RVA=0x1898820");
    }

    [Token(Token = "0x6002050")]
    [Address(RVA = "0x1898950", Offset = "0x1897350", VA = "0x181898950")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> ShootFromPlaceOrGo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002050 token=0x6002050 RVA=0x1898950");
    }

    [Token(Token = "0x6002051")]
    [Address(RVA = "0x1898DF0", Offset = "0x18977F0", VA = "0x181898DF0")]
    private bool WantFinishPursuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002051 token=0x6002051 RVA=0x1898DF0");
    }

    [Token(Token = "0x6002052")]
    [Address(RVA = "0x1898E90", Offset = "0x1897890", VA = "0x181898E90")]
    private bool WantSuppressEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002052 token=0x6002052 RVA=0x1898E90");
    }
}
