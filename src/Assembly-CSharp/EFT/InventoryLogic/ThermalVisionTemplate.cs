// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F66")]
public class ThermalVisionTemplate : SpecialScopeTemplate, IThermalVisionComponentTemplate
{
    [Token(Token = "0x400F986")]
    [FieldOffset(Offset = "0x1F0")]
    public ThermalVisionComponent.SelectablePalette RampPalette;

    [Token(Token = "0x400F987")]
    [FieldOffset(Offset = "0x1F4")]
    public float DepthFade;

    [Token(Token = "0x400F988")]
    [FieldOffset(Offset = "0x1F8")]
    public float MainTexColorCoef;

    [Token(Token = "0x400F989")]
    [FieldOffset(Offset = "0x1FC")]
    public float MinimumTemperatureValue;

    [Token(Token = "0x400F98A")]
    [FieldOffset(Offset = "0x200")]
    public float RampShift;

    [Token(Token = "0x400F98B")]
    [FieldOffset(Offset = "0x204")]
    public float HeatMin;

    [Token(Token = "0x400F98C")]
    [FieldOffset(Offset = "0x208")]
    public float ColdMax;

    [Token(Token = "0x400F98D")]
    [FieldOffset(Offset = "0x20C")]
    public bool IsNoisy;

    [Token(Token = "0x400F98E")]
    [FieldOffset(Offset = "0x210")]
    public float NoiseIntensity;

    [Token(Token = "0x400F98F")]
    [FieldOffset(Offset = "0x214")]
    public bool IsFpsStuck;

    [Token(Token = "0x400F990")]
    [FieldOffset(Offset = "0x215")]
    public bool IsGlitch;

    [Token(Token = "0x400F991")]
    [FieldOffset(Offset = "0x216")]
    public bool IsMotionBlurred;

    [Token(Token = "0x400F992")]
    [FieldOffset(Offset = "0x218")]
    public NightVisionComponent.EMask Mask;

    [Token(Token = "0x400F993")]
    [FieldOffset(Offset = "0x21C")]
    public float MaskSize;

    [Token(Token = "0x400F994")]
    [FieldOffset(Offset = "0x220")]
    public bool IsPixelated;

    [Token(Token = "0x400F995")]
    [FieldOffset(Offset = "0x224")]
    public int PixelationBlockCount;

    [Token(Token = "0x17002E1F")]
    private ThermalVisionComponent.SelectablePalette EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002ERampPalette
    {
        [Token(Token = "0x60121E5")]
        [Address(RVA = "0x10F2800", Offset = "0x10F1200", VA = "0x1810F2800", Slot = "23")]
        get
        {
            // Reimplemented token=0x060121E5 nativeRVA=0x10F2800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RampPalette;
        }
    }

    [Token(Token = "0x17002E20")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EDepthFade
    {
        [Token(Token = "0x60121E6")]
        [Address(RVA = "0x10F2810", Offset = "0x10F1210", VA = "0x1810F2810", Slot = "24")]
        get
        {
            // Reimplemented token=0x060121E6 nativeRVA=0x10F2810.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DepthFade;
        }
    }

    [Token(Token = "0x17002E21")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EMainTexColorCoef
    {
        [Token(Token = "0x60121E7")]
        [Address(RVA = "0x10EBD70", Offset = "0x10EA770", VA = "0x1810EBD70", Slot = "25")]
        get
        {
            // Reimplemented token=0x060121E7 nativeRVA=0x10EBD70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MainTexColorCoef;
        }
    }

    [Token(Token = "0x17002E22")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EMinimumTemperatureValue
    {
        [Token(Token = "0x60121E8")]
        [Address(RVA = "0x10EBD80", Offset = "0x10EA780", VA = "0x1810EBD80", Slot = "26")]
        get
        {
            // Reimplemented token=0x060121E8 nativeRVA=0x10EBD80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinimumTemperatureValue;
        }
    }

    [Token(Token = "0x17002E23")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002ERampShift
    {
        [Token(Token = "0x60121E9")]
        [Address(RVA = "0x10EBD90", Offset = "0x10EA790", VA = "0x1810EBD90", Slot = "27")]
        get
        {
            // Reimplemented token=0x060121E9 nativeRVA=0x10EBD90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RampShift;
        }
    }

    [Token(Token = "0x17002E24")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EHeatMin
    {
        [Token(Token = "0x60121EA")]
        [Address(RVA = "0x10961C0", Offset = "0x1094BC0", VA = "0x1810961C0", Slot = "28")]
        get
        {
            // Reimplemented token=0x060121EA nativeRVA=0x10961C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HeatMin;
        }
    }

    [Token(Token = "0x17002E25")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EColdMax
    {
        [Token(Token = "0x60121EB")]
        [Address(RVA = "0x10EBDB0", Offset = "0x10EA7B0", VA = "0x1810EBDB0", Slot = "29")]
        get
        {
            // Reimplemented token=0x060121EB nativeRVA=0x10EBDB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ColdMax;
        }
    }

    [Token(Token = "0x17002E26")]
    private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsNoisy
    {
        [Token(Token = "0x60121EC")]
        [Address(RVA = "0x10F2820", Offset = "0x10F1220", VA = "0x1810F2820", Slot = "30")]
        get
        {
            // Reimplemented token=0x060121EC nativeRVA=0x10F2820.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsNoisy;
        }
    }

    [Token(Token = "0x17002E27")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002ENoiseInstensity
    {
        [Token(Token = "0x60121ED")]
        [Address(RVA = "0x10F2830", Offset = "0x10F1230", VA = "0x1810F2830", Slot = "31")]
        get
        {
            // Reimplemented token=0x060121ED nativeRVA=0x10F2830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NoiseIntensity;
        }
    }

    [Token(Token = "0x17002E28")]
    private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsFpsStuck
    {
        [Token(Token = "0x60121EE")]
        [Address(RVA = "0x10F2840", Offset = "0x10F1240", VA = "0x1810F2840", Slot = "32")]
        get
        {
            // Reimplemented token=0x060121EE nativeRVA=0x10F2840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsFpsStuck;
        }
    }

    [Token(Token = "0x17002E29")]
    private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsGlitch
    {
        [Token(Token = "0x60121EF")]
        [Address(RVA = "0x10F2850", Offset = "0x10F1250", VA = "0x1810F2850", Slot = "33")]
        get
        {
            // Reimplemented token=0x060121EF nativeRVA=0x10F2850.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsGlitch;
        }
    }

    [Token(Token = "0x17002E2A")]
    private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsMotionBlurred
    {
        [Token(Token = "0x60121F0")]
        [Address(RVA = "0x10F2860", Offset = "0x10F1260", VA = "0x1810F2860", Slot = "34")]
        get
        {
            // Reimplemented token=0x060121F0 nativeRVA=0x10F2860.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsMotionBlurred;
        }
    }

    [Token(Token = "0x17002E2B")]
    private NightVisionComponent.EMask EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EMask
    {
        [Token(Token = "0x60121F1")]
        [Address(RVA = "0x10F2870", Offset = "0x10F1270", VA = "0x1810F2870", Slot = "35")]
        get
        {
            // Reimplemented token=0x060121F1 nativeRVA=0x10F2870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Mask;
        }
    }

    [Token(Token = "0x17002E2C")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EMaskSize
    {
        [Token(Token = "0x60121F2")]
        [Address(RVA = "0x10F2880", Offset = "0x10F1280", VA = "0x1810F2880", Slot = "36")]
        get
        {
            // Reimplemented token=0x060121F2 nativeRVA=0x10F2880.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaskSize;
        }
    }

    [Token(Token = "0x17002E2D")]
    private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsPixelated
    {
        [Token(Token = "0x60121F3")]
        [Address(RVA = "0x10F2890", Offset = "0x10F1290", VA = "0x1810F2890", Slot = "37")]
        get
        {
            // Reimplemented token=0x060121F3 nativeRVA=0x10F2890.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsPixelated;
        }
    }

    [Token(Token = "0x17002E2E")]
    private int EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EPixelationBlockCount
    {
        [Token(Token = "0x60121F4")]
        [Address(RVA = "0x10F28A0", Offset = "0x10F12A0", VA = "0x1810F28A0", Slot = "38")]
        get
        {
            // Reimplemented token=0x060121F4 nativeRVA=0x10F28A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PixelationBlockCount;
        }
    }

    [Token(Token = "0x60121F5")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public ThermalVisionTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121F5 token=0x60121F5 RVA=0x1099E60");
    }
}
