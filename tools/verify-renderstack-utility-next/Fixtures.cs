// Explicit fixtures for isolated managed checks, not Unity implementations.
// NativeArray uses managed arrays so only caller-valid buffer behavior is compared.
using System;
using System.Collections.Generic;

namespace Unity.Mathematics
{
    public struct float2
    {
        public float x;
        public float y;

        public float2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }
}

namespace Unity.Burst
{
    public enum OptimizeFor
    {
        Default,
        Performance,
        Size,
        FastCompilation,
        Balanced,
    }

    public sealed class BurstCompileAttribute : Attribute
    {
        public OptimizeFor OptimizeFor { get; set; }
    }

    public sealed class NoAliasAttribute : Attribute { }
}

namespace Unity.Collections
{
    public sealed class ReadOnlyAttribute : Attribute { }

    public sealed class WriteOnlyAttribute : Attribute { }

    public struct NativeArray<T>
        where T : struct
    {
        private readonly T[] _items;

        public NativeArray(T[] items)
        {
            _items = items;
        }

        public T this[int index]
        {
            get => _items[index];
            set => _items[index] = value;
        }
    }
}

namespace Unity.Jobs
{
    public interface IJob
    {
        void Execute();
    }
}

namespace UnityEngine
{
    public static class Shader
    {
        public static readonly List<string> Names = new List<string>();
        public static Func<string, int> Resolve;

        public static int PropertyToID(string name)
        {
            Names.Add(name);
            return Resolve(name);
        }
    }
}
