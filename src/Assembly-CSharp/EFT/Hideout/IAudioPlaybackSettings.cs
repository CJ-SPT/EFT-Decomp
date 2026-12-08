// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20024A9")]
public interface IAudioPlaybackSettings
{
	[Token(Token = "0x600E6F8")]
	void Play(AudioArray audioArray, ELightStatus status, bool firstStart);

	[Token(Token = "0x600E6F9")]
	void Pause(AudioArray audioArray);
}
