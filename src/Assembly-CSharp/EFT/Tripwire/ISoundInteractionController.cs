// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Tripwire;

[Token(Token = "0x2002469")]
public interface ISoundInteractionController : IDisposable
{
	[Token(Token = "0x600E5E3")]
	void PlayInteractionSound(bool hasSpecialItem = false);

	[Token(Token = "0x600E5E4")]
	void StopInteractionSound(bool interactionSuccess, bool hasSpecialItem = false);
}
