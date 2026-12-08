// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000654")]
public interface IHostilityRulePlayer
{
    [Token(Token = "0x17000828")]
    string Name
    {
        [Token(Token = "0x6003045")]
        get;
    }

    [Token(Token = "0x6003046")]
    BotHostilityStatus EvaluateHostility(BotGroupInnerHostilityData botGroupInnerHostilityData, PlayerHostilityData playerHostilityData);
}
