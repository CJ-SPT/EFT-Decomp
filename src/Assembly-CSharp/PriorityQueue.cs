// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20002B4")]
public class PriorityQueue<T>
{
    [Token(Token = "0x20002B5")]
    private struct InnerNote<T>
    {
        [Token(Token = "0x4000DED")]
        [FieldOffset(Offset = "0x0")]
        public readonly T data;

        [Token(Token = "0x4000DEE")]
        [FieldOffset(Offset = "0x0")]
        public readonly float priority;

        [Token(Token = "0x6001017")]
        public InnerNote(float pr, T d)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001017 token=0x6001017 RVA=unavailable");
        }
    }

    [Token(Token = "0x4000DEC")]
    [FieldOffset(Offset = "0x0")]
    private readonly List<InnerNote<T>> _queue;

    [Token(Token = "0x1700040B")]
    public int Count
    {
        [Token(Token = "0x6001010")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001010 token=0x6001010 RVA=unavailable"); }
    }

    [Token(Token = "0x6001011")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001011 token=0x6001011 RVA=unavailable");
    }

    [Token(Token = "0x6001012")]
    public void Enqueue(float priority, T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001012 token=0x6001012 RVA=unavailable");
    }

    [Token(Token = "0x6001013")]
    public T Dequeue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001013 token=0x6001013 RVA=unavailable");
    }

    [Token(Token = "0x6001014")]
    public PriorityQueueDequeuedItem<T> DequeueWithPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001014 token=0x6001014 RVA=unavailable");
    }

    [Token(Token = "0x6001015")]
    public void Log()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001015 token=0x6001015 RVA=unavailable");
    }

    [Token(Token = "0x6001016")]
    public PriorityQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001016 token=0x6001016 RVA=unavailable");
    }
}
