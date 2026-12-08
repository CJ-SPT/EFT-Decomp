// REVIEWED GAME SOURCE. Native-backed texture list storage, descriptors and sampling.
// Evidence: evidence/renderstack-texture-lists-recovery.json and renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003F6")]
internal sealed class Texture2DListStorage : IDisposable
{
    [Token(Token = "0x40019CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly Dictionary<Texture2DDescriptor, Texture2DList> _lists = new Dictionary<Texture2DDescriptor, Texture2DList>();

    [Token(Token = "0x40019CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly List<Texture2D> _sources = new List<Texture2D>();

    [Token(Token = "0x40019CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly Dictionary<Texture2D, int> _sourceIds = new Dictionary<Texture2D, int>();

    [Token(Token = "0x40019CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly List<Texture2DArray> _arrays = new List<Texture2DArray>();

    [Token(Token = "0x40019CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly TextureSamplerState? _sampler;

    [Token(Token = "0x40019D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    private readonly bool _exactCapacity;

    [Token(Token = "0x40019D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly List<Texture2DList> _automaticLists = new List<Texture2DList>();

    [Token(Token = "0x40019D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly Dictionary<(Texture2DDescriptor, int), int> _groups = new Dictionary<(Texture2DDescriptor, int), int>();

    [Token(Token = "0x40019D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly List<Vector4> _bindingData = new List<Vector4>();

    [Token(Token = "0x40019D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private ComputeBuffer _bindings;

    [Token(Token = "0x40019D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private int _globalMipLimit;

    [Token(Token = "0x40019D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private bool _automaticDirty;

    [Token(Token = "0x40019D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x75")]
    private bool _disposed;

    [Token(Token = "0x40019D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private int Version__BackingField;

    [Token(Token = "0x17000974")]
    public int Count
    {
        [Token(Token = "0x6001ADC")]
        [Address(RVA = "0x4A94CB0", Offset = "0x4A936B0", VA = "0x184A94CB0")]
        get
        {
            // Reimplemented token=0x06001ADC nativeRVA=0x4A94CB0.
            // Evidence: evidence/renderstack-texture-lists-native.json.
            return _sources.Count;
        }
    }

    [Token(Token = "0x17000975")]
    public int Version
    {
        [Token(Token = "0x6001ADD")]
        [Address(RVA = "0x927290", Offset = "0x925C90", VA = "0x180927290")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001ADD nativeRVA=0x927290.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Version__BackingField;
        }
        [Token(Token = "0x6001ADE")]
        [Address(RVA = "0xBBFAF0", Offset = "0xBBE4F0", VA = "0x180BBFAF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001ADE nativeRVA=0xBBFAF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Version__BackingField = value;
        }
    }

    [Token(Token = "0x17000976")]
    public bool IsReady
    {
        [Token(Token = "0x6001ADF")]
        [Address(RVA = "0x4A94D00", Offset = "0x4A93700", VA = "0x184A94D00")]
        get
        {
            // Reimplemented token=0x06001ADF nativeRVA=0x4A94D00.
            // Evidence: evidence/renderstack-texture-lists-native.json.
            return !_disposed && !_automaticDirty;
        }
    }

    [Token(Token = "0x17000977")]
    public IReadOnlyList<Texture2DArray> Arrays
    {
        [Token(Token = "0x6001AE0")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06001AE0 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-texture-lists-native.json.
            return _arrays;
        }
    }

    [Token(Token = "0x17000978")]
    public ComputeBuffer Bindings
    {
        [Token(Token = "0x6001AE1")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06001AE1 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bindings;
        }
    }

    [Token(Token = "0x6001AE2")]
    [Address(RVA = "0x4A94D20", Offset = "0x4A93720", VA = "0x184A94D20")]
    public Texture2DListStorage(TextureSamplerState? sampler = null, bool exactCapacity = false)
    {
        // Reimplemented token=0x06001AE2 nativeRVA=0x4A94D20.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        _sampler = sampler;
        _exactCapacity = exactCapacity;
        _globalMipLimit = -1;
    }

    [Token(Token = "0x6001AE3")]
    [Address(RVA = "0x4A95280", Offset = "0x4A93C80", VA = "0x184A95280")]
    public int Add(Texture2D texture)
    {
        // Reimplemented token=0x06001AE3 nativeRVA=0x4A95280.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        ThrowIfDisposed();
        if (!texture)
        {
            throw new ArgumentException("[rs] Texture storage requires a valid Texture2D.", nameof(texture));
        }
        if (_sourceIds.TryGetValue(texture, out int index))
        {
            return index;
        }
        index = _sources.Count;
        _sources.Add(texture);
        _sourceIds.Add(texture, index);
        _automaticDirty = true;
        return index;
    }

    [Token(Token = "0x6001AE4")]
    [Address(RVA = "0x4A95530", Offset = "0x4A93F30", VA = "0x184A95530")]
    public int IndexOf(Texture2D texture)
    {
        // Reimplemented token=0x06001AE4 nativeRVA=0x4A95530.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        return _sourceIds.TryGetValue(texture, out int index) ? index : -1;
    }

    [Token(Token = "0x6001AE5")]
    [Address(RVA = "0x4A955E0", Offset = "0x4A93FE0", VA = "0x184A955E0")]
    public Texture2DList Get(Texture2DDescriptor descriptor)
    {
        // Reimplemented token=0x06001AE5 nativeRVA=0x4A955E0.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        ThrowIfDisposed();
        if (!_lists.TryGetValue(descriptor, out Texture2DList list))
        {
            list = new Texture2DList(descriptor, _sampler, _exactCapacity);
            _lists.Add(descriptor, list);
        }
        return list;
    }

    [Token(Token = "0x6001AE6")]
    [Address(RVA = "0x4A95860", Offset = "0x4A94260", VA = "0x184A95860")]
    public bool UpdateIfNeeded(out bool textureArrayChanged)
    {
        // Reimplemented token=0x06001AE6 nativeRVA=0x4A95860.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        ThrowIfDisposed();
        int globalMipLimit = QualitySettings.globalTextureMipmapLimit;
        bool mipSettingsChanged = _globalMipLimit != globalMipLimit;
        if (mipSettingsChanged && _sources.Count > 0)
        {
            DisposeAutomatic();
            _automaticDirty = true;
        }
        bool changed = false;
        textureArrayChanged = false;
        foreach (Texture2DList list in _lists.Values)
        {
            if (list.Count != 0)
            {
                changed |= list.UpdateIfNeeded(mipSettingsChanged, out bool arrayChanged);
                textureArrayChanged |= arrayChanged;
            }
        }
        if (_automaticDirty)
        {
            UpdateAutomatic();
            changed = true;
            textureArrayChanged = true;
        }
        if (textureArrayChanged)
        {
            Version = unchecked(Version + 1);
        }
        _globalMipLimit = globalMipLimit;
        return changed;
    }

    [Token(Token = "0x6001AE7")]
    [Address(RVA = "0x4A95C60", Offset = "0x4A94660", VA = "0x184A95C60", Slot = "4")]
    public void Dispose()
    {
        // Reimplemented token=0x06001AE7 nativeRVA=0x4A95C60.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        DisposeAutomatic();
        foreach (Texture2DList list in _lists.Values)
        {
            list.Dispose();
        }
        _lists.Clear();
        _sources.Clear();
        _sourceIds.Clear();
    }

    [Token(Token = "0x6001AE8")]
    [Address(RVA = "0x4A95FB0", Offset = "0x4A949B0", VA = "0x184A95FB0")]
    private void UpdateAutomatic()
    {
        // Reimplemented token=0x06001AE8 nativeRVA=0x4A95FB0.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        GroupTextures();
        for (int i = 0; i < _automaticLists.Count; i++)
        {
            Texture2DList list = _automaticLists[i];
            list.UpdateIfNeeded(false, out _);
            _arrays[i] = list.Array;
        }
        _bindings?.Dispose();
        _bindings = null;
        _bindings = new ComputeBuffer(_bindingData.Count, 16, (ComputeBufferType)16);
        _bindings.SetData(_bindingData);
        _automaticDirty = false;
    }

    [Token(Token = "0x6001AE9")]
    [Address(RVA = "0x4A96260", Offset = "0x4A94C60", VA = "0x184A96260")]
    private void GroupTextures()
    {
        // Reimplemented token=0x06001AE9 nativeRVA=0x4A96260.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        for (int i = _bindingData.Count; i < _sources.Count; i++)
        {
            Texture2D texture = _sources[i];
            if (!texture)
            {
                throw new InvalidOperationException("[rs] Texture storage source was unloaded before rebuilding arrays.");
            }
            Texture2DDescriptor descriptor = Texture2DDescriptor.From(texture);
            var key = (descriptor, Texture2DList.GetTextureMipLimit(texture));
            if (!_groups.TryGetValue(key, out int group))
            {
                group = _automaticLists.Count;
                _groups.Add(key, group);
                _automaticLists.Add(new Texture2DList(descriptor, _sampler, _exactCapacity));
                _arrays.Add(null);
            }
            int slice = _automaticLists[group].Add(texture);
            _bindingData.Add(new Vector4(group, slice, 0f, 0f));
        }
    }

    [Token(Token = "0x6001AEA")]
    [Address(RVA = "0x4A96820", Offset = "0x4A95220", VA = "0x184A96820")]
    private void DisposeAutomatic()
    {
        // Reimplemented token=0x06001AEA nativeRVA=0x4A96820.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        foreach (Texture2DList list in _automaticLists)
        {
            list.Dispose();
        }
        _automaticLists.Clear();
        _groups.Clear();
        _bindingData.Clear();
        _arrays.Clear();
        _bindings?.Dispose();
        _bindings = null;
    }

    [Token(Token = "0x6001AEB")]
    [Address(RVA = "0x4A96B40", Offset = "0x4A95540", VA = "0x184A96B40")]
    private void ThrowIfDisposed()
    {
        // Reimplemented token=0x06001AEB nativeRVA=0x4A96B40.
        // Evidence: evidence/renderstack-texture-lists-native.json.
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(Texture2DListStorage));
        }
    }
}
