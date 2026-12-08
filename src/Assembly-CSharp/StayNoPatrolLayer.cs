// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000414")]
public class StayNoPatrolLayer : BaseLogicLayer
{
    [Token(Token = "0x6001CEF")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public StayNoPatrolLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CEF token=0x6001CEF RVA=0xF206C0");
    }

    [Token(Token = "0x6001CF0")]
    [Address(RVA = "0x13EDE80", Offset = "0x13EC880", VA = "0x1813EDE80", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CF0 token=0x6001CF0 RVA=0x13EDE80");
    }

    [Token(Token = "0x6001CF1")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CF1 token=0x6001CF1 RVA=0xF21D40");
    }

    [Token(Token = "0x6001CF2")]
    [Address(RVA = "0x1254FC0", Offset = "0x12539C0", VA = "0x181254FC0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CF2 token=0x6001CF2 RVA=0x1254FC0");
    }

    [Token(Token = "0x6001CF3")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        // Reimplemented token=0x06001CF3 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6001CF4")]
    [Address(RVA = "0x13EDF00", Offset = "0x13EC900", VA = "0x1813EDF00", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001CF4 token=0x6001CF4 RVA=0x13EDF00");
    }
}
