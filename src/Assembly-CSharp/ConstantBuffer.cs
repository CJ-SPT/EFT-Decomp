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

[Token(Token = "0x2000E5D")]
public sealed class ConstantBuffer<T> : IBindGraphicsBuffer, IDataGraphicsBuffer<T>, IDisposable
    where T : struct
{
    [Token(Token = "0x4005848")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly HashSet<Material> _materials;

    [Token(Token = "0x4005849")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly HashSet<ComputeShader> _computeShaders;

    [Token(Token = "0x400584A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly int _nameID;

    [Token(Token = "0x400584B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly string _name;

    [Token(Token = "0x400584C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly GraphicsBuffer.UsageFlags _flags;

    [Token(Token = "0x400584D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly int _stride;

    [Token(Token = "0x400584E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly T[] _data;

    [Token(Token = "0x400584F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private GraphicsBuffer _gpuBuffer;

    [Token(Token = "0x4005850")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _usedGlobal;

    [Token(Token = "0x17000F01")]
    public bool IsValid
    {
        [Token(Token = "0x6006180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006180 token=0x6006180 RVA=unavailable"); }
    }

    [Token(Token = "0x17000F02")]
    public T Data
    {
        [Token(Token = "0x6006181")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006181 token=0x6006181 RVA=unavailable"); }
        [Token(Token = "0x6006182")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006182 token=0x6006182 RVA=unavailable"); }
    }

    [Token(Token = "0x6006183")]
    private ConstantBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006183 token=0x6006183 RVA=unavailable");
    }

    [Token(Token = "0x6006184")]
    public ConstantBuffer(T data, [Optional] string name, [Optional] [MetadataOffset(Offset = "0x106718")] GraphicsBuffer.UsageFlags flags)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006184 token=0x6006184 RVA=unavailable");
    }

    [Token(Token = "0x6006185")]
    public NativeArray<T> Open()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006185 token=0x6006185 RVA=unavailable");
    }

    [Token(Token = "0x6006186")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006186 token=0x6006186 RVA=unavailable");
    }

    [Token(Token = "0x6006187")]
    public void BindTo(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006187 token=0x6006187 RVA=unavailable");
    }

    [Token(Token = "0x6006188")]
    public void BindTo(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006188 token=0x6006188 RVA=unavailable");
    }

    [Token(Token = "0x6006189")]
    public void BindTo(CommandBuffer buffer, ComputeShader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006189 token=0x6006189 RVA=unavailable");
    }

    [Token(Token = "0x600618A")]
    public void BindTo(ComputeShader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600618A token=0x600618A RVA=unavailable");
    }

    [Token(Token = "0x600618B")]
    public void BindTo(MaterialPropertyBlock block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600618B token=0x600618B RVA=unavailable");
    }

    [Token(Token = "0x600618C")]
    public bool UnbindFrom(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600618C token=0x600618C RVA=unavailable");
    }

    [Token(Token = "0x600618D")]
    public bool UnbindFrom(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600618D token=0x600618D RVA=unavailable");
    }

    [Token(Token = "0x600618E")]
    public bool UnbindFrom(ComputeShader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600618E token=0x600618E RVA=unavailable");
    }

    [Token(Token = "0x600618F")]
    public bool UnbindFrom(MaterialPropertyBlock block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600618F token=0x600618F RVA=unavailable");
    }

    [Token(Token = "0x6006190")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006190 token=0x6006190 RVA=unavailable");
    }

    [Token(Token = "0x6006191")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006191 token=0x6006191 RVA=unavailable");
    }

    [Token(Token = "0x6006192")]
    private void ThrowIfDisposed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006192 token=0x6006192 RVA=unavailable");
    }
}
