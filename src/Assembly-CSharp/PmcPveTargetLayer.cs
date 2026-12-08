// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200044A")]
internal class PmcPveTargetLayer : BaseLogicLayer
{
    [Token(Token = "0x400162A")]
    private const float DANGER_DISTANCE_SQR = 40000f;

    [Token(Token = "0x400162B")]
    [FieldOffset(Offset = "0x90")]
    private readonly bool _withSearch;

    [Token(Token = "0x400162C")]
    [FieldOffset(Offset = "0x94")]
    private float _forgetTargetTime;

    [Token(Token = "0x6001F67")]
    [Address(RVA = "0x1727190", Offset = "0x1725B90", VA = "0x181727190")]
    public PmcPveTargetLayer(BotOwner bot, int priority, bool withSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F67 token=0x6001F67 RVA=0x1727190");
    }

    [Token(Token = "0x6001F68")]
    [Address(RVA = "0x1727270", Offset = "0x1725C70", VA = "0x181727270")]
    private void ResetWaitTimer(PlaceForCheck p1, PlaceForCheck p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F68 token=0x6001F68 RVA=0x1727270");
    }

    [Token(Token = "0x6001F69")]
    [Address(RVA = "0x1727280", Offset = "0x1725C80", VA = "0x181727280", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F69 token=0x6001F69 RVA=0x1727280");
    }

    [Token(Token = "0x6001F6A")]
    [Address(RVA = "0x17272C0", Offset = "0x1725CC0", VA = "0x1817272C0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F6A token=0x6001F6A RVA=0x17272C0");
    }

    [Token(Token = "0x6001F6B")]
    [Address(RVA = "0x1727560", Offset = "0x1725F60", VA = "0x181727560", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F6B token=0x6001F6B RVA=0x1727560");
    }

    [Token(Token = "0x6001F6C")]
    [Address(RVA = "0x17277C0", Offset = "0x17261C0", VA = "0x1817277C0", Slot = "43")]
    protected override AICoreActionEnd EndHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F6C token=0x6001F6C RVA=0x17277C0");
    }

    [Token(Token = "0x6001F6D")]
    [Address(RVA = "0x17278D0", Offset = "0x17262D0", VA = "0x1817278D0", Slot = "41")]
    protected override AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F6D token=0x6001F6D RVA=0x17278D0");
    }

    [Token(Token = "0x6001F6E")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "53")]
    protected override AICoreActionEnd EndAxeTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F6E token=0x6001F6E RVA=0xF21D40");
    }

    [Token(Token = "0x6001F6F")]
    [Address(RVA = "0x17279A0", Offset = "0x17263A0", VA = "0x1817279A0", Slot = "83")]
    protected override AICoreActionEnd EndShootToSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F6F token=0x6001F6F RVA=0x17279A0");
    }

    [Token(Token = "0x6001F70")]
    [Address(RVA = "0x1727A90", Offset = "0x1726490", VA = "0x181727A90", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F70 token=0x6001F70 RVA=0x1727A90");
    }

    [Token(Token = "0x6001F71")]
    [Address(RVA = "0x1727B80", Offset = "0x1726580", VA = "0x181727B80", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F71 token=0x6001F71 RVA=0x1727B80");
    }

    [Token(Token = "0x6001F72")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "19")]
    protected override AICoreActionEnd EndGoToLootPointNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F72 token=0x6001F72 RVA=0xF21D40");
    }

    [Token(Token = "0x6001F73")]
    [Address(RVA = "0xF28410", Offset = "0xF26E10", VA = "0x180F28410")]
    private bool ShallSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F73 token=0x6001F73 RVA=0xF28410");
    }
}
