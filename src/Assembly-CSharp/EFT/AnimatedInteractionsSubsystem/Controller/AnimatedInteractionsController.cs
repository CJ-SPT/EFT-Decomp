// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.AnimatedInteractionsSubsystem.Models;
using EFT.AnimatedInteractionsSubsystem.View;
using Il2CppDummyDll;

namespace EFT.AnimatedInteractionsSubsystem.Controller;

[Token(Token = "0x200291C")]
public class AnimatedInteractionsController : IAnimatedInteractionsController
{
    [Token(Token = "0x400E433")]
    [FieldOffset(Offset = "0x10")]
    private readonly IAnimatedInteractionsModel _model;

    [Token(Token = "0x400E434")]
    [FieldOffset(Offset = "0x18")]
    private readonly IAnimatedInteractionsView _view;

    [Token(Token = "0x400E435")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsInteractionInProcess__BackingField;

    [Token(Token = "0x400E436")]
    [FieldOffset(Offset = "0x28")]
    private PlayerAnimator _playerAnimator;

    [Token(Token = "0x170026DF")]
    public bool IsScheduleDenied
    {
        [Token(Token = "0x6010149")]
        [Address(RVA = "0xED47D0", Offset = "0xED31D0", VA = "0x180ED47D0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010149 token=0x6010149 RVA=0xED47D0"); }
    }

    [Token(Token = "0x170026E0")]
    public bool CanInteract
    {
        [Token(Token = "0x601014A")]
        [Address(RVA = "0xED4820", Offset = "0xED3220", VA = "0x180ED4820", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601014A token=0x601014A RVA=0xED4820"); }
    }

    [Token(Token = "0x170026E1")]
    public bool IsInteractionPlaying
    {
        [Token(Token = "0x601014B")]
        [Address(RVA = "0xED4870", Offset = "0xED3270", VA = "0x180ED4870", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601014B token=0x601014B RVA=0xED4870"); }
    }

    [Token(Token = "0x170026E2")]
    public bool IsInteractionInProcess
    {
        [Token(Token = "0x601014C")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601014C nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInteractionInProcess__BackingField;
        }
        [Token(Token = "0x601014D")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601014D nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInteractionInProcess__BackingField = value;
        }
    }

    [Token(Token = "0x601014E")]
    [Address(RVA = "0xED48C0", Offset = "0xED32C0", VA = "0x180ED48C0")]
    public AnimatedInteractionsController(PlayerAnimator playerAnimator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601014E token=0x601014E RVA=0xED48C0");
    }

    [Token(Token = "0x601014F")]
    [Address(RVA = "0xED4D60", Offset = "0xED3760", VA = "0x180ED4D60", Slot = "8")]
    public void SetInteraction(EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601014F token=0x601014F RVA=0xED4D60");
    }

    [Token(Token = "0x6010150")]
    [Address(RVA = "0xED4DC0", Offset = "0xED37C0", VA = "0x180ED4DC0", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010150 token=0x6010150 RVA=0xED4DC0");
    }

    [Token(Token = "0x6010151")]
    [Address(RVA = "0xED4FA0", Offset = "0xED39A0", VA = "0x180ED4FA0")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010151 token=0x6010151 RVA=0xED4FA0");
    }

    [Token(Token = "0x6010152")]
    [Address(RVA = "0xED5110", Offset = "0xED3B10", VA = "0x180ED5110")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010152 token=0x6010152 RVA=0xED5110");
    }

    [Token(Token = "0x6010153")]
    [Address(RVA = "0xED5280", Offset = "0xED3C80", VA = "0x180ED5280")]
    private void OnInteractionNeededPlay(byte interactionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010153 token=0x6010153 RVA=0xED5280");
    }

    [Token(Token = "0x6010154")]
    [Address(RVA = "0xED52E0", Offset = "0xED3CE0", VA = "0x180ED52E0")]
    private void OnInteractionStatusChanged(AnimatedInteractionCallback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010154 token=0x6010154 RVA=0xED52E0");
    }

    [Token(Token = "0x6010155")]
    [Address(RVA = "0xED5370", Offset = "0xED3D70", VA = "0x180ED5370")]
    private void OnInteractionForceReset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010155 token=0x6010155 RVA=0xED5370");
    }

    [Token(Token = "0x6010156")]
    [Address(RVA = "0xED53C0", Offset = "0xED3DC0", VA = "0x180ED53C0", Slot = "9")]
    public void ForceStopInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010156 token=0x6010156 RVA=0xED53C0");
    }
}
