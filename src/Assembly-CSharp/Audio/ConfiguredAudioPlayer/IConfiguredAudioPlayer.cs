// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Audio.ConfiguredAudioPlayer;

[Token(Token = "0x2001207")]
public interface IConfiguredAudioPlayer
{
	[Token(Token = "0x600763D")]
	void Play(AudioClipConfig config, bool force = false);

	[Token(Token = "0x600763E")]
	void Stop([Optional][DefaultParameterValue(false)] bool allowFadeout, [Optional] Action onStopped);

	[Token(Token = "0x600763F")]
	void Release([Optional][DefaultParameterValue(false)] bool allowFadeout, [Optional] Action onReleased);
}
