// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x2000A44")]
public interface IHysteresisFilter
{
	[Token(Token = "0x60048EB")]
	void Set(bool isOn, bool isLive);

	[Token(Token = "0x60048EC")]
	void Deinit();

	[Token(Token = "0x60048ED")]
	void Init(Action<float> action);
}
