// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Unity.Collections;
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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019EB token=0x60019EB RVA=unavailable"); }
    }

    [Token(Token = "0x17000952")]
    public T Data
    {
        [Token(Token = "0x60019EC")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019EC token=0x60019EC RVA=unavailable"); }
        [Token(Token = "0x60019ED")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019ED token=0x60019ED RVA=unavailable"); }
    }

    [Token(Token = "0x60019EE")]
    private ConstantBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019EE token=0x60019EE RVA=unavailable");
    }

    [Token(Token = "0x60019EF")]
    public ConstantBuffer(T data, [Optional] string name, [Optional] [MetadataOffset(Offset = "0x1C3766")] GraphicsBuffer.UsageFlags flags)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019EF token=0x60019EF RVA=unavailable");
    }

    [Token(Token = "0x60019F0")]
    public NativeArray<T> Open()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F0 token=0x60019F0 RVA=unavailable");
    }

    [Token(Token = "0x60019F1")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F1 token=0x60019F1 RVA=unavailable");
    }

    [Token(Token = "0x60019F2")]
    public void BindTo(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F2 token=0x60019F2 RVA=unavailable");
    }

    [Token(Token = "0x60019F3")]
    public void BindTo(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F3 token=0x60019F3 RVA=unavailable");
    }

    [Token(Token = "0x60019F4")]
    public void BindTo(CommandBuffer buffer, ComputeShader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F4 token=0x60019F4 RVA=unavailable");
    }

    [Token(Token = "0x60019F5")]
    public void BindTo(ComputeShader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F5 token=0x60019F5 RVA=unavailable");
    }

    [Token(Token = "0x60019F6")]
    public void BindTo(MaterialPropertyBlock block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F6 token=0x60019F6 RVA=unavailable");
    }

    [Token(Token = "0x60019F7")]
    public bool UnbindFrom(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F7 token=0x60019F7 RVA=unavailable");
    }

    [Token(Token = "0x60019F8")]
    public bool UnbindFrom(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F8 token=0x60019F8 RVA=unavailable");
    }

    [Token(Token = "0x60019F9")]
    public bool UnbindFrom(ComputeShader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019F9 token=0x60019F9 RVA=unavailable");
    }

    [Token(Token = "0x60019FA")]
    public bool UnbindFrom(MaterialPropertyBlock block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019FA token=0x60019FA RVA=unavailable");
    }

    [Token(Token = "0x60019FB")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019FB token=0x60019FB RVA=unavailable");
    }

    [Token(Token = "0x60019FC")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019FC token=0x60019FC RVA=unavailable");
    }

    [Token(Token = "0x60019FD")]
    private void ThrowIfDisposed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019FD token=0x60019FD RVA=unavailable");
    }
}
