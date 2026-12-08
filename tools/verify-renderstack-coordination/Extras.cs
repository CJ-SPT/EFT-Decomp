// Additional external recording APIs for actual context/image-effect integration.
using System.Collections.Generic;

namespace UnityEngine
{
    public sealed partial class RenderTexture
    {
        public RenderTexture(RenderTextureDescriptor descriptor)
            : this(descriptor.width, descriptor.height, descriptor.depthBufferBits, descriptor.colorFormat) { }
    }
}

namespace UnityEngine.Rendering
{
    public readonly partial struct RenderTargetIdentifier
    {
        public static implicit operator RenderTargetIdentifier(UnityEngine.Texture value) => new(value);
    }

    public sealed partial class CommandBuffer
    {
        public readonly List<(object Source, object Destination)> Blits = new();
        public readonly List<string> Samples = new();

        public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier destination)
        {
            Boundary.Hit("blit.targets");
            Blits.Add((source.Value, destination.Value));
        }

        public void Blit(UnityEngine.Texture source, RenderTargetIdentifier destination)
        {
            Boundary.Hit("blit.texture");
            Blits.Add((source, destination.Value));
        }

        public void BeginSample(string value)
        {
            Boundary.Hit("begin:" + value);
            Samples.Add(value);
        }

        public void EndSample(string value)
        {
            Boundary.Hit("end:" + value);
            Samples.Add(value);
        }
    }
}

namespace Unity.Profiling
{
    public readonly struct ProfilerMarker
    {
        public readonly string Name;

        public AutoScope Auto()
        {
            Boundary.Hit("profiler.begin:" + Name);
            return new AutoScope(Name);
        }

        public readonly struct AutoScope : System.IDisposable
        {
            private readonly string _name;

            public AutoScope(string name)
            {
                _name = name;
            }

            public void Dispose()
            {
                Boundary.Hit("profiler.end:" + _name);
            }
        }

        public ProfilerMarker(string name)
        {
            Boundary.Hit("profiler:" + name);
            Name = name;
        }
    }
}
