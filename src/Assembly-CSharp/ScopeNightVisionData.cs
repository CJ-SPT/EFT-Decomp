// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000DE6")]
public class ScopeNightVisionData : MonoBehaviour, INightVisionComponentTemplate
{
    [Token(Token = "0x40054BF")]
    [FieldOffset(Offset = "0x20")]
    public bool NightVision;

    [Token(Token = "0x40054C0")]
    [FieldOffset(Offset = "0x24")]
    public float Intensity;

    [Token(Token = "0x40054C1")]
    [FieldOffset(Offset = "0x28")]
    public NightVisionComponent.EMask Mask;

    [Token(Token = "0x40054C2")]
    [FieldOffset(Offset = "0x2C")]
    public float MaskSize;

    [Token(Token = "0x40054C3")]
    [FieldOffset(Offset = "0x30")]
    public float NoiseIntensity;

    [Token(Token = "0x40054C4")]
    [FieldOffset(Offset = "0x34")]
    public float NoiseScale;

    [Token(Token = "0x40054C5")]
    [FieldOffset(Offset = "0x38")]
    public Color Color;

    [Token(Token = "0x40054C6")]
    [FieldOffset(Offset = "0x48")]
    public float DiffuseIntensity;

    [Token(Token = "0x17000E2E")]
    private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EIntensity
    {
        [Token(Token = "0x6005EA5")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "4")]
        get
        {
            // Reimplemented token=0x06005EA5 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Intensity;
        }
    }

    [Token(Token = "0x17000E2F")]
    private NightVisionComponent.EMask EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EMask
    {
        [Token(Token = "0x6005EA6")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "5")]
        get
        {
            // Reimplemented token=0x06005EA6 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Mask;
        }
    }

    [Token(Token = "0x17000E30")]
    private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EMaskSize
    {
        [Token(Token = "0x6005EA7")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "6")]
        get
        {
            // Reimplemented token=0x06005EA7 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaskSize;
        }
    }

    [Token(Token = "0x17000E31")]
    private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002ENoiseIntensity
    {
        [Token(Token = "0x6005EA8")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "7")]
        get
        {
            // Reimplemented token=0x06005EA8 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NoiseIntensity;
        }
    }

    [Token(Token = "0x17000E32")]
    private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002ENoiseScale
    {
        [Token(Token = "0x6005EA9")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970", Slot = "8")]
        get
        {
            // Reimplemented token=0x06005EA9 nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NoiseScale;
        }
    }

    [Token(Token = "0x17000E33")]
    private Color32 EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EColor
    {
        [Token(Token = "0x6005EAA")]
        [Address(RVA = "0x1FDE1D0", Offset = "0x1FDCBD0", VA = "0x181FDE1D0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EAA token=0x6005EAA RVA=0x1FDE1D0"); }
    }

    [Token(Token = "0x17000E34")]
    private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EDiffuseIntensity
    {
        [Token(Token = "0x6005EAB")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0", Slot = "10")]
        get
        {
            // Reimplemented token=0x06005EAB nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DiffuseIntensity;
        }
    }

    [Token(Token = "0x6005EAC")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ScopeNightVisionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EAC token=0x6005EAC RVA=0x6C3700");
    }
}
