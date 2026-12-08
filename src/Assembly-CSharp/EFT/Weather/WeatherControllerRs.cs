// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Settings.Graphics;
using Il2CppDummyDll;
using RenderStackStructure.AmbientHighlightStructure;
using RenderStackStructure.CloudsStructure.CloudSystem.CloudLayer;
using RenderStackStructure.ImageEffects.DesaturateStructure;
using RenderStackStructure.ImageEffects.GradingPostFxStructure;
using RenderStackStructure.PbrSkyStructure;
using RenderStackStructure.ScatteringStructure;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Weather;

[Token(Token = "0x2002750")]
public class WeatherControllerRs : MonoBehaviour, IWeatherController
{
    [Token(Token = "0x400DBD7")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _cubemapNightMultiplier;

    [Token(Token = "0x400DBD8")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _cubemapDayMultiplier;

    [Token(Token = "0x400DBD9")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _topHorizontSkyColor;

    [Token(Token = "0x400DBDA")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _minAmbientColor;

    [Token(Token = "0x400DBDB")]
    [FieldOffset(Offset = "0x20")]
    private IWeatherCurve _backendWeatherCurve;

    [Token(Token = "0x400DBDC")]
    [FieldOffset(Offset = "0x28")]
    private IScattering _scatteringFog;

    [Token(Token = "0x400DBDD")]
    [FieldOffset(Offset = "0x30")]
    private IAmbientHighlight _ambientHighlight;

    [Token(Token = "0x400DBDE")]
    [FieldOffset(Offset = "0x38")]
    private ISky _sky;

    [Token(Token = "0x400DBDF")]
    [FieldOffset(Offset = "0x40")]
    private Desaturate _desaturate;

    [Token(Token = "0x400DBE0")]
    [FieldOffset(Offset = "0x48")]
    private GradingPostFx _grading;

    [Token(Token = "0x400DBE1")]
    [FieldOffset(Offset = "0x50")]
    private EmptyCloudController _cloudController;

    [Token(Token = "0x400DBE2")]
    [FieldOffset(Offset = "0x58")]
    private EmptyWeatherDebugController _weatherDebug;

    [Token(Token = "0x400DBE3")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [MinMaxVec2(0f, 1f, -1f)]
    private Vector2 _puddleWaterLevel;

    [Token(Token = "0x400DBE4")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float _underwaterLevel;

    [Token(Token = "0x400DBE5")]
    [FieldOffset(Offset = "0x70")]
    [Space]
    [SerializeField]
    private RainSplashController _rainSplashController;

    [Token(Token = "0x400DBE6")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private RippleController _rippleController;

    [Token(Token = "0x400DBE7")]
    [FieldOffset(Offset = "0x80")]
    [Space]
    [SerializeField]
    private EWindDirection WindWindDirection;

    [Token(Token = "0x400DBE8")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _windMagnitude;

    [Token(Token = "0x400DBE9")]
    [FieldOffset(Offset = "0x88")]
    [Space]
    [SerializeField]
    private CloudLayer _cloudLayer;

    [Token(Token = "0x400DBEA")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private WindController _windController;

    [Token(Token = "0x400DBEB")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private FogRemapDataV2 MBOITFogRemapDataV2;

    [Token(Token = "0x400DBEC")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private bool _highlightWithoutTopHarmonics;

    [Token(Token = "0x400DBED")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    [FormerlySerializedAs("MinMaxAmmount")]
    [MinMaxVec2(-0.5f, 1f, -1f)]
    private Vector2 _minMaxAmount;

    [Token(Token = "0x400DBEE")]
    [FieldOffset(Offset = "0xAC")]
    [SerializeField]
    [FormerlySerializedAs("MinLyingWater")]
    private float _minLyingWater;

    [Token(Token = "0x400DBEF")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    [FormerlySerializedAs("FogMultyplyer")]
    private AnimationCurve _fogMultyplyer;

    [Token(Token = "0x400DBF0")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    [FormerlySerializedAs("CubemapDayMult")]
    private float _cubemapDayMult;

    [Token(Token = "0x400DBF1")]
    [FieldOffset(Offset = "0xBC")]
    [SerializeField]
    [FormerlySerializedAs("CubemapNightMult")]
    private float _cubemapNightMult;

    [Token(Token = "0x1700238D")]
    public IWindController WindController
    {
        [Token(Token = "0x600F57C")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F57C token=0x600F57C RVA=0x702D30"); }
    }

    [Token(Token = "0x1700238E")]
    public IRainController RainController
    {
        [Token(Token = "0x600F57D")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "8")]
        get
        {
            // Reimplemented token=0x0600F57D nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x1700238F")]
    public Camera PlayerCamera
    {
        [Token(Token = "0x600F57E")]
        [Address(RVA = "0xE17140", Offset = "0xE15B40", VA = "0x180E17140", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F57E token=0x600F57E RVA=0xE17140"); }
    }

    [Token(Token = "0x17002390")]
    public ICloudController CloudController
    {
        [Token(Token = "0x600F57F")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F57F token=0x600F57F RVA=0x7226E0"); }
    }

    [Token(Token = "0x17002391")]
    public IWeatherDebug WeatherDebug
    {
        [Token(Token = "0x600F580")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F580 token=0x600F580 RVA=0x722750"); }
    }

    [Token(Token = "0x17002392")]
    public IWeatherCurve WeatherCurve
    {
        [Token(Token = "0x600F581")]
        [Address(RVA = "0xE17190", Offset = "0xE15B90", VA = "0x180E17190", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F581 token=0x600F581 RVA=0xE17190"); }
    }

    [Token(Token = "0x17002393")]
    public RainSplashController RainSplashController
    {
        [Token(Token = "0x600F582")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "10")]
        get
        {
            // Reimplemented token=0x0600F582 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rainSplashController;
        }
    }

    [Token(Token = "0x17002394")]
    public RippleController RippleController
    {
        [Token(Token = "0x600F583")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "11")]
        get
        {
            // Reimplemented token=0x0600F583 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rippleController;
        }
    }

    [Token(Token = "0x17002395")]
    public Vector2 PuddleWaterLevel
    {
        [Token(Token = "0x600F584")]
        [Address(RVA = "0xE17240", Offset = "0xE15C40", VA = "0x180E17240", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F584 token=0x600F584 RVA=0xE17240"); }
    }

    [Token(Token = "0x17002396")]
    public float UnderwaterLevel
    {
        [Token(Token = "0x600F585")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0", Slot = "13")]
        get
        {
            // Reimplemented token=0x0600F585 nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._underwaterLevel;
        }
    }

    [Token(Token = "0x600F586")]
    [Address(RVA = "0xE17260", Offset = "0xE15C60", VA = "0x180E17260")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F586 token=0x600F586 RVA=0xE17260");
    }

    [Token(Token = "0x600F587")]
    [Address(RVA = "0xE177B0", Offset = "0xE161B0", VA = "0x180E177B0")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F587 token=0x600F587 RVA=0xE177B0");
    }

    [Token(Token = "0x600F588")]
    [Address(RVA = "0xE177C0", Offset = "0xE161C0", VA = "0x180E177C0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F588 token=0x600F588 RVA=0xE177C0");
    }

    [Token(Token = "0x600F589")]
    [Address(RVA = "0xE17930", Offset = "0xE16330", VA = "0x180E17930", Slot = "16")]
    public void UpdateComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F589 token=0x600F589 RVA=0xE17930");
    }

    [Token(Token = "0x600F58A")]
    [Address(RVA = "0xE179B0", Offset = "0xE163B0", VA = "0x180E179B0", Slot = "17")]
    public void UpdateDateTime(DateTime dateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F58A token=0x600F58A RVA=0xE179B0");
    }

    [Token(Token = "0x600F58B")]
    [Address(RVA = "0xE17C80", Offset = "0xE16680", VA = "0x180E17C80", Slot = "15")]
    public void SetWeatherNodes(WeatherNode[] nodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F58B token=0x600F58B RVA=0xE17C80");
    }

    [Token(Token = "0x600F58C")]
    public void SetWeatherForce<TWeather>(WeatherNode node)
        where TWeather : WeatherCurveBase, IWeatherFactory<TWeather>, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F58C token=0x600F58C RVA=unavailable");
    }

    [Token(Token = "0x600F58D")]
    [Address(RVA = "0xE17EF0", Offset = "0xE168F0", VA = "0x180E17EF0")]
    private void OnCameraChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F58D token=0x600F58D RVA=0xE17EF0");
    }

    [Token(Token = "0x600F58E")]
    [Address(RVA = "0xE18140", Offset = "0xE16B40", VA = "0x180E18140")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F58E token=0x600F58E RVA=0xE18140");
    }

    [Token(Token = "0x600F58F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
    public void Debug_SetCloudWindMultiplier(int cloudsWindMultiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F58F token=0x600F58F RVA=0x6C2000");
    }

    [Token(Token = "0x600F590")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public void Debug_SetTestWeather(int rate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F590 token=0x600F590 RVA=0x6C2000");
    }

    [Token(Token = "0x600F591")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    public void Debug_SetWeatherLog(bool subscribe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F591 token=0x600F591 RVA=0x6C2000");
    }

    [Token(Token = "0x600F592")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    public void Debug_LoadDebugWeatherPreset(bool subscribe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F592 token=0x600F592 RVA=0x6C2000");
    }

    [Token(Token = "0x600F593")]
    [Address(RVA = "0xE18150", Offset = "0xE16B50", VA = "0x180E18150")]
    private void SetGlobalShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F593 token=0x600F593 RVA=0xE18150");
    }

    [Token(Token = "0x600F594")]
    [Address(RVA = "0xE18280", Offset = "0xE16C80", VA = "0x180E18280")]
    private void DisableGlobalShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F594 token=0x600F594 RVA=0xE18280");
    }

    [Token(Token = "0x600F595")]
    [Address(RVA = "0xE182C0", Offset = "0xE16CC0", VA = "0x180E182C0")]
    private void ControlComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F595 token=0x600F595 RVA=0xE182C0");
    }

    [Token(Token = "0x600F596")]
    [Address(RVA = "0xE188C0", Offset = "0xE172C0", VA = "0x180E188C0")]
    private void ControlClouds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F596 token=0x600F596 RVA=0xE188C0");
    }

    [Token(Token = "0x600F597")]
    [Address(RVA = "0xE18B80", Offset = "0xE17580", VA = "0x180E18B80")]
    private void SetCloudsQuality(CloudsMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F597 token=0x600F597 RVA=0xE18B80");
    }

    [Token(Token = "0x600F598")]
    [Address(RVA = "0xE18DC0", Offset = "0xE177C0", VA = "0x180E18DC0")]
    private void SetCloudWind(float layerASpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F598 token=0x600F598 RVA=0xE18DC0");
    }

    [Token(Token = "0x600F599")]
    [Address(RVA = "0xE18E40", Offset = "0xE17840", VA = "0x180E18E40")]
    private void ControlWind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F599 token=0x600F599 RVA=0xE18E40");
    }

    [Token(Token = "0x600F59A")]
    [Address(RVA = "0xE18EC0", Offset = "0xE178C0", VA = "0x180E18EC0")]
    private void ControlScattering(float fog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F59A token=0x600F59A RVA=0xE18EC0");
    }

    [Token(Token = "0x600F59B")]
    [Address(RVA = "0xE19170", Offset = "0xE17B70", VA = "0x180E19170")]
    private void ControlRain(float cloudiness)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F59B token=0x600F59B RVA=0xE19170");
    }

    [Token(Token = "0x600F59C")]
    [Address(RVA = "0xE19440", Offset = "0xE17E40", VA = "0x180E19440")]
    private void ControlWetting(float t01, float fogginess)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F59C token=0x600F59C RVA=0xE19440");
    }

    [Token(Token = "0x600F59D")]
    [Address(RVA = "0xE19650", Offset = "0xE18050", VA = "0x180E19650")]
    private void ControlDesaturateEffect(float fogginess)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F59D token=0x600F59D RVA=0xE19650");
    }

    [Token(Token = "0x600F59E")]
    [Address(RVA = "0xE19800", Offset = "0xE18200", VA = "0x180E19800")]
    private void ControlSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F59E token=0x600F59E RVA=0xE19800");
    }

    [Token(Token = "0x600F59F")]
    [Address(RVA = "0xE19900", Offset = "0xE18300", VA = "0x180E19900")]
    private static void MovingAverage(WeatherNode[] data, int windowSize = 2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F59F token=0x600F59F RVA=0xE19900");
    }

    [Token(Token = "0x600F5A0")]
    [Address(RVA = "0xE19A30", Offset = "0xE18430", VA = "0x180E19A30")]
    public WeatherControllerRs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5A0 token=0x600F5A0 RVA=0xE19A30");
    }

    [Token(Token = "0x600F5A1")]
    [Address(RVA = "0xE19B40", Offset = "0xE18540", VA = "0x180E19B40")]
    static WeatherControllerRs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5A1 token=0x600F5A1 RVA=0xE19B40");
    }

    [Token(Token = "0x600F5A2")]
    [Address(RVA = "0xE19C30", Offset = "0xE18630", VA = "0x180E19C30")]
    [CompilerGenerated]
    internal static void _003CControlClouds_003Eg__GetDirectionAndMagnitude_007C63_0(in Vector2 input, out float magnitude)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5A2 token=0x600F5A2 RVA=0xE19C30");
    }
}
