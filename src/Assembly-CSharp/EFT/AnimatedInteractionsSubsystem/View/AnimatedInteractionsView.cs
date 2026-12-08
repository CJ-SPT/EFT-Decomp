// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.AnimatedInteractionsSubsystem.View;

[Token(Token = "0x20028DA")]
public class AnimatedInteractionsView : IAnimatedInteractionsView
{
    [Token(Token = "0x400E412")]
    private const int INTERACTION_LAYER_INDEX = 14;

    [Token(Token = "0x400E413")]
    private const string INTERACTION_IDLE_STATE = "Idle";

    [Token(Token = "0x400E414")]
    [FieldOffset(Offset = "0x10")]
    private readonly int IS_INTERACTION_PARAMETR_HASH;

    [Token(Token = "0x400E415")]
    [FieldOffset(Offset = "0x14")]
    private readonly int INTERACTION_INDEX_PARAMETR_HASH;

    [Token(Token = "0x400E416")]
    [FieldOffset(Offset = "0x18")]
    private readonly IAnimator _animatorWrapper;

    [Token(Token = "0x60100A8")]
    [Address(RVA = "0xECFD20", Offset = "0xECE720", VA = "0x180ECFD20")]
    public AnimatedInteractionsView(IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100A8 token=0x60100A8 RVA=0xECFD20");
    }

    [Token(Token = "0x60100A9")]
    [Address(RVA = "0xECFDE0", Offset = "0xECE7E0", VA = "0x180ECFDE0", Slot = "4")]
    public void ShowInteraction(byte interactionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100A9 token=0x60100A9 RVA=0xECFDE0");
    }

    [Token(Token = "0x60100AA")]
    [Address(RVA = "0xECFE70", Offset = "0xECE870", VA = "0x180ECFE70", Slot = "5")]
    public void StopInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100AA token=0x60100AA RVA=0xECFE70");
    }

    [Token(Token = "0x60100AB")]
    [Address(RVA = "0xECFED0", Offset = "0xECE8D0", VA = "0x180ECFED0", Slot = "6")]
    public void ResetInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100AB token=0x60100AB RVA=0xECFED0");
    }

    [Token(Token = "0x60100AC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100AC token=0x60100AC RVA=0x6C2000");
    }
}
