// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x2000031")]
public interface IBindableList<out TItem> : IEnumerable<TItem>, IEnumerable
{
    [Token(Token = "0x14000026")]
    event Action<TItem> ItemAdded;

    [Token(Token = "0x14000027")]
    event Action<TItem> ItemRemoved;

    [Token(Token = "0x14000028")]
    event Action<IEnumerable<TItem>> ItemsAdded;

    [Token(Token = "0x14000029")]
    event Action<IEnumerable<TItem>> ItemsRemoved;

    [Token(Token = "0x1400002A")]
    event Action AllItemsRemoved;
}
