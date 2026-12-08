// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x2000006")]
public interface IBindableEvent
{
	[Token(Token = "0x600002E")]
	Action Subscribe(Action handler);

	[Token(Token = "0x600002F")]
	Action Bind(Action handler);
}
[Token(Token = "0x2000007")]
public interface IBindableEvent<T>
{
	[Token(Token = "0x6000030")]
	Action Subscribe(Action<T> handler);

	[Token(Token = "0x6000031")]
	Action Bind(Action<T> handler, T defaultValue);
}
