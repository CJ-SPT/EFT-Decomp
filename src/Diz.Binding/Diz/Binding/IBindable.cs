// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x2000017")]
public interface IBindable<out T>
{
    [Token(Token = "0x17000012")]
    T Value
    {
        [Token(Token = "0x60000AF")]
        get;
    }

    [Token(Token = "0x60000AC")]
    Action Bind(Action<T> handler);

    [Token(Token = "0x60000AD")]
    Action Subscribe(Action<T> handler);

    [Token(Token = "0x60000AE")]
    Action BindWithoutValue(ICheckChanges handler);
}
