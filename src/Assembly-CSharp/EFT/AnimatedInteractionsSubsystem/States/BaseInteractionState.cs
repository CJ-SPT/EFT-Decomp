// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.AnimatedInteractionsSubsystem.Models;
using Il2CppDummyDll;

namespace EFT.AnimatedInteractionsSubsystem.States;

[Token(Token = "0x20028EC")]
public abstract class BaseInteractionState
{
    [Token(Token = "0x400E42D")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly AnimatedInteractionInstruction Instruction__BackingField;

    [Token(Token = "0x400E42E")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<AnimatedInteractionCallback> m_OnChangeInteractionStatusEvent;

    [Token(Token = "0x170026BE")]
    public virtual AnimatedInteractionInstruction Instruction
    {
        [Token(Token = "0x60100F1")]
        [Address(RVA = "0xED41A0", Offset = "0xED2BA0", VA = "0x180ED41A0", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100F1 token=0x60100F1 RVA=0xED41A0"); }
    }

    [Token(Token = "0x14000330")]
    public event Action<AnimatedInteractionCallback> OnChangeInteractionStatusEvent
    {
        [Token(Token = "0x60100F2")]
        [Address(RVA = "0xED41C0", Offset = "0xED2BC0", VA = "0x180ED41C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100F2 token=0x60100F2 RVA=0xED41C0"); }
        [Token(Token = "0x60100F3")]
        [Address(RVA = "0xED42D0", Offset = "0xED2CD0", VA = "0x180ED42D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100F3 token=0x60100F3 RVA=0xED42D0"); }
    }

    [Token(Token = "0x60100F4")]
    [Address(RVA = "0x89A190", Offset = "0x898B90", VA = "0x18089A190", Slot = "5")]
    public virtual void OnStateEnter(AnimatedInteractionCallback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100F4 token=0x60100F4 RVA=0x89A190");
    }

    [Token(Token = "0x60100F5")]
    [Address(RVA = "0x89A190", Offset = "0x898B90", VA = "0x18089A190", Slot = "6")]
    public virtual void OnStateExit(AnimatedInteractionCallback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100F5 token=0x60100F5 RVA=0x89A190");
    }

    [Token(Token = "0x60100F6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected BaseInteractionState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060100F6 token=0x60100F6 RVA=0x6C2000");
    }
}
