// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Vaulting.Models;

[Token(Token = "0x2002892")]
public class VaultingRestrictionsModel : IVaultingRestrictionsModel, IVaultingRestrictionsModelDebug
{
    [Token(Token = "0x400E257")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float MinDistantToVault__BackingField;

    [Token(Token = "0x400E258")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float MinVaultHeight__BackingField;

    [Token(Token = "0x400E259")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float MaxVaultHeight__BackingField;

    [Token(Token = "0x400E25A")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float MinVaultLength__BackingField;

    [Token(Token = "0x400E25B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float MaxVaultLength__BackingField;

    [Token(Token = "0x400E25C")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float MinClimbHeight__BackingField;

    [Token(Token = "0x400E25D")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float MaxClimbHeight__BackingField;

    [Token(Token = "0x400E25E")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float MinClimbLength__BackingField;

    [Token(Token = "0x400E25F")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float MaxClimbLength__BackingField;

    [Token(Token = "0x170025DE")]
    public float MinDistantToVault
    {
        [Token(Token = "0x600FE99")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "17")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE99 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinDistantToVault__BackingField;
        }
        [Token(Token = "0x600FE9A")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0", Slot = "18")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE9A nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinDistantToVault__BackingField = value;
        }
    }

    [Token(Token = "0x170025DF")]
    public float MinVaultHeight
    {
        [Token(Token = "0x600FE9B")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "19")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE9B nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinVaultHeight__BackingField;
        }
        [Token(Token = "0x600FE9C")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50", Slot = "20")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE9C nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinVaultHeight__BackingField = value;
        }
    }

    [Token(Token = "0x170025E0")]
    public float MaxVaultHeight
    {
        [Token(Token = "0x600FE9D")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "21")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE9D nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxVaultHeight__BackingField;
        }
        [Token(Token = "0x600FE9E")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0", Slot = "22")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FE9E nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxVaultHeight__BackingField = value;
        }
    }

    [Token(Token = "0x170025E1")]
    public float MinVaultLength
    {
        [Token(Token = "0x600FE9F")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "23")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FE9F nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinVaultLength__BackingField;
        }
        [Token(Token = "0x600FEA0")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00", Slot = "24")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FEA0 nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinVaultLength__BackingField = value;
        }
    }

    [Token(Token = "0x170025E2")]
    public float MaxVaultLength
    {
        [Token(Token = "0x600FEA1")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "25")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FEA1 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxVaultLength__BackingField;
        }
        [Token(Token = "0x600FEA2")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0", Slot = "26")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FEA2 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxVaultLength__BackingField = value;
        }
    }

    [Token(Token = "0x170025E3")]
    public float MinClimbHeight
    {
        [Token(Token = "0x600FEA3")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "27")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FEA3 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinClimbHeight__BackingField;
        }
        [Token(Token = "0x600FEA4")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380", Slot = "28")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FEA4 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinClimbHeight__BackingField = value;
        }
    }

    [Token(Token = "0x170025E4")]
    public float MaxClimbHeight
    {
        [Token(Token = "0x600FEA5")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "29")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FEA5 nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxClimbHeight__BackingField;
        }
        [Token(Token = "0x600FEA6")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60", Slot = "30")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FEA6 nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxClimbHeight__BackingField = value;
        }
    }

    [Token(Token = "0x170025E5")]
    public float MinClimbLength
    {
        [Token(Token = "0x600FEA7")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200", Slot = "31")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FEA7 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinClimbLength__BackingField;
        }
        [Token(Token = "0x600FEA8")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210", Slot = "32")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FEA8 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinClimbLength__BackingField = value;
        }
    }

    [Token(Token = "0x170025E6")]
    public float MaxClimbLength
    {
        [Token(Token = "0x600FEA9")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510", Slot = "33")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FEA9 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxClimbLength__BackingField;
        }
        [Token(Token = "0x600FEAA")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520", Slot = "34")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FEAA nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxClimbLength__BackingField = value;
        }
    }

    [Token(Token = "0x170025E7")]
    public float MaxVaultingHeight
    {
        [Token(Token = "0x600FEAB")]
        [Address(RVA = "0xEB8DF0", Offset = "0xEB77F0", VA = "0x180EB8DF0", Slot = "35")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FEAB token=0x600FEAB RVA=0xEB8DF0"); }
    }

    [Token(Token = "0x170025E8")]
    public float MaxVaultingLength
    {
        [Token(Token = "0x600FEAC")]
        [Address(RVA = "0xEB8E00", Offset = "0xEB7800", VA = "0x180EB8E00", Slot = "36")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FEAC token=0x600FEAC RVA=0xEB8E00"); }
    }

    [Token(Token = "0x170025E9")]
    public float MinVaultingHeight
    {
        [Token(Token = "0x600FEAD")]
        [Address(RVA = "0xEB8E10", Offset = "0xEB7810", VA = "0x180EB8E10", Slot = "37")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FEAD token=0x600FEAD RVA=0xEB8E10"); }
    }

    [Token(Token = "0x170025EA")]
    public float MinVaultingLength
    {
        [Token(Token = "0x600FEAE")]
        [Address(RVA = "0xEB8E20", Offset = "0xEB7820", VA = "0x180EB8E20", Slot = "38")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FEAE token=0x600FEAE RVA=0xEB8E20"); }
    }

    [Token(Token = "0x600FEAF")]
    [Address(RVA = "0xEB8E30", Offset = "0xEB7830", VA = "0x180EB8E30")]
    public VaultingRestrictionsModel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FEAF token=0x600FEAF RVA=0xEB8E30");
    }
}
