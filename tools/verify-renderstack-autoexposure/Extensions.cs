// Explicit engine/FeatureContext boundaries. No curve interpolation, shader or native code executes.
using System;
using System.Collections.Generic;
using System.Linq;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

internal static class IntegrationBoundary
{
    internal static readonly Dictionary<string, int> Ids = new();
    internal static readonly List<(string Operation, object[] Arguments)> Calls = new();
    internal static Func<AnimationCurve, float, float> Evaluate = (_, value) => value;
    internal static bool SupportRGHalf = true;
    internal static Action<string, object[]> Visiting;

    internal static int Id(string name)
    {
        if (!Ids.TryGetValue(name, out int result))
            Ids.Add(name, result = 100 + Ids.Count);
        return result;
    }

    internal static void Hit(string operation, params object[] arguments)
    {
        Visiting?.Invoke(operation, arguments);
        Boundary.Hit("autoexposure:" + operation);
        Calls.Add((operation, arguments));
    }
}

namespace UnityEngine
{
    public partial class Object
    {
        public HideFlags hideFlags
        {
            set => IntegrationBoundary.Hit("object.hideflags", this, value);
        }
    }

    [Flags]
    public enum HideFlags
    {
        DontSave = 52,
        HideAndDontSave = 61,
    }

    public enum TextureFormat
    {
        ARGB32 = 5,
    }

    public enum RenderTextureReadWrite
    {
        Default = 0,
    }

    public partial class Texture
    {
        public TextureWrapMode wrapMode
        {
            set => IntegrationBoundary.Hit("texture.wrap", this, value);
        }
    }

    public enum TextureWrapMode
    {
        Repeat = 0,
        Clamp = 1,
    }

    public sealed partial class Material
    {
        public readonly Shader Shader;

        public void SetFloat(int id, float value) => IntegrationBoundary.Hit("material.float", this, id, value);

        public void SetTexture(int id, Texture value) => IntegrationBoundary.Hit("material.texture", this, id, value);

        public Material(Shader shader)
        {
            IntegrationBoundary.Hit("material.ctor", this, shader);
            Shader = shader;
        }

        public void SetVector(int id, Vector4 value) => IntegrationBoundary.Hit("material.vector", this, id, value);
    }

    public class ScriptableObject : Object
    {
        public ScriptableObject() => IntegrationBoundary.Hit("scriptable.ctor", this);
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CreateAssetMenuAttribute : Attribute
    {
        public string menuName { get; set; }
    }

    public struct Keyframe
    {
        public float time,
            value;

        public Keyframe(float time, float value)
        {
            this.time = time;
            this.value = value;
        }
    }

    public sealed class AnimationCurve
    {
        public Keyframe[] StoredKeys;

        public AnimationCurve(params Keyframe[] keys)
        {
            IntegrationBoundary.Hit("curve.ctor", this, keys);
            StoredKeys = keys.ToArray();
        }

        public Keyframe[] keys
        {
            get
            {
                IntegrationBoundary.Hit("curve.keys", this);
                return StoredKeys.ToArray();
            }
        }
        public int length
        {
            get
            {
                IntegrationBoundary.Hit("curve.length", this);
                return StoredKeys.Length;
            }
        }
        public Keyframe this[int index]
        {
            get
            {
                IntegrationBoundary.Hit("curve.key", this, index);
                return StoredKeys[index];
            }
        }

        public float Evaluate(float time)
        {
            IntegrationBoundary.Hit("curve.evaluate", this, time);
            return IntegrationBoundary.Evaluate(this, time);
        }
    }

    public sealed class Texture2D : Texture
    {
        public readonly List<(int X, int Y, Color Color)> Pixels = new();

        public Texture2D(int width, int height, TextureFormat textureFormat, int mipCount, bool linear)
        {
            Width = width;
            Height = height;
            IntegrationBoundary.Hit("texture2d.ctor", this, width, height, textureFormat, mipCount, linear);
        }

        public void SetPixel(int x, int y, Color color)
        {
            IntegrationBoundary.Hit("texture2d.pixel", this, x, y, color);
            Pixels.Add((x, y, color));
        }

        public void Apply(bool updateMipmaps, bool makeNoLongerReadable) =>
            IntegrationBoundary.Hit("texture2d.apply", this, updateMipmaps, makeNoLongerReadable);
    }

    public partial struct Color
    {
        public Color(float r, float g, float b, float a)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }
    }

    public static partial class Mathf
    {
        public static float Clamp(float value, float min, float max) =>
            value < min ? min
            : value > max ? max
            : value;

        public static float Abs(float value) => BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(value) & int.MaxValue);

        public static int Clamp(int value, int min, int max) =>
            value < min ? min
            : value > max ? max
            : value;

        public static readonly float Epsilon = float.Epsilon;

        public static float Clamp01(float value) =>
            value < 0f ? 0f
            : value > 1f ? 1f
            : value;

        public static float Exp(float value) => (float)Math.Exp(value);

        public static float Log(float value, float p) => (float)(Math.Log(value) / Math.Log(p));

        public static int FloorToInt(float value)
        {
            double result = Math.Floor((double)value);
            return double.IsNaN(result) || result >= 2147483648d || result < int.MinValue ? int.MinValue : (int)result;
        }
    }

    public partial struct Vector2
    {
        public bool Equals(Vector2 other) => x == other.x && y == other.y;
    }

    public partial struct RenderTextureDescriptor
    {
        public RenderTextureDescriptor(int width, int height, RenderTextureFormat format, int depth)
        {
            this.width = width;
            this.height = height;
            this.colorFormat = format;
            this.depthBufferBits = depth;
            IntegrationBoundary.Hit("descriptor.ctor", width, height, format, depth);
        }
    }

    public sealed partial class RenderTexture
    {
        public bool autoGenerateMips
        {
            set => IntegrationBoundary.Hit("texture.automips", this, value);
        }
    }

    public static partial class Time
    {
        public static float Delta = 0.1f;
        public static float deltaTime
        {
            get
            {
                IntegrationBoundary.Hit("time.delta");
                return Delta;
            }
        }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class HeaderAttribute : Attribute
    {
        public HeaderAttribute(string header) { }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class RangeAttribute : Attribute
    {
        public RangeAttribute(float min, float max) { }
    }

    public static class SystemInfo
    {
        public static bool SupportsRenderTextureFormat(RenderTextureFormat format)
        {
            IntegrationBoundary.Hit("system.format", format);
            return IntegrationBoundary.SupportRGHalf;
        }
    }
}

namespace UnityEngine.Rendering
{
    public readonly partial struct RenderTargetIdentifier
    {
        public RenderTargetIdentifier(int id)
        {
            Texture = null;
            Id = id;
            Builtin = false;
        }

        public static implicit operator RenderTargetIdentifier(int id) => new(id);

        public static implicit operator RenderTargetIdentifier(Texture texture) => new(texture);
    }

    public sealed partial class CommandBuffer
    {
        public void SetGlobalFloat(int id, float value) => IntegrationBoundary.Hit("command.float", this, id, value);

        public void SetGlobalVector(int id, Vector4 value) => IntegrationBoundary.Hit("command.vector", this, id, value);

        public void GetTemporaryRT(
            int id,
            int width,
            int height,
            int depth,
            FilterMode filter,
            RenderTextureFormat format,
            RenderTextureReadWrite readWrite,
            int antiAliasing,
            bool randomWrite
        ) =>
            IntegrationBoundary.Hit(
                "command.allocate",
                this,
                id,
                width,
                height,
                depth,
                filter,
                format,
                readWrite,
                antiAliasing,
                randomWrite
            );

        public void GetTemporaryRT(int id, int width, int height, int depth, FilterMode filter) =>
            IntegrationBoundary.Hit("command.allocate.square", this, id, width, height, depth, filter);

        public void GetTemporaryRT(int id, RenderTextureDescriptor descriptor, FilterMode filter) =>
            IntegrationBoundary.Hit("command.allocate.descriptor", this, id, descriptor, filter);

        public void BeginSample(string name) => IntegrationBoundary.Hit("command.begin", this, name);

        public void EndSample(string name) => IntegrationBoundary.Hit("command.end", this, name);

        public void GetTemporaryRT(int id, RenderTextureDescriptor descriptor) =>
            IntegrationBoundary.Hit("command.allocate.descriptor", this, id, descriptor, FilterMode.Point);

        public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material) =>
            IntegrationBoundary.Hit("command.blit.identifiers.material", this, source, destination, material);

        public void ReleaseTemporaryRT(int id) => IntegrationBoundary.Hit("command.release", this, id);

        public void Blit(Texture source, RenderTargetIdentifier destination) =>
            IntegrationBoundary.Hit("command.blit.texture", this, source, destination);

        public void Blit(Texture source, RenderTargetIdentifier destination, Material material) =>
            IntegrationBoundary.Hit("command.blit.texture.material", this, source, destination, material);

        public void Blit(Texture source, RenderTargetIdentifier destination, Material material, int pass) =>
            IntegrationBoundary.Hit("command.blit.texture.pass", this, source, destination, material, pass);

        public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier destination) =>
            IntegrationBoundary.Hit("command.blit.identifiers", this, source, destination);

        public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, int pass) =>
            IntegrationBoundary.Hit("command.blit.identifiers.pass", this, source, destination, material, pass);
    }
}

namespace RenderStackStructure.Data
{
    public sealed class CameraPurpose { }
}

namespace RenderStackStructure.Core
{
    public sealed class InjectionPoint { }

    public sealed class FeatureContext
    {
        public readonly TargetPool TargetPool = new();
        public Camera Camera = new();
        public RenderTextureDescriptor Descriptor = new() { width = 128, height = 64 };

        public RenderTextureDescriptor GetActiveTargetDescriptor(InjectionPoint point) => Descriptor;
    }
}
