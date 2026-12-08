// Explicit SDK/image-context recording boundaries. No original engine/native/GPU execution.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

internal static class ColorBoundary
{
    internal static readonly Dictionary<string, int> Ids = new();
    internal static readonly List<(string Name, object[] Arguments)> Calls = new();
    internal static readonly List<Texture2D> Textures2D = new();
    internal static readonly List<Texture3D> Textures3D = new();
    internal static readonly List<Material> Materials = new();
    internal static readonly List<AnimationCurve> Curves = new();

    internal static int Id(string name)
    {
        if (!Ids.TryGetValue(name, out int id))
            Ids[name] = id = 100 + Ids.Count;
        return id;
    }

    internal static void Hit(string name, params object[] arguments)
    {
        Boundary.Hit("color:" + name);
        Calls.Add((name, arguments));
    }

    internal static void Reset()
    {
        Boundary.Reset();
        Calls.Clear();
        RenderUtilsBoundary.Calls.Clear();
    }
}

namespace UnityEngine
{
    public class ScriptableObject : Object
    {
        public ScriptableObject() => ColorBoundary.Hit("scriptable.ctor", this);
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class RangeAttribute : Attribute
    {
        public RangeAttribute(float min, float max) { }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class MinAttribute : Attribute
    {
        public MinAttribute(float min) { }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CreateAssetMenuAttribute : Attribute
    {
        public string menuName { get; set; }
    }

    public enum TextureFormat
    {
        ARGB32 = 5,
    }

    public enum TextureWrapMode
    {
        Repeat = 0,
        Clamp = 1,
    }

    public partial struct Color
    {
        public Color(float r, float g, float b, float a = 1f)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }
    }

    public partial class Texture
    {
        private TextureWrapMode wrap;
        public TextureWrapMode wrapMode
        {
            get => wrap;
            set
            {
                ColorBoundary.Hit("texture.wrap", this, value);
                wrap = value;
            }
        }
    }

    public class Texture2D : Texture
    {
        public Color[] Pixels;
        public Color[] Uploaded;
        public readonly TextureFormat Format;
        public readonly bool Mips,
            Linear;

        public Texture2D(int width, int height, TextureFormat format, bool mipChain, bool linear)
        {
            Width = width;
            Height = height;
            Format = format;
            Mips = mipChain;
            Linear = linear;
            ColorBoundary.Textures2D.Add(this);
            ColorBoundary.Hit("texture2d.ctor", this, width, height, format, mipChain, linear);
        }

        public Color[] GetPixels()
        {
            ColorBoundary.Hit("texture2d.getpixels", this);
            return Pixels;
        }

        public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors, int miplevel)
        {
            ColorBoundary.Hit("texture2d.setpixels", this, x, y, blockWidth, blockHeight, colors, miplevel);
            Uploaded = (Color[])colors.Clone();
        }

        public void Apply(bool updateMipmaps, bool makeNoLongerReadable) =>
            ColorBoundary.Hit("texture2d.apply", this, updateMipmaps, makeNoLongerReadable);
    }

    public class Texture3D : Texture
    {
        public readonly int Depth;
        public readonly TextureFormat Format;
        public readonly bool Mips;
        public Color[] Uploaded;

        public Texture3D(int width, int height, int depth, TextureFormat textureFormat, bool mipChain)
        {
            Width = width;
            Height = height;
            Depth = depth;
            Format = textureFormat;
            Mips = mipChain;
            ColorBoundary.Textures3D.Add(this);
            ColorBoundary.Hit("texture3d.ctor", this, width, height, depth, textureFormat, mipChain);
        }

        public void SetPixels(Color[] colors)
        {
            ColorBoundary.Hit("texture3d.setpixels", this, colors);
            Uploaded = (Color[])colors.Clone();
        }

        public void Apply(bool updateMipmaps, bool makeNoLongerReadable) =>
            ColorBoundary.Hit("texture3d.apply", this, updateMipmaps, makeNoLongerReadable);
    }

    public class AnimationCurve
    {
        public Func<float, float> Sampling;
        public string Label;

        public AnimationCurve(Func<float, float> sampling, string label = "curve")
        {
            Sampling = sampling;
            Label = label;
        }

        public float Evaluate(float time)
        {
            ColorBoundary.Hit("curve.evaluate", this, time);
            return Sampling(time);
        }

        public static AnimationCurve Linear(float timeStart, float valueStart, float timeEnd, float valueEnd)
        {
            AnimationCurve curve = new(t => valueStart + (valueEnd - valueStart) * ((t - timeStart) / (timeEnd - timeStart)));
            ColorBoundary.Curves.Add(curve);
            ColorBoundary.Hit("curve.linear", curve, timeStart, valueStart, timeEnd, valueEnd);
            return curve;
        }
    }

    public static partial class Mathf
    {
        public static float Clamp01(float value) =>
            value < 0f ? 0f
            : value > 1f ? 1f
            : value;

        public static float Clamp(float value, float min, float max) =>
            value < min ? min
            : value > max ? max
            : value;

        public static float Sqrt(float value) => (float)Math.Sqrt(value);

        public static int FloorToInt(float value)
        {
            double floor = Math.Floor((double)value);
            return double.IsNaN(floor) || floor >= 2147483648d || floor < int.MinValue ? int.MinValue : (int)floor;
        }
    }

    public sealed partial class Material
    {
        public readonly Shader Shader;

        public Material(Shader shader)
        {
            Shader = shader;
            ColorBoundary.Materials.Add(this);
            ColorBoundary.Hit("material.ctor", this, shader);
        }

        public void SetFloat(int nameID, float value) => ColorBoundary.Hit("material.float", this, nameID, value);

        public void SetVector(int nameID, Vector4 value) => ColorBoundary.Hit("material.vector", this, nameID, value);

        public void SetTexture(int nameID, Texture value) => ColorBoundary.Hit("material.texture", this, nameID, value);
    }

    public static class Debug
    {
        public static void LogWarning(object value) => ColorBoundary.Hit("debug.warning", value);
    }
}

namespace UnityEngine.Rendering
{
    public sealed partial class CommandBuffer
    {
        public void Blit(Texture source, RenderTargetIdentifier dest, Material mat) =>
            ColorBoundary.Hit("command.blit", this, source, dest, mat);
    }
}

namespace RenderStackStructure.Data
{
    public sealed class CameraPurpose { }
}

namespace RenderStackStructure.Core
{
    public sealed class ImageEffectContext
    {
        public CommandBuffer CommandBuffer { get; set; }
        public RenderTexture Source { get; set; }
        public RenderTexture Destination { get; set; }
    }
}
