// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001ABB")]
public class EmptyDictionary<TKey, TValue>
    : IReadOnlyDictionary<TKey, TValue>,
        IEnumerable<KeyValuePair<TKey, TValue>>,
        IEnumerable,
        IReadOnlyCollection<KeyValuePair<TKey, TValue>>
{
    [Token(Token = "0x2001ABC")]
    [CompilerGenerated]
    private sealed class _003CGetEnumerator_003Ed__5 : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4009C36")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x4009C37")]
        [FieldOffset(Offset = "0x0")]
        private KeyValuePair<TKey, TValue> _003C_003E2__current;

        [Token(Token = "0x170019DD")]
        private KeyValuePair<
            TKey,
            TValue
        > System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003CTKey_002CTValue_003E_003E_002ECurrent
        {
            [Token(Token = "0x600AF22")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF22 token=0x600AF22 RVA=unavailable"); }
        }

        [Token(Token = "0x170019DE")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600AF24")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF24 token=0x600AF24 RVA=unavailable"); }
        }

        [Token(Token = "0x600AF1F")]
        [DebuggerHidden]
        public _003CGetEnumerator_003Ed__5(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF1F token=0x600AF1F RVA=unavailable");
        }

        [Token(Token = "0x600AF20")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF20 token=0x600AF20 RVA=unavailable");
        }

        [Token(Token = "0x600AF21")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF21 token=0x600AF21 RVA=unavailable");
        }

        [Token(Token = "0x600AF23")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF23 token=0x600AF23 RVA=unavailable");
        }
    }

    [Token(Token = "0x2001ABD")]
    [CompilerGenerated]
    private sealed class _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__6
        : IEnumerator<object>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4009C38")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x4009C39")]
        [FieldOffset(Offset = "0x0")]
        private object _003C_003E2__current;

        [Token(Token = "0x170019DF")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600AF28")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF28 token=0x600AF28 RVA=unavailable"); }
        }

        [Token(Token = "0x170019E0")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600AF2A")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF2A token=0x600AF2A RVA=unavailable"); }
        }

        [Token(Token = "0x600AF25")]
        [DebuggerHidden]
        public _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__6(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF25 token=0x600AF25 RVA=unavailable");
        }

        [Token(Token = "0x600AF26")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF26 token=0x600AF26 RVA=unavailable");
        }

        [Token(Token = "0x600AF27")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF27 token=0x600AF27 RVA=unavailable");
        }

        [Token(Token = "0x600AF29")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF29 token=0x600AF29 RVA=unavailable");
        }
    }

    [Token(Token = "0x4009C34")]
    [FieldOffset(Offset = "0x0")]
    public static EmptyDictionary<TKey, TValue> Instance;

    [Token(Token = "0x4009C35")]
    [FieldOffset(Offset = "0x0")]
    private readonly TValue _defaultValue;

    [Token(Token = "0x170019D9")]
    public int Count
    {
        [Token(Token = "0x600AF15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF15 token=0x600AF15 RVA=unavailable"); }
    }

    [Token(Token = "0x170019DA")]
    public TValue this[TKey key]
    {
        [Token(Token = "0x600AF1B")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF1B token=0x600AF1B RVA=unavailable"); }
    }

    [Token(Token = "0x170019DB")]
    public IEnumerable<TKey> Keys
    {
        [Token(Token = "0x600AF1C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF1C token=0x600AF1C RVA=unavailable"); }
    }

    [Token(Token = "0x170019DC")]
    public IEnumerable<TValue> Values
    {
        [Token(Token = "0x600AF1D")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF1D token=0x600AF1D RVA=unavailable"); }
    }

    [Token(Token = "0x600AF16")]
    private EmptyDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF16 token=0x600AF16 RVA=unavailable");
    }

    [Token(Token = "0x600AF17")]
    [IteratorStateMachine(typeof(EmptyDictionary<,>._003CGetEnumerator_003Ed__5))]
    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF17 token=0x600AF17 RVA=unavailable");
    }

    [Token(Token = "0x600AF18")]
    [IteratorStateMachine(typeof(EmptyDictionary<,>._003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__6))]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF18 token=0x600AF18 RVA=unavailable");
    }

    [Token(Token = "0x600AF19")]
    public bool ContainsKey(TKey key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF19 token=0x600AF19 RVA=unavailable");
    }

    [Token(Token = "0x600AF1A")]
    public bool TryGetValue(TKey key, out TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF1A token=0x600AF1A RVA=unavailable");
    }

    [Token(Token = "0x600AF1E")]
    static EmptyDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AF1E token=0x600AF1E RVA=unavailable");
    }
}
