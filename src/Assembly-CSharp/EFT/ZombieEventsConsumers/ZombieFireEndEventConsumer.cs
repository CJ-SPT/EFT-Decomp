// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using AnimationEventSystem;
using Il2CppDummyDll;

namespace EFT.ZombieEventsConsumers;

[Token(Token = "0x20028D4")]
public class ZombieFireEndEventConsumer : BaseEventConsumer, IZombieFireEndEvents
{
    [Token(Token = "0x400E403")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<IAnimatorEventParameter> m_OnZombieFireEndEvent;

    [Token(Token = "0x14000326")]
    public event Action<IAnimatorEventParameter> OnZombieFireEndEvent
    {
        [Token(Token = "0x6010077")]
        [Address(RVA = "0xECE250", Offset = "0xECCC50", VA = "0x180ECE250", Slot = "5")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010077 token=0x6010077 RVA=0xECE250"); }
        [Token(Token = "0x6010078")]
        [Address(RVA = "0xECE360", Offset = "0xECCD60", VA = "0x180ECE360", Slot = "6")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010078 token=0x6010078 RVA=0xECE360"); }
    }

    [Token(Token = "0x6010076")]
    [Address(RVA = "0xECE0F0", Offset = "0xECCAF0", VA = "0x180ECE0F0")]
    public ZombieFireEndEventConsumer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010076 token=0x6010076 RVA=0xECE0F0");
    }

    [Token(Token = "0x6010079")]
    [Address(RVA = "0x89A190", Offset = "0x898B90", VA = "0x18089A190")]
    private void OnZombieFireEnd(IAnimatorEventParameter parameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010079 token=0x6010079 RVA=0x89A190");
    }
}
