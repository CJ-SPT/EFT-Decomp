// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Diz.Binding;

[Token(Token = "0x2000008")]
public sealed class BindableEvent : IBindableEvent
{
    [Token(Token = "0x2000009")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x400000C")]
        [FieldOffset(Offset = "0x10")]
        public BindableEvent _003C_003E4__this;

        [Token(Token = "0x400000D")]
        [FieldOffset(Offset = "0x18")]
        public Action handler;

        [Token(Token = "0x6000038")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=0x6C2000");
        }

        [Token(Token = "0x6000039")]
        [Address(RVA = "0x280C390", Offset = "0x280AD90", VA = "0x18280C390")]
        internal void _003CSubscribe_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=0x280C390");
        }
    }

    [Token(Token = "0x400000B")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m__onChange;

    [Token(Token = "0x1400000B")]
    private event Action _onChange
    {
        [Token(Token = "0x6000032")]
        [Address(RVA = "0x280BF40", Offset = "0x280A940", VA = "0x18280BF40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=0x280BF40"); }
        [Token(Token = "0x6000033")]
        [Address(RVA = "0x280C030", Offset = "0x280AA30", VA = "0x18280C030")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=0x280C030"); }
    }

    [Token(Token = "0x6000034")]
    [Address(RVA = "0x280C120", Offset = "0x280AB20", VA = "0x18280C120", Slot = "4")]
    public Action Subscribe(Action handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=0x280C120");
    }

    [Token(Token = "0x6000035")]
    [Address(RVA = "0x280C350", Offset = "0x280AD50", VA = "0x18280C350", Slot = "5")]
    public Action Bind(Action handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=0x280C350");
    }

    [Token(Token = "0x6000036")]
    [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
    public void Invoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=0x8F63A0");
    }

    [Token(Token = "0x6000037")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BindableEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=0x6C2000");
    }
}

[Token(Token = "0x200000A")]
public sealed class BindableEvent<T> : IBindableEvent<T>
{
    [Token(Token = "0x200000B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x400000F")]
        [FieldOffset(Offset = "0x0")]
        public BindableEvent<T> _003C_003E4__this;

        [Token(Token = "0x4000010")]
        [FieldOffset(Offset = "0x0")]
        public Action<T> handler;

        [Token(Token = "0x6000040")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000040 token=0x6000040 RVA=unavailable");
        }

        [Token(Token = "0x6000041")]
        internal void _003CBind_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000041 token=0x6000041 RVA=unavailable");
        }
    }

    [Token(Token = "0x200000C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x4000011")]
        [FieldOffset(Offset = "0x0")]
        public BindableEvent<T> _003C_003E4__this;

        [Token(Token = "0x4000012")]
        [FieldOffset(Offset = "0x0")]
        public Action<T> handler;

        [Token(Token = "0x6000042")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000042 token=0x6000042 RVA=unavailable");
        }

        [Token(Token = "0x6000043")]
        internal void _003CSubscribe_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000043 token=0x6000043 RVA=unavailable");
        }
    }

    [Token(Token = "0x400000E")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<T> m__onChange;

    [Token(Token = "0x1400000C")]
    private event Action<T> _onChange
    {
        [Token(Token = "0x600003A")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=unavailable"); }
        [Token(Token = "0x600003B")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=unavailable"); }
    }

    [Token(Token = "0x600003C")]
    public Action Bind(Action<T> handler, T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=unavailable");
    }

    [Token(Token = "0x600003D")]
    public Action Subscribe(Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=unavailable");
    }

    [Token(Token = "0x600003E")]
    public void Invoke(T arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=unavailable");
    }

    [Token(Token = "0x600003F")]
    public BindableEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003F token=0x600003F RVA=unavailable");
    }
}
