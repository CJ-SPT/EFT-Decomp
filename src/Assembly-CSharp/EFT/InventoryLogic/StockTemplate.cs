// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F5D")]
public class StockTemplate : GearModTemplate, IFoldableComponentTemplate
{
    [Token(Token = "0x400F975")]
    [FieldOffset(Offset = "0x1A0")]
    public bool Foldable;

    [Token(Token = "0x400F976")]
    [FieldOffset(Offset = "0x1A1")]
    public bool Retractable;

    [Token(Token = "0x400F977")]
    [FieldOffset(Offset = "0x1A4")]
    public float HeatFactor;

    [Token(Token = "0x400F978")]
    [FieldOffset(Offset = "0x1A8")]
    public float CoolFactor;

    [Token(Token = "0x400F979")]
    [FieldOffset(Offset = "0x1AC")]
    public float DurabilityBurnModificator;

    [Token(Token = "0x400F97A")]
    [FieldOffset(Offset = "0x1B0")]
    public int SizeReduceRight;

    [Token(Token = "0x400F97B")]
    [FieldOffset(Offset = "0x1B8")]
    public string FoldedSlot;

    [Token(Token = "0x17002E11")]
    private int EFT_002EInventoryLogic_002EIFoldableComponentTemplate_002ESizeReduceRight
    {
        [Token(Token = "0x60121CA")]
        [Address(RVA = "0x10F20F0", Offset = "0x10F0AF0", VA = "0x1810F20F0", Slot = "13")]
        get
        {
            // Reimplemented token=0x060121CA nativeRVA=0x10F20F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SizeReduceRight;
        }
    }

    [Token(Token = "0x17002E12")]
    private string EFT_002EInventoryLogic_002EIFoldableComponentTemplate_002EFoldedSlot
    {
        [Token(Token = "0x60121CB")]
        [Address(RVA = "0x809B30", Offset = "0x808530", VA = "0x180809B30", Slot = "12")]
        get
        {
            // Reimplemented token=0x060121CB nativeRVA=0x809B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FoldedSlot;
        }
    }

    [Token(Token = "0x60121CC")]
    [Address(RVA = "0x109CBC0", Offset = "0x109B5C0", VA = "0x18109CBC0")]
    public StockTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121CC token=0x60121CC RVA=0x109CBC0");
    }
}
