// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200046C")]
public abstract class BaseWedgeLayer : BaseLogicLayer
{
    [Token(Token = "0x200046D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x4001789")]
        [FieldOffset(Offset = "0x10")]
        public AIPlaceInfo place;

        [Token(Token = "0x600214D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600214D token=0x600214D RVA=0x6C2000");
        }

        [Token(Token = "0x600214E")]
        [Address(RVA = "0x1A2E890", Offset = "0x1A2D290", VA = "0x181A2E890")]
        internal bool _003CTryChangeSectorOrHold_003Eb__0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600214E token=0x600214E RVA=0x1A2E890");
        }
    }

    [Token(Token = "0x4001782")]
    protected const float ENEMY_FORGOT = 15f;

    [Token(Token = "0x4001783")]
    [FieldOffset(Offset = "0x90")]
    protected CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x4001784")]
    [FieldOffset(Offset = "0x98")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x4001785")]
    [FieldOffset(Offset = "0xA0")]
    protected BossFinder<BossWedge> _boss;

    [Token(Token = "0x4001786")]
    [FieldOffset(Offset = "0xA8")]
    private float _nextCanGoRound;

    [Token(Token = "0x4001787")]
    [FieldOffset(Offset = "0xAC")]
    private float _startShootAsLook;

    [Token(Token = "0x4001788")]
    private const float NEXT_COVER_DELTA = 7f;

    [Token(Token = "0x6002142")]
    [Address(RVA = "0x1A2D610", Offset = "0x1A2C010", VA = "0x181A2D610")]
    protected BaseWedgeLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002142 token=0x6002142 RVA=0x1A2D610");
    }

    [Token(Token = "0x6002143")]
    [Address(RVA = "0x1A2D780", Offset = "0x1A2C180", VA = "0x181A2D780")]
    protected bool GoodPoint(GroupPoint arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002143 token=0x6002143 RVA=0x1A2D780");
    }

    [Token(Token = "0x6002144")]
    [Address(RVA = "0x1A2D820", Offset = "0x1A2C220", VA = "0x181A2D820")]
    protected bool CanGoRound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002144 token=0x6002144 RVA=0x1A2D820");
    }

    [Token(Token = "0x6002145")]
    [Address(RVA = "0x1A2D8B0", Offset = "0x1A2C2B0", VA = "0x181A2D8B0")]
    protected void DelayNextGoRound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002145 token=0x6002145 RVA=0x1A2D8B0");
    }

    [Token(Token = "0x6002146")]
    [Address(RVA = "0x1A2D910", Offset = "0x1A2C310", VA = "0x181A2D910")]
    protected AICoreActionResult<BotLogicDecision, CoreActionResultParams> LookOrHold(string keyWork, float nextHold, float nextLook)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002146 token=0x6002146 RVA=0x1A2D910");
    }

    [Token(Token = "0x6002147")]
    [Address(RVA = "0x1A2DB00", Offset = "0x1A2C500", VA = "0x181A2DB00")]
    protected AICoreActionResult<BotLogicDecision, CoreActionResultParams> AttackMovingFlankToPointWithGroupCooldown(string flankReason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002147 token=0x6002147 RVA=0x1A2DB00");
    }

    [Token(Token = "0x6002148")]
    [Address(RVA = "0x1A2DE90", Offset = "0x1A2C890", VA = "0x181A2DE90")]
    protected bool TryChangeSectorOrHold(out AICoreActionResult<BotLogicDecision, CoreActionResultParams> result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002148 token=0x6002148 RVA=0x1A2DE90");
    }

    [Token(Token = "0x6002149")]
    [Address(RVA = "0x1A2E4C0", Offset = "0x1A2CEC0", VA = "0x181A2E4C0", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002149 token=0x6002149 RVA=0x1A2E4C0");
    }

    [Token(Token = "0x600214A")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600214A token=0x600214A RVA=0xF21D40");
    }

    [Token(Token = "0x600214B")]
    [Address(RVA = "0x1A2E560", Offset = "0x1A2CF60", VA = "0x181A2E560", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600214B token=0x600214B RVA=0x1A2E560");
    }

    [Token(Token = "0x600214C")]
    [Address(RVA = "0x1A2E650", Offset = "0x1A2D050", VA = "0x181A2E650")]
    protected void RecheckCoverAtMiddle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600214C token=0x600214C RVA=0x1A2E650");
    }
}
