// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E7C")]
public class EquipmentTemplate : CompoundItemTemplate, ISlotBlockerComponentTemplate
{
    [Token(Token = "0x400F772")]
    [FieldOffset(Offset = "0x170")]
    public bool BlocksEarpiece;

    [Token(Token = "0x400F773")]
    [FieldOffset(Offset = "0x171")]
    public bool BlocksEyewear;

    [Token(Token = "0x400F774")]
    [FieldOffset(Offset = "0x172")]
    public bool BlocksFaceCover;

    [Token(Token = "0x400F775")]
    [FieldOffset(Offset = "0x173")]
    public bool BlocksHeadwear;

    [Token(Token = "0x17002CC2")]
    private bool EFT_002EInventoryLogic_002EISlotBlockerComponentTemplate_002EBlocksEarpiece
    {
        [Token(Token = "0x6011D90")]
        [Address(RVA = "0x7774B0", Offset = "0x775EB0", VA = "0x1807774B0", Slot = "12")]
        get
        {
            // Reimplemented token=0x06011D90 nativeRVA=0x7774B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BlocksEarpiece;
        }
    }

    [Token(Token = "0x17002CC3")]
    private bool EFT_002EInventoryLogic_002EISlotBlockerComponentTemplate_002EBlocksEyewear
    {
        [Token(Token = "0x6011D91")]
        [Address(RVA = "0x70C270", Offset = "0x70AC70", VA = "0x18070C270", Slot = "13")]
        get
        {
            // Reimplemented token=0x06011D91 nativeRVA=0x70C270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BlocksEyewear;
        }
    }

    [Token(Token = "0x17002CC4")]
    private bool EFT_002EInventoryLogic_002EISlotBlockerComponentTemplate_002EBlocksFaceCover
    {
        [Token(Token = "0x6011D92")]
        [Address(RVA = "0x10C0130", Offset = "0x10BEB30", VA = "0x1810C0130", Slot = "14")]
        get
        {
            // Reimplemented token=0x06011D92 nativeRVA=0x10C0130.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BlocksFaceCover;
        }
    }

    [Token(Token = "0x17002CC5")]
    private bool EFT_002EInventoryLogic_002EISlotBlockerComponentTemplate_002EBlocksHeadwear
    {
        [Token(Token = "0x6011D93")]
        [Address(RVA = "0x70C280", Offset = "0x70AC80", VA = "0x18070C280", Slot = "15")]
        get
        {
            // Reimplemented token=0x06011D93 nativeRVA=0x70C280.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BlocksHeadwear;
        }
    }

    [Token(Token = "0x17002CC6")]
    private bool EFT_002EInventoryLogic_002EISlotBlockerComponentTemplate_002EBlocksArmorVest
    {
        [Token(Token = "0x6011D94")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "16")]
        get
        {
            // Reimplemented token=0x06011D94 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6011D95")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public EquipmentTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D95 token=0x6011D95 RVA=0x1099E60");
    }
}
