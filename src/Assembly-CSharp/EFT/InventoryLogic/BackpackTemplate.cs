// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F7E")]
public class BackpackTemplate : SearchableItemTemplate, IGridLayoutComponentTemplate, IEquipmentPenaltyComponentTemplate
{
    [Token(Token = "0x400FA81")]
    [FieldOffset(Offset = "0x180")]
    public bool LeanWeaponAgainstBody;

    [Token(Token = "0x400FA82")]
    [FieldOffset(Offset = "0x188")]
    public string GridLayoutName;

    [Token(Token = "0x400FA83")]
    [FieldOffset(Offset = "0x190")]
    public float speedPenaltyPercent;

    [Token(Token = "0x400FA84")]
    [FieldOffset(Offset = "0x194")]
    public float mousePenalty;

    [Token(Token = "0x400FA85")]
    [FieldOffset(Offset = "0x198")]
    public float weaponErgonomicPenalty;

    [Token(Token = "0x17002EA9")]
    private string EFT_002EInventoryLogic_002EIGridLayoutComponentTemplate_002ELayoutName
    {
        [Token(Token = "0x6012300")]
        [Address(RVA = "0x809920", Offset = "0x808320", VA = "0x180809920", Slot = "17")]
        get
        {
            // Reimplemented token=0x06012300 nativeRVA=0x809920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GridLayoutName;
        }
    }

    [Token(Token = "0x17002EAA")]
    private float EFT_002EInventoryLogic_002EIEquipmentPenaltyComponentTemplate_002ESpeedPenaltyPercent
    {
        [Token(Token = "0x6012301")]
        [Address(RVA = "0x109BF00", Offset = "0x109A900", VA = "0x18109BF00", Slot = "18")]
        get
        {
            // Reimplemented token=0x06012301 nativeRVA=0x109BF00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.speedPenaltyPercent;
        }
    }

    [Token(Token = "0x17002EAB")]
    private float EFT_002EInventoryLogic_002EIEquipmentPenaltyComponentTemplate_002EMousePenalty
    {
        [Token(Token = "0x6012302")]
        [Address(RVA = "0xE23FE0", Offset = "0xE229E0", VA = "0x180E23FE0", Slot = "19")]
        get
        {
            // Reimplemented token=0x06012302 nativeRVA=0xE23FE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mousePenalty;
        }
    }

    [Token(Token = "0x17002EAC")]
    private float EFT_002EInventoryLogic_002EIEquipmentPenaltyComponentTemplate_002EWeaponErgonomicPenalty
    {
        [Token(Token = "0x6012303")]
        [Address(RVA = "0x1102140", Offset = "0x1100B40", VA = "0x181102140", Slot = "20")]
        get
        {
            // Reimplemented token=0x06012303 nativeRVA=0x1102140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.weaponErgonomicPenalty;
        }
    }

    [Token(Token = "0x6012304")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public BackpackTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012304 token=0x6012304 RVA=0x1099E60");
    }
}
