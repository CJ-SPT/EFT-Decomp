// RECONSTRUCTED GAME SOURCE. Original generic declarations and native-backed managed bodies.
// Evidence: evidence/renderstack-constant-buffer-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core.Collections;

[Token(Token = "0x20003D6")]
public sealed class ConstantBuffer<T> : IBindGraphicsBuffer, IDataGraphicsBuffer<T>, IDisposable
    where T : struct
{
    [Token(Token = "0x400192A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly HashSet<Material> _materials;

    [Token(Token = "0x400192B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly HashSet<ComputeShader> _computeShaders;

    [Token(Token = "0x400192C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly int _nameID;

    [Token(Token = "0x400192D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly string _name;

    [Token(Token = "0x400192E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly GraphicsBuffer.UsageFlags _flags;

    [Token(Token = "0x400192F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly int _stride;

    [Token(Token = "0x4001930")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly T[] _data;

    [Token(Token = "0x4001931")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private GraphicsBuffer _gpuBuffer;

    [Token(Token = "0x4001932")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _usedGlobal;

    [Token(Token = "0x17000951")]
    public bool IsValid
    {
        [Token(Token = "0x60019EB")]
        get
        {
            // Reimplemented token=0x060019EB; native variants in evidence/renderstack-constant-buffer-native.json.
            // Evidence: evidence/renderstack-constant-buffer-recovery.json.
            return _gpuBuffer != null;
        }
    }

    [Token(Token = "0x17000952")]
    public T Data
    {
        [Token(Token = "0x60019EC")]
        get
        {
            // Reimplemented token=0x060019EC; native variants in evidence/renderstack-constant-buffer-native.json.
            // Evidence: evidence/renderstack-constant-buffer-recovery.json.
            return _data[0];
        }
        [Token(Token = "0x60019ED")]
        set
        {
            // Reimplemented token=0x060019ED; native variants in evidence/renderstack-constant-buffer-native.json.
            // Evidence: evidence/renderstack-constant-buffer-recovery.json.
            _data[0] = value;
            if (IsValid)
            {
                _gpuBuffer.SetData(_data);
            }
        }
    }

    [Token(Token = "0x60019EE")]
    private ConstantBuffer()
    {
        // Reimplemented token=0x060019EE; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        _materials = new HashSet<Material>();
        _computeShaders = new HashSet<ComputeShader>();
        _data = new T[1];
    }

    [Token(Token = "0x60019EF")]
    public ConstantBuffer(
        T data,
        string name = null,
        [MetadataOffset(Offset = "0x1C3766")] GraphicsBuffer.UsageFlags flags = GraphicsBuffer.UsageFlags.None
    )
        : this()
    {
        // Reimplemented token=0x060019EF; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        name ??= typeof(T).Name;
        _stride = UnsafeUtility.SizeOf<T>();
        _gpuBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Constant, flags, 1, _stride);
        _gpuBuffer.name = name;
        _name = name;
        _flags = flags;
        _nameID = Shader.PropertyToID(name);
        Data = data;
    }

    [Token(Token = "0x60019F0")]
    public NativeArray<T> Open()
    {
        // Reimplemented token=0x060019F0; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        return _gpuBuffer.usageFlags == GraphicsBuffer.UsageFlags.LockBufferForWrite ? _gpuBuffer.LockBufferForWrite<T>(0, 1) : default;
    }

    [Token(Token = "0x60019F1")]
    public void Close()
    {
        // Reimplemented token=0x060019F1; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        _gpuBuffer.UnlockBufferAfterWrite<T>(1);
    }

    [Token(Token = "0x60019F2")]
    public void BindTo(CommandBuffer buffer)
    {
        // Reimplemented token=0x060019F2; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        ThrowIfDisposed();
        buffer.SetGlobalConstantBuffer(_gpuBuffer, _nameID, 0, _stride);
        _usedGlobal = true;
    }

    [Token(Token = "0x60019F3")]
    public void BindTo(Material material)
    {
        // Reimplemented token=0x060019F3; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        ThrowIfDisposed();
        _materials.Add(material);
        material.SetConstantBuffer(_nameID, _gpuBuffer, 0, _stride);
    }

    [Token(Token = "0x60019F4")]
    public void BindTo(CommandBuffer buffer, ComputeShader shader)
    {
        // Reimplemented token=0x060019F4; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        ThrowIfDisposed();
        _computeShaders.Add(shader);
        buffer.SetComputeConstantBufferParam(shader, _nameID, _gpuBuffer, 0, _stride);
    }

    [Token(Token = "0x60019F5")]
    public void BindTo(ComputeShader shader)
    {
        // Reimplemented token=0x060019F5; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        ThrowIfDisposed();
        _computeShaders.Add(shader);
        shader.SetConstantBuffer(_nameID, _gpuBuffer, 0, _stride);
    }

    [Token(Token = "0x60019F6")]
    public void BindTo(MaterialPropertyBlock block)
    {
        // Reimplemented token=0x060019F6; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        ThrowIfDisposed();
        block.SetConstantBuffer(_nameID, _gpuBuffer, 0, _stride);
    }

    [Token(Token = "0x60019F7")]
    public bool UnbindFrom(Material material)
    {
        // Reimplemented token=0x060019F7; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        bool removed = _materials.Remove(material);
        if (removed)
        {
            material.SetConstantBuffer(_nameID, (GraphicsBuffer)null, 0, _stride);
        }
        return removed;
    }

    [Token(Token = "0x60019F8")]
    public bool UnbindFrom(CommandBuffer buffer)
    {
        // Reimplemented token=0x060019F8; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        if (!_usedGlobal)
        {
            return false;
        }
        buffer.SetGlobalConstantBuffer((GraphicsBuffer)null, _nameID, 0, _stride);
        return true;
    }

    [Token(Token = "0x60019F9")]
    public bool UnbindFrom(ComputeShader shader)
    {
        // Reimplemented token=0x060019F9; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        if (!_computeShaders.Remove(shader))
        {
            return false;
        }
        shader.SetConstantBuffer(_nameID, (GraphicsBuffer)null, 0, _stride);
        return true;
    }

    [Token(Token = "0x60019FA")]
    public bool UnbindFrom(MaterialPropertyBlock block)
    {
        // Reimplemented token=0x060019FA; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        block.SetConstantBuffer(_nameID, (GraphicsBuffer)null, 0, _stride);
        return true;
    }

    [Token(Token = "0x60019FB")]
    public void Clear()
    {
        // Reimplemented token=0x060019FB; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        _data[0] = default;
        foreach (Material material in _materials)
        {
            if (material)
            {
                material.SetConstantBuffer(_nameID, (GraphicsBuffer)null, 0, _stride);
            }
        }
        _materials.Clear();
        _computeShaders.Clear();
        if (_usedGlobal)
        {
            Shader.SetGlobalConstantBuffer(_nameID, (GraphicsBuffer)null, 0, _gpuBuffer.stride);
        }
        _usedGlobal = false;
    }

    [Token(Token = "0x60019FC")]
    public void Dispose()
    {
        // Reimplemented token=0x060019FC; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        if (IsValid)
        {
            Clear();
            _gpuBuffer.Dispose();
            _gpuBuffer = null;
        }
    }

    [Token(Token = "0x60019FD")]
    private void ThrowIfDisposed()
    {
        // Reimplemented token=0x060019FD; native variants in evidence/renderstack-constant-buffer-native.json.
        // Evidence: evidence/renderstack-constant-buffer-recovery.json.
        if (!IsValid)
        {
            throw new ObjectDisposedException("ConstantBuffer " + _name);
        }
    }
}
