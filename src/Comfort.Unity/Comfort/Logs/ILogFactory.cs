// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Logs;

[Token(Token = "0x200004F")]
public interface ILogFactory
{
	[Token(Token = "0x6000190")]
	ILog CreateLog(Type type);

	[Token(Token = "0x6000191")]
	ILog CreateLog(string name);
}
