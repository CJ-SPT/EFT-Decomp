// Explicit engine, GPU and math recording boundaries. No original engine/native code executes.
using System;
using System.Collections.Generic;

namespace Unity.Collections
{
    public partial struct NativeList<T>
        where T : struct { }
}

namespace UnityEngine.Jobs
{
    public partial struct TransformAccessArray { }
}

namespace UnityEngine
{
    public partial struct Rect { }

    public sealed partial class Mesh : Object { }

    public enum RenderTextureFormat
    {
        ARGB32 = 0,
        ARGBHalf = 2,
    }

    public enum FilterMode
    {
        Point = 0,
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
    }

    public struct Vector2Int : IEquatable<Vector2Int>
    {
        public int x,
            y;

        public Vector2Int(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public bool Equals(Vector2Int other) => x == other.x && y == other.y;

        public override bool Equals(object other) => other is Vector2Int v && Equals(v);

        public override int GetHashCode() => HashCode.Combine(x, y);

        public static bool operator ==(Vector2Int a, Vector2Int b) => a.Equals(b);

        public static bool operator !=(Vector2Int a, Vector2Int b) => !a.Equals(b);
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

        public static implicit operator Vector3(Vector4 v) => new(v.x, v.y, v.z);
    }

    public struct Plane
    {
        public Vector3 normal;
        public float distance;

        public Plane(Vector3 normal, float distance)
        {
            this.normal = normal;
            this.distance = distance;
        }
    }

    public partial struct Matrix4x4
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
        public float this[int row, int col]
        {
            get =>
                (row + col * 4) switch
                {
                    0 => m00,
                    1 => m10,
                    2 => m20,
                    3 => m30,
                    4 => m01,
                    5 => m11,
                    6 => m21,
                    7 => m31,
                    8 => m02,
                    9 => m12,
                    10 => m22,
                    11 => m32,
                    12 => m03,
                    13 => m13,
                    14 => m23,
                    15 => m33,
                    _ => throw new IndexOutOfRangeException(),
                };
            set
            {
                switch (row + col * 4)
                {
                    case 0:
                        m00 = value;
                        break;
                    case 1:
                        m10 = value;
                        break;
                    case 2:
                        m20 = value;
                        break;
                    case 3:
                        m30 = value;
                        break;
                    case 4:
                        m01 = value;
                        break;
                    case 5:
                        m11 = value;
                        break;
                    case 6:
                        m21 = value;
                        break;
                    case 7:
                        m31 = value;
                        break;
                    case 8:
                        m02 = value;
                        break;
                    case 9:
                        m12 = value;
                        break;
                    case 10:
                        m22 = value;
                        break;
                    case 11:
                        m32 = value;
                        break;
                    case 12:
                        m03 = value;
                        break;
                    case 13:
                        m13 = value;
                        break;
                    case 14:
                        m23 = value;
                        break;
                    case 15:
                        m33 = value;
                        break;
                    default:
                        throw new IndexOutOfRangeException();
                }
            }
        }

        public static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b)
        {
            Boundary.Hit("matrix.multiply");
            Matrix4x4 result = default;
            for (int row = 0; row < 4; row++)
            for (int col = 0; col < 4; col++)
                result[row, col] = ((a[row, 0] * b[0, col] + a[row, 1] * b[1, col]) + a[row, 2] * b[2, col]) + a[row, 3] * b[3, col];
            return result;
        }
    }

    public static class Mathf
    {
        public const float Deg2Rad = 0.01745329238474369f;

        public static int Max(int a, int b) => a > b ? a : b;

        public static float Max(float a, float b) => a > b ? a : b;
    }

    public static class GL
    {
        public static Func<Matrix4x4, bool, Matrix4x4> Project = (m, _) => m;

        public static Matrix4x4 GetGPUProjectionMatrix(Matrix4x4 matrix, bool renderIntoTexture)
        {
            Boundary.Hit("projection:" + renderIntoTexture);
            return Project(matrix, renderIntoTexture);
        }
    }

    public static class GeometryUtility
    {
        public static Matrix4x4 LastMatrix;
        public static Plane[] Output = new Plane[6];

        public static void CalculateFrustumPlanes(in Matrix4x4 matrix, Span<Plane> planes)
        {
            Boundary.Hit("frustum:" + planes.Length);
            LastMatrix = matrix;
            if (planes.Length < 6)
                throw new ArgumentException("fixture requires six planes");
            Output.AsSpan().CopyTo(planes);
        }
    }

    public sealed class Transform : Object
    {
        public Vector3 Position;
        public Vector3 position
        {
            get
            {
                Boundary.Hit("transform.position");
                return Position;
            }
        }
    }

    public class Component : Object
    {
        public Transform Transform = new();
        public Transform transform
        {
            get
            {
                Boundary.Hit("camera.transform");
                return Transform;
            }
        }
    }

    public sealed partial class Camera : Component
    {
        public RenderTexture Target;
        public Queue<RenderTexture> TargetReads = new();
        public Matrix4x4 View,
            Projection,
            NonJittered;
        public float FieldOfView = 90f,
            Near = .25f,
            Far = 100f,
            OrthoSize = 2f;
        public bool Orthographic;
        public Queue<bool> OrthographicReads = new();
        public RenderTexture targetTexture
        {
            get
            {
                Boundary.Hit("camera.target.get");
                return TargetReads.Count != 0 ? TargetReads.Dequeue() : Target;
            }
            set
            {
                Boundary.Hit("camera.target.set:" + (value is null ? "null" : value.Label));
                Target = value;
            }
        }
        public Matrix4x4 worldToCameraMatrix
        {
            get
            {
                Boundary.Hit("camera.view");
                return View;
            }
        }
        public Matrix4x4 projectionMatrix
        {
            get
            {
                Boundary.Hit("camera.projection");
                return Projection;
            }
        }
        public Matrix4x4 nonJitteredProjectionMatrix
        {
            get
            {
                Boundary.Hit("camera.nonJittered");
                return NonJittered;
            }
        }
        public float fieldOfView
        {
            get
            {
                Boundary.Hit("camera.fov");
                return FieldOfView;
            }
            set
            {
                Boundary.Hit("camera.fov.set:" + value);
                FieldOfView = value;
            }
        }
        public float nearClipPlane
        {
            get
            {
                Boundary.Hit("camera.near");
                return Near;
            }
            set
            {
                Boundary.Hit("camera.near.set:" + value);
                Near = value;
            }
        }
        public float farClipPlane
        {
            get
            {
                Boundary.Hit("camera.far");
                return Far;
            }
            set
            {
                Boundary.Hit("camera.far.set:" + value);
                Far = value;
            }
        }
        public bool orthographic
        {
            get
            {
                Boundary.Hit("camera.ortho");
                return OrthographicReads.Count != 0 ? OrthographicReads.Dequeue() : Orthographic;
            }
            set
            {
                Boundary.Hit("camera.ortho.set:" + value);
                Orthographic = value;
            }
        }
        public float orthographicSize
        {
            get
            {
                Boundary.Hit("camera.orthoSize");
                return OrthoSize;
            }
        }
    }

    public static class QualitySettings
    {
        public static float Bias = 2f;
        public static float lodBias
        {
            get
            {
                Boundary.Hit("lodBias");
                return Bias;
            }
        }
    }

    public static partial class Time
    {
        public static int Frame;
        public static readonly Queue<int> Reads = new();
        public static int frameCount
        {
            get
            {
                Boundary.Hit("frame");
                return Reads.Count != 0 ? Reads.Dequeue() : Frame;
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
                Boundary.Hit("isPlaying");
                return Playing;
            }
        }
    }

    public class Texture : Object
    {
        protected int Width,
            Height;
        public virtual int width
        {
            get
            {
                Boundary.Hit("width.get");
                return Width;
            }
            set
            {
                Boundary.Hit("width.set:" + value);
                Width = value;
            }
        }
        public virtual int height
        {
            get
            {
                Boundary.Hit("height.get");
                return Height;
            }
            set
            {
                Boundary.Hit("height.set:" + value);
                Height = value;
            }
        }
        private FilterMode filter;
        public FilterMode filterMode
        {
            get => filter;
            set
            {
                Boundary.Hit("filter:" + (int)value);
                filter = value;
            }
        }
    }

    public sealed class RenderTexture : Texture
    {
        public static readonly List<RenderTexture> Created = new();
        public readonly int Depth;
        public readonly RenderTextureFormat Format;
        public bool Allocated;
        private bool randomWrite;
        public bool enableRandomWrite
        {
            get => randomWrite;
            set
            {
                Boundary.Hit("randomWrite:" + value);
                randomWrite = value;
            }
        }

        public RenderTexture(int width, int height, int depth, RenderTextureFormat format)
        {
            Width = width;
            Height = height;
            Depth = depth;
            Format = format;
            Created.Add(this);
            Label = "rt" + Created.Count;
            Boundary.Hit($"texture.ctor:{width}:{height}:{depth}:{(int)format}");
        }

        public bool Create()
        {
            Boundary.Hit("texture.create");
            Allocated = true;
            return true;
        }

        public void Release()
        {
            Boundary.Hit("texture.release");
            Allocated = false;
        }

        public RenderTextureDescriptor descriptor
        {
            get
            {
                Boundary.Hit("descriptor");
                return new RenderTextureDescriptor()
                {
                    width = Width,
                    height = Height,
                    depthBufferBits = Depth,
                    colorFormat = Format,
                };
            }
        }
    }
}

namespace UnityEngine.Rendering
{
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
}
