// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x2000030")]
public interface IBindableListWithEvent<out TItem> : IBindableList<TItem>, IEnumerable<TItem>, IEnumerable
{
    [Token(Token = "0x1700001A")]
    BindableEvent ItemsChanged
    {
        [Token(Token = "0x6000131")]
        get;
    }
}
