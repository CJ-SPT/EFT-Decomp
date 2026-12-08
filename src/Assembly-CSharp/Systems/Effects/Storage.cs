// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Systems.Effects;

[Token(Token = "0x2000FA8")]
public sealed class Storage<T>
    where T : class
{
    [Token(Token = "0x2000FA9")]
    public readonly struct ReadOnly
    {
        [Token(Token = "0x40061D2")]
        [FieldOffset(Offset = "0x0")]
        private readonly Storage<T> _storage;

        [Token(Token = "0x1700104A")]
        public IReadOnlyDictionary<T, int> Indices
        {
            [Token(Token = "0x60069F9")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069F9 token=0x60069F9 RVA=unavailable"); }
        }

        [Token(Token = "0x1700104B")]
        public IReadOnlyList<T> Data
        {
            [Token(Token = "0x60069FA")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069FA token=0x60069FA RVA=unavailable"); }
        }

        [Token(Token = "0x1700104C")]
        public int Count
        {
            [Token(Token = "0x60069FB")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069FB token=0x60069FB RVA=unavailable"); }
        }

        [Token(Token = "0x14000123")]
        public event Action<T> OnAdd
        {
            [Token(Token = "0x60069F3")]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069F3 token=0x60069F3 RVA=unavailable"); }
            [Token(Token = "0x60069F4")]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069F4 token=0x60069F4 RVA=unavailable"); }
        }

        [Token(Token = "0x14000124")]
        public event Action<int, T> OnRemove
        {
            [Token(Token = "0x60069F5")]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069F5 token=0x60069F5 RVA=unavailable"); }
            [Token(Token = "0x60069F6")]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069F6 token=0x60069F6 RVA=unavailable"); }
        }

        [Token(Token = "0x14000125")]
        public event Action<int, T> OnChanged
        {
            [Token(Token = "0x60069F7")]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069F7 token=0x60069F7 RVA=unavailable"); }
            [Token(Token = "0x60069F8")]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069F8 token=0x60069F8 RVA=unavailable"); }
        }

        [Token(Token = "0x60069F2")]
        internal ReadOnly(Storage<T> storage)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069F2 token=0x60069F2 RVA=unavailable");
        }

        [Token(Token = "0x60069FC")]
        public bool TryGetIndex(T item, out int index)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069FC token=0x60069FC RVA=unavailable");
        }
    }

    [Token(Token = "0x40061CD")]
    [FieldOffset(Offset = "0x0")]
    private readonly List<T> _items;

    [Token(Token = "0x40061CE")]
    [FieldOffset(Offset = "0x0")]
    private readonly Dictionary<T, int> _indices;

    [Token(Token = "0x40061CF")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<T> m__onAdd;

    [Token(Token = "0x40061D0")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<int, T> m__onRemove;

    [Token(Token = "0x40061D1")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<int, T> m__onChanged;

    [Token(Token = "0x17001049")]
    public int Count
    {
        [Token(Token = "0x60069EF")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069EF token=0x60069EF RVA=unavailable"); }
    }

    [Token(Token = "0x14000120")]
    private event Action<T> _onAdd
    {
        [Token(Token = "0x60069E4")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069E4 token=0x60069E4 RVA=unavailable"); }
        [Token(Token = "0x60069E5")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069E5 token=0x60069E5 RVA=unavailable"); }
    }

    [Token(Token = "0x14000121")]
    private event Action<int, T> _onRemove
    {
        [Token(Token = "0x60069E6")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069E6 token=0x60069E6 RVA=unavailable"); }
        [Token(Token = "0x60069E7")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069E7 token=0x60069E7 RVA=unavailable"); }
    }

    [Token(Token = "0x14000122")]
    private event Action<int, T> _onChanged
    {
        [Token(Token = "0x60069E8")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069E8 token=0x60069E8 RVA=unavailable"); }
        [Token(Token = "0x60069E9")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069E9 token=0x60069E9 RVA=unavailable"); }
    }

    [Token(Token = "0x60069EA")]
    public bool Add(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069EA token=0x60069EA RVA=unavailable");
    }

    [Token(Token = "0x60069EB")]
    public bool Remove(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069EB token=0x60069EB RVA=unavailable");
    }

    [Token(Token = "0x60069EC")]
    public bool Changed(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069EC token=0x60069EC RVA=unavailable");
    }

    [Token(Token = "0x60069ED")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069ED token=0x60069ED RVA=unavailable");
    }

    [Token(Token = "0x60069EE")]
    public bool TryGetIndex(T item, out int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069EE token=0x60069EE RVA=unavailable");
    }

    [Token(Token = "0x60069F0")]
    public ReadOnly GetAccess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069F0 token=0x60069F0 RVA=unavailable");
    }

    [Token(Token = "0x60069F1")]
    public Storage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069F1 token=0x60069F1 RVA=unavailable");
    }
}
