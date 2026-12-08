// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x20009E6")]
public static class CollectionUtils
{
    [Token(Token = "0x20009E7")]
    [CompilerGenerated]
    private sealed class _003CEmptyIfNull_003Ed__3<TElement>
        : IEnumerable<TElement>,
            IEnumerable,
            IEnumerator<TElement>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4003907")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x4003908")]
        [FieldOffset(Offset = "0x0")]
        private TElement _003C_003E2__current;

        [Token(Token = "0x4003909")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400390A")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerable<TElement> collection;

        [Token(Token = "0x400390B")]
        [FieldOffset(Offset = "0x0")]
        public IEnumerable<TElement> _003C_003E3__collection;

        [Token(Token = "0x400390C")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerator<TElement> _003C_003E7__wrap1;

        [Token(Token = "0x17000B20")]
        private TElement System_002ECollections_002EGeneric_002EIEnumerator_003CTElement_003E_002ECurrent
        {
            [Token(Token = "0x60046CA")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046CA token=0x60046CA RVA=unavailable"); }
        }

        [Token(Token = "0x17000B21")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60046CC")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046CC token=0x60046CC RVA=unavailable"); }
        }

        [Token(Token = "0x60046C6")]
        [DebuggerHidden]
        public _003CEmptyIfNull_003Ed__3(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046C6 token=0x60046C6 RVA=unavailable");
        }

        [Token(Token = "0x60046C7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046C7 token=0x60046C7 RVA=unavailable");
        }

        [Token(Token = "0x60046C8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046C8 token=0x60046C8 RVA=unavailable");
        }

        [Token(Token = "0x60046C9")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046C9 token=0x60046C9 RVA=unavailable");
        }

        [Token(Token = "0x60046CB")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046CB token=0x60046CB RVA=unavailable");
        }

        [Token(Token = "0x60046CD")]
        [DebuggerHidden]
        private IEnumerator<TElement> System_002ECollections_002EGeneric_002EIEnumerable_003CTElement_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046CD token=0x60046CD RVA=unavailable");
        }

        [Token(Token = "0x60046CE")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046CE token=0x60046CE RVA=unavailable");
        }
    }

    [Token(Token = "0x60046C2")]
    [MustUseReturnValue]
    public static bool ContainsElement<TCollection, TElement>([CanBeNull] this TCollection collection, TElement element)
        where TCollection : ICollection<TElement>, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046C2 token=0x60046C2 RVA=unavailable");
    }

    [Token(Token = "0x60046C3")]
    [MustUseReturnValue]
    public static TCollection AddElement<TCollection, TElement>([CanBeNull] this TCollection collection, TElement element)
        where TCollection : ICollection<TElement>, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046C3 token=0x60046C3 RVA=unavailable");
    }

    [Token(Token = "0x60046C4")]
    [MustUseReturnValue]
    public static TDictionary AddElement<TDictionary, TKey, TValue>([CanBeNull] this TDictionary collection, TKey key, TValue value)
        where TDictionary : IDictionary<TKey, TValue>, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046C4 token=0x60046C4 RVA=unavailable");
    }

    [Token(Token = "0x60046C5")]
    [IteratorStateMachine(typeof(_003CEmptyIfNull_003Ed__3<>))]
    [NotNull]
    public static IEnumerable<TElement> EmptyIfNull<TElement>([CanBeNull] this IEnumerable<TElement> collection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060046C5 token=0x60046C5 RVA=unavailable");
    }
}
