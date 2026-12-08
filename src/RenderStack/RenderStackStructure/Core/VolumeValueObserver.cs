// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003D3")]
public sealed class VolumeValueObserver<T> : IDisposable
    where T : struct, IEquatable<T>
{
    [Token(Token = "0x20003D4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x400191B")]
        [FieldOffset(Offset = "0x0")]
        public VolumeValueObserver<T> _003C_003E4__this;

        [Token(Token = "0x400191C")]
        [FieldOffset(Offset = "0x0")]
        public VolumeValue<T> value;

        [Token(Token = "0x60019E0")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019E0 token=0x60019E0 RVA=unavailable");
        }

        [Token(Token = "0x60019E1")]
        internal void _003CRefresh_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019E1 token=0x60019E1 RVA=unavailable");
        }
    }

    [Token(Token = "0x4001916")]
    [FieldOffset(Offset = "0x0")]
    private readonly Func<RenderStack, VolumeValue<T>> _getValue;

    [Token(Token = "0x4001917")]
    [FieldOffset(Offset = "0x0")]
    private RenderStack _stack;

    [Token(Token = "0x4001918")]
    [FieldOffset(Offset = "0x0")]
    private VolumeValue<T> _value;

    [Token(Token = "0x4001919")]
    [FieldOffset(Offset = "0x0")]
    private Action _valueChanged;

    [Token(Token = "0x400191A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<T> m_CurrentChanged;

    [Token(Token = "0x1700094F")]
    public VolumeValue<T> Value
    {
        [Token(Token = "0x60019D9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019D9 token=0x60019D9 RVA=unavailable"); }
    }

    [Token(Token = "0x14000022")]
    public event Action<T> CurrentChanged
    {
        [Token(Token = "0x60019DA")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019DA token=0x60019DA RVA=unavailable"); }
        [Token(Token = "0x60019DB")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019DB token=0x60019DB RVA=unavailable"); }
    }

    [Token(Token = "0x60019DC")]
    public VolumeValueObserver(Func<RenderStack, VolumeValue<T>> getValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019DC token=0x60019DC RVA=unavailable");
    }

    [Token(Token = "0x60019DD")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019DD token=0x60019DD RVA=unavailable");
    }

    [Token(Token = "0x60019DE")]
    private void Refresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019DE token=0x60019DE RVA=unavailable");
    }

    [Token(Token = "0x60019DF")]
    private void OnCurrentChanged(VolumeValue<T> value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019DF token=0x60019DF RVA=unavailable");
    }
}
