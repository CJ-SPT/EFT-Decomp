// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x2000004")]
public sealed class BindableDictionaryToListAdapter<TK, TV> : IBindableList<TV>, IEnumerable<TV>, IEnumerable
{
    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x0")]
    private readonly BindableDictionary<TK, TV> _dictionary;

    [Token(Token = "0x14000001")]
    public event Action<TV> ItemAdded
    {
        [Token(Token = "0x6000006")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=unavailable"); }
        [Token(Token = "0x6000007")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=unavailable"); }
    }

    [Token(Token = "0x14000002")]
    public event Action<TV> ItemRemoved
    {
        [Token(Token = "0x6000008")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=unavailable"); }
        [Token(Token = "0x6000009")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=unavailable"); }
    }

    [Token(Token = "0x14000003")]
    public event Action<IEnumerable<TV>> ItemsAdded
    {
        [Token(Token = "0x600000A")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=unavailable"); }
        [Token(Token = "0x600000B")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=unavailable"); }
    }

    [Token(Token = "0x14000004")]
    public event Action<IEnumerable<TV>> ItemsRemoved
    {
        [Token(Token = "0x600000C")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=unavailable"); }
        [Token(Token = "0x600000D")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=unavailable"); }
    }

    [Token(Token = "0x14000005")]
    public event Action AllItemsRemoved
    {
        [Token(Token = "0x600000E")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=unavailable"); }
        [Token(Token = "0x600000F")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=unavailable"); }
    }

    [Token(Token = "0x6000003")]
    public BindableDictionaryToListAdapter(BindableDictionary<TK, TV> dictionary)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=unavailable");
    }

    [Token(Token = "0x6000004")]
    public IEnumerator<TV> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=unavailable");
    }

    [Token(Token = "0x6000005")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=unavailable");
    }
}
