// Explicit external engine boundary. This project executes actual recovered
// presenter classes/interfaces plus CameraTarget; no Unity/client/GPU code.
using System;
using System.Collections.Generic;
using RenderStackStructure;
using RenderStackStructure.Core;

internal sealed record Invocation(string Op, object[] Args);

internal static class Boundary
{
    public static readonly List<Invocation> Calls = new();
    public static Action<Invocation> Hook;

    public static void Record(string operation, params object[] args)
    {
        Invocation call = new(operation, args);
        Calls.Add(call);
        Hook?.Invoke(call);
    }

    public static void Reset()
    {
        Calls.Clear();
        Hook = null;
    }
}

namespace UnityEngine
{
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

    public struct Rect
    {
        public float x,
            y,
            width,
            height;

        public Rect(float x, float y, float width, float height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
        }
    }

    public enum CameraClearFlags
    {
        Nothing = 4,
    }

    public enum RenderingPath
    {
        Forward = 1,
    }

    public enum DepthTextureMode
    {
        None = 0,
    }

    public class Object
    {
        public bool Destroyed;
        public string Label;

        public static implicit operator bool(Object value) => !ReferenceEquals(value, null) && !value.Destroyed;

        public static bool operator ==(Object left, Object right)
        {
            bool a = ReferenceEquals(left, null),
                b = ReferenceEquals(right, null);
            if (a && b)
                return true;
            if (a)
                return right.Destroyed;
            if (b)
                return left.Destroyed;
            return ReferenceEquals(left, right);
        }

        public static bool operator !=(Object left, Object right) => !(left == right);

        public override bool Equals(object value) => ReferenceEquals(this, value);

        public override int GetHashCode() => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(this);

        public override string ToString() => Label ?? GetType().Name;
    }

    public class Texture : Object
    {
        public int Width,
            Height;
        public virtual int width
        {
            get
            {
                Boundary.Record("Texture.width", this);
                return Width;
            }
        }
        public virtual int height
        {
            get
            {
                Boundary.Record("Texture.height", this);
                return Height;
            }
        }
    }

    public class RenderTexture : Texture { }

    public class GameObject : Object
    {
        public GameObject(string name)
        {
            Boundary.Record("GameObject.new", name);
            Label = name;
        }

        public T AddComponent<T>()
            where T : Camera, new()
        {
            Boundary.Record("GameObject.AddComponent", this, typeof(T));
            T value = new() { Owner = this };
            return value;
        }
    }

    public class Camera : Object
    {
        public int PixelWidth = 640,
            PixelHeight = 360;
        public RenderTexture Target;
        public Rect Rectangle = new(0, 0, 1, 1);
        public GameObject Owner;
        public float Depth,
            FarClip;
        public CameraClearFlags Clear;
        public int Culling,
            EventMask;
        public RenderingPath Rendering;
        public bool MSAA = true,
            HDR = true,
            Occlusion = true,
            Enabled = true;
        public Rendering.OpaqueSortMode Sort;
        public readonly List<(Rendering.CameraEvent Event, Rendering.CommandBuffer Buffer)> Buffers = new();
        public static Camera Current;
        public static Camera current
        {
            get
            {
                Boundary.Record("Camera.current");
                return Current;
            }
        }
        public int pixelWidth
        {
            get
            {
                Boundary.Record("Camera.pixelWidth", this);
                return PixelWidth;
            }
        }
        public int pixelHeight
        {
            get
            {
                Boundary.Record("Camera.pixelHeight", this);
                return PixelHeight;
            }
        }
        public RenderTexture targetTexture
        {
            get
            {
                Boundary.Record("Camera.target.get", this);
                return Target;
            }
            set
            {
                Boundary.Record("Camera.target.set", this, value);
                Target = value;
            }
        }
        public Rect rect
        {
            get
            {
                Boundary.Record("Camera.rect.get", this);
                return Rectangle;
            }
            set
            {
                Boundary.Record("Camera.rect.set", this, value);
                Rectangle = value;
            }
        }
        public GameObject gameObject
        {
            get
            {
                Boundary.Record("Camera.gameObject", this);
                return Owner;
            }
        }
        public float depth
        {
            get
            {
                Boundary.Record("Camera.depth.get", this);
                return Depth;
            }
            set
            {
                Boundary.Record("Camera.depth.set", this, value);
                Depth = value;
            }
        }
        public CameraClearFlags clearFlags
        {
            set
            {
                Boundary.Record("Camera.clearFlags", this, value);
                Clear = value;
            }
        }
        public int cullingMask
        {
            set
            {
                Boundary.Record("Camera.cullingMask", this, value);
                Culling = value;
            }
        }
        public float farClipPlane
        {
            set
            {
                Boundary.Record("Camera.farClipPlane", this, value);
                FarClip = value;
            }
        }
        public RenderingPath renderingPath
        {
            set
            {
                Boundary.Record("Camera.renderingPath", this, value);
                Rendering = value;
            }
        }
        public bool allowMSAA
        {
            set
            {
                Boundary.Record("Camera.allowMSAA", this, value);
                MSAA = value;
            }
        }
        public bool allowHDR
        {
            set
            {
                Boundary.Record("Camera.allowHDR", this, value);
                HDR = value;
            }
        }
        public bool useOcclusionCulling
        {
            set
            {
                Boundary.Record("Camera.useOcclusionCulling", this, value);
                Occlusion = value;
            }
        }
        public Rendering.OpaqueSortMode opaqueSortMode
        {
            set
            {
                Boundary.Record("Camera.opaqueSortMode", this, value);
                Sort = value;
            }
        }
        public int eventMask
        {
            set
            {
                Boundary.Record("Camera.eventMask", this, value);
                EventMask = value;
            }
        }
        public bool enabled
        {
            set
            {
                Boundary.Record("Camera.enabled", this, value);
                Enabled = value;
            }
        }

        public void AddCommandBuffer(Rendering.CameraEvent cameraEvent, Rendering.CommandBuffer buffer)
        {
            Boundary.Record("Camera.Add", this, cameraEvent, buffer);
            Buffers.Add((cameraEvent, buffer));
        }

        public void RemoveCommandBuffer(Rendering.CameraEvent cameraEvent, Rendering.CommandBuffer buffer)
        {
            Boundary.Record("Camera.Remove", this, cameraEvent, buffer);
            Buffers.RemoveAll(item => item.Event == cameraEvent && ReferenceEquals(item.Buffer, buffer));
        }
    }

    public static class Screen
    {
        public static int Width = 1920,
            Height = 1080;
        public static int width
        {
            get
            {
                Boundary.Record("Screen.width");
                return Width;
            }
        }
        public static int height
        {
            get
            {
                Boundary.Record("Screen.height");
                return Height;
            }
        }
    }
}

namespace UnityEngine.Rendering
{
    public enum OpaqueSortMode
    {
        NoDistanceSort = 2,
    }

    public enum CameraEvent
    {
        BeforeImageEffects = 18,
        AfterImageEffects = 19,
    }

    public enum BuiltinRenderTextureType
    {
        CurrentActive = 1,
        CameraTarget = 2,
    }

    public struct RenderTargetIdentifier
    {
        public object Value;

        public static implicit operator RenderTargetIdentifier(BuiltinRenderTextureType value) => new() { Value = value };

        public static implicit operator RenderTargetIdentifier(UnityEngine.RenderTexture value) => new() { Value = value };
    }

    public class CommandBuffer : IDisposable
    {
        public static readonly List<CommandBuffer> All = new();
        internal readonly List<Invocation> Commands = new();
        public string Name;
        public int DisposeCount;

        public CommandBuffer()
        {
            Boundary.Record("Buffer.new", this);
            All.Add(this);
        }

        public string name
        {
            set
            {
                Boundary.Record("Buffer.name", this, value);
                Name = value;
            }
        }

        public void Clear()
        {
            Boundary.Record("Buffer.Clear", this);
            Commands.Clear();
        }

        public void Blit(UnityEngine.Texture texture, RenderTargetIdentifier target)
        {
            Boundary.Record("Buffer.Blit", this, texture, target.Value);
            Commands.Add(new("Blit", new[] { (object)texture, target.Value }));
        }

        public void SetRenderTarget(RenderTargetIdentifier target)
        {
            Boundary.Record("Buffer.SetRenderTarget", this, target.Value);
            Commands.Add(new("SetRenderTarget", new[] { target.Value }));
        }

        public void SetViewport(UnityEngine.Rect rectangle)
        {
            Boundary.Record("Buffer.SetViewport", this, rectangle);
            Commands.Add(new("SetViewport", new object[] { rectangle }));
        }

        public void Dispose()
        {
            Boundary.Record("Buffer.Dispose", this);
            DisposeCount++;
        }
    }
}

namespace RenderStackStructure.Core
{
    // External DynamicRenderTarget storage/size boundary. The native presenter
    // reads its RenderTexture field and forwards width/height; no allocation
    // or lifetime semantics of DynamicRenderTarget are simulated here.
    public class DynamicRenderTarget
    {
        public UnityEngine.RenderTexture Texture;
        public UnityEngine.Vector2Int Size => new(Texture.width, Texture.height);

        public static implicit operator UnityEngine.RenderTexture(DynamicRenderTarget target) => target.Texture;
    }

    public class InjectionPoint { }

    public class FeatureContext { }
}

namespace RenderStackStructure.Utils
{
    public static class RenderStackUtils
    {
        public static void SafeDestroy(UnityEngine.Object value)
        {
            Boundary.Record("Utils.SafeDestroy", value);
            if (!ReferenceEquals(value, null))
                value.Destroyed = true;
        }
    }
}
