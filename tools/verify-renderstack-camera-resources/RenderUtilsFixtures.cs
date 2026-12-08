// Shared external recording boundaries for full actual RenderStackUtils compilation.
// Engine math, allocation, mesh upload and GPU execution remain outside these verifiers.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

internal static class RenderUtilsBoundary
{
    internal static readonly List<(string Operation, object[] Arguments)> Calls = new();
    internal static Matrix4x4 OrthoResult = default;

    internal static void Hit(string operation, params object[] arguments)
    {
        Boundary.Hit("utils.engine:" + operation);
        Calls.Add((operation, arguments));
    }
}

namespace Unity.Collections
{
    public readonly partial struct NativeArray<T>
        where T : struct
    {
        public void Dispose() => RenderUtilsBoundary.Hit("nativearray.dispose", typeof(T));
    }

    public partial struct NativeList<T>
        where T : struct
    {
        public bool Created;
        public bool IsCreated
        {
            get
            {
                RenderUtilsBoundary.Hit("nativelist.created", typeof(T));
                return Created;
            }
        }

        public void Dispose() => RenderUtilsBoundary.Hit("nativelist.dispose", typeof(T));
    }
}

namespace UnityEngine.Jobs
{
    public partial struct TransformAccessArray
    {
        public bool Created;
        public bool isCreated
        {
            get
            {
                RenderUtilsBoundary.Hit("transforms.created");
                return Created;
            }
        }

        public void Dispose() => RenderUtilsBoundary.Hit("transforms.dispose");
    }
}

namespace UnityEngine
{
    public partial struct Rect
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

    public struct Color
    {
        public float r,
            g,
            b,
            a;
        public static Color clear => default;
    }

    public struct Bounds
    {
        public Vector3 center,
            size;

        public Bounds(Vector3 center, Vector3 size)
        {
            this.center = center;
            this.size = size;
        }
    }

    public enum MeshTopology
    {
        Triangles = 0,
    }

    public sealed partial class Mesh
    {
        public Mesh() => RenderUtilsBoundary.Hit("mesh.ctor", this);

        public Vector3[] vertices
        {
            set => RenderUtilsBoundary.Hit("mesh.vertices", this, value);
        }
        public Vector2[] uv
        {
            set => RenderUtilsBoundary.Hit("mesh.uv", this, value);
        }
        public int[] triangles
        {
            set => RenderUtilsBoundary.Hit("mesh.triangles", this, value);
        }
        public Bounds bounds
        {
            set => RenderUtilsBoundary.Hit("mesh.bounds", this, value);
        }

        public void SetVertices(List<Vector3> values) => RenderUtilsBoundary.Hit("mesh.setvertices", this, values);

        public void SetUVs(int channel, List<Vector2> values) => RenderUtilsBoundary.Hit("mesh.setuvs", this, channel, values);

        public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds, int baseVertex) =>
            RenderUtilsBoundary.Hit("mesh.setindices", this, indices, topology, submesh, calculateBounds, baseVertex);

        public void UploadMeshData(bool markNoLongerReadable) => RenderUtilsBoundary.Hit("mesh.upload", this, markNoLongerReadable);

        public void RecalculateBounds(MeshUpdateFlags flags) => RenderUtilsBoundary.Hit("mesh.recalculate", this, flags);
    }

    public sealed partial class Material
    {
        public void EnableKeyword(string keyword) => RenderUtilsBoundary.Hit("material.enable", this, keyword);

        public void DisableKeyword(string keyword) => RenderUtilsBoundary.Hit("material.disable", this, keyword);
    }

    public sealed partial class MaterialPropertyBlock
    {
        public void SetTexture(int nameID, Texture value) => RenderUtilsBoundary.Hit("block.texture", this, nameID, value);
    }

    public static partial class Time
    {
        public static float Current;
        public static float time
        {
            get
            {
                RenderUtilsBoundary.Hit("time");
                return Current;
            }
        }
    }

    public sealed partial class Camera
    {
        public float Aspect = 1f;
        public int PixelWidth = 640,
            PixelHeight = 480;
        public float aspect
        {
            get
            {
                RenderUtilsBoundary.Hit("camera.aspect", this);
                return Aspect;
            }
        }
        public int pixelWidth
        {
            get
            {
                RenderUtilsBoundary.Hit("camera.pixelwidth", this);
                return PixelWidth;
            }
            set => PixelWidth = value;
        }
        public int pixelHeight
        {
            get
            {
                RenderUtilsBoundary.Hit("camera.pixelheight", this);
                return PixelHeight;
            }
            set => PixelHeight = value;
        }
    }

    public partial struct Matrix4x4
    {
        public static Matrix4x4 identity =>
            new()
            {
                m00 = 1f,
                m11 = 1f,
                m22 = 1f,
                m33 = 1f,
            };

        public static Matrix4x4 Ortho(float left, float right, float bottom, float top, float zNear, float zFar)
        {
            RenderUtilsBoundary.Hit("matrix.ortho", left, right, bottom, top, zNear, zFar);
            return RenderUtilsBoundary.OrthoResult;
        }

        public static Matrix4x4 Translate(Vector3 vector)
        {
            RenderUtilsBoundary.Hit("matrix.translate", vector);
            Matrix4x4 value = identity;
            value.m03 = vector.x;
            value.m13 = vector.y;
            value.m23 = vector.z;
            return value;
        }
    }
}

namespace UnityEngine.Rendering
{
    public enum RenderTextureSubElement
    {
        Color = 0,
        Depth = 1,
        Stencil = 2,
        Default = 3,
    }

    [Flags]
    public enum MeshUpdateFlags
    {
        Default = 0,
    }

    public sealed partial class CommandBuffer
    {
        public void SetGlobalTexture(int nameID, RenderTargetIdentifier value) =>
            RenderUtilsBoundary.Hit("command.globaltexture", this, nameID, value);

        public void SetGlobalTexture(int nameID, RenderTargetIdentifier value, RenderTextureSubElement element) =>
            RenderUtilsBoundary.Hit("command.globaltexture.element", this, nameID, value, element);

        public void SetRenderTarget(RenderTargetIdentifier value) => RenderUtilsBoundary.Hit("command.target", this, value);

        public void SetRenderTarget(RenderTargetIdentifier value, RenderBufferLoadAction load, RenderBufferStoreAction store) =>
            RenderUtilsBoundary.Hit("command.target.loadstore", this, value, load, store);

        public void SetRenderTarget(RenderTargetIdentifier[] values, RenderTargetIdentifier depth) =>
            RenderUtilsBoundary.Hit("command.targets", this, values, depth);

        public void SetViewport(Rect viewport) => RenderUtilsBoundary.Hit("command.viewport", this, viewport);

        public void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth = 1f, uint stencil = 0) =>
            RenderUtilsBoundary.Hit("command.clear.target", this, clearDepth, clearColor, backgroundColor, depth, stencil);

        public void SetViewProjectionMatrices(Matrix4x4 view, Matrix4x4 projection) =>
            RenderUtilsBoundary.Hit("command.viewprojection", this, view, projection);

        public void DrawMesh(
            Mesh mesh,
            Matrix4x4 matrix,
            Material material,
            int submeshIndex,
            int shaderPass,
            MaterialPropertyBlock properties
        ) => RenderUtilsBoundary.Hit("command.drawmesh", this, mesh, matrix, material, submeshIndex, shaderPass, properties);

        public void DrawProcedural(
            Matrix4x4 matrix,
            Material material,
            int shaderPass,
            MeshTopology topology,
            int vertexCount,
            int instanceCount,
            MaterialPropertyBlock properties
        ) =>
            RenderUtilsBoundary.Hit(
                "command.drawprocedural",
                this,
                matrix,
                material,
                shaderPass,
                topology,
                vertexCount,
                instanceCount,
                properties
            );
    }
}
