// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002EFF")]
public class NightVisionTemplate : SpecialScopeTemplate, INightVisionComponentTemplate
{
    [Token(Token = "0x400F913")]
    [FieldOffset(Offset = "0x1F0")]
    public float Intensity;

    [Token(Token = "0x400F914")]
    [FieldOffset(Offset = "0x1F4")]
    public NightVisionComponent.EMask Mask;

    [Token(Token = "0x400F915")]
    [FieldOffset(Offset = "0x1F8")]
    public float MaskSize;

    [Token(Token = "0x400F916")]
    [FieldOffset(Offset = "0x1FC")]
    public float NoiseIntensity;

    [Token(Token = "0x400F917")]
    [FieldOffset(Offset = "0x200")]
    public float NoiseScale;

    [Token(Token = "0x400F918")]
    [FieldOffset(Offset = "0x204")]
    public Color32 Color;

    [Token(Token = "0x400F919")]
    [FieldOffset(Offset = "0x208")]
    public float DiffuseIntensity;

    [Token(Token = "0x17002DB7")]
    private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EIntensity
    {
        [Token(Token = "0x60120CB")]
        [Address(RVA = "0x10EBD50", Offset = "0x10EA750", VA = "0x1810EBD50", Slot = "23")]
        get
        {
            // Reimplemented token=0x060120CB nativeRVA=0x10EBD50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Intensity;
        }
    }

    [Token(Token = "0x17002DB8")]
    private NightVisionComponent.EMask EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EMask
    {
        [Token(Token = "0x60120CC")]
        [Address(RVA = "0x10EBD60", Offset = "0x10EA760", VA = "0x1810EBD60", Slot = "24")]
        get
        {
            // Reimplemented token=0x060120CC nativeRVA=0x10EBD60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Mask;
        }
    }

    [Token(Token = "0x17002DB9")]
    private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EMaskSize
    {
        [Token(Token = "0x60120CD")]
        [Address(RVA = "0x10EBD70", Offset = "0x10EA770", VA = "0x1810EBD70", Slot = "25")]
        get
        {
            // Reimplemented token=0x060120CD nativeRVA=0x10EBD70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaskSize;
        }
    }

    [Token(Token = "0x17002DBA")]
    private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002ENoiseIntensity
    {
        [Token(Token = "0x60120CE")]
        [Address(RVA = "0x10EBD80", Offset = "0x10EA780", VA = "0x1810EBD80", Slot = "26")]
        get
        {
            // Reimplemented token=0x060120CE nativeRVA=0x10EBD80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NoiseIntensity;
        }
    }

    [Token(Token = "0x17002DBB")]
    private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002ENoiseScale
    {
        [Token(Token = "0x60120CF")]
        [Address(RVA = "0x10EBD90", Offset = "0x10EA790", VA = "0x1810EBD90", Slot = "27")]
        get
        {
            // Reimplemented token=0x060120CF nativeRVA=0x10EBD90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NoiseScale;
        }
    }

    [Token(Token = "0x17002DBC")]
    private Color32 EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EColor
    {
        [Token(Token = "0x60120D0")]
        [Address(RVA = "0x10EBDA0", Offset = "0x10EA7A0", VA = "0x1810EBDA0", Slot = "28")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060120D0 token=0x60120D0 RVA=0x10EBDA0"); }
    }

    [Token(Token = "0x17002DBD")]
    private float EFT_002EInventoryLogic_002EINightVisionComponentTemplate_002EDiffuseIntensity
    {
        [Token(Token = "0x60120D1")]
        [Address(RVA = "0x10EBDB0", Offset = "0x10EA7B0", VA = "0x1810EBDB0", Slot = "29")]
        get
        {
            // Reimplemented token=0x060120D1 nativeRVA=0x10EBDB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DiffuseIntensity;
        }
    }

    [Token(Token = "0x60120D2")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public NightVisionTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060120D2 token=0x60120D2 RVA=0x1099E60");
    }
}
