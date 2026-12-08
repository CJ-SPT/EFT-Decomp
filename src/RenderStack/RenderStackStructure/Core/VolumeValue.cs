// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003D1")]
public sealed class VolumeValue<T>
    where T : struct, IEquatable<T>
{
    [Token(Token = "0x20003D2")]
    public delegate void Normalizer(ref T value);

    [Token(Token = "0x400190E")]
    [FieldOffset(Offset = "0x0")]
    private T _baseline;

    [Token(Token = "0x400190F")]
    [FieldOffset(Offset = "0x0")]
    private T _current;

    [Token(Token = "0x4001910")]
    [FieldOffset(Offset = "0x0")]
    internal T Staged;

    [Token(Token = "0x4001911")]
    [FieldOffset(Offset = "0x0")]
    private readonly Normalizer _normalize;

    [Token(Token = "0x4001912")]
    [FieldOffset(Offset = "0x0")]
    private int _bindings;

    [Token(Token = "0x4001913")]
    [FieldOffset(Offset = "0x0")]
    private bool _applied;

    [Token(Token = "0x4001914")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_BaselineChanged;

    [Token(Token = "0x4001915")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action m_CurrentChanged;

    [Token(Token = "0x1700094D")]
    public T Baseline
    {
        [Token(Token = "0x60019C7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019C7 token=0x60019C7 RVA=unavailable"); }
        [Token(Token = "0x60019C8")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019C8 token=0x60019C8 RVA=unavailable"); }
    }

    [Token(Token = "0x1700094E")]
    public ref readonly T Current
    {
        [Token(Token = "0x60019C9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019C9 token=0x60019C9 RVA=unavailable"); }
    }

    [Token(Token = "0x14000020")]
    internal event Action BaselineChanged
    {
        [Token(Token = "0x60019CA")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019CA token=0x60019CA RVA=unavailable"); }
        [Token(Token = "0x60019CB")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019CB token=0x60019CB RVA=unavailable"); }
    }

    [Token(Token = "0x14000021")]
    public event Action CurrentChanged
    {
        [Token(Token = "0x60019CC")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019CC token=0x60019CC RVA=unavailable"); }
        [Token(Token = "0x60019CD")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019CD token=0x60019CD RVA=unavailable"); }
    }

    [Token(Token = "0x60019CE")]
    public VolumeValue(T value, Normalizer normalize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019CE token=0x60019CE RVA=unavailable");
    }

    [Token(Token = "0x60019CF")]
    internal void Bind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019CF token=0x60019CF RVA=unavailable");
    }

    [Token(Token = "0x60019D0")]
    internal void Unbind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D0 token=0x60019D0 RVA=unavailable");
    }

    [Token(Token = "0x60019D1")]
    internal void Stage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D1 token=0x60019D1 RVA=unavailable");
    }

    [Token(Token = "0x60019D2")]
    internal void ApplyStaged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D2 token=0x60019D2 RVA=unavailable");
    }

    [Token(Token = "0x60019D3")]
    internal void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D3 token=0x60019D3 RVA=unavailable");
    }

    [Token(Token = "0x60019D4")]
    private void SetCurrent(in T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D4 token=0x60019D4 RVA=unavailable");
    }
}
