// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections;
using BSG.CameraEffects;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.DesaturateStructure;
using RenderStackStructure.ImageEffects.DigitalGlitchStructure;
using RenderStackStructure.ImageEffects.DoubleVisionStructure;
using RenderStackStructure.ImageEffects.EyeBurnStructure;
using RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure;

[Token(Token = "0x2000A3E")]
public interface IEffectsController
{
    [Token(Token = "0x17000B41")]
    IWaterController WaterController
    {
        [Token(Token = "0x60048B5")]
        get;
    }

    [Token(Token = "0x17000B42")]
    INightVision NightVision
    {
        [Token(Token = "0x60048B6")]
        get;
    }

    [Token(Token = "0x17000B43")]
    IThermalVision ThermalVision
    {
        [Token(Token = "0x60048B7")]
        get;
    }

    [Token(Token = "0x17000B44")]
    IVisorEffect VisorEffect
    {
        [Token(Token = "0x60048B8")]
        get;
    }

    [Token(Token = "0x17000B45")]
    IHysteresisFilter VisorSwitcher
    {
        [Token(Token = "0x60048B9")]
        get;
    }

    [Token(Token = "0x17000B46")]
    IMeshHighlighter MeshHighlighter
    {
        [Token(Token = "0x60048BA")]
        get;
    }

    [Token(Token = "0x17000B47")]
    IRainController RainController
    {
        [Token(Token = "0x60048BB")]
        get;
    }

    [Token(Token = "0x17000B48")]
    IRainfallController RainfallController
    {
        [Token(Token = "0x60048BC")]
        get;
    }

    [Token(Token = "0x17000B49")]
    IScreenWater ScreenWaterController
    {
        [Token(Token = "0x60048BD")]
        get;
    }

    [Token(Token = "0x17000B4A")]
    IRainScreenDrops RainScreenDrops
    {
        [Token(Token = "0x60048BE")]
        get;
    }

    [Token(Token = "0x17000B4B")]
    IWettingController WettingController
    {
        [Token(Token = "0x60048BF")]
        get;
    }

    [Token(Token = "0x17000B4C")]
    IRainCondensatorController RainCondensatorController
    {
        [Token(Token = "0x60048C0")]
        get;
    }

    [Token(Token = "0x17000B4D")]
    IFaceCoverMaskEffect FaceCoverMask
    {
        [Token(Token = "0x60048C1")]
        get;
    }

    [Token(Token = "0x17000B4E")]
    IDepthOfField DepthOfFieldController
    {
        [Token(Token = "0x60048C2")]
        get;
    }

    [Token(Token = "0x17000B4F")]
    IAutoexposure AutoexposureController
    {
        [Token(Token = "0x60048C3")]
        get;
    }

    [Token(Token = "0x17000B50")]
    RenderStackStructure.ImageEffects.EyeBurnStructure.EyeBurn EyeBurn
    {
        [Token(Token = "0x60048C4")]
        get;
    }

    [Token(Token = "0x17000B51")]
    DoubleVision DoubleVision
    {
        [Token(Token = "0x60048C5")]
        get;
    }

    [Token(Token = "0x17000B52")]
    RenderStackStructure.ImageEffects.GrenadeFlashEffectStructure.GrenadeFlashScreenEffect GrenadeFlash
    {
        [Token(Token = "0x60048C6")]
        get;
    }

    [Token(Token = "0x17000B53")]
    RenderStackStructure.ImageEffects.DigitalGlitchStructure.DigitalGlitch DigitalGlitch
    {
        [Token(Token = "0x60048C7")]
        get;
    }

    [Token(Token = "0x17000B54")]
    Desaturate Desaturate
    {
        [Token(Token = "0x60048C8")]
        get;
    }

    [Token(Token = "0x17000B55")]
    float MaxDoubleScreen
    {
        [Token(Token = "0x60048C9")]
        get;
    }

    [Token(Token = "0x17000B56")]
    bool IsCameraUnderRain
    {
        [Token(Token = "0x60048CA")]
        get;
        [Token(Token = "0x60048CB")]
        set;
    }

    [Token(Token = "0x60048CC")]
    void OnPlayerDamaged(float value);

    [Token(Token = "0x60048CD")]
    IEnumerator UpdateRadialBlur(
        bool isActive,
        float targetStrength,
        float residueTime = 0.5f,
        float strengthFrom = 0.2f,
        float strengthTo = 0.7f
    );

    [Token(Token = "0x60048CE")]
    void OnScreenWaterEffect(bool isActive, float intensity = 0f, float speed = 0f);

    [Token(Token = "0x60048CF")]
    void SetDoFFocalDistance(int fov, float minFov, float maxFov);
}
