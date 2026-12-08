// Recording engine/context boundaries for actual image-effect sources.
// No client, Unity, native allocation, renderer or GPU code executes.
using System;
using System.Collections.Generic;

internal sealed record Invocation(string Op, object[] Args);

internal static class Boundary
{
    public static readonly List<Invocation> Calls = new();
    public static Action<Invocation> Hook;

    public static void Record(string op, params object[] args)
    {
        Invocation value = new(op, args);
        Calls.Add(value);
        Hook?.Invoke(value);
    }

    public static void Reset()
    {
        Calls.Clear();
        Hook = null;
    }
}

namespace UnityEngine
{
    public class Object
    {
        private string _name;
        public bool Destroyed;
        public string name
        {
            get => _name;
            set
            {
                Boundary.Record("Object.name", this, value);
                _name = value;
            }
        }
    }

    public class Camera : Object { }

    public class Texture : Object { }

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

    public struct RenderTextureDescriptor
    {
        public int width,
            height,
            depthBufferBits,
            msaaSamples,
            volumeDepth,
            mipCount;
        public bool enableRandomWrite,
            useMipMap;
    }

    public class RenderTexture : Texture
    {
        public static readonly List<RenderTexture> All = new();
        public RenderTextureDescriptor Descriptor;
        public bool Created;
        public bool CreateResult = true;

        public RenderTexture(RenderTextureDescriptor descriptor)
        {
            Boundary.Record("Texture.new", this, descriptor);
            Descriptor = descriptor;
            All.Add(this);
        }

        public bool Create()
        {
            Boundary.Record("Texture.Create", this);
            Created = true;
            return CreateResult;
        }
    }
}

namespace UnityEngine.Rendering
{
    public readonly struct RenderTargetIdentifier
    {
        public readonly object Target;

        public RenderTargetIdentifier(object target)
        {
            Target = target;
        }

        public static implicit operator RenderTargetIdentifier(UnityEngine.Texture texture) => new(texture);
    }

    public sealed class CommandBuffer : IDisposable
    {
        public static readonly List<CommandBuffer> All = new();
        internal readonly List<Invocation> Commands = new();
        public int DisposeCount;
        private string _name;
        public string name
        {
            get => _name;
            set
            {
                Boundary.Record("Buffer.name", this, value);
                _name = value;
            }
        }

        public CommandBuffer()
        {
            Boundary.Record("Buffer.new", this);
            All.Add(this);
        }

        public void Clear()
        {
            Boundary.Record("Buffer.Clear", this);
            Commands.Clear();
        }

        public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier destination)
        {
            Boundary.Record("Buffer.BlitTargets", this, source, destination);
            Commands.Add(new("BlitTargets", new object[] { source, destination }));
        }

        public void Blit(UnityEngine.Texture source, RenderTargetIdentifier destination)
        {
            Boundary.Record("Buffer.BlitTexture", this, source, destination);
            Commands.Add(new("BlitTexture", new object[] { source, destination }));
        }

        public void BeginSample(string name)
        {
            Boundary.Record("Buffer.Begin", this, name);
            Commands.Add(new("Begin", new object[] { name }));
        }

        public void EndSample(string name)
        {
            Boundary.Record("Buffer.End", this, name);
            Commands.Add(new("End", new object[] { name }));
        }

        public void Dispose()
        {
            Boundary.Record("Buffer.Dispose", this);
            DisposeCount++;
        }
    }
}

namespace Unity.Profiling
{
    public readonly struct ProfilerMarker
    {
        public readonly string Name;

        public ProfilerMarker(string name)
        {
            Boundary.Record("Profiler.new", name);
            Name = name;
        }
    }
}

namespace RenderStackStructure.Utils
{
    public sealed class TargetPool { }

    public static class RenderStackUtils
    {
        // Explicit ref-parameter lifetime boundary; actual utility recovery is separate.
        public static void ReleaseAndDestroyRt(ref UnityEngine.RenderTexture texture)
        {
            Boundary.Record("Utils.Release", texture);
            texture = null;
        }
    }
}

namespace RenderStackStructure.Core
{
    public sealed class InjectionPoint { }

    public class FeatureContext
    {
        public UnityEngine.Camera CameraValue = new();
        public Utils.TargetPool PoolValue = new();
        public UnityEngine.RenderTextureDescriptor Descriptor = new()
        {
            width = 640,
            height = 480,
            depthBufferBits = 24,
            volumeDepth = 1,
            msaaSamples = 1,
        };
        public Func<UnityEngine.RenderTextureDescriptor> Describe;
        public object Active = new(),
            Target = new();
        public UnityEngine.Camera Camera
        {
            get
            {
                Boundary.Record("Context.Camera");
                return CameraValue;
            }
        }
        public Utils.TargetPool TargetPool
        {
            get
            {
                Boundary.Record("Context.Pool");
                return PoolValue;
            }
        }

        public UnityEngine.RenderTextureDescriptor GetActiveTargetDescriptor(InjectionPoint point)
        {
            Boundary.Record("Context.Descriptor", point);
            return Describe == null ? Descriptor : Describe();
        }

        public UnityEngine.Rendering.RenderTargetIdentifier GetCurrentActive(InjectionPoint point)
        {
            Boundary.Record("Context.Active", point);
            return new(Active);
        }

        public UnityEngine.Rendering.RenderTargetIdentifier GetCameraTarget(InjectionPoint point)
        {
            Boundary.Record("Context.Target", point);
            return new(Target);
        }

        public void AddCommandBuffer(InjectionPoint point, UnityEngine.Rendering.CommandBuffer buffer) =>
            Boundary.Record("Context.Add", point, buffer);

        public void RemoveCommandBuffer(InjectionPoint point, UnityEngine.Rendering.CommandBuffer buffer) =>
            Boundary.Record("Context.Remove", point, buffer);
    }
}
