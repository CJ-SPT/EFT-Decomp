// Explicit camera/context/engine boundaries for actual Utils + antialiasing callers.
using System;
using System.Collections.Generic;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

internal static class IntegrationBoundary
{
    internal static readonly Dictionary<string, int> Ids = new();
    internal static readonly List<(string Operation, object[] Arguments)> Calls = new();

    internal static int Id(string name)
    {
        if (!Ids.TryGetValue(name, out int value))
            Ids.Add(name, value = 100 + Ids.Count);
        return value;
    }

    internal static void Hit(string operation, params object[] arguments)
    {
        Boundary.Hit("aa.engine:" + operation);
        Calls.Add((operation, arguments));
    }
}

namespace UnityEngine
{
    public partial class Shader
    {
        public static void SetGlobalFloat(string name, float value) => IntegrationBoundary.Hit("shader.float", name, value);

        public static void SetGlobalVector(int nameID, Vector4 value) => IntegrationBoundary.Hit("shader.vector", nameID, value);
    }

    public sealed partial class Material
    {
        public readonly Shader Shader;

        public Material(Shader shader)
        {
            Shader = shader;
            IntegrationBoundary.Hit("material.ctor", this, shader);
        }
    }

    public sealed partial class MaterialPropertyBlock
    {
        public void SetFloat(int nameID, float value) => IntegrationBoundary.Hit("block.float", this, nameID, value);

        public void SetVector(int nameID, Vector4 value) => IntegrationBoundary.Hit("block.vector", this, nameID, value);
    }

    public sealed class Texture2D : Texture
    {
        public Texture2D(int width, int height)
        {
            Width = width;
            Height = height;
        }
    }

    public sealed partial class RenderTexture
    {
        public bool IsCreated()
        {
            IntegrationBoundary.Hit("texture.iscreated", this);
            return Allocated;
        }

        public static RenderTexture GetTemporary(RenderTextureDescriptor descriptor)
        {
            RenderTexture value = new(descriptor.width, descriptor.height, descriptor.depthBufferBits, descriptor.colorFormat)
            {
                Allocated = true,
            };
            IntegrationBoundary.Hit("texture.temporary.get", value, descriptor);
            return value;
        }

        public static void ReleaseTemporary(RenderTexture value) => IntegrationBoundary.Hit("texture.temporary.release", value);
    }

    public partial struct Vector2
    {
        public static Vector2 operator *(Vector2 value, float scale) => new(value.x * scale, value.y * scale);

        public static implicit operator Vector4(Vector2 value) => new(value.x, value.y, 0f, 0f);
    }

    public partial struct Vector3
    {
        public float magnitude => (float)Math.Sqrt((x * x + y * y) + z * z);
    }

    public static partial class Mathf
    {
        public static int RoundToInt(float value)
        {
            double rounded = Math.Round((double)value, MidpointRounding.ToEven);
            return double.IsNaN(rounded) || rounded >= 2147483648d || rounded < int.MinValue ? int.MinValue : (int)rounded;
        }

        public static int FloorToInt(float value)
        {
            double rounded = Math.Floor((double)value);
            return double.IsNaN(rounded) || rounded >= 2147483648d || rounded < int.MinValue ? int.MinValue : (int)rounded;
        }

        public static float Sqrt(float value) => (float)Math.Sqrt(value);
    }

    public sealed class GameObject : Object
    {
        public string Tag;

        public bool CompareTag(string tag)
        {
            IntegrationBoundary.Hit("camera.tag", this, tag);
            return Tag == tag;
        }
    }

    public sealed partial class Camera
    {
        public readonly GameObject gameObject = new();
        public Vector3 Velocity;
        public readonly List<(CameraEvent Event, CommandBuffer Buffer)> Buffers = new();
        public Vector3 velocity
        {
            get
            {
                IntegrationBoundary.Hit("camera.velocity", this);
                return Velocity;
            }
        }
        public bool useJitteredProjectionMatrixForTransparentRendering
        {
            set => IntegrationBoundary.Hit("camera.transparent", this, value);
        }

        public void AddCommandBuffer(CameraEvent evt, CommandBuffer command)
        {
            IntegrationBoundary.Hit("camera.add", this, evt, command);
            Buffers.Add((evt, command));
        }

        public void RemoveCommandBuffer(CameraEvent evt, CommandBuffer command)
        {
            IntegrationBoundary.Hit("camera.remove", this, evt, command);
            Buffers.RemoveAll(p => p.Event == evt && ReferenceEquals(p.Buffer, command));
        }
    }

    public static class SystemInfo
    {
        public static int supportedRenderTargetCount => 2;
        public static bool supportsMotionVectors => true;
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TooltipAttribute : Attribute
    {
        public TooltipAttribute(string value) { }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class RangeAttribute : Attribute
    {
        public RangeAttribute(float min, float max) { }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CreateAssetMenuAttribute : Attribute
    {
        public string menuName { get; set; }
    }

    public class ScriptableObject : Object { }

    [Flags]
    public enum DepthTextureMode
    {
        None = 0,
        Depth = 1,
        DepthNormals = 2,
        MotionVectors = 4,
    }
}

namespace UnityEngine.Rendering
{
    public enum CameraEvent
    {
        AfterForwardOpaque = 11,
        AfterForwardAlpha = 17,
    }

    public enum BuiltinRenderTextureType
    {
        CameraTarget = 2,
    }

    public readonly partial struct RenderTargetIdentifier
    {
        public RenderTargetIdentifier(int id)
        {
            Texture = null;
            Id = id;
            Builtin = false;
        }

        public RenderTargetIdentifier(BuiltinRenderTextureType builtin)
        {
            Texture = null;
            Id = (int)builtin;
            Builtin = true;
        }

        public static implicit operator RenderTargetIdentifier(int value) => new(value);

        public static implicit operator RenderTargetIdentifier(Texture value) => new(value);

        public static implicit operator RenderTargetIdentifier(BuiltinRenderTextureType value) => new(value);
    }

    public sealed partial class CommandBuffer : IDisposable
    {
        public string RecordedName;

        public CommandBuffer() => IntegrationBoundary.Hit("command.ctor", this);

        public string name
        {
            get => RecordedName;
            set
            {
                IntegrationBoundary.Hit("command.name", this, value);
                RecordedName = value;
            }
        }

        public void Clear() => IntegrationBoundary.Hit("command.clear", this);

        public void Dispose() => IntegrationBoundary.Hit("command.dispose", this);

        public void GetTemporaryRT(int id, RenderTextureDescriptor descriptor, FilterMode filter) =>
            IntegrationBoundary.Hit("command.temporary.get", this, id, descriptor, filter);

        public void ReleaseTemporaryRT(int id) => IntegrationBoundary.Hit("command.temporary.release", this, id);

        public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier destination) =>
            IntegrationBoundary.Hit("command.blit", this, source, destination);
    }
}

namespace RenderStackStructure.Data
{
    public sealed class CameraPurpose { }
}

namespace RenderStackStructure.Core
{
    public sealed class InjectionPoint : UnityEngine.Object { }

    public sealed class FeatureContext
    {
        public Camera Camera = new();
        public TargetPool TargetPool = new();
        public Vector2Int ScreenSize = new(128, 64),
            OutputSize = new(128, 64);
        public RenderTextureFormat TargetFormat = RenderTextureFormat.ARGBHalf;
        public RenderTargetIdentifier Active = new(11),
            Target = new(12);
        public RenderTextureDescriptor Descriptor = new()
        {
            width = 128,
            height = 64,
            colorFormat = RenderTextureFormat.ARGBHalf,
        };
        public readonly List<(InjectionPoint Point, CommandBuffer Command)> Buffers = new();

        public void AddCommandBuffer(InjectionPoint point, CommandBuffer command)
        {
            IntegrationBoundary.Hit("context.add", this, point, command);
            Buffers.Add((point, command));
        }

        public void RemoveCommandBuffer(InjectionPoint point, CommandBuffer command)
        {
            IntegrationBoundary.Hit("context.remove", this, point, command);
            Buffers.RemoveAll(p => ReferenceEquals(p.Point, point) && ReferenceEquals(p.Command, command));
        }

        public RenderTargetIdentifier GetCurrentActive(InjectionPoint point)
        {
            IntegrationBoundary.Hit("context.active", this, point);
            return Active;
        }

        public RenderTargetIdentifier GetCameraTarget(InjectionPoint point)
        {
            IntegrationBoundary.Hit("context.target", this, point);
            return Target;
        }

        public Vector2Int GetOutputSize(InjectionPoint point)
        {
            IntegrationBoundary.Hit("context.output", this, point);
            return OutputSize;
        }

        public RenderTextureDescriptor GetActiveTargetDescriptor(InjectionPoint point)
        {
            IntegrationBoundary.Hit("context.descriptor", this, point);
            return Descriptor;
        }
    }
}
