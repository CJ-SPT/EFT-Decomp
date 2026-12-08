// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Utils;

[Token(Token = "0x2001550")]
public sealed class ExpiringRingBuffer<TItem>
{
    [Token(Token = "0x2001551")]
    private struct ExpiringEntry
    {
        [Token(Token = "0x40081C2")]
        [FieldOffset(Offset = "0x0")]
        public TItem item;

        [Token(Token = "0x40081C3")]
        [FieldOffset(Offset = "0x0")]
        public double expireAt;
    }

    [Token(Token = "0x40081BD")]
    private const int MIN_BUFF_SIZE = 8;

    [Token(Token = "0x40081BE")]
    [FieldOffset(Offset = "0x0")]
    private ExpiringEntry[] _buffer;

    [Token(Token = "0x40081BF")]
    [FieldOffset(Offset = "0x0")]
    private int _head;

    [Token(Token = "0x40081C0")]
    [FieldOffset(Offset = "0x0")]
    private int _tail;

    [Token(Token = "0x40081C1")]
    [FieldOffset(Offset = "0x0")]
    private int _count;

    [Token(Token = "0x17001426")]
    public int Count
    {
        [Token(Token = "0x6008A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A10 token=0x6008A10 RVA=unavailable"); }
    }

    [Token(Token = "0x17001427")]
    public int Capacity
    {
        [Token(Token = "0x6008A11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A11 token=0x6008A11 RVA=unavailable"); }
    }

    [Token(Token = "0x17001428")]
    public TItem this[int index]
    {
        [Token(Token = "0x6008A12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A12 token=0x6008A12 RVA=unavailable"); }
    }

    [Token(Token = "0x6008A0F")]
    public ExpiringRingBuffer(int initialCapacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A0F token=0x6008A0F RVA=unavailable");
    }

    [Token(Token = "0x6008A13")]
    public void Rebase(double offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A13 token=0x6008A13 RVA=unavailable");
    }

    [Token(Token = "0x6008A14")]
    public void Enqueue(in TItem item, double expireAt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A14 token=0x6008A14 RVA=unavailable");
    }

    [Token(Token = "0x6008A15")]
    public TItem PopTail()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A15 token=0x6008A15 RVA=unavailable");
    }

    [Token(Token = "0x6008A16")]
    public int ExpireEntries(int budget, double now, Queue<TItem> pendingDeactivate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A16 token=0x6008A16 RVA=unavailable");
    }
}
