// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B0E")]
public sealed class ObservedPlayerMovementController
{
    [Token(Token = "0x400EE39")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private ObservedPlayerMovementModel Model__BackingField;

    [Token(Token = "0x400EE3A")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private readonly ObservedPlayerStateContext ObservedPlayerStateContext__BackingField;

    [Token(Token = "0x400EE3B")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private readonly ObservedVaultingParameters ObservedVaultingParameters__BackingField;

    [Token(Token = "0x170028B0")]
    public ObservedPlayerMovementModel Model
    {
        [Token(Token = "0x6010D0B")]
        [Address(RVA = "0xFCA9D0", Offset = "0xFC93D0", VA = "0x180FCA9D0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D0B token=0x6010D0B RVA=0xFCA9D0"); }
        [Token(Token = "0x6010D0C")]
        [Address(RVA = "0xFCAA40", Offset = "0xFC9440", VA = "0x180FCAA40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D0C token=0x6010D0C RVA=0xFCAA40"); }
    }

    [Token(Token = "0x170028B1")]
    public ObservedPlayerStateContext ObservedPlayerStateContext
    {
        [Token(Token = "0x6010D0D")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D0D nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObservedPlayerStateContext__BackingField;
        }
    }

    [Token(Token = "0x170028B2")]
    public ObservedVaultingParameters ObservedVaultingParameters
    {
        [Token(Token = "0x6010D0E")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D0E nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObservedVaultingParameters__BackingField;
        }
    }

    [Token(Token = "0x6010D0F")]
    [Address(RVA = "0xFCAAB0", Offset = "0xFC94B0", VA = "0x180FCAAB0")]
    public ObservedPlayerMovementController(
        IPlayerStateContainerBehaviour[] playerStates,
        ObservedPlayerStateContext context,
        ObservedPlayerMovementModel model
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D0F token=0x6010D0F RVA=0xFCAAB0");
    }

    [Token(Token = "0x6010D10")]
    [Address(RVA = "0xFCAC50", Offset = "0xFC9650", VA = "0x180FCAC50")]
    public void Apply(ObservedPlayerMovementModel nextModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D10 token=0x6010D10 RVA=0xFCAC50");
    }

    [Token(Token = "0x6010D11")]
    [Address(RVA = "0xFCB310", Offset = "0xFC9D10", VA = "0x180FCB310")]
    public void Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D11 token=0x6010D11 RVA=0xFCB310");
    }

    [Token(Token = "0x6010D12")]
    [Address(RVA = "0xFCB4D0", Offset = "0xFC9ED0", VA = "0x180FCB4D0")]
    private void SpecificExecute(PhysicalParametersCommandMessage physicalParametersCommandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D12 token=0x6010D12 RVA=0xFCB4D0");
    }

    [Token(Token = "0x6010D13")]
    [Address(RVA = "0xFCB520", Offset = "0xFC9F20", VA = "0x180FCB520")]
    private void SpecificExecute(DoorUnlockInteractionMessage doorInteractionMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D13 token=0x6010D13 RVA=0xFCB520");
    }

    [Token(Token = "0x6010D14")]
    [Address(RVA = "0xFCB840", Offset = "0xFCA240", VA = "0x180FCB840")]
    private void SpecificExecute(DoorBreachInteractionMessage doorBreachInteractionMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D14 token=0x6010D14 RVA=0xFCB840");
    }

    [Token(Token = "0x6010D15")]
    [Address(RVA = "0xFCBA10", Offset = "0xFCA410", VA = "0x180FCBA10")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D15 token=0x6010D15 RVA=0xFCBA10");
    }
}
