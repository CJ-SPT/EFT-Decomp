// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Vaulting.Models;

[Token(Token = "0x200288B")]
public class AutomaticVaultingRestrictionsModel : IAutomaticVaultingModel, IAutomaticVaultingModelDebug
{
    [Token(Token = "0x400E23E")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float MinVaultHeight__BackingField;

    [Token(Token = "0x400E23F")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float MaxVaultHeight__BackingField;

    [Token(Token = "0x400E240")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float MinVaultLength__BackingField;

    [Token(Token = "0x400E241")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float MaxVaultLength__BackingField;

    [Token(Token = "0x400E242")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float MinClimbHeight__BackingField;

    [Token(Token = "0x400E243")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float MaxClimbHeight__BackingField;

    [Token(Token = "0x400E244")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float MinClimbLength__BackingField;

    [Token(Token = "0x400E245")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float MaxClimbLength__BackingField;

    [Token(Token = "0x400E246")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool IsEnableAutoVault__BackingField;

    [Token(Token = "0x400E247")]
    [FieldOffset(Offset = "0x31")]
    [CompilerGenerated]
    private bool IsEnableAutoClimb__BackingField;

    [Token(Token = "0x170025A2")]
    public float MinVaultHeight
    {
        [Token(Token = "0x600FE33")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "14")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE33 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinVaultHeight__BackingField;
        }
        [Token(Token = "0x600FE34")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0", Slot = "15")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE34 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinVaultHeight__BackingField = value;
        }
    }

    [Token(Token = "0x170025A3")]
    public float MaxVaultHeight
    {
        [Token(Token = "0x600FE35")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE35 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxVaultHeight__BackingField;
        }
        [Token(Token = "0x600FE36")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50", Slot = "17")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE36 nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxVaultHeight__BackingField = value;
        }
    }

    [Token(Token = "0x170025A4")]
    public float MinVaultLength
    {
        [Token(Token = "0x600FE37")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "18")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE37 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinVaultLength__BackingField;
        }
        [Token(Token = "0x600FE38")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0", Slot = "19")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE38 nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinVaultLength__BackingField = value;
        }
    }

    [Token(Token = "0x170025A5")]
    public float MaxVaultLength
    {
        [Token(Token = "0x600FE39")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE39 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxVaultLength__BackingField;
        }
        [Token(Token = "0x600FE3A")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00", Slot = "21")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE3A nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxVaultLength__BackingField = value;
        }
    }

    [Token(Token = "0x170025A6")]
    public float MinClimbHeight
    {
        [Token(Token = "0x600FE3B")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "22")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE3B nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinClimbHeight__BackingField;
        }
        [Token(Token = "0x600FE3C")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0", Slot = "23")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE3C nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinClimbHeight__BackingField = value;
        }
    }

    [Token(Token = "0x170025A7")]
    public float MaxClimbHeight
    {
        [Token(Token = "0x600FE3D")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "24")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE3D nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxClimbHeight__BackingField;
        }
        [Token(Token = "0x600FE3E")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380", Slot = "25")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE3E nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxClimbHeight__BackingField = value;
        }
    }

    [Token(Token = "0x170025A8")]
    public float MinClimbLength
    {
        [Token(Token = "0x600FE3F")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "26")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE3F nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinClimbLength__BackingField;
        }
        [Token(Token = "0x600FE40")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60", Slot = "27")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE40 nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinClimbLength__BackingField = value;
        }
    }

    [Token(Token = "0x170025A9")]
    public float MaxClimbLength
    {
        [Token(Token = "0x600FE41")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "28")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE41 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxClimbLength__BackingField;
        }
        [Token(Token = "0x600FE42")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210", Slot = "29")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE42 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxClimbLength__BackingField = value;
        }
    }

    [Token(Token = "0x170025AA")]
    public bool IsEnableAutoVault
    {
        [Token(Token = "0x600FE43")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0", Slot = "30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE43 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsEnableAutoVault__BackingField;
        }
        [Token(Token = "0x600FE44")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60", Slot = "31")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE44 nativeRVA=0x75CC60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsEnableAutoVault__BackingField = value;
        }
    }

    [Token(Token = "0x170025AB")]
    public bool IsEnableAutoClimb
    {
        [Token(Token = "0x600FE45")]
        [Address(RVA = "0xC814D0", Offset = "0xC7FED0", VA = "0x180C814D0", Slot = "32")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE45 nativeRVA=0xC814D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsEnableAutoClimb__BackingField;
        }
        [Token(Token = "0x600FE46")]
        [Address(RVA = "0xC814E0", Offset = "0xC7FEE0", VA = "0x180C814E0", Slot = "33")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE46 nativeRVA=0xC814E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsEnableAutoClimb__BackingField = value;
        }
    }

    [Token(Token = "0x600FE47")]
    [Address(RVA = "0xEB8B10", Offset = "0xEB7510", VA = "0x180EB8B10")]
    public AutomaticVaultingRestrictionsModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FE47 token=0x600FE47 RVA=0xEB8B10");
    }
}
