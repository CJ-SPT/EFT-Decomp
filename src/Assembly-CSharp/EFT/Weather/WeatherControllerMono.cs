// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Rendering.Clouds;
using EFT.Settings.Graphics;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Weather;

[Token(Token = "0x2002760")]
public class WeatherControllerMono : MonoBehaviour, IWeatherController
{
    [Token(Token = "0x400DCAD")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [FormerlySerializedAs("WindController")]
    public WindController _windController;

    [Token(Token = "0x400DCAE")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [FormerlySerializedAs("RainController")]
    public RainController _rainController;

    [Token(Token = "0x400DCAF")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [FormerlySerializedAs("PlayerCamera")]
    public Camera _playerCamera;

    [Token(Token = "0x400DCB0")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [FormerlySerializedAs("CloudController")]
    public CloudController _cloudController;

    [Token(Token = "0x400DCB1")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [FormerlySerializedAs("TimeOfDayController")]
    public ToDController _timeOfDayController;

    [Token(Token = "0x400DCB2")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [FormerlySerializedAs("WeatherDebug")]
    public WeatherDebug _weatherDebug;

    [Token(Token = "0x400DCB3")]
    [FieldOffset(Offset = "0x50")]
    public CloudRemapData CloudsRemap;

    [Token(Token = "0x400DCB4")]
    [FieldOffset(Offset = "0x58")]
    [Header("Desaturate")]
    [MinMaxVec2(-0.5f, 1f, -1f)]
    public Vector2 MinMaxAmmount;

    [Token(Token = "0x400DCB5")]
    [FieldOffset(Offset = "0x60")]
    public float MinLyingWater;

    [Token(Token = "0x400DCB6")]
    [FieldOffset(Offset = "0x68")]
    public AnimationCurve FogMultyplyer;

    [Token(Token = "0x400DCB7")]
    [FieldOffset(Offset = "0x70")]
    public bool isDrawDebugGui;

    [Token(Token = "0x400DCB8")]
    [FieldOffset(Offset = "0x74")]
    public float CubemapDayMult;

    [Token(Token = "0x400DCB9")]
    [FieldOffset(Offset = "0x78")]
    public float CubemapNightMult;

    [Token(Token = "0x400DCBA")]
    [FieldOffset(Offset = "0x7C")]
    [CompilerGenerated]
    private float SunHeight__BackingField;

    [Token(Token = "0x400DCBB")]
    [FieldOffset(Offset = "0x80")]
    public FogRemapData MBOITFogRemapData;

    [Token(Token = "0x400DCBC")]
    [FieldOffset(Offset = "0x88")]
    public FogRemapDataV2 MBOITFogRemapDataV2;

    [Token(Token = "0x400DCBD")]
    [FieldOffset(Offset = "0x90")]
    private bool _debugMieMultiplier;

    [Token(Token = "0x400DCBE")]
    [FieldOffset(Offset = "0x94")]
    private float _initialMieMultiplier;

    [Token(Token = "0x400DCBF")]
    [FieldOffset(Offset = "0x98")]
    private bool _debugMBOITFog;

    [Token(Token = "0x400DCC0")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private readonly RainSplashController RainSplashController__BackingField;

    [Token(Token = "0x400DCC1")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private readonly RippleController RippleController__BackingField;

    [Token(Token = "0x400DCC2")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private readonly Vector2 PuddleWaterLevel__BackingField;

    [Token(Token = "0x400DCC3")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private readonly float UnderwaterLevel__BackingField;

    [Token(Token = "0x400DCC4")]
    [FieldOffset(Offset = "0xBC")]
    [CompilerGenerated]
    private bool IsCameraUnderRain__BackingField;

    [Token(Token = "0x400DCC5")]
    [FieldOffset(Offset = "0xC0")]
    private IWeatherCurve backendWeatherCurve;

    [Token(Token = "0x400DCC6")]
    [FieldOffset(Offset = "0xC8")]
    private TOD_Scattering _scatteringFog;

    [Token(Token = "0x400DCC7")]
    [FieldOffset(Offset = "0xD0")]
    private MBOIT_Scattering _mboitScatteringFog;

    [Token(Token = "0x400DCC8")]
    [FieldOffset(Offset = "0xD8")]
    private CC_Sharpen _desaturateEffect;

    [Token(Token = "0x400DCC9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _cubemapNightMultiplier;

    [Token(Token = "0x400DCCA")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _cubemapDayMultiplier;

    [Token(Token = "0x400DCCB")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _topHorizontSkyColor;

    [Token(Token = "0x400DCCC")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _minAmbientColor;

    [Token(Token = "0x170023AD")]
    public IWindController WindController
    {
        [Token(Token = "0x600F604")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F604 token=0x600F604 RVA=0x710A10"); }
    }

    [Token(Token = "0x170023AE")]
    public IRainController RainController
    {
        [Token(Token = "0x600F605")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F605 token=0x600F605 RVA=0x7246A0"); }
    }

    [Token(Token = "0x170023AF")]
    public Camera PlayerCamera
    {
        [Token(Token = "0x600F606")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600F606 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._playerCamera;
        }
    }

    [Token(Token = "0x170023B0")]
    public ICloudController CloudController
    {
        [Token(Token = "0x600F607")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F607 token=0x600F607 RVA=0x72C150"); }
    }

    [Token(Token = "0x170023B1")]
    public IToDController TimeOfDayController
    {
        [Token(Token = "0x600F608")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F608 token=0x600F608 RVA=0x7397A0"); }
    }

    [Token(Token = "0x170023B2")]
    public IWeatherDebug WeatherDebug
    {
        [Token(Token = "0x600F609")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F609 token=0x600F609 RVA=0x718780"); }
    }

    [Token(Token = "0x170023B3")]
    public float SunHeight
    {
        [Token(Token = "0x600F60A")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F60A nativeRVA=0xBE6AF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SunHeight__BackingField;
        }
        [Token(Token = "0x600F60B")]
        [Address(RVA = "0xE258A0", Offset = "0xE242A0", VA = "0x180E258A0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F60B nativeRVA=0xE258A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SunHeight__BackingField = value;
        }
    }

    [Token(Token = "0x170023B4")]
    public IWeatherCurve WeatherCurve
    {
        [Token(Token = "0x600F60C")]
        [Address(RVA = "0xE258B0", Offset = "0xE242B0", VA = "0x180E258B0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F60C token=0x600F60C RVA=0xE258B0"); }
    }

    [Token(Token = "0x170023B5")]
    public RainSplashController RainSplashController
    {
        [Token(Token = "0x600F60D")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F60D nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RainSplashController__BackingField;
        }
    }

    [Token(Token = "0x170023B6")]
    public RippleController RippleController
    {
        [Token(Token = "0x600F60E")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F60E nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RippleController__BackingField;
        }
    }

    [Token(Token = "0x170023B7")]
    public Vector2 PuddleWaterLevel
    {
        [Token(Token = "0x600F60F")]
        [Address(RVA = "0xE25960", Offset = "0xE24360", VA = "0x180E25960", Slot = "12")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F60F token=0x600F60F RVA=0xE25960"); }
    }

    [Token(Token = "0x170023B8")]
    public float UnderwaterLevel
    {
        [Token(Token = "0x600F610")]
        [Address(RVA = "0x8614F0", Offset = "0x85FEF0", VA = "0x1808614F0", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F610 nativeRVA=0x8614F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UnderwaterLevel__BackingField;
        }
    }

    [Token(Token = "0x170023B9")]
    public bool IsCameraUnderRain
    {
        [Token(Token = "0x600F611")]
        [Address(RVA = "0xE25980", Offset = "0xE24380", VA = "0x180E25980")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F611 nativeRVA=0xE25980.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsCameraUnderRain__BackingField;
        }
        [Token(Token = "0x600F612")]
        [Address(RVA = "0xE25990", Offset = "0xE24390", VA = "0x180E25990")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F612 nativeRVA=0xE25990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsCameraUnderRain__BackingField = value;
        }
    }

    [Token(Token = "0x600F613")]
    [Address(RVA = "0xE259A0", Offset = "0xE243A0", VA = "0x180E259A0", Slot = "16")]
    public void UpdateComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F613 token=0x600F613 RVA=0xE259A0");
    }

    [Token(Token = "0x600F614")]
    [Address(RVA = "0xE25A20", Offset = "0xE24420", VA = "0x180E25A20", Slot = "17")]
    public void UpdateDateTime(DateTime dateTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F614 token=0x600F614 RVA=0xE25A20");
    }

    [Token(Token = "0x600F615")]
    [Address(RVA = "0xE25CF0", Offset = "0xE246F0", VA = "0x180E25CF0", Slot = "15")]
    public void SetWeatherNodes(WeatherNode[] nodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F615 token=0x600F615 RVA=0xE25CF0");
    }

    [Token(Token = "0x600F616")]
    public void SetWeatherForce<TWeather>(WeatherNode node)
        where TWeather : WeatherCurveBase, IWeatherFactory<TWeather>, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F616 token=0x600F616 RVA=unavailable");
    }

    [Token(Token = "0x600F617")]
    [Address(RVA = "0xE25F70", Offset = "0xE24970", VA = "0x180E25F70")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F617 token=0x600F617 RVA=0xE25F70");
    }

    [Token(Token = "0x600F618")]
    [Address(RVA = "0xE260F0", Offset = "0xE24AF0", VA = "0x180E260F0")]
    private void OnCameraChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F618 token=0x600F618 RVA=0xE260F0");
    }

    [Token(Token = "0x600F619")]
    [Address(RVA = "0xE26610", Offset = "0xE25010", VA = "0x180E26610")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F619 token=0x600F619 RVA=0xE26610");
    }

    [Token(Token = "0x600F61A")]
    [Address(RVA = "0xE267B0", Offset = "0xE251B0", VA = "0x180E267B0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F61A token=0x600F61A RVA=0xE267B0");
    }

    [Token(Token = "0x600F61B")]
    [Address(RVA = "0xE268C0", Offset = "0xE252C0", VA = "0x180E268C0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F61B token=0x600F61B RVA=0xE268C0");
    }

    [Token(Token = "0x600F61C")]
    [Address(RVA = "0xE268F0", Offset = "0xE252F0", VA = "0x180E268F0", Slot = "18")]
    public void Debug_SetCloudWindMultiplier(int cloudsWindMultiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F61C token=0x600F61C RVA=0xE268F0");
    }

    [Token(Token = "0x600F61D")]
    [Address(RVA = "0xE26920", Offset = "0xE25320", VA = "0x180E26920", Slot = "19")]
    public void Debug_SetTestWeather(int rate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F61D token=0x600F61D RVA=0xE26920");
    }

    [Token(Token = "0x600F61E")]
    [Address(RVA = "0xE26990", Offset = "0xE25390", VA = "0x180E26990", Slot = "20")]
    public void Debug_SetWeatherLog(bool subscribe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F61E token=0x600F61E RVA=0xE26990");
    }

    [Token(Token = "0x600F61F")]
    [Address(RVA = "0xE269A0", Offset = "0xE253A0", VA = "0x180E269A0", Slot = "21")]
    public void Debug_LoadDebugWeatherPreset(bool subscribe)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F61F token=0x600F61F RVA=0xE269A0");
    }

    [Token(Token = "0x600F620")]
    [Address(RVA = "0xE26AC0", Offset = "0xE254C0", VA = "0x180E26AC0")]
    private void SetGlobalShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F620 token=0x600F620 RVA=0xE26AC0");
    }

    [Token(Token = "0x600F621")]
    [Address(RVA = "0xE26BF0", Offset = "0xE255F0", VA = "0x180E26BF0")]
    private void DisableGlobalShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F621 token=0x600F621 RVA=0xE26BF0");
    }

    [Token(Token = "0x600F622")]
    [Address(RVA = "0xE26C30", Offset = "0xE25630", VA = "0x180E26C30")]
    private void ControlComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F622 token=0x600F622 RVA=0xE26C30");
    }

    [Token(Token = "0x600F623")]
    [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
    public void ProvideWeatherDebug(WeatherDebug weatherDebug)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F623 token=0x600F623 RVA=0x718790");
    }

    [Token(Token = "0x600F624")]
    [Address(RVA = "0xE27710", Offset = "0xE26110", VA = "0x180E27710")]
    private void ControlClouds(in CloudRemapRecord remapRecord)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F624 token=0x600F624 RVA=0xE27710");
    }

    [Token(Token = "0x600F625")]
    [Address(RVA = "0xE27A30", Offset = "0xE26430", VA = "0x180E27A30")]
    private void SetCloudsQuality(CloudsMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F625 token=0x600F625 RVA=0xE27A30");
    }

    [Token(Token = "0x600F626")]
    [Address(RVA = "0xE27C80", Offset = "0xE26680", VA = "0x180E27C80")]
    private void SetCloudWind(Vector2 layerAOrientation, float layerASpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F626 token=0x600F626 RVA=0xE27C80");
    }

    [Token(Token = "0x600F627")]
    [Address(RVA = "0xE27D70", Offset = "0xE26770", VA = "0x180E27D70")]
    private void ControlWind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F627 token=0x600F627 RVA=0xE27D70");
    }

    [Token(Token = "0x600F628")]
    [Address(RVA = "0xE27DF0", Offset = "0xE267F0", VA = "0x180E27DF0")]
    private void ControlScattering(float fog, FogRemapRecordV2Result interpolatedParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F628 token=0x600F628 RVA=0xE27DF0");
    }

    [Token(Token = "0x600F629")]
    [Address(RVA = "0xE28090", Offset = "0xE26A90", VA = "0x180E28090")]
    private void ControlRain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F629 token=0x600F629 RVA=0xE28090");
    }

    [Token(Token = "0x600F62A")]
    [Address(RVA = "0xE280F0", Offset = "0xE26AF0", VA = "0x180E280F0")]
    private void ControlWetting(float t01, float fogginess)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F62A token=0x600F62A RVA=0xE280F0");
    }

    [Token(Token = "0x600F62B")]
    [Address(RVA = "0xE28180", Offset = "0xE26B80", VA = "0x180E28180")]
    private void ControlFogginess(float fogginess)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F62B token=0x600F62B RVA=0xE28180");
    }

    [Token(Token = "0x600F62C")]
    [Address(RVA = "0xE282A0", Offset = "0xE26CA0", VA = "0x180E282A0")]
    private void ControlDesaturateEffect(float fogginess)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F62C token=0x600F62C RVA=0xE282A0");
    }

    [Token(Token = "0x600F62D")]
    [Address(RVA = "0xE283C0", Offset = "0xE26DC0", VA = "0x180E283C0")]
    private void ControlSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F62D token=0x600F62D RVA=0xE283C0");
    }

    [Token(Token = "0x600F62E")]
    [Address(RVA = "0xE28500", Offset = "0xE26F00", VA = "0x180E28500")]
    private static void MovingAverage(WeatherNode[] data, int windowSize = 2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F62E token=0x600F62E RVA=0xE28500");
    }

    [Token(Token = "0x600F62F")]
    [Address(RVA = "0xE28630", Offset = "0xE27030", VA = "0x180E28630")]
    public WeatherControllerMono()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F62F token=0x600F62F RVA=0xE28630");
    }

    [Token(Token = "0x600F630")]
    [Address(RVA = "0xE28720", Offset = "0xE27120", VA = "0x180E28720")]
    static WeatherControllerMono()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F630 token=0x600F630 RVA=0xE28720");
    }

    [Token(Token = "0x600F631")]
    [Address(RVA = "0xE28810", Offset = "0xE27210", VA = "0x180E28810")]
    [CompilerGenerated]
    internal static void _003CControlClouds_003Eg__GetDirectionAndMagnitude_007C77_0(
        in Vector2 input,
        out Vector2 direction,
        out float magnitude
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F631 token=0x600F631 RVA=0xE28810");
    }

    [Token(Token = "0x600F632")]
    [Address(RVA = "0xE288C0", Offset = "0xE272C0", VA = "0x180E288C0")]
    [CompilerGenerated]
    internal static float _003CSetCloudWind_003Eg__DirectionToRotation_007C79_0(Vector2 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F632 token=0x600F632 RVA=0xE288C0");
    }
}
