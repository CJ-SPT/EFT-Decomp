// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001AFC")]
public interface IDetailTraumaMeshPresenter
{
	[Token(Token = "0x600B14E")]
	void Apply(EDetailTraumaSlot slot, byte stage, bool playParticles, Vector3 hitPoint);

	[Token(Token = "0x600B14F")]
	void ResetVisuals();

	[Token(Token = "0x600B150")]
	bool CanSwap(EDetailTraumaSlot slot, out string reason);
}
