// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.HandBook;

[Token(Token = "0x20031DC")]
public abstract class BaseHandbook<TNode> : IBaseHandbook
    where TNode : IHandbookNode<TNode>, IEnumerable<TNode>
{
    [Token(Token = "0x170030A0")]
    protected abstract TNode RootNode
    {
        [Token(Token = "0x6012E65")]
        get;
    }

    [Token(Token = "0x170030A1")]
    protected abstract Dictionary<string, TNode> AllNodes
    {
        [Token(Token = "0x6012E68")]
        get;
    }

    [Token(Token = "0x6012E66")]
    public bool IsChildOf(string testId, string parentId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E66 token=0x6012E66 RVA=unavailable");
    }

    [Token(Token = "0x6012E67")]
    public abstract bool IsCategory(string testId);

    [Token(Token = "0x6012E69")]
    protected BaseHandbook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E69 token=0x6012E69 RVA=unavailable");
    }
}
