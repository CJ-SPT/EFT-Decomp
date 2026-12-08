// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Audio.AmbientSubsystem.GameEvents;

[Token(Token = "0x200129A")]
public interface IAudioEventsFactory
{
	[Token(Token = "0x6007996")]
	IGameEventAudioPlayer CreateHalloweenEventPlayer();

	[Token(Token = "0x6007997")]
	IGameEventAudioPlayer CreateFakeEventPlayer();

	[Token(Token = "0x6007998")]
	IGameEventAudioPlayer CreateChristmasEventPlayer();
}
