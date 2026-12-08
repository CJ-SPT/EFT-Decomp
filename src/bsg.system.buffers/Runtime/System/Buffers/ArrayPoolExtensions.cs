using System.Collections.Generic;

namespace System.Buffers
{
    // Reimplemented from the current target's shared generic native bodies:
    // RVA 0x29D4690 (pairs), 0x29D4750 and 0x29D49F0 (size/count).
    // See evidence/buffers-recovery.json for bytes, declarations and limits.
    public static class ArrayPoolExtensions
    {
        public static void Preallocate<T>(this ArrayPool<T> pool, KeyValuePair<int, int>[] preallocatePairs)
        {
            foreach (KeyValuePair<int, int> pair in preallocatePairs)
                pool.Preallocate(pair.Key, pair.Value);
        }

        public static void Preallocate<T>(this ArrayPool<T> pool, int size, int count)
        {
            var buffers = new List<T[]>(count);
            buffers.Clear();
            for (int i = 0; i < count; i++)
                buffers.Add(pool.Rent(size));

            foreach (T[] buffer in buffers)
                pool.Return(buffer, clearArray: false);
            buffers.Clear();
        }
    }
}
