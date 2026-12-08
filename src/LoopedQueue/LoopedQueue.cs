// Recovered from the token-bound native bodies documented in evidence/looped-queue-recovery.json.
// Original logical type 0x02000004; fixed capacity and original edge behavior are intentional.
using System;
using System.Collections.Generic;
using Microsoft.Extensions.ObjectPool;

public class LoopedQueue<T> : IDisposable
{
    private ObjectPool<T[]> _pool;
    private T[] _array;
    private int _head;
    private int _tail;

    // Original methods 0x06000003 and 0x06000004.
    public int Size { get; private set; }

    // Original method 0x06000005.
    public int ReservedSize => _array.Length;

    // Original method 0x06000006.
    public LoopedQueue(int length)
    {
        _array = new T[length];
        _head = 0;
        _tail = 0;
        Size = 0;
    }

    // Original method 0x06000007.
    public LoopedQueue(ObjectPool<T[]> pool)
    {
        _pool = pool;
        _array = pool.Get();
        _head = 0;
        _tail = 0;
        Size = 0;
    }

    // Original method 0x06000008. The Count reads and unwrapped tail match the client.
    public LoopedQueue(IList<T> list)
        : this(list.Count)
    {
        for (int i = 0; i < list.Count; i++)
            _array[i] = list[i];
        _tail = list.Count;
        Size = list.Count;
    }

    // Original method 0x06000009. A failed Return leaves the array, but consumes the pool.
    public virtual void Dispose()
    {
        ObjectPool<T[]> pool = _pool;
        _pool = null;
        pool?.Return(_array);
        _array = null;
    }

    // Original method 0x0600000A. There is no resize path.
    public virtual void Enqueue(T packet)
    {
        if (Size == _array.Length)
        {
            UnityEngine.Debug.LogError("Can't enqueue data");
            throw new OutOfMemoryException("Can't enqueue data");
        }
        _array[_tail] = packet;
        _tail = (_tail + 1) % _array.Length;
        Size++;
    }

    // Original method 0x0600000B.
    public virtual T Dequeue()
    {
        if (Size == 0)
            throw new InvalidOperationException();
        T packet = _array[_head];
        _array[_head] = default;
        _head = (_head + 1) % _array.Length;
        Size--;
        return packet;
    }

    // Original method 0x0600000C.
    public T Peek()
    {
        if (Size == 0)
            throw new InvalidOperationException();
        return _array[_head];
    }

    // Original method 0x0600000D.
    public T PeekBack()
    {
        if (Size == 0)
            throw new InvalidOperationException();
        return _array[(_tail - 1 + _array.Length) % _array.Length];
    }

    // Original method 0x0600000E.
    public bool TryPeekBack(out T value)
    {
        if (Size > 0)
        {
            value = _array[(_tail - 1 + _array.Length) % _array.Length];
            return true;
        }
        value = default;
        return false;
    }

    // Original method 0x0600000F. Validation is deliberately the original count > Size test.
    public virtual void RemoveValues(int count)
    {
        if (count > Size)
            throw new IndexOutOfRangeException();
        if (_head >= _tail && _head + count > _array.Length)
        {
            int firstCount = _array.Length - _head;
            Array.Clear(_array, _head, firstCount);
            Array.Clear(_array, 0, count - firstCount);
        }
        else
        {
            Array.Clear(_array, _head, count);
        }
        int newHead = (_head + count) % _array.Length;
        Size -= count;
        _head = newHead;
    }

    // Original method 0x06000010. Equal head/tail clears both reserved segments.
    public virtual void Clear()
    {
        if (_head >= _tail)
        {
            Array.Clear(_array, _head, _array.Length - _head);
            Array.Clear(_array, 0, _tail);
        }
        else
        {
            Array.Clear(_array, _head, Size);
        }
        _head = 0;
        _tail = 0;
        Size = 0;
    }

    // Original methods 0x06000011 and 0x06000012. No separate negative-index guard exists.
    public T this[int index]
    {
        get
        {
            if (index >= Size)
                throw new IndexOutOfRangeException();
            return _array[(_head + index) % _array.Length];
        }
        set
        {
            if (index >= Size)
                throw new IndexOutOfRangeException();
            _array[(_head + index) % _array.Length] = value;
        }
    }
}
