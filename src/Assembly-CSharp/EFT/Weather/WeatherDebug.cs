// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Weather;

[Serializable]
[Token(Token = "0x2002761")]
public class WeatherDebug : IWeatherCurve, IWeatherDebug
{
    [Token(Token = "0x400DCCD")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private bool isEnabled;

    [Token(Token = "0x400DCCE")]
    [FieldOffset(Offset = "0x14")]
    [FormerlySerializedAs("Fog")]
    [SerializeField]
    [Range(0f, 0.005f)]
    private float _fog;

    [Token(Token = "0x400DCCF")]
    [FieldOffset(Offset = "0x18")]
    [FormerlySerializedAs("CloudDensity")]
    [SerializeField]
    [Range(-1f, 1f)]
    private float _cloudDensity;

    [Token(Token = "0x400DCD0")]
    [FieldOffset(Offset = "0x1C")]
    [FormerlySerializedAs("Rain")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _rain;

    [Token(Token = "0x400DCD1")]
    [FieldOffset(Offset = "0x20")]
    [FormerlySerializedAs("LightningThunderProbability")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _lightningThunderProbability;

    [Token(Token = "0x400DCD2")]
    [FieldOffset(Offset = "0x24")]
    [FormerlySerializedAs("WindMagnitude")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _windMagnitude;

    [Token(Token = "0x400DCD3")]
    [FieldOffset(Offset = "0x28")]
    [FormerlySerializedAs("WindDirection")]
    [SerializeField]
    private EWindDirection _windDirection;

    [Token(Token = "0x400DCD4")]
    [FieldOffset(Offset = "0x30")]
    [FormerlySerializedAs("Date")]
    [SerializeField]
    private TOD_CycleParameters _date;

    [Token(Token = "0x400DCD5")]
    [FieldOffset(Offset = "0x38")]
    public bool IsDynamicSunWeatherDebug;

    [Token(Token = "0x400DCD6")]
    [FieldOffset(Offset = "0x3C")]
    public Vector2 TopWindDirection;

    [Token(Token = "0x400DCD7")]
    [FieldOffset(Offset = "0x44")]
    [Range(-50f, 50f)]
    public float Temperature;

    [Token(Token = "0x400DCD8")]
    [FieldOffset(Offset = "0x48")]
    public bool DebugMieMultiplier;

    [Token(Token = "0x400DCD9")]
    [FieldOffset(Offset = "0x4C")]
    [Range(0f, 10f)]
    public float MieMultiplier;

    [Token(Token = "0x400DCDA")]
    [FieldOffset(Offset = "0x50")]
    public bool MBOITFog;

    [Token(Token = "0x400DCDB")]
    [FieldOffset(Offset = "0x51")]
    public bool DebugMBOITFog;

    [Token(Token = "0x400DCDC")]
    [FieldOffset(Offset = "0x54")]
    public Color MBOITScatterColorMultiplier;

    [Token(Token = "0x400DCDD")]
    [FieldOffset(Offset = "0x64")]
    public float MBOITScatterDensityMultiplier;

    [Token(Token = "0x400DCDE")]
    [FieldOffset(Offset = "0x68")]
    public float MBOITScatterDensityPower;

    [Token(Token = "0x400DCDF")]
    [FieldOffset(Offset = "0x6C")]
    public float ScatterDensityBias;

    [Token(Token = "0x400DCE0")]
    [FieldOffset(Offset = "0x70")]
    [Range(0f, 1f)]
    public float ScatterGreyscale;

    [Token(Token = "0x400DCE1")]
    [FieldOffset(Offset = "0x74")]
    [Range(0.0001f, 0.5f)]
    public float MBOITScatterSlicesFar;

    [Token(Token = "0x400DCE2")]
    [FieldOffset(Offset = "0x78")]
    public float MBOITScatterSlicesDistributionExp;

    [Token(Token = "0x400DCE3")]
    [FieldOffset(Offset = "0x7C")]
    public float MBOITFogSoftScale;

    [Token(Token = "0x400DCE4")]
    [FieldOffset(Offset = "0x80")]
    public float MBOITFogSoftPower;

    [Token(Token = "0x400DCE5")]
    [FieldOffset(Offset = "0x0")]
    private static WeatherDebug cachedWeather;

    [Token(Token = "0x170023BA")]
    public float CurrentNormalizedTimeValue
    {
        [Token(Token = "0x600F633")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F633 token=0x600F633 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x170023BB")]
    private Vector2 EFT_002EWeather_002EIWeatherCurve_002EWind
    {
        [Token(Token = "0x600F634")]
        [Address(RVA = "0xE28940", Offset = "0xE27340", VA = "0x180E28940", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F634 token=0x600F634 RVA=0xE28940"); }
    }

    [Token(Token = "0x170023BC")]
    private Vector2 EFT_002EWeather_002EIWeatherCurve_002ETopWind
    {
        [Token(Token = "0x600F635")]
        [Address(RVA = "0xE289D0", Offset = "0xE273D0", VA = "0x180E289D0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F635 token=0x600F635 RVA=0xE289D0"); }
    }

    [Token(Token = "0x170023BD")]
    private float EFT_002EWeather_002EIWeatherCurve_002ECloudiness
    {
        [Token(Token = "0x600F636")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "7")]
        get
        {
            // Reimplemented token=0x0600F636 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cloudDensity;
        }
    }

    [Token(Token = "0x170023BE")]
    private float EFT_002EWeather_002EIWeatherCurve_002ETemperature
    {
        [Token(Token = "0x600F637")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0", Slot = "9")]
        get
        {
            // Reimplemented token=0x0600F637 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Temperature;
        }
    }

    [Token(Token = "0x170023BF")]
    public float Fog
    {
        [Token(Token = "0x600F638")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "14")]
        get
        {
            // Reimplemented token=0x0600F638 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fog;
        }
        [Token(Token = "0x600F639")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50", Slot = "15")]
        set
        {
            // Reimplemented token=0x0600F639 nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._fog = value;
        }
    }

    [Token(Token = "0x170023C0")]
    public float CloudDensity
    {
        [Token(Token = "0x600F63A")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "16")]
        get
        {
            // Reimplemented token=0x0600F63A nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cloudDensity;
        }
        [Token(Token = "0x600F63B")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0", Slot = "17")]
        set
        {
            // Reimplemented token=0x0600F63B nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._cloudDensity = value;
        }
    }

    [Token(Token = "0x170023C1")]
    public float Rain
    {
        [Token(Token = "0x600F63C")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "18")]
        get
        {
            // Reimplemented token=0x0600F63C nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rain;
        }
        [Token(Token = "0x600F63D")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00", Slot = "19")]
        set
        {
            // Reimplemented token=0x0600F63D nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._rain = value;
        }
    }

    [Token(Token = "0x170023C2")]
    public float LightningThunderProbability
    {
        [Token(Token = "0x600F63E")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "20")]
        get
        {
            // Reimplemented token=0x0600F63E nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lightningThunderProbability;
        }
        [Token(Token = "0x600F63F")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0", Slot = "21")]
        set
        {
            // Reimplemented token=0x0600F63F nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._lightningThunderProbability = value;
        }
    }

    [Token(Token = "0x170023C3")]
    public float WindMagnitude
    {
        [Token(Token = "0x600F640")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "22")]
        get
        {
            // Reimplemented token=0x0600F640 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._windMagnitude;
        }
        [Token(Token = "0x600F641")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380", Slot = "23")]
        set
        {
            // Reimplemented token=0x0600F641 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._windMagnitude = value;
        }
    }

    [Token(Token = "0x170023C4")]
    public EWindDirection WindDirection
    {
        [Token(Token = "0x600F642")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "24")]
        get
        {
            // Reimplemented token=0x0600F642 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._windDirection;
        }
        [Token(Token = "0x600F643")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0", Slot = "25")]
        set
        {
            // Reimplemented token=0x0600F643 nativeRVA=0x75EBA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._windDirection = value;
        }
    }

    [Token(Token = "0x170023C5")]
    public TOD_CycleParameters Date
    {
        [Token(Token = "0x600F644")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "26")]
        get
        {
            // Reimplemented token=0x0600F644 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._date;
        }
        [Token(Token = "0x600F645")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0", Slot = "27")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F645 token=0x600F645 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x170023C6")]
    public bool Enabled
    {
        [Token(Token = "0x600F646")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "12")]
        get
        {
            // Reimplemented token=0x0600F646 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.isEnabled;
        }
        [Token(Token = "0x600F647")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040", Slot = "13")]
        set
        {
            // Reimplemented token=0x0600F647 nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.isEnabled = value;
        }
    }

    [Token(Token = "0x600F648")]
    [Address(RVA = "0xE289F0", Offset = "0xE273F0", VA = "0x180E289F0", Slot = "29")]
    public void SetHour(float hour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F648 token=0x600F648 RVA=0xE289F0");
    }

    [Token(Token = "0x600F649")]
    [Address(RVA = "0xE28A10", Offset = "0xE27410", VA = "0x180E28A10", Slot = "28")]
    public float GetHour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F649 token=0x600F649 RVA=0xE28A10");
    }

    [Token(Token = "0x600F64A")]
    [Address(RVA = "0xE28A30", Offset = "0xE27430", VA = "0x180E28A30", Slot = "30")]
    public void CopyParams(IWeatherCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F64A token=0x600F64A RVA=0xE28A30");
    }

    [Token(Token = "0x600F64B")]
    [Address(RVA = "0xE28BB0", Offset = "0xE275B0", VA = "0x180E28BB0")]
    public void CopyParams(WeatherDebug from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F64B token=0x600F64B RVA=0xE28BB0");
    }

    [Token(Token = "0x600F64C")]
    [Address(RVA = "0xE28C30", Offset = "0xE27630", VA = "0x180E28C30")]
    public void SavePreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F64C token=0x600F64C RVA=0xE28C30");
    }

    [Token(Token = "0x600F64D")]
    [Address(RVA = "0xE28E80", Offset = "0xE27880", VA = "0x180E28E80")]
    public void LoadPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F64D token=0x600F64D RVA=0xE28E80");
    }

    [Token(Token = "0x600F64E")]
    [Address(RVA = "0xE28F40", Offset = "0xE27940", VA = "0x180E28F40")]
    private WeatherDebug Clone(WeatherDebug from)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F64E token=0x600F64E RVA=0xE28F40");
    }

    [Token(Token = "0x600F64F")]
    [Address(RVA = "0xE290F0", Offset = "0xE27AF0", VA = "0x180E290F0")]
    public WeatherDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F64F token=0x600F64F RVA=0xE290F0");
    }
}
