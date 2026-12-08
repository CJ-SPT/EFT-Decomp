// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.GlobalEvents.AudioEvents;

[Token(Token = "0x20032DE")]
public class PlayerInteractionEvent : BaseEvent
{
    [Token(Token = "0x4010630")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string InteractionTag__BackingField;

    [Token(Token = "0x4010631")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private EInteractionStatus InteractionStatus__BackingField;

    [Token(Token = "0x170031AB")]
    public string InteractionTag
    {
        [Token(Token = "0x601349A")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601349A nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractionTag__BackingField;
        }
        [Token(Token = "0x601349B")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601349B token=0x601349B RVA=0x759C30"); }
    }

    [Token(Token = "0x170031AC")]
    public EInteractionStatus InteractionStatus
    {
        [Token(Token = "0x601349C")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601349C nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InteractionStatus__BackingField;
        }
        [Token(Token = "0x601349D")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601349D nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InteractionStatus__BackingField = value;
        }
    }

    [Token(Token = "0x601349E")]
    [Address(RVA = "0x121F3C0", Offset = "0x121DDC0", VA = "0x18121F3C0")]
    public void Invoke(string interactionTag, EInteractionStatus interactionStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601349E token=0x601349E RVA=0x121F3C0");
    }

    [Token(Token = "0x601349F")]
    [Address(RVA = "0x121F810", Offset = "0x121E210", VA = "0x18121F810", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601349F token=0x601349F RVA=0x121F810");
    }

    [Token(Token = "0x60134A0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlayerInteractionEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060134A0 token=0x60134A0 RVA=0x6C2000");
    }
}
