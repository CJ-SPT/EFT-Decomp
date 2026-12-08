// Explicit external recording/value/failure boundaries; no native or GPU execution.
using System;
using System.Collections.Generic;
using UnityEngine;

internal static class GlitchBoundary
{
    internal static readonly List<(string Name, object[] Arguments)> Calls = new();
    internal static readonly List<RenderTexture> Temporaries = new();
    internal static Action<string, object[]> Callback;
    internal static float Clock;

    internal static void Hit(string name, params object[] args)
    {
        Calls.Add((name, args));
        Boundary.Hit("glitch:" + name);
        Callback?.Invoke(name, args);
    }

    internal static void Reset()
    {
        Boundary.Reset();
        ColorBoundary.Reset();
        Calls.Clear();
        Temporaries.Clear();
        Callback = null;
        Clock = 0f;
    }
}

namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class HeaderAttribute : Attribute
    {
        public HeaderAttribute(string value) { }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TooltipAttribute : Attribute
    {
        public TooltipAttribute(string value) { }
    }

    public enum RenderTextureReadWrite
    {
        Default = 0,
        Linear = 1,
        sRGB = 2,
    }

    public static partial class Time
    {
        public static float unscaledTime
        {
            get
            {
                GlitchBoundary.Hit("clock");
                return GlitchBoundary.Clock;
            }
        }
    }

    public static partial class Mathf
    {
        public static float Min(float a, float b) => a < b ? a : b;

        public static int Clamp(int value, int min, int max) =>
            value < min ? min
            : value > max ? max
            : value;
    }

    public sealed partial class Material
    {
        public void SetColor(int nameID, Color value) => ColorBoundary.Hit("material.color", this, nameID, value);
    }

    public sealed partial class RenderTexture
    {
        public RenderTextureFormat format
        {
            get
            {
                GlitchBoundary.Hit("texture.format", this);
                return Format;
            }
        }

        public static RenderTexture GetTemporary(
            int width,
            int height,
            int depthBuffer,
            RenderTextureFormat format,
            RenderTextureReadWrite readWrite,
            int antiAliasing
        )
        {
            GlitchBoundary.Hit("temp.get", width, height, depthBuffer, format, readWrite, antiAliasing);
            RenderTexture result = new(width, height, depthBuffer, format);
            GlitchBoundary.Temporaries.Add(result);
            return result;
        }

        public static void ReleaseTemporary(RenderTexture temporary) => GlitchBoundary.Hit("temp.release", temporary);
    }
}

namespace UnityEngine.Rendering
{
    public readonly partial struct RenderTargetIdentifier
    {
        public static implicit operator RenderTargetIdentifier(Texture value) => new(value);
    }

    public sealed partial class CommandBuffer
    {
        public void Blit(Texture source, RenderTargetIdentifier dest, Material mat, int pass) =>
            ColorBoundary.Hit("command.blit4", this, source, dest, mat, pass);
    }
}
