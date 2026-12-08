// Explicit Unity math/data and property/stack fixtures for actual source checks.
// Original engine and client code are not executed.
using System;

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
        public static float Clamp01(float value) =>
            value < 0f ? 0f
            : value > 1f ? 1f
            : value;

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

// Boundary fixtures record only the selected rendering registry/profile APIs.
namespace UnityEngine
{
    public interface ISerializationCallbackReceiver
    {
        void OnBeforeSerialize();
        void OnAfterDeserialize();
    }
}

namespace RenderStackStructure.Core
{
    public interface IFeature { }

    public interface IFeatureRenderer { }

    public interface IImageEffect { }

    public sealed class RenderStack
    {
        public RenderStackStructure.Data.Profile Profile { get; set; }
        public System.Collections.Generic.IReadOnlyList<CameraRenderer> Renderers { get; set; } = System.Array.Empty<CameraRenderer>();
        public Func<Type, object> FindFeature;

        public T GetFeature<T>()
            where T : class, IFeature => (T)FindFeature(typeof(T));
    }

    public sealed class CameraRenderer
    {
        public Func<Type, object> ImageEffect;
        public Func<Type, object> FeatureRenderer;

        public T GetImageEffect<T>()
            where T : class, IImageEffect => (T)ImageEffect(typeof(T));

        public T GetFeatureRenderer<T>()
            where T : class, IFeatureRenderer => (T)FeatureRenderer(typeof(T));
    }
}

namespace RenderStackStructure.Data
{
    public abstract class ImageEffectProfileBase
    {
        public abstract Type EffectType { get; }
    }

    public sealed class Profile
    {
        public Func<System.Collections.Generic.IEnumerable<ImageEffectProfileBase>> Read;
        public System.Collections.Generic.IEnumerable<ImageEffectProfileBase> ImageEffects => Read();
    }
}

// Controllable engine, scene discovery and volume-registration boundaries.
namespace UnityEngine
{
    internal sealed class SerializeReference : Attribute { }

    internal sealed class ExecuteAlways : Attribute { }

    internal sealed class DisallowMultipleComponent : Attribute { }

    internal sealed class DefaultExecutionOrder : Attribute
    {
        public DefaultExecutionOrder(int order) { }
    }

    internal sealed class AddComponentMenu : Attribute
    {
        public AddComponentMenu(string menu) { }
    }

    public enum FindObjectsInactive
    {
        Exclude,
        Include,
    }

    public enum FindObjectsSortMode
    {
        None,
        InstanceID,
    }

    public class Object
    {
        public bool Destroyed;
        public string ObjectName;
        public Func<string> ReadName;
        public string name
        {
            get => ReadName != null ? ReadName() : ObjectName;
            set => ObjectName = value;
        }

        public static implicit operator bool(Object value) => !ReferenceEquals(value, null) && !value.Destroyed;

        public static Array Found;
        public static FindObjectsInactive LastInactive;
        public static FindObjectsSortMode LastSort;

        public static T[] FindObjectsByType<T>(FindObjectsInactive inactive, FindObjectsSortMode sort)
        {
            LastInactive = inactive;
            LastSort = sort;
            return (T[])Found;
        }
    }

    public class Component : Object
    {
        public Array Children = Array.Empty<RenderStackStructure.Volumes.RenderStackVolumeZone>();
        public Func<Type, Array> FindChildren;

        public T[] GetComponentsInChildren<T>() => (T[])(FindChildren != null ? FindChildren(typeof(T)) : Children);
    }

    public class Behaviour : Component
    {
        public bool Active = true;
        public Func<bool> ReadActive;
        public bool isActiveAndEnabled => ReadActive != null ? ReadActive() : Active;
    }

    public class MonoBehaviour : Behaviour
    {
        public static Action<MonoBehaviour> Constructing;

        public MonoBehaviour()
        {
            Constructing?.Invoke(this);
        }
    }
}

namespace RenderStackStructure.Core
{
    public static class RenderStackInstance
    {
        public static RenderStackStructure.Volumes.RenderStackVolumeSystem VolumeSystem;
    }
}

namespace RenderStackStructure.Volumes
{
    public sealed class RenderStackVolumeSystem
    {
        public Action<RenderStackVolume> Adding;
        public Action<RenderStackVolume> Removing;

        internal void Add(RenderStackVolume volume) => Adding?.Invoke(volume);

        internal void Remove(RenderStackVolume volume) => Removing?.Invoke(volume);
    }

    public sealed class RenderStackVolumeZone : UnityEngine.Object
    {
        public Func<RenderStackVolume, RenderStackVolume> Finding;
        public Action<RenderStackVolume> Binding;

        public void Bind(RenderStackVolume excluded) => BindTo(FindVolume(excluded));

        private RenderStackVolume FindVolume(RenderStackVolume excluded) => Finding?.Invoke(excluded);

        private void BindTo(RenderStackVolume volume) => Binding?.Invoke(volume);
    }
}
