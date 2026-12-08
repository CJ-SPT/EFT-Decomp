// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000DE8")]
public class ScopeThermalVisionData : MonoBehaviour, IThermalVisionComponentTemplate
{
    [Token(Token = "0x40054CC")]
    [FieldOffset(Offset = "0x20")]
    public bool ThermalVision;

    [Token(Token = "0x40054CD")]
    [FieldOffset(Offset = "0x21")]
    public bool ThermalVisionIsGlitch;

    [Token(Token = "0x40054CE")]
    [FieldOffset(Offset = "0x22")]
    public bool ThermalVisionIsPixelated;

    [Token(Token = "0x40054CF")]
    [FieldOffset(Offset = "0x23")]
    public bool ThermalVisionIsNoisy;

    [Token(Token = "0x40054D0")]
    [FieldOffset(Offset = "0x24")]
    public bool ThermalVisionIsMotionBlurred;

    [Token(Token = "0x40054D1")]
    [FieldOffset(Offset = "0x25")]
    public bool ThermalVisionIsFpsStuck;

    [Token(Token = "0x40054D2")]
    [FieldOffset(Offset = "0x28")]
    public ThermalVisionUtilities ThermalVisionUtilities;

    [Token(Token = "0x40054D3")]
    [FieldOffset(Offset = "0x30")]
    public StuckFPSUtilities StuckFPSUtilities;

    [Token(Token = "0x40054D4")]
    [FieldOffset(Offset = "0x38")]
    public MotionBlurUtilities MotionBlurUtilities;

    [Token(Token = "0x40054D5")]
    [FieldOffset(Offset = "0x40")]
    public GlitchUtilities GlitchUtilities;

    [Token(Token = "0x40054D6")]
    [FieldOffset(Offset = "0x48")]
    public PixelationUtilities PixelationUtilities;

    [Token(Token = "0x40054D7")]
    [FieldOffset(Offset = "0x50")]
    public float ChromaticAberrationThermalShift;

    [Token(Token = "0x40054D8")]
    [FieldOffset(Offset = "0x54")]
    public float UnsharpBias;

    [Token(Token = "0x40054D9")]
    [FieldOffset(Offset = "0x58")]
    public float UnsharpRadiusBlur;

    [Token(Token = "0x40054DA")]
    [FieldOffset(Offset = "0x5C")]
    public float HeatMin;

    [Token(Token = "0x40054DB")]
    [FieldOffset(Offset = "0x60")]
    public float ColdMax;

    [Token(Token = "0x40054DC")]
    [FieldOffset(Offset = "0x64")]
    public NightVisionComponent.EMask Mask;

    [Token(Token = "0x17000E35")]
    private ThermalVisionComponent.SelectablePalette EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002ERampPalette
    {
        [Token(Token = "0x6005EAE")]
        [Address(RVA = "0x8BC6E0", Offset = "0x8BB0E0", VA = "0x1808BC6E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EAE token=0x6005EAE RVA=0x8BC6E0"); }
    }

    [Token(Token = "0x17000E36")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EDepthFade
    {
        [Token(Token = "0x6005EAF")]
        [Address(RVA = "0x1FFABA0", Offset = "0x1FF95A0", VA = "0x181FFABA0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EAF token=0x6005EAF RVA=0x1FFABA0"); }
    }

    [Token(Token = "0x17000E37")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EMainTexColorCoef
    {
        [Token(Token = "0x6005EB0")]
        [Address(RVA = "0x1FFABC0", Offset = "0x1FF95C0", VA = "0x181FFABC0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EB0 token=0x6005EB0 RVA=0x1FFABC0"); }
    }

    [Token(Token = "0x17000E38")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EMinimumTemperatureValue
    {
        [Token(Token = "0x6005EB1")]
        [Address(RVA = "0x1FFABF0", Offset = "0x1FF95F0", VA = "0x181FFABF0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EB1 token=0x6005EB1 RVA=0x1FFABF0"); }
    }

    [Token(Token = "0x17000E39")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002ERampShift
    {
        [Token(Token = "0x6005EB2")]
        [Address(RVA = "0x1FFAC20", Offset = "0x1FF9620", VA = "0x181FFAC20", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EB2 token=0x6005EB2 RVA=0x1FFAC20"); }
    }

    [Token(Token = "0x17000E3A")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EHeatMin
    {
        [Token(Token = "0x6005EB3")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20", Slot = "9")]
        get
        {
            // Reimplemented token=0x06005EB3 nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HeatMin;
        }
    }

    [Token(Token = "0x17000E3B")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EColdMax
    {
        [Token(Token = "0x6005EB4")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0", Slot = "10")]
        get
        {
            // Reimplemented token=0x06005EB4 nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ColdMax;
        }
    }

    [Token(Token = "0x17000E3C")]
    private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsNoisy
    {
        [Token(Token = "0x6005EB5")]
        [Address(RVA = "0x6C37B0", Offset = "0x6C21B0", VA = "0x1806C37B0", Slot = "11")]
        get
        {
            // Reimplemented token=0x06005EB5 nativeRVA=0x6C37B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ThermalVisionIsNoisy;
        }
    }

    [Token(Token = "0x17000E3D")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002ENoiseInstensity
    {
        [Token(Token = "0x6005EB6")]
        [Address(RVA = "0x1FFAC50", Offset = "0x1FF9650", VA = "0x181FFAC50", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EB6 token=0x6005EB6 RVA=0x1FFAC50"); }
    }

    [Token(Token = "0x17000E3E")]
    private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsFpsStuck
    {
        [Token(Token = "0x6005EB7")]
        [Address(RVA = "0x1FFAC80", Offset = "0x1FF9680", VA = "0x181FFAC80", Slot = "13")]
        get
        {
            // Reimplemented token=0x06005EB7 nativeRVA=0x1FFAC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ThermalVisionIsFpsStuck;
        }
    }

    [Token(Token = "0x17000E3F")]
    private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsGlitch
    {
        [Token(Token = "0x6005EB8")]
        [Address(RVA = "0x6C3770", Offset = "0x6C2170", VA = "0x1806C3770", Slot = "14")]
        get
        {
            // Reimplemented token=0x06005EB8 nativeRVA=0x6C3770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ThermalVisionIsGlitch;
        }
    }

    [Token(Token = "0x17000E40")]
    private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsMotionBlurred
    {
        [Token(Token = "0x6005EB9")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560", Slot = "15")]
        get
        {
            // Reimplemented token=0x06005EB9 nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ThermalVisionIsMotionBlurred;
        }
    }

    [Token(Token = "0x17000E41")]
    private NightVisionComponent.EMask EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EMask
    {
        [Token(Token = "0x6005EBA")]
        [Address(RVA = "0x120DAE0", Offset = "0x120C4E0", VA = "0x18120DAE0", Slot = "16")]
        get
        {
            // Reimplemented token=0x06005EBA nativeRVA=0x120DAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Mask;
        }
    }

    [Token(Token = "0x17000E42")]
    private float EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EMaskSize
    {
        [Token(Token = "0x6005EBB")]
        [Address(RVA = "0x1FFAC90", Offset = "0x1FF9690", VA = "0x181FFAC90", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EBB token=0x6005EBB RVA=0x1FFAC90"); }
    }

    [Token(Token = "0x17000E43")]
    private bool EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EIsPixelated
    {
        [Token(Token = "0x6005EBC")]
        [Address(RVA = "0x6C3790", Offset = "0x6C2190", VA = "0x1806C3790", Slot = "18")]
        get
        {
            // Reimplemented token=0x06005EBC nativeRVA=0x6C3790.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ThermalVisionIsPixelated;
        }
    }

    [Token(Token = "0x17000E44")]
    private int EFT_002EInventoryLogic_002EIThermalVisionComponentTemplate_002EPixelationBlockCount
    {
        [Token(Token = "0x6005EBD")]
        [Address(RVA = "0x1FFACC0", Offset = "0x1FF96C0", VA = "0x181FFACC0", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EBD token=0x6005EBD RVA=0x1FFACC0"); }
    }

    [Token(Token = "0x6005EBE")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ScopeThermalVisionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005EBE token=0x6005EBE RVA=0x6C3700");
    }
}
