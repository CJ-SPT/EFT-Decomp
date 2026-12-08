// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Audio.Weapons;

[Token(Token = "0x20010D3")]
public class NoOpFireModeSelector : IAudioFireModeSelector
{
    [Token(Token = "0x4006798")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<EEmitterFireMode> m_FireModeChanged;

    [Token(Token = "0x170010E3")]
    public EEmitterFireMode CurrentFireMode
    {
        [Token(Token = "0x6006EF3")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EF3 token=0x6006EF3 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x14000130")]
    public event Action<EEmitterFireMode> FireModeChanged
    {
        [Token(Token = "0x6006EF4")]
        [Address(RVA = "0x21AE600", Offset = "0x21AD000", VA = "0x1821AE600", Slot = "5")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EF4 token=0x6006EF4 RVA=0x21AE600"); }
        [Token(Token = "0x6006EF5")]
        [Address(RVA = "0x21AE710", Offset = "0x21AD110", VA = "0x1821AE710", Slot = "6")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EF5 token=0x6006EF5 RVA=0x21AE710"); }
    }

    [Token(Token = "0x6006EF6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void SetFireMode(EEmitterFireMode fireMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EF6 token=0x6006EF6 RVA=0x6C2000");
    }

    [Token(Token = "0x6006EF7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public NoOpFireModeSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EF7 token=0x6006EF7 RVA=0x6C2000");
    }
}
