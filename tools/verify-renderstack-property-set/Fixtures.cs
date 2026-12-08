// Explicit Unity math/data, engine and native-container fixtures for actual source checks.
// Original engine and client code are not executed.
using System;
using System.Collections.Generic;

namespace UnityEngine
{
    internal sealed class SerializeField : Attribute { }

    public struct Vector2
    {
        public float x,
            y;

        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }

    public struct Color
    {
        public float r,
            g,
            b,
            a;

        public Color(float r, float g, float b, float a)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }
    }

    public struct Vector4
    {
        public float x,
            y,
            z,
            w;

        public Vector4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static Vector4 operator +(Vector4 a, Vector4 b)
        {
            return new Vector4(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);
        }

        public static Vector4 operator *(Vector4 value, float scalar)
        {
            return new Vector4(value.x * scalar, value.y * scalar, value.z * scalar, value.w * scalar);
        }

        public static Vector4 LerpUnclamped(Vector4 a, Vector4 b, float t)
        {
            return new Vector4(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t, a.w + (b.w - a.w) * t);
        }
    }
}

namespace UnityEngine.Animations
{
    internal sealed class NotKeyableAttribute : Attribute { }
}

namespace UnityEngine
{
    public static class Mathf
    {
        // Matches retained native subtraction, floor, clamp and strict >180 branch.
        public static float DeltaAngle(float current, float target)
        {
            float delta = Repeat(target - current, 360f);
            return delta > 180f ? delta - 360f : delta;
        }

        public static float Repeat(float value, float length)
        {
            float repeated = value - MathF.Floor(value / length) * length;
            if (repeated < 0f)
                return 0f;
            if (repeated > length)
                return length;
            return repeated;
        }
    }
}

namespace UnityEngine
{
    public interface ISerializationCallbackReceiver
    {
        void OnBeforeSerialize();
        void OnAfterDeserialize();
    }

    public class Object
    {
        public string name;
        internal bool Destroyed;

        public static implicit operator bool(Object value) => value != null && !value.Destroyed;
    }
}

namespace RenderStackStructure.Core
{
    public interface IImageEffect { }

    public interface IFeatureRenderer { }

    public interface IFeature { }

    public sealed class CameraRenderer
    {
        public T GetImageEffect<T>()
            where T : class, IImageEffect => null;

        public T GetFeatureRenderer<T>()
            where T : class, IFeatureRenderer => null;
    }

    public sealed class RenderStack
    {
        public RenderStackStructure.Data.Profile Profile = new RenderStackStructure.Data.Profile();
        public readonly List<CameraRenderer> Renderers = new List<CameraRenderer>();

        public T GetFeature<T>()
            where T : class, IFeature => null;
    }
}

namespace RenderStackStructure.Data
{
    public sealed class Profile
    {
        public readonly List<ImageEffectProfileBase> ImageEffects = new List<ImageEffectProfileBase>();
    }

    public sealed class ImageEffectProfileBase
    {
        public Type EffectType;
    }
}

namespace RenderStackStructure.Volumes
{
    // Volume/spatial sources are separate recovery scopes. These fixtures retain
    // the Properties and Unity object truthiness boundary used by PropertySet.
    public class RenderStackVolume : UnityEngine.Object
    {
        public IReadOnlyList<RenderStackVolumeProperty> Properties;
        public virtual bool IsLocal => true;
    }

    public sealed class RenderStackPlayerVolume : RenderStackVolume
    {
        public override bool IsLocal => false;
    }

    internal sealed class VolumeBlendQuery
    {
        public struct BlendData
        {
            public int PropertyIndex;
            public int StateIndex;
            public uint SetMask;
            public uint AddMask;
            public float Opacity;
        }
    }
}

namespace Unity.Collections
{
    // Explicit managed container fixtures provide shared views, lengths and
    // mutation logging; they do not implement Unity native allocation/safety.
    public enum Allocator
    {
        Invalid,
        None,
        Temp,
        TempJob,
        Persistent,
    }

    internal sealed class Storage<T>
        where T : struct
    {
        internal readonly List<T> Values = new List<T>();
        internal bool Disposed;
    }

    public struct NativeArray<T>
        where T : struct
    {
        private readonly Storage<T> storage;
        private readonly int length;

        internal NativeArray(Storage<T> storage, int length)
        {
            this.storage = storage;
            this.length = length;
        }

        public int Length => length;
        public T this[int index]
        {
            get => storage.Values[index];
            set => storage.Values[index] = value;
        }
    }

    public struct NativeList<T>
        where T : struct
    {
        private Storage<T> storage;

        public NativeList(Allocator allocator)
        {
            if (allocator != Allocator.Persistent)
                throw new InvalidOperationException("Unexpected fixture allocator");
            storage = new Storage<T>();
        }

        public bool IsCreated => storage != null && !storage.Disposed;
        public int Length => storage.Values.Count;
        public T this[int index]
        {
            get => storage.Values[index];
            set => storage.Values[index] = value;
        }

        public void Add(T value) => storage.Values.Add(value);

        public void ResizeUninitialized(int length)
        {
            if (length < storage.Values.Count)
                storage.Values.RemoveRange(length, storage.Values.Count - length);
            while (storage.Values.Count < length)
                storage.Values.Add(default);
        }

        public NativeArray<T> AsArray() => new NativeArray<T>(storage, storage.Values.Count);

        public void Dispose()
        {
            storage.Disposed = true;
        }
    }
}
