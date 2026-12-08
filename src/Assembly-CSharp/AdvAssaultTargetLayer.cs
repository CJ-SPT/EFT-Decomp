// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003A9")]
internal class AdvAssaultTargetLayer : BaseLogicLayer
{
    [Token(Token = "0x4001372")]
    [FieldOffset(Offset = "0x90")]
    private readonly bool _withSearch;

    [Token(Token = "0x4001373")]
    [FieldOffset(Offset = "0x91")]
    private readonly bool _useLimitedHeardHold;

    [Token(Token = "0x4001374")]
    [FieldOffset(Offset = "0x92")]
    private bool _holdTimerStarted;

    [Token(Token = "0x4001375")]
    [FieldOffset(Offset = "0x94")]
    private float _reactedUntilTime;

    [Token(Token = "0x60018E6")]
    [Address(RVA = "0xF27620", Offset = "0xF26020", VA = "0x180F27620")]
    public AdvAssaultTargetLayer(BotOwner bot, int priority, bool withSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E6 token=0x60018E6 RVA=0xF27620");
    }

    [Token(Token = "0x60018E7")]
    [Address(RVA = "0xF27690", Offset = "0xF26090", VA = "0x180F27690", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E7 token=0x60018E7 RVA=0xF27690");
    }

    [Token(Token = "0x60018E8")]
    [Address(RVA = "0xF276D0", Offset = "0xF260D0", VA = "0x180F276D0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E8 token=0x60018E8 RVA=0xF276D0");
    }

    [Token(Token = "0x60018E9")]
    [Address(RVA = "0xF27950", Offset = "0xF26350", VA = "0x180F27950", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018E9 token=0x60018E9 RVA=0xF27950");
    }

    [Token(Token = "0x60018EA")]
    [Address(RVA = "0xF20700", Offset = "0xF1F100", VA = "0x180F20700", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018EA token=0x60018EA RVA=0xF20700");
    }

    [Token(Token = "0x60018EB")]
    [Address(RVA = "0xF279C0", Offset = "0xF263C0", VA = "0x180F279C0", Slot = "43")]
    protected override AICoreActionEnd EndHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018EB token=0x60018EB RVA=0xF279C0");
    }

    [Token(Token = "0x60018EC")]
    [Address(RVA = "0xF27AD0", Offset = "0xF264D0", VA = "0x180F27AD0", Slot = "41")]
    protected override AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018EC token=0x60018EC RVA=0xF27AD0");
    }

    [Token(Token = "0x60018ED")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "53")]
    protected override AICoreActionEnd EndAxeTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018ED token=0x60018ED RVA=0xF21D40");
    }

    [Token(Token = "0x60018EE")]
    [Address(RVA = "0xF27BA0", Offset = "0xF265A0", VA = "0x180F27BA0", Slot = "83")]
    protected override AICoreActionEnd EndShootToSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018EE token=0x60018EE RVA=0xF27BA0");
    }

    [Token(Token = "0x60018EF")]
    [Address(RVA = "0xF27C90", Offset = "0xF26690", VA = "0x180F27C90", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018EF token=0x60018EF RVA=0xF27C90");
    }

    [Token(Token = "0x60018F0")]
    [Address(RVA = "0xF27D80", Offset = "0xF26780", VA = "0x180F27D80", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018F0 token=0x60018F0 RVA=0xF27D80");
    }

    [Token(Token = "0x60018F1")]
    [Address(RVA = "0xF28080", Offset = "0xF26A80", VA = "0x180F28080")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetLimitedHeardHoldDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018F1 token=0x60018F1 RVA=0xF28080");
    }

    [Token(Token = "0x60018F2")]
    [Address(RVA = "0xF28230", Offset = "0xF26C30", VA = "0x180F28230")]
    private void CloseHeardIncident()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018F2 token=0x60018F2 RVA=0xF28230");
    }

    [Token(Token = "0x60018F3")]
    [Address(RVA = "0xF282C0", Offset = "0xF26CC0", VA = "0x180F282C0")]
    private bool HasNewerHeardStimulus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018F3 token=0x60018F3 RVA=0xF282C0");
    }

    [Token(Token = "0x60018F4")]
    [Address(RVA = "0xF28410", Offset = "0xF26E10", VA = "0x180F28410")]
    private bool ShallSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060018F4 token=0x60018F4 RVA=0xF28410");
    }
}
