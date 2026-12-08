// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000B0A")]
public interface IFirePlaybackStrategy
{
	[Token(Token = "0x6004E1C")]
	bool CanPlay(in ShooterPlaybackContext playbackContext, int shotsCount);

	[Token(Token = "0x6004E1D")]
	void PlaySequence(in ShooterPlaybackContext playbackContext, int shotsCount);
}
