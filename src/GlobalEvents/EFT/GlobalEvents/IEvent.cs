// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x200000C")]
public interface IEvent
{
	[Token(Token = "0x6000037")]
	void Reset();

	[Token(Token = "0x6000038")]
	void ParseParams(Dictionary<string, object> data);
}
