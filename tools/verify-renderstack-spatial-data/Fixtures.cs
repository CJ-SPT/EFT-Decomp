// Explicit dependency fixtures for isolated SpatialData source execution.
// Native buffers, engine objects/jobs, geometry and search are boundaries, not recovered implementations.
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;

internal static class Fixture
{
    internal static readonly List<string> Calls = new();
    internal static Func<string, bool> Fail;
    internal static bool TraceBuffers;

    internal static void Hit(string operation)
    {
        Calls.Add(operation);
        if (Fail?.Invoke(operation) == true)
            throw new ApplicationException(operation);
    }

    internal static void Reset()
    {
        Calls.Clear();
        Fail = null;
        TraceBuffers = false;
    }
}

namespace Unity.Mathematics
{
    public struct float3
    {
        public float x,
            y,
            z;

        public float3(float value)
        {
            x = y = z = value;
        }

        public float3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
    }

    public struct float4
    {
        public float x,
            y,
            z,
            w;

        public float4(float value)
        {
            x = y = z = w = value;
        }

        public float4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static implicit operator float4(UnityEngine.Vector4 value) => new(value.x, value.y, value.z, value.w);
    }

    public struct float4x4
    {
        public float4 c0,
            c1,
            c2,
            c3;
    }

    public static class math
    {
        // Retained native comparison branches ignore a NaN candidate and select
        // the candidate on ties, preserving its signed-zero bits.
        private static float Min(float left, float right) => float.IsNaN(right) || left < right ? left : right;

        private static float Max(float left, float right) => float.IsNaN(right) || left > right ? left : right;

        public static float3 min(float3 left, float3 right) => new(Min(left.x, right.x), Min(left.y, right.y), Min(left.z, right.z));

        public static float3 max(float3 left, float3 right) => new(Max(left.x, right.x), Max(left.y, right.y), Max(left.z, right.z));
    }
}

namespace Unity.Burst
{
    public enum FloatMode
    {
        Default,
        Strict,
        Deterministic,
        Fast,
    }

    public enum FloatPrecision
    {
        Standard,
        High,
        Medium,
        Low,
    }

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
        public FloatMode FloatMode { get; set; }
        public FloatPrecision FloatPrecision { get; set; }
        public OptimizeFor OptimizeFor { get; set; }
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

    public struct NativeSlice<T>
        where T : struct
    {
        public NativeSlice(NativeArray<T> array, int start, int count) { }
    }

    public sealed class ReadOnlyAttribute : Attribute { }

    public sealed class WriteOnlyAttribute : Attribute { }

    public struct NativeArray<T>
        where T : struct
    {
        private sealed class Storage
        {
            internal T[] Values;
            internal bool Disposed;
        }

        private Storage _storage;
        private int _length;
        private Allocator _allocator;
        public bool IsCreated => _storage != null;
        public int Length => _length;

        public NativeArray(int length, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.ClearMemory)
        {
            Fixture.Hit($"allocate:{typeof(T).Name}:{length}:{allocator}:{options}");
            _storage = new Storage { Values = new T[length] };
            _length = length;
            _allocator = allocator;
        }

        public NativeArray(T[] values)
        {
            _storage = new Storage { Values = values };
            _length = values.Length;
            _allocator = Allocator.None;
        }

        public T this[int index]
        {
            get
            {
                if (Fixture.TraceBuffers)
                    Fixture.Hit($"read:{typeof(T).Name}:{index}");
                if (_storage?.Disposed == true)
                    throw new ObjectDisposedException(typeof(T).Name);
                return _storage.Values[index];
            }
            set
            {
                if (Fixture.TraceBuffers)
                    Fixture.Hit($"write:{typeof(T).Name}:{index}");
                if (_storage?.Disposed == true)
                    throw new ObjectDisposedException(typeof(T).Name);
                _storage.Values[index] = value;
            }
        }

        public void Dispose()
        {
            Fixture.Hit("dispose:" + typeof(T).Name);
            _storage.Disposed = true;
            _storage = null;
            _length = 0;
            _allocator = Allocator.Invalid;
        }

        internal object StorageIdentity => _storage;
    }
}

namespace Unity.Jobs
{
    public interface IJob
    {
        void Execute();
    }

    public struct JobHandle
    {
        internal Action Work;

        public void Complete()
        {
            Fixture.Hit("job.complete");
            Work?.Invoke();
            Work = null;
        }
    }

    public static class IJobExtensions
    {
        public static void Run<T>(this T job)
            where T : struct, IJob
        {
            Fixture.Hit("job.run:" + typeof(T).Name);
            job.Execute();
        }
    }
}

namespace UnityEngine
{
    public class Object
    {
        public string name;
        public bool Destroyed;

        public static implicit operator bool(Object value) => value != null && !value.Destroyed;
    }

    public struct Vector4
    {
        public float x,
            y,
            z,
            w;

        public Vector4(float value)
        {
            x = y = z = w = value;
        }

        public Vector4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }
    }

    public struct Matrix4x4
    {
        public float4x4 Value;

        public static implicit operator float4x4(Matrix4x4 value) => value.Value;

        public static implicit operator Matrix4x4(float4x4 value) => new() { Value = value };
    }

    public sealed class Transform : Object
    {
        public Matrix4x4 LocalToWorld;
        public Matrix4x4 WorldToLocal;
    }
}

namespace UnityEngine.Jobs
{
    public struct TransformAccess
    {
        internal Transform Transform;
        public Matrix4x4 localToWorldMatrix
        {
            get
            {
                Fixture.Hit("transform.local:" + Transform.name);
                return Transform.LocalToWorld;
            }
        }
        public Matrix4x4 worldToLocalMatrix
        {
            get
            {
                Fixture.Hit("transform.inverse:" + Transform.name);
                return Transform.WorldToLocal;
            }
        }
    }

    public struct TransformAccessArray
    {
        private sealed class Storage
        {
            internal int Capacity;
            internal Transform[] Transforms = Array.Empty<Transform>();
        }

        private Storage _storage;
        public bool isCreated => _storage != null;
        public int capacity
        {
            get
            {
                Fixture.Hit("transforms.capacity");
                return _storage.Capacity;
            }
        }

        public TransformAccessArray(int capacity, int desiredJobCount = -1)
        {
            Fixture.Hit("transforms.create:" + capacity);
            _storage = new Storage { Capacity = capacity };
        }

        public void SetTransforms(Transform[] transforms)
        {
            Fixture.Hit("transforms.set:" + transforms.Length);
            _storage.Transforms = transforms.ToArray();
        }

        public void Dispose()
        {
            Fixture.Hit("transforms.dispose");
            _storage = null;
        }

        internal Transform[] Values => _storage.Transforms;
    }

    public interface IJobParallelForTransform
    {
        void Execute(int index, TransformAccess transform);
    }

    public static class IJobParallelForTransformExtensions
    {
        public static Unity.Jobs.JobHandle ScheduleReadOnly<T>(
            this T job,
            TransformAccessArray transforms,
            int batchSize,
            Unity.Jobs.JobHandle dependsOn = default
        )
            where T : struct, IJobParallelForTransform
        {
            Fixture.Hit("job.schedule:" + batchSize);
            return new Unity.Jobs.JobHandle
            {
                Work = () =>
                {
                    for (int index = 0; index < transforms.Values.Length; index++)
                        job.Execute(index, new TransformAccess { Transform = transforms.Values[index] });
                },
            };
        }
    }
}

namespace RenderStackStructure.Core.Collections
{
    public sealed class FastBoundingSearch : IDisposable
    {
        public struct Aabb
        {
            public float3 Min,
                Max;
        }

        private readonly Aabb[] _bounds;
        public int Capacity { get; }
        public int Count { get; private set; }
        public Unity.Collections.NativeArray<int> Hits { get; }
        public int HitsCount { get; private set; }
        internal static FastBoundingSearch LastCreated;

        public FastBoundingSearch(
            int capacity,
            bool inverseLogic = false,
            Unity.Collections.Allocator allocator = Unity.Collections.Allocator.Persistent
        )
        {
            Fixture.Hit($"search.create:{capacity}:{inverseLogic}:{allocator}");
            Capacity = Math.Max(64, capacity);
            _bounds = new Aabb[Capacity];
            Hits = new(new int[Capacity]);
            LastCreated = this;
        }

        public void Dispose()
        {
            Fixture.Hit("search.dispose");
        }

        public void SetAll(Unity.Collections.NativeArray<Aabb> bounds)
        {
            Fixture.Hit("search.setAll:" + bounds.Length);
            for (int i = 0; i < bounds.Length; i++)
                _bounds[i] = bounds[i];
            Count = bounds.Length;
        }

        public bool Set(int index, in float3 min, in float3 max)
        {
            Fixture.Hit("search.set:" + index);
            _bounds[index] = new Aabb { Min = min, Max = max };
            Count = Math.Max(Count, index + 1);
            return true;
        }

        public Unity.Collections.NativeSlice<int> Find(float3 position)
        {
            Fixture.Hit("search.find");
            HitsCount = 0;
            var hits = Hits;
            for (int i = 0; i < Count; i++)
            {
                Aabb b = _bounds[i];
                if (
                    position.x >= b.Min.x
                    && position.x <= b.Max.x
                    && position.y >= b.Min.y
                    && position.y <= b.Max.y
                    && position.z >= b.Min.z
                    && position.z <= b.Max.z
                )
                    hits[HitsCount++] = i;
            }
            return new Unity.Collections.NativeSlice<int>(hits, 0, HitsCount);
        }
    }
}

namespace RenderStackStructure.Volumes
{
    public static class VolumePropertySet
    {
        public readonly struct Range
        {
            public readonly int Start,
                Count;

            public Range(int start, int count)
            {
                Start = start;
                Count = count;
            }
        }
    }

    public class RenderStackVolume
    {
        public Func<bool> Local;
        public virtual bool IsLocal => Local?.Invoke() ?? true;
        public IReadOnlyList<RenderStackVolumeZone> Zones { get; set; } = Array.Empty<RenderStackVolumeZone>();
        public int Priority { get; set; }
    }

    public sealed class RenderStackVolumeZone : UnityEngine.Object
    {
        private UnityEngine.Transform _transform;
        public UnityEngine.Transform transform
        {
            get
            {
                Fixture.Hit("zone.transform:" + name);
                return _transform;
            }
            set { _transform = value; }
        }
        public float BlendDistance { get; set; }
        public UnityEngine.Vector4 BottomOpacity { get; set; } = new(1f);
        public UnityEngine.Vector4 TopOpacity { get; set; } = new(1f);
        public byte AllOpaque =>
            BottomOpacity.x == 1f
            && BottomOpacity.y == 1f
            && BottomOpacity.z == 1f
            && BottomOpacity.w == 1f
            && TopOpacity.x == 1f
            && TopOpacity.y == 1f
            && TopOpacity.z == 1f
            && TopOpacity.w == 1f
                ? (byte)1
                : (byte)0;
        private Action<RenderStackVolumeZone> _blend;
        private Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> _geometry;
        internal event Action<RenderStackVolumeZone> BlendChanged
        {
            add
            {
                Fixture.Hit("zone.blend.add:" + name);
                _blend += value;
            }
            remove
            {
                Fixture.Hit("zone.blend.remove:" + name);
                _blend -= value;
            }
        }
        internal event Action<RenderStackVolumeZone, VolumeZoneGeometry.Data> GeometryChanged
        {
            add
            {
                Fixture.Hit("zone.geometry.add:" + name);
                _geometry += value;
            }
            remove
            {
                Fixture.Hit("zone.geometry.remove:" + name);
                _geometry -= value;
            }
        }

        internal void RaiseBlend() => _blend?.Invoke(this);

        internal void RaiseGeometry(VolumeZoneGeometry.Data data) => _geometry?.Invoke(this, data);

        internal int BlendSubscriptions => _blend?.GetInvocationList().Length ?? 0;
        internal int GeometrySubscriptions => _geometry?.GetInvocationList().Length ?? 0;
    }

    internal static class VolumeZoneGeometry
    {
        public enum Error : byte
        {
            None,
            DegenerateTransform,
            ShearedTransform,
        }

        public readonly struct Data
        {
            public readonly float4x4 WorldToLocal;
            public readonly float3 Min,
                Max,
                Scale;
            public readonly float WorldVolume,
                InvBlendDistanceSq;
            public readonly float4 BottomOpacity,
                TopOpacity;
            public readonly byte AllOpaque;

            public Data(
                float4x4 inverse,
                float3 min,
                float3 max,
                float3 scale,
                float volume,
                float invBlend,
                float4 bottom,
                float4 top,
                byte opaque
            )
            {
                WorldToLocal = inverse;
                Min = min;
                Max = max;
                Scale = scale;
                WorldVolume = volume;
                InvBlendDistanceSq = invBlend;
                BottomOpacity = bottom;
                TopOpacity = top;
                AllOpaque = opaque;
            }
        }

        internal delegate bool Factory(
            float4x4 local,
            float4x4 inverse,
            float blend,
            float4 bottom,
            float4 top,
            out Data data,
            out Error error
        );
        internal static Factory Create;

        public static bool TryCreate(
            float4x4 local,
            float4x4 inverse,
            float blend,
            float4 bottom,
            float4 top,
            out Data data,
            out Error error
        )
        {
            Fixture.Hit("geometry.create:" + local.c3.x);
            return Create(local, inverse, blend, bottom, top, out data, out error);
        }

        public static string Message(Error error)
        {
            Fixture.Hit("geometry.message:" + (byte)error);
            return error == Error.DegenerateTransform ? "a degenerate transform"
                : error == Error.ShearedTransform ? "a sheared transform"
                : "invalid data";
        }
    }
}
