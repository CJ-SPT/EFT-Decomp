// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.AnimatedInteractionsSubsystem.States;

[Token(Token = "0x2002915")]
public class InteractionStateContainer : StateMachineBehaviour, IInteractionStateBehaviour, IStateBehaviour
{
    [Token(Token = "0x400E431")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private EInteraction _interactionName;

    [Token(Token = "0x400E432")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private BaseInteractionState EncapsulatedState__BackingField;

    [Token(Token = "0x170026D9")]
    public EInteraction Interaction
    {
        [Token(Token = "0x6010139")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "18")]
        get
        {
            // Reimplemented token=0x06010139 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._interactionName;
        }
    }

    [Token(Token = "0x170026DA")]
    public BaseInteractionState EncapsulatedState
    {
        [Token(Token = "0x601013A")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601013A nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EncapsulatedState__BackingField;
        }
        [Token(Token = "0x601013B")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20", Slot = "20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601013B token=0x601013B RVA=0x710A20"); }
    }

    [Token(Token = "0x601013C")]
    [Address(RVA = "0xED46B0", Offset = "0xED30B0", VA = "0x180ED46B0", Slot = "4")]
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601013C token=0x601013C RVA=0xED46B0");
    }

    [Token(Token = "0x601013D")]
    [Address(RVA = "0xED4700", Offset = "0xED3100", VA = "0x180ED4700", Slot = "6")]
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601013D token=0x601013D RVA=0xED4700");
    }

    [Token(Token = "0x601013E")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public InteractionStateContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601013E token=0x601013E RVA=0x9624C0");
    }
}
