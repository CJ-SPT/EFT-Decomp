// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x2000033")]
public interface IUpdatableList<T> where T : IUpdatable<T>
{
	[Token(Token = "0x600013E")]
	void UpdateItems(ICollection<T> newItems);
}
