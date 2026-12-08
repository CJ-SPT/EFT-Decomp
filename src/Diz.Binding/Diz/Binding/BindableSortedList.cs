// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x2000012")]
public class BindableSortedList<TValue> : IBindableIndexed<int, TValue>, IUpdatableList<TValue>
    where TValue : IUpdatable<TValue>
{
    [Token(Token = "0x2000013")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x400002B")]
        [FieldOffset(Offset = "0x0")]
        public TValue newItem;

        [Token(Token = "0x6000098")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000098 token=0x6000098 RVA=unavailable");
        }

        [Token(Token = "0x6000099")]
        internal bool _003CUpdateItems_003Eb__0(KeyValuePair<int, TValue> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000099 token=0x6000099 RVA=unavailable");
        }
    }

    [Token(Token = "0x2000014")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_1
    {
        [Token(Token = "0x400002C")]
        [FieldOffset(Offset = "0x0")]
        public KeyValuePair<int, TValue> existingItem;

        [Token(Token = "0x600009A")]
        public _003C_003Ec__DisplayClass12_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009A token=0x600009A RVA=unavailable");
        }

        [Token(Token = "0x600009B")]
        internal bool _003CUpdateItems_003Eb__1(TValue x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009B token=0x600009B RVA=unavailable");
        }
    }

    [Token(Token = "0x2000015")]
    [CompilerGenerated]
    private sealed class _003CGetEnumerator_003Ed__15 : IEnumerator<TValue>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400002D")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x400002E")]
        [FieldOffset(Offset = "0x0")]
        private TValue _003C_003E2__current;

        [Token(Token = "0x400002F")]
        [FieldOffset(Offset = "0x0")]
        public BindableSortedList<TValue> _003C_003E4__this;

        [Token(Token = "0x4000030")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerator<KeyValuePair<int, TValue>> _003C_003E7__wrap1;

        [Token(Token = "0x1700000E")]
        private TValue System_002ECollections_002EGeneric_002EIEnumerator_003CTValue_003E_002ECurrent
        {
            [Token(Token = "0x60000A0")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A0 token=0x60000A0 RVA=unavailable"); }
        }

        [Token(Token = "0x1700000F")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60000A2")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A2 token=0x60000A2 RVA=unavailable"); }
        }

        [Token(Token = "0x600009C")]
        [DebuggerHidden]
        public _003CGetEnumerator_003Ed__15(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009C token=0x600009C RVA=unavailable");
        }

        [Token(Token = "0x600009D")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009D token=0x600009D RVA=unavailable");
        }

        [Token(Token = "0x600009E")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009E token=0x600009E RVA=unavailable");
        }

        [Token(Token = "0x600009F")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009F token=0x600009F RVA=unavailable");
        }

        [Token(Token = "0x60000A1")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A1 token=0x60000A1 RVA=unavailable");
        }
    }

    [Token(Token = "0x2000016")]
    [CompilerGenerated]
    private sealed class _003Cget_Items_003Ed__9
        : IEnumerable<KeyValuePair<int, TValue>>,
            IEnumerable,
            IEnumerator<KeyValuePair<int, TValue>>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4000031")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x4000032")]
        [FieldOffset(Offset = "0x0")]
        private KeyValuePair<int, TValue> _003C_003E2__current;

        [Token(Token = "0x4000033")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4000034")]
        [FieldOffset(Offset = "0x0")]
        public BindableSortedList<TValue> _003C_003E4__this;

        [Token(Token = "0x4000035")]
        [FieldOffset(Offset = "0x0")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x4000036")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerator<KeyValuePair<int, TValue>> _003C_003E7__wrap2;

        [Token(Token = "0x17000010")]
        private KeyValuePair<
            int,
            TValue
        > System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003CSystem_002EInt32_002CTValue_003E_003E_002ECurrent
        {
            [Token(Token = "0x60000A7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A7 token=0x60000A7 RVA=unavailable"); }
        }

        [Token(Token = "0x17000011")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60000A9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A9 token=0x60000A9 RVA=unavailable"); }
        }

        [Token(Token = "0x60000A3")]
        [DebuggerHidden]
        public _003Cget_Items_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A3 token=0x60000A3 RVA=unavailable");
        }

        [Token(Token = "0x60000A4")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A4 token=0x60000A4 RVA=unavailable");
        }

        [Token(Token = "0x60000A5")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A5 token=0x60000A5 RVA=unavailable");
        }

        [Token(Token = "0x60000A6")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A6 token=0x60000A6 RVA=unavailable");
        }

        [Token(Token = "0x60000A8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A8 token=0x60000A8 RVA=unavailable");
        }

        [Token(Token = "0x60000AA")]
        [DebuggerHidden]
        private IEnumerator<
            KeyValuePair<int, TValue>
        > System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003CSystem_002EInt32_002CTValue_003E_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AA token=0x60000AA RVA=unavailable");
        }

        [Token(Token = "0x60000AB")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AB token=0x60000AB RVA=unavailable");
        }
    }

    [Token(Token = "0x4000027")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<int, TValue> m_ItemAdded;

    [Token(Token = "0x4000028")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<int> m_ItemRemoved;

    [NonSerialized]
    [Token(Token = "0x4000029")]
    [FieldOffset(Offset = "0x0")]
    public BindableEvent OnItemsChanged;

    [Token(Token = "0x400002A")]
    [FieldOffset(Offset = "0x0")]
    private readonly SortedList<int, TValue> _sortedList;

    [Token(Token = "0x1700000D")]
    public IEnumerable<KeyValuePair<int, TValue>> Items
    {
        [Token(Token = "0x600008F")]
        [IteratorStateMachine(typeof(BindableSortedList<>._003Cget_Items_003Ed__9))]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008F token=0x600008F RVA=unavailable"); }
    }

    [Token(Token = "0x1400001A")]
    public event Action<int, TValue> ItemAdded
    {
        [Token(Token = "0x600008B")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008B token=0x600008B RVA=unavailable"); }
        [Token(Token = "0x600008C")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008C token=0x600008C RVA=unavailable"); }
    }

    [Token(Token = "0x1400001B")]
    public event Action<int> ItemRemoved
    {
        [Token(Token = "0x600008D")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008D token=0x600008D RVA=unavailable"); }
        [Token(Token = "0x600008E")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008E token=0x600008E RVA=unavailable"); }
    }

    [Token(Token = "0x6000090")]
    public void Add(TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000090 token=0x6000090 RVA=unavailable");
    }

    [Token(Token = "0x6000091")]
    public bool Remove(TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000091 token=0x6000091 RVA=unavailable");
    }

    [Token(Token = "0x6000092")]
    public void UpdateItems(ICollection<TValue> newItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000092 token=0x6000092 RVA=unavailable");
    }

    [Token(Token = "0x6000093")]
    public TValue First()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000093 token=0x6000093 RVA=unavailable");
    }

    [Token(Token = "0x6000094")]
    public TValue Last()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000094 token=0x6000094 RVA=unavailable");
    }

    [Token(Token = "0x6000095")]
    [IteratorStateMachine(typeof(BindableSortedList<>._003CGetEnumerator_003Ed__15))]
    public IEnumerator<TValue> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000095 token=0x6000095 RVA=unavailable");
    }

    [Token(Token = "0x6000096")]
    public bool Contains(TValue item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000096 token=0x6000096 RVA=unavailable");
    }

    [Token(Token = "0x6000097")]
    public BindableSortedList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000097 token=0x6000097 RVA=unavailable");
    }
}
