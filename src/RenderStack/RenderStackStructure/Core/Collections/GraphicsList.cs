// Native-backed managed reconstruction; GPU allocation/upload remains an external dependency.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003EC")]
public sealed class GraphicsList<T> : IDisposable
    where T : struct
{
    [Token(Token = "0x4001987")]
    public const int DEFAULT_CAPACITY = 128;

    [Token(Token = "0x4001988")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly int _stride = UnsafeUtility.SizeOf<T>();

    [Token(Token = "0x4001989")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly GraphicsBuffer.Target _target;

    [Token(Token = "0x400198A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly int _capacityStep;

    [Token(Token = "0x400198B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private T[] _data;

    [Token(Token = "0x400198C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private GraphicsBuffer _buffer;

    [Token(Token = "0x400198D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _gpuCapacity;

    [Token(Token = "0x400198E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _count;

    [Token(Token = "0x400198F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _changedStart = -1;

    [Token(Token = "0x4001990")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _changedEnd = -1;

    [Token(Token = "0x4001991")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _disposed;

    [Token(Token = "0x1700095F")]
    public int Count
    {
        [Token(Token = "0x6001A62")]
        get
        {
            // Reimplemented token=0x06001A62; native variants in evidence/renderstack-graphics-list-native.json.
            // Evidence: evidence/renderstack-graphics-list-recovery.json.
            return _count;
        }
    }

    [Token(Token = "0x17000960")]
    public int Capacity
    {
        [Token(Token = "0x6001A63")]
        get
        {
            // Reimplemented token=0x06001A63; native variants in evidence/renderstack-graphics-list-native.json.
            // Evidence: evidence/renderstack-graphics-list-recovery.json.
            return _data.Length;
        }
    }

    [Token(Token = "0x17000961")]
    public int GpuCapacity
    {
        [Token(Token = "0x6001A64")]
        get
        {
            // Reimplemented token=0x06001A64; native variants in evidence/renderstack-graphics-list-native.json.
            // Evidence: evidence/renderstack-graphics-list-recovery.json.
            return _gpuCapacity;
        }
    }

    [Token(Token = "0x17000962")]
    public GraphicsBuffer Buffer
    {
        [Token(Token = "0x6001A65")]
        get
        {
            // Reimplemented token=0x06001A65; native variants in evidence/renderstack-graphics-list-native.json.
            // Evidence: evidence/renderstack-graphics-list-recovery.json.
            return _buffer;
        }
    }

    [Token(Token = "0x17000963")]
    public GraphicsBuffer.Target Target
    {
        [Token(Token = "0x6001A66")]
        get
        {
            // Reimplemented token=0x06001A66; native variants in evidence/renderstack-graphics-list-native.json.
            // Evidence: evidence/renderstack-graphics-list-recovery.json.
            return _target;
        }
    }

    [Token(Token = "0x17000964")]
    public T this[int index]
    {
        [Token(Token = "0x6001A67")]
        get
        {
            // Reimplemented token=0x06001A67; native variants in evidence/renderstack-graphics-list-native.json.
            // Evidence: evidence/renderstack-graphics-list-recovery.json.
            return _data[index];
        }
        [Token(Token = "0x6001A68")]
        set
        {
            // Reimplemented token=0x06001A68; native variants in evidence/renderstack-graphics-list-native.json.
            // Evidence: evidence/renderstack-graphics-list-recovery.json.
            MarkChanged(index);
            _data[index] = value;
        }
    }

    [Token(Token = "0x6001A60")]
    public GraphicsList(
        int initialCapacity = DEFAULT_CAPACITY,
        [MetadataOffset(Offset = "0x1C378B")] GraphicsBuffer.Target target = GraphicsBuffer.Target.Structured
    )
    {
        // Reimplemented token=0x06001A60; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        if (initialCapacity < 0)
        {
            throw new ArgumentOutOfRangeException("initialCapacity");
        }
        _target = target;
        _capacityStep = 0;
        int capacity = unchecked(initialCapacity - 1);
        capacity |= capacity >> 16;
        capacity |= capacity >> 8;
        capacity |= capacity >> 4;
        capacity |= capacity >> 2;
        capacity |= capacity >> 1;
        _data = new T[unchecked(capacity + 1)];
        _gpuCapacity = 0;
    }

    [Token(Token = "0x6001A61")]
    public GraphicsList(int initialCapacity, GraphicsBuffer.Target target, int capacityStep)
    {
        // Reimplemented token=0x06001A61; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        if (initialCapacity < 0)
        {
            throw new ArgumentOutOfRangeException("initialCapacity");
        }
        if (capacityStep < 0)
        {
            throw new ArgumentOutOfRangeException("capacityStep");
        }
        _target = target;
        _capacityStep = capacityStep;
        if (capacityStep > 0)
        {
            _data = new T[RoundCapacity(initialCapacity)];
        }
        else
        {
            int capacity = unchecked(initialCapacity - 1);
            capacity |= capacity >> 16;
            capacity |= capacity >> 8;
            capacity |= capacity >> 4;
            capacity |= capacity >> 2;
            capacity |= capacity >> 1;
            _data = new T[unchecked(capacity + 1)];
        }
        _gpuCapacity = 0;
    }

    [Token(Token = "0x6001A69")]
    public ref T GetRef(int index)
    {
        // Reimplemented token=0x06001A69; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        MarkChanged(index);
        return ref _data[index];
    }

    [Token(Token = "0x6001A6A")]
    public Span<T> AsSpan(int start, int count)
    {
        // Reimplemented token=0x06001A6A; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        MarkChanged(start);
        MarkChanged(unchecked(start + count - 1));
        return _data.AsSpan(start, count);
    }

    [Token(Token = "0x6001A6B")]
    public Span<T> AsSpan()
    {
        // Reimplemented token=0x06001A6B; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        MarkChanged(0);
        MarkChanged(unchecked(_count - 1));
        return _data.AsSpan();
    }

    [Token(Token = "0x6001A6C")]
    public ReadOnlySpan<T> AsReadOnlySpan()
    {
        // Reimplemented token=0x06001A6C; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        return _data.AsSpan();
    }

    [Token(Token = "0x6001A6D")]
    public ReadOnlySpan<T> AsReadOnlySpan(int start, int count)
    {
        // Reimplemented token=0x06001A6D; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        return _data.AsSpan(start, count);
    }

    [Token(Token = "0x6001A6E")]
    public bool Add(in T item)
    {
        // Reimplemented token=0x06001A6E; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        EnsureCapacity(unchecked(_count + 1));
        _data[_count] = item;
        MarkChanged(_count);
        _count = unchecked(_count + 1);
        return true;
    }

    [Token(Token = "0x6001A6F")]
    public bool RemoveAt(int index)
    {
        // Reimplemented token=0x06001A6F; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        if (index >= _count)
        {
            return false;
        }
        if (index != unchecked(_count - 1))
        {
            _data[index] = _data[unchecked(_count - 1)];
            MarkChanged(index);
        }
        _count = unchecked(_count - 1);
        return true;
    }

    [Token(Token = "0x6001A70")]
    public void Clear()
    {
        // Reimplemented token=0x06001A70; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        ResetChangeTracking();
        _count = 0;
    }

    [Token(Token = "0x6001A71")]
    public bool UpdateIfNeeded()
    {
        // Reimplemented token=0x06001A71; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        return UpdateIfNeeded(out _);
    }

    [Token(Token = "0x6001A72")]
    public bool UpdateIfNeeded(out bool gpuBufferHasChanged)
    {
        // Reimplemented token=0x06001A72; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        gpuBufferHasChanged = false;
        if (_count != 0)
        {
            if (_buffer == null || _gpuCapacity < _data.Length)
            {
                _buffer?.Dispose();
                _gpuCapacity = _data.Length;
                _buffer = new GraphicsBuffer(_target, _gpuCapacity, _stride);
                _changedStart = 0;
                _changedEnd = unchecked(_count - 1);
                gpuBufferHasChanged = true;
            }
            if (IsChanged(out int start, out int count))
            {
                _buffer.SetData(_data, start, start, count);
                ResetChangeTracking();
                return true;
            }
        }
        ResetChangeTracking();
        return false;
    }

    [Token(Token = "0x6001A73")]
    public bool IsChanged(out int start, out int count)
    {
        // Reimplemented token=0x06001A73; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        start = -1;
        count = 0;
        if (_changedStart >= 0)
        {
            start = _changedStart;
            if (start < _count)
            {
                int end = _changedEnd < _count ? _changedEnd : unchecked(_count - 1);
                count = unchecked(end - start + 1);
                return count > 0;
            }
        }
        return false;
    }

    [Token(Token = "0x6001A74")]
    public void Dispose()
    {
        // Reimplemented token=0x06001A74; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        _buffer?.Dispose();
        _buffer = null;
        _data = Array.Empty<T>();
        _gpuCapacity = 0;
        _count = 0;
        ResetChangeTracking();
    }

    [Token(Token = "0x6001A75")]
    private void EnsureCapacity(int required)
    {
        // Reimplemented token=0x06001A75; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        if (_data.Length >= required)
        {
            return;
        }
        int capacity = _capacityStep > 0 ? RoundCapacity(required) : _data.Length;
        while (capacity < required)
        {
            capacity = unchecked(capacity * 2);
        }
        Array.Resize(ref _data, capacity);
    }

    [Token(Token = "0x6001A76")]
    private int RoundCapacity(int required)
    {
        // Reimplemented token=0x06001A76; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        int previous = unchecked(required - 1);
        int capacity = unchecked(previous - previous % _capacityStep + _capacityStep);
        return _capacityStep > capacity ? _capacityStep : capacity;
    }

    [Token(Token = "0x6001A77")]
    private void MarkChanged(int index)
    {
        // Reimplemented token=0x06001A77; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        if (_changedStart == -1)
        {
            _changedStart = index;
        }
        if (index < _changedStart)
        {
            _changedStart = index;
        }
        if (index > _changedEnd)
        {
            _changedEnd = index;
        }
    }

    [Token(Token = "0x6001A78")]
    private void ResetChangeTracking()
    {
        // Reimplemented token=0x06001A78; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        _changedStart = -1;
        _changedEnd = -1;
    }

    [Token(Token = "0x6001A79")]
    [Conditional("DEBUG")]
    private void ThrowIfDisposed()
    {
        // Reimplemented token=0x06001A79; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        if (_disposed)
        {
            throw new ObjectDisposedException("GraphicsList");
        }
    }

    [Token(Token = "0x6001A7A")]
    [Conditional("DEBUG")]
    private static void DebugCheckIndex(int index, int count, string paramName)
    {
        // Reimplemented token=0x06001A7A; native variants in evidence/renderstack-graphics-list-native.json.
        // Evidence: evidence/renderstack-graphics-list-recovery.json.
        if (index >= count)
        {
            throw new ArgumentOutOfRangeException(paramName);
        }
    }

    // Original generated static initializer: token=0x06001A7B.
    // The stride field initializer preserves original BeforeFieldInit semantics.
    // Native variants: evidence/renderstack-graphics-list-native.json.
}
