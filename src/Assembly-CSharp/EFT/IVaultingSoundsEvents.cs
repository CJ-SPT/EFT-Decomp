// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using AnimationEventSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BC5")]
public interface IVaultingSoundsEvents
{
	[Token(Token = "0x14000200")]
	event Action<IAnimatorEventParameter> OnStartEvent;

	[Token(Token = "0x14000201")]
	event Action<IAnimatorEventParameter> OnEndEvent;

	[Token(Token = "0x14000202")]
	event Action<IAnimatorEventParameter> OnGrabEvent;

	[Token(Token = "0x14000203")]
	event Action<IAnimatorEventParameter> OnSlideEvent;
}
