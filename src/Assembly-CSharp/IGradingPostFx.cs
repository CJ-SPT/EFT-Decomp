// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000A43")]
public interface IGradingPostFx
{
    [Token(Token = "0x17000B5D")]
    bool Enabled
    {
        [Token(Token = "0x60048DF")]
        get;
        [Token(Token = "0x60048E0")]
        set;
    }

    [Token(Token = "0x60048E1")]
    void UpdateTechnicolorBrightness(float value);

    [Token(Token = "0x60048E2")]
    void UpdateTechnicolorSaturation(float f);

    [Token(Token = "0x60048E3")]
    void UpdateClarityStrength(float value);

    [Token(Token = "0x60048E4")]
    void UpdateColourfullness(float i);

    [Token(Token = "0x60048E5")]
    void UpdateLumaSharpenStrength(float value);

    [Token(Token = "0x60048E6")]
    void UpdateAdaptiveSharpenStrength(float value);

    [Token(Token = "0x60048E7")]
    void SetColorBlindMode(GradingPostFX.ColorBlindMode value);

    [Token(Token = "0x60048E8")]
    void UpdateColorBlindAmount(float value);

    [Token(Token = "0x60048E9")]
    void SetFilter(CC_Vintage.Filter value);

    [Token(Token = "0x60048EA")]
    void UpdateFilterAmount(float value);
}
