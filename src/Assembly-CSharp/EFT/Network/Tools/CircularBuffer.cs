// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Network.Tools;

[Token(Token = "0x2002D2E")]
public class CircularBuffer<T> : IEnumerable<T>, IEnumerable
{
    [Token(Token = "0x2002D2F")]
    [CompilerGenerated]
    private sealed class _003CGetEnumerator_003Ed__26 : IEnumerator<T>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400F3EF")]
        [FieldOffset(Offset = "0x0")]
        private int _003C_003E1__state;

        [Token(Token = "0x400F3F0")]
        [FieldOffset(Offset = "0x0")]
        private T _003C_003E2__current;

        [Token(Token = "0x400F3F1")]
        [FieldOffset(Offset = "0x0")]
        public CircularBuffer<T> _003C_003E4__this;

        [Token(Token = "0x400F3F2")]
        [FieldOffset(Offset = "0x0")]
        private IEnumerator<ArraySegment<T>> _003C_003E7__wrap1;

        [Token(Token = "0x400F3F3")]
        [FieldOffset(Offset = "0x0")]
        private ArraySegment<T> _003Csegment_003E5__3;

        [Token(Token = "0x400F3F4")]
        [FieldOffset(Offset = "0x0")]
        private int _003Ci_003E5__4;

        [Token(Token = "0x17002AF6")]
        private T System_002ECollections_002EGeneric_002EIEnumerator_003CT_003E_002ECurrent
        {
            [Token(Token = "0x60117CF")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117CF token=0x60117CF RVA=unavailable"); }
        }

        [Token(Token = "0x17002AF7")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60117D1")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117D1 token=0x60117D1 RVA=unavailable"); }
        }

        [Token(Token = "0x60117CB")]
        [DebuggerHidden]
        public _003CGetEnumerator_003Ed__26(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117CB token=0x60117CB RVA=unavailable");
        }

        [Token(Token = "0x60117CC")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117CC token=0x60117CC RVA=unavailable");
        }

        [Token(Token = "0x60117CD")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117CD token=0x60117CD RVA=unavailable");
        }

        [Token(Token = "0x60117CE")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117CE token=0x60117CE RVA=unavailable");
        }

        [Token(Token = "0x60117D0")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117D0 token=0x60117D0 RVA=unavailable");
        }
    }

    [Token(Token = "0x400F3EB")]
    [FieldOffset(Offset = "0x0")]
    private readonly T[] _buffer;

    [Token(Token = "0x400F3EC")]
    [FieldOffset(Offset = "0x0")]
    private int _start;

    [Token(Token = "0x400F3ED")]
    [FieldOffset(Offset = "0x0")]
    private int _end;

    [Token(Token = "0x400F3EE")]
    [FieldOffset(Offset = "0x0")]
    private int _size;

    [Token(Token = "0x17002AF1")]
    public int Capacity
    {
        [Token(Token = "0x60117B4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117B4 token=0x60117B4 RVA=unavailable"); }
    }

    [Token(Token = "0x17002AF2")]
    public bool IsFull
    {
        [Token(Token = "0x60117B5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117B5 token=0x60117B5 RVA=unavailable"); }
    }

    [Token(Token = "0x17002AF3")]
    public bool IsEmpty
    {
        [Token(Token = "0x60117B6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117B6 token=0x60117B6 RVA=unavailable"); }
    }

    [Token(Token = "0x17002AF4")]
    public int Size
    {
        [Token(Token = "0x60117B7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117B7 token=0x60117B7 RVA=unavailable"); }
    }

    [Token(Token = "0x17002AF5")]
    public T this[int index]
    {
        [Token(Token = "0x60117BA")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117BA token=0x60117BA RVA=unavailable"); }
        [Token(Token = "0x60117BB")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117BB token=0x60117BB RVA=unavailable"); }
    }

    [Token(Token = "0x60117B2")]
    public CircularBuffer(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117B2 token=0x60117B2 RVA=unavailable");
    }

    [Token(Token = "0x60117B3")]
    public CircularBuffer(int capacity, T[] items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117B3 token=0x60117B3 RVA=unavailable");
    }

    [Token(Token = "0x60117B8")]
    public T Front()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117B8 token=0x60117B8 RVA=unavailable");
    }

    [Token(Token = "0x60117B9")]
    public T Back()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117B9 token=0x60117B9 RVA=unavailable");
    }

    [Token(Token = "0x60117BC")]
    public void PushBack(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117BC token=0x60117BC RVA=unavailable");
    }

    [Token(Token = "0x60117BD")]
    public void PushFront(T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117BD token=0x60117BD RVA=unavailable");
    }

    [Token(Token = "0x60117BE")]
    public void PopBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117BE token=0x60117BE RVA=unavailable");
    }

    [Token(Token = "0x60117BF")]
    public void PopFront()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117BF token=0x60117BF RVA=unavailable");
    }

    [Token(Token = "0x60117C0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117C0 token=0x60117C0 RVA=unavailable");
    }

    [Token(Token = "0x60117C1")]
    public T[] ToArray()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117C1 token=0x60117C1 RVA=unavailable");
    }

    [Token(Token = "0x60117C2")]
    public IList<ArraySegment<T>> ToArraySegments()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117C2 token=0x60117C2 RVA=unavailable");
    }

    [Token(Token = "0x60117C3")]
    [IteratorStateMachine(typeof(CircularBuffer<>._003CGetEnumerator_003Ed__26))]
    public IEnumerator<T> GetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117C3 token=0x60117C3 RVA=unavailable");
    }

    [Token(Token = "0x60117C4")]
    private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117C4 token=0x60117C4 RVA=unavailable");
    }

    [Token(Token = "0x60117C5")]
    private void ThrowIfEmpty(string message = "Cannot access an empty buffer.")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117C5 token=0x60117C5 RVA=unavailable");
    }

    [Token(Token = "0x60117C6")]
    private void Increment(ref int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117C6 token=0x60117C6 RVA=unavailable");
    }

    [Token(Token = "0x60117C7")]
    private void Decrement(ref int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117C7 token=0x60117C7 RVA=unavailable");
    }

    [Token(Token = "0x60117C8")]
    private int InternalIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117C8 token=0x60117C8 RVA=unavailable");
    }

    [Token(Token = "0x60117C9")]
    private ArraySegment<T> ArrayOne()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117C9 token=0x60117C9 RVA=unavailable");
    }

    [Token(Token = "0x60117CA")]
    private ArraySegment<T> ArrayTwo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117CA token=0x60117CA RVA=unavailable");
    }
}
