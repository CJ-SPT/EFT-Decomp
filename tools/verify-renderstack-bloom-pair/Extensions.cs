// Additional original engine API shapes; commands, allocation and pixels remain recording boundaries.
using System;
using UnityEngine;

namespace UnityEngine
{
    public sealed class RangeAttribute : Attribute
    {
        public RangeAttribute(float min, float max) { }
    }

    public sealed class SpaceAttribute : Attribute
    {
        public SpaceAttribute() { }

        public SpaceAttribute(float height) { }
    }

    public sealed class MinAttribute : Attribute
    {
        public MinAttribute(float min) { }
    }

    public partial struct Color
    {
        public static Color white => new Color(1f, 1f, 1f, 1f);

        public bool Equals(Color other) => r.Equals(other.r) && g.Equals(other.g) && b.Equals(other.b) && a.Equals(other.a);
    }

    public sealed partial class Material
    {
        public void SetFloat(int id, float value) => IntegrationBoundary.Hit("material.float", this, id, value);

        public void SetTexture(int id, Texture texture) => IntegrationBoundary.Hit("material.texture", this, id, texture);
    }

    public sealed partial class RenderTexture
    {
        public RenderTextureFormat format
        {
            get
            {
                IntegrationBoundary.Hit("rendertexture.format", this);
                return Format;
            }
        }
    }

    public sealed partial class Texture2D
    {
        public static readonly Texture2D Black = new(1, 1, TextureFormat.ARGB32, 1, true);
        public static readonly Texture2D White = new(1, 1, TextureFormat.ARGB32, 1, true);
        public static Texture2D blackTexture
        {
            get
            {
                IntegrationBoundary.Hit("texture.black");
                return Black;
            }
        }
        public static Texture2D whiteTexture
        {
            get
            {
                IntegrationBoundary.Hit("texture.white");
                return White;
            }
        }
    }

    public static partial class Mathf
    {
        public static float Abs(float value) => MathF.Abs(value);

        public static float Pow(float value, float exponent) => (float)Math.Pow(value, exponent);
    }

    public static class Screen
    {
        public static int Height = 1080;
        public static int height
        {
            get
            {
                IntegrationBoundary.Hit("screen.height");
                return Height;
            }
        }
    }
}

namespace JetBrains.Annotations
{
    public sealed class CanBeNullAttribute : Attribute { }
}

namespace UnityEngine.Rendering
{
    public sealed partial class CommandBuffer
    {
        public void GetTemporaryRT(int id, int width, int height, int depth, FilterMode filter) =>
            IntegrationBoundary.Hit("command.allocate.short", this, id, width, height, depth, filter);

        public void GetTemporaryRT(int id, RenderTextureDescriptor descriptor, FilterMode filter) =>
            IntegrationBoundary.Hit("command.allocate.descriptor", this, id, descriptor, filter);

        public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material) =>
            IntegrationBoundary.Hit("command.blit.identifiers.material", this, source, destination, material);
    }
}
