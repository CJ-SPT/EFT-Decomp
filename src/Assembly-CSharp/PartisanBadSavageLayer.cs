// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000430")]
public class PartisanBadSavageLayer : BaseLogicLayer
{
    [Token(Token = "0x4001588")]
    [FieldOffset(Offset = "0x90")]
    private BossFinder<BossPartisan> _bossLogic;

    [Token(Token = "0x4001589")]
    [FieldOffset(Offset = "0x98")]
    private AIPeriodAction _period;

    [Token(Token = "0x400158A")]
    [FieldOffset(Offset = "0xA0")]
    private AIMinePoint _closests;

    [Token(Token = "0x6001E1B")]
    [Address(RVA = "0x1579990", Offset = "0x1578390", VA = "0x181579990")]
    public PartisanBadSavageLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E1B token=0x6001E1B RVA=0x1579990");
    }

    [Token(Token = "0x6001E1C")]
    [Address(RVA = "0x1579BD0", Offset = "0x15785D0", VA = "0x181579BD0")]
    private void FindMineClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E1C token=0x6001E1C RVA=0x1579BD0");
    }

    [Token(Token = "0x6001E1D")]
    [Address(RVA = "0x1579E00", Offset = "0x1578800", VA = "0x181579E00", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E1D token=0x6001E1D RVA=0x1579E00");
    }

    [Token(Token = "0x6001E1E")]
    [Address(RVA = "0x157A1E0", Offset = "0x1578BE0", VA = "0x18157A1E0", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E1E token=0x6001E1E RVA=0x157A1E0");
    }

    [Token(Token = "0x6001E1F")]
    [Address(RVA = "0x157A2D0", Offset = "0x1578CD0", VA = "0x18157A2D0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E1F token=0x6001E1F RVA=0x157A2D0");
    }

    [Token(Token = "0x6001E20")]
    [Address(RVA = "0x157A3C0", Offset = "0x1578DC0", VA = "0x18157A3C0")]
    private bool HaveMineClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E20 token=0x6001E20 RVA=0x157A3C0");
    }

    [Token(Token = "0x6001E21")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E21 token=0x6001E21 RVA=0xF21D40");
    }

    [Token(Token = "0x6001E22")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E22 token=0x6001E22 RVA=0xF21D40");
    }

    [Token(Token = "0x6001E23")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E23 token=0x6001E23 RVA=0xF21D40");
    }

    [Token(Token = "0x6001E24")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E24 token=0x6001E24 RVA=0xF21D40");
    }

    [Token(Token = "0x6001E25")]
    [Address(RVA = "0x157A500", Offset = "0x1578F00", VA = "0x18157A500", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E25 token=0x6001E25 RVA=0x157A500");
    }

    [Token(Token = "0x6001E26")]
    [Address(RVA = "0x157A620", Offset = "0x1579020", VA = "0x18157A620", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001E26 token=0x6001E26 RVA=0x157A620");
    }
}
