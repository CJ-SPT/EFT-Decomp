// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000413")]
internal class InfectedWaitLayer : BaseLogicLayer
{
    [Token(Token = "0x4001511")]
    [FieldOffset(Offset = "0x90")]
    private bool _lastGo;

    [Token(Token = "0x4001512")]
    [FieldOffset(Offset = "0x94")]
    private float _talk;

    [Token(Token = "0x4001513")]
    [FieldOffset(Offset = "0x98")]
    private float DIST_TO_ENEMY;

    [Token(Token = "0x6001CE6")]
    [Address(RVA = "0x13ED580", Offset = "0x13EBF80", VA = "0x1813ED580")]
    public InfectedWaitLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CE6 token=0x6001CE6 RVA=0x13ED580");
    }

    [Token(Token = "0x6001CE7")]
    [Address(RVA = "0x13ED5A0", Offset = "0x13EBFA0", VA = "0x1813ED5A0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CE7 token=0x6001CE7 RVA=0x13ED5A0");
    }

    [Token(Token = "0x6001CE8")]
    [Address(RVA = "0x13ED5E0", Offset = "0x13EBFE0", VA = "0x1813ED5E0", Slot = "13")]
    protected override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CE8 token=0x6001CE8 RVA=0x13ED5E0");
    }

    [Token(Token = "0x6001CE9")]
    [Address(RVA = "0x13ED740", Offset = "0x13EC140", VA = "0x1813ED740", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CE9 token=0x6001CE9 RVA=0x13ED740");
    }

    [Token(Token = "0x6001CEA")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001CEA nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6001CEB")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "41")]
    protected override AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CEB token=0x6001CEB RVA=0xF21D40");
    }

    [Token(Token = "0x6001CEC")]
    [Address(RVA = "0x13EDAD0", Offset = "0x13EC4D0", VA = "0x1813EDAD0", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CEC token=0x6001CEC RVA=0x13EDAD0");
    }

    [Token(Token = "0x6001CED")]
    [Address(RVA = "0x13EDBC0", Offset = "0x13EC5C0", VA = "0x1813EDBC0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CED token=0x6001CED RVA=0x13EDBC0");
    }

    [Token(Token = "0x6001CEE")]
    [Address(RVA = "0x13EDE50", Offset = "0x13EC850", VA = "0x1813EDE50", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CEE token=0x6001CEE RVA=0x13EDE50");
    }
}
