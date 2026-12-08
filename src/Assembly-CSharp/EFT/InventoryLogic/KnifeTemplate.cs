// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002EC7")]
public class KnifeTemplate
    : ItemTemplate,
        IPoisonComponentTemplate,
        IStimulatorBuffsComponentTemplate,
        IResourceItemTemplate,
        IKnifeComponentTemplate,
        IRepairableComponentTemplate
{
    [Token(Token = "0x400F845")]
    [FieldOffset(Offset = "0x148")]
    public float knifeDurab;

    [Token(Token = "0x400F846")]
    [FieldOffset(Offset = "0x14C")]
    public float MaxResource;

    [Token(Token = "0x400F847")]
    [FieldOffset(Offset = "0x150")]
    public string StimulatorBuffs;

    [Token(Token = "0x400F848")]
    [FieldOffset(Offset = "0x158")]
    public float knifeHitDelay;

    [Token(Token = "0x400F849")]
    [FieldOffset(Offset = "0x15C")]
    public float knifeHitSlashRate;

    [Token(Token = "0x400F84A")]
    [FieldOffset(Offset = "0x160")]
    public float knifeHitStabRate;

    [Token(Token = "0x400F84B")]
    [FieldOffset(Offset = "0x164")]
    public float knifeHitRadius;

    [Token(Token = "0x400F84C")]
    [FieldOffset(Offset = "0x168")]
    public int knifeHitSlashDam;

    [Token(Token = "0x400F84D")]
    [FieldOffset(Offset = "0x16C")]
    public int knifeHitStabDam;

    [Token(Token = "0x400F84E")]
    [FieldOffset(Offset = "0x170")]
    public float PrimaryDistance;

    [Token(Token = "0x400F84F")]
    [FieldOffset(Offset = "0x174")]
    public float SecondryDistance;

    [Token(Token = "0x400F850")]
    [FieldOffset(Offset = "0x178")]
    public int StabPenetration;

    [Token(Token = "0x400F851")]
    [FieldOffset(Offset = "0x17C")]
    public int SlashPenetration;

    [Token(Token = "0x400F852")]
    [FieldOffset(Offset = "0x180")]
    public float PrimaryConsumption;

    [Token(Token = "0x400F853")]
    [FieldOffset(Offset = "0x184")]
    public float SecondryConsumption;

    [Token(Token = "0x400F854")]
    [FieldOffset(Offset = "0x188")]
    public float DeflectionConsumption;

    [Token(Token = "0x400F855")]
    [FieldOffset(Offset = "0x18C")]
    public Vector2 AppliedTrunkRotation;

    [Token(Token = "0x400F856")]
    [FieldOffset(Offset = "0x194")]
    public Vector2 AppliedHeadRotation;

    [Token(Token = "0x400F857")]
    [FieldOffset(Offset = "0x19C")]
    public bool DisplayOnModel;

    [Token(Token = "0x400F858")]
    [FieldOffset(Offset = "0x1A0")]
    public int AdditionalAnimationLayer;

    [Token(Token = "0x400F859")]
    [FieldOffset(Offset = "0x1A4")]
    public float StaminaBurnRate;

    [Token(Token = "0x400F85A")]
    [FieldOffset(Offset = "0x1A8")]
    public Vector3 ColliderScaleMultiplier;

    [Token(Token = "0x400F85B")]
    [FieldOffset(Offset = "0x1B4")]
    public int Durability;

    [Token(Token = "0x400F85C")]
    [FieldOffset(Offset = "0x1B8")]
    public int MaxDurability;

    [Token(Token = "0x400F85D")]
    [FieldOffset(Offset = "0x1BC")]
    public float MinRepairDegradation;

    [Token(Token = "0x400F85E")]
    [FieldOffset(Offset = "0x1C0")]
    public float MaxRepairDegradation;

    [Token(Token = "0x400F85F")]
    [FieldOffset(Offset = "0x1C4")]
    public float MinRepairKitDegradation;

    [Token(Token = "0x400F860")]
    [FieldOffset(Offset = "0x1C8")]
    public float MaxRepairKitDegradation;

    [Token(Token = "0x17002D2E")]
    private float EFT_002EInventoryLogic_002EIResourceItemTemplate_002EMaxResource
    {
        [Token(Token = "0x6011F64")]
        [Address(RVA = "0x10DD560", Offset = "0x10DBF60", VA = "0x1810DD560", Slot = "13")]
        get
        {
            // Reimplemented token=0x06011F64 nativeRVA=0x10DD560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxResource;
        }
    }

    [Token(Token = "0x17002D2F")]
    private string EFT_002EInventoryLogic_002EIStimulatorBuffsComponentTemplate_002EStimulatorBuffs
    {
        [Token(Token = "0x6011F65")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620", Slot = "12")]
        get
        {
            // Reimplemented token=0x06011F65 nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StimulatorBuffs;
        }
    }

    [Token(Token = "0x17002D30")]
    private float EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EKnifeHitDelay
    {
        [Token(Token = "0x6011F66")]
        [Address(RVA = "0x10DD570", Offset = "0x10DBF70", VA = "0x1810DD570", Slot = "14")]
        get
        {
            // Reimplemented token=0x06011F66 nativeRVA=0x10DD570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.knifeHitDelay;
        }
    }

    [Token(Token = "0x17002D31")]
    private float EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EKnifeHitSlashRate
    {
        [Token(Token = "0x6011F67")]
        [Address(RVA = "0x10DD580", Offset = "0x10DBF80", VA = "0x1810DD580", Slot = "15")]
        get
        {
            // Reimplemented token=0x06011F67 nativeRVA=0x10DD580.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.knifeHitSlashRate;
        }
    }

    [Token(Token = "0x17002D32")]
    private float EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EKnifeHitStabRate
    {
        [Token(Token = "0x6011F68")]
        [Address(RVA = "0x10DD590", Offset = "0x10DBF90", VA = "0x1810DD590", Slot = "16")]
        get
        {
            // Reimplemented token=0x06011F68 nativeRVA=0x10DD590.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.knifeHitStabRate;
        }
    }

    [Token(Token = "0x17002D33")]
    private float EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EKnifeHitRadius
    {
        [Token(Token = "0x6011F69")]
        [Address(RVA = "0x10DD5A0", Offset = "0x10DBFA0", VA = "0x1810DD5A0", Slot = "17")]
        get
        {
            // Reimplemented token=0x06011F69 nativeRVA=0x10DD5A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.knifeHitRadius;
        }
    }

    [Token(Token = "0x17002D34")]
    private int EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EKnifeHitSlashDam
    {
        [Token(Token = "0x6011F6A")]
        [Address(RVA = "0xBC3270", Offset = "0xBC1C70", VA = "0x180BC3270", Slot = "18")]
        get
        {
            // Reimplemented token=0x06011F6A nativeRVA=0xBC3270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.knifeHitSlashDam;
        }
    }

    [Token(Token = "0x17002D35")]
    private int EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EKnifeHitStabDam
    {
        [Token(Token = "0x6011F6B")]
        [Address(RVA = "0x10DD5B0", Offset = "0x10DBFB0", VA = "0x1810DD5B0", Slot = "19")]
        get
        {
            // Reimplemented token=0x06011F6B nativeRVA=0x10DD5B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.knifeHitStabDam;
        }
    }

    [Token(Token = "0x17002D36")]
    private float EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EPrimaryDistance
    {
        [Token(Token = "0x6011F6C")]
        [Address(RVA = "0x879120", Offset = "0x877B20", VA = "0x180879120", Slot = "20")]
        get
        {
            // Reimplemented token=0x06011F6C nativeRVA=0x879120.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PrimaryDistance;
        }
    }

    [Token(Token = "0x17002D37")]
    private float EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002ESecondaryDistance
    {
        [Token(Token = "0x6011F6D")]
        [Address(RVA = "0x10DD5C0", Offset = "0x10DBFC0", VA = "0x1810DD5C0", Slot = "21")]
        get
        {
            // Reimplemented token=0x06011F6D nativeRVA=0x10DD5C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SecondryDistance;
        }
    }

    [Token(Token = "0x17002D38")]
    private int EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EStabPenetration
    {
        [Token(Token = "0x6011F6E")]
        [Address(RVA = "0x10DD5D0", Offset = "0x10DBFD0", VA = "0x1810DD5D0", Slot = "22")]
        get
        {
            // Reimplemented token=0x06011F6E nativeRVA=0x10DD5D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StabPenetration;
        }
    }

    [Token(Token = "0x17002D39")]
    private int EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002ESlashPenetration
    {
        [Token(Token = "0x6011F6F")]
        [Address(RVA = "0x109BCD0", Offset = "0x109A6D0", VA = "0x18109BCD0", Slot = "23")]
        get
        {
            // Reimplemented token=0x06011F6F nativeRVA=0x109BCD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SlashPenetration;
        }
    }

    [Token(Token = "0x17002D3A")]
    private float EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EPrimaryConsumption
    {
        [Token(Token = "0x6011F70")]
        [Address(RVA = "0x10DD5E0", Offset = "0x10DBFE0", VA = "0x1810DD5E0", Slot = "24")]
        get
        {
            // Reimplemented token=0x06011F70 nativeRVA=0x10DD5E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PrimaryConsumption;
        }
    }

    [Token(Token = "0x17002D3B")]
    private float EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002ESecondaryConsumption
    {
        [Token(Token = "0x6011F71")]
        [Address(RVA = "0x10DD5F0", Offset = "0x10DBFF0", VA = "0x1810DD5F0", Slot = "25")]
        get
        {
            // Reimplemented token=0x06011F71 nativeRVA=0x10DD5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SecondryConsumption;
        }
    }

    [Token(Token = "0x17002D3C")]
    private float EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EDeflectionConsumption
    {
        [Token(Token = "0x6011F72")]
        [Address(RVA = "0x109BEE0", Offset = "0x109A8E0", VA = "0x18109BEE0", Slot = "26")]
        get
        {
            // Reimplemented token=0x06011F72 nativeRVA=0x109BEE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DeflectionConsumption;
        }
    }

    [Token(Token = "0x17002D3D")]
    private Vector2 EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EAppliedTrunkRotation
    {
        [Token(Token = "0x6011F73")]
        [Address(RVA = "0x10DD600", Offset = "0x10DC000", VA = "0x1810DD600", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F73 token=0x6011F73 RVA=0x10DD600"); }
    }

    [Token(Token = "0x17002D3E")]
    private Vector2 EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EAppliedHeadRotation
    {
        [Token(Token = "0x6011F74")]
        [Address(RVA = "0x10DD620", Offset = "0x10DC020", VA = "0x1810DD620", Slot = "28")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F74 token=0x6011F74 RVA=0x10DD620"); }
    }

    [Token(Token = "0x17002D3F")]
    private int EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EAdditionalAnimationLayer
    {
        [Token(Token = "0x6011F75")]
        [Address(RVA = "0xEE6280", Offset = "0xEE4C80", VA = "0x180EE6280", Slot = "30")]
        get
        {
            // Reimplemented token=0x06011F75 nativeRVA=0xEE6280.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AdditionalAnimationLayer;
        }
    }

    [Token(Token = "0x17002D40")]
    private bool EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EDisplayOnModel
    {
        [Token(Token = "0x6011F76")]
        [Address(RVA = "0x10DD640", Offset = "0x10DC040", VA = "0x1810DD640", Slot = "29")]
        get
        {
            // Reimplemented token=0x06011F76 nativeRVA=0x10DD640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DisplayOnModel;
        }
    }

    [Token(Token = "0x17002D41")]
    private float EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EStaminaBurnRate
    {
        [Token(Token = "0x6011F77")]
        [Address(RVA = "0x1098020", Offset = "0x1096A20", VA = "0x181098020", Slot = "31")]
        get
        {
            // Reimplemented token=0x06011F77 nativeRVA=0x1098020.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StaminaBurnRate;
        }
    }

    [Token(Token = "0x17002D42")]
    private Vector3 EFT_002EInventoryLogic_002EIKnifeComponentTemplate_002EColliderScaleMultiplier
    {
        [Token(Token = "0x6011F78")]
        [Address(RVA = "0x10DD650", Offset = "0x10DC050", VA = "0x1810DD650", Slot = "32")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F78 token=0x6011F78 RVA=0x10DD650"); }
    }

    [Token(Token = "0x17002D43")]
    private int EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EDurability
    {
        [Token(Token = "0x6011F79")]
        [Address(RVA = "0x10DD670", Offset = "0x10DC070", VA = "0x1810DD670", Slot = "33")]
        get
        {
            // Reimplemented token=0x06011F79 nativeRVA=0x10DD670.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Durability;
        }
    }

    [Token(Token = "0x17002D44")]
    private int EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMaxDurability
    {
        [Token(Token = "0x6011F7A")]
        [Address(RVA = "0x10DD680", Offset = "0x10DC080", VA = "0x1810DD680", Slot = "34")]
        get
        {
            // Reimplemented token=0x06011F7A nativeRVA=0x10DD680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxDurability;
        }
    }

    [Token(Token = "0x17002D45")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMinRepairDegradation
    {
        [Token(Token = "0x6011F7B")]
        [Address(RVA = "0x10B93D0", Offset = "0x10B7DD0", VA = "0x1810B93D0", Slot = "35")]
        get
        {
            // Reimplemented token=0x06011F7B nativeRVA=0x10B93D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinRepairDegradation;
        }
    }

    [Token(Token = "0x17002D46")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMaxRepairDegradation
    {
        [Token(Token = "0x6011F7C")]
        [Address(RVA = "0x10DD690", Offset = "0x10DC090", VA = "0x1810DD690", Slot = "36")]
        get
        {
            // Reimplemented token=0x06011F7C nativeRVA=0x10DD690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxRepairDegradation;
        }
    }

    [Token(Token = "0x17002D47")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMinRepairKitDegradation
    {
        [Token(Token = "0x6011F7D")]
        [Address(RVA = "0x10DD6A0", Offset = "0x10DC0A0", VA = "0x1810DD6A0", Slot = "37")]
        get
        {
            // Reimplemented token=0x06011F7D nativeRVA=0x10DD6A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinRepairKitDegradation;
        }
    }

    [Token(Token = "0x17002D48")]
    private float EFT_002EInventoryLogic_002EIRepairableComponentTemplate_002EMaxRepairKitDegradation
    {
        [Token(Token = "0x6011F7E")]
        [Address(RVA = "0x10DD6B0", Offset = "0x10DC0B0", VA = "0x1810DD6B0", Slot = "38")]
        get
        {
            // Reimplemented token=0x06011F7E nativeRVA=0x10DD6B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxRepairKitDegradation;
        }
    }

    [Token(Token = "0x6011F7F")]
    [Address(RVA = "0x10DD6C0", Offset = "0x10DC0C0", VA = "0x1810DD6C0")]
    public KnifeTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011F7F token=0x6011F7F RVA=0x10DD6C0");
    }
}
