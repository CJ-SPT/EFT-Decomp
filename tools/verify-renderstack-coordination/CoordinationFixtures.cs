// External engine and volume-system recording boundaries; actual orchestration sources remain unchanged.
using System;
using RenderStackStructure.Core;
using UnityEngine;

namespace UnityEngine
{
    public class Texture2D : Texture
    {
        public static readonly Texture2D Black = new();
        public static Texture2D blackTexture
        {
            get
            {
                Boundary.Hit("texture.black");
                return Black;
            }
        }
    }

    public static partial class Shader
    {
        public static void SetGlobalTexture(string name, Texture texture)
        {
            Boundary.Hit("shader.texture:" + name);
            PropertyToID(name);
        }
    }

    public sealed partial class Camera
    {
        public delegate void CameraCallback(Camera camera);
        public static CameraCallback onPreCull,
            onPreRender,
            onPostRender;
    }
}

namespace RenderStackStructure.Volumes
{
    public class RenderStackVolumeSystem : IDisposable
    {
        public RenderStack Stack { get; private set; }
        public event Action Disposed;

        public void Attach(RenderStack stack)
        {
            Boundary.Hit("volume.attach");
            Stack = stack;
        }

        public void Dispose()
        {
            Boundary.Hit("volume.dispose");
            Disposed?.Invoke();
        }

        public void Update()
        {
            Boundary.Hit("volume.update");
        }

        public void RaiseDisposed()
        {
            Disposed?.Invoke();
        }
    }
}

namespace RenderStackStructure.Core
{
    // Exact nongeneric host interface boundary used only by unchanged FeatureSet flushing.
    public interface IRenderStackObjectHost : IFeature
    {
        void Collect();
        void Flush();
    }
}
