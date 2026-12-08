// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x2000008")]
public interface IAnimatorNotificator
{
	[Token(Token = "0x14000001")]
	event Action<int, bool> OnBoolValueChanged;

	[Token(Token = "0x14000002")]
	event Action<int, int> OnIntegerValueChanged;

	[Token(Token = "0x14000003")]
	event Action<int, float> OnFloatValueChanged;

	[Token(Token = "0x14000004")]
	event Action<int, bool> OnTriggerChanged;
}
