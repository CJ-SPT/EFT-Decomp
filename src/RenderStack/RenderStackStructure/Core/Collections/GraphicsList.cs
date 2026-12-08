// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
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
    private static readonly int _stride;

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
    private int _changedStart;

    [Token(Token = "0x4001990")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _changedEnd;

    [Token(Token = "0x4001991")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _disposed;

    [Token(Token = "0x1700095F")]
    public int Count
    {
        [Token(Token = "0x6001A62")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A62 token=0x6001A62 RVA=unavailable"); }
    }

    [Token(Token = "0x17000960")]
    public int Capacity
    {
        [Token(Token = "0x6001A63")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A63 token=0x6001A63 RVA=unavailable"); }
    }

    [Token(Token = "0x17000961")]
    public int GpuCapacity
    {
        [Token(Token = "0x6001A64")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A64 token=0x6001A64 RVA=unavailable"); }
    }

    [Token(Token = "0x17000962")]
    public GraphicsBuffer Buffer
    {
        [Token(Token = "0x6001A65")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A65 token=0x6001A65 RVA=unavailable"); }
    }

    [Token(Token = "0x17000963")]
    public GraphicsBuffer.Target Target
    {
        [Token(Token = "0x6001A66")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A66 token=0x6001A66 RVA=unavailable"); }
    }

    [Token(Token = "0x17000964")]
    public T this[int index]
    {
        [Token(Token = "0x6001A67")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A67 token=0x6001A67 RVA=unavailable"); }
        [Token(Token = "0x6001A68")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A68 token=0x6001A68 RVA=unavailable"); }
    }

    [Token(Token = "0x6001A60")]
    public GraphicsList(
        [Optional] [DefaultParameterValue(128)] int initialCapacity,
        [Optional] [MetadataOffset(Offset = "0x1C378B")] GraphicsBuffer.Target target
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A60 token=0x6001A60 RVA=unavailable");
    }

    [Token(Token = "0x6001A61")]
    public GraphicsList(int initialCapacity, GraphicsBuffer.Target target, int capacityStep)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A61 token=0x6001A61 RVA=unavailable");
    }

    [Token(Token = "0x6001A69")]
    public ref T GetRef(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A69 token=0x6001A69 RVA=unavailable");
    }

    [Token(Token = "0x6001A6A")]
    public Span<T> AsSpan(int start, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A6A token=0x6001A6A RVA=unavailable");
    }

    [Token(Token = "0x6001A6B")]
    public Span<T> AsSpan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A6B token=0x6001A6B RVA=unavailable");
    }

    [Token(Token = "0x6001A6C")]
    public ReadOnlySpan<T> AsReadOnlySpan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A6C token=0x6001A6C RVA=unavailable");
    }

    [Token(Token = "0x6001A6D")]
    public ReadOnlySpan<T> AsReadOnlySpan(int start, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A6D token=0x6001A6D RVA=unavailable");
    }

    [Token(Token = "0x6001A6E")]
    public bool Add(in T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A6E token=0x6001A6E RVA=unavailable");
    }

    [Token(Token = "0x6001A6F")]
    public bool RemoveAt(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A6F token=0x6001A6F RVA=unavailable");
    }

    [Token(Token = "0x6001A70")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A70 token=0x6001A70 RVA=unavailable");
    }

    [Token(Token = "0x6001A71")]
    public bool UpdateIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A71 token=0x6001A71 RVA=unavailable");
    }

    [Token(Token = "0x6001A72")]
    public bool UpdateIfNeeded(out bool gpuBufferHasChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A72 token=0x6001A72 RVA=unavailable");
    }

    [Token(Token = "0x6001A73")]
    public bool IsChanged(out int start, out int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A73 token=0x6001A73 RVA=unavailable");
    }

    [Token(Token = "0x6001A74")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A74 token=0x6001A74 RVA=unavailable");
    }

    [Token(Token = "0x6001A75")]
    private void EnsureCapacity(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A75 token=0x6001A75 RVA=unavailable");
    }

    [Token(Token = "0x6001A76")]
    private int RoundCapacity(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A76 token=0x6001A76 RVA=unavailable");
    }

    [Token(Token = "0x6001A77")]
    private void MarkChanged(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A77 token=0x6001A77 RVA=unavailable");
    }

    [Token(Token = "0x6001A78")]
    private void ResetChangeTracking()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A78 token=0x6001A78 RVA=unavailable");
    }

    [Token(Token = "0x6001A79")]
    [Conditional("DEBUG")]
    private void ThrowIfDisposed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A79 token=0x6001A79 RVA=unavailable");
    }

    [Token(Token = "0x6001A7A")]
    [Conditional("DEBUG")]
    private static void DebugCheckIndex(int index, int count, string paramName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A7A token=0x6001A7A RVA=unavailable");
    }

    [Token(Token = "0x6001A7B")]
    static GraphicsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A7B token=0x6001A7B RVA=unavailable");
    }
}
