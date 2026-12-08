// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Audio;

[Token(Token = "0x20010C1")]
public interface IAudioLogger
{
	[Token(Token = "0x6006EA0")]
	void Log(EAudioLogLevel level, string message);

	[Token(Token = "0x6006EA1")]
	void SetLogLevel(EAudioLogLevel levelMask);

	[Token(Token = "0x6006EA2")]
	EAudioLogLevel GetCurrentLogLevelMask();
}
