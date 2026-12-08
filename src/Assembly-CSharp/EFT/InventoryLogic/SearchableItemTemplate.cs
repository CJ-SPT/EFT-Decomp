// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F3F")]
public class SearchableItemTemplate : CompoundItemTemplate, ISlotBlockerComponentTemplate
{
    [Token(Token = "0x400F953")]
    [FieldOffset(Offset = "0x170")]
    public string SearchSound;

    [Token(Token = "0x400F954")]
    [FieldOffset(Offset = "0x178")]
    public bool BlocksArmorVest;

    [Token(Token = "0x17002DF3")]
    private bool EFT_002EInventoryLogic_002EISlotBlockerComponentTemplate_002EBlocksEarpiece
    {
        [Token(Token = "0x6012167")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "12")]
        get
        {
            // Reimplemented token=0x06012167 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002DF4")]
    private bool EFT_002EInventoryLogic_002EISlotBlockerComponentTemplate_002EBlocksEyewear
    {
        [Token(Token = "0x6012168")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "13")]
        get
        {
            // Reimplemented token=0x06012168 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002DF5")]
    private bool EFT_002EInventoryLogic_002EISlotBlockerComponentTemplate_002EBlocksFaceCover
    {
        [Token(Token = "0x6012169")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "14")]
        get
        {
            // Reimplemented token=0x06012169 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002DF6")]
    private bool EFT_002EInventoryLogic_002EISlotBlockerComponentTemplate_002EBlocksHeadwear
    {
        [Token(Token = "0x601216A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "15")]
        get
        {
            // Reimplemented token=0x0601216A nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002DF7")]
    private bool EFT_002EInventoryLogic_002EISlotBlockerComponentTemplate_002EBlocksArmorVest
    {
        [Token(Token = "0x601216B")]
        [Address(RVA = "0x10EF120", Offset = "0x10EDB20", VA = "0x1810EF120", Slot = "16")]
        get
        {
            // Reimplemented token=0x0601216B nativeRVA=0x10EF120.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BlocksArmorVest;
        }
    }

    [Token(Token = "0x601216C")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public SearchableItemTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601216C token=0x601216C RVA=0x1099E60");
    }
}
