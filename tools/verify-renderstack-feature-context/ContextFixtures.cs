// Explicit recording boundaries for context/scope engine calls; no engine or GPU code executes.
using System;
using System.Collections.Generic;

namespace UnityEngine
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SerializeField : Attribute { }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class CreateAssetMenuAttribute : Attribute
    {
        public string menuName { get; set; }
    }

    public class ScriptableObject : Object
    {
        public static T CreateInstance<T>()
            where T : ScriptableObject => (T)Activator.CreateInstance(typeof(T));
    }

    public enum CameraClearFlags
    {
        Skybox = 1,
        Color = 2,
        Depth = 3,
        Nothing = 4,
    }

    public enum DepthTextureMode
    {
        None = 0,
        Depth = 1,
        DepthNormals = 2,
        MotionVectors = 4,
    }

    public enum VRTextureUsage
    {
        None = 0,
        OneEye = 1,
        TwoEyes = 2,
    }

    [Flags]
    public enum RenderTextureMemoryless
    {
        None = 0,
        Color = 1,
        Depth = 2,
        MSAA = 4,
    }

    public sealed partial class Camera
    {
        public bool Hdr;
        public float Depth;
        public CameraClearFlags ClearFlags;
        public readonly List<(Rendering.CameraEvent Event, Rendering.CommandBuffer Buffer)> Buffers = new();
        public bool allowHDR
        {
            get
            {
                Boundary.Hit("camera.hdr");
                return Hdr;
            }
        }
        public float depth
        {
            get
            {
                Boundary.Hit("camera.depth");
                return Depth;
            }
            set
            {
                Boundary.Hit("camera.depth.set:" + value);
                Depth = value;
            }
        }
        public CameraClearFlags clearFlags
        {
            get
            {
                Boundary.Hit("camera.clear");
                return ClearFlags;
            }
            set
            {
                Boundary.Hit("camera.clear.set:" + (int)value);
                ClearFlags = value;
            }
        }

        public void AddCommandBuffer(Rendering.CameraEvent evt, Rendering.CommandBuffer buffer)
        {
            Boundary.Hit($"camera.add:{(int)evt}:{buffer?.RecordedName}");
            Buffers.Add((evt, buffer));
        }

        public void RemoveCommandBuffer(Rendering.CameraEvent evt, Rendering.CommandBuffer buffer)
        {
            Boundary.Hit($"camera.remove:{(int)evt}:{buffer?.RecordedName}");
            int index = Buffers.FindIndex(pair => pair.Event == evt && ReferenceEquals(pair.Buffer, buffer));
            if (index >= 0)
                Buffers.RemoveAt(index);
        }
    }

    // Descriptor construction/bit setters are recording boundaries. Their original API/layout is retained independently.
    public struct RenderTextureDescriptor
    {
        public int width,
            height,
            depthBufferBits;
        public RenderTextureFormat colorFormat;
        public Rendering.TextureDimension dimension;
        public int volumeDepth;
        public Rendering.ShadowSamplingMode shadowSamplingMode;
        public VRTextureUsage vrUsage;
        public int msaaSamples;
        public RenderTextureMemoryless memoryless;
        public bool useMipMap,
            autoGenerateMips,
            enableRandomWrite;

        public RenderTextureDescriptor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits)
        {
            this = default;
            Boundary.Hit($"descriptor.ctor:{width}:{height}:{(int)colorFormat}:{depthBufferBits}");
            this.width = width;
            this.height = height;
            this.colorFormat = colorFormat;
            this.depthBufferBits = depthBufferBits;
            dimension = Rendering.TextureDimension.Tex2D;
            volumeDepth = 1;
            msaaSamples = 1;
            autoGenerateMips = true;
        }
    }
}

namespace UnityEngine.Rendering
{
    public enum CameraEvent
    {
        BeforeDepthTexture = 0,
        AfterDepthTexture = 1,
        BeforeGBuffer = 4,
        BeforeForwardOpaque = 10,
    }

    public enum TextureDimension
    {
        Unknown = -1,
        None = 0,
        Any = 1,
        Tex2D = 2,
        Tex3D = 3,
        Cube = 4,
    }

    public enum ShadowSamplingMode
    {
        CompareDepths = 0,
        RawDepth = 1,
        None = 2,
    }

    public enum BuiltinRenderTextureType
    {
        CurrentActive = 1,
        CameraTarget = 2,
    }

    public readonly struct RenderTargetIdentifier
    {
        public readonly object Value;
        public UnityEngine.Texture Texture => Value as UnityEngine.Texture;

        public RenderTargetIdentifier(UnityEngine.Texture texture)
        {
            Boundary.Hit("identifier");
            Value = texture;
        }

        private RenderTargetIdentifier(BuiltinRenderTextureType builtin)
        {
            Value = builtin;
        }

        public static implicit operator RenderTargetIdentifier(BuiltinRenderTextureType value) => new(value);
    }

    public sealed partial class CommandBuffer
    {
        public static readonly List<CommandBuffer> Created = new();
        private string bufferName;
        public readonly List<(string Keyword, bool Enabled)> Keywords = new();
        public bool Disposed;

        public CommandBuffer()
        {
            Created.Add(this);
            Boundary.Hit("command.ctor");
        }

        public string RecordedName => bufferName;
        public string name
        {
            get
            {
                Boundary.Hit("command.name.get");
                return bufferName;
            }
            set
            {
                Boundary.Hit("command.name.set:" + value);
                bufferName = value;
            }
        }

        public void Clear()
        {
            Boundary.Hit("command.clear:" + bufferName);
            Keywords.Clear();
        }

        public void EnableShaderKeyword(string keyword)
        {
            Boundary.Hit("keyword.enable:" + bufferName + ":" + keyword);
            Keywords.Add((keyword, true));
        }

        public void DisableShaderKeyword(string keyword)
        {
            Boundary.Hit("keyword.disable:" + bufferName + ":" + keyword);
            Keywords.Add((keyword, false));
        }

        public void Dispose()
        {
            Boundary.Hit("command.dispose:" + bufferName);
            Disposed = true;
        }
    }
}
