// Recording boundaries for engine textures, GPU submission and destruction. No original engine or GPU code executes.
using System;
using System.Collections.Generic;
using System.Linq;

internal static class Trace
{
    internal static readonly List<string> Events = new();
    internal static Action<string, object> Calling;

    internal static void Call(string name, object value = null)
    {
        Events.Add(name);
        Calling?.Invoke(name, value);
    }

    internal static void Reset()
    {
        Events.Clear();
        Calling = null;
        UnityEngine.Graphics.Copies.Clear();
        UnityEngine.Graphics.RegionCopies.Clear();
        UnityEngine.Texture2DArray.Created.Clear();
        UnityEngine.ComputeBuffer.Created.Clear();
    }
}

namespace UnityEngine.Experimental.Rendering
{
    public enum GraphicsFormat
    {
        None,
        R8G8B8A8_UNorm = 8,
        R8G8B8A8_SRGB = 9,
    }

    [Flags]
    public enum TextureCreationFlags
    {
        None = 0,
        MipChain = 1,
        DontUploadUponCreate = 4,
    }
}

namespace UnityEngine.Rendering
{
    [Flags]
    public enum CopyTextureSupport
    {
        None = 0,
        Basic = 1,
        Copy3D = 2,
        DifferentTypes = 4,
    }

    public sealed class GraphicsTexture
    {
        public readonly UnityEngine.Texture Owner;

        public GraphicsTexture(UnityEngine.Texture owner)
        {
            Owner = owner;
        }
    }
}

namespace UnityEngine
{
    public readonly struct Vector2Int : IEquatable<Vector2Int>
    {
        public readonly int x,
            y;

        public Vector2Int(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public static Vector2Int operator +(Vector2Int a, Vector2Int b) => new(unchecked(a.x + b.x), unchecked(a.y + b.y));

        public static bool operator ==(Vector2Int a, Vector2Int b) => a.x == b.x && a.y == b.y;

        public static bool operator !=(Vector2Int a, Vector2Int b) => !(a == b);

        public bool Equals(Vector2Int other) => this == other;

        public override bool Equals(object value) => value is Vector2Int other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(x, y);
    }

    public readonly struct RectInt
    {
        public readonly int x,
            y,
            width,
            height;

        public RectInt(int x, int y, int width, int height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
        }

        public RectInt(Vector2Int position, Vector2Int size)
            : this(position.x, position.y, size.x, size.y) { }

        public Vector2Int position => new(x, y);
        public Vector2Int size => new(width, height);
    }

    public enum FilterMode
    {
        Point,
        Bilinear,
        Trilinear,
    }

    public enum TextureWrapMode
    {
        Repeat,
        Clamp,
        Mirror,
        MirrorOnce,
    }

    [Flags]
    public enum HideFlags
    {
        None = 0,
        HideAndDontSave = 61,
    }

    public enum ComputeBufferType
    {
        Default = 0,
        Structured = 16,
    }

    public readonly struct MipmapLimitDescriptor { }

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

    public class Object
    {
        private static int nextId;
        public readonly int InstanceId = ++nextId;
        public bool NativeAlive = true;
        public string Label = "texture";
        public string name
        {
            get
            {
                Trace.Call("name", this);
                return Label;
            }
        }
        public HideFlags Flags;
        public HideFlags hideFlags
        {
            get => Flags;
            set
            {
                Trace.Call("hideFlags", this);
                Flags = value;
            }
        }

        public static implicit operator bool(Object value) => value is not null && value.NativeAlive;

        public override int GetHashCode() => InstanceId;

        public override bool Equals(object value) => value is Object other && other.InstanceId == InstanceId;
    }

    public class Texture : Object
    {
        public int Width = 16,
            Height = 8,
            Mips = 4;
        public Experimental.Rendering.GraphicsFormat Format = Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm;
        public bool SRGB;
        public Func<int> MipsRead;
        public Func<Rendering.GraphicsTexture> GraphicsRead;
        private readonly Rendering.GraphicsTexture graphics;

        public Texture()
        {
            graphics = new(this);
        }

        public virtual int width
        {
            get
            {
                Trace.Call("width", this);
                return Width;
            }
        }
        public virtual int height
        {
            get
            {
                Trace.Call("height", this);
                return Height;
            }
        }
        public virtual Experimental.Rendering.GraphicsFormat graphicsFormat
        {
            get
            {
                Trace.Call("format", this);
                return Format;
            }
        }
        public int mipmapCount
        {
            get
            {
                Trace.Call("mips", this);
                return MipsRead?.Invoke() ?? Mips;
            }
        }
        public bool isDataSRGB
        {
            get
            {
                Trace.Call("srgb", this);
                return SRGB;
            }
        }
        public Rendering.GraphicsTexture graphicsTexture
        {
            get
            {
                Trace.Call("graphics", this);
                return GraphicsRead?.Invoke() ?? graphics;
            }
        }
        public FilterMode Filter;
        public TextureWrapMode U,
            V,
            W;
        public int Aniso;
        public float Bias;
        public FilterMode filterMode
        {
            get => Filter;
            set
            {
                Trace.Call("filter", this);
                Filter = value;
            }
        }
        public TextureWrapMode wrapModeU
        {
            get => U;
            set
            {
                Trace.Call("wrapU", this);
                U = value;
            }
        }
        public TextureWrapMode wrapModeV
        {
            get => V;
            set
            {
                Trace.Call("wrapV", this);
                V = value;
            }
        }
        public TextureWrapMode wrapModeW
        {
            get => W;
            set
            {
                Trace.Call("wrapW", this);
                W = value;
            }
        }
        public int anisoLevel
        {
            get => Aniso;
            set
            {
                Trace.Call("aniso", this);
                Aniso = value;
            }
        }
        public float mipMapBias
        {
            get => Bias;
            set
            {
                Trace.Call("bias", this);
                Bias = value;
            }
        }
    }

    public sealed class Texture2D : Texture
    {
        public int ActiveMip;
        public int activeMipmapLimit
        {
            get
            {
                Trace.Call("activeMip", this);
                return ActiveMip;
            }
        }
    }

    public sealed class Texture2DArray : Texture
    {
        public static readonly List<Texture2DArray> Created = new();
        public readonly int Depth;
        public readonly Experimental.Rendering.TextureCreationFlags CreationFlags;
        public bool Applied,
            UpdateMipmaps,
            MadeUnreadable;

        public Texture2DArray(
            int width,
            int height,
            int depth,
            Experimental.Rendering.GraphicsFormat format,
            Experimental.Rendering.TextureCreationFlags flags,
            int mipCount,
            MipmapLimitDescriptor mipmapLimitDescriptor
        )
        {
            Width = width;
            Height = height;
            Depth = depth;
            Format = format;
            CreationFlags = flags;
            Mips = mipCount;
            Trace.Call("arrayCtor", this);
            Created.Add(this);
        }

        public int depth
        {
            get
            {
                Trace.Call("depth", this);
                return Depth;
            }
        }

        public void Apply(bool updateMipmaps, bool makeNoLongerReadable)
        {
            Trace.Call("arrayApply", this);
            Applied = true;
            UpdateMipmaps = updateMipmaps;
            MadeUnreadable = makeNoLongerReadable;
        }
    }

    public static class Graphics
    {
        public readonly record struct RegionCopyRecord(
            Texture Source,
            int SourceSlice,
            int SourceMip,
            int SourceX,
            int SourceY,
            int Width,
            int Height,
            Texture Destination,
            int DestinationSlice,
            int DestinationMip,
            int DestinationX,
            int DestinationY
        );

        public static readonly List<RegionCopyRecord> RegionCopies = new();

        public static void CopyTexture(
            Texture src,
            int srcElement,
            int srcMip,
            int srcX,
            int srcY,
            int srcWidth,
            int srcHeight,
            Texture dst,
            int dstElement,
            int dstMip,
            int dstX,
            int dstY
        )
        {
            var copy = new RegionCopyRecord(src, srcElement, srcMip, srcX, srcY, srcWidth, srcHeight, dst, dstElement, dstMip, dstX, dstY);
            Trace.Call("regionCopy", copy);
            RegionCopies.Add(copy);
        }

        public readonly record struct CopyRecord(
            Rendering.GraphicsTexture Source,
            int SourceSlice,
            int SourceMip,
            Rendering.GraphicsTexture Destination,
            int DestinationSlice,
            int DestinationMip
        );

        public static readonly List<CopyRecord> Copies = new();

        public static void CopyTexture(
            Rendering.GraphicsTexture src,
            int srcElement,
            int srcMip,
            Rendering.GraphicsTexture dst,
            int dstElement,
            int dstMip
        )
        {
            var copy = new CopyRecord(src, srcElement, srcMip, dst, dstElement, dstMip);
            Trace.Call("copy", copy);
            Copies.Add(copy);
        }
    }

    public static class SystemInfo
    {
        public static bool Supports = true;
        public static Rendering.CopyTextureSupport CopySupport = Rendering.CopyTextureSupport.DifferentTypes;
        public static int MaxSlices = 64;
        public static bool supports2DArrayTextures
        {
            get
            {
                Trace.Call("supports");
                return Supports;
            }
        }
        public static Rendering.CopyTextureSupport copyTextureSupport
        {
            get
            {
                Trace.Call("copySupport");
                return CopySupport;
            }
        }
        public static int maxTextureArraySlices
        {
            get
            {
                Trace.Call("maxSlices");
                return MaxSlices;
            }
        }
    }

    public static class QualitySettings
    {
        public static int GlobalMip;
        public static int globalTextureMipmapLimit
        {
            get
            {
                Trace.Call("globalMip");
                return GlobalMip;
            }
        }
    }

    public static class Mathf
    {
        public static float Log(float value, float basis) => (float)Math.Log((double)value, (double)basis);

        public static int RoundToInt(float value) => unchecked((int)Math.Round((double)value));

        public static int NextPowerOfTwo(int value)
        {
            unchecked
            {
                value--;
                value |= value >> 16;
                value |= value >> 8;
                value |= value >> 4;
                value |= value >> 2;
                value |= value >> 1;
                return value + 1;
            }
        }
    }

    public sealed class ComputeBuffer : IDisposable
    {
        public static readonly List<ComputeBuffer> Created = new();
        public readonly int Count,
            Stride;
        public readonly ComputeBufferType Type;
        public bool Disposed;
        public Array Data;

        public ComputeBuffer(int count, int stride, ComputeBufferType type)
        {
            Count = count;
            Stride = stride;
            Type = type;
            Trace.Call("bufferCtor", this);
            Created.Add(this);
        }

        public void Dispose()
        {
            Trace.Call("bufferDispose", this);
            Disposed = true;
        }

        public void SetData<T>(List<T> data)
            where T : struct
        {
            Trace.Call("setData", this);
            Data = data.ToArray();
        }
    }
}

namespace RenderStackStructure.Utils
{
    public static class RenderStackUtils
    {
        public static void SafeDestroy(UnityEngine.Object value)
        {
            Trace.Call("destroy", value);
            if (value is not null)
                value.NativeAlive = false;
        }
    }
}
