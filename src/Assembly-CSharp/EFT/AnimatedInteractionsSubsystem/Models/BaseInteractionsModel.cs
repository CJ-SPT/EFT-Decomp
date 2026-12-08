// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.AnimatedInteractionsSubsystem.States;
using Il2CppDummyDll;

namespace EFT.AnimatedInteractionsSubsystem.Models;

[Token(Token = "0x20028E0")]
public abstract class BaseInteractionsModel : IAnimatedStates
{
    [Token(Token = "0x400E42C")]
    [FieldOffset(Offset = "0x10")]
    protected Dictionary<EInteraction, BaseInteractionState> encapsulatedStates;

    [Token(Token = "0x170026BC")]
    public Dictionary<EInteraction, BaseInteractionState> EncapsulatedStates
    {
        [Token(Token = "0x60100D3")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x060100D3 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.encapsulatedStates;
        }
    }

    [Token(Token = "0x60100D4")]
    [Address(RVA = "0xED29A0", Offset = "0xED13A0", VA = "0x180ED29A0")]
    public BaseInteractionsModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100D4 token=0x60100D4 RVA=0xED29A0");
    }

    [Token(Token = "0x60100D5")]
    public abstract AnimatedInteractionInstruction HandleInteraction(EInteraction interaction);

    [Token(Token = "0x60100D6")]
    protected abstract void InitializeStates();

    [Token(Token = "0x60100D7")]
    [Address(RVA = "0xED29C0", Offset = "0xED13C0", VA = "0x180ED29C0")]
    public bool HasInteraction(EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100D7 token=0x60100D7 RVA=0xED29C0");
    }
}
