// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.AnimatedInteractionsSubsystem.Controller;
using Il2CppDummyDll;

namespace EFT.AnimatedInteractionsSubsystem;

[Token(Token = "0x20028D8")]
public class AnimatedInteractions : IAnimatedInteractions
{
    [Token(Token = "0x400E411")]
    [FieldOffset(Offset = "0x10")]
    private readonly IAnimatedInteractionsController _controller;

    [Token(Token = "0x170026AE")]
    public bool IsScheduleDenied
    {
        [Token(Token = "0x6010099")]
        [Address(RVA = "0xECF9D0", Offset = "0xECE3D0", VA = "0x180ECF9D0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010099 token=0x6010099 RVA=0xECF9D0"); }
    }

    [Token(Token = "0x170026AF")]
    public bool CanInteract
    {
        [Token(Token = "0x601009A")]
        [Address(RVA = "0xECFA20", Offset = "0xECE420", VA = "0x180ECFA20", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601009A token=0x601009A RVA=0xECFA20"); }
    }

    [Token(Token = "0x170026B0")]
    public bool IsInteractionPlaying
    {
        [Token(Token = "0x601009B")]
        [Address(RVA = "0xECFA70", Offset = "0xECE470", VA = "0x180ECFA70", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601009B token=0x601009B RVA=0xECFA70"); }
    }

    [Token(Token = "0x170026B1")]
    public bool IsInteractionInProcessByController
    {
        [Token(Token = "0x601009C")]
        [Address(RVA = "0xECFAC0", Offset = "0xECE4C0", VA = "0x180ECFAC0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601009C token=0x601009C RVA=0xECFAC0"); }
    }

    [Token(Token = "0x601009D")]
    [Address(RVA = "0xECFB10", Offset = "0xECE510", VA = "0x180ECFB10")]
    public AnimatedInteractions(PlayerAnimator playerAnimator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601009D token=0x601009D RVA=0xECFB10");
    }

    [Token(Token = "0x601009E")]
    [Address(RVA = "0xECFBD0", Offset = "0xECE5D0", VA = "0x180ECFBD0", Slot = "8")]
    public void SetInteraction(EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601009E token=0x601009E RVA=0xECFBD0");
    }

    [Token(Token = "0x601009F")]
    [Address(RVA = "0xECFC30", Offset = "0xECE630", VA = "0x180ECFC30", Slot = "9")]
    public void ForceStopInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601009F token=0x601009F RVA=0xECFC30");
    }

    [Token(Token = "0x60100A0")]
    [Address(RVA = "0xECFC80", Offset = "0xECE680", VA = "0x180ECFC80", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100A0 token=0x60100A0 RVA=0xECFC80");
    }
}
