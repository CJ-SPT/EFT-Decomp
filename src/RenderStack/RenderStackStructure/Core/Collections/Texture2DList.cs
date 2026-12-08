// REVIEWED GAME SOURCE. Native-backed texture list storage, descriptors and sampling.
// Evidence: evidence/renderstack-texture-lists-recovery.json and renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003F5")]
internal sealed class Texture2DList : IDisposable
{
    [Token(Token = "0x40019BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Texture2DDescriptor _descriptor;

    [Token(Token = "0x40019BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    private readonly TextureSamplerState? _sampler;

    [Token(Token = "0x40019BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly bool _exactCapacity;

    [Token(Token = "0x40019BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly List<Texture2D> _textures = new List<Texture2D>();

    [Token(Token = "0x40019C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly Dictionary<Texture2D, int> _slices = new Dictionary<Texture2D, int>();

    [Token(Token = "0x40019C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly Dictionary<Texture2D, int> _refs = new Dictionary<Texture2D, int>();

    [Token(Token = "0x40019C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly HashSet<int> _dirtySlices = new HashSet<int>();

    [Token(Token = "0x40019C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly Stack<int> _freeSlices = new Stack<int>();

    [Token(Token = "0x40019C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private Texture2DArray _array;

    [Token(Token = "0x40019C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private Texture2DArray _pendingArray;

    [Token(Token = "0x40019C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private int _capacity;

    [Token(Token = "0x40019C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    private int _mipLimit = -1;

    [Token(Token = "0x40019C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private bool _mipLimitDirty = true;

    [Token(Token = "0x40019C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x89")]
    private bool _rebuildRequested;

    [Token(Token = "0x40019CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8A")]
    private bool _disposed;

    [Token(Token = "0x17000972")]
    public int Count
    {
        [Token(Token = "0x6001ACC")]
        [Address(RVA = "0x4A92890", Offset = "0x4A91290", VA = "0x184A92890")]
        get
        {
            // Reimplemented token=0x06001ACC nativeRVA=0x4A92890.
            // Evidence: evidence/renderstack-texture-lists-native.json.
            return _refs.Count;
        }
    }

    [Token(Token = "0x17000973")]
    public Texture2DArray Array
    {
        [Token(Token = "0x6001ACD")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06001ACD nativeRVA=0x6F3AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._array;
        }
    }

    [Token(Token = "0x6001ACE")]
    [Address(RVA = "0x4A928E0", Offset = "0x4A912E0", VA = "0x184A928E0")]
    public Texture2DList(Texture2DDescriptor descriptor, TextureSamplerState? sampler = null, bool exactCapacity = false)
    {
        // Reimplemented token=0x06001ACE nativeRVA=0x4A928E0.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        if (!descriptor.IsValid)
        {
            throw new ArgumentException("[rs] Texture list requires a valid texture descriptor.", nameof(descriptor));
        }
        _descriptor = descriptor;
        _sampler = sampler;
        _exactCapacity = exactCapacity;
    }

    [Token(Token = "0x6001ACF")]
    [Address(RVA = "0x4A92CB0", Offset = "0x4A916B0", VA = "0x184A92CB0")]
    public int Add(Texture2D texture)
    {
        // Reimplemented token=0x06001ACF nativeRVA=0x4A92CB0.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        if (!texture)
        {
            throw new ArgumentException("[rs] Texture list requires a valid Texture2D.", nameof(texture));
        }
        if (_refs.TryGetValue(texture, out int count))
        {
            _refs[texture] = unchecked(count + 1);
            return _slices[texture];
        }
        if (!Texture2DDescriptor.From(texture).Equals(_descriptor))
        {
            throw new ArgumentException(
                "[rs] Texture '" + texture.name + "' does not match this texture list descriptor.",
                nameof(texture)
            );
        }
        int slice;
        if (_freeSlices.Count == 0)
        {
            slice = _textures.Count;
            _textures.Add(texture);
        }
        else
        {
            slice = _freeSlices.Pop();
            _textures[slice] = texture;
        }
        _slices.Add(texture, slice);
        _refs.Add(texture, 1);
        _mipLimitDirty = true;
        _dirtySlices.Add(slice);
        if (_textures.Count > _capacity)
        {
            _rebuildRequested = true;
        }
        return slice;
    }

    [Token(Token = "0x6001AD0")]
    [Address(RVA = "0x4A931E0", Offset = "0x4A91BE0", VA = "0x184A931E0")]
    public int IndexOf(Texture2D texture)
    {
        // Reimplemented token=0x06001AD0 nativeRVA=0x4A931E0.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        return _slices[texture];
    }

    [Token(Token = "0x6001AD1")]
    [Address(RVA = "0x4A93240", Offset = "0x4A91C40", VA = "0x184A93240")]
    public void Invalidate(Texture2D texture)
    {
        // Reimplemented token=0x06001AD1 nativeRVA=0x4A93240.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        if (_slices.TryGetValue(texture, out int slice))
        {
            _dirtySlices.Add(slice);
            _mipLimitDirty = true;
        }
    }

    [Token(Token = "0x6001AD2")]
    [Address(RVA = "0x4A93330", Offset = "0x4A91D30", VA = "0x184A93330")]
    public void RemoveRef(Texture2D texture)
    {
        // Reimplemented token=0x06001AD2 nativeRVA=0x4A93330.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        int count = unchecked(_refs[texture] - 1);
        if (count > 0)
        {
            _refs[texture] = count;
            return;
        }
        int slice = _slices[texture];
        _refs.Remove(texture);
        _slices.Remove(texture);
        _textures[slice] = null;
        _dirtySlices.Remove(slice);
        _freeSlices.Push(slice);
        _mipLimitDirty = true;
    }

    [Token(Token = "0x6001AD3")]
    [Address(RVA = "0x4A93540", Offset = "0x4A91F40", VA = "0x184A93540")]
    public bool UpdateIfNeeded(bool mipSettingsChanged, out bool textureArrayChanged)
    {
        // Reimplemented token=0x06001AD3 nativeRVA=0x4A93540.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        _mipLimitDirty |= mipSettingsChanged;
        textureArrayChanged = false;
        if (!_rebuildRequested && !_mipLimitDirty && _dirtySlices.Count == 0)
        {
            return false;
        }
        int mipLimit = _mipLimitDirty ? SelectMipLimit() : _mipLimit;
        int dirtyCount = _dirtySlices.Count;
        textureArrayChanged = _rebuildRequested || mipLimit != _mipLimit;
        if (textureArrayChanged)
        {
            RebuildArray(mipLimit);
        }
        else
        {
            foreach (int slice in _dirtySlices)
            {
                CopyTextureToArray(_textures[slice], _array, slice, _mipLimit);
            }
            _dirtySlices.Clear();
        }
        _mipLimitDirty = false;
        return textureArrayChanged || dirtyCount > 0;
    }

    [Token(Token = "0x6001AD4")]
    [Address(RVA = "0x4A93880", Offset = "0x4A92280", VA = "0x184A93880", Slot = "4")]
    public void Dispose()
    {
        // Reimplemented token=0x06001AD4 nativeRVA=0x4A93880.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        RenderStackUtils.SafeDestroy(_array);
        RenderStackUtils.SafeDestroy(_pendingArray);
        _pendingArray = null;
        _array = null;
        _textures.Clear();
        _slices.Clear();
        _refs.Clear();
        _dirtySlices.Clear();
        _freeSlices.Clear();
    }

    [Token(Token = "0x6001AD5")]
    [Address(RVA = "0x4A93A60", Offset = "0x4A92460", VA = "0x184A93A60")]
    private int SelectMipLimit()
    {
        // Reimplemented token=0x06001AD5 nativeRVA=0x4A93A60.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        int mipLimit = 0;
        bool missing = false;
        foreach (Texture2D texture in _refs.Keys)
        {
            if (!texture)
            {
                missing = true;
                continue;
            }
            mipLimit = Math.Max(mipLimit, GetTextureMipLimit(texture));
        }
        return missing ? Math.Max(_mipLimit, mipLimit) : mipLimit;
    }

    [Token(Token = "0x6001AD6")]
    [Address(RVA = "0x4A93DD0", Offset = "0x4A927D0", VA = "0x184A93DD0")]
    private void RebuildArray(int mipLimit)
    {
        // Reimplemented token=0x06001AD6 nativeRVA=0x4A93DD0.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        int mipOffset = unchecked(mipLimit - _mipLimit);
        int capacity = _exactCapacity ? Math.Max(1, _textures.Count) : Mathf.NextPowerOfTwo(Math.Max(1, _textures.Count));
        RenderStackUtils.SafeDestroy(_pendingArray);
        _pendingArray = CreateTextureArray(_descriptor, capacity, mipLimit);
        _pendingArray.hideFlags = (HideFlags)61;
        if (_sampler.HasValue)
        {
            _sampler.GetValueOrDefault().Apply(_pendingArray);
        }
        _pendingArray.Apply(false, true);
        foreach (KeyValuePair<Texture2D, int> pair in _slices)
        {
            if (CanCopyFrom(_array, _pendingArray, pair.Value, mipOffset))
            {
                Copy(_array.graphicsTexture, pair.Value, mipOffset, _pendingArray, pair.Value);
            }
            else
            {
                CopyTextureToArray(pair.Key, _pendingArray, pair.Value, mipLimit);
            }
        }
        RenderStackUtils.SafeDestroy(_array);
        _array = _pendingArray;
        _pendingArray = null;
        _capacity = capacity;
        _mipLimit = mipLimit;
        _dirtySlices.Clear();
        _rebuildRequested = false;
    }

    [Token(Token = "0x6001AD7")]
    [Address(RVA = "0x4A94480", Offset = "0x4A92E80", VA = "0x184A94480")]
    private bool CanCopyFrom(Texture2DArray previous, Texture2DArray destination, int slice, int mipOffset)
    {
        // Reimplemented token=0x06001AD7 nativeRVA=0x4A94480.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        return previous
            && slice < previous.depth
            && !_dirtySlices.Contains(slice)
            && mipOffset >= 0
            && unchecked(previous.mipmapCount - mipOffset) >= destination.mipmapCount;
    }

    [Token(Token = "0x6001AD8")]
    [Address(RVA = "0x4A945E0", Offset = "0x4A92FE0", VA = "0x184A945E0")]
    private static Texture2DArray CreateTextureArray(Texture2DDescriptor descriptor, int capacity, int mipLimit)
    {
        // Reimplemented token=0x06001AD8 nativeRVA=0x4A945E0.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        if (!SystemInfo.supports2DArrayTextures || (SystemInfo.copyTextureSupport & (CopyTextureSupport)4) == 0)
        {
            throw new NotSupportedException("[rs] Native texture arrays are unavailable.");
        }
        if (capacity > SystemInfo.maxTextureArraySlices)
        {
            throw new NotSupportedException("[rs] Texture array layer count exceeds the device limit.");
        }
        return new Texture2DArray(
            Math.Max(1, descriptor.Width >> mipLimit),
            Math.Max(1, descriptor.Height >> mipLimit),
            capacity,
            descriptor.Format,
            (UnityEngine.Experimental.Rendering.TextureCreationFlags)5,
            Math.Max(1, unchecked(descriptor.MipCount - mipLimit)),
            default
        );
    }

    [Token(Token = "0x6001AD9")]
    [Address(RVA = "0x4A94880", Offset = "0x4A93280", VA = "0x184A94880")]
    private static void CopyTextureToArray(Texture2D texture, Texture2DArray textureArray, int slice, int mipLimit)
    {
        // Reimplemented token=0x06001AD9 nativeRVA=0x4A94880.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        int textureMipLimit = GetTextureMipLimit(texture);
        if (textureMipLimit > mipLimit)
        {
            throw new InvalidOperationException(
                string.Format(
                    "[rs] Texture '{0}' active mipmap limit ({1}) exceeds array mipmap limit ({2}).",
                    texture.name,
                    textureMipLimit,
                    mipLimit
                )
            );
        }
        Copy(texture.graphicsTexture, 0, unchecked(mipLimit - textureMipLimit), textureArray, slice);
    }

    [Token(Token = "0x6001ADA")]
    [Address(RVA = "0x4A949B0", Offset = "0x4A933B0", VA = "0x184A949B0")]
    private static void Copy(GraphicsTexture source, int sourceSlice, int mipOffset, Texture2DArray destination, int destinationSlice)
    {
        // Reimplemented token=0x06001ADA nativeRVA=0x4A949B0.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        for (int mip = 0; mip < destination.mipmapCount; mip++)
        {
            Graphics.CopyTexture(source, sourceSlice, unchecked(mip + mipOffset), destination.graphicsTexture, destinationSlice, mip);
        }
    }

    [Token(Token = "0x6001ADB")]
    [Address(RVA = "0x4A94BF0", Offset = "0x4A935F0", VA = "0x184A94BF0")]
    internal static int GetTextureMipLimit(Texture2D texture)
    {
        // Reimplemented token=0x06001ADB nativeRVA=0x4A94BF0.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        int mipLimit = texture.activeMipmapLimit;
        int maximum = Math.Max(0, unchecked(texture.mipmapCount - 1));
        return mipLimit < 0 ? 0 : Math.Min(mipLimit, maximum);
    }
}
