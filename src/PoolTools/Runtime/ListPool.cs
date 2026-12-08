using System.Collections.Generic;

// Reconstructed from PoolTools.dll metadata and registered native bodies.
// See evidence/pool-tools-contract.json and evidence/pool-tools-behavior.json.
// Original physical source-file paths are unknown.
public sealed class ListPool<T>
{
    private readonly Queue<List<T>> _pool;

    public ListPool(int size, int listSize = 0)
    {
        _pool = new Queue<List<T>>(size);
        for (int i = 0; i < size; i++)
            _pool.Enqueue(new List<T>(listSize));
    }

    public List<T> Withdraw()
    {
        return _pool.Count > 0 ? _pool.Dequeue() : new List<T>();
    }

    public void Return(List<T> list)
    {
        list.Clear();
        _pool.Enqueue(list);
    }
}
