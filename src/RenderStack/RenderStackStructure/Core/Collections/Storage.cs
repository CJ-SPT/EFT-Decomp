// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003F0")]
public sealed class Storage<T>
    where T : class
{
    [Token(Token = "0x20003F1")]
    public readonly struct ReadOnly
    {
        [Token(Token = "0x40019A4")]
        [FieldOffset(Offset = "0x0")]
        private readonly Storage<T> _storage;

        [Token(Token = "0x17000969")]
        public IReadOnlyDictionary<T, int> Indices
        {
            [Token(Token = "0x6001AA2")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA2 token=0x6001AA2 RVA=unavailable"); }
        }

        [Token(Token = "0x1700096A")]
        public IReadOnlyList<T> Data
        {
            [Token(Token = "0x6001AA3")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA3 token=0x6001AA3 RVA=unavailable"); }
        }

        [Token(Token = "0x1700096B")]
        public int Count
        {
            [Token(Token = "0x6001AA4")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA4 token=0x6001AA4 RVA=unavailable"); }
        }

        [Token(Token = "0x14000026")]
        public event Action<T> OnAdd
        {
            [Token(Token = "0x6001A9C")]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A9C token=0x6001A9C RVA=unavailable"); }
            [Token(Token = "0x6001A9D")]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A9D token=0x6001A9D RVA=unavailable"); }
        }

        [Token(Token = "0x14000027")]
        public event Action<int, T> OnRemove
        {
            [Token(Token = "0x6001A9E")]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A9E token=0x6001A9E RVA=unavailable"); }
            [Token(Token = "0x6001A9F")]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A9F token=0x6001A9F RVA=unavailable"); }
        }

        [Token(Token = "0x14000028")]
        public event Action<int, T> OnChanged
        {
            [Token(Token = "0x6001AA0")]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA0 token=0x6001AA0 RVA=unavailable"); }
            [Token(Token = "0x6001AA1")]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA1 token=0x6001AA1 RVA=unavailable"); }
        }

        [Token(Token = "0x6001A9B")]
        internal ReadOnly(Storage<T> storage)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A9B token=0x6001A9B RVA=unavailable");
        }

        [Token(Token = "0x6001AA5")]
        public bool TryGetIndex(T item, out int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001AA5 token=0x6001AA5 RVA=unavailable");
        }
    }

    [Token(Token = "0x400199F")]
    [FieldOffset(Offset = "0x0")]
    private readonly List<T> _items;

    [Token(Token = "0x40019A0")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<T, int> _indices;

    [Token(Token = "0x40019A1")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<T> m__onAdd;

    [Token(Token = "0x40019A2")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<int, T> m__onRemove;

    [Token(Token = "0x40019A3")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<int, T> m__onChanged;

    [Token(Token = "0x17000968")]
    public int Count
    {
        [Token(Token = "0x6001A92")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A92 token=0x6001A92 RVA=unavailable"); }
    }

    [Token(Token = "0x14000023")]
    private event Action<T> _onAdd
    {
        [Token(Token = "0x6001A8C")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A8C token=0x6001A8C RVA=unavailable"); }
        [Token(Token = "0x6001A8D")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A8D token=0x6001A8D RVA=unavailable"); }
    }

    [Token(Token = "0x14000024")]
    private event Action<int, T> _onRemove
    {
        [Token(Token = "0x6001A8E")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A8E token=0x6001A8E RVA=unavailable"); }
        [Token(Token = "0x6001A8F")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A8F token=0x6001A8F RVA=unavailable"); }
    }

    [Token(Token = "0x14000025")]
    private event Action<int, T> _onChanged
    {
        [Token(Token = "0x6001A90")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A90 token=0x6001A90 RVA=unavailable"); }
        [Token(Token = "0x6001A91")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A91 token=0x6001A91 RVA=unavailable"); }
    }

    [Token(Token = "0x6001A93")]
    public bool Add(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A93 token=0x6001A93 RVA=unavailable");
    }

    [Token(Token = "0x6001A94")]
    public bool Remove(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A94 token=0x6001A94 RVA=unavailable");
    }

    [Token(Token = "0x6001A95")]
    public int RemoveAll(Predicate<T> match)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A95 token=0x6001A95 RVA=unavailable");
    }

    [Token(Token = "0x6001A96")]
    public bool Changed(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A96 token=0x6001A96 RVA=unavailable");
    }

    [Token(Token = "0x6001A97")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A97 token=0x6001A97 RVA=unavailable");
    }

    [Token(Token = "0x6001A98")]
    public bool TryGetIndex(T item, out int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A98 token=0x6001A98 RVA=unavailable");
    }

    [Token(Token = "0x6001A99")]
    public ReadOnly GetAccess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A99 token=0x6001A99 RVA=unavailable");
    }

    [Token(Token = "0x6001A9A")]
    public Storage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A9A token=0x6001A9A RVA=unavailable");
    }
}
