using System;
using UnityEngine;

namespace UnityEngine
{
    public partial struct Vector2Int
    {
        public static Vector2Int zero => default;
    }

    public sealed partial class Camera
    {
        public DepthTextureMode Mode;
        public bool UseJittered;
        public DepthTextureMode depthTextureMode
        {
            get
            {
                Boundary.Hit("camera.depthMode.get");
                return Mode;
            }
            set
            {
                Boundary.Hit("camera.depthMode.set:" + (int)value);
                Mode = value;
            }
        }
        public bool useJitteredProjectionMatrixForTransparentRendering
        {
            set
            {
                Boundary.Hit("camera.jitter:" + value);
                UseJittered = value;
            }
        }

        public void ResetProjectionMatrix()
        {
            Boundary.Hit("camera.resetProjection");
        }
    }
}
