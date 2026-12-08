// Explicit external recording boundaries; actual game sources are linked directly.
using System;
using System.Collections.Generic;

namespace JetBrains.Annotations
{
    [AttributeUsage(AttributeTargets.All)]
    public sealed class CanBeNullAttribute : Attribute { }
}

namespace UnityEngine
{
    public enum HideFlags
    {
        None = 0,
        HideAndDontSave = 61,
    }

    public partial class Object
    {
        private HideFlags hide;
        public HideFlags hideFlags
        {
            get => hide;
            set
            {
                ColorBoundary.Hit("object.hide", this, value);
                hide = value;
            }
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class HeaderAttribute : Attribute
    {
        public HeaderAttribute(string header) { }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TooltipAttribute : Attribute
    {
        public TooltipAttribute(string tooltip) { }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class ColorUsageAttribute : Attribute
    {
        public ColorUsageAttribute(bool showAlpha, bool hdr) { }
    }

    public abstract class PropertyAttribute : Attribute
    {
        public int order { get; set; }
        public bool applyToCollection { get; private set; }

        protected PropertyAttribute()
        {
            applyToCollection = false;
            ColorBoundary.Hit("propertyattribute.ctor", this);
        }
    }

    public partial struct Color : IEquatable<Color>
    {
        public static Color white => new(1f, 1f, 1f, 1f);

        public bool Equals(Color other) => r.Equals(other.r) && g.Equals(other.g) && b.Equals(other.b) && a.Equals(other.a);
    }

    public partial struct Vector4 : IEquatable<Vector4>
    {
        public static Vector4 zero => default;

        public bool Equals(Vector4 other) => x == other.x && y == other.y && z == other.z && w == other.w;

        public override bool Equals(object other) => other is Vector4 vector && Equals(vector);

        public override int GetHashCode() => HashCode.Combine(x, y, z, w);

        public static bool operator ==(Vector4 a, Vector4 b)
        {
            float dx = a.x - b.x,
                dy = a.y - b.y,
                dz = a.z - b.z,
                dw = a.w - b.w;
            return dx * dx + dy * dy + dz * dz + dw * dw < 9.99999944E-11f;
        }

        public static bool operator !=(Vector4 a, Vector4 b) => !(a == b);
    }

    public static partial class Mathf
    {
        public static bool Approximately(float a, float b) =>
            MathF.Abs(b - a) < Max(0.000001f * Max(MathF.Abs(a), MathF.Abs(b)), float.Epsilon * 8f);
    }

    public enum WeightedMode
    {
        None = 0,
        In = 1,
        Out = 2,
        Both = 3,
    }

    public struct Keyframe
    {
        public float time { get; set; }
        public float value { get; set; }
        public float inTangent { get; set; }
        public float outTangent { get; set; }
        public float inWeight { get; set; }
        public float outWeight { get; set; }
        public WeightedMode weightedMode { get; set; }

        public Keyframe(float time, float value)
        {
            this.time = time;
            this.value = value;
            inTangent = outTangent = inWeight = outWeight = 0f;
            weightedMode = WeightedMode.None;
        }
    }

    public partial class AnimationCurve
    {
        public Keyframe[] Keys = Array.Empty<Keyframe>();
        public int length
        {
            get
            {
                ColorBoundary.Hit("curve.length", this);
                return Keys.Length;
            }
        }
        public Keyframe this[int index]
        {
            get
            {
                ColorBoundary.Hit("curve.key", this, index);
                return Keys[index];
            }
        }
    }

    public partial class Texture2D
    {
        public Texture2D(int width, int height, TextureFormat format, int mipCount, bool linear)
        {
            Width = width;
            Height = height;
            Format = format;
            Mips = mipCount != 1;
            Linear = linear;
            ColorBoundary.Textures2D.Add(this);
            ColorBoundary.Hit("texture2d.ctor.intmip", this, width, height, format, mipCount, linear);
        }
    }

    public sealed partial class MaterialPropertyBlock
    {
        public readonly Dictionary<int, object> Values = new();

        public MaterialPropertyBlock() => ColorBoundary.Hit("block.ctor", this);

        public void Clear()
        {
            ColorBoundary.Hit("block.clear", this);
            Values.Clear();
        }

        public void SetFloat(int nameID, float value)
        {
            ColorBoundary.Hit("block.float", this, nameID, value);
            Values[nameID] = value;
        }

        public void SetVector(int nameID, Vector4 value)
        {
            ColorBoundary.Hit("block.vector", this, nameID, value);
            Values[nameID] = value;
        }

        public void SetColor(int nameID, Color value)
        {
            ColorBoundary.Hit("block.color", this, nameID, value);
            Values[nameID] = value;
        }
    }
}

namespace UnityEngine.Rendering
{
    public readonly partial struct RenderTargetIdentifier
    {
        public static implicit operator RenderTargetIdentifier(UnityEngine.Texture texture) => new(texture);
    }
}
