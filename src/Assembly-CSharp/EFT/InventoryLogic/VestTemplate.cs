// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FB0")]
public class VestTemplate
    : SearchableItemTemplate,
        IRepairableComponentTemplate,
        IGridLayoutComponentTemplate,
        IArmorComponentTemplate,
        IEquipmentPenaltyComponentTemplate
{
    [Token(Token = "0x400FABA")]
    [FieldOffset(Offset = "0x180")]
    public int Durability;

    [Token(Token = "0x400FABB")]
    [FieldOffset(Offset = "0x184")]
    public int MaxDurability;

    [Token(Token = "0x400FABC")]
    [FieldOffset(Offset = "0x188")]
    public string RigLayoutName;

    [Token(Token = "0x400FABD")]
    [FieldOffset(Offset = "0x190")]
    public EBodyPart[] armorZone;

    [Token(Token = "0x400FABE")]
    [FieldOffset(Offset = "0x198")]
    public int armorClass;

    [Token(Token = "0x400FABF")]
    [FieldOffset(Offset = "0x19C")]
    public float speedPenaltyPercent;

    [Token(Token = "0x400FAC0")]
    [FieldOffset(Offset = "0x1A0")]
    public float mousePenalty;

    [Token(Token = "0x400FAC1")]
    [FieldOffset(Offset = "0x1A4")]
    public float weaponErgonomicPenalty;

    [Token(Token = "0x400FAC2")]
    [FieldOffset(Offset = "0x1A8")]
    public MaterialType MaterialType;

    [Token(Token = "0x400FAC3")]
    [FieldOffset(Offset = "0x1AC")]
    public EArmorType ArmorType;

    [Token(Token = "0x400FAC4")]
    [FieldOffset(Offset = "0x1B0")]
    public float BluntThroughput;

    [Token(Token = "0x400FAC5")]
    [FieldOffset(Offset = "0x1B4")]
    public EArmorMaterial ArmorMaterial;

    [Token(Token = "0x400FAC6")]
    [FieldOffset(Offset = "0x1B8")]
    public Vector3 RicochetParams;

    [Token(Token = "0x400FAC7")]
    [FieldOffset(Offset = "0x1C4")]
    public EDeafStrength DeafStrength;

    [Token(Token = "0x400FAC8")]
    [FieldOffset(Offset = "0x1C8")]
    public EBodyPartColliderType[] armorColliders;

    [Token(Token = "0x400FAC9")]
    [FieldOffset(Offset = "0x1D0")]
    public EArmorPlateCollider[] armorPlateColliders;

    [Token(Token = "0x17002ED0")]
    private int EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EDurability
    {
        [Token(Token = "0x601236F")]
        [Address(RVA = "0x109BCE0", Offset = "0x109A6E0", VA = "0x18109BCE0", Slot = "17")]
        get
        {
            // Reimplemented token=0x0601236F nativeRVA=0x109BCE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Durability;
        }
    }

    [Token(Token = "0x17002ED1")]
    private int EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMaxDurability
    {
        [Token(Token = "0x6012370")]
        [Address(RVA = "0x109BED0", Offset = "0x109A8D0", VA = "0x18109BED0", Slot = "18")]
        get
        {
            // Reimplemented token=0x06012370 nativeRVA=0x109BED0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxDurability;
        }
    }

    [Token(Token = "0x17002ED2")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMinRepairDegradation
    {
        [Token(Token = "0x6012371")]
        [Address(RVA = "0x1105120", Offset = "0x1103B20", VA = "0x181105120", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012371 token=0x6012371 RVA=0x1105120"); }
    }

    [Token(Token = "0x17002ED3")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMaxRepairDegradation
    {
        [Token(Token = "0x6012372")]
        [Address(RVA = "0x1105160", Offset = "0x1103B60", VA = "0x181105160", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012372 token=0x6012372 RVA=0x1105160"); }
    }

    [Token(Token = "0x17002ED4")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMinRepairKitDegradation
    {
        [Token(Token = "0x6012373")]
        [Address(RVA = "0x11051A0", Offset = "0x1103BA0", VA = "0x1811051A0", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012373 token=0x6012373 RVA=0x11051A0"); }
    }

    [Token(Token = "0x17002ED5")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMaxRepairKitDegradation
    {
        [Token(Token = "0x6012374")]
        [Address(RVA = "0x11051E0", Offset = "0x1103BE0", VA = "0x1811051E0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012374 token=0x6012374 RVA=0x11051E0"); }
    }

    [Token(Token = "0x17002ED6")]
    private string EFT_002EInventoryLogic_002EIGridLayoutComponentTemplate_002ELayoutName
    {
        [Token(Token = "0x6012375")]
        [Address(RVA = "0x809920", Offset = "0x808320", VA = "0x180809920", Slot = "23")]
        get
        {
            // Reimplemented token=0x06012375 nativeRVA=0x809920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RigLayoutName;
        }
    }

    [Token(Token = "0x17002ED7")]
    private int EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EArmorClass
    {
        [Token(Token = "0x6012376")]
        [Address(RVA = "0x109BF20", Offset = "0x109A920", VA = "0x18109BF20", Slot = "26")]
        get
        {
            // Reimplemented token=0x06012376 nativeRVA=0x109BF20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.armorClass;
        }
    }

    [Token(Token = "0x17002ED8")]
    private float EFT_002EInventoryLogic_002EIEquipmentPenaltyComponentTemplate_002ESpeedPenaltyPercent
    {
        [Token(Token = "0x6012377")]
        [Address(RVA = "0x109BF30", Offset = "0x109A930", VA = "0x18109BF30", Slot = "33")]
        get
        {
            // Reimplemented token=0x06012377 nativeRVA=0x109BF30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.speedPenaltyPercent;
        }
    }

    [Token(Token = "0x17002ED9")]
    private float EFT_002EInventoryLogic_002EIEquipmentPenaltyComponentTemplate_002EMousePenalty
    {
        [Token(Token = "0x6012378")]
        [Address(RVA = "0x1105220", Offset = "0x1103C20", VA = "0x181105220", Slot = "34")]
        get
        {
            // Reimplemented token=0x06012378 nativeRVA=0x1105220.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.mousePenalty;
        }
    }

    [Token(Token = "0x17002EDA")]
    private float EFT_002EInventoryLogic_002EIEquipmentPenaltyComponentTemplate_002EWeaponErgonomicPenalty
    {
        [Token(Token = "0x6012379")]
        [Address(RVA = "0x1098020", Offset = "0x1096A20", VA = "0x181098020", Slot = "35")]
        get
        {
            // Reimplemented token=0x06012379 nativeRVA=0x1098020.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.weaponErgonomicPenalty;
        }
    }

    [Token(Token = "0x17002EDB")]
    private MaterialType EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EMaterial
    {
        [Token(Token = "0x601237A")]
        [Address(RVA = "0x1105230", Offset = "0x1103C30", VA = "0x181105230", Slot = "27")]
        get
        {
            // Reimplemented token=0x0601237A nativeRVA=0x1105230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaterialType;
        }
    }

    [Token(Token = "0x17002EDC")]
    private EArmorType EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EArmorType
    {
        [Token(Token = "0x601237B")]
        [Address(RVA = "0x1105240", Offset = "0x1103C40", VA = "0x181105240", Slot = "32")]
        get
        {
            // Reimplemented token=0x0601237B nativeRVA=0x1105240.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ArmorType;
        }
    }

    [Token(Token = "0x17002EDD")]
    private float EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EBluntThroughput
    {
        [Token(Token = "0x601237C")]
        [Address(RVA = "0x10B93C0", Offset = "0x10B7DC0", VA = "0x1810B93C0", Slot = "29")]
        get
        {
            // Reimplemented token=0x0601237C nativeRVA=0x10B93C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BluntThroughput;
        }
    }

    [Token(Token = "0x17002EDE")]
    private EArmorMaterial EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EArmorMaterial
    {
        [Token(Token = "0x601237D")]
        [Address(RVA = "0x10DD670", Offset = "0x10DC070", VA = "0x1810DD670", Slot = "31")]
        get
        {
            // Reimplemented token=0x0601237D nativeRVA=0x10DD670.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ArmorMaterial;
        }
    }

    [Token(Token = "0x17002EDF")]
    private Vector3 EFT_002EInventoryLogic_002EIArmorComponentTemplate_002ERicochetVals
    {
        [Token(Token = "0x601237E")]
        [Address(RVA = "0x1105250", Offset = "0x1103C50", VA = "0x181105250", Slot = "30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601237E token=0x601237E RVA=0x1105250"); }
    }

    [Token(Token = "0x17002EE0")]
    private EDeafStrength EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EDeaf
    {
        [Token(Token = "0x601237F")]
        [Address(RVA = "0x1105270", Offset = "0x1103C70", VA = "0x181105270", Slot = "28")]
        get
        {
            // Reimplemented token=0x0601237F nativeRVA=0x1105270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DeafStrength;
        }
    }

    [Token(Token = "0x17002EE1")]
    private EBodyPartColliderType[] EFT_002EInventoryLogic_002EIArmorComponentTemplate_002EArmorColliders
    {
        [Token(Token = "0x6012380")]
        [Address(RVA = "0x809C10", Offset = "0x808610", VA = "0x180809C10", Slot = "24")]
        get
        {
            // Reimplemented token=0x06012380 nativeRVA=0x809C10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.armorColliders;
        }
    }

    [Token(Token = "0x17002EE2")]
    public EArmorPlateCollider ArmorPlateColliders
    {
        [Token(Token = "0x6012381")]
        [Address(RVA = "0x1105280", Offset = "0x1103C80", VA = "0x181105280", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012381 token=0x6012381 RVA=0x1105280"); }
    }

    [Token(Token = "0x6012382")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public VestTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012382 token=0x6012382 RVA=0x1099E60");
    }
}
