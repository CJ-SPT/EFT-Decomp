// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x2000032")]
public interface IUpdatable<in T> where T : IUpdatable<T>
{
	[Token(Token = "0x600013C")]
	bool Compare(T other);

	[Token(Token = "0x600013D")]
	void UpdateFromAnotherItem(T other);
}
