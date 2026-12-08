// Recording boundaries only. No Unity native/client code or GPU commands execute.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal static class Boundary
{
    internal static readonly List<string> Calls = new();
    internal static Action<string> Callback;
    internal static readonly List<UnityEngine.GraphicsBuffer> Created = new();

    internal static void Hit(string call)
    {
        Calls.Add(call);
        Callback?.Invoke(call);
    }

    internal static void Reset()
    {
        Calls.Clear();
        Callback = null;
    }
}

namespace Unity.Collections
{
    public readonly partial struct NativeArray<T>
        where T : struct
    {
        private readonly T[] values;

        public NativeArray(T[] values)
        {
            this.values = values;
        }

        public bool IsCreated => values != null;
        public int Length => values?.Length ?? 0;
        public T this[int index]
        {
            get => values[index];
            set => values[index] = value;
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
            Boundary.Hit("sizeof:" + typeof(T).Name);
            return System.Runtime.CompilerServices.Unsafe.SizeOf<T>();
        }
    }
}

namespace UnityEngine
{
    public class Object
    {
        public string Label = "object";
        public bool Destroyed;

        public static implicit operator bool(Object o) => o is not null && !o.Destroyed;

        public static bool operator ==(Object a, Object b)
        {
            if (ReferenceEquals(a, null))
                return ReferenceEquals(b, null) || b.Destroyed;
            if (ReferenceEquals(b, null))
                return a.Destroyed;
            return ReferenceEquals(a, b);
        }

        public static bool operator !=(Object a, Object b) => !(a == b);

        private string objectName;
        public string name
        {
            get
            {
                Boundary.Hit("name.get");
                return objectName;
            }
            set
            {
                Boundary.Hit("name.set:" + value);
                objectName = value;
            }
        }

        public static void Destroy(Object obj, float delay = 0f)
        {
            Boundary.Hit("destroy:" + obj.Label + ":" + delay);
            obj.Destroyed = true;
        }

        public static void DestroyImmediate(Object obj, bool allowDestroyingAssets = false)
        {
            Boundary.Hit("destroy.immediate:" + obj.Label + ":" + allowDestroyingAssets);
            obj.Destroyed = true;
        }

        public override bool Equals(object obj) => ReferenceEquals(this, obj);

        public override int GetHashCode() => RuntimeHelpers.GetHashCode(this);
    }

    public sealed class GraphicsBuffer : IDisposable
    {
        [Flags]
        public enum Target
        {
            Constant = 512,
        }

        [Flags]
        public enum UsageFlags
        {
            None = 0,
            LockBufferForWrite = 1,
        }

        public readonly Target BufferTarget;
        public readonly int Count;
        public UsageFlags Flags;
        public int Stride;
        public bool Disposed;
        public Array LastUpload;
        private Array nativeView;
        private string bufferName;

        public GraphicsBuffer(Target target, UsageFlags flags, int count, int stride)
        {
            BufferTarget = target;
            Flags = flags;
            Count = count;
            Stride = stride;
            Boundary.Created.Add(this);
            Boundary.Hit($"buffer.ctor:{(int)target}:{(int)flags}:{count}:{stride}");
        }

        public string name
        {
            set
            {
                Boundary.Hit("buffer.name:" + value);
                bufferName = value;
            }
        }
        public string RecordedName => bufferName;
        public UsageFlags usageFlags
        {
            get
            {
                Boundary.Hit("buffer.usage");
                return Flags;
            }
        }
        public int stride
        {
            get
            {
                Boundary.Hit("buffer.stride");
                return Stride;
            }
        }

        public void SetData(Array values)
        {
            Boundary.Hit("buffer.data");
            LastUpload = (Array)values.Clone();
        }

        public Unity.Collections.NativeArray<T> LockBufferForWrite<T>(int start, int count)
            where T : struct
        {
            Boundary.Hit($"buffer.lock:{start}:{count}");
            nativeView ??= new T[count];
            return new Unity.Collections.NativeArray<T>((T[])nativeView);
        }

        public void UnlockBufferAfterWrite<T>(int count)
            where T : struct => Boundary.Hit("buffer.unlock:" + count);

        public void Dispose()
        {
            Boundary.Hit("buffer.dispose");
            Disposed = true;
        }
    }

    public sealed partial class Material : Object
    {
        public void SetConstantBuffer(int id, GraphicsBuffer buffer, int offset, int size) =>
            Boundary.Hit($"material:{Label}:{id}:{(buffer is null ? "null" : "live")}:{offset}:{size}");
    }

    public sealed class ComputeShader : Object
    {
        public void SetConstantBuffer(int id, GraphicsBuffer buffer, int offset, int size)
        {
            Boundary.Hit($"compute:{Label}:{id}:{(buffer is null ? "null" : "live")}:{offset}:{size}");
            // This exact null-buffer guard is retained in the original registered Unity wrapper.
            if (buffer is null)
                throw new ArgumentNullException("buffer");
        }
    }

    public sealed partial class MaterialPropertyBlock
    {
        public void SetConstantBuffer(int id, GraphicsBuffer buffer, int offset, int size) =>
            Boundary.Hit($"block:{id}:{(buffer is null ? "null" : "live")}:{offset}:{size}");
    }

    public static class Shader
    {
        public static int PropertyToID(string name)
        {
            Boundary.Hit("property.id:" + name);
            return 71;
        }

        public static void SetGlobalConstantBuffer(int id, GraphicsBuffer buffer, int offset, int size) =>
            Boundary.Hit($"global:{id}:{(buffer is null ? "null" : "live")}:{offset}:{size}");
    }
}

namespace UnityEngine.Rendering
{
    public sealed partial class CommandBuffer
    {
        public void SetGlobalConstantBuffer(UnityEngine.GraphicsBuffer buffer, int id, int offset, int size) =>
            Boundary.Hit($"command.global:{id}:{(buffer is null ? "null" : "live")}:{offset}:{size}");

        public void SetComputeConstantBufferParam(
            UnityEngine.ComputeShader shader,
            int id,
            UnityEngine.GraphicsBuffer buffer,
            int offset,
            int size
        )
        {
            if (shader is null)
                throw new ArgumentNullException("computeShader");
            Boundary.Hit($"command.compute:{shader.Label}:{id}:{(buffer is null ? "null" : "live")}:{offset}:{size}");
        }
    }
}
