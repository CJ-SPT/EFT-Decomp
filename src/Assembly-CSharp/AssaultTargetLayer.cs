// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003BB")]
public class AssaultTargetLayer : BaseLogicLayer
{
    [Token(Token = "0x400138C")]
    private const float LOOK_TO_HEAL_PERIOD = 3f;

    [Token(Token = "0x6001960")]
    [Address(RVA = "0xF306D0", Offset = "0xF2F0D0", VA = "0x180F306D0")]
    public AssaultTargetLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001960 token=0x6001960 RVA=0xF306D0");
    }

    [Token(Token = "0x6001961")]
    [Address(RVA = "0xF30810", Offset = "0xF2F210", VA = "0x180F30810")]
    private void OnZeroGoalSetted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001961 token=0x6001961 RVA=0xF30810");
    }

    [Token(Token = "0x6001962")]
    [Address(RVA = "0xF308C0", Offset = "0xF2F2C0", VA = "0x180F308C0")]
    private void OnGoalTargetChange(PlaceForCheck prev, PlaceForCheck next)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001962 token=0x6001962 RVA=0xF308C0");
    }

    [Token(Token = "0x6001963")]
    [Address(RVA = "0xF30980", Offset = "0xF2F380", VA = "0x180F30980", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001963 token=0x6001963 RVA=0xF30980");
    }

    [Token(Token = "0x6001964")]
    [Address(RVA = "0xF309C0", Offset = "0xF2F3C0", VA = "0x180F309C0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001964 token=0x6001964 RVA=0xF309C0");
    }

    [Token(Token = "0x6001965")]
    [Address(RVA = "0xF30D80", Offset = "0xF2F780", VA = "0x180F30D80")]
    private bool PlaceCreatRecently()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001965 token=0x6001965 RVA=0xF30D80");
    }

    [Token(Token = "0x6001966")]
    [Address(RVA = "0xF20700", Offset = "0xF1F100", VA = "0x180F20700", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001966 token=0x6001966 RVA=0xF20700");
    }

    [Token(Token = "0x6001967")]
    [Address(RVA = "0xF30E50", Offset = "0xF2F850", VA = "0x180F30E50", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001967 token=0x6001967 RVA=0xF30E50");
    }

    [Token(Token = "0x6001968")]
    [Address(RVA = "0xF30EE0", Offset = "0xF2F8E0", VA = "0x180F30EE0", Slot = "43")]
    protected override AICoreActionEnd EndHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001968 token=0x6001968 RVA=0xF30EE0");
    }

    [Token(Token = "0x6001969")]
    [Address(RVA = "0xF310D0", Offset = "0xF2FAD0", VA = "0x180F310D0", Slot = "41")]
    protected override AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001969 token=0x6001969 RVA=0xF310D0");
    }

    [Token(Token = "0x600196A")]
    [Address(RVA = "0xF31250", Offset = "0xF2FC50", VA = "0x180F31250", Slot = "83")]
    protected override AICoreActionEnd EndShootToSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600196A token=0x600196A RVA=0xF31250");
    }

    [Token(Token = "0x600196B")]
    [Address(RVA = "0xF31340", Offset = "0xF2FD40", VA = "0x180F31340", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600196B token=0x600196B RVA=0xF31340");
    }

    [Token(Token = "0x600196C")]
    [Address(RVA = "0xF313D0", Offset = "0xF2FDD0", VA = "0x180F313D0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600196C token=0x600196C RVA=0xF313D0");
    }

    [Token(Token = "0x600196D")]
    [Address(RVA = "0xF317A0", Offset = "0xF301A0", VA = "0x180F317A0")]
    private bool ShallSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600196D token=0x600196D RVA=0xF317A0");
    }

    [Token(Token = "0x600196E")]
    [Address(RVA = "0xF318D0", Offset = "0xF302D0", VA = "0x180F318D0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600196E token=0x600196E RVA=0xF318D0");
    }
}
