// Recorded external engine/context/resource boundaries only; no Unity/GPU/client execution.
using System;
using System.Collections.Generic;

internal static class Boundary
{
    internal static readonly List<string> Calls = new();
    internal static Action<string> Callback;

    internal static void Hit(string call)
    {
        Calls.Add(call);
        Callback?.Invoke(call);
    }

    internal static void Reset()
    {
        Calls.Clear();
        Callback = null;
    }
}

namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TooltipAttribute : Attribute
    {
        public TooltipAttribute(string value) { }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CreateAssetMenuAttribute : Attribute
    {
        public string menuName { get; set; }
    }

    public class Object
    {
        public bool Destroyed;

        public static implicit operator bool(Object value) => value is not null && !value.Destroyed;
    }

    public class ScriptableObject : Object { }

    public readonly struct Vector2Int
    {
        public readonly int x,
            y;

        public Vector2Int(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public static bool operator ==(Vector2Int a, Vector2Int b) => a.x == b.x && a.y == b.y;

        public static bool operator !=(Vector2Int a, Vector2Int b) => !(a == b);

        public override bool Equals(object value) => value is Vector2Int other && this == other;

        public override int GetHashCode() => HashCode.Combine(x, y);

        public override string ToString() => x + "x" + y;
    }

    public readonly struct Vector4
    {
        public readonly float x,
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
    }

    public readonly struct Matrix4x4
    {
        public static Matrix4x4 identity
        {
            get
            {
                Boundary.Hit("matrix.identity");
                return default;
            }
        }
    }

    public static class Mathf
    {
        public static readonly List<float> Floored = new();

        public static int FloorToInt(float value)
        {
            Boundary.Hit("math.floor");
            Floored.Add(value);
            double rounded = Math.Floor((double)value);
            return double.IsNaN(rounded) || rounded < int.MinValue || rounded >= 2147483648d ? int.MinValue : (int)rounded;
        }

        public static float Sqrt(float value)
        {
            Boundary.Hit("math.sqrt");
            return MathF.Sqrt(value);
        }
    }

    [Flags]
    public enum DepthTextureMode
    {
        None = 0,
        Depth = 1,
        DepthNormals = 2,
        MotionVectors = 4,
    }

    public enum FilterMode
    {
        Point = 0,
        Bilinear = 1,
        Trilinear = 2,
    }

    public enum RenderTextureFormat
    {
        ARGB32 = 0,
        Depth = 1,
        ARGBHalf = 2,
    }

    public enum MeshTopology
    {
        Triangles = 0,
    }

    public class Texture : Object
    {
        public string Label;
        public int Width = 64,
            Height = 64;
        public int width
        {
            get
            {
                Boundary.Hit("width:" + Label);
                return Width;
            }
        }
        public int height
        {
            get
            {
                Boundary.Hit("height:" + Label);
                return Height;
            }
        }
    }

    public sealed class Texture2D : Texture { }

    public sealed class RenderTexture : Texture { }

    public class Shader : Object
    {
        internal static readonly Dictionary<string, int> Ids = new();

        public static int PropertyToID(string name)
        {
            Boundary.Hit("id:" + name);
            if (!Ids.TryGetValue(name, out int id))
                Ids.Add(name, id = Ids.Count + 100);
            return id;
        }
    }

    public sealed class Material : Object
    {
        public readonly Shader Shader;

        public Material(Shader shader)
        {
            Shader = shader;
            Boundary.Hit("material.new");
        }
    }

    public sealed class MaterialPropertyBlock
    {
        public readonly Dictionary<int, float> Floats = new();
        public readonly Dictionary<int, Texture> Textures = new();
        public readonly Dictionary<int, Vector4> Vectors = new();

        public MaterialPropertyBlock()
        {
            Boundary.Hit("block.new");
        }

        public void SetFloat(int id, float value)
        {
            Boundary.Hit("block.float:" + id);
            Floats[id] = value;
        }

        public void SetTexture(int id, Texture texture)
        {
            Boundary.Hit("block.texture:" + id);
            Textures[id] = texture;
        }

        public void SetVector(int id, Vector4 value)
        {
            Boundary.Hit("block.vector:" + id);
            Vectors[id] = value;
        }
    }

    public sealed class Camera : Object
    {
        public RenderTexture Target;
        public readonly List<(Rendering.CameraEvent Event, Rendering.CommandBuffer Buffer)> Buffers = new();
        public RenderTexture targetTexture
        {
            get
            {
                Boundary.Hit("camera.target");
                return Target;
            }
        }

        public void AddCommandBuffer(Rendering.CameraEvent point, Rendering.CommandBuffer buffer)
        {
            Boundary.Hit("camera.add:" + point);
            Buffers.Add((point, buffer));
        }

        public void RemoveCommandBuffer(Rendering.CameraEvent point, Rendering.CommandBuffer buffer)
        {
            Boundary.Hit("camera.remove:" + point);
            int index = Buffers.FindIndex(pair => pair.Event == point && ReferenceEquals(pair.Buffer, buffer));
            if (index >= 0)
                Buffers.RemoveAt(index);
        }
    }

    public struct RenderTextureDescriptor
    {
        public int width,
            height;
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
        CurrentActive = 1,
        CameraTarget = 2,
    }

    public readonly struct RenderTargetIdentifier
    {
        public readonly object Value;

        public RenderTargetIdentifier(object value)
        {
            Value = value;
        }

        public static implicit operator RenderTargetIdentifier(BuiltinRenderTextureType value) => new(value);

        public static implicit operator RenderTargetIdentifier(UnityEngine.Texture value) => new(value);

        public static implicit operator RenderTargetIdentifier(int value) => new(value);
    }

    public sealed class CommandBuffer : IDisposable
    {
        internal static readonly List<CommandBuffer> Created = new();
        public readonly List<string> Commands = new();
        public readonly List<(int Id, RenderTargetIdentifier Value)> GlobalTextures = new();
        public readonly List<(RenderTargetIdentifier Source, RenderTargetIdentifier Destination)> Blits = new();
        public readonly List<(
            UnityEngine.Material Material,
            int Pass,
            UnityEngine.MeshTopology Topology,
            int Count,
            int Instances,
            UnityEngine.MaterialPropertyBlock Properties
        )> Draws = new();
        public RenderTargetIdentifier LastTarget;
        public bool Disposed;
        private string recordedName;
        public string name
        {
            get => recordedName;
            set
            {
                Boundary.Hit("cmd.name:" + value);
                recordedName = value;
            }
        }

        public CommandBuffer()
        {
            Created.Add(this);
            Boundary.Hit("cmd.new");
        }

        private void Hit(string operation)
        {
            Boundary.Hit(recordedName + ":" + operation);
            Commands.Add(operation);
        }

        public void Clear()
        {
            Hit("clear");
            Commands.Clear();
            GlobalTextures.Clear();
            Blits.Clear();
            Draws.Clear();
        }

        public void Dispose()
        {
            Hit("dispose");
            Disposed = true;
        }

        public void SetRenderTarget(RenderTargetIdentifier target)
        {
            Hit("target");
            LastTarget = target;
        }

        public void SetGlobalTexture(int id, RenderTargetIdentifier value)
        {
            Hit("global");
            GlobalTextures.Add((id, value));
        }

        public void DrawProcedural(
            UnityEngine.Matrix4x4 matrix,
            UnityEngine.Material material,
            int shaderPass,
            UnityEngine.MeshTopology topology,
            int vertexCount,
            int instanceCount,
            UnityEngine.MaterialPropertyBlock properties
        )
        {
            Hit("draw");
            Draws.Add((material, shaderPass, topology, vertexCount, instanceCount, properties));
        }

        public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier destination)
        {
            Hit("blit");
            Blits.Add((source, destination));
        }

        public void GetTemporaryRT(int id, UnityEngine.RenderTextureDescriptor descriptor, UnityEngine.FilterMode filter)
        {
            Hit("temporary:" + id);
        }

        public void ReleaseTemporaryRT(int id)
        {
            Hit("release:" + id);
        }

        public void EnableShaderKeyword(string keyword) => Hit("enable:" + keyword);

        public void DisableShaderKeyword(string keyword) => Hit("disable:" + keyword);
    }
}

namespace RenderStackStructure.Data
{
    public sealed class CameraPurpose { }
}

namespace RenderStackStructure.Utils
{
    public sealed class TargetPool
    {
        public int Next = 1000;

        internal int Get()
        {
            Boundary.Hit("pool.get");
            return Next++;
        }
    }

    public static class RenderStackUtils
    {
        internal static readonly List<(
            UnityEngine.Rendering.CommandBuffer Buffer,
            UnityEngine.Rendering.RenderTargetIdentifier Source,
            UnityEngine.Rendering.RenderTargetIdentifier Destination,
            UnityEngine.Material Material,
            int Pass,
            UnityEngine.MaterialPropertyBlock Block
        )> Blits = new();

        public static void SafeDestroy(UnityEngine.Object value)
        {
            Boundary.Hit("utils.destroy");
            if (value is not null)
                value.Destroyed = true;
        }

        public static void BlitFullscreenTriangle(
            UnityEngine.Rendering.CommandBuffer buffer,
            UnityEngine.Rendering.RenderTargetIdentifier source,
            UnityEngine.Rendering.RenderTargetIdentifier destination,
            UnityEngine.Material material,
            int pass,
            UnityEngine.MaterialPropertyBlock properties
        )
        {
            Boundary.Hit("utils.blit:" + pass);
            Blits.Add((buffer, source, destination, material, pass, properties));
        }
    }
}

namespace RenderStackStructure.Core
{
    public sealed class InjectionPoint : UnityEngine.Object { }

    public sealed class FeatureContext
    {
        public UnityEngine.Camera Camera { get; set; } = new();
        public RenderStackStructure.Utils.TargetPool TargetPool { get; } = new();
        public UnityEngine.Vector2Int Size = new(640, 480);
        public UnityEngine.Vector2Int ScreenSize
        {
            get
            {
                Boundary.Hit("context.size");
                return Size;
            }
        }
        public UnityEngine.RenderTextureFormat Format;
        public UnityEngine.RenderTextureFormat TargetFormat
        {
            get
            {
                Boundary.Hit("context.format");
                return Format;
            }
        }
        public UnityEngine.RenderTextureDescriptor Descriptor = new() { width = 640, height = 480 };
        public readonly List<(InjectionPoint Point, UnityEngine.Rendering.CommandBuffer Buffer)> Buffers = new();
        public UnityEngine.Rendering.RenderTargetIdentifier Active = new("active"),
            Destination = new("destination");

        public UnityEngine.Rendering.RenderTargetIdentifier GetCurrentActive(InjectionPoint point)
        {
            Boundary.Hit("context.active");
            return Active;
        }

        public UnityEngine.Rendering.RenderTargetIdentifier GetCameraTarget(InjectionPoint point)
        {
            Boundary.Hit("context.destination");
            return Destination;
        }

        public UnityEngine.RenderTextureDescriptor GetActiveTargetDescriptor(InjectionPoint point)
        {
            Boundary.Hit("context.descriptor");
            return Descriptor;
        }

        public void AddCommandBuffer(InjectionPoint point, UnityEngine.Rendering.CommandBuffer buffer)
        {
            Boundary.Hit("context.add");
            Buffers.Add((point, buffer));
        }

        public void RemoveCommandBuffer(InjectionPoint point, UnityEngine.Rendering.CommandBuffer buffer)
        {
            Boundary.Hit("context.remove");
            Buffers.RemoveAll(pair => ReferenceEquals(pair.Point, point) && ReferenceEquals(pair.Buffer, buffer));
        }
    }

    public sealed class DynamicRenderTarget : IDisposable
    {
        internal static readonly List<DynamicRenderTarget> Created = new();
        public readonly string Name;
        public readonly UnityEngine.RenderTexture Texture;
        public UnityEngine.Vector2Int Size;
        public bool Disposed;

        public DynamicRenderTarget(string name, UnityEngine.RenderTextureFormat format, UnityEngine.Vector2Int size)
        {
            Name = name;
            Size = size;
            Texture = new() { Label = name };
            Created.Add(this);
            Boundary.Hit("target.new:" + name);
        }

        public void ReCreate(UnityEngine.Vector2Int size)
        {
            Boundary.Hit("target.recreate:" + Name);
            Size = size;
        }

        public void Dispose()
        {
            Boundary.Hit("target.dispose:" + Name);
            Disposed = true;
        }

        public static implicit operator UnityEngine.RenderTexture(DynamicRenderTarget target) => target.Texture;

        public static implicit operator UnityEngine.Rendering.RenderTargetIdentifier(DynamicRenderTarget target) => new(target.Texture);
    }
}
