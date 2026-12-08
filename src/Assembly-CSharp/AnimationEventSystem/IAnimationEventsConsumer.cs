// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace AnimationEventSystem;

[Token(Token = "0x2001484")]
public interface IAnimationEventsConsumer
{
	[Token(Token = "0x600841D")]
	void ReceiveEvent(AnimationEvent @event, IAnimator animator, in AnimatorStateInfoWrapper stateInfo, float normalizedTime);
}
