// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DBB")]
public sealed class TogglableComponent : ItemComponent, ITogglableComponent, IItemComponent
{
    [Token(Token = "0x400F57E")]
    [FieldOffset(Offset = "0x18")]
    [Diffable]
    public bool On;

    [NonSerialized]
    [Token(Token = "0x400F57F")]
    [FieldOffset(Offset = "0x20")]
    public readonly BindableEvent OnChanged;

    [Token(Token = "0x17002BE7")]
    private bool EFT_002EInventoryLogic_002EITogglableComponent_002EOn
    {
        [Token(Token = "0x6011A48")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "6")]
        get
        {
            // Reimplemented token=0x06011A48 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.On;
        }
    }

    [Token(Token = "0x6011A49")]
    [Address(RVA = "0x1077C70", Offset = "0x1076670", VA = "0x181077C70")]
    public TogglableComponent(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A49 token=0x6011A49 RVA=0x1077C70");
    }

    [Token(Token = "0x6011A4A")]
    [Address(RVA = "0x1077D70", Offset = "0x1076770", VA = "0x181077D70", Slot = "7")]
    public void Toggle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A4A token=0x6011A4A RVA=0x1077D70");
    }

    [Token(Token = "0x6011A4B")]
    [Address(RVA = "0x1077DA0", Offset = "0x10767A0", VA = "0x181077DA0")]
    public void ForceToggle(bool targetToggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A4B token=0x6011A4B RVA=0x1077DA0");
    }

    [Token(Token = "0x6011A4C")]
    [Address(RVA = "0x1077DE0", Offset = "0x10767E0", VA = "0x181077DE0", Slot = "8")]
    public void ToggleSilent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A4C token=0x6011A4C RVA=0x1077DE0");
    }

    [Token(Token = "0x6011A4D")]
    [Address(RVA = "0x1077E10", Offset = "0x1076810", VA = "0x181077E10")]
    public OperationResult<ToggleResult> Set(bool value, bool simulate = false, bool silent = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011A4D token=0x6011A4D RVA=0x1077E10");
    }
}
