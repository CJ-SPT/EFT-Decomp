// REVIEWED GAME SOURCE. Native-backed texture atlas packing, mip copies and reference ownership.
// Evidence: evidence/renderstack-texture-atlas-recovery.json and renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003F2")]
internal sealed class Texture2DAtlas : IDisposable
{
    [Token(Token = "0x20003F3")]
    private readonly struct Region
    {
        [Token(Token = "0x40019B4")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private readonly int Page__BackingField;

        [Token(Token = "0x40019B5")]
        [FieldOffset(Offset = "0x4")]
        [CompilerGenerated]
        private readonly RectInt Rect__BackingField;

        [Token(Token = "0x1700096E")]
        public int Page
        {
            [Token(Token = "0x6001ABF")]
            [Address(RVA = "0xC34760", Offset = "0xC33160", VA = "0x180C34760")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06001ABF nativeRVA=0xC34760.
                // Evidence: evidence/renderstack-texture-atlas-native.json.
                return Page__BackingField;
            }
        }

        [Token(Token = "0x1700096F")]
        public RectInt Rect
        {
            [Token(Token = "0x6001AC0")]
            [Address(RVA = "0x16FE8F0", Offset = "0x16FD2F0", VA = "0x1816FE8F0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06001AC0 nativeRVA=0x16FE8F0.
                // Evidence: evidence/renderstack-texture-atlas-native.json.
                return Rect__BackingField;
            }
        }

        [Token(Token = "0x6001ABE")]
        [Address(RVA = "0x32FDF70", Offset = "0x32FC970", VA = "0x1832FDF70")]
        public Region(int page, RectInt rect)
        {
            // Reimplemented token=0x06001ABE nativeRVA=0x32FDF70.
            // Evidence: evidence/renderstack-texture-atlas-native.json.
            Page__BackingField = page;
            Rect__BackingField = rect;
        }

        [Token(Token = "0x6001AC1")]
        [Address(RVA = "0x4A92240", Offset = "0x4A90C40", VA = "0x184A92240")]
        public bool Fits(Vector2Int size)
        {
            // Reimplemented token=0x06001AC1 nativeRVA=0x4A92240.
            // Evidence: evidence/renderstack-texture-atlas-native.json.
            return Rect.width >= size.x && Rect.height >= size.y;
        }

        [Token(Token = "0x6001AC2")]
        [Address(RVA = "0x4A92300", Offset = "0x4A90D00", VA = "0x184A92300")]
        public bool IsBetterThan(Region other)
        {
            // Reimplemented token=0x06001AC2 nativeRVA=0x4A92300.
            // Evidence: evidence/renderstack-texture-atlas-native.json.
            return Page != other.Page
                ? Page < other.Page
                : unchecked(Rect.width * Rect.height) < unchecked(other.Rect.width * other.Rect.height);
        }

        [Token(Token = "0x6001AC3")]
        [Address(RVA = "0x4A92390", Offset = "0x4A90D90", VA = "0x184A92390")]
        public (Region, Region) Split(bool alongWidth)
        {
            // Reimplemented token=0x06001AC3 nativeRVA=0x4A92390.
            // Evidence: evidence/renderstack-texture-atlas-native.json.
            RectInt rect = Rect;
            Vector2Int size = alongWidth ? new Vector2Int(rect.width / 2, rect.height) : new Vector2Int(rect.width, rect.height / 2);
            Vector2Int offset = alongWidth ? new Vector2Int(size.x, 0) : new Vector2Int(0, size.y);
            return (new Region(Page, new RectInt(rect.position, size)), new Region(Page, new RectInt(rect.position + offset, size)));
        }
    }

    [Token(Token = "0x40019A5")]
    private const int BlockSize = 4;

    [Token(Token = "0x40019A6")]
    [FieldOffset(Offset = "0x10")]
    private readonly int _pageSize;

    [Token(Token = "0x40019A7")]
    [FieldOffset(Offset = "0x14")]
    private readonly int _minSize;

    [Token(Token = "0x40019A8")]
    [FieldOffset(Offset = "0x18")]
    private readonly int _pageMipCount;

    [Token(Token = "0x40019A9")]
    [FieldOffset(Offset = "0x1C")]
    private readonly TextureSamplerState _sampler;

    [Token(Token = "0x40019AA")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<Texture2D, Region> _regions = new Dictionary<Texture2D, Region>();

    [Token(Token = "0x40019AB")]
    [FieldOffset(Offset = "0x40")]
    private readonly Dictionary<Texture2D, int> _refs = new Dictionary<Texture2D, int>();

    [Token(Token = "0x40019AC")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<Region> _free = new List<Region>();

    [Token(Token = "0x40019AD")]
    [FieldOffset(Offset = "0x50")]
    private readonly HashSet<Texture2D> _dirty = new HashSet<Texture2D>();

    [Token(Token = "0x40019AE")]
    [FieldOffset(Offset = "0x58")]
    private Texture2DArray _array;

    [Token(Token = "0x40019AF")]
    [FieldOffset(Offset = "0x60")]
    private GraphicsFormat _format;

    [Token(Token = "0x40019B0")]
    [FieldOffset(Offset = "0x64")]
    private int _pageCount;

    [Token(Token = "0x40019B1")]
    [FieldOffset(Offset = "0x68")]
    private int _mipLimit;

    [Token(Token = "0x40019B2")]
    [FieldOffset(Offset = "0x6C")]
    private int _sourceMipLimit;

    [Token(Token = "0x40019B3")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private int MinMipLimit__BackingField;

    [Token(Token = "0x1700096C")]
    public Texture2DArray Array
    {
        [Token(Token = "0x6001AA6")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06001AA6 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._array;
        }
    }

    [Token(Token = "0x1700096D")]
    public int MinMipLimit
    {
        [Token(Token = "0x6001AA7")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001AA7 nativeRVA=0xFCDD40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MinMipLimit__BackingField;
        }
        [Token(Token = "0x6001AA8")]
        [Address(RVA = "0xFCDD50", Offset = "0xFCC750", VA = "0x180FCDD50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06001AA8 nativeRVA=0xFCDD50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.MinMipLimit__BackingField = value;
        }
    }

    [Token(Token = "0x6001AA9")]
    [Address(RVA = "0x4A8F300", Offset = "0x4A8DD00", VA = "0x184A8F300")]
    public Texture2DAtlas(int pageSize, int minSize, TextureSamplerState sampler)
    {
        // Reimplemented token=0x06001AA9 nativeRVA=0x4A8F300.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        if (
            (pageSize & unchecked(pageSize - 1)) != 0
            || (minSize & unchecked(minSize - 1)) != 0
            || minSize < BlockSize
            || minSize > pageSize
        )
        {
            throw new ArgumentException("[rs] Texture2DAtlas requires power of two sizes with minSize in [4, pageSize].");
        }
        _pageSize = pageSize;
        _minSize = minSize;
        _pageMipCount = unchecked(Mathf.RoundToInt(Mathf.Log(minSize / BlockSize, 2f)) + 1);
        _sampler = sampler;
    }

    [Token(Token = "0x6001AAA")]
    [Address(RVA = "0x4A8F6B0", Offset = "0x4A8E0B0", VA = "0x184A8F6B0")]
    public void Add(Texture2D texture)
    {
        // Reimplemented token=0x06001AAA nativeRVA=0x4A8F6B0.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        if (!texture)
        {
            throw new ArgumentException("[rs] Texture2DAtlas requires a valid Texture2D.", nameof(texture));
        }
        if (_refs.TryGetValue(texture, out int count))
        {
            _refs[texture] = unchecked(count + 1);
        }
        else
        {
            Place(texture);
            _refs.Add(texture, 1);
            _sourceMipLimit = Math.Max(_sourceMipLimit, Texture2DList.GetTextureMipLimit(texture));
        }
    }

    [Token(Token = "0x6001AAB")]
    [Address(RVA = "0x4A8F930", Offset = "0x4A8E330", VA = "0x184A8F930")]
    public void RemoveRef(Texture2D texture)
    {
        // Reimplemented token=0x06001AAB nativeRVA=0x4A8F930.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        int count = unchecked(_refs[texture] - 1);
        if (count > 0)
        {
            _refs[texture] = count;
            return;
        }
        _refs.Remove(texture);
        _free.Add(_regions[texture]);
        _regions.Remove(texture);
        _dirty.Remove(texture);
    }

    [Token(Token = "0x6001AAC")]
    [Address(RVA = "0x4A8FB80", Offset = "0x4A8E580", VA = "0x184A8FB80")]
    public void Invalidate(Texture2D texture)
    {
        // Reimplemented token=0x06001AAC nativeRVA=0x4A8FB80.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        if (_regions.TryGetValue(texture, out Region region))
        {
            if (region.Rect.size != Size(texture))
            {
                Place(texture);
            }
            else
            {
                _dirty.Add(texture);
            }
        }
    }

    [Token(Token = "0x6001AAD")]
    [Address(RVA = "0x4A8FD20", Offset = "0x4A8E720", VA = "0x184A8FD20")]
    public Vector4 ScaleOffset(Texture2D texture)
    {
        // Reimplemented token=0x06001AAD nativeRVA=0x4A8FD20.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        RectInt rect = _regions[texture].Rect;
        float pageSize = _pageSize;
        return new Vector4(rect.width / pageSize, rect.height / pageSize, rect.x / pageSize, rect.y / pageSize);
    }

    [Token(Token = "0x6001AAE")]
    [Address(RVA = "0x4A8FEA0", Offset = "0x4A8E8A0", VA = "0x184A8FEA0")]
    public int Page(Texture2D texture)
    {
        // Reimplemented token=0x06001AAE nativeRVA=0x4A8FEA0.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        return _regions[texture].Page;
    }

    [Token(Token = "0x6001AAF")]
    [Address(RVA = "0x4A8FF40", Offset = "0x4A8E940", VA = "0x184A8FF40")]
    public bool UpdateIfNeeded(out bool textureArrayChanged)
    {
        // Reimplemented token=0x06001AAF nativeRVA=0x4A8FF40.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        textureArrayChanged = false;
        if (_regions.Count == 0)
        {
            return false;
        }
        int mipLimit = GetArrayMipLimit();
        if (!_array || _array.depth != _pageCount || mipLimit != _mipLimit)
        {
            RebuildArray(mipLimit);
            textureArrayChanged = true;
        }
        if (_dirty.Count == 0)
        {
            return textureArrayChanged;
        }
        foreach (Texture2D texture in _dirty)
        {
            if (texture)
            {
                CopyToPage(texture, _regions[texture]);
            }
        }
        _dirty.Clear();
        return true;
    }

    [Token(Token = "0x6001AB0")]
    [Address(RVA = "0x4A90380", Offset = "0x4A8ED80", VA = "0x184A90380", Slot = "4")]
    public void Dispose()
    {
        // Reimplemented token=0x06001AB0 nativeRVA=0x4A90380.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        RenderStackUtils.SafeDestroy(_array);
        _array = null;
    }

    [Token(Token = "0x6001AB1")]
    [Address(RVA = "0x4A90430", Offset = "0x4A8EE30", VA = "0x184A90430")]
    private static Vector2Int Size(Texture2D texture)
    {
        // Reimplemented token=0x06001AB1 nativeRVA=0x4A90430.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        return new Vector2Int(texture.width, texture.height);
    }

    [Token(Token = "0x6001AB2")]
    [Address(RVA = "0x4A90480", Offset = "0x4A8EE80", VA = "0x184A90480")]
    private void Place(Texture2D texture)
    {
        // Reimplemented token=0x06001AB2 nativeRVA=0x4A90480.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        Validate(texture);
        if (_regions.TryGetValue(texture, out Region previous))
        {
            _free.Add(previous);
        }
        _regions[texture] = Allocate(Size(texture));
        _dirty.Add(texture);
    }

    [Token(Token = "0x6001AB3")]
    [Address(RVA = "0x4A906C0", Offset = "0x4A8F0C0", VA = "0x184A906C0")]
    public void Validate(Texture2D texture)
    {
        // Reimplemented token=0x06001AB3 nativeRVA=0x4A906C0.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        if (!IsRegionSize(texture.width) || !IsRegionSize(texture.height))
        {
            throw new ArgumentException(
                string.Format("[rs] Texture '{0}' sides must be powers of two in [{1}, {2}].", texture.name, _minSize, _pageSize),
                nameof(texture)
            );
        }
        if (_format == GraphicsFormat.None)
        {
            _format = texture.graphicsFormat;
        }
        else if (texture.graphicsFormat != _format)
        {
            throw new ArgumentException(
                string.Format("[rs] Texture '{0}' does not match the atlas format {1}.", texture.name, _format),
                nameof(texture)
            );
        }
    }

    [Token(Token = "0x6001AB4")]
    [Address(RVA = "0x4A908F0", Offset = "0x4A8F2F0", VA = "0x184A908F0")]
    private bool IsRegionSize(int size)
    {
        // Reimplemented token=0x06001AB4 nativeRVA=0x4A908F0.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        return (size & unchecked(size - 1)) == 0 && size >= _minSize && size <= _pageSize;
    }

    [Token(Token = "0x6001AB5")]
    [Address(RVA = "0x4A90910", Offset = "0x4A8F310", VA = "0x184A90910")]
    private Region Allocate(Vector2Int size)
    {
        // Reimplemented token=0x06001AB5 nativeRVA=0x4A90910.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        int index = BestFree(size);
        Region region = index >= 0 ? TakeFree(index) : AddPage();
        while (region.Rect.size != size)
        {
            int heightRatio = region.Rect.height / size.y;
            bool alongWidth = region.Rect.width / size.x >= heightRatio;
            (Region first, Region second) = region.Split(alongWidth);
            _free.Add(second);
            region = first;
        }
        return region;
    }

    [Token(Token = "0x6001AB6")]
    [Address(RVA = "0x4A90C30", Offset = "0x4A8F630", VA = "0x184A90C30")]
    private int BestFree(Vector2Int size)
    {
        // Reimplemented token=0x06001AB6 nativeRVA=0x4A90C30.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        int best = -1;
        for (int i = 0; i < _free.Count; i++)
        {
            if (_free[i].Fits(size) && (best < 0 || _free[i].IsBetterThan(_free[best])))
            {
                best = i;
            }
        }
        return best;
    }

    [Token(Token = "0x6001AB7")]
    [Address(RVA = "0x4A90EF0", Offset = "0x4A8F8F0", VA = "0x184A90EF0")]
    private Region TakeFree(int index)
    {
        // Reimplemented token=0x06001AB7 nativeRVA=0x4A90EF0.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        Region region = _free[index];
        _free.RemoveAt(index);
        return region;
    }

    [Token(Token = "0x6001AB8")]
    [Address(RVA = "0x4A90FD0", Offset = "0x4A8F9D0", VA = "0x184A90FD0")]
    private Region AddPage()
    {
        // Reimplemented token=0x06001AB8 nativeRVA=0x4A90FD0.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        int page = _pageCount;
        _pageCount = unchecked(page + 1);
        return new Region(page, new RectInt(0, 0, _pageSize, _pageSize));
    }

    [Token(Token = "0x6001AB9")]
    [Address(RVA = "0x4A91010", Offset = "0x4A8FA10", VA = "0x184A91010")]
    private int GetArrayMipLimit()
    {
        // Reimplemented token=0x06001AB9 nativeRVA=0x4A91010.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        int mipLimit = Math.Max(MinMipLimit, _sourceMipLimit);
        return mipLimit < 0 ? 0 : Math.Min(mipLimit, unchecked(_pageMipCount - 1));
    }

    [Token(Token = "0x6001ABA")]
    [Address(RVA = "0x4A91030", Offset = "0x4A8FA30", VA = "0x184A91030")]
    private void RebuildArray(int mipLimit)
    {
        // Reimplemented token=0x06001ABA nativeRVA=0x4A91030.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        Texture2DArray previous = _array;
        _array = CreateArray(mipLimit);
        if (previous && mipLimit >= _mipLimit)
        {
            CopyPages(previous, _array, unchecked(mipLimit - _mipLimit));
        }
        else
        {
            _dirty.UnionWith(_regions.Keys);
        }
        RenderStackUtils.SafeDestroy(previous);
        _mipLimit = mipLimit;
    }

    [Token(Token = "0x6001ABB")]
    [Address(RVA = "0x4A91420", Offset = "0x4A8FE20", VA = "0x184A91420")]
    private Texture2DArray CreateArray(int mipLimit)
    {
        // Reimplemented token=0x06001ABB nativeRVA=0x4A91420.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        int size = _pageSize >> mipLimit;
        Texture2DArray array = new Texture2DArray(
            size,
            size,
            _pageCount,
            _format,
            (TextureCreationFlags)5,
            unchecked(_pageMipCount - mipLimit),
            default
        );
        array.hideFlags = (HideFlags)61;
        _sampler.Apply(array);
        array.Apply(false, true);
        return array;
    }

    [Token(Token = "0x6001ABC")]
    [Address(RVA = "0x4A91530", Offset = "0x4A8FF30", VA = "0x184A91530")]
    private static void CopyPages(Texture2DArray source, Texture2DArray destination, int mipOffset)
    {
        // Reimplemented token=0x06001ABC nativeRVA=0x4A91530.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        for (int page = 0; page < source.depth; page++)
        {
            for (int mip = 0; mip < destination.mipmapCount; mip++)
            {
                int size = destination.width >> mip;
                Graphics.CopyTexture(source, page, unchecked(mip + mipOffset), 0, 0, size, size, destination, page, mip, 0, 0);
            }
        }
    }

    [Token(Token = "0x6001ABD")]
    [Address(RVA = "0x4A916E0", Offset = "0x4A900E0", VA = "0x184A916E0")]
    private void CopyToPage(Texture2D texture, Region region)
    {
        // Reimplemented token=0x06001ABD nativeRVA=0x4A916E0.
        // Evidence: evidence/renderstack-texture-atlas-native.json.
        int mipOffset = unchecked(_mipLimit - Texture2DList.GetTextureMipLimit(texture));
        int mipCount = Math.Min(unchecked(texture.mipmapCount - _mipLimit), _array.mipmapCount);
        RectInt rect = region.Rect;
        int page = region.Page;
        for (int mip = 0; mip < mipCount; mip++)
        {
            int shift = unchecked(_mipLimit + mip);
            Graphics.CopyTexture(
                texture,
                0,
                unchecked(mipOffset + mip),
                0,
                0,
                rect.width >> shift,
                rect.height >> shift,
                _array,
                page,
                mip,
                rect.x >> shift,
                rect.y >> shift
            );
        }
    }
}
