// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200024C")]
public interface IBotsGroup
{
    [Token(Token = "0x1700037D")]
    WildSpawnType InitialBotType
    {
        [Token(Token = "0x6000D17")]
        get;
    }

    [Token(Token = "0x1700037E")]
    BotDifficulty InitialBotDifficulty
    {
        [Token(Token = "0x6000D18")]
        get;
    }

    [Token(Token = "0x1700037F")]
    IBotGame BotGame
    {
        [Token(Token = "0x6000D19")]
        get;
    }

    [Token(Token = "0x17000380")]
    int MembersCount
    {
        [Token(Token = "0x6000D1A")]
        get;
    }

    [Token(Token = "0x17000381")]
    IBotZone BotZone
    {
        [Token(Token = "0x6000D1C")]
        get;
    }

    [Token(Token = "0x6000D1B")]
    IBotOwner Member(int i);
}
