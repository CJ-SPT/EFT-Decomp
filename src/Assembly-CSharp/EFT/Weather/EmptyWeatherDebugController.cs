// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Token(Token = "0x200274E")]
public class EmptyWeatherDebugController : IWeatherDebug, IWeatherCurve
{
    [Token(Token = "0x400DBC7")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool Enabled__BackingField;

    [Token(Token = "0x400DBC8")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float Cloudiness__BackingField;

    [Token(Token = "0x400DBC9")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float Fog__BackingField;

    [Token(Token = "0x400DBCA")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float Temperature__BackingField;

    [Token(Token = "0x400DBCB")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float CloudDensity__BackingField;

    [Token(Token = "0x400DBCC")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector2 Wind__BackingField;

    [Token(Token = "0x400DBCD")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private Vector2 TopWind__BackingField;

    [Token(Token = "0x400DBCE")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private Vector2 TopWindDirection__BackingField;

    [Token(Token = "0x400DBCF")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private float Rain__BackingField;

    [Token(Token = "0x400DBD0")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float LightningThunderProbability__BackingField;

    [Token(Token = "0x400DBD1")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private float CurrentNormalizedTimeValue__BackingField;

    [Token(Token = "0x400DBD2")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private float WindMagnitude__BackingField;

    [Token(Token = "0x400DBD3")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private EWindDirection WindDirection__BackingField;

    [Token(Token = "0x400DBD4")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private TOD_CycleParameters Date__BackingField;

    [Token(Token = "0x17002379")]
    public bool Enabled
    {
        [Token(Token = "0x600F550")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F550 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Enabled__BackingField;
        }
        [Token(Token = "0x600F551")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F551 nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Enabled__BackingField = value;
        }
    }

    [Token(Token = "0x1700237A")]
    public float Cloudiness
    {
        [Token(Token = "0x600F552")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F552 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Cloudiness__BackingField;
        }
        [Token(Token = "0x600F553")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F553 nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Cloudiness__BackingField = value;
        }
    }

    [Token(Token = "0x1700237B")]
    public float Fog
    {
        [Token(Token = "0x600F554")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "27")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F554 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Fog__BackingField;
        }
        [Token(Token = "0x600F555")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0", Slot = "7")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F555 nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Fog__BackingField = value;
        }
    }

    [Token(Token = "0x1700237C")]
    public float Temperature
    {
        [Token(Token = "0x600F556")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F556 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Temperature__BackingField;
        }
        [Token(Token = "0x600F557")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F557 nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Temperature__BackingField = value;
        }
    }

    [Token(Token = "0x1700237D")]
    public float CloudDensity
    {
        [Token(Token = "0x600F558")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F558 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CloudDensity__BackingField;
        }
        [Token(Token = "0x600F559")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0", Slot = "9")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F559 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CloudDensity__BackingField = value;
        }
    }

    [Token(Token = "0x1700237E")]
    public Vector2 Wind
    {
        [Token(Token = "0x600F55A")]
        [Address(RVA = "0xE16D10", Offset = "0xE15710", VA = "0x180E16D10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F55A token=0x600F55A RVA=0xE16D10"); }
        [Token(Token = "0x600F55B")]
        [Address(RVA = "0xE16D30", Offset = "0xE15730", VA = "0x180E16D30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F55B token=0x600F55B RVA=0xE16D30"); }
    }

    [Token(Token = "0x1700237F")]
    public Vector2 TopWind
    {
        [Token(Token = "0x600F55C")]
        [Address(RVA = "0xE16D40", Offset = "0xE15740", VA = "0x180E16D40")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F55C token=0x600F55C RVA=0xE16D40"); }
        [Token(Token = "0x600F55D")]
        [Address(RVA = "0xE16D60", Offset = "0xE15760", VA = "0x180E16D60")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F55D token=0x600F55D RVA=0xE16D60"); }
    }

    [Token(Token = "0x17002380")]
    public Vector2 TopWindDirection
    {
        [Token(Token = "0x600F55E")]
        [Address(RVA = "0xE16D70", Offset = "0xE15770", VA = "0x180E16D70")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F55E token=0x600F55E RVA=0xE16D70"); }
        [Token(Token = "0x600F55F")]
        [Address(RVA = "0xE16D90", Offset = "0xE15790", VA = "0x180E16D90")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F55F token=0x600F55F RVA=0xE16D90"); }
    }

    [Token(Token = "0x17002381")]
    public float Rain
    {
        [Token(Token = "0x600F560")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20", Slot = "25")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F560 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Rain__BackingField;
        }
        [Token(Token = "0x600F561")]
        [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30", Slot = "11")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F561 nativeRVA=0x715F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Rain__BackingField = value;
        }
    }

    [Token(Token = "0x17002382")]
    public float LightningThunderProbability
    {
        [Token(Token = "0x600F562")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40", Slot = "29")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F562 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LightningThunderProbability__BackingField;
        }
        [Token(Token = "0x600F563")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50", Slot = "13")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F563 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LightningThunderProbability__BackingField = value;
        }
    }

    [Token(Token = "0x17002383")]
    public float CurrentNormalizedTimeValue
    {
        [Token(Token = "0x600F564")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0", Slot = "30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F564 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentNormalizedTimeValue__BackingField;
        }
        [Token(Token = "0x600F565")]
        [Address(RVA = "0xE16DB0", Offset = "0xE157B0", VA = "0x180E16DB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F565 nativeRVA=0xE16DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentNormalizedTimeValue__BackingField = value;
        }
    }

    [Token(Token = "0x17002384")]
    public float WindMagnitude
    {
        [Token(Token = "0x600F566")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F566 nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WindMagnitude__BackingField;
        }
        [Token(Token = "0x600F567")]
        [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0", Slot = "15")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F567 nativeRVA=0xE16DC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WindMagnitude__BackingField = value;
        }
    }

    [Token(Token = "0x17002385")]
    public EWindDirection WindDirection
    {
        [Token(Token = "0x600F568")]
        [Address(RVA = "0xC6E450", Offset = "0xC6CE50", VA = "0x180C6E450", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F568 nativeRVA=0xC6E450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WindDirection__BackingField;
        }
        [Token(Token = "0x600F569")]
        [Address(RVA = "0xE16DD0", Offset = "0xE157D0", VA = "0x180E16DD0", Slot = "17")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F569 nativeRVA=0xE16DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WindDirection__BackingField = value;
        }
    }

    [Token(Token = "0x17002386")]
    public TOD_CycleParameters Date
    {
        [Token(Token = "0x600F56A")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F56A nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Date__BackingField;
        }
        [Token(Token = "0x600F56B")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0", Slot = "19")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F56B token=0x600F56B RVA=0x7226F0"); }
    }

    [Token(Token = "0x17002387")]
    private Vector2 EFT_002EWeather_002EIWeatherCurve_002EWind
    {
        [Token(Token = "0x600F56C")]
        [Address(RVA = "0xE16DE0", Offset = "0xE157E0", VA = "0x180E16DE0", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F56C token=0x600F56C RVA=0xE16DE0"); }
    }

    [Token(Token = "0x17002388")]
    private Vector2 EFT_002EWeather_002EIWeatherCurve_002ETopWind
    {
        [Token(Token = "0x600F56D")]
        [Address(RVA = "0xE16D70", Offset = "0xE15770", VA = "0x180E16D70", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F56D token=0x600F56D RVA=0xE16D70"); }
    }

    [Token(Token = "0x17002389")]
    private float EFT_002EWeather_002EIWeatherCurve_002ECloudiness
    {
        [Token(Token = "0x600F56E")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "26")]
        get
        {
            // Reimplemented token=0x0600F56E nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CloudDensity__BackingField;
        }
    }

    [Token(Token = "0x1700238A")]
    private float EFT_002EWeather_002EIWeatherCurve_002ETemperature
    {
        [Token(Token = "0x600F56F")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "28")]
        get
        {
            // Reimplemented token=0x0600F56F nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Temperature__BackingField;
        }
    }

    [Token(Token = "0x600F570")]
    [Address(RVA = "0xE16E70", Offset = "0xE15870", VA = "0x180E16E70")]
    public EmptyWeatherDebugController(EWindDirection windDirection, float windMagnitude)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F570 token=0x600F570 RVA=0xE16E70");
    }

    [Token(Token = "0x600F571")]
    [Address(RVA = "0xE16F80", Offset = "0xE15980", VA = "0x180E16F80", Slot = "20")]
    public float GetHour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F571 token=0x600F571 RVA=0xE16F80");
    }

    [Token(Token = "0x600F572")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "21")]
    public void SetHour(float hour)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F572 token=0x600F572 RVA=0x6C2000");
    }

    [Token(Token = "0x600F573")]
    [Address(RVA = "0xE16F90", Offset = "0xE15990", VA = "0x180E16F90", Slot = "22")]
    public void CopyParams(IWeatherCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F573 token=0x600F573 RVA=0xE16F90");
    }

    [Token(Token = "0x600F574")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SavePreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F574 token=0x600F574 RVA=0x6C2000");
    }
}
