// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200043D")]
public class PartisanZeroSavageLayer : PartisanFightBaseLayer
{
    [Token(Token = "0x40015D4")]
    [FieldOffset(Offset = "0x98")]
    private BossFinder<BossPartisan> _bossLogic;

    [Token(Token = "0x40015D5")]
    [FieldOffset(Offset = "0xA0")]
    private AIPeriodAction _period;

    [Token(Token = "0x40015D6")]
    [FieldOffset(Offset = "0xA8")]
    private AIMinePoint _closests;

    [Token(Token = "0x40015D7")]
    private const float NO_MELLEE_PERIOD = 150f;

    [Token(Token = "0x40015D8")]
    private const float SHOOT_IF_SEEN_TOO_MUCH = 45f;

    [Token(Token = "0x40015D9")]
    [FieldOffset(Offset = "0xB0")]
    private float DIST_TO_MELEE;

    [Token(Token = "0x40015DA")]
    [FieldOffset(Offset = "0xB4")]
    private float _lastDoGoToEnemy;

    [Token(Token = "0x40015DB")]
    [FieldOffset(Offset = "0xB8")]
    private float _startMelee;

    [Token(Token = "0x40015DC")]
    [FieldOffset(Offset = "0xBC")]
    private float _noMeleeUntil;

    [Token(Token = "0x40015DD")]
    [FieldOffset(Offset = "0xC0")]
    protected BotMeleeAssaultData _assaultData;

    [Token(Token = "0x40015DE")]
    [FieldOffset(Offset = "0xC8")]
    private bool _bossLogicFind;

    [Token(Token = "0x6001E95")]
    [Address(RVA = "0x1587450", Offset = "0x1585E50", VA = "0x181587450")]
    public PartisanZeroSavageLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E95 token=0x6001E95 RVA=0x1587450");
    }

    [Token(Token = "0x6001E96")]
    [Address(RVA = "0x1587650", Offset = "0x1586050", VA = "0x181587650", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E96 token=0x6001E96 RVA=0x1587650");
    }

    [Token(Token = "0x6001E97")]
    [Address(RVA = "0x1587680", Offset = "0x1586080", VA = "0x181587680", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E97 token=0x6001E97 RVA=0x1587680");
    }

    [Token(Token = "0x6001E98")]
    [Address(RVA = "0x1587B20", Offset = "0x1586520", VA = "0x181587B20", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E98 token=0x6001E98 RVA=0x1587B20");
    }

    [Token(Token = "0x6001E99")]
    [Address(RVA = "0x1587D30", Offset = "0x1586730", VA = "0x181587D30")]
    private void RefreshCantShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E99 token=0x6001E99 RVA=0x1587D30");
    }

    [Token(Token = "0x6001E9A")]
    [Address(RVA = "0x1587EC0", Offset = "0x15868C0", VA = "0x181587EC0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E9A token=0x6001E9A RVA=0x1587EC0");
    }

    [Token(Token = "0x6001E9B")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E9B token=0x6001E9B RVA=0xF21D40");
    }

    [Token(Token = "0x6001E9C")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E9C token=0x6001E9C RVA=0xF21D40");
    }

    [Token(Token = "0x6001E9D")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E9D token=0x6001E9D RVA=0xF21D40");
    }

    [Token(Token = "0x6001E9E")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E9E token=0x6001E9E RVA=0xF21D40");
    }

    [Token(Token = "0x6001E9F")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E9F token=0x6001E9F RVA=0xF21D40");
    }

    [Token(Token = "0x6001EA0")]
    [Address(RVA = "0x1588030", Offset = "0x1586A30", VA = "0x181588030", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EA0 token=0x6001EA0 RVA=0x1588030");
    }

    [Token(Token = "0x6001EA1")]
    [Address(RVA = "0x1588220", Offset = "0x1586C20", VA = "0x181588220", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EA1 token=0x6001EA1 RVA=0x1588220");
    }

    [Token(Token = "0x6001EA2")]
    [Address(RVA = "0x1588340", Offset = "0x1586D40", VA = "0x181588340", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001EA2 token=0x6001EA2 RVA=0x1588340");
    }
}
