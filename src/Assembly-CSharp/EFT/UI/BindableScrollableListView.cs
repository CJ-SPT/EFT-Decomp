// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.Binding;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003C58")]
public class BindableScrollableListView<TItem> : IDisposable
{
    [Token(Token = "0x401381C")]
    [FieldOffset(Offset = "0x0")]
    private readonly IBindableList<TItem> _list;

    [Token(Token = "0x401381D")]
    [FieldOffset(Offset = "0x0")]
    private readonly Action<IEnumerable<TItem>> _showAction;

    [Token(Token = "0x401381E")]
    [FieldOffset(Offset = "0x0")]
    private readonly Action<TItem> _removeAction;

    [Token(Token = "0x401381F")]
    [FieldOffset(Offset = "0x0")]
    private readonly Action _removeAllAction;

    [Token(Token = "0x6016F09")]
    public BindableScrollableListView(
        IBindableList<TItem> list,
        Action<IEnumerable<TItem>> showAction,
        Action<TItem> removeAction,
        Action removeAllAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F09 token=0x6016F09 RVA=unavailable");
    }

    [Token(Token = "0x6016F0A")]
    private void OnItemAdded(TItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F0A token=0x6016F0A RVA=unavailable");
    }

    [Token(Token = "0x6016F0B")]
    private void OnItemRemoved(TItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F0B token=0x6016F0B RVA=unavailable");
    }

    [Token(Token = "0x6016F0C")]
    private void OnItemsAdded(IEnumerable<TItem> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F0C token=0x6016F0C RVA=unavailable");
    }

    [Token(Token = "0x6016F0D")]
    private void OnItemsRemoved()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F0D token=0x6016F0D RVA=unavailable");
    }

    [Token(Token = "0x6016F0E")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F0E token=0x6016F0E RVA=unavailable");
    }
}
