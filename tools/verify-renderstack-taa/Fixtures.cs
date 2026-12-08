// Explicit engine/math/context/render-utility boundaries. Actual TAA and TargetPool sources execute; no original engine/native/GPU code runs.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed record Call(string Name, object[] Args);

internal static class Boundary
{
    internal static readonly List<Call> Calls = new();
    internal static readonly List<string> IdNames = new();
    internal static Action<Call> Hook;
    internal static Vector2 UvResult = new(0.125f, -0.375f);
    internal static readonly List<RenderTexture> Allocations = new();
    internal static readonly Mesh Triangle = new();

    internal static void Hit(string name, params object[] args)
    {
        Call call = new(name, args);
        Calls.Add(call);
        Hook?.Invoke(call);
    }

    internal static void Reset()
    {
        Calls.Clear();
        Hook = null;
        Allocations.Clear();
        UvResult = new(0.125f, -0.375f);
    }
}

namespace UnityEngine
{
    public class Object
    {
        public bool Alive = true;
        private string storedName;
        public string name
        {
            get => storedName;
            set
            {
                Boundary.Hit("object.name", this, value);
                storedName = value;
            }
        }

        public static implicit operator bool(Object value) => value is not null && value.Alive;
    }

    public class ScriptableObject : Object
    {
        protected ScriptableObject()
        {
            Boundary.Hit("scriptable.ctor", this);
        }
    }

    public class Shader : Object
    {
        internal static readonly Dictionary<string, int> Ids = new();

        public static int PropertyToID(string name)
        {
            Boundary.IdNames.Add(name);
            Boundary.Hit("shader.id", name);
            if (!Ids.TryGetValue(name, out int result))
                Ids.Add(name, result = 1000 + Ids.Count);
            return result;
        }

        public static void SetGlobalFloat(string name, float value) => Boundary.Hit("shader.float", name, value);

        public static void SetGlobalVector(int id, Vector4 value) => Boundary.Hit("shader.vector", id, value);
    }

    public class Material : Object
    {
        public readonly Shader Shader;

        public Material(Shader shader)
        {
            Shader = shader;
            Boundary.Hit("material.ctor", this, shader);
        }

        public void EnableKeyword(string key) => Boundary.Hit("keyword.enable", this, key);

        public void DisableKeyword(string key) => Boundary.Hit("keyword.disable", this, key);
    }

    public class MaterialPropertyBlock
    {
        public readonly Dictionary<int, object> Values = new();

        public MaterialPropertyBlock()
        {
            Boundary.Hit("properties.ctor", this);
        }

        public void SetFloat(int id, float value)
        {
            Boundary.Hit("properties.float", this, id, value);
            Values[id] = value;
        }

        public void SetVector(int id, Vector4 value)
        {
            Boundary.Hit("properties.vector", this, id, value);
            Values[id] = value;
        }

        public void SetTexture(int id, Texture value)
        {
            if (value is null || !value.Alive)
                throw new ArgumentNullException(nameof(value));
            Boundary.Hit("properties.texture", this, id, value);
            Values[id] = value;
        }
    }

    public class Mesh : Object { }

    public class Texture : Object
    {
        public int WidthValue,
            HeightValue;
        public virtual int width
        {
            get
            {
                Boundary.Hit("texture.width", this);
                return WidthValue;
            }
        }
        public virtual int height
        {
            get
            {
                Boundary.Hit("texture.height", this);
                return HeightValue;
            }
        }
        public FilterMode filterMode
        {
            set => Boundary.Hit("texture.filter", this, value);
        }
    }

    public class RenderTexture : Texture
    {
        public bool Created = true;
        public RenderTextureDescriptor Descriptor;

        public bool IsCreated()
        {
            Boundary.Hit("texture.created", this);
            return Created;
        }

        public static RenderTexture GetTemporary(RenderTextureDescriptor descriptor)
        {
            RenderTexture result = new()
            {
                Descriptor = descriptor,
                WidthValue = descriptor.width,
                HeightValue = descriptor.height,
            };
            Boundary.Allocations.Add(result);
            Boundary.Hit("texture.allocate", result, descriptor);
            return result;
        }

        public static void ReleaseTemporary(RenderTexture value) => Boundary.Hit("texture.release", value);
    }

    public struct RenderTextureDescriptor
    {
        public int width,
            height,
            depthBufferBits,
            msaaSamples,
            volumeDepth,
            colorFormat,
            Sentinel;
    }

    public struct Vector2
    {
        public float x,
            y;

        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public static Vector2 operator *(Vector2 value, float scale) => new(value.x * scale, value.y * scale);

        public static implicit operator Vector4(Vector2 value) => new(value.x, value.y, 0f, 0f);
    }

    public struct Vector2Int
    {
        public int x,
            y;

        public Vector2Int(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }

    public struct Vector3
    {
        public float x,
            y,
            z;

        public Vector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public float magnitude => (float)Math.Sqrt((double)((x * x + y * y) + z * z));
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
    }

    public struct Matrix4x4
    {
        public float m00,
            m10,
            m20,
            m30,
            m01,
            m11,
            m21,
            m31,
            m02,
            m12,
            m22,
            m32,
            m03,
            m13,
            m23,
            m33;
        public static Matrix4x4 identity =>
            new()
            {
                m00 = 1f,
                m11 = 1f,
                m22 = 1f,
                m33 = 1f,
            };

        public static Matrix4x4 Ortho(float left, float right, float bottom, float top, float near, float far)
        {
            Boundary.Hit("matrix.ortho", left, right, bottom, top, near, far);
            return new()
            {
                m00 = left,
                m01 = right,
                m02 = bottom,
                m03 = top,
                m10 = near,
                m11 = far,
                m33 = 91f,
            };
        }
    }

    public struct Rect
    {
        public float x,
            y,
            width,
            height;
    }

    public class GameObject : Object
    {
        public string Tag;

        public bool CompareTag(string tag)
        {
            Boundary.Hit("gameobject.tag", this, tag);
            return Tag == tag;
        }
    }

    public class Camera : Object
    {
        public int WidthValue = 1920,
            HeightValue = 1080;
        public float OrthoSizeValue = 5f,
            AspectValue = 1.5f,
            NearValue = 0.1f,
            FarValue = 100f;
        public bool OrthographicValue;
        public Vector3 VelocityValue;
        public GameObject GameObjectValue = new();
        public Matrix4x4 ProjectionValue = Matrix4x4.identity,
            NonJitteredValue = Matrix4x4.identity;
        public bool TransparentValue;
        public int pixelWidth
        {
            get
            {
                Boundary.Hit("camera.width", this);
                return WidthValue;
            }
        }
        public int pixelHeight
        {
            get
            {
                Boundary.Hit("camera.height", this);
                return HeightValue;
            }
        }
        public float orthographicSize
        {
            get
            {
                Boundary.Hit("camera.size", this);
                return OrthoSizeValue;
            }
        }
        public float aspect
        {
            get
            {
                Boundary.Hit("camera.aspect", this);
                return AspectValue;
            }
        }
        public float nearClipPlane
        {
            get
            {
                Boundary.Hit("camera.near", this);
                return NearValue;
            }
        }
        public float farClipPlane
        {
            get
            {
                Boundary.Hit("camera.far", this);
                return FarValue;
            }
        }
        public bool orthographic
        {
            get
            {
                Boundary.Hit("camera.orthographic", this);
                return OrthographicValue;
            }
        }
        public Matrix4x4 nonJitteredProjectionMatrix
        {
            get
            {
                Boundary.Hit("camera.nonjittered", this);
                return NonJitteredValue;
            }
        }
        public Matrix4x4 projectionMatrix
        {
            set
            {
                Boundary.Hit("camera.projection", this, value);
                ProjectionValue = value;
            }
        }
        public bool useJitteredProjectionMatrixForTransparentRendering
        {
            set
            {
                Boundary.Hit("camera.transparent", this, value);
                TransparentValue = value;
            }
        }
        public GameObject gameObject
        {
            get
            {
                Boundary.Hit("camera.gameobject", this);
                return GameObjectValue;
            }
        }
        public Vector3 velocity
        {
            get
            {
                Boundary.Hit("camera.velocity", this);
                return VelocityValue;
            }
        }
    }

    public static class SystemInfo
    {
        public static int Targets = 2;
        public static bool Motion = true;
        public static int supportedRenderTargetCount
        {
            get
            {
                Boundary.Hit("system.targets");
                return Targets;
            }
        }
        public static bool supportsMotionVectors
        {
            get
            {
                Boundary.Hit("system.motion");
                return Motion;
            }
        }
    }

    public static class Application
    {
        public static bool Playing = true;
        public static bool isPlaying
        {
            get
            {
                Boundary.Hit("application.playing");
                return Playing;
            }
        }
    }

    public static class Mathf
    {
        public static int Max(int a, int b) => a > b ? a : b;

        public static int RoundToInt(float value)
        {
            double rounded = Math.Round((double)value, MidpointRounding.ToEven);
            return rounded >= int.MinValue && rounded <= int.MaxValue ? (int)rounded : int.MinValue;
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

    public enum RenderTextureSubElement
    {
        Color = 0,
        Depth = 1,
        Stencil = 2,
        Default = 3,
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TooltipAttribute : Attribute
    {
        public TooltipAttribute(string tooltip) { }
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
}

namespace UnityEngine.Rendering
{
    public struct RenderTargetIdentifier
    {
        public readonly object Value;

        public RenderTargetIdentifier(int value)
        {
            Value = value;
        }

        public RenderTargetIdentifier(Texture value)
        {
            Value = value;
        }
    }

    public enum RenderBufferLoadAction
    {
        Load = 0,
        Clear = 1,
        DontCare = 2,
    }

    public enum RenderBufferStoreAction
    {
        Store = 0,
        Resolve = 1,
        StoreAndResolve = 2,
        DontCare = 3,
    }

    public sealed class CommandBuffer : IDisposable
    {
        public CommandBuffer()
        {
            Boundary.Hit("command.ctor", this);
        }

        public string name
        {
            set => Boundary.Hit("command.name", this, value);
        }

        public void Dispose() => Boundary.Hit("command.dispose", this);

        public void Clear() => Boundary.Hit("command.clear", this);

        public void SetGlobalTexture(int id, RenderTargetIdentifier value, RenderTextureSubElement element) =>
            Boundary.Hit("command.texture", this, id, value, element);

        public void SetRenderTarget(RenderTargetIdentifier value, RenderBufferLoadAction load, RenderBufferStoreAction store) =>
            Boundary.Hit("command.target", this, value, load, store);

        public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submesh, int pass, MaterialPropertyBlock properties) =>
            Boundary.Hit("command.draw", this, mesh, matrix, material, submesh, pass, properties);

        public void GetTemporaryRT(int id, RenderTextureDescriptor descriptor, FilterMode filter) =>
            Boundary.Hit("command.allocate", this, id, descriptor, filter);

        public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier destination) =>
            Boundary.Hit("command.blit", this, source, destination);

        public void ReleaseTemporaryRT(int id) => Boundary.Hit("command.release", this, id);
    }
}

namespace RenderStackStructure.Data
{
    public class CameraPurpose { }
}

namespace RenderStackStructure.Core
{
    public sealed class InjectionPoint { }

    public sealed class FeatureContext
    {
        public Camera Camera;
        public RenderStackStructure.Utils.TargetPool TargetPool = new();
        public RenderTargetIdentifier Active = new(11),
            Target = new(12);
        public Vector2Int Size = new(1920, 1080);
        public RenderTextureDescriptor Descriptor = new()
        {
            width = 1920,
            height = 1080,
            Sentinel = 397,
            msaaSamples = 4,
        };

        public void AddCommandBuffer(InjectionPoint point, CommandBuffer command) => Boundary.Hit("context.add", this, point, command);

        public void RemoveCommandBuffer(InjectionPoint point, CommandBuffer command) =>
            Boundary.Hit("context.remove", this, point, command);

        public RenderTargetIdentifier GetCurrentActive(InjectionPoint point)
        {
            Boundary.Hit("context.active", this, point);
            return Active;
        }

        public RenderTargetIdentifier GetCameraTarget(InjectionPoint point)
        {
            Boundary.Hit("context.target", this, point);
            return Target;
        }

        public Vector2Int GetOutputSize(InjectionPoint point)
        {
            Boundary.Hit("context.size", this, point);
            return Size;
        }

        public RenderTextureDescriptor GetActiveTargetDescriptor(InjectionPoint point)
        {
            Boundary.Hit("context.descriptor", this, point);
            return Descriptor;
        }
    }
}

namespace RenderStackStructure.Utils
{
    public static class RenderStackUtils
    {
        public static Mesh fullscreenTriangle
        {
            get
            {
                Boundary.Hit("utils.triangle");
                return Boundary.Triangle;
            }
        }

        public static void SafeDestroy(UnityEngine.Object value) => Boundary.Hit("utils.destroy", value);

        public static Vector2 GetJitterPerspectiveOffsetsUV(Camera camera, Vector2 offset)
        {
            Boundary.Hit("utils.uv", camera, offset);
            return Boundary.UvResult;
        }

        public static void BlitFullscreenTriangle(
            this CommandBuffer command,
            RenderTargetIdentifier source,
            RenderTargetIdentifier[] targets,
            RenderTargetIdentifier depth,
            Material material,
            MaterialPropertyBlock properties,
            int pass,
            bool clear,
            Rect? viewport
        ) =>
            Boundary.Hit(
                "utils.mrt",
                command,
                source,
                targets,
                (RenderTargetIdentifier[])targets.Clone(),
                depth,
                material,
                properties,
                pass,
                clear,
                viewport
            );
    }
}
