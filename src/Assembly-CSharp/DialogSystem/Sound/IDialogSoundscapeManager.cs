// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace DialogSystem.Sound;

[Token(Token = "0x200103D")]
public interface IDialogSoundscapeManager
{
	[Token(Token = "0x6006C65")]
	void Initialize();

	[Token(Token = "0x6006C66")]
	void Release([Optional][DefaultParameterValue(false)] bool allowFadeOut, [Optional] Action onCompleted);
}
