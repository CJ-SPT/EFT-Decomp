// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001859")]
public interface ISerializer<T>
{
	[Token(Token = "0x6009B56")]
	T Deserialize();

	[Token(Token = "0x6009B57")]
	object Serialize(T t);
}
