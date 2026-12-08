// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000653")]
public interface IHostilityRuleBot
{
    [Token(Token = "0x17000827")]
    string Name
    {
        [Token(Token = "0x6003043")]
        get;
    }

    [Token(Token = "0x6003044")]
    BotHostilityStatus EvaluateHostility(BotGroupInnerHostilityData botGroupInnerHostilityData, BotHostilityData botHostilityData);
}
