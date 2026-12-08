// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x2000CD8")]
internal class CircularArray<T> : IEnumerable<T>, IEnumerable
{
    [Token(Token = "0x2000CD9")]
    [CompilerGenerated]
    private sealed class _003CGetEnumerator_003Ed__18 : IEnumerator<T>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4004C6E")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x4004C6F")]
        [FieldOffset(Offset = "0x0")]
        private T _003C_003E2__current;

        [Token(Token = "0x4004C70")]
        [FieldOffset(Offset = "0x0")]
        public CircularArray<T> _003C_003E4__this;

        [Token(Token = "0x4004C71")]
        [FieldOffset(Offset = "0x0")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x17000D73")]
        private T System_002ECollections_002EGeneric_002EIEnumerator_003CT_003E_002ECurrent
        {
            [Token(Token = "0x60058BC")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058BC token=0x60058BC RVA=unavailable"); }
        }

        [Token(Token = "0x17000D74")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60058BE")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058BE token=0x60058BE RVA=unavailable"); }
        }

        [Token(Token = "0x60058B9")]
        [DebuggerHidden]
        public _003CGetEnumerator_003Ed__18(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058B9 token=0x60058B9 RVA=unavailable");
        }

        [Token(Token = "0x60058BA")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058BA token=0x60058BA RVA=unavailable");
        }

        [Token(Token = "0x60058BB")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058BB token=0x60058BB RVA=unavailable");
        }

        [Token(Token = "0x60058BD")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058BD token=0x60058BD RVA=unavailable");
        }
    }

    [Token(Token = "0x4004C6B")]
    [FieldOffset(Offset = "0x0")]
    private T[] _data;

    [Token(Token = "0x4004C6C")]
    [FieldOffset(Offset = "0x0")]
    private int _zeroIndex;

    [Token(Token = "0x4004C6D")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private int Length__BackingField;

    [Token(Token = "0x17000D71")]
    public int Length
    {
        [Token(Token = "0x60058AA")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058AA token=0x60058AA RVA=unavailable"); }
        [Token(Token = "0x60058AB")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058AB token=0x60058AB RVA=unavailable"); }
    }

    [Token(Token = "0x17000D72")]
    public T this[int i]
    {
        [Token(Token = "0x60058AC")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058AC token=0x60058AC RVA=unavailable"); }
        [Token(Token = "0x60058AD")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058AD token=0x60058AD RVA=unavailable"); }
    }

    [Token(Token = "0x60058AE")]
    public CircularArray(int length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058AE token=0x60058AE RVA=unavailable");
    }

    [Token(Token = "0x60058AF")]
    public void Add(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058AF token=0x60058AF RVA=unavailable");
    }

    [Token(Token = "0x60058B0")]
    private int GetIndex(int i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058B0 token=0x60058B0 RVA=unavailable");
    }

    [Token(Token = "0x60058B1")]
    private int GetReverseIndex(int i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058B1 token=0x60058B1 RVA=unavailable");
    }

    [Token(Token = "0x60058B2")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058B2 token=0x60058B2 RVA=unavailable");
    }

    [Token(Token = "0x60058B3")]
    public T GetFromOldest(int i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058B3 token=0x60058B3 RVA=unavailable");
    }

    [Token(Token = "0x60058B4")]
    public void SetFromOldest(int i, T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058B4 token=0x60058B4 RVA=unavailable");
    }

    [Token(Token = "0x60058B5")]
    public T GetFromNewest(int i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058B5 token=0x60058B5 RVA=unavailable");
    }

    [Token(Token = "0x60058B6")]
    public void SetFromNewest(int i, T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058B6 token=0x60058B6 RVA=unavailable");
    }

    [Token(Token = "0x60058B7")]
    [IteratorStateMachine(typeof(CircularArray<>._003CGetEnumerator_003Ed__18))]
    public IEnumerator<T> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058B7 token=0x60058B7 RVA=unavailable");
    }

    [Token(Token = "0x60058B8")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058B8 token=0x60058B8 RVA=unavailable");
    }
}
