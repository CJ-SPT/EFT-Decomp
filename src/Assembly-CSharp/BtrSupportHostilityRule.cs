// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Vehicle;
using Il2CppDummyDll;

[Token(Token = "0x2000638")]
public class BtrSupportHostilityRule : IHostilityRulePlayer, IHostilityRuleBot
{
    [Token(Token = "0x4002332")]
    [FieldOffset(Offset = "0x10")]
    private BotBTRService _btrService;

    [Token(Token = "0x4002333")]
    [FieldOffset(Offset = "0x18")]
    private BtrController _btrController;

    [Token(Token = "0x1700080C")]
    public string Name
    {
        [Token(Token = "0x6002FDF")]
        [Address(RVA = "0x1BAA9A0", Offset = "0x1BA93A0", VA = "0x181BAA9A0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FDF token=0x6002FDF RVA=0x1BAA9A0"); }
    }

    [Token(Token = "0x6002FE0")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public BtrSupportHostilityRule(BotBTRService service, BtrController btrController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FE0 token=0x6002FE0 RVA=0x6FF8D0");
    }

    [Token(Token = "0x6002FE1")]
    [Address(RVA = "0x1BAA9E0", Offset = "0x1BA93E0", VA = "0x181BAA9E0", Slot = "7")]
    public BotHostilityStatus EvaluateHostility(BotGroupInnerHostilityData botGroupHostilityData, BotHostilityData botHostilityData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FE1 token=0x6002FE1 RVA=0x1BAA9E0");
    }

    [Token(Token = "0x6002FE2")]
    [Address(RVA = "0x1BAAA50", Offset = "0x1BA9450", VA = "0x181BAAA50", Slot = "5")]
    public BotHostilityStatus EvaluateHostility(BotGroupInnerHostilityData botGroupHostilityData, PlayerHostilityData playerHostilityData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002FE2 token=0x6002FE2 RVA=0x1BAAA50");
    }
}
