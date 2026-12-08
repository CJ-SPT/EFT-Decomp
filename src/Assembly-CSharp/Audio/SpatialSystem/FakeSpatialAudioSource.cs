// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001181")]
public class FakeSpatialAudioSource : BaseSpatialAudioSource
{
    [Token(Token = "0x4006B62")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool EnableSpatialization__BackingField;

    [Token(Token = "0x4006B63")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float HrtfIntensity__BackingField;

    [Token(Token = "0x4006B64")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float DirectivityIntensity__BackingField;

    [Token(Token = "0x4006B65")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private bool EnableReverb__BackingField;

    [Token(Token = "0x4006B66")]
    [FieldOffset(Offset = "0x35")]
    [CompilerGenerated]
    private bool EnableDirectSound__BackingField;

    [Token(Token = "0x4006B67")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private float ReverbSendDB__BackingField;

    [Token(Token = "0x4006B68")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private float EarlyReflectionsSendDB__BackingField;

    [Token(Token = "0x4006B69")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float ReverbReach__BackingField;

    [Token(Token = "0x4006B6A")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private float VolumetricRadius__BackingField;

    [Token(Token = "0x4006B6B")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool DirectSoundEnabled__BackingField;

    [Token(Token = "0x17001185")]
    public override bool EnableSpatialization
    {
        [Token(Token = "0x6007396")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210", Slot = "17")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007396 nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnableSpatialization__BackingField;
        }
        [Token(Token = "0x6007397")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200", Slot = "18")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06007397 nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnableSpatialization__BackingField = value;
        }
    }

    [Token(Token = "0x17001186")]
    public override float HrtfIntensity
    {
        [Token(Token = "0x6007398")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007398 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HrtfIntensity__BackingField;
        }
        [Token(Token = "0x6007399")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210", Slot = "20")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06007399 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HrtfIntensity__BackingField = value;
        }
    }

    [Token(Token = "0x17001187")]
    public override float DirectivityIntensity
    {
        [Token(Token = "0x600739A")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "21")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600739A nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DirectivityIntensity__BackingField;
        }
        [Token(Token = "0x600739B")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520", Slot = "22")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600739B nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DirectivityIntensity__BackingField = value;
        }
    }

    [Token(Token = "0x17001188")]
    public override bool EnableReverb
    {
        [Token(Token = "0x600739C")]
        [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640", Slot = "23")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600739C nativeRVA=0xA1E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnableReverb__BackingField;
        }
        [Token(Token = "0x600739D")]
        [Address(RVA = "0xA1E650", Offset = "0xA1D050", VA = "0x180A1E650", Slot = "24")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600739D nativeRVA=0xA1E650.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnableReverb__BackingField = value;
        }
    }

    [Token(Token = "0x17001189")]
    public override bool EnableDirectSound
    {
        [Token(Token = "0x600739E")]
        [Address(RVA = "0x1D71E00", Offset = "0x1D70800", VA = "0x181D71E00", Slot = "25")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600739E nativeRVA=0x1D71E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EnableDirectSound__BackingField;
        }
        [Token(Token = "0x600739F")]
        [Address(RVA = "0x1D71E10", Offset = "0x1D70810", VA = "0x181D71E10", Slot = "26")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600739F nativeRVA=0x1D71E10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EnableDirectSound__BackingField = value;
        }
    }

    [Token(Token = "0x1700118A")]
    public override float ReverbSendDB
    {
        [Token(Token = "0x60073A0")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00", Slot = "27")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060073A0 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReverbSendDB__BackingField;
        }
        [Token(Token = "0x60073A1")]
        [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10", Slot = "28")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060073A1 nativeRVA=0x715F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReverbSendDB__BackingField = value;
        }
    }

    [Token(Token = "0x1700118B")]
    public override float EarlyReflectionsSendDB
    {
        [Token(Token = "0x60073A2")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20", Slot = "29")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060073A2 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EarlyReflectionsSendDB__BackingField;
        }
        [Token(Token = "0x60073A3")]
        [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30", Slot = "30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060073A3 nativeRVA=0x715F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EarlyReflectionsSendDB__BackingField = value;
        }
    }

    [Token(Token = "0x1700118C")]
    public override float ReverbReach
    {
        [Token(Token = "0x60073A4")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40", Slot = "31")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060073A4 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReverbReach__BackingField;
        }
        [Token(Token = "0x60073A5")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50", Slot = "32")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060073A5 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReverbReach__BackingField = value;
        }
    }

    [Token(Token = "0x1700118D")]
    public override float VolumetricRadius
    {
        [Token(Token = "0x60073A6")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0", Slot = "33")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060073A6 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VolumetricRadius__BackingField;
        }
        [Token(Token = "0x60073A7")]
        [Address(RVA = "0xE16DB0", Offset = "0xE157B0", VA = "0x180E16DB0", Slot = "34")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060073A7 nativeRVA=0xE16DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VolumetricRadius__BackingField = value;
        }
    }

    [Token(Token = "0x1700118E")]
    public override bool DirectSoundEnabled
    {
        [Token(Token = "0x60073A8")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0", Slot = "35")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060073A8 nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DirectSoundEnabled__BackingField;
        }
        [Token(Token = "0x60073A9")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0", Slot = "36")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060073A9 nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DirectSoundEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x60073AA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "37")]
    public override void SetParameters(AudioGroupPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073AA token=0x60073AA RVA=0x6C2000");
    }

    [Token(Token = "0x60073AB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "38")]
    public override void UpdateParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073AB token=0x60073AB RVA=0x6C2000");
    }

    [Token(Token = "0x60073AC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "40")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073AC token=0x60073AC RVA=0x6C2000");
    }

    [Token(Token = "0x60073AD")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "41")]
    public override void SetActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073AD token=0x60073AD RVA=0x820A50");
    }

    [Token(Token = "0x60073AE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "42")]
    public override void ApplyAcousticSettings(AudioGroupPreset.AcousticSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073AE token=0x60073AE RVA=0x6C2000");
    }

    [Token(Token = "0x60073AF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "43")]
    public override void ApplySpatializerSettings(AudioGroupPreset.SpatializerSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073AF token=0x60073AF RVA=0x6C2000");
    }

    [Token(Token = "0x60073B0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "44")]
    public override void ResetToDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073B0 token=0x60073B0 RVA=0x6C2000");
    }

    [Token(Token = "0x60073B1")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public FakeSpatialAudioSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073B1 token=0x60073B1 RVA=0x6C3700");
    }
}
