// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Vaulting;

[Token(Token = "0x200284B")]
public abstract class BaseVaultingMoveRestrictions
{
    [Token(Token = "0x400E127")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool IsActive__BackingField;

    [Token(Token = "0x400E128")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float MinDistantToInteract__BackingField;

    [Token(Token = "0x400E129")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float MinHeight__BackingField;

    [Token(Token = "0x400E12A")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float MaxHeight__BackingField;

    [Token(Token = "0x400E12B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float MinLength__BackingField;

    [Token(Token = "0x400E12C")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float MaxLength__BackingField;

    [Token(Token = "0x17002545")]
    public bool IsActive
    {
        [Token(Token = "0x600FBF9")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FBF9 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsActive__BackingField;
        }
        [Token(Token = "0x600FBFA")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FBFA nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsActive__BackingField = value;
        }
    }

    [Token(Token = "0x17002546")]
    public float MinDistantToInteract
    {
        [Token(Token = "0x600FBFB")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FBFB nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinDistantToInteract__BackingField;
        }
        [Token(Token = "0x600FBFC")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FBFC nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinDistantToInteract__BackingField = value;
        }
    }

    [Token(Token = "0x17002547")]
    public float MinHeight
    {
        [Token(Token = "0x600FBFD")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FBFD nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinHeight__BackingField;
        }
        [Token(Token = "0x600FBFE")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FBFE nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinHeight__BackingField = value;
        }
    }

    [Token(Token = "0x17002548")]
    public float MaxHeight
    {
        [Token(Token = "0x600FBFF")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FBFF nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxHeight__BackingField;
        }
        [Token(Token = "0x600FC00")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FC00 nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxHeight__BackingField = value;
        }
    }

    [Token(Token = "0x17002549")]
    public float MinLength
    {
        [Token(Token = "0x600FC01")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FC01 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MinLength__BackingField;
        }
        [Token(Token = "0x600FC02")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FC02 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MinLength__BackingField = value;
        }
    }

    [Token(Token = "0x1700254A")]
    public float MaxLength
    {
        [Token(Token = "0x600FC03")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600FC03 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MaxLength__BackingField;
        }
        [Token(Token = "0x600FC04")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600FC04 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MaxLength__BackingField = value;
        }
    }

    [Token(Token = "0x600FC05")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected BaseVaultingMoveRestrictions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FC05 token=0x600FC05 RVA=0x6C2000");
    }
}
