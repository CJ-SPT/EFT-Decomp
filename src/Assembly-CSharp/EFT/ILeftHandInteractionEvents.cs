// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using AnimationEventSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BC2")]
public interface ILeftHandInteractionEvents
{
	[Token(Token = "0x140001F4")]
	event Action<IAnimatorEventParameter> OnTakeEvent;

	[Token(Token = "0x140001F5")]
	event Action<IAnimatorEventParameter> OnRemoveEvent;

	[Token(Token = "0x140001F6")]
	event Action<IAnimatorEventParameter> OnActionStartedEvent;

	[Token(Token = "0x140001F7")]
	event Action<IAnimatorEventParameter> OnActionEndedEvent;
}
