// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.WeaponMounting;

[Serializable]
[Token(Token = "0x200282A")]
public class MountingMovementSettings : IMountingMovementSettings
{
    [Token(Token = "0x400E06A")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float MaxVerticalMountAngle__BackingField;

    [Token(Token = "0x400E06B")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private Vector2 PitchLimitVertical__BackingField;

    [Token(Token = "0x400E06C")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private Vector2 PitchLimitHorizontal__BackingField;

    [Token(Token = "0x400E06D")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private Vector2 PitchLimitHorizontalBipod__BackingField;

    [Token(Token = "0x400E06E")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float MaxApproachTime__BackingField;

    [Token(Token = "0x400E06F")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float MinApproachTime__BackingField;

    [Token(Token = "0x400E070")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private float ExitTime__BackingField;

    [Token(Token = "0x400E071")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private float RotationSpeedClamp__BackingField;

    [Token(Token = "0x400E072")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private float SensitivityMultiplier__BackingField;

    [Token(Token = "0x400E073")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private float ApproachTimeDeltaAngleModifier__BackingField;

    [Token(Token = "0x400E074")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private float MaxPitchLimitExcess__BackingField;

    [Token(Token = "0x400E075")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private float MaxYawLimitExcess__BackingField;

    [Token(Token = "0x400E076")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private float MountingCameraSpeed__BackingField;

    [Token(Token = "0x400E077")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private float MountingSwayFactorModifier__BackingField;

    [Token(Token = "0x400E078")]
    public const float TILT_POSITION_OFFSET = 0.25f;

    [Token(Token = "0x170024C0")]
    [JsonProperty("MaxVerticalMountAngle")]
    public float MaxVerticalMountAngle
    {
        [Token(Token = "0x600FAAD")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAAD nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxVerticalMountAngle__BackingField;
        }
        [Token(Token = "0x600FAAE")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAAE nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxVerticalMountAngle__BackingField = value;
        }
    }

    [Token(Token = "0x170024C1")]
    [JsonProperty("PitchLimitVertical")]
    public Vector2 PitchLimitVertical
    {
        [Token(Token = "0x600FAAF")]
        [Address(RVA = "0xE17110", Offset = "0xE15B10", VA = "0x180E17110", Slot = "6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAAF token=0x600FAAF RVA=0xE17110"); }
        [Token(Token = "0x600FAB0")]
        [Address(RVA = "0xE17130", Offset = "0xE15B30", VA = "0x180E17130", Slot = "7")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAB0 token=0x600FAB0 RVA=0xE17130"); }
    }

    [Token(Token = "0x170024C2")]
    [JsonProperty("PitchLimitHorizontal")]
    public Vector2 PitchLimitHorizontal
    {
        [Token(Token = "0x600FAB1")]
        [Address(RVA = "0xE7E610", Offset = "0xE7D010", VA = "0x180E7E610", Slot = "8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAB1 token=0x600FAB1 RVA=0xE7E610"); }
        [Token(Token = "0x600FAB2")]
        [Address(RVA = "0xE7E630", Offset = "0xE7D030", VA = "0x180E7E630", Slot = "9")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAB2 token=0x600FAB2 RVA=0xE7E630"); }
    }

    [Token(Token = "0x170024C3")]
    [JsonProperty("PitchLimitHorizontalBipod")]
    public Vector2 PitchLimitHorizontalBipod
    {
        [Token(Token = "0x600FAB3")]
        [Address(RVA = "0xE16D10", Offset = "0xE15710", VA = "0x180E16D10", Slot = "10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAB3 token=0x600FAB3 RVA=0xE16D10"); }
        [Token(Token = "0x600FAB4")]
        [Address(RVA = "0xE16D30", Offset = "0xE15730", VA = "0x180E16D30", Slot = "11")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAB4 token=0x600FAB4 RVA=0xE16D30"); }
    }

    [Token(Token = "0x170024C4")]
    [JsonProperty("MaxApproachTime")]
    public float MaxApproachTime
    {
        [Token(Token = "0x600FAB5")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "12")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAB5 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxApproachTime__BackingField;
        }
        [Token(Token = "0x600FAB6")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210", Slot = "13")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAB6 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxApproachTime__BackingField = value;
        }
    }

    [Token(Token = "0x170024C5")]
    [JsonProperty("MinApproachTime")]
    public float MinApproachTime
    {
        [Token(Token = "0x600FAB7")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAB7 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinApproachTime__BackingField;
        }
        [Token(Token = "0x600FAB8")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520", Slot = "15")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAB8 nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinApproachTime__BackingField = value;
        }
    }

    [Token(Token = "0x170024C6")]
    [JsonProperty("ExitTime")]
    public float ExitTime
    {
        [Token(Token = "0x600FAB9")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAB9 nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExitTime__BackingField;
        }
        [Token(Token = "0x600FABA")]
        [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640", Slot = "17")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FABA nativeRVA=0xE7E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ExitTime__BackingField = value;
        }
    }

    [Token(Token = "0x170024C7")]
    [JsonProperty("RotationSpeedClamp")]
    public float RotationSpeedClamp
    {
        [Token(Token = "0x600FABB")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FABB nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RotationSpeedClamp__BackingField;
        }
        [Token(Token = "0x600FABC")]
        [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10", Slot = "19")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FABC nativeRVA=0x715F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.RotationSpeedClamp__BackingField = value;
        }
    }

    [Token(Token = "0x170024C8")]
    [JsonProperty("SensitivityMultiplier")]
    public float SensitivityMultiplier
    {
        [Token(Token = "0x600FABD")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FABD nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SensitivityMultiplier__BackingField;
        }
        [Token(Token = "0x600FABE")]
        [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30", Slot = "21")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FABE nativeRVA=0x715F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SensitivityMultiplier__BackingField = value;
        }
    }

    [Token(Token = "0x170024C9")]
    [JsonProperty("ApproachTimeDeltaAngleModifier")]
    public float ApproachTimeDeltaAngleModifier
    {
        [Token(Token = "0x600FABF")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40", Slot = "23")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FABF nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ApproachTimeDeltaAngleModifier__BackingField;
        }
        [Token(Token = "0x600FAC0")]
        [Address(RVA = "0x715F50", Offset = "0x714950", VA = "0x180715F50", Slot = "24")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAC0 nativeRVA=0x715F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ApproachTimeDeltaAngleModifier__BackingField = value;
        }
    }

    [Token(Token = "0x170024CA")]
    [JsonProperty("MaxPitchLimitExcess")]
    public float MaxPitchLimitExcess
    {
        [Token(Token = "0x600FAC1")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0", Slot = "25")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAC1 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxPitchLimitExcess__BackingField;
        }
        [Token(Token = "0x600FAC2")]
        [Address(RVA = "0xE16DB0", Offset = "0xE157B0", VA = "0x180E16DB0", Slot = "26")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAC2 nativeRVA=0xE16DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxPitchLimitExcess__BackingField = value;
        }
    }

    [Token(Token = "0x170024CB")]
    [JsonProperty("MaxYawLimitExcess")]
    public float MaxYawLimitExcess
    {
        [Token(Token = "0x600FAC3")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0", Slot = "27")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAC3 nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxYawLimitExcess__BackingField;
        }
        [Token(Token = "0x600FAC4")]
        [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0", Slot = "28")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAC4 nativeRVA=0xE16DC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxYawLimitExcess__BackingField = value;
        }
    }

    [Token(Token = "0x170024CC")]
    [JsonProperty("MountingCameraSpeed")]
    public float MountingCameraSpeed
    {
        [Token(Token = "0x600FAC5")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0", Slot = "29")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAC5 nativeRVA=0xE486D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MountingCameraSpeed__BackingField;
        }
        [Token(Token = "0x600FAC6")]
        [Address(RVA = "0xE486E0", Offset = "0xE470E0", VA = "0x180E486E0", Slot = "30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAC6 nativeRVA=0xE486E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MountingCameraSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x170024CD")]
    [JsonProperty("MountingSwayFactorModifier")]
    public float MountingSwayFactorModifier
    {
        [Token(Token = "0x600FAC7")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0", Slot = "31")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FAC7 nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MountingSwayFactorModifier__BackingField;
        }
        [Token(Token = "0x600FAC8")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140", Slot = "32")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FAC8 nativeRVA=0x8A9140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MountingSwayFactorModifier__BackingField = value;
        }
    }

    [Token(Token = "0x170024CE")]
    public float TiltPositionOffset
    {
        [Token(Token = "0x600FAC9")]
        [Address(RVA = "0xE7E650", Offset = "0xE7D050", VA = "0x180E7E650", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FAC9 token=0x600FAC9 RVA=0xE7E650"); }
    }

    [Token(Token = "0x600FACA")]
    [Address(RVA = "0xE7E660", Offset = "0xE7D060", VA = "0x180E7E660")]
    public MountingMovementSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FACA token=0x600FACA RVA=0xE7E660");
    }
}
