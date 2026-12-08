// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x2000011")]
public interface IBindableIndexed<TIndex, TValue>
{
    [Token(Token = "0x1700000C")]
    IEnumerable<KeyValuePair<TIndex, TValue>> Items
    {
        [Token(Token = "0x600008A")]
        get;
    }

    [Token(Token = "0x14000018")]
    event Action<TIndex, TValue> ItemAdded;

    [Token(Token = "0x14000019")]
    event Action<TIndex> ItemRemoved;
}
