// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.HandBook;

[Token(Token = "0x20031E0")]
public interface IHandbookNode<TNode>
    where TNode : IHandbookNode<TNode>, IEnumerable<TNode>
{
    [Token(Token = "0x170030A4")]
    string Id
    {
        [Token(Token = "0x6012E70")]
        get;
    }

    [Token(Token = "0x170030A5")]
    TNode Parent
    {
        [Token(Token = "0x6012E71")]
        get;
    }

    [Token(Token = "0x170030A6")]
    Dictionary<string, TNode>.ValueCollection Children
    {
        [Token(Token = "0x6012E73")]
        get;
    }

    [Token(Token = "0x6012E72")]
    bool TryGetChildById(string id, out TNode child);
}
