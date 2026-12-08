// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Systems.Effects;

[Token(Token = "0x2000F95")]
public sealed class GraphicsList<T> : IDisposable
    where T : struct
{
    [Token(Token = "0x400616C")]
    public const int DEFAULT_CAPACITY = 128;

    [Token(Token = "0x400616D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly int _stride;

    [Token(Token = "0x400616E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly GraphicsBuffer.Target _target;

    [Token(Token = "0x400616F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private T[] _data;

    [Token(Token = "0x4006170")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private GraphicsBuffer _buffer;

    [Token(Token = "0x4006171")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _gpuCapacity;

    [Token(Token = "0x4006172")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _count;

    [Token(Token = "0x4006173")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _changedStart;

    [Token(Token = "0x4006174")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _changedEnd;

    [Token(Token = "0x4006175")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _disposed;

    [Token(Token = "0x1700103B")]
    public int Count
    {
        [Token(Token = "0x600697C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600697C token=0x600697C RVA=unavailable"); }
    }

    [Token(Token = "0x1700103C")]
    public int Capacity
    {
        [Token(Token = "0x600697D")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600697D token=0x600697D RVA=unavailable"); }
    }

    [Token(Token = "0x1700103D")]
    public int GpuCapacity
    {
        [Token(Token = "0x600697E")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600697E token=0x600697E RVA=unavailable"); }
    }

    [Token(Token = "0x1700103E")]
    public GraphicsBuffer Buffer
    {
        [Token(Token = "0x600697F")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600697F token=0x600697F RVA=unavailable"); }
    }

    [Token(Token = "0x1700103F")]
    public GraphicsBuffer.Target Target
    {
        [Token(Token = "0x6006980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006980 token=0x6006980 RVA=unavailable"); }
    }

    [Token(Token = "0x17001040")]
    public T this[int index]
    {
        [Token(Token = "0x6006981")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006981 token=0x6006981 RVA=unavailable"); }
        [Token(Token = "0x6006982")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006982 token=0x6006982 RVA=unavailable"); }
    }

    [Token(Token = "0x600697B")]
    public GraphicsList(
        [Optional] [DefaultParameterValue(128)] int initialCapacity,
        [Optional] [MetadataOffset(Offset = "0x106986")] GraphicsBuffer.Target target
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600697B token=0x600697B RVA=unavailable");
    }

    [Token(Token = "0x6006983")]
    public ref T GetRef(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006983 token=0x6006983 RVA=unavailable");
    }

    [Token(Token = "0x6006984")]
    public Span<T> AsSpan(int start, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006984 token=0x6006984 RVA=unavailable");
    }

    [Token(Token = "0x6006985")]
    public Span<T> AsSpan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006985 token=0x6006985 RVA=unavailable");
    }

    [Token(Token = "0x6006986")]
    public ReadOnlySpan<T> AsReadOnlySpan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006986 token=0x6006986 RVA=unavailable");
    }

    [Token(Token = "0x6006987")]
    public ReadOnlySpan<T> AsReadOnlySpan(int start, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006987 token=0x6006987 RVA=unavailable");
    }

    [Token(Token = "0x6006988")]
    public bool Add(in T item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006988 token=0x6006988 RVA=unavailable");
    }

    [Token(Token = "0x6006989")]
    public bool RemoveAt(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006989 token=0x6006989 RVA=unavailable");
    }

    [Token(Token = "0x600698A")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600698A token=0x600698A RVA=unavailable");
    }

    [Token(Token = "0x600698B")]
    public bool UpdateIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600698B token=0x600698B RVA=unavailable");
    }

    [Token(Token = "0x600698C")]
    public bool UpdateIfNeeded(out bool gpuBufferHasChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600698C token=0x600698C RVA=unavailable");
    }

    [Token(Token = "0x600698D")]
    public bool IsChanged(out int start, out int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600698D token=0x600698D RVA=unavailable");
    }

    [Token(Token = "0x600698E")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600698E token=0x600698E RVA=unavailable");
    }

    [Token(Token = "0x600698F")]
    ~GraphicsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600698F token=0x600698F RVA=unavailable");
    }

    [Token(Token = "0x6006990")]
    private void EnsureCapacity(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006990 token=0x6006990 RVA=unavailable");
    }

    [Token(Token = "0x6006991")]
    private void MarkChanged(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006991 token=0x6006991 RVA=unavailable");
    }

    [Token(Token = "0x6006992")]
    private void ResetChangeTracking()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006992 token=0x6006992 RVA=unavailable");
    }

    [Token(Token = "0x6006993")]
    private void Dispose(bool disposing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006993 token=0x6006993 RVA=unavailable");
    }

    [Token(Token = "0x6006994")]
    [Conditional("DEBUG")]
    private void ThrowIfDisposed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006994 token=0x6006994 RVA=unavailable");
    }

    [Token(Token = "0x6006995")]
    [Conditional("DEBUG")]
    private static void DebugCheckIndex(int index, int count, string paramName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006995 token=0x6006995 RVA=unavailable");
    }

    [Token(Token = "0x6006996")]
    static GraphicsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006996 token=0x6006996 RVA=unavailable");
    }
}
