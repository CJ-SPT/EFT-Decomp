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

namespace RenderStackStructure.Core
{
    public sealed class RenderStack { }
}

namespace RenderStackStructure.Volumes
{
    public sealed class RenderStackVolumeProperty
    {
        internal VolumeParameter[] Values;
        internal VolumeParameter[] Parameters => Values;
    }
}
