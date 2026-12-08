// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A61")]
public class MedsAnimationHandsController : BaseAnimationHandsController
{
    [Token(Token = "0x400E971")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<Type, Func<IHandOperation>> _handsOperationFactories;

    [Token(Token = "0x400E972")]
    [FieldOffset(Offset = "0x80")]
    private int _roundRobin;

    [Token(Token = "0x400E973")]
    [FieldOffset(Offset = "0x88")]
    private AnimationVariantsComponent _animationVariantsComponent;

    [Token(Token = "0x17002809")]
    protected override Dictionary<Type, Func<IHandOperation>> HandsOperationFactories
    {
        [Token(Token = "0x601089A")]
        [Address(RVA = "0xF4CBF0", Offset = "0xF4B5F0", VA = "0x180F4CBF0", Slot = "54")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601089A token=0x601089A RVA=0xF4CBF0"); }
    }

    [Token(Token = "0x601089B")]
    [Address(RVA = "0xF4CC50", Offset = "0xF4B650", VA = "0x180F4CC50")]
    public void InitializeMedsAnimationVariant(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601089B token=0x601089B RVA=0xF4CC50");
    }

    [Token(Token = "0x601089C")]
    [Address(RVA = "0xF4CEF0", Offset = "0xF4B8F0", VA = "0x180F4CEF0")]
    private bool TryGetVariantsLength(out int length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601089C token=0x601089C RVA=0xF4CEF0");
    }

    [Token(Token = "0x601089D")]
    [Address(RVA = "0xF4CF70", Offset = "0xF4B970", VA = "0x180F4CF70")]
    private void BumpAnimationVariant()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601089D token=0x601089D RVA=0xF4CF70");
    }

    [Token(Token = "0x601089E")]
    [Address(RVA = "0xF4D060", Offset = "0xF4BA60", VA = "0x180F4D060")]
    public void OnNetworkMedEffectAdded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601089E token=0x601089E RVA=0xF4D060");
    }

    [Token(Token = "0x601089F")]
    [Address(RVA = "0xF4D090", Offset = "0xF4BA90", VA = "0x180F4D090")]
    public void OnNetworkMedEffectRemoved()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601089F token=0x601089F RVA=0xF4D090");
    }

    [Token(Token = "0x60108A0")]
    [Address(RVA = "0xF4D0C0", Offset = "0xF4BAC0", VA = "0x180F4D0C0", Slot = "86")]
    protected override void OnAnimatorOutUse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108A0 token=0x60108A0 RVA=0xF4D0C0");
    }

    [Token(Token = "0x60108A1")]
    [Address(RVA = "0xF49F20", Offset = "0xF48920", VA = "0x180F49F20")]
    public MedsAnimationHandsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108A1 token=0x60108A1 RVA=0xF49F20");
    }

    [Token(Token = "0x60108A2")]
    [Address(RVA = "0xF4D110", Offset = "0xF4BB10", VA = "0x180F4D110")]
    static MedsAnimationHandsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060108A2 token=0x60108A2 RVA=0xF4D110");
    }
}
