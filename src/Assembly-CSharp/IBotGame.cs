// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using EFT;
using EFT.Weather;
using Il2CppDummyDll;
using JsonType;

[Token(Token = "0x20007FE")]
public interface IBotGame
{
    [Token(Token = "0x1700094E")]
    GameStatus Status
    {
        [Token(Token = "0x60038B3")]
        get;
    }

    [Token(Token = "0x1700094F")]
    GameDateTime GameDateTime
    {
        [Token(Token = "0x60038B4")]
        get;
    }

    [Token(Token = "0x17000950")]
    BotsController BotsController
    {
        [Token(Token = "0x60038B5")]
        get;
    }

    [Token(Token = "0x17000951")]
    IWeatherCurve WeatherCurve
    {
        [Token(Token = "0x60038B6")]
        get;
    }

    [Token(Token = "0x17000952")]
    BossSpawnScenario BossSpawnScenario
    {
        [Token(Token = "0x60038B7")]
        get;
    }

    [Token(Token = "0x17000953")]
    LocationSettings.Location Location
    {
        [Token(Token = "0x60038BB")]
        get;
    }

    [Token(Token = "0x14000081")]
    event Action UpdateByUnity;

    [Token(Token = "0x60038BA")]
    Task BotDespawn(BotOwner bot);
}
