// Explicit external Unity buffer, array and size boundaries. No GPU/native code.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class BoundaryFailure : Exception { }

internal static class Boundary
{
    public static readonly List<string> Calls = new List<string>();
    public static Action<string> Callback;
    public static int Identity;

    public static void Record(string call)
    {
        Calls.Add(call);
        Callback?.Invoke(call);
    }

    public static void Reset()
    {
        Calls.Clear();
        Callback = null;
    }
}

namespace UnityEngine
{
    public sealed class GraphicsBuffer : IDisposable
    {
        [Flags]
        public enum Target
        {
            Vertex = 1,
            Index = 2,
            CopySource = 4,
            CopyDestination = 8,
            Structured = 16,
            Raw = 32,
            Append = 64,
            Counter = 128,
            IndirectArguments = 256,
            Constant = 512,
        }

        public readonly int Id = ++Boundary.Identity;
        public readonly Target BufferTarget;
        public readonly int Capacity;
        public readonly int Stride;
        public bool Disposed;
        public int Uploads;
        public Array Uploaded;
        public Array Source;
        public int ManagedStart;
        public int BufferStart;
        public int UploadCount;

        public GraphicsBuffer(Target target, int count, int stride)
        {
            Boundary.Record($"buffer.new:{target}:{count}:{stride}");
            BufferTarget = target;
            Capacity = count;
            Stride = stride;
        }

        public void SetData(Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count)
        {
            Boundary.Record($"buffer.upload:{managedBufferStartIndex}:{graphicsBufferStartIndex}:{count}");
            Source = data;
            ManagedStart = managedBufferStartIndex;
            BufferStart = graphicsBufferStartIndex;
            UploadCount = count;
            Uploaded = Array.CreateInstance(data.GetType().GetElementType(), count);
            Array.Copy(data, managedBufferStartIndex, Uploaded, 0, count);
            Uploads++;
        }

        public void Dispose()
        {
            Boundary.Record("buffer.dispose:" + Id);
            Disposed = true;
        }
    }
}

namespace Unity.Collections
{
    public enum Allocator
    {
        Invalid,
        None,
        Temp,
        TempJob,
        Persistent,
    }

    public enum NativeArrayOptions
    {
        UninitializedMemory,
        ClearMemory,
    }

    public struct NativeArray<T>
        where T : struct
    {
        private sealed class Storage
        {
            internal readonly int Id = ++Boundary.Identity;
            internal T[] Values;
            internal bool Disposed;
        }

        private Storage _storage;
        public int Id => _storage?.Id ?? 0;
        public bool IsCreated
        {
            get
            {
                Boundary.Record("array.created:" + Id);
                return _storage != null;
            }
        }
        public int Length
        {
            get
            {
                Boundary.Record("array.length:" + Id);
                return _storage?.Values.Length ?? 0;
            }
        }

        public NativeArray(int length, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.ClearMemory)
        {
            Boundary.Record($"array.new:{typeof(T).Name}:{length}:{allocator}:{options}");
            if (length < 0 || length > 1000000)
            {
                throw new BoundaryFailure();
            }
            _storage = new Storage { Values = new T[length] };
        }

        public T this[int index]
        {
            get => _storage.Values[index];
            set => _storage.Values[index] = value;
        }

        public static void Copy(NativeArray<T> source, NativeArray<T> destination, int length)
        {
            Boundary.Record($"array.copy:{source.Id}:{destination.Id}:{length}");
            Array.Copy(source._storage.Values, destination._storage.Values, length);
        }

        public void Dispose()
        {
            Boundary.Record("array.dispose:" + Id);
            if (_storage.Disposed)
            {
                throw new BoundaryFailure();
            }
            _storage.Disposed = true;
            _storage = null;
        }
    }
}

namespace Unity.Collections.LowLevel.Unsafe
{
    public static class UnsafeUtility
    {
        public static int SizeOf<T>()
            where T : struct
        {
            Boundary.Record("sizeof:" + typeof(T).FullName);
            return System.Runtime.CompilerServices.Unsafe.SizeOf<T>();
        }
    }
}
