// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using AnimationEventSystem;
using Il2CppDummyDll;

namespace EFT.ZombieEventsConsumers;

[Token(Token = "0x20028D2")]
public class ZombieFireBulletEventConsumer : BaseEventConsumer, IZombieFireBulletEvents
{
    [Token(Token = "0x400E402")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<IAnimatorEventParameter> m_OnZombieFireBulletEvent;

    [Token(Token = "0x14000324")]
    public event Action<IAnimatorEventParameter> OnZombieFireBulletEvent
    {
        [Token(Token = "0x6010071")]
        [Address(RVA = "0xECDED0", Offset = "0xECC8D0", VA = "0x180ECDED0", Slot = "5")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010071 token=0x6010071 RVA=0xECDED0"); }
        [Token(Token = "0x6010072")]
        [Address(RVA = "0xECDFE0", Offset = "0xECC9E0", VA = "0x180ECDFE0", Slot = "6")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010072 token=0x6010072 RVA=0xECDFE0"); }
    }

    [Token(Token = "0x6010070")]
    [Address(RVA = "0xECDD70", Offset = "0xECC770", VA = "0x180ECDD70")]
    public ZombieFireBulletEventConsumer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010070 token=0x6010070 RVA=0xECDD70");
    }

    [Token(Token = "0x6010073")]
    [Address(RVA = "0x89A190", Offset = "0x898B90", VA = "0x18089A190")]
    private void OnZombieFireBullet(IAnimatorEventParameter parameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010073 token=0x6010073 RVA=0x89A190");
    }
}
