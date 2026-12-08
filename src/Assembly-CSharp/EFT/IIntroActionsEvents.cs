// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using AnimationEventSystem;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001BC0")]
public interface IIntroActionsEvents
{
	[Token(Token = "0x140001ED")]
	event Action<IAnimatorEventParameter> OnStartRaisingEvent;

	[Token(Token = "0x140001EE")]
	event Action<IAnimatorEventParameter> OnFinishRaisingEvent;

	[Token(Token = "0x140001EF")]
	event Action<IAnimatorEventParameter> OnPlaySoundEvent;
}
