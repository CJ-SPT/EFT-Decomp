// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001187")]
[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(AudioLowPassFilter))]
[RequireComponent(typeof(AudioHighPassFilter))]
public class SimpleUnitySpatializer : BaseSpatialAudioSource
{
    [Token(Token = "0x4006B71")]
    [FieldOffset(Offset = "0x28")]
    private Transform _listenerTransform;

    [Token(Token = "0x4006B72")]
    [FieldOffset(Offset = "0x30")]
    [Header("Smoothing")]
    [Tooltip("Smoothing speed used for filter parameter interpolation (higher = faster)")]
    public float smoothSpeed;

    [Token(Token = "0x4006B73")]
    [FieldOffset(Offset = "0x34")]
    [Header("Low-pass (hz)")]
    [Tooltip("Cutoff frequency when source is in front of listener")]
    [SerializeField]
    private float _lpFront;

    [Token(Token = "0x4006B74")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Cutoff frequency when source is behind listener")]
    [SerializeField]
    private float _lpBehind;

    [Token(Token = "0x4006B75")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Cutoff frequency when source is below listener")]
    [SerializeField]
    private float _lpBelow;

    [Token(Token = "0x4006B76")]
    [FieldOffset(Offset = "0x40")]
    [Header("High-pass (hz)")]
    [Tooltip("Default high-pass cutoff frequency")]
    [SerializeField]
    private float _hpDefault;

    [Token(Token = "0x4006B77")]
    [FieldOffset(Offset = "0x44")]
    [Tooltip("High-pass cutoff frequency when source is above listener")]
    [SerializeField]
    private float _hpAbove;

    [Token(Token = "0x4006B78")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("High-pass cutoff frequency when source is behind listener")]
    [SerializeField]
    private float _hpBehind;

    [Token(Token = "0x4006B79")]
    [FieldOffset(Offset = "0x4C")]
    [Header("Q (resonance) Range")]
    [Tooltip("Minimum Q value allowed for filters")]
    [SerializeField]
    private float _minQ;

    [Token(Token = "0x4006B7A")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("Maximum Q value allowed for filters")]
    [SerializeField]
    private float _maxQ;

    [Token(Token = "0x4006B7B")]
    [FieldOffset(Offset = "0x54")]
    [Tooltip("Low-pass Q when source is in front")]
    [SerializeField]
    private float _qFront;

    [Token(Token = "0x4006B7C")]
    [FieldOffset(Offset = "0x58")]
    [Tooltip("Low-pass Q when source is behind")]
    [SerializeField]
    private float _qBehind;

    [Token(Token = "0x4006B7D")]
    [FieldOffset(Offset = "0x5C")]
    [Tooltip("High-pass Q when source is above")]
    [SerializeField]
    private float _qAbove;

    [Token(Token = "0x4006B7E")]
    [FieldOffset(Offset = "0x60")]
    [Tooltip("Low-pass Q when source is below")]
    [SerializeField]
    private float _qBelow;

    [Token(Token = "0x4006B7F")]
    [FieldOffset(Offset = "0x64")]
    [Header("Blend Multipliers")]
    [Tooltip("Multiplier applied when source is below listener for low-pass blending")]
    [SerializeField]
    private float _belowLpBlendFactor;

    [Token(Token = "0x4006B80")]
    [FieldOffset(Offset = "0x68")]
    [Tooltip("Multiplier applied for high-pass when source is behind the listener")]
    [SerializeField]
    private float _behindHpBlendFactor;

    [Token(Token = "0x4006B81")]
    [FieldOffset(Offset = "0x6C")]
    [Tooltip("Multiplier applied for low-pass Q when source is below the listener")]
    [SerializeField]
    private float _belowQBlendFactor;

    [Token(Token = "0x4006B82")]
    [FieldOffset(Offset = "0x70")]
    [Tooltip("Multiplier applied for high-pass Q when source is behind the listener")]
    [SerializeField]
    private float _behindQBlendFactor;

    [Token(Token = "0x4006B83")]
    [FieldOffset(Offset = "0x74")]
    [Header("Thresholds / Helpers")]
    [Tooltip("Minimum distance considered for direction calculations")]
    [SerializeField]
    private float _minDistThreshold;

    [Token(Token = "0x4006B84")]
    [FieldOffset(Offset = "0x78")]
    [Tooltip("Divisor (degrees) used to map elevation to above/below factors (default 90)")]
    [SerializeField]
    private float _elevationDivisor;

    [Token(Token = "0x4006B85")]
    [FieldOffset(Offset = "0x7C")]
    [Header("Behavior")]
    [SerializeField]
    private bool _enableSpatialization;

    [Token(Token = "0x4006B86")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private float _hrtfIntensity;

    [Token(Token = "0x4006B87")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private float _directivityIntensity;

    [Token(Token = "0x4006B88")]
    [FieldOffset(Offset = "0x88")]
    private BetterSource _provider;

    [Token(Token = "0x4006B89")]
    [FieldOffset(Offset = "0x90")]
    private float _targetLp;

    [Token(Token = "0x4006B8A")]
    [FieldOffset(Offset = "0x94")]
    private float _targetHp;

    [Token(Token = "0x4006B8B")]
    [FieldOffset(Offset = "0x98")]
    private float _targetLpq;

    [Token(Token = "0x4006B8C")]
    [FieldOffset(Offset = "0x9C")]
    private float _targetHpq;

    [Token(Token = "0x4006B8D")]
    [FieldOffset(Offset = "0xA0")]
    private float _elevationFactor;

    [Token(Token = "0x4006B8E")]
    [FieldOffset(Offset = "0xA4")]
    [CompilerGenerated]
    private bool EnableReverb__BackingField;

    [Token(Token = "0x4006B8F")]
    [FieldOffset(Offset = "0xA5")]
    [CompilerGenerated]
    private bool EnableDirectSound__BackingField;

    [Token(Token = "0x4006B90")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private float ReverbSendDB__BackingField;

    [Token(Token = "0x4006B91")]
    [FieldOffset(Offset = "0xAC")]
    [CompilerGenerated]
    private float EarlyReflectionsSendDB__BackingField;

    [Token(Token = "0x4006B92")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private float ReverbReach__BackingField;

    [Token(Token = "0x4006B93")]
    [FieldOffset(Offset = "0xB4")]
    [CompilerGenerated]
    private float VolumetricRadius__BackingField;

    [Token(Token = "0x4006B94")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private bool DirectSoundEnabled__BackingField;

    [Token(Token = "0x1700119C")]
    public override bool EnableSpatialization
    {
        [Token(Token = "0x60073E7")]
        [Address(RVA = "0x1A08D30", Offset = "0x1A07730", VA = "0x181A08D30", Slot = "17")]
        get
        {
            // Reimplemented token=0x060073E7 nativeRVA=0x1A08D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._enableSpatialization;
        }
        [Token(Token = "0x60073E8")]
        [Address(RVA = "0x1A08D40", Offset = "0x1A07740", VA = "0x181A08D40", Slot = "18")]
        set
        {
            // Reimplemented token=0x060073E8 nativeRVA=0x1A08D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._enableSpatialization = value;
        }
    }

    [Token(Token = "0x1700119D")]
    public override float HrtfIntensity
    {
        [Token(Token = "0x60073E9")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00", Slot = "19")]
        get
        {
            // Reimplemented token=0x060073E9 nativeRVA=0xBE6B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._hrtfIntensity;
        }
        [Token(Token = "0x60073EA")]
        [Address(RVA = "0x21FF680", Offset = "0x21FE080", VA = "0x1821FF680", Slot = "20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073EA token=0x60073EA RVA=0x21FF680"); }
    }

    [Token(Token = "0x1700119E")]
    public override float DirectivityIntensity
    {
        [Token(Token = "0x60073EB")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0", Slot = "21")]
        get
        {
            // Reimplemented token=0x060073EB nativeRVA=0x8612B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._directivityIntensity;
        }
        [Token(Token = "0x60073EC")]
        [Address(RVA = "0x21FF6A0", Offset = "0x21FE0A0", VA = "0x1821FF6A0", Slot = "22")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073EC token=0x60073EC RVA=0x21FF6A0"); }
    }

    [Token(Token = "0x1700119F")]
    public override bool EnableReverb
    {
        [Token(Token = "0x60073ED")]
        [Address(RVA = "0xA8CCF0", Offset = "0xA8B6F0", VA = "0x180A8CCF0", Slot = "23")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060073ED nativeRVA=0xA8CCF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnableReverb__BackingField;
        }
        [Token(Token = "0x60073EE")]
        [Address(RVA = "0xA8CD00", Offset = "0xA8B700", VA = "0x180A8CD00", Slot = "24")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060073EE nativeRVA=0xA8CD00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnableReverb__BackingField = value;
        }
    }

    [Token(Token = "0x170011A0")]
    public override bool EnableDirectSound
    {
        [Token(Token = "0x60073EF")]
        [Address(RVA = "0x168F020", Offset = "0x168DA20", VA = "0x18168F020", Slot = "25")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060073EF nativeRVA=0x168F020.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnableDirectSound__BackingField;
        }
        [Token(Token = "0x60073F0")]
        [Address(RVA = "0x168F030", Offset = "0x168DA30", VA = "0x18168F030", Slot = "26")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060073F0 nativeRVA=0x168F030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnableDirectSound__BackingField = value;
        }
    }

    [Token(Token = "0x170011A1")]
    public override float ReverbSendDB
    {
        [Token(Token = "0x60073F1")]
        [Address(RVA = "0x72C2D0", Offset = "0x72ACD0", VA = "0x18072C2D0", Slot = "27")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060073F1 nativeRVA=0x72C2D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReverbSendDB__BackingField;
        }
        [Token(Token = "0x60073F2")]
        [Address(RVA = "0x72C2E0", Offset = "0x72ACE0", VA = "0x18072C2E0", Slot = "28")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060073F2 nativeRVA=0x72C2E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReverbSendDB__BackingField = value;
        }
    }

    [Token(Token = "0x170011A2")]
    public override float EarlyReflectionsSendDB
    {
        [Token(Token = "0x60073F3")]
        [Address(RVA = "0x71BCE0", Offset = "0x71A6E0", VA = "0x18071BCE0", Slot = "29")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060073F3 nativeRVA=0x71BCE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EarlyReflectionsSendDB__BackingField;
        }
        [Token(Token = "0x60073F4")]
        [Address(RVA = "0x72C2F0", Offset = "0x72ACF0", VA = "0x18072C2F0", Slot = "30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060073F4 nativeRVA=0x72C2F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EarlyReflectionsSendDB__BackingField = value;
        }
    }

    [Token(Token = "0x170011A3")]
    public override float ReverbReach
    {
        [Token(Token = "0x60073F5")]
        [Address(RVA = "0x71BCF0", Offset = "0x71A6F0", VA = "0x18071BCF0", Slot = "31")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060073F5 nativeRVA=0x71BCF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReverbReach__BackingField;
        }
        [Token(Token = "0x60073F6")]
        [Address(RVA = "0x194A660", Offset = "0x1949060", VA = "0x18194A660", Slot = "32")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060073F6 nativeRVA=0x194A660.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReverbReach__BackingField = value;
        }
    }

    [Token(Token = "0x170011A4")]
    public override float VolumetricRadius
    {
        [Token(Token = "0x60073F7")]
        [Address(RVA = "0x8B3470", Offset = "0x8B1E70", VA = "0x1808B3470", Slot = "33")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060073F7 nativeRVA=0x8B3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VolumetricRadius__BackingField;
        }
        [Token(Token = "0x60073F8")]
        [Address(RVA = "0x8B3480", Offset = "0x8B1E80", VA = "0x1808B3480", Slot = "34")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060073F8 nativeRVA=0x8B3480.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VolumetricRadius__BackingField = value;
        }
    }

    [Token(Token = "0x170011A5")]
    public override bool DirectSoundEnabled
    {
        [Token(Token = "0x60073F9")]
        [Address(RVA = "0x72C300", Offset = "0x72AD00", VA = "0x18072C300", Slot = "35")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060073F9 nativeRVA=0x72C300.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DirectSoundEnabled__BackingField;
        }
        [Token(Token = "0x60073FA")]
        [Address(RVA = "0x72C310", Offset = "0x72AD10", VA = "0x18072C310", Slot = "36")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060073FA nativeRVA=0x72C310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DirectSoundEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x60073FB")]
    [Address(RVA = "0x21FF6B0", Offset = "0x21FE0B0", VA = "0x1821FF6B0", Slot = "39")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073FB token=0x60073FB RVA=0x21FF6B0");
    }

    [Token(Token = "0x60073FC")]
    [Address(RVA = "0x21FF860", Offset = "0x21FE260", VA = "0x1821FF860")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073FC token=0x60073FC RVA=0x21FF860");
    }

    [Token(Token = "0x60073FD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "37")]
    public override void SetParameters(AudioGroupPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073FD token=0x60073FD RVA=0x6C2000");
    }

    [Token(Token = "0x60073FE")]
    [Address(RVA = "0x7C5C80", Offset = "0x7C4680", VA = "0x1807C5C80", Slot = "38")]
    public override void UpdateParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073FE token=0x60073FE RVA=0x7C5C80");
    }

    [Token(Token = "0x60073FF")]
    [Address(RVA = "0x21FF890", Offset = "0x21FE290", VA = "0x1821FF890", Slot = "40")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073FF token=0x60073FF RVA=0x21FF890");
    }

    [Token(Token = "0x6007400")]
    [Address(RVA = "0x21FF970", Offset = "0x21FE370", VA = "0x1821FF970")]
    private void EvaluateSpatializationParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007400 token=0x6007400 RVA=0x21FF970");
    }

    [Token(Token = "0x6007401")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "41")]
    public override void SetActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007401 token=0x6007401 RVA=0x820A50");
    }

    [Token(Token = "0x6007402")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    public override void ApplyAcousticSettings(AudioGroupPreset.AcousticSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007402 token=0x6007402 RVA=0x6C2000");
    }

    [Token(Token = "0x6007403")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    public override void ApplySpatializerSettings(AudioGroupPreset.SpatializerSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007403 token=0x6007403 RVA=0x6C2000");
    }

    [Token(Token = "0x6007404")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "44")]
    public override void ResetToDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007404 token=0x6007404 RVA=0x6C2000");
    }

    [Token(Token = "0x6007405")]
    [Address(RVA = "0x2200070", Offset = "0x21FEA70", VA = "0x182200070")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007405 token=0x6007405 RVA=0x2200070");
    }

    [Token(Token = "0x6007406")]
    [Address(RVA = "0x2200160", Offset = "0x21FEB60", VA = "0x182200160")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007406 token=0x6007406 RVA=0x2200160");
    }

    [Token(Token = "0x6007407")]
    [Address(RVA = "0x2200250", Offset = "0x21FEC50", VA = "0x182200250")]
    public SimpleUnitySpatializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007407 token=0x6007407 RVA=0x2200250");
    }
}
