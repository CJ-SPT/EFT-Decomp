// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E35")]
public class ArmoredEquipmentTemplate
    : EquipmentTemplate,
        IRepairableComponentTemplate,
        IArmorComponentTemplate,
        IEquipmentPenaltyComponentTemplate,
        IFaceShieldComponentTemplate
{
    [Token(Token = "0x400F6FE")]
    [FieldOffset(Offset = "0x178")]
    public bool FaceShieldComponent;

    [Token(Token = "0x400F6FF")]
    [FieldOffset(Offset = "0x179")]
    public bool HasHinge;

    [Token(Token = "0x400F700")]
    [FieldOffset(Offset = "0x17C")]
    public int Durability;

    [Token(Token = "0x400F701")]
    [FieldOffset(Offset = "0x180")]
    public int MaxDurability;

    [Token(Token = "0x400F702")]
    [FieldOffset(Offset = "0x184")]
    public int armorClass;

    [Token(Token = "0x400F703")]
    [FieldOffset(Offset = "0x188")]
    public float speedPenaltyPercent;

    [Token(Token = "0x400F704")]
    [FieldOffset(Offset = "0x18C")]
    public float mousePenalty;

    [Token(Token = "0x400F705")]
    [FieldOffset(Offset = "0x190")]
    public float weaponErgonomicPenalty;

    [Token(Token = "0x400F706")]
    [FieldOffset(Offset = "0x194")]
    public MaterialType MaterialType;

    [Token(Token = "0x400F707")]
    [FieldOffset(Offset = "0x198")]
    public EArmorType ArmorType;

    [Token(Token = "0x400F708")]
    [FieldOffset(Offset = "0x19C")]
    public float BluntThroughput;

    [Token(Token = "0x400F709")]
    [FieldOffset(Offset = "0x1A0")]
    public EArmorMaterial ArmorMaterial;

    [Token(Token = "0x400F70A")]
    [FieldOffset(Offset = "0x1A4")]
    public Vector3 RicochetParams;

    [Token(Token = "0x400F70B")]
    [FieldOffset(Offset = "0x1B0")]
    public EDeafStrength DeafStrength;

    [Token(Token = "0x400F70C")]
    [FieldOffset(Offset = "0x1B8")]
    public EBodyPartColliderType[] armorColliders;

    [Token(Token = "0x400F70D")]
    [FieldOffset(Offset = "0x1C0")]
    public EArmorPlateCollider[] armorPlateColliders;

    [Token(Token = "0x400F70E")]
    [FieldOffset(Offset = "0x1C8")]
    public FaceShieldComponent.EMask FaceShieldMask;

    [Token(Token = "0x400F70F")]
    [FieldOffset(Offset = "0x1CC")]
    public float BlindnessProtection;

    [Token(Token = "0x17002C75")]
    private int EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EDurability
    {
        [Token(Token = "0x6011CB6")]
        [Address(RVA = "0x109BCD0", Offset = "0x109A6D0", VA = "0x18109BCD0", Slot = "17")]
        get
        {
            // Reimplemented token=0x06011CB6 nativeRVA=0x109BCD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Durability;
        }
    }

    [Token(Token = "0x17002C76")]
    private int EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMaxDurability
    {
        [Token(Token = "0x6011CB7")]
        [Address(RVA = "0x109BCE0", Offset = "0x109A6E0", VA = "0x18109BCE0", Slot = "18")]
        get
        {
            // Reimplemented token=0x06011CB7 nativeRVA=0x109BCE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxDurability;
        }
    }

    [Token(Token = "0x17002C77")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMinRepairDegradation
    {
        [Token(Token = "0x6011CB8")]
        [Address(RVA = "0x109BCF0", Offset = "0x109A6F0", VA = "0x18109BCF0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CB8 token=0x6011CB8 RVA=0x109BCF0"); }
    }

    [Token(Token = "0x17002C78")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMaxRepairDegradation
    {
        [Token(Token = "0x6011CB9")]
        [Address(RVA = "0x109BD30", Offset = "0x109A730", VA = "0x18109BD30", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CB9 token=0x6011CB9 RVA=0x109BD30"); }
    }

    [Token(Token = "0x17002C79")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMinRepairKitDegradation
    {
        [Token(Token = "0x6011CBA")]
        [Address(RVA = "0x109BD70", Offset = "0x109A770", VA = "0x18109BD70", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CBA token=0x6011CBA RVA=0x109BD70"); }
    }

    [Token(Token = "0x17002C7A")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMaxRepairKitDegradation
    {
        [Token(Token = "0x6011CBB")]
        [Address(RVA = "0x109BDB0", Offset = "0x109A7B0", VA = "0x18109BDB0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CBB token=0x6011CBB RVA=0x109BDB0"); }
    }

    [Token(Token = "0x17002C7B")]
    private EBodyPartColliderType[] EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EArmorColliders
    {
        [Token(Token = "0x6011CBC")]
        [Address(RVA = "0x109BDF0", Offset = "0x109A7F0", VA = "0x18109BDF0", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CBC token=0x6011CBC RVA=0x109BDF0"); }
    }

    [Token(Token = "0x17002C7C")]
    public EArmorPlateCollider ArmorPlateColliders
    {
        [Token(Token = "0x6011CBD")]
        [Address(RVA = "0x109BE80", Offset = "0x109A880", VA = "0x18109BE80", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CBD token=0x6011CBD RVA=0x109BE80"); }
    }

    [Token(Token = "0x17002C7D")]
    private int EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EArmorClass
    {
        [Token(Token = "0x6011CBE")]
        [Address(RVA = "0x109BED0", Offset = "0x109A8D0", VA = "0x18109BED0", Slot = "25")]
        get
        {
            // Reimplemented token=0x06011CBE nativeRVA=0x109BED0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.armorClass;
        }
    }

    [Token(Token = "0x17002C7E")]
    private float EFT_002EInventoryLogic_002EIEquipmentPenaltyComponentTemplate_002ESpeedPenaltyPercent
    {
        [Token(Token = "0x6011CBF")]
        [Address(RVA = "0x109BEE0", Offset = "0x109A8E0", VA = "0x18109BEE0", Slot = "32")]
        get
        {
            // Reimplemented token=0x06011CBF nativeRVA=0x109BEE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.speedPenaltyPercent;
        }
    }

    [Token(Token = "0x17002C7F")]
    private float EFT_002EInventoryLogic_002EIEquipmentPenaltyComponentTemplate_002EMousePenalty
    {
        [Token(Token = "0x6011CC0")]
        [Address(RVA = "0x109BEF0", Offset = "0x109A8F0", VA = "0x18109BEF0", Slot = "33")]
        get
        {
            // Reimplemented token=0x06011CC0 nativeRVA=0x109BEF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mousePenalty;
        }
    }

    [Token(Token = "0x17002C80")]
    private float EFT_002EInventoryLogic_002EIEquipmentPenaltyComponentTemplate_002EWeaponErgonomicPenalty
    {
        [Token(Token = "0x6011CC1")]
        [Address(RVA = "0x109BF00", Offset = "0x109A900", VA = "0x18109BF00", Slot = "34")]
        get
        {
            // Reimplemented token=0x06011CC1 nativeRVA=0x109BF00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.weaponErgonomicPenalty;
        }
    }

    [Token(Token = "0x17002C81")]
    private MaterialType EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EMaterial
    {
        [Token(Token = "0x6011CC2")]
        [Address(RVA = "0x109BF10", Offset = "0x109A910", VA = "0x18109BF10", Slot = "26")]
        get
        {
            // Reimplemented token=0x06011CC2 nativeRVA=0x109BF10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaterialType;
        }
    }

    [Token(Token = "0x17002C82")]
    private EArmorType EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EArmorType
    {
        [Token(Token = "0x6011CC3")]
        [Address(RVA = "0x109BF20", Offset = "0x109A920", VA = "0x18109BF20", Slot = "31")]
        get
        {
            // Reimplemented token=0x06011CC3 nativeRVA=0x109BF20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ArmorType;
        }
    }

    [Token(Token = "0x17002C83")]
    private float EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EBluntThroughput
    {
        [Token(Token = "0x6011CC4")]
        [Address(RVA = "0x109BF30", Offset = "0x109A930", VA = "0x18109BF30", Slot = "28")]
        get
        {
            // Reimplemented token=0x06011CC4 nativeRVA=0x109BF30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BluntThroughput;
        }
    }

    [Token(Token = "0x17002C84")]
    private EArmorMaterial EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EArmorMaterial
    {
        [Token(Token = "0x6011CC5")]
        [Address(RVA = "0xEE6280", Offset = "0xEE4C80", VA = "0x180EE6280", Slot = "30")]
        get
        {
            // Reimplemented token=0x06011CC5 nativeRVA=0xEE6280.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ArmorMaterial;
        }
    }

    [Token(Token = "0x17002C85")]
    private Vector3 EFT_002EInventoryLogic_002EIArmorComponentTemplate_002ERicochetVals
    {
        [Token(Token = "0x6011CC6")]
        [Address(RVA = "0x109BF40", Offset = "0x109A940", VA = "0x18109BF40", Slot = "29")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CC6 token=0x6011CC6 RVA=0x109BF40"); }
    }

    [Token(Token = "0x17002C86")]
    private EDeafStrength EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EDeaf
    {
        [Token(Token = "0x6011CC7")]
        [Address(RVA = "0x109BF60", Offset = "0x109A960", VA = "0x18109BF60", Slot = "27")]
        get
        {
            // Reimplemented token=0x06011CC7 nativeRVA=0x109BF60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DeafStrength;
        }
    }

    [Token(Token = "0x17002C87")]
    private FaceShieldComponent.EMask EFT_002EInventoryLogic_002EIFaceShieldComponentTemplate_002EMask
    {
        [Token(Token = "0x6011CC8")]
        [Address(RVA = "0x109BF70", Offset = "0x109A970", VA = "0x18109BF70", Slot = "35")]
        get
        {
            // Reimplemented token=0x06011CC8 nativeRVA=0x109BF70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FaceShieldMask;
        }
    }

    [Token(Token = "0x17002C88")]
    private float EFT_002EInventoryLogic_002EIFaceShieldComponentTemplate_002EBlindnessProtection
    {
        [Token(Token = "0x6011CC9")]
        [Address(RVA = "0x109BF80", Offset = "0x109A980", VA = "0x18109BF80", Slot = "36")]
        get
        {
            // Reimplemented token=0x06011CC9 nativeRVA=0x109BF80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BlindnessProtection;
        }
    }

    [Token(Token = "0x6011CCA")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public ArmoredEquipmentTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011CCA token=0x6011CCA RVA=0x1099E60");
    }
}
