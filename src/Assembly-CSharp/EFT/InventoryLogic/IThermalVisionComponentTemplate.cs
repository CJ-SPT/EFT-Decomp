// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DB8")]
public interface IThermalVisionComponentTemplate
{
    [Token(Token = "0x17002BD5")]
    ThermalVisionComponent.SelectablePalette RampPalette
    {
        [Token(Token = "0x6011A35")]
        get;
    }

    [Token(Token = "0x17002BD6")]
    float DepthFade
    {
        [Token(Token = "0x6011A36")]
        get;
    }

    [Token(Token = "0x17002BD7")]
    float MainTexColorCoef
    {
        [Token(Token = "0x6011A37")]
        get;
    }

    [Token(Token = "0x17002BD8")]
    float MinimumTemperatureValue
    {
        [Token(Token = "0x6011A38")]
        get;
    }

    [Token(Token = "0x17002BD9")]
    float RampShift
    {
        [Token(Token = "0x6011A39")]
        get;
    }

    [Token(Token = "0x17002BDA")]
    float HeatMin
    {
        [Token(Token = "0x6011A3A")]
        get;
    }

    [Token(Token = "0x17002BDB")]
    float ColdMax
    {
        [Token(Token = "0x6011A3B")]
        get;
    }

    [Token(Token = "0x17002BDC")]
    bool IsNoisy
    {
        [Token(Token = "0x6011A3C")]
        get;
    }

    [Token(Token = "0x17002BDD")]
    float NoiseInstensity
    {
        [Token(Token = "0x6011A3D")]
        get;
    }

    [Token(Token = "0x17002BDE")]
    bool IsFpsStuck
    {
        [Token(Token = "0x6011A3E")]
        get;
    }

    [Token(Token = "0x17002BDF")]
    bool IsGlitch
    {
        [Token(Token = "0x6011A3F")]
        get;
    }

    [Token(Token = "0x17002BE0")]
    bool IsMotionBlurred
    {
        [Token(Token = "0x6011A40")]
        get;
    }

    [Token(Token = "0x17002BE1")]
    NightVisionComponent.EMask Mask
    {
        [Token(Token = "0x6011A41")]
        get;
    }

    [Token(Token = "0x17002BE2")]
    float MaskSize
    {
        [Token(Token = "0x6011A42")]
        get;
    }

    [Token(Token = "0x17002BE3")]
    bool IsPixelated
    {
        [Token(Token = "0x6011A43")]
        get;
    }

    [Token(Token = "0x17002BE4")]
    int PixelationBlockCount
    {
        [Token(Token = "0x6011A44")]
        get;
    }
}
