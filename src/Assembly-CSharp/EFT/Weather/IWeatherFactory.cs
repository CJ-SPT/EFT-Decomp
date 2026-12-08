// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Weather;

[Token(Token = "0x2002737")]
public interface IWeatherFactory<out TWeather>
{
	[Token(Token = "0x600F4DB")]
	TWeather Create(WeatherNode node);
}
