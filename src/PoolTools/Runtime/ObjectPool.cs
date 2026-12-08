using System;
using System.Collections.Generic;

// Reconstructed from PoolTools.dll metadata and registered native bodies.
// See evidence/pool-tools-contract.json and evidence/pool-tools-behavior.json.
// Original physical source-file paths are unknown.
public sealed class ObjectPool<T> : IDisposable
{
    private readonly Queue<T> _pool;
    private readonly Func<T> _constructor;
    private readonly Action<T> _onReturnInPool;
    private readonly Action<T> _destructor;

    public ObjectPool(int size, Func<T> constructor, Action<T> onReturnInPool = null, Action<T> destructor = null)
    {
        _pool = new Queue<T>(size);
        _constructor = constructor;
        _onReturnInPool = onReturnInPool;
        _destructor = destructor;
        for (int i = 0; i < size; i++)
            _pool.Enqueue(_constructor());
    }

    public T Withdraw()
    {
        return _pool.Count > 0 ? _pool.Dequeue() : _constructor();
    }

    public void Return(T t)
    {
        _onReturnInPool?.Invoke(t);
        _pool.Enqueue(t);
    }

    public void Dispose()
    {
        if (_destructor != null)
        {
            foreach (T t in _pool)
                _destructor(t);
        }
        _pool.Clear();
    }
}
