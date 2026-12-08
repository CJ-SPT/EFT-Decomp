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
